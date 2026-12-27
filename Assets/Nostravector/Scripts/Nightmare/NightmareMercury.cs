using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The places of the end of the War of Restoration. "command" is Thomas Hawthorne's hall on Mercury, where he hears that Janira Prime is
    /// lost and that his own generals have left him; "nox" is the yard of their base on Venus. "mercury" is the plain he runs across, with
    /// the Sun behind whoever follows him at +z and the door of the bunker at -z, and "bunker" is what is behind that door. The words and
    /// the way it goes are from the browser game, and Nox Imperia from the first version of it.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Command = "command", Nox = "nox", Mercury = "mercury", Bunker_ = "bunker";
        /// <summary>The front of the bunker on the plain, and the door seen from inside.</summary>
        public const float FrontAt = -29.8f, Inside = 2.15f;

        static readonly Mood
            Raging = new Mood
            {
                sky = new Color(0.115f, 0.070f, 0.070f), middle = new Color(0.120f, 0.058f, 0.050f), ground = new Color(0.060f, 0.026f, 0.022f),
                key = new Color(1f, 0.80f, 0.68f), rim = new Color(1f, 0.30f, 0.18f), other = new Color(1f, 0.62f, 0.34f), power = 1.0f, rims = 58f
            },
            Painted = new Mood
            {
                sky = new Color(0.300f, 0.215f, 0.125f), middle = new Color(0.270f, 0.180f, 0.095f), ground = new Color(0.150f, 0.090f, 0.045f),
                key = new Color(1f, 0.86f, 0.66f), rim = new Color(0.34f, 0.72f, 1f), other = new Color(1f, 0.70f, 0.36f), power = 1.15f, rims = 52f
            },
            Scorched = new Mood
            {
                sky = new Color(0.060f, 0.055f, 0.060f), middle = new Color(0.115f, 0.086f, 0.066f), ground = new Color(0.120f, 0.088f, 0.064f),
                key = new Color(1f, 0.88f, 0.74f), rim = new Color(1f, 0.74f, 0.42f), other = new Color(1f, 0.52f, 0.26f), power = 0.85f, rims = 74f, stars = 1.2f
            },
            Failing = new Mood
            {
                sky = new Color(0.078f, 0.040f, 0.038f), middle = new Color(0.082f, 0.034f, 0.030f), ground = new Color(0.040f, 0.014f, 0.012f),
                key = new Color(1f, 0.74f, 0.62f), rim = new Color(1f, 0.16f, 0.10f), other = new Color(1f, 0.28f, 0.14f), power = 0.62f, rims = 44f
            };

        static Mood MoodOfWar(string set) => set switch { Command => Raging, Nox => Painted, Mercury => Scorched, Bunker_ => Failing, _ => MoodOfLoss(set) };

        static bool DrawEnd(Pen pen, string set)
        {
            switch (set)
            {
                case Command: DrawCommand(pen); return true;
                case Nox: DrawYard(pen); return true;
                case Mercury: DrawPlain(pen); return true;
                case Bunker_: DrawBunker(pen); return true;
                default: return DrawLoss(pen, set);
            }
        }

        // ------------------------------------------------------------ his hall

        /// <summary>A long black hall. His chair stands on five steps at -z in front of a window with the Sun in it, and the way in is at +z.</summary>
        static void DrawCommand(Pen pen)
        {
            Color black = Items.Hex(0x15151B), plate = Items.Hex(0x25262E), steel = Items.Hex(0x43454F), carpet = Items.Hex(0x5A0C14), red = new Color(1f, 0.18f, 0.12f), gold = Items.Hex(0x8A6A34);
            const float W = 11f, H = 13f, Back = -17f, Out = 24f;
            for (int x = -5; x < 5; x++) for (int z = -8; z < 12; z++) pen.Paint(Pen.Shade(plate, pen.Next(0.72f, 0.92f))).Box(new Vector3(x * 2.2f + 1.1f, -0.1f, z * 2.1f), new Vector3(2.14f, 0.2f, 2.04f), 0.985f);
            pen.Paint(carpet).Box(new Vector3(0f, 0.012f, 6f), new Vector3(3.2f, 0.03f, 36f)).Paint(gold).Box(new Vector3(-1.62f, 0.02f, 6f), new Vector3(0.08f, 0.04f, 36f)).Box(new Vector3(1.62f, 0.02f, 6f), new Vector3(0.08f, 0.04f, 36f));
            // The steps, and his chair on them
            for (int i = 0; i < 5; i++) pen.Paint(Pen.Shade(black, 1f + 0.1f * i)).Box(new Vector3(0f, 0.09f + i * 0.18f, -11.4f - i * 0.45f), new Vector3(9f - i * 0.7f, 0.18f, 5.6f - i * 0.9f));
            pen.Paint(black).Box(new Vector3(0f, 1.45f, -13.6f), new Vector3(1.9f, 1.1f, 1.7f), 0.94f).Box(new Vector3(0f, 3.4f, -14.35f), new Vector3(2.1f, 4.4f, 0.42f), 0.72f).Paint(carpet).Box(new Vector3(0f, 2.05f, -13.5f), new Vector3(1.36f, 0.16f, 1.4f)).Box(new Vector3(0f, 3.3f, -14.10f), new Vector3(1.26f, 2.5f, 0.12f), 0.8f);
            foreach (int s in new[] { -1, 1 }) pen.Paint(black).Box(new Vector3(s * 1.08f, 2.35f, -13.4f), new Vector3(0.32f, 0.7f, 1.7f), 0.9f).Shine(red).Box(new Vector3(s * 1.08f, 2.72f, -13.4f), new Vector3(0.10f, 0.03f, 1.3f));
            pen.Shine(red).Box(new Vector3(0f, 5.2f, -14.12f), new Vector3(0.34f, 0.34f, 0.06f));
            // The walls with their pillars, and the frame of the window
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(black).Box(new Vector3(s * (W + 0.3f), H * 0.5f, 3.5f), new Vector3(0.6f, H, 42f));
                for (float z = -13f; z < Out; z += 6f)
                {
                    pen.Paint(plate).Box(new Vector3(s * (W - 0.55f), H * 0.5f, z), new Vector3(1.3f, H, 1.5f), 0.92f).Paint(steel).Box(new Vector3(s * (W - 1.25f), H * 0.5f, z), new Vector3(0.12f, H - 1f, 0.4f)).Shine(red).Box(new Vector3(s * (W - 1.33f), 2.6f, z), new Vector3(0.05f, 3.6f, 0.12f));
                    if (z > Out - 7f) continue;
                    var had = pen.Frame;
                    pen.Within(new Vector3(s * (W - 0.12f), 10.4f, z + 3f), new Vector3(0f, 0f, -s), Vector3.up, new Vector3(-s, 0f, 0f));
                    DrawImperial(pen);
                    pen.Frame = had;
                }
                pen.Paint(black).Box(new Vector3(s * 9.2f, H * 0.5f, Back), new Vector3(4.4f, H, 0.8f));
            }
            pen.Paint(black).Box(new Vector3(0f, 0.9f, Back), new Vector3(14.4f, 1.8f, 0.8f)).Box(new Vector3(0f, H - 1.0f, Back), new Vector3(14.4f, 2f, 0.8f));
            for (int i = -2; i <= 2; i++) pen.Paint(steel).Box(new Vector3(i * 2.9f, H * 0.5f, Back), new Vector3(0.22f, H, 0.5f));
            pen.Paint(steel).Box(new Vector3(0f, 6.2f, Back), new Vector3(14.4f, 0.2f, 0.5f));
            pen.Paint(Pen.Shade(black, 0.7f)).Box(new Vector3(0f, H + 0.2f, 3.5f), new Vector3(W * 2f + 1f, 0.4f, 42f)).Box(new Vector3(0f, H * 0.5f, Out), new Vector3(W * 2f, H, 0.5f));
            for (float z = -10f; z < Out; z += 6f) pen.Paint(plate).Box(new Vector3(0f, H - 0.35f, z), new Vector3(W * 2f, 0.7f, 0.9f)).Shine(red).Box(new Vector3(0f, H - 0.72f, z), new Vector3(W * 1.5f, 0.05f, 0.12f));
            // The table where they were winning the war
            var at = Table;
            pen.Paint(black).Tube(at, at + new Vector3(0f, 0.92f, 0f), 1.3f, 1.55f, 16).Paint(steel).Tube(at + new Vector3(0f, 0.92f, 0f), at + new Vector3(0f, 1.0f, 0f), 1.75f, 1.75f, 20);
            pen.Shine(red).Ring(at + new Vector3(0f, 1.02f, 0f), 1.45f, 1.53f, 0.03f, 32).Shine(Pen.Shade(red, 0.55f)).Dome(at + new Vector3(0f, 2.0f, 0f), Vector3.one * 0.52f, -1f, 1f, 16, 8).Ring(at + new Vector3(0f, 2.0f, 0f), 0.78f, 0.81f, 0.02f, 32);
            for (int i = 0; i < 9; i++) { float a = i * 0.7f; pen.Shine(i % 3 == 0 ? new Color(0.35f, 0.76f, 1f) : red).Box(at + new Vector3(Mathf.Cos(a) * (0.9f + 0.05f * i), 1.7f + 0.09f * i, Mathf.Sin(a) * (0.9f + 0.05f * i)), new Vector3(0.07f, 0.04f, 0.13f)); }
        }
        /// <summary>To the side of the carpet, and out of the way of the cameras.</summary>
        static readonly Vector3 Table = new Vector3(-4.6f, 0f, -3.4f);

        // ------------------------------------------------------------ Venus

        /// <summary>The middle of the base (Fort.cs), with everything in it painted over.</summary>
        static void DrawYard(Pen pen)
        {
            Color ground = Items.Hex(0x8A6434);
            Ground(pen, ground, (x, z) => { float r = new Vector2(x, z).magnitude; return -0.03f + Mathf.Clamp01((r - 36f) / 50f) * 2.4f * Mathf.PerlinNoise(x * 0.05f + 4f, z * 0.05f + 9f); }, 5f, 26, 0.10f);
            Fort.For(Bastion.Venus, () =>
            {
                Fort.Draw(pen, false);
                Fort.Ship(pen, new Vector3(-32f, 40f, -58f), 24f, 1.8f);
                Fort.Ship(pen, new Vector3(38f, 54f, -76f), -18f, 2.2f);
                Fort.Ship(pen, new Vector3(4f, 70f, -120f), 4f, 2.6f);
            });
            pen.At(Vector3.zero);
            // The pots and the brushes, and one of his banners that nobody has got to yet
            foreach (var (x, z) in new[] { (-3.4f, 2.4f), (-3.0f, 2.9f), (3.8f, -1.2f) }) pen.Paint(Items.Hex(0x3A3C42)).Tube(new Vector3(x, 0f, z), new Vector3(x, 0.34f, z), 0.17f, 0.19f, 10).Shine(new Color(0.10f, 0.32f, 0.62f)).Tube(new Vector3(x, 0.34f, z), new Vector3(x, 0.35f, z), 0.16f, 0.16f, 10);
            pen.Paint(Items.Hex(0x6A0E18)).Box(new Vector3(-4.6f, 0.06f, 1.4f), new Vector3(2.4f, 0.10f, 1.5f), 0.9f).Paint(Items.Hex(0x120305)).Box(new Vector3(-4.6f, 0.12f, 1.4f), new Vector3(0.9f, 0.04f, 0.9f), 0.5f);
        }

        // ------------------------------------------------------------ Mercury

        static float Craters(float x, float z)
        {
            float far = Mathf.Clamp01((Mathf.Abs(x) - 5f) / 26f), h = far * (1.6f * Mathf.PerlinNoise(x * 0.045f + 8f, z * 0.045f + 2f) + 0.35f * Mathf.PerlinNoise(x * 0.21f, z * 0.21f + 5f) - 0.55f);
            // The ridge where somebody stands and watches
            h += 3.4f * Mathf.Exp(-((x - 17f) * (x - 17f) + (z + 25f) * (z + 25f)) / 46f);
            return h - 0.02f;
        }

        static void DrawPlain(Pen pen)
        {
            Color dust = Items.Hex(0x6E6258), stone = Items.Hex(0x453C36), black = Items.Hex(0x15161B), plate = Items.Hex(0x2A2B33), red = new Color(1f, 0.16f, 0.10f);
            Ground(pen, dust, Craters, 4.4f, 40, 0.14f);
            for (int i = 0; i < 330; i++)
            {
                float x = pen.Next(-120f, 120f), z = pen.Next(-90f, 130f), r = 0.12f + 2.8f * Mathf.Pow(pen.Next(), 5f);
                if (Mathf.Abs(x) < 6.6f && (r > 0.3f || Mathf.Abs(x) < 2.6f) && z < 60f || Mathf.Abs(x) < 26f && r > 1.1f && z > 20f || (new Vector2(x - 17f, z + 25f)).magnitude < 5f || Mathf.Abs(x) < 10f && z < -20f && z > -40f) continue;
                Worn(pen, stone, 0.2f).Boulder(new Vector3(x, Craters(x, z) + r * 0.15f, z), new Vector3(r * 2.2f, r * 1.4f, r * 1.9f), 0.26f);
            }
            // The bunker: a slab half in the ground, with one door and red light behind the crack of it
            float f = FrontAt;
            pen.Paint(black).Box(new Vector3(0f, 2.3f, f - 5f), new Vector3(17f, 5.2f, 10f), 0.80f).Paint(plate).Box(new Vector3(0f, 1.95f, f + 0.15f), new Vector3(5.6f, 4.1f, 1.0f), 0.94f).Box(new Vector3(0f, 5.0f, f - 5f), new Vector3(10f, 0.7f, 7f), 0.9f);
            pen.Paint(Items.Hex(0x060203)).Box(new Vector3(0f, 1.6f, f + 0.66f), new Vector3(2.5f, 3.2f, 0.06f)).Shine(Pen.Shade(red, 0.30f)).Box(new Vector3(0f, 1.6f, f + 0.70f), new Vector3(2.2f, 3.0f, 0.03f));
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(black).Box(new Vector3(s * 1.5f, 1.8f, f + 0.8f), new Vector3(0.5f, 3.6f, 0.5f), 0.95f).Shine(red).Box(new Vector3(s * 1.5f, 3.75f, f + 0.8f), new Vector3(0.34f, 0.20f, 0.34f));
                pen.Paint(plate).Box(new Vector3(s * 6.3f, 1.0f, f + 1.6f), new Vector3(2.6f, 1.9f, 1.2f), 0.86f);
            }
            pen.Shine(red).Box(new Vector3(0f, 3.62f, f + 0.72f), new Vector3(2.4f, 0.08f, 0.06f));
            pen.Paint(Items.Hex(0x4A4C57)).Tube(new Vector3(4.2f, 5f, f - 6f), new Vector3(4.2f, 10.5f, f - 6f), 0.12f, 0.05f, 6).Shine(red).Box(new Vector3(4.2f, 10.6f, f - 6f), Vector3.one * 0.2f);
            // What is left of his base, further back than he has run
            pen.At(new Vector3(-54f, Craters(-54f, 62f), 62f), 40f);
            Fort.Draw(pen, false);
            pen.At(Vector3.zero);
        }

        // ------------------------------------------------------------ and what is behind the door

        /// <summary>Twelve metres wide and five high. The door is at +z, and there is nothing at the other end but the wall.</summary>
        static void DrawBunker(Pen pen)
        {
            Color wall = Items.Hex(0x33343B), plate = Items.Hex(0x24252B), floor = Items.Hex(0x2B2A2E), steel = Items.Hex(0x50525C), black = Items.Hex(0x101116), red = new Color(1f, 0.14f, 0.08f);
            const float W = 6.1f, H = 4.9f, Far = -8.6f, D = Inside;
            for (int x = -3; x < 3; x++) for (int z = 0; z < 6; z++) pen.Paint(Pen.Shade(floor, pen.Next(0.80f, 1.12f))).Box(new Vector3(x * 2.05f + 1.02f, -0.1f, Far + 0.95f + z * 1.85f), new Vector3(2.0f, 0.2f, 1.8f), 0.985f);
            pen.Paint(Pen.Shade(wall, 0.6f)).Box(new Vector3(0f, H + 0.15f, (Far + D) * 0.5f), new Vector3(W * 2f + 0.6f, 0.3f, D - Far + 0.6f));
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(wall).Box(new Vector3(s * (W + 0.15f), H * 0.5f, (Far + D) * 0.5f), new Vector3(0.3f, H, D - Far + 0.6f));
                for (float z = Far + 1.2f; z < D - 0.6f; z += 2.4f) pen.Paint(plate).Box(new Vector3(s * (W - 0.16f), H * 0.5f, z), new Vector3(0.34f, H, 0.5f), 0.96f);
                // Racks, a dead screen, and the pipes
                pen.Paint(black).Box(new Vector3(s * (W - 0.75f), 1.1f, -5.2f), new Vector3(1.0f, 2.2f, 2.6f), 0.97f).Shine(Pen.Shade(red, 0.35f)).Box(new Vector3(s * (W - 1.27f), 1.6f, -5.2f), new Vector3(0.03f, 0.06f, 2.0f)).Box(new Vector3(s * (W - 1.27f), 0.9f, -5.2f), new Vector3(0.03f, 0.04f, 1.4f));
                pen.Paint(steel).Tube(new Vector3(s * (W - 0.4f), H - 0.5f, Far), new Vector3(s * (W - 0.4f), H - 0.5f, D), 0.11f, 0.11f, 8).Tube(new Vector3(s * (W - 0.72f), H - 0.34f, Far), new Vector3(s * (W - 0.72f), H - 0.34f, D), 0.07f, 0.07f, 8);
            }
            pen.Paint(wall).Box(new Vector3(0f, H * 0.5f, Far - 0.15f), new Vector3(W * 2f, H, 0.3f));
            // His sign, where he can see it
            var had = pen.Frame;
            pen.Within(new Vector3(0f, H - 0.35f, Far + 0.06f), Vector3.right * 0.62f, Vector3.up * 0.55f, Vector3.forward * 0.6f);
            DrawImperial(pen);
            pen.Frame = had;
            // The wall round the door
            foreach (int s in new[] { -1, 1 }) pen.Paint(wall).Box(new Vector3(s * (W + Gap) * 0.5f, H * 0.5f, D + 0.16f), new Vector3(W - Gap, H, 0.32f)).Paint(steel).Box(new Vector3(s * (Gap + 0.12f), Lintel * 0.5f, D + 0.02f), new Vector3(0.24f, Lintel, 0.24f));
            pen.Paint(wall).Box(new Vector3(0f, (H + Lintel) * 0.5f, D + 0.16f), new Vector3(Gap * 2f, H - Lintel, 0.32f)).Paint(steel).Box(new Vector3(0f, Lintel + 0.10f, D + 0.02f), new Vector3(Gap * 2f + 0.5f, 0.24f, 0.24f));
            for (float z = Far + 2f; z < D - 0.5f; z += 2.6f) pen.Paint(plate).Box(new Vector3(0f, H - 0.12f, z), new Vector3(W * 2f, 0.24f, 0.4f));
        }
        /// <summary>Half as wide as the door, and how high it is.</summary>
        internal const float Gap = 1.25f, Lintel = 3.1f;

        // ------------------------------------------------------------ and what lives in them

        static void Ends(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            if (set == Command)
            {
                Sky(root, (0f, 0x1A1410), (0.5f, 0x6A4226), (0.515f, 0x241812), (0.56f, 0x0C0909), (1f, 0x040406));
                Sun(root, new Vector3(5f, 15f, -160f), 62f);
                Flicker.Begin(root, Table + new Vector3(0f, 2.1f, 0f), new Color(1f, 0.24f, 0.16f), 9f, 16f, 0.12f);
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 7f, 4.6f, -9f), new Color(1f, 0.52f, 0.30f), 16f, 18f, 0.05f);
                Flicker.Begin(root, new Vector3(0f, 6f, 9f), new Color(1f, 0.40f, 0.26f), 18f, 14f, 0.05f);
                return;
            }
            if (set == Nox)
            {
                Sky(root, (0f, 0x4A3014), (0.5f, 0xD89A4A), (0.53f, 0xC88A40), (0.62f, 0xA66E30), (0.78f, 0x7E4E22), (1f, 0x5A3618));
                Glow(root, new Color(1f, 0.72f, 0.34f), 40f, 0.4f);
                Motes.Begin(root, new Color(0.52f, 0.36f, 0.16f), few ? 120 : 420, "Dust on the wind").Drift(few ? 120 : 420, new Bounds(new Vector3(0f, 6f, 0f), new Vector3(60f, 12f, 60f)), 0.4f);
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 5.5f, 3.2f, -4f), new Color(0.30f, 0.70f, 1f), 12f, 12f, 0.05f);
                return;
            }
            if (set == Mercury)
            {
                Sky(root, (0f, 0x1A1410), (0.5f, 0x5A3C26), (0.512f, 0x241812), (0.55f, 0x0B0909), (1f, 0x030305));
                Sun(root, new Vector3(-9f, 21f, 158f), 78f);
                Motes.Begin(root, new Color(0.62f, 0.46f, 0.30f), few ? 90 : 300, "Dust").Drift(few ? 90 : 300, new Bounds(new Vector3(0f, 2.6f, 2f), new Vector3(34f, 5f, 76f)), 0.5f);
                Flicker.Begin(root, new Vector3(0f, 2.4f, FrontAt + 2.6f), new Color(1f, 0.16f, 0.10f), 13f, 20f, 0.16f);
                return;
            }
            if (set == Bunker_) Bunker.Begin(root); else Losses(root, set);
        }

        /// <summary>The Sun from close by: a white disc that hurts, and its light all round it.</summary>
        internal static void Sun(Transform root, Vector3 at, float wide) => SunDisc.Begin(root, at, wide);
    }

    /// <summary>Always turned to whoever looks at it.</summary>
    public class SunDisc : MonoBehaviour
    {
        Streak near, halo, far;
        Vector3 at;
        float wide;

        public static SunDisc Begin(Transform root, Vector3 at, float wide)
        {
            var s = new GameObject("The Sun").AddComponent<SunDisc>();
            s.transform.SetParent(root, false);
            s.at = at; s.wide = wide;
            var pen = new Pen();
            pen.Within(at, Quaternion.LookRotation(new Vector3(-at.x, 0f, -at.z)).eulerAngles.y);
            pen.Shine(new Color(1f, 0.95f, 0.84f));
            const int Round = 48;
            for (int i = 0; i < Round; i++)
            {
                float a0 = i * Mathf.PI * 2f / Round, a1 = (i + 1) * Mathf.PI * 2f / Round, r = wide * 0.5f;
                Vector3 p0 = new Vector3(Mathf.Cos(a0) * r, Mathf.Sin(a0) * r, 0f), p1 = new Vector3(Mathf.Cos(a1) * r, Mathf.Sin(a1) * r, 0f);
                pen.Triangle(Vector3.zero, p0, p1).Triangle(Vector3.zero, p1, p0);
            }
            Shown.Under(s.transform, pen, "Disc", false);
            s.far = Streak.Begin(s.transform, new Color(1f, 0.52f, 0.22f), Streak.Kind.Ball, "Its light");
            s.halo = Streak.Begin(s.transform, new Color(1f, 0.74f, 0.42f), Streak.Kind.Ball, "Its light");
            s.near = Streak.Begin(s.transform, new Color(1f, 0.92f, 0.76f), Streak.Kind.Ball, "Its light");
            return s;
        }

        void LateUpdate()
        {
            var here = transform.TransformPoint(at);
            far.Around(here, wide * 1.7f, 0.34f);
            halo.Around(here, wide * 0.95f, 0.55f);
            near.Around(here, wide * 0.66f, 0.8f);
        }
    }

    /// <summary>The lights of the bunker, which fail until they do not, and its door.</summary>
    public class Bunker : MonoBehaviour
    {
        /// <summary>All of them are on.</summary>
        public bool steady;
        public bool Open { get => open; set { open = value; door.gameObject.SetActive(!value); beyond.gameObject.SetActive(value); } }
        bool open;
        Transform door, beyond;
        Light over, back, day;
        readonly Light[] red = new Light[2];
        Streak glare;
        float next, now = 1f, struck;
        /// <summary>How bright it is, for whatever else lights the scene.</summary>
        public float Bright => steady ? 1f : 0.10f + 0.34f * now;

        public static Bunker Begin(Transform root)
        {
            var b = new GameObject("Lights").AddComponent<Bunker>();
            b.transform.SetParent(root, false);
            Color plate = Items.Hex(0x3A3C45), dark = Items.Hex(0x1C1D23), sign = new Color(1f, 0.16f, 0.10f);
            float d = NightmareSets.Inside, g = NightmareSets.Gap, t = NightmareSets.Lintel;
            b.door = new GameObject("Door").transform;
            b.door.SetParent(b.transform, false);
            var pen = new Pen().Seed(5);
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(plate).Box(new Vector3(s * g * 0.5f, t * 0.5f, d + 0.12f), new Vector3(g - 0.03f, t, 0.16f));
                for (int i = 0; i < 3; i++) pen.Paint(dark).Box(new Vector3(s * g * 0.5f, 0.55f + i * 1.0f, d + 0.03f), new Vector3(g - 0.26f, 0.7f, 0.05f), 0.95f);
            }
            pen.Shine(sign).Box(new Vector3(0f, t * 0.55f, d + 0.02f), new Vector3(0.05f, 0.34f, 0.04f));
            Shown.Under(b.door, pen, "Door");
            b.beyond = new GameObject("Mercury").transform;
            b.beyond.SetParent(b.transform, false);
            pen = new Pen();
            pen.Shine(new Color(1f, 0.90f, 0.74f)).Box(new Vector3(0f, 3f, d + 9f), new Vector3(22f, 14f, 0.1f)).Paint(Items.Hex(0x9A8672)).Box(new Vector3(0f, -0.1f, d + 5f), new Vector3(20f, 0.2f, 9.4f));
            Shown.Under(b.beyond, pen, "Daylight", false);
            b.over = Lamp(b.transform, "Over them", new Vector3(0.4f, 4.3f, -1.2f), new Color(1f, 0.72f, 0.56f), 12f);
            b.back = Lamp(b.transform, "Where he waits", new Vector3(-0.8f, 4.2f, -5.6f), new Color(1f, 0.56f, 0.40f), 10f);
            for (int i = 0; i < 2; i++) b.red[i] = Lamp(b.transform, "Alarm", new Vector3(i == 0 ? -5.2f : 5.2f, 3.6f, i == 0 ? 0.6f : -3.6f), new Color(1f, 0.12f, 0.07f), 11f);
            b.day = Lamp(b.transform, "The Sun", new Vector3(0f, 2.6f, d + 2.2f), new Color(1f, 0.86f, 0.66f), 16f);
            b.glare = Streak.Begin(b.transform, new Color(1f, 0.82f, 0.56f), Streak.Kind.Ball, "Glare");
            b.Open = false;
            return b;
        }

        static Light Lamp(Transform parent, string name, Vector3 at, Color colour, float reach)
        {
            var l = new GameObject(name).AddComponent<Light>();
            l.transform.SetParent(parent, false);
            l.transform.localPosition = at;
            l.type = LightType.Point; l.color = colour; l.range = reach; l.shadows = LightShadows.None;
            return l;
        }

        public void Bang() => struck = 1f;

        void Update()
        {
            float dt = Time.deltaTime, t = Time.time;
            struck = Mathf.MoveTowards(struck, 0f, dt * 5f);
            if ((next -= dt) <= 0f)
            {
                // One moment they are there and the next they are not
                next = GameSettings.ReducedMotion ? 0.8f : Random.Range(0.05f, 0.34f);
                now = GameSettings.ReducedMotion ? 0.5f : Random.value < 0.32f ? 0f : Random.Range(0.15f, 1f);
            }
            over.intensity = steady ? 15f : 0f;
            back.intensity = steady ? 13f : 0f;
            for (int i = 0; i < 2; i++) red[i].intensity = steady ? 5f : 12f * now * (i == 0 ? 1f : 0.7f);
            day.intensity = open ? 42f : 0f;
            door.localPosition = new Vector3(0f, 0f, -0.05f * struck);
            if (open) glare.Around(transform.TransformPoint(new Vector3(0f, 2f, NightmareSets.Inside + 5f)), 5.5f, 0.55f); else glare.Hide();
        }
    }
}
