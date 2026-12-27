using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What is under the floor of the research station. In Chapter I that is a trapdoor, and it is bolted. In Chapter III Terra Imperia holds the
    /// place: the trapdoor has been torn out, stairs lead down into the ice, and James Brown waits at the bottom of them (SpaceJames.cs).
    /// </summary>
    public partial class StationDirector
    {
        /// <summary>Whoever loads this scene to go down to him sets it first, and it is asked once.</summary>
        public static bool Stormed;
        /// <summary>They came here from a preview, and nothing of it is to be saved.</summary>
        public static bool Trial;
        /// <summary>The same for Tools > Nostravector.</summary>
        public const string StormPreview = "Nostravector.StationStorm";

        /// <summary>The hole in the floor of the bunk room: x from and to, z from and to. The stairs begin on the right.</summary>
        static readonly Vector4 Well = new Vector4(-4.4f, -1.9f, 0.55f, 1.75f);
        static readonly Vector2 Top = new Vector2(-1.45f, 1.15f);
        const float Rise = 0.255f, Tread = 0.25f;
        static readonly Color Red = new Color(1f, 0.13f, 0.11f);

        static readonly Spot Trapdoor = new Spot { id = "trapdoor", at = new Vector2(-3.15f, 1.15f), reach = 0.95f, label = "Trapdoor", text = "Bolted from this side, and so cold that it burns. James never said there was a cellar." };
        static readonly Dictionary<string, string> Now_ = new Dictionary<string, string>
        {
            ["bunk"] = "Stripped to the frame. Nobody has slept here for a long time.",
            ["heater"] = "It is still burning. Somebody keeps it burning, and does not stand near it.",
            ["window"] = "A red light goes round and round out there. The snow has already covered your footprints.",
            ["radio"] = "Hawthorne\u2019s channel. A voice calls for the Pontifex Maximus, again and again. Nobody answers it."
        };

        bool stormed, sinks;
        float sunk;
        Light turning, deep;
        readonly List<Light> dimmed = new List<Light>();

        // ------------------------------------------------------------ Chapter I

        Transform Built(string name, System.Action<Pen> draw)
        {
            var o = new GameObject(name).transform;
            o.SetParent(room.transform, false);
            var pen = new Pen().Seed(name.Length * 19);
            draw(pen);
            Shown.Under(o, pen, name);
            return o;
        }

        static readonly Color Steel = new Color(0.23f, 0.25f, 0.28f), Worn_ = new Color(0.33f, 0.35f, 0.38f), Hazard = new Color(0.62f, 0.46f, 0.10f), Black = new Color(0.06f, 0.06f, 0.07f), Ice = new Color(0.40f, 0.55f, 0.66f);

        /// <summary>One wing of it, lying flat around the middle of its own.</summary>
        static void Lid(Pen pen, float wide, float deep_)
        {
            pen.Paint(Steel).Box(0f, 0.014f, 0f, wide, 0.028f, deep_);
            for (int i = 0; i < 5; i++) for (int k = 0; k < 4; k++) pen.Paint(Pen.Shade(Worn_, pen.Next(0.85f, 1.05f))).Box((i - 2f) / 5f * wide, 0.030f, (k - 1.5f) / 4f * deep_, wide * 0.10f, 0.006f, 0.022f);
            pen.Paint(Black).Ring(new Vector3(0f, 0.036f, deep_ * 0.33f), 0.045f, 0.062f, 0.014f, 16);
        }

        void Closes_()
        {
            Built("Trapdoor", pen =>
            {
                float x = (Well.x + Well.y) * 0.5f, z = (Well.z + Well.w) * 0.5f, w = Well.y - Well.x, d = Well.w - Well.z;
                pen.Paint(Black).Box(x, 0.005f, z, w + 0.10f, 0.012f, d + 0.10f);
                foreach (float s in new[] { -1f, 1f }) { pen.At(new Vector3(x + s * w * 0.25f, 0.004f, z)); Lid(pen, w * 0.5f - 0.015f, d); }
                pen.At(Vector3.zero);
                // The bolt across both wings
                pen.Paint(Worn_).Box(x, 0.050f, z, 0.62f, 0.028f, 0.05f).Paint(Black).Box(x - 0.24f, 0.050f, z, 0.05f, 0.045f, 0.10f).Box(x + 0.24f, 0.050f, z, 0.05f, 0.045f, 0.10f);
                foreach (float sx in new[] { -1f, 1f }) foreach (float sz in new[] { -1f, 1f }) pen.Paint(Black).Tube(new Vector3(x + sx * (w * 0.5f - 0.18f), 0.034f, z + sz * d * 0.5f), new Vector3(x + sx * (w * 0.5f - 0.02f), 0.034f, z + sz * d * 0.5f), 0.018f, 0.018f, 6);
            });
        }

        // ------------------------------------------------------------ Chapter III

        /// <summary>The same room, and it is not his any more.</summary>
        void Storms()
        {
            james.gameObject.SetActive(false);
            at = new Vector2(5.9f, 0f);
            heading = orbit = -90f;
            windTo = 0.10f;
            RenderSettings.ambientSkyColor = new Color(0.150f, 0.105f, 0.115f); RenderSettings.ambientEquatorColor = new Color(0.135f, 0.085f, 0.092f); RenderSettings.ambientGroundColor = new Color(0.095f, 0.050f, 0.054f);
            foreach (var l in room.GetComponentsInChildren<Light>(true))
            {
                if (l == heat || l == cold) continue;
                l.color = Color.Lerp(l.color, Red, 0.72f);
                l.intensity *= 0.55f;
                dimmed.Add(l);
            }
            foreach (var r in room.GetComponentsInChildren<Renderer>(true)) if (r.name.StartsWith("Glow_Lamp")) r.material.SetColor("_BaseColor", new Color(1.5f, 0.12f, 0.10f));
            Breaks();
            Built("Way down", Stairwell);
            Built("Banner", pen => { pen.On(new Vector3(1.55f, 2.62f, -2.84f), Vector3.right * 0.30f, Vector3.up * 0.30f, Vector3.forward * 0.30f); NightmareSets.DrawImperial(pen); });
            Built("Banner", pen => { pen.On(new Vector3(-0.17f, 2.62f, -1.9f), Vector3.forward * 0.27f, Vector3.up * 0.27f, Vector3.left * 0.27f); NightmareSets.DrawImperial(pen); });
            turning = VillainMenu.Lamp("Alarm", LightType.Spot, Red, false, room.transform);
            turning.transform.localPosition = new Vector3(3.2f, 2.5f, 0f); turning.spotAngle = 78f; turning.innerSpotAngle = 30f; turning.range = 14f; turning.intensity = 70f;
            deep = VillainMenu.Lamp("From below", LightType.Point, Red, false, room.transform);
            deep.transform.localPosition = new Vector3(-3.9f, -1.5f, 1.15f); deep.range = 8f; deep.intensity = 24f;
            // Somebody left a work lamp over the hole, so that nobody falls into it
            var over = VillainMenu.Lamp("Work lamp", LightType.Spot, new Color(1f, 0.90f, 0.78f), false, room.transform);
            over.spotAngle = 96f; over.innerSpotAngle = 50f;
            VillainMenu.Rim(over, new Vector3(-2.2f, 2.55f, 1.15f), new Vector3(-3.2f, -0.6f, 1.15f), 20f);
            ui.Tasks(("Enter the research station", true), ("Go down the stairwell", false));
        }

        IEnumerator StormIn()
        {
            shot = null; skip = false;
            fade = 1f; lids = lidsTo = 0f;
            player.gameObject.SetActive(true);
            ui.Walking(true);
            snap = true;
            busy = false;
            PlayOnce(alarm, 0.18f);
            FadeTo(0f, 1.6f);
            yield return new WaitForSeconds(1.2f);
            if (Failed) { Failed = false; ui.Notice("Side quest failed", "NYREXIA WILL NOT WAIT FOR YOU", 4.2f); yield return new WaitForSeconds(4.6f); }
            if (!leaving && !sinks) ui.Notice("The research station", "THE FLOOR IS OPEN", 4f);
        }

        /// <summary>By going in they have given up on Nyrexia. It is said once they are inside.</summary>
        public static bool Failed;

        /// <summary>Cuts the hole into the floor. The planks and everything else of the shell that lies there are clipped to its edge.</summary>
        void Breaks()
        {
            MeshFilter shell = null;
            foreach (var f in room.GetComponentsInChildren<MeshFilter>(true)) if (f.name == "Shell") shell = f;
            if (shell == null || !shell.sharedMesh.isReadable) { Debug.LogWarning("The floor of the research station cannot be cut: Station.fbx is not readable."); return; }
            var was = shell.sharedMesh;
            var to = shell.transform.localToWorldMatrix;
            Vector3[] points = was.vertices, normals = was.normals;
            Vector4[] tangents = was.tangents;
            Vector2[] uvs = was.uv;
            var world = new Vector3[points.Length];
            for (int i = 0; i < points.Length; i++) world[i] = to.MultiplyPoint3x4(points[i]);
            var p = new List<Vector3>(points); var n = new List<Vector3>(normals); var g = new List<Vector4>(tangents); var uv = new List<Vector2>(uvs);
            var at_ = new List<Vector3>(world);
            var all = new List<int>[was.subMeshCount];
            int Between(int a, int b, float t)
            {
                p.Add(Vector3.Lerp(p[a], p[b], t)); at_.Add(Vector3.Lerp(at_[a], at_[b], t));
                if (n.Count > a) n.Add(Vector3.Lerp(n[a], n[b], t).normalized);
                if (g.Count > a) { var q = Vector4.Lerp(g[a], g[b], t); q.w = g[a].w; g.Add(q); }
                if (uv.Count > a) uv.Add(Vector2.Lerp(uv[a], uv[b], t));
                return p.Count - 1;
            }
            // What of a polygon lies on one side of a line, and what on the other
            (List<int> in_, List<int> out_) Cut(List<int> poly, System.Func<Vector3, float> side)
            {
                List<int> a = new List<int>(), b = new List<int>();
                for (int i = 0; i < poly.Count; i++)
                {
                    int c = poly[i], d = poly[(i + 1) % poly.Count];
                    float u = side(at_[c]), v = side(at_[d]);
                    if (u >= 0f) a.Add(c); else b.Add(c);
                    if (u >= 0f == v >= 0f) continue;
                    int m = Between(c, d, u / (u - v));
                    a.Add(m); b.Add(m);
                }
                return (a, b);
            }
            var sides = new System.Func<Vector3, float>[] { q => q.x - Well.x, q => Well.y - q.x, q => q.z - Well.z, q => Well.w - q.z };
            for (int s = 0; s < all.Length; s++)
            {
                var into = all[s] = new List<int>();
                var had = was.GetTriangles(s);
                for (int i = 0; i < had.Length; i += 3)
                {
                    Vector3 a = world[had[i]], b = world[had[i + 1]], c = world[had[i + 2]];
                    bool near = Mathf.Max(a.y, Mathf.Max(b.y, c.y)) < 0.12f && Mathf.Max(a.x, Mathf.Max(b.x, c.x)) > Well.x && Mathf.Min(a.x, Mathf.Min(b.x, c.x)) < Well.y && Mathf.Max(a.z, Mathf.Max(b.z, c.z)) > Well.z && Mathf.Min(a.z, Mathf.Min(b.z, c.z)) < Well.w;
                    if (!near) { into.Add(had[i]); into.Add(had[i + 1]); into.Add(had[i + 2]); continue; }
                    var rest = new List<int> { had[i], had[i + 1], had[i + 2] };
                    foreach (var side in sides)
                    {
                        if (rest.Count < 3) break;
                        var (inner, outer) = Cut(rest, side);
                        for (int k = 1; k + 1 < outer.Count; k++) { into.Add(outer[0]); into.Add(outer[k]); into.Add(outer[k + 1]); }
                        rest = inner;
                    }
                }
            }
            var mesh = new Mesh { name = "Shell with a hole", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, subMeshCount = all.Length };
            mesh.SetVertices(p);
            if (n.Count == p.Count) mesh.SetNormals(n);
            if (g.Count == p.Count) mesh.SetTangents(g);
            if (uv.Count == p.Count) mesh.SetUVs(0, uv);
            for (int s = 0; s < all.Length; s++) mesh.SetTriangles(all[s], s);
            mesh.RecalculateBounds();
            shell.sharedMesh = mesh;
            shell.gameObject.AddComponent<Drawn>();
        }

        /// <summary>Steel at the top and bare ice further down, with light from somewhere below.</summary>
        static void Stairwell(Pen pen)
        {
            float x0 = Well.x, x1 = Well.y, z0 = Well.z, z1 = Well.w, mid = (z0 + z1) * 0.5f, wide = z1 - z0;
            const float Low = -2.8f, End = -9.5f;
            int steps = Mathf.RoundToInt((x1 - x0) / Tread);
            for (int i = 0; i < steps; i++)
            {
                float x = x1 - (i + 0.5f) * Tread, y = -(i + 1) * Rise;
                pen.Paint(Pen.Shade(Steel, i % 2 == 0 ? 1.7f : 1.9f)).Box(x, y - 0.03f, mid, Tread + 0.03f, 0.06f, wide - 0.10f);
                pen.Paint(Pen.Shade(Steel, 0.6f)).Box(x - Tread * 0.5f + 0.01f, y - Rise * 0.5f, mid, 0.02f, Rise, wide - 0.10f);
                pen.Paint(Pen.Shade(Hazard, 1.5f)).Box(x - Tread * 0.5f + 0.02f, y + 0.002f, mid, 0.05f, 0.010f, wide - 0.14f);
                // A small light at both ends of every other step
                if (i % 2 == 0) foreach (float s in new[] { -1f, 1f }) pen.Shine(new Color(1f, 0.62f, 0.34f)).Box(x, y + 0.07f, mid + s * (wide * 0.5f - 0.02f), 0.10f, 0.03f, 0.02f);
            }
            // The walls of the shaft, and the tunnel that goes on from its foot
            foreach (float s in new[] { -1f, 1f })
            {
                float z = s < 0f ? z0 : z1;
                void Wall(float a, float b, float low, float high, Color of)
                {
                    pen.Paint(of);
                    Vector3 p = new Vector3(a, low, z), q = new Vector3(a, high, z), r = new Vector3(b, high, z), o = new Vector3(b, low, z);
                    if (s < 0f) pen.Quad(p, o, r, q).Quad(p, q, r, o); else pen.Quad(p, q, r, o).Quad(p, o, r, q);
                }
                for (int i = 0; i < 5; i++) { float a = x0 + i * 0.5f; Wall(a, a + 0.5f, -0.95f, 0f, Pen.Shade(Steel, pen.Next(0.8f, 1f))); for (int k = 0; k < 3; k++) Wall(a, a + 0.5f, -0.95f - (k + 1) * 0.65f, -0.95f - k * 0.65f, Pen.Shade(Ice, pen.Next(0.8f, 1.1f))); }
                for (int i = 0; i < 8; i++) { float a = x0 - (i + 1) * 0.65f; Wall(a, a + 0.65f, Low, -0.25f, Pen.Shade(Ice, pen.Next(0.7f, 1f))); }
                pen.Shine(Red).Box((x0 + x1) * 0.5f, -1.02f, z - s * 0.012f, x1 - x0, 0.03f, 0.02f).Box((x0 + End) * 0.5f, -1.9f, z - s * 0.012f, x0 - End, 0.03f, 0.02f);
                // A rail to hold on to
                pen.Paint(Worn_).Tube(new Vector3(x1, 0.92f, z + s * 0.03f), new Vector3(x0, 0.92f, z + s * 0.03f), 0.018f, 0.018f, 8).Tube(new Vector3(x1, 0.48f, z + s * 0.03f), new Vector3(x0, 0.48f, z + s * 0.03f), 0.012f, 0.012f, 6);
                for (int i = 0; i < 4; i++) { float x = Mathf.Lerp(x1, x0, i / 3f); pen.Tube(new Vector3(x, 0f, z + s * 0.03f), new Vector3(x, 0.92f, z + s * 0.03f), 0.018f, 0.018f, 8); }
                for (int i = 0; i < 12; i++) pen.Paint(i % 2 == 0 ? Hazard : Black).Box(x0 + (i + 0.5f) * (x1 - x0) / 12f, 0.012f, z + s * 0.045f, (x1 - x0) / 12f, 0.026f, 0.07f);
            }
            pen.Paint(Pen.Shade(Ice, 0.4f)).Box((x0 + End) * 0.5f, Low, mid, x0 - End, 0.05f, wide).Paint(Pen.Shade(Ice, 0.3f)).Box((x0 + End) * 0.5f, -0.22f, mid, x0 - End, 0.05f, wide);
            pen.Paint(Black).Box(End, -1.5f, mid, 0.05f, 2.8f, wide);
            pen.Paint(Worn_).Tube(new Vector3(x0 - 0.03f, 0.92f, z0 - 0.03f), new Vector3(x0 - 0.03f, 0.92f, z1 + 0.03f), 0.018f, 0.018f, 8).Tube(new Vector3(x0 - 0.03f, 0.48f, z0 - 0.03f), new Vector3(x0 - 0.03f, 0.48f, z1 + 0.03f), 0.012f, 0.012f, 6);
            // One wing of what used to lie over it, torn off
            pen.Within(new Vector3(-3.15f, 0.02f, 2.52f), 6f);
            Lid(pen, 1.2f, 0.62f);
            pen.At(Vector3.zero);
        }

        /// <summary>The red light goes round, and something below breathes.</summary>
        void Flares(float dt)
        {
            float t = Time.time, calm = GameSettings.ReducedMotion ? 0.3f : 1f;
            turning.transform.localRotation = Quaternion.Euler(22f, t * 130f * calm, 0f);
            deep.intensity = 24f * (1f + 0.35f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(t * 4.4f)), 6f) + 0.08f * Mathf.Sin(t * 13f));
            heartRate = sinks ? 1.5f : (at - Top).magnitude < 3.2f ? 1.0f : 0f;
        }

        /// <summary>What can be done in there now. True when that is all of it.</summary>
        bool StormOffer(bool use)
        {
            if ((at - Top).magnitude < 0.95f) { ui.Prompt("Go down"); if (use) StartCoroutine(Descends()); return true; }
            if ((at - new Vector2(6.85f, 0f)).magnitude < 1.35f) { ui.Prompt("Go back outside"); if (use) StartCoroutine(Leave(Application.CanStreamedLevelBeLoaded(worldScene) ? worldScene : menuScene)); return true; }
            Spot best = null;
            foreach (var s in Spots) if (Now_.ContainsKey(s.id) && (s.at - at).magnitude < s.reach && (best == null || (s.at - at).magnitude < (best.at - at).magnitude)) best = s;
            ui.Prompt(best != null ? $"Inspect  \u00b7  {best.label}" : null);
            if (use && best != null) StartCoroutine(Looks(best));
            return true;
        }

        IEnumerator Looks(Spot spot)
        {
            busy = true;
            ui.Walking(false);
            yield return Say(spot.label.ToUpperInvariant(), Now_[spot.id], null);
            ui.Hush();
            ui.Walking(true);
            busy = false;
        }

        /// <summary>Step by step into the ice, until the picture is as dark as it is down there.</summary>
        IEnumerator Descends()
        {
            busy = leaving = sinks = true;
            ui.Walking(false);
            sunk = Top.x;
            float side = at.y, turned = heading;
            Film(t =>
            {
                float k = Mathf.SmoothStep(0f, 1f, t / 4.6f);
                var from = Vector3.Lerp(new Vector3(-0.62f, 1.95f, 0.35f), new Vector3(-1.55f, 1.35f, 0.98f), k);
                var to = player.Head.position + new Vector3(-0.35f, -0.15f, 0f);
                view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to - from));
                view.fieldOfView = Mathf.Lerp(56f, 48f, k);
            });
            for (float t = 0f; t < 5.4f; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                // First round to face it
                turned = Mathf.MoveTowardsAngle(turned, -90f, 260f * dt);
                if (t > 0.35f) sunk -= 0.78f * dt;
                float foot = sunk > Well.y ? 0f : Mathf.Max(-(Well.y - sunk) * Rise / Tread, -2.77f);
                player.ground = new Vector3(sunk, foot, Mathf.Lerp(side, 1.15f, Mathf.Clamp01(t * 1.6f)));
                player.yaw = turned;
                player.pace = t > 0.35f ? 0.95f : 0f;
                player.hunch = 9f; player.headPitch = 12f;
                player.Pose(dt);
                if (player.Stepped) PlayOnce(step, 0.16f);
                if (t > 3.6f) FadeTo(1f, 1.5f);
                yield return null;
            }
            yield return new WaitForSeconds(0.4f);
            if (!rehearsal) SaveSystem.Write(save);
            SpaceDirector.Below = !rehearsal;
#if UNITY_EDITOR
            if (rehearsal) UnityEditor.SessionState.SetString(SpaceDirector.MountainAt, "james");
#endif
            yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(SpaceDirector.Here);
        }
    }
}
