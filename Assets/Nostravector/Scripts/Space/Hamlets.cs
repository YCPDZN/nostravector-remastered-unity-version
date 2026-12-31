using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A few houses round a square, on a world of space. Where they lie follows from the world, so nothing of it is saved: the ground
    /// is laid out in fields, and most fields have one town, on the most level dry spot that could be found in it.
    /// </summary>
    public sealed class Hamlet
    {
        /// <summary>Metres across a field, and to the farthest house.</summary>
        const float Field = 330f;
        public const float Wide = 27f;

        public struct Plot { public Vector2 at; public float turn, reach; public int kind; public Species people; }

        public readonly StarWorld world;
        public readonly string realm, name, id;
        /// <summary>From the middle of the world to the middle of the town.</summary>
        public readonly Vector3 way;
        public readonly float yaw;
        public readonly int seed;
        public readonly Species people;
        public readonly List<Plot> plots = new List<Plot>();
        /// <summary>The square lies so high over the sea.</summary>
        public readonly float high;

        Hamlet(StarWorld world, WorldRelief ground, string id, int seed, Vector3 way)
        {
            this.world = world; this.id = id; this.seed = seed; this.way = way;
            realm = Populace.Realm(world);
            high = ground.Height(way);
            var luck = new System.Random(seed);
            yaw = luck.Next(360);
            people = Populace.Majority(realm) ?? Populace.Of(realm, id);
            name = Populace.Town(people, seed / 3);
            int many = ground.radius < 700f ? 4 : 5 + luck.Next(4);
            for (int i = 0; i < many; i++)
            {
                float round = (i + 0.7f * (float)luck.NextDouble() * 0.5f) * 360f / many, far = 14.5f + 7.5f * (float)luck.NextDouble(), a = round * Mathf.Deg2Rad;
                int kind = i == 0 ? 1 : i == 1 ? 2 : luck.Next(7) == 0 ? 2 : luck.Next(4) == 0 ? 1 : 0;
                plots.Add(new Plot { at = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * far, turn = round + 180f + luck.Next(-14, 15), kind = kind, people = Populace.Of(realm, $"{id}.house.{i}"), reach = 5f });
            }
        }

        // ------------------------------------------------------------ where they lie

        static readonly Dictionary<(string world, int face, int u, int v), Hamlet> known = new Dictionary<(string, int, int, int), Hamlet>();

        static (int face, float u, float v) Side(Vector3 d)
        {
            float x = Mathf.Abs(d.x), y = Mathf.Abs(d.y), z = Mathf.Abs(d.z);
            if (x >= y && x >= z) return (d.x > 0f ? 0 : 1, d.y / x, d.z / x);
            if (y >= z) return (d.y > 0f ? 2 : 3, d.x / y, d.z / y);
            return (d.z > 0f ? 4 : 5, d.x / z, d.y / z);
        }
        static Vector3 Way(int face, float u, float v) => (face switch { 0 => new Vector3(1f, u, v), 1 => new Vector3(-1f, u, v), 2 => new Vector3(u, 1f, v), 3 => new Vector3(u, -1f, v), 4 => new Vector3(u, v, 1f), _ => new Vector3(u, v, -1f) }).normalized;

        /// <summary>Somebody can live there at all.</summary>
        public static bool Lived(StarWorld world, WorldRelief ground) => !ground.gas && !Populace.Realm(world).StartsWith("Uninhabited");

        /// <summary>The towns closer than that to a spot, the nearest first.</summary>
        public static List<Hamlet> Near(string system, StarWorld world, WorldRelief ground, Vector3 way, float within)
        {
            var found = new List<Hamlet>();
            if (!Lived(world, ground)) return found;
            int many = Mathf.Max(1, Mathf.RoundToInt(ground.radius * Mathf.PI * 0.5f / Field));
            var (face, u, v) = Side(way);
            int cu = Mathf.Clamp((int)((u + 1f) * 0.5f * many), 0, many - 1), cv = Mathf.Clamp((int)((v + 1f) * 0.5f * many), 0, many - 1), reach = many == 1 ? 1 : Mathf.CeilToInt(within / (Field * 0.62f));
            var seen = new HashSet<(int, int, int)>();
            for (int du = -reach; du <= reach; du++)
                for (int dv = -reach; dv <= reach; dv++)
                {
                    // Over the edge of one side of the cube lies the next one
                    var (f, fu, fv) = Side(Way(face, (cu + du + 0.5f) / many * 2f - 1f, (cv + dv + 0.5f) / many * 2f - 1f));
                    int nu = Mathf.Clamp((int)((fu + 1f) * 0.5f * many), 0, many - 1), nv = Mathf.Clamp((int)((fv + 1f) * 0.5f * many), 0, many - 1);
                    if (!seen.Add((f, nu, nv))) continue;
                    var h = In(system, world, ground, f, nu, nv, many);
                    if (h != null && Vector3.Angle(h.way, way) * Mathf.Deg2Rad * ground.radius < within) found.Add(h);
                }
            found.Sort((a, b) => Vector3.Dot(b.way, way).CompareTo(Vector3.Dot(a.way, way)));
            return found;
        }

        static Hamlet In(string system, StarWorld world, WorldRelief ground, int face, int u, int v, int many)
        {
            var key = (system + "/" + world.id, face, u, v);
            if (known.TryGetValue(key, out var had)) return had;
            if (known.Count > 4000) known.Clear();
            string id = $"{system}.{world.id}.{face}.{u}.{v}";
            var luck = new System.Random((int)(Residents.Hash(id) * 2000000000f));
            // Few live where nobody looks after anything
            float full = Populace.Majority(Populace.Realm(world)).HasValue ? 0.85f : 0.60f;
            if (luck.NextDouble() > full) return known[key] = null;
            Vector3? best = null;
            float least = 9f;
            for (int i = 0; i < 14; i++)
            {
                float U = (u + 0.15f + 0.7f * (float)luck.NextDouble()) / many * 2f - 1f, V = (v + 0.15f + 0.7f * (float)luck.NextDouble()) / many * 2f - 1f;
                var way = Way(face, U, V);
                // The hermit has his mountain to himself
                if (world.id == "mars" && Olympus.Covers(way)) continue;
                if (world.id == "eris" && Erisconos.Covers(way)) continue;
                if (world.id == Caloris.World && Caloris.Covers(way)) continue;
                if (world.id == Tamez.World && Tamez.Covers(way)) continue;
                if (world.id == Karribassa.World && (Karribassa.Covers(way) || Siege.Covers(way))) continue;
                if (world.id != Karribassa.World && Bastion.On(world.id)?.Covers(way) == true) continue;
                if (Metropolis.On(world.id)?.Covers(way) == true) continue;
                float rough = Rough(ground, way);
                if (rough < least) { least = rough; best = way; }
                if (rough < 3f) break;
            }
            return known[key] = best is Vector3 at ? new Hamlet(world, ground, id, luck.Next(1000000), at) : null;
        }

        /// <summary>Metres between the lowest and the highest of the ground there. More than anybody would build on where it is wet.</summary>
        static float Rough(WorldRelief ground, Vector3 way)
        {
            float h = ground.Height(way), low = h, high = h;
            if (ground.wet && h < 1.6f) return 99f;
            var a = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            var c = Vector3.Cross(a, way);
            for (int i = 0; i < 16; i++)
            {
                float t = i * Mathf.PI / 8f, far = i % 2 == 0 ? Wide * 0.8f : Wide * 0.4f;
                float q = ground.Height((way + (a * Mathf.Cos(t) + c * Mathf.Sin(t)) * (far / ground.radius)).normalized);
                if (ground.wet && q < 1.2f) return 99f;
                low = Mathf.Min(low, q); high = Mathf.Max(high, q);
            }
            return high - low;
        }

        // ------------------------------------------------------------ building it

        /// <summary>From the middle of the town to a spot on the ground, in its own terms: +y is up, and yaw is in the frame already.</summary>
        public (Vector3 at, Vector3 up) Spot(WorldRelief ground, float x, float z, Quaternion frame)
        {
            var to = (way * (ground.radius + high) + frame * new Vector3(x, 0f, z)).normalized;
            var p = to * (ground.radius + ground.Height(to)) - way * (ground.radius + high);
            var back = Quaternion.Inverse(frame);
            return (back * p, back * to);
        }

        /// <param name="free">False where something stands already, a ship say. In the town's own terms.</param>
        public Transform Build(Transform parent, WorldRelief ground, Quaternion frame, Func<Vector2, float, bool> free)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(seed + 1);
            void Stand(float x, float z, float turn)
            {
                var (at, up) = Spot(ground, x, z, frame);
                var forward = Vector3.ProjectOnPlane(Quaternion.Euler(0f, turn, 0f) * Vector3.forward, up).normalized;
                pen.On(at, Vector3.Cross(up, forward), up, forward);
            }
            for (int i = 0; i < plots.Count; i++)
            {
                var p = plots[i];
                if (!free(p.at, 6f)) { p.reach = 0f; plots[i] = p; continue; }
                Stand(p.at.x, p.at.y, p.turn);
                p.reach = Dwellings.House(pen, p.people, p.kind);
                plots[i] = p;
            }
            if (free(Vector2.zero, 4f)) { Stand(0f, 0f, 0f); Dwellings.Middle(pen, people); }
            for (int i = 0; i < 4; i++)
            {
                float a = (i + 0.5f) * Mathf.PI * 0.5f;
                var at = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 7.5f;
                if (free(at, 1f)) { Stand(at.x, at.y, 0f); Dwellings.Post(pen, people); }
            }
            Shown.Under(root, pen, "Town");
            return root;
        }
    }

    /// <summary>The towns around whoever lands or flies low, and who is out in the square.</summary>
    public partial class SpaceDirector
    {
        /// <summary>Metres at which a town is built, and at which it is let go again.</summary>
        const float Built = 700f, Dropped = 1000f, Called = 1500f;

        class Town { public Hamlet plan; public Transform root; public Heavens.Body on; public Quaternion turn; public bool greeted; }
        readonly List<Town> towns = new List<Town>();
        List<Hamlet> about = new List<Hamlet>();
        Heavens.Body aboutOn;
        float townsAt;

        double3 Middle(Heavens.Body b, Hamlet h) => b.at + (double3)(float3)h.way * (double)(b.radius + h.high);

        /// <summary>The world right under them, if there is one.</summary>
        Heavens.Body Lowest()
        {
            foreach (var b in heavens.bodies) if (!b.pictured && math.length(here - b.at) - b.radius < 3000.0) return b;
            return null;
        }

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Towns()
        {
            var b = doing is Doing.Ashore or Doing.Lands or Doing.Rises ? on ?? Lowest() : inside == null && doing == Doing.Flies ? Lowest() : null;
            if (b != null && b.relief.gas) b = null;
            if (b != aboutOn) { Raze(); about.Clear(); aboutOn = b; townsAt = 0f; }
            if (b == null) return;
            if (Time.time >= townsAt)
            {
                townsAt = Time.time + 0.4f;
                double high = math.length(here - b.at) - b.radius;
                about = high < 2600.0 ? Hamlet.Near(heavens.system.id, b.world, b.relief, (Vector3)(float3)math.normalize(here - b.at), Called) : new List<Hamlet>();
                for (int i = towns.Count - 1; i >= 0; i--) if (math.length(Middle(b, towns[i].plan) - here) > Dropped) { Destroy(towns[i].root.gameObject); towns.RemoveAt(i); }
                // One at a time, the nearest first
                foreach (var h in about)
                {
                    if (towns.Exists(t => t.plan == h) || math.length(Middle(b, h) - here) > Built) continue;
                    Raise(b, h);
                    break;
                }
            }
            foreach (var t in towns) t.root.localPosition = (Vector3)(float3)(Middle(b, t.plan) - here);
        }

        void Raise(Heavens.Body b, Hamlet h)
        {
            var turn = Facing(h.way, h.yaw);
            // Where she set down there is no house
            var ship_ = Quaternion.Inverse(turn) * (Vector3)(float3)(shipAt - Middle(b, h));
            bool parked = space.ground.Any || doing is Doing.Lands or Doing.Ashore or Doing.Rises;
            var root = h.Build(transform, b.relief, turn, (at, wide) => !parked || (at - new Vector2(ship_.x, ship_.z)).magnitude > 11f + wide || Mathf.Abs(ship_.y) > 40f);
            root.localRotation = turn;
            root.localPosition = (Vector3)(float3)(Middle(b, h) - here);
            towns.Add(new Town { plan = h, root = root, on = b, turn = turn });
        }

        void Raze()
        {
            foreach (var t in towns) if (t.root != null) Destroy(t.root.gameObject);
            towns.Clear();
        }

        /// <summary>The next towns, on the glass. Before the marks end.</summary>
        void TownMarks(Vector3 from, float least)
        {
            if (aboutOn == null) return;
            int told = 0;
            foreach (var h in about)
            {
                var at = transform.rotation * (Vector3)(float3)(Middle(aboutOn, h) - here);
                float far = (at - from).magnitude;
                if (far < least) continue;
                ui.Mark(view, at + transform.rotation * h.way * 12f, h.name.ToUpperInvariant(), far < 1000f ? $"Town  \u00b7  {far:N0} m" : $"Town  \u00b7  {far / 1000f:0.0} km", Dwellings.Lamp(h.people));
                if (++told == 2) break;
            }
        }

        /// <summary>Out of the houses. In the scene, while they walk on that world.</summary>
        Vector3 AroundHouses(Vector3 p, float wide)
        {
            foreach (var t in towns)
            {
                var local = t.root.InverseTransformPoint(p);
                if (local.x * local.x + local.z * local.z > 45f * 45f || Mathf.Abs(local.y) > 25f) continue;
                bool moved = false;
                void Push(Vector2 at, float reach)
                {
                    if (reach <= 0f) return;
                    var off = new Vector2(local.x, local.z) - at;
                    float far = off.magnitude;
                    if (far >= reach + wide) return;
                    off = far > 0.01f ? off / far : Vector2.up;
                    local.x = at.x + off.x * (reach + wide); local.z = at.y + off.y * (reach + wide);
                    moved = true;
                }
                foreach (var h in t.plan.plots) Push(h.at, h.reach - 0.7f);
                Push(Vector2.zero, 1.5f);
                if (moved) { var q = t.root.TransformPoint(local); p.x = q.x; p.z = q.z; }
            }
            return AroundTowers(AroundFort(AroundCourt(AroundHermit(AroundManor(AroundBunker(p, wide), wide), wide), wide), wide), wide);
        }

        /// <summary>Somewhere out of the way of the houses, for the ship.</summary>
        bool Clear(Heavens.Body b, Vector3 way)
        {
            if (Metropolis.On(b.world.id) is Metropolis m && (m.way - way).magnitude * b.radius < m.reach + 40f) return false;
            foreach (var h in Hamlet.Near(heavens.system.id, b.world, b.relief, way, Hamlet.Wide + 34f)) if (h != null) return false;
            // Nor on anything the player or the guild has built
            if (haunt != null && haunt.on == b && haunt.town != null)
                foreach (var v in haunt.town.Sites)
                    if (((Vector3)(float3)Terra.Direction(v.site.latitude, v.site.longitude) - way).magnitude * b.radius < v.reach + 17f) return false;
            return true;
        }
    }
}
