using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>One of the sights as it stands in the scene.</summary>
    public class SightView
    {
        public readonly Sight sight;
        /// <summary>From the middle of the ball to its middle, at its own level.</summary>
        public readonly double3 ball;
        public Vector3 at;
        public float turn;
        public Mason mason;
        public Transform root;
        public Solids Solids => mason?.solids;
        /// <summary>How far anything solid can be from the middle.</summary>
        public float reach;

        public NativeArray<float> heights;
        public JobHandle measuring;
        public bool measured, asked;
        public Task<Mason> building;
        public readonly List<GameObject> windows = new List<GameObject>();
        public readonly List<(Transform wheel, float turn, float pace)> wheels = new List<(Transform, float, float)>();
        public readonly List<Skiff> skiffs = new List<Skiff>();
        Vector3 right, forward;

        public class Skiff { public Transform body; public Vector3[] way; public float along, pace, sway; }

        public SightView(Sight sight)
        {
            this.sight = sight;
            ball = sight.Direction * (Terra.Radius + sight.level);
        }

        public void Place(Planet planet)
        {
            at = planet.SceneOf(ball);
            turn = planet.NorthIn(at);
            float a = turn * Mathf.Deg2Rad;
            right = new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a));
            forward = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            if (root != null) root.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
        }

        public Vector3 Local(Vector3 scene) { var d = scene - at; return new Vector3(Vector3.Dot(d, right), d.y, Vector3.Dot(d, forward)); }
        public Vector3 Scene(Vector3 local) => at + right * local.x + forward * local.z + new Vector3(0f, local.y, 0f);
        public bool Far(float x, float z, float more) { float dx = at.x - x, dz = at.z - z, r = reach + more; return dx * dx + dz * dz > r * r; }
    }

    /// <summary>
    /// Shows the cities, the wonders and the camps. Each one is built while the player is still far off, beside the game, so nothing
    /// stops for it, and it goes again when they have left it far behind. Until then its walls are solid, its windows light up at
    /// night, its wheels turn and skiffs fly their rounds above the streets.
    /// </summary>
    public class SightShow : MonoBehaviour
    {
        /// <summary>Metres from the player at which a place is built, shown, and forgotten.</summary>
        const float Ahead = 7000f, Seen = 5200f, Behind = 9500f;

        public readonly List<SightView> All = new List<SightView>();
        /// <summary>A place has just been put into the scene.</summary>
        public event Action<SightView> Stood;

        Planet planet;
        Material warm, cool;
        readonly List<SightView> near = new List<SightView>();
        float lookAgain, clock, glow = -1f;

        public static SightShow Begin(Planet planet)
        {
            var s = new GameObject("Sights").AddComponent<SightShow>();
            s.planet = planet;
            foreach (var sight in Sights.All.Concat(Sights.Story)) { var v = new SightView(sight); v.Place(planet); s.All.Add(v); }
            planet.Moved += _ => { foreach (var v in s.All) v.Place(planet); s.lookAgain = 0f; };
            planet.Closing += () => { foreach (var v in s.All) if (v.heights.IsCreated) v.measuring.Complete(); };
            s.warm = Window(Mason.WarmWindow);
            s.cool = Window(Mason.CoolWindow);
            return s;
        }

        static Material Window(Color32 colour) => new Material(Shown.Lamp(colour)) { name = "Window" };

        void OnDestroy()
        {
            foreach (var v in All) if (v.heights.IsCreated) { v.measuring.Complete(); v.heights.Dispose(); }
            Destroy(warm);
            Destroy(cool);
        }

        // ------------------------------------------------------------ building

        double Away(SightView v, Vector3 player) => Planet.Between(planet.DirectionAt(player), v.sight.Direction);

        void Ask(SightView v)
        {
            v.asked = true;
            var up = v.sight.Direction;
            var north = Planet.North(up);
            v.heights = new NativeArray<float>(Mason.Side * Mason.Side, Allocator.Persistent);
            v.measuring = new LandJob { terra = planet.Terra, up = up, north = north, east = math.cross(up, north), level = v.sight.level, side = Mason.Side, step = Mason.Step(v.sight), heights = v.heights }.Schedule();
            JobHandle.ScheduleBatchedJobs();
        }

        /// <summary>One step further with a place that is on its way. True once it stands.</summary>
        bool Go(SightView v, bool now)
        {
            if (v.root != null) return true;
            if (!v.asked) Ask(v);
            if (!v.measured)
            {
                if (!now && !v.measuring.IsCompleted) return false;
                v.measuring.Complete();
                var heights = v.heights.ToArray();
                v.heights.Dispose();
                v.measured = true;
                var sight = v.sight;
                bool plain = PhoneGraphics.Sparing || Mobile.On;
                v.building = Task.Run(() => Mason.For(sight, plain, heights));
            }
            if (!now && !v.building.IsCompleted) return false;
            Stand(v, v.building.Result);
            v.building = null;
            return true;
        }

        void Stand(SightView v, Mason m)
        {
            v.mason = m;
            v.reach = 0f;
            foreach (var s in m.solids.All) v.reach = Mathf.Max(v.reach, new Vector2(s.x, s.z).magnitude + s.Reach);
            v.root = new GameObject(v.sight.name).transform;
            v.root.SetParent(transform, false);
            v.windows.Clear(); v.wheels.Clear(); v.skiffs.Clear();
            foreach (var (colour, material) in new[] { (Mason.WarmWindow, warm), (Mason.CoolWindow, cool) })
            {
                if (!m.pen.glows.TryGetValue(colour, out var panes)) continue;
                m.pen.glows.Remove(colour);
                if (panes.Empty) continue;
                var o = Shown.Mesh(v.root, panes.Make("Windows"), material, "Windows", false);
                o.SetActive(glow > 0.01f);
                v.windows.Add(o);
            }
            Shown.Under(v.root, m.pen, v.sight.name);
            foreach (var (middle, turn, pace, pen) in m.wheels)
            {
                var wheel = new GameObject("Wheel").transform;
                wheel.SetParent(v.root, false);
                wheel.localPosition = middle;
                wheel.localRotation = Quaternion.Euler(0f, turn, 0f);
                Shown.Under(wheel, pen, "Wheel");
                v.wheels.Add((wheel, turn, pace));
            }
            Launch(v);
            v.mason.Forget();
            v.Place(planet);
            Stood?.Invoke(v);
        }

        void Leave(SightView v)
        {
            Destroy(v.root.gameObject);
            v.root = null;
            v.mason = null;
            v.asked = v.measured = false;
            v.windows.Clear(); v.wheels.Clear(); v.skiffs.Clear();
            near.Remove(v);
        }

        // ------------------------------------------------------------ traffic

        static readonly Color[] Paints = { new Color(0.80f, 0.20f, 0.16f), new Color(0.88f, 0.88f, 0.86f), new Color(0.16f, 0.34f, 0.62f), new Color(0.92f, 0.70f, 0.14f), new Color(0.12f, 0.13f, 0.16f) };

        void Launch(SightView v)
        {
            float apart = Mobile.On ? 230f : 95f;
            int number = 0;
            foreach (var (way, pace) in v.mason.loops)
            {
                float round = Round(way);
                int count = Mathf.Max(1, Mathf.FloorToInt(round / apart));
                for (int i = 0; i < count; i++, number++)
                {
                    var body = new GameObject("Skiff").transform;
                    body.SetParent(v.root, false);
                    var pen = new Pen();
                    Skiff(pen, Paints[(number * 3 + v.sight.name.Length) % Paints.Length]);
                    Shown.Under(body, pen, "Skiff", false);
                    v.skiffs.Add(new SightView.Skiff { body = body, way = way, along = round * (i + 0.3f * Residents.Hash($"{v.sight.id}{number}")) / count, pace = pace, sway = number * 1.7f });
                }
            }
        }

        /// <summary>A small flier with a cabin and two lamps in front and behind. Its nose is at +z.</summary>
        public static void Skiff(Pen pen, Color paint)
        {
            pen.Paint(paint); pen.Box(new Vector3(0f, 0f, 0f), new Vector3(2f, 0.55f, 4.4f), 0.86f); pen.Box(new Vector3(0f, 0.02f, 2.5f), new Vector3(1.5f, 0.35f, 0.8f), 0.8f);
            pen.Paint(new Color(0.10f, 0.14f, 0.19f)); pen.Box(new Vector3(0f, 0.55f, -0.2f), new Vector3(1.6f, 0.62f, 2.3f), 0.7f);
            pen.Paint(new Color(0.24f, 0.26f, 0.30f)); foreach (float s in new[] { -1f, 1f }) { pen.Box(new Vector3(s * 1.15f, -0.1f, -1.1f), new Vector3(0.45f, 0.4f, 1.5f)); pen.Box(new Vector3(s * 1.15f, -0.1f, 1.2f), new Vector3(0.45f, 0.4f, 1f)); }
            pen.Shine(new Color(1f, 0.95f, 0.8f)); foreach (float s in new[] { -0.6f, 0.6f }) pen.Box(new Vector3(s, 0.05f, 2.92f), new Vector3(0.32f, 0.14f, 0.06f));
            pen.Shine(new Color(1f, 0.16f, 0.10f)); foreach (float s in new[] { -0.75f, 0.75f }) pen.Box(new Vector3(s, 0.05f, -2.2f), new Vector3(0.35f, 0.12f, 0.08f));
            pen.Shine(new Color(0.35f, 0.75f, 1f)); foreach (float s in new[] { -1.15f, 1.15f }) pen.Box(new Vector3(s, -0.33f, -1.1f), new Vector3(0.36f, 0.06f, 1.3f));
        }

        public static float Round(Vector3[] way)
        {
            float round = 0f;
            for (int i = 0; i < way.Length; i++) round += (way[(i + 1) % way.Length] - way[i]).magnitude;
            return round;
        }

        /// <summary>Where a round trip has got to after so many metres, with the corners cut a little.</summary>
        public static Vector3 Along(Vector3[] way, float metres)
        {
            metres = Mathf.Repeat(metres, Round(way));
            for (int i = 0; i < way.Length; i++)
            {
                Vector3 a = way[i], b = way[(i + 1) % way.Length];
                float length = (b - a).magnitude;
                if (metres <= length || i == way.Length - 1) return Vector3.Lerp(a, b, metres / length);
                metres -= length;
            }
            return way[0];
        }

        // ------------------------------------------------------------ every frame

        /// <summary>Builds whatever is right around the player at once: after a jump, or when a game is loaded.</summary>
        public void Now(Vector3 player)
        {
            foreach (var v in All) if (Away(v, player) < v.sight.flat + v.sight.fall + 500.0) Go(v, true);
            lookAgain = 0f;
            Look(player);
        }

        void Look(Vector3 player)
        {
            near.Clear();
            foreach (var v in All)
            {
                double away = Away(v, player);
                if (away < Ahead) Go(v, false);
                else if (v.root != null && away > Behind) Leave(v);
                if (v.root == null) continue;
                bool seen = away < Seen;
                if (v.root.gameObject.activeSelf != seen) v.root.gameObject.SetActive(seen);
                if (away < v.reach + 400f) near.Add(v);
            }
        }

        public void Tick(Vector3 player, float day, float dt)
        {
            clock += dt;
            if ((lookAgain -= dt) <= 0f) { lookAgain = 0.4f; Look(player); }

            // People come home and light their lamps while the sun goes down.
            float wanted = Mathf.InverseLerp(0.62f, 0.25f, day);
            if (Mathf.Abs(wanted - glow) > 0.004f)
            {
                glow = wanted;
                warm.SetColor(Hot, ((Color)Mason.WarmWindow).linear * (2.0f * glow));
                cool.SetColor(Hot, ((Color)Mason.CoolWindow).linear * (1.7f * glow));
                foreach (var v in All) foreach (var o in v.windows) o.SetActive(glow > 0.01f);
            }
            foreach (var v in near)
            {
                foreach (var (wheel, turn, pace) in v.wheels) wheel.localRotation = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(0f, 0f, clock * pace);
                foreach (var s in v.skiffs)
                {
                    s.along += s.pace * dt;
                    Vector3 at = Along(s.way, s.along), nose = Along(s.way, s.along + 9f), tail = Along(s.way, s.along - 5f);
                    at = (at * 2f + nose + tail) * 0.25f;
                    at.y += Mathf.Sin(clock * 0.9f + s.sway) * 0.5f;
                    s.body.localPosition = at;
                    s.body.localRotation = Quaternion.LookRotation(new Vector3(nose.x - tail.x, 0f, nose.z - tail.z), Vector3.up);
                }
            }
        }

        static readonly int Hot = Shader.PropertyToID("_Hot");

        // ------------------------------------------------------------ what is around

        /// <summary>The place somebody stands in, or within so many metres of. Null for none.</summary>
        public SightView At(Vector3 p, float more = 0f)
        {
            SightView best = null;
            float least = float.PositiveInfinity;
            foreach (var v in near)
            {
                float d = new Vector2(p.x - v.at.x, p.z - v.at.z).magnitude;
                if (d < Mathf.Max(v.sight.flat, 45f) + more && d < least) { least = d; best = v; }
            }
            return best;
        }

        /// <summary>True where a street, a square or a wall leaves no room for plants, ore, or a hut of the player's.</summary>
        public bool Built(Vector3 p, float room = 1.2f)
        {
            foreach (var v in near)
            {
                if (v.Far(p.x, p.z, 40f)) continue;
                var q = v.Local(p);
                if (Sights.Covers(v.sight, new Vector2(q.x, q.z).magnitude) || v.Solids.Holds(q, room)) return true;
                foreach (var c in v.sight.cuts)
                {
                    // Level ground along a line is a way somebody has to be able to use.
                    if (c.way != 0) continue;
                    Vector2 a = new Vector2(c.x0, c.z0), along = new Vector2(c.x1, c.z1) - a, p2 = new Vector2(q.x, q.z);
                    if ((a + along * Mathf.Clamp01(Vector2.Dot(p2 - a, along) / along.sqrMagnitude) - p2).magnitude < c.reach) return true;
                }
            }
            return false;
        }

        /// <summary>For the map from above: roofs by their height, and paving between them. Null for open country.</summary>
        public Color32? Chart(Vector3 p)
        {
            foreach (var v in near)
            {
                if (v.Far(p.x, p.z, 0f)) continue;
                var q = v.Local(p);
                float top = v.Solids.Top(q.x, q.z, float.PositiveInfinity);
                if (!float.IsNegativeInfinity(top)) { float t = Mathf.InverseLerp(0f, 70f, top); return Color32.Lerp(new Color32(150, 142, 132, 255), new Color32(232, 236, 244, 255), t); }
                if (v.sight.kind == SightKind.City && new Vector2(q.x, q.z).magnitude < v.sight.flat * 0.92f && planet.Terra.At(planet.DirectionAt(p), 6f).height > 0f) return new Color32(74, 76, 84, 255);
            }
            return null;
        }

        /// <summary>The lamps and fires around the player, for the few real lights.</summary>
        public void Lamps(Vector3 player, float within, List<(Vector3 at, Color colour, float far)> into)
        {
            if (glow <= 0.05f) return;
            foreach (var v in near)
            {
                if (v.Far(player.x, player.z, within)) continue;
                var q = v.Local(player);
                foreach (var (at, colour) in v.mason.lamps)
                {
                    float far = (at - q).sqrMagnitude;
                    if (far < within * within) into.Add((v.Scene(at), colour * glow, far));
                }
            }
        }

        // ------------------------------------------------------------ solid

        public float Top(float x, float z, float limit)
        {
            float best = float.NegativeInfinity;
            foreach (var v in near)
            {
                if (v.Far(x, z, 0f)) continue;
                var q = v.Local(new Vector3(x, 0f, z));
                best = Mathf.Max(best, v.Solids.Top(q.x, q.z, limit - v.at.y) + v.at.y);
            }
            return best;
        }

        public Vector3 Around(Vector3 p, float room, float step, float tall)
        {
            foreach (var v in near)
            {
                if (v.Far(p.x, p.z, room)) continue;
                var q = v.Local(p);
                var clear = v.Solids.Around(q, room, step, tall);
                if (clear != q) p = v.Scene(clear);
            }
            return p;
        }

        public float Ceiling(Vector3 p)
        {
            float best = float.PositiveInfinity;
            foreach (var v in near) if (!v.Far(p.x, p.z, 1f)) best = Mathf.Min(best, v.Solids.Ceiling(v.Local(p)) + v.at.y);
            return best;
        }

        public bool Holds(Vector3 p, float room)
        {
            foreach (var v in near) if (!v.Far(p.x, p.z, room) && v.Solids.Holds(v.Local(p), room)) return true;
            return false;
        }
    }
}
