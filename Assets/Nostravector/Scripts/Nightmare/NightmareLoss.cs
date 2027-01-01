using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The places of the end of the Nostra. "blackbridge" is the bridge of the ship that waited for her, with Darius Ancin before the window: the
    /// words and the room are from Nostra Tactics 2. "landfall" is where the escape pod came down, under a low sun, as in the browser game: the
    /// wreck is at -z, and whoever comes for the wanderer comes out of the light at +z. "void" is nothing at all.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string BlackBridge = "blackbridge", Landfall = "landfall", Void = "void", Unlit = "black";

        static readonly Mood
            Plotting = new Mood
            {
                sky = new Color(0.085f, 0.070f, 0.082f), middle = new Color(0.080f, 0.054f, 0.062f), ground = new Color(0.050f, 0.026f, 0.028f),
                key = new Color(1f, 0.84f, 0.76f), rim = new Color(0.52f, 0.68f, 1f), other = new Color(1f, 0.24f, 0.16f), power = 0.72f, rims = 46f, stars = 1.5f
            },
            Setting = new Mood
            {
                sky = new Color(0.235f, 0.150f, 0.120f), middle = new Color(0.240f, 0.130f, 0.080f), ground = new Color(0.105f, 0.055f, 0.036f),
                key = new Color(1f, 0.74f, 0.48f), rim = new Color(1f, 0.60f, 0.28f), other = new Color(1f, 0.44f, 0.22f), power = 1.05f, rims = 62f
            },
            Blackness = new Mood { key = Color.black, rim = Color.black, other = Color.black };

        static Mood MoodOfLoss(string set) => set switch { BlackBridge => Plotting, Landfall => Setting, Void or Unlit => Blackness, ZarkThrone => Damned, Needle => Devout, _ => MoodOfCarax(set) ?? MoodOfTamez(set) };

        static bool DrawLoss(Pen pen, string set)
        {
            if (set == BlackBridge) DrawBlackBridge(pen);
            else if (set == Landfall) DrawLandfall(pen);
            else if (set == ZarkThrone) BastionHall.Draw(pen);
            else if (set == Needle) DrawNeedle(pen);
            else if (DrawToCarax(pen, set)) return true;
            else if (set != Void && set != Unlit) return DrawTamez(pen, set);
            return true;
        }

        // ------------------------------------------------------------ his bridge

        /// <summary>Eleven metres wide and nine deep. The window is at -z.</summary>
        static void DrawBlackBridge(Pen pen)
        {
            Color floor = Items.Hex(0x1A1A20), wall = Items.Hex(0x1D1C22), frame = Items.Hex(0x0E0E12), steel = Items.Hex(0x3A3B45), red = new Color(1f, 0.13f, 0.08f), screen = new Color(0.62f, 0.07f, 0.05f);
            const float W = 5.6f, H = 4.1f, B = -4.6f, F = 5.2f;
            for (int x = -4; x < 4; x++) for (int z = 0; z < 7; z++) pen.Paint(Pen.Shade(floor, pen.Next(0.74f, 1.10f))).Box(new Vector3(x * 1.42f + 0.71f, -0.1f, B + 0.7f + z * 1.42f), new Vector3(1.38f, 0.2f, 1.38f), 0.985f);
            pen.Paint(frame).Box(new Vector3(0f, H + 0.12f, 0.3f), new Vector3(W * 2f + 0.6f, 0.24f, F - B + 0.6f)).Box(new Vector3(0f, H * 0.5f, F + 0.1f), new Vector3(W * 2f, H, 0.2f));
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(wall).Box(new Vector3(s * (W + 0.12f), H * 0.5f, 0.3f), new Vector3(0.24f, H, F - B + 0.6f));
                foreach (float z in new[] { -2.7f, 0.2f, 3.1f }) pen.Paint(frame).Box(new Vector3(s * (W - 0.18f), H * 0.5f, z), new Vector3(0.42f, H, 0.62f), 0.94f).Shine(red).Box(new Vector3(s * (W - 0.41f), H * 0.5f, z), new Vector3(0.03f, H - 0.9f, 0.07f));
                pen.Shine(Pen.Shade(red, 0.7f)).Box(new Vector3(s * 4.0f, 0.012f, 0.6f), new Vector3(0.05f, 0.02f, 8.2f));
                // Two desks at the window, with nobody at them
                pen.Paint(wall).Block(new Vector3(s * 3.5f - 1.0f, 0f, -3.6f), new Vector3(s * 3.5f + 1.0f, 0f, -3.6f), new Vector3(s * 3.5f + 1.0f, 0f, -2.7f), new Vector3(s * 3.5f - 1.0f, 0f, -2.7f),
                    new Vector3(s * 3.5f - 1.0f, 1.16f, -3.6f), new Vector3(s * 3.5f + 1.0f, 1.16f, -3.6f), new Vector3(s * 3.5f + 1.0f, 0.86f, -2.5f), new Vector3(s * 3.5f - 1.0f, 0.86f, -2.5f));
                var had = pen.Frame;
                pen.Within(new Vector3(s * 3.5f, 1.03f, -3.02f), Vector3.right, new Vector3(0f, 0.262f, -0.965f), new Vector3(0f, 0.965f, 0.262f));
                pen.Shine(Pen.Shade(screen, 0.55f)).Box(new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.74f, 0.02f)).Shine(red);
                for (int i = 0; i < 7; i++) pen.Box(new Vector3(-0.68f + i * 0.10f, -0.32f + 0.03f * ((i * 5) % 7) * 2f, 0.02f), new Vector3(0.05f, 0.06f + 0.07f * ((i * 3) % 5), 0.01f));
                pen.Within(new Vector3(0.42f, 0f, 0.02f), Vector3.right, Vector3.forward, -Vector3.up);
                pen.Ring(Vector3.zero, 0.25f, 0.27f, 0.01f, 24).Ring(Vector3.zero, 0.13f, 0.145f, 0.01f, 20);
                pen.Frame = had;
                pen.Paint(wall).Box(new Vector3(s * (W - 0.75f), H * 0.5f, B), new Vector3(1.5f, H, 0.4f));
                // The struts of the window lean in
                pen.Paint(frame).Tube(new Vector3(s * 1.05f, 0.6f, B), new Vector3(s * 1.85f, H - 0.4f, B), 0.09f, 0.09f, 6);
            }
            pen.Paint(wall).Box(new Vector3(0f, 0.33f, B), new Vector3(W * 2f, 0.66f, 0.4f)).Box(new Vector3(0f, H - 0.2f, B), new Vector3(W * 2f, 0.5f, 0.4f));
            pen.Shine(red).Box(new Vector3(0f, 0.69f, B + 0.18f), new Vector3(8.1f, 0.03f, 0.06f)).Box(new Vector3(0f, H - 0.47f, B + 0.18f), new Vector3(8.1f, 0.03f, 0.06f));
            pen.Paint(steel).Tube(new Vector3(-3.9f, 0.96f, B + 0.42f), new Vector3(3.9f, 0.96f, B + 0.42f), 0.035f, 0.035f, 8);
            foreach (float x in new[] { -3.9f, -1.3f, 1.3f, 3.9f }) pen.Tube(new Vector3(x, 0f, B + 0.42f), new Vector3(x, 0.96f, B + 0.42f), 0.03f, 0.03f, 6);
            pen.Shine(red).Ring(new Vector3(0f, 0.012f, 0f), 1.42f, 1.47f, 0.02f, 48).Shine(Pen.Shade(red, 0.5f)).Ring(new Vector3(0f, 0.012f, 0f), 1.62f, 1.635f, 0.02f, 48);
        }

        // ------------------------------------------------------------ where the pod came down

        static readonly Vector3 CrashAt = new Vector3(-1.9f, 0f, -4.4f);

        static float Furrowed(float x, float z)
        {
            float far = Mathf.Clamp01((new Vector2(x, z - 6f).magnitude - 11f) / 26f), h = far * (1.9f * Mathf.PerlinNoise(x * 0.040f + 3f, z * 0.040f + 7f) + 0.4f * Mathf.PerlinNoise(x * 0.17f, z * 0.17f + 2f) - 0.62f);
            // Nothing stands between them and the light
            h *= Mathf.Lerp(0.16f, 1f, Mathf.Clamp01((Mathf.Abs(x) - 6f) / 16f + (z < 0f ? 1f : 0f)));
            // The furrow it ploughed, and what it threw up on both sides
            float from = CrashAt.z - z, off = Mathf.Abs(x - CrashAt.x + 0.10f * from);
            if (from > -2.5f && from < 44f) { float deep = Mathf.Clamp01((from + 2.5f) / 4f) * Mathf.Clamp01((44f - from) / 20f); h += deep * (-0.95f * Mathf.Exp(-off * off / 2.2f) + 0.62f * Mathf.Exp(-(off - 2.7f) * (off - 2.7f) / 0.9f)); }
            return h - 0.02f;
        }

        static void DrawLandfall(Pen pen)
        {
            Color sand = Items.Hex(0x8E6A50), stone = Items.Hex(0x4E3C33), soot = Items.Hex(0x1A1412);
            Ground(pen, sand, Furrowed, 1.6f, 48, 0.10f);
            for (int i = 0; i < 230; i++)
            {
                float x = pen.Next(-70f, 70f), z = pen.Next(-60f, 74f), r = 0.07f + 2.0f * Mathf.Pow(pen.Next(), 5.5f);
                if (new Vector2(x, z - 2f).magnitude < 6.5f && r > 0.16f || Mathf.Abs(x) < 4.5f && z > 0f && r > 0.12f || (new Vector2(x - CrashAt.x, z - CrashAt.z)).magnitude < 4f) continue;
                Worn(pen, stone, 0.2f).Boulder(new Vector3(x, Furrowed(x, z) + r * 0.12f, z), new Vector3(r * 2.2f, r * 1.3f, r * 1.9f), 0.26f);
            }
            // The scorch mark, and pieces of white all along the furrow
            for (int i = 0; i < 46; i++) { float a = i * 2.4f, r = 0.5f * Mathf.Sqrt(i) + 0.4f; var at = CrashAt + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r * 1.2f); at.y = Furrowed(at.x, at.z) + 0.03f; pen.Paint(Pen.Shade(soot, pen.Next(0.7f, 1.5f))).Boulder(at, new Vector3(pen.Next(0.5f, 1.1f), 0.10f, pen.Next(0.5f, 1.1f)), 0.3f); }
            for (int i = 0; i < 22; i++) { float back = pen.Next(2f, 30f), x = CrashAt.x - 0.1f * back + pen.Next(-3.6f, 3.6f), z = CrashAt.z - back; float w = pen.Next(0.12f, 0.5f); pen.Paint(Pen.Shade(EscapePod.White, pen.Next(0.4f, 0.8f))).Box(new Vector3(x, Furrowed(x, z) + w * 0.3f, z), new Vector3(w, w * pen.Next(0.15f, 0.7f), w * pen.Next(0.6f, 1.6f)), 0.8f); }
            // It lies nose down, on its side a little
            var had = pen.Frame;
            var turn = Quaternion.Euler(13f, -24f, 17f);
            pen.On(CrashAt + new Vector3(0f, -0.62f, 0f), turn * Vector3.right, turn * Vector3.up, turn * Vector3.forward);
            EscapePod.Draw(pen, true);
            pen.Frame = had;
        }

        // ------------------------------------------------------------ and what lives in them

        static void Losses(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            if (set == BlackBridge)
            {
                Sky(root, (0f, 0x05050A), (0.40f, 0x0A0B16), (0.50f, 0x14192A), (0.58f, 0x101226), (0.72f, 0x090A16), (1f, 0x040408));
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 4.6f, 2.2f, -0.4f), new Color(1f, 0.16f, 0.10f), 7f, 9f, 0.05f);
                Flicker.Begin(root, new Vector3(0f, 3.4f, 2.4f), new Color(1f, 0.80f, 0.70f), 5f, 8f, 0.02f);
                Flicker.Begin(root, new Vector3(0f, 2.6f, -4.2f), new Color(0.42f, 0.58f, 1f), 6f, 7f, 0.02f);
                PodLight.Begin(root);
                return;
            }
            if (set == ZarkThrone) { Reigns(root); return; }
            if (set == Needle) { Prays_there(root); return; }
            if (set is CoreFlight_ or JewelBridge) { Heads_for(root, set); return; }
            Rims_(root, set);
            if (set != Landfall) return;
            Sky(root, (0f, 0x3A1E14), (0.5f, 0xF0924A), (0.515f, 0xE07E3E), (0.55f, 0xB45A34), (0.64f, 0x74402F), (0.80f, 0x3A2630), (1f, 0x1C1622));
            Sun(root, new Vector3(3f, 7.5f, 150f), 46f);
            Glow(root, new Color(1f, 0.58f, 0.28f), 34f, 0.5f);
            Motes.Begin(root, new Color(0.86f, 0.52f, 0.30f), few ? 100 : 380, "Dust in the light").Drift(few ? 100 : 380, new Bounds(new Vector3(0f, 2.4f, 8f), new Vector3(32f, 5f, 44f)), 0.2f, new Vector3(-0.5f, 0f, -0.4f));
            Flicker.Begin(root, CrashAt + new Vector3(1.6f, 0.9f, 1.2f), new Color(1f, 0.46f, 0.16f), 9f, 9f, 0.35f);
            Smoke.Begin(root, CrashAt + new Vector3(-0.4f, 1.7f, -1.6f), few ? 22 : 44);
        }
    }

    /// <summary>What is still out there: a small light that gets smaller.</summary>
    public class PodLight : MonoBehaviour
    {
        Streak ball, halo;
        float born;

        public static void Begin(Transform root)
        {
            var a = new GameObject("The pod").AddComponent<PodLight>();
            a.transform.SetParent(root, false);
            a.ball = Streak.Begin(a.transform, Color.white, Streak.Kind.Ball, "The pod");
            a.halo = Streak.Begin(a.transform, EscapePod.Flame, Streak.Kind.Ball, "Its thrusters");
            a.born = Time.time;
        }

        void LateUpdate()
        {
            float t = Time.time - born;
            var at = transform.TransformPoint(new Vector3(-13f + t * 0.16f, 5.2f + t * 0.02f, -46f - t * 0.3f));
            ball.Around(at, 0.26f, 1.3f);
            halo.Around(at, 0.95f, 0.45f + 0.1f * Mathf.Sin(Time.time * 9f));
        }
    }

    /// <summary>Dark smoke that leans with the wind: soft puffs which turn to the camera, by themselves (NVSmoke.shader).</summary>
    public class Smoke : MonoBehaviour
    {
        Mesh mesh;
        Vector3 at;
        int many;
        Vector3[] points;
        Vector2[] sizes;
        Color[] colours;

        public static void Begin(Transform root, Vector3 at, int many)
        {
            var o = new GameObject("Smoke", typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(root, false);
            var s = o.AddComponent<Smoke>();
            s.at = at; s.many = many;
            s.points = new Vector3[many * 4]; s.sizes = new Vector2[many * 4]; s.colours = new Color[many * 4];
            var corners = new Vector2[many * 4];
            var triangles = new int[many * 6];
            for (int i = 0; i < many; i++)
            {
                for (int k = 0; k < 4; k++) corners[i * 4 + k] = new Vector2(k is 1 or 2 ? 1f : 0f, k > 1 ? 1f : 0f);
                for (int k = 0; k < 6; k++) triangles[i * 6 + k] = i * 4 + (k < 3 ? k : k == 3 ? 0 : k - 2);
            }
            s.mesh = new Mesh { name = "Smoke" };
            s.mesh.MarkDynamic();
            s.mesh.vertices = s.points;
            s.mesh.uv = corners;
            s.mesh.triangles = triangles;
            s.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 400f);
            o.GetComponent<MeshFilter>().sharedMesh = s.mesh;
            var view = o.GetComponent<MeshRenderer>();
            view.sharedMaterial = Resources.Load<Material>("Nightmare/Smoke");
            view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            s.Update();
        }

        void Update()
        {
            float now = Time.time * 0.055f;
            for (int i = 0; i < many; i++)
            {
                // The oldest are the furthest away and come first
                float u = (many - 1 - i + Mathf.Repeat(now * many, 1f)) / many;
                int which = i + Mathf.FloorToInt(now * many);
                float wave = Mathf.Sin(which * 2.4f), other = Mathf.Cos(which * 1.7f);
                var c = at + new Vector3(-8f * u * u + 0.9f * wave * u, 11f * Mathf.Pow(u, 0.85f), -4f * u * u + 0.8f * other * u);
                var tint = Color.Lerp(new Color(0.030f, 0.022f, 0.019f), new Color(0.17f, 0.095f, 0.068f), u);
                tint.a = 0.80f * Mathf.Clamp01(u * 9f) * Mathf.Pow(1f - u, 1.25f);
                var size = new Vector2(0.42f + 3.0f * u, which % 97);
                for (int k = 0; k < 4; k++) { points[i * 4 + k] = c; colours[i * 4 + k] = tint; sizes[i * 4 + k] = size; }
            }
            mesh.vertices = points;
            mesh.colors = colours;
            mesh.uv2 = sizes;
        }

        void OnDestroy() => Destroy(mesh);
    }

    public partial class NightmareDirector
    {
        /// <summary>How much of the colour is left, for a film in which it drains away.</summary>
        float pale, paleTo, paleIn, gilds, gilded;
        bool drains;

        void Pales(float dt)
        {
            map?.Tick(dt);
            if (gilds > 0f)
            {
                gilds += dt;
                red = Mathf.Max(red, Mathf.SmoothStep(0f, 1f, gilds / 1.7f));
                flash = new Color(1f, 0.90f, 0.70f);
                if (gilds > gilded) gilds = 0f;
            }
            if (!drains || grade == null) return;
            pale = Mathf.MoveTowards(pale, paleTo, dt / Mathf.Max(paleIn, 0.01f) * 100f);
            grade.saturation.Override(pale);
        }

        /// <summary>
        /// "drain", so many seconds for a hundred parts of the colour, down to -x; "dark" and "dawn", when the picture goes and comes back in so many
        /// seconds; "stops", when a heart does; and "gold", when everything is light. "map" is for the two years: the step of SleptMap.cs that is in x.
        /// </summary>
        bool Fades_(NightmareFile.Act act)
        {
            switch (act.act)
            {
                case "drain":
                    if (!drains) { drains = true; pale = file.faded; }
                    paleTo = -act.x; paleIn = act.seconds;
                    return true;
                case "dark": Fade(1f, act.seconds); return true;
                case "dawn": Fade(0f, act.seconds); return true;
                case "stops": heartRate = 0.0001f; nextBeat = 1e6f; return true;
                case "map": map?.Step((int)act.x); return true;
                case "gold": gilds = 0.001f; gilded = act.seconds; return true;
                default: return false;
            }
        }
    }
}
