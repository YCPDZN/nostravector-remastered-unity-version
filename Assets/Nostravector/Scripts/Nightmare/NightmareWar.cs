using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The places of the Human nightmare: nowhere at all, and the war that Orion Mascar and Thomas Hawthorne fought together, from New
    /// London in 2090 to Harbin in 2095. Everything stands where the browser game has it. Its x runs the other way, so the numbers go
    /// through V, which turns them round.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Nowhere = "nowhere", London = "london", Dover = "dover", Beach = "beach", Wreck = "wreck", Normandy = "normandy", Kaliningrad = "kaliningrad", Harbin = "harbin";

        static readonly Mood
            Nothing = new Mood
            {
                sky = new Color(0.120f, 0.085f, 0.080f), middle = new Color(0.095f, 0.060f, 0.055f), ground = new Color(0.050f, 0.030f, 0.028f),
                key = new Color(1f, 0.90f, 0.80f), rim = new Color(1f, 0.42f, 0.30f), other = new Color(0.80f, 0.62f, 0.52f), power = 1.00f, rims = 34f
            },
            Blitz = new Mood
            {
                sky = new Color(0.230f, 0.135f, 0.110f), middle = new Color(0.240f, 0.110f, 0.070f), ground = new Color(0.170f, 0.070f, 0.038f),
                key = new Color(1f, 0.84f, 0.70f), rim = new Color(1f, 0.42f, 0.16f), other = new Color(1f, 0.30f, 0.12f), power = 1.35f, rims = 50f
            },
            Moonlit = new Mood
            {
                sky = new Color(0.160f, 0.195f, 0.290f), middle = new Color(0.125f, 0.145f, 0.200f), ground = new Color(0.075f, 0.075f, 0.080f),
                key = new Color(0.80f, 0.87f, 1f), rim = new Color(0.54f, 0.68f, 1f), other = new Color(1f, 0.55f, 0.24f), power = 1.25f, rims = 44f, stars = 0.7f
            },
            Grey = new Mood
            {
                sky = new Color(0.400f, 0.425f, 0.455f), middle = new Color(0.320f, 0.330f, 0.345f), ground = new Color(0.190f, 0.180f, 0.165f),
                key = new Color(0.96f, 0.94f, 0.90f), rim = new Color(1f, 0.74f, 0.52f), other = new Color(0.70f, 0.80f, 0.92f), power = 1.55f, rims = 26f
            },
            Summer = new Mood
            {
                sky = new Color(0.400f, 0.360f, 0.290f), middle = new Color(0.350f, 0.290f, 0.200f), ground = new Color(0.190f, 0.160f, 0.110f),
                key = new Color(1f, 0.87f, 0.68f), rim = new Color(1f, 0.70f, 0.38f), other = new Color(1f, 0.80f, 0.55f), power = 1.70f, rims = 40f
            },
            Winter = new Mood
            {
                sky = new Color(0.185f, 0.225f, 0.320f), middle = new Color(0.150f, 0.175f, 0.240f), ground = new Color(0.170f, 0.185f, 0.225f),
                key = new Color(0.86f, 0.90f, 1f), rim = new Color(0.50f, 0.64f, 1f), other = new Color(1f, 0.74f, 0.44f), power = 1.20f, rims = 36f
            },
            Neon = new Mood
            {
                sky = new Color(0.290f, 0.200f, 0.200f), middle = new Color(0.270f, 0.170f, 0.130f), ground = new Color(0.150f, 0.105f, 0.080f),
                key = new Color(1f, 0.84f, 0.68f), rim = new Color(1f, 0.56f, 0.30f), other = new Color(1f, 0.30f, 0.56f), power = 1.45f, rims = 44f
            };

        static readonly Color Flame_ = new Color(1f, 0.42f, 0.12f), Coal = Items.Hex(0x0C0B0D), Sandbag = Items.Hex(0x6A5A44), SteelBar = Items.Hex(0x2E2E32), Snow_ = Items.Hex(0xC4CCDA);

        /// <summary>Where the browser game has it.</summary>
        static Vector3 V(float x, float y, float z) => new Vector3(-x, y, z);

        /// <summary>A box the way the browser game writes them: its size, its middle, and how far it is turned.</summary>
        static Pen Crate(Pen pen, float w, float h, float d, float x, float y, float z, float turn = 0f, float taper = 1f)
        {
            var was = pen.Frame;
            pen.At(V(x, y, z), -turn * Mathf.Rad2Deg);
            pen.Box(Vector3.zero, new Vector3(w, h, d), taper);
            pen.Frame = was;
            return pen;
        }

        // ------------------------------------------------------------ what belongs to a place and is not drawn

        static void Furnish(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            Motes Glowing(int most, Color colour, Vector3 middle, Vector3 size) => Motes.Begin(root, colour, most, "Embers").Drift(few ? most / 3 : most, new Bounds(middle, size));
            void Lit(float x, float y, float z, float range = 14f, float power = 26f) => Flicker.Begin(root, V(x, y, z), Flame_, range, power);
            switch (set)
            {
                case Nowhere:
                    Glow(root, new Color(0.62f, 0.16f, 0.10f), 30f, 0.34f);
                    Motes.Begin(root, new Color(0.34f, 0.24f, 0.22f), 90, "Ash").Drift(few ? 30 : 90, new Bounds(new Vector3(0f, 2.5f, -3f), new Vector3(16f, 6f, 16f)));
                    break;
                case London:
                    Sky(root, (0f, 0x1A0C08), (0.49f, 0x5A2210), (0.515f, 0x7A2C12), (0.56f, 0x42170D), (0.68f, 0x200D0A), (1f, 0x0C0608));
                    Glow(root, new Color(1f, 0.42f, 0.16f), 34f, 0.85f);
                    Glowing(300, new Color(1f, 0.52f, 0.18f), new Vector3(0f, 7f, -8f), new Vector3(16f, 15f, 28f));
                    Lit(-5f, 3f, -4f); Lit(5f, 3f, -12f); Lit(0f, 6f, -17f, 20f, 34f);
                    Barrage.Begin(root);
                    break;
                case Dover:
                    Sky(root, (0f, 0x080B12), (0.5f, 0x1C2636), (0.60f, 0x121A29), (1f, 0x05070D));
                    Glowing(120, new Color(1f, 0.56f, 0.24f), new Vector3(0f, 5f, -4f), new Vector3(12f, 10f, 13f));
                    Lit(-3.6f, 2f, -1f, 10f, 14f); Lit(3f, 2f, -8f, 10f, 14f);
                    break;
                case Beach:
                case Wreck:
                    Sky(root, (0f, 0x4C545C), (0.5f, 0x868C90), (0.53f, 0x9A9890), (0.62f, 0x6E767E), (1f, 0x464D56));
                    if (set == Beach) { Lit(0.5f, 7.4f, -10.4f, 12f, 12f); break; }
                    Lit(0.4f, 4.5f, -9f, 14f, 30f);
                    Glowing(170, new Color(1f, 0.46f, 0.16f), new Vector3(-0.5f, 6f, -10.5f), new Vector3(7f, 12f, 6f));
                    break;
                case Normandy:
                    Sky(root, (0f, 0x8A7448), (0.5f, 0xE6BE78), (0.53f, 0xDDB478), (0.64f, 0xA8936E), (1f, 0x5F6470));
                    Glow(root, new Color(1f, 0.70f, 0.36f), 30f, 0.35f);
                    // Dust in the evening light
                    Glowing(90, new Color(0.80f, 0.66f, 0.42f), new Vector3(0f, 4f, -5f), new Vector3(16f, 8f, 18f));
                    Lit(-5.6f, 1.6f, -9f, 10f, 16f);
                    break;
                case Kaliningrad:
                    Sky(root, (0f, 0x1A2130), (0.5f, 0x2C364A), (0.60f, 0x192134), (1f, 0x080B14));
                    Flicker.Begin(root, V(0f, 1.8f, -2.6f), new Color(1f, 0.76f, 0.46f), 8f, 11f, 0.08f);
                    Lit(5.6f, 1.5f, 1.5f, 9f, 14f);
                    Motes.Begin(root, new Color(0.60f, 0.64f, 0.72f), 900, "Snow").Drift(few ? 260 : 900, new Bounds(new Vector3(0f, 6f, -4f), new Vector3(26f, 13f, 26f)), 1.1f);
                    break;
                case Harbin:
                    Sky(root, (0f, 0x3A221C), (0.5f, 0xB4643C), (0.53f, 0xA85A40), (0.62f, 0x663A40), (0.8f, 0x33242F), (1f, 0x1C1620));
                    Glow(root, new Color(1f, 0.56f, 0.30f), 34f, 0.5f);
                    Glowing(200, new Color(1f, 0.58f, 0.26f), new Vector3(0f, 6f, -6f), new Vector3(18f, 13f, 24f));
                    Lit(-6.5f, 2f, -4f); Lit(6.8f, 2f, -9f);
                    break;
            }
        }

        /// <summary>A sky from one colour into the next: 0 is straight down, a half the horizon, and 1 straight up.</summary>
        internal static void Sky(Transform root, params (float at, int colour)[] steps)
        {
            const int High = 256;
            var picture = new Texture2D(4, High, TextureFormat.RGB24, false) { name = "Sky", wrapMode = TextureWrapMode.Clamp };
            var paint = new Color[4 * High];
            for (int y = 0; y < High; y++)
            {
                float v = y / (High - 1f);
                int k = 0;
                while (k < steps.Length - 2 && v > steps[k + 1].at) k++;
                var c = Color.Lerp(Items.Hex(steps[k].colour), Items.Hex(steps[k + 1].colour), Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(steps[k].at, steps[k + 1].at, v)));
                for (int x = 0; x < 4; x++) paint[y * 4 + x] = c;
            }
            picture.SetPixels(paint);
            picture.Apply(false, true);
            // Before whatever glows in front of it, which is as far from everybody as the sky is
            var skin = new Material(Resources.Load<Material>("Nightmare/DuskSky")) { name = "Sky", renderQueue = 2899 };
            skin.SetTexture("_BaseMap", picture);
            skin.SetColor("_Tint", Color.white);
            Dome(root, skin, "Sky", 0f).gameObject.AddComponent<Owned>().Has(skin, picture);
        }

        /// <summary>What burns behind the horizon, all the way around.</summary>
        internal static void Glow(Transform root, Color colour, float tall, float bright)
        {
            const int Round = 48;
            var low = new Vector3[Round + 1];
            var high = new Vector3[Round + 1];
            for (int i = 0; i <= Round; i++)
            {
                float a = i / (float)Round * Mathf.PI * 2f;
                low[i] = new Vector3(Mathf.Sin(a) * 168f, -9f, Mathf.Cos(a) * 168f);
                high[i] = low[i] + Vector3.up * tall;
            }
            Streak.Begin(root, colour, Streak.Kind.Haze, "Glow", Round).Edges(low, high, bright);
        }

        // ------------------------------------------------------------ what stands about in a war

        static void Rubble(Pen pen, Color of, int count, float near, float wide, float from, float to)
        {
            for (int i = 0; i < count; i++)
            {
                float r = pen.Next(0.12f, 0.50f);
                pen.Paint(Pen.Shade(of, pen.Next(0.75f, 1.25f))).Boulder(V((i % 2 == 0 ? -1f : 1f) * (near + pen.Next(0f, wide)), r * 0.35f, pen.Next(from, to)), new Vector3(r * 2.2f, r * 1.5f, r * 1.9f), 0.24f);
            }
        }

        /// <summary>Two rows of sandbags, the upper one with gaps in it.</summary>
        static void Bags(Pen pen, Color of, float x, float z, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Crate(Worn(pen, of, 0.14f), 0.98f, 0.40f, 0.56f, x + i, 0.20f, z, pen.Next(-0.15f, 0.15f), 0.86f);
                if (i % 3 != 0) Crate(Worn(pen, of, 0.14f), 0.92f, 0.38f, 0.50f, x + 0.4f + i, 0.58f, z, pen.Next(-0.15f, 0.15f), 0.86f);
            }
        }

        /// <summary>Three steel bars across one another, against tanks and landing ships.</summary>
        static void Hedgehog(Pen pen, Vector3 at, float turn)
        {
            pen.At(at, turn);
            foreach (var way in new[] { new Vector3(0.62f, 0.55f, 0.35f), new Vector3(-0.55f, 0.58f, 0.40f), new Vector3(0.05f, 0.52f, -0.74f) })
                Worn(pen, SteelBar, 0.2f).Tube(new Vector3(0f, 0.55f, 0f) - way, new Vector3(0f, 0.55f, 0f) + way, 0.085f, 0.085f, 4);
            pen.At(Vector3.zero);
        }

        /// <summary>A roof with a ridge along z.</summary>
        static void Gable(Pen pen, Color of, float x, float y, float z, float w, float d, float h)
        {
            var at = V(x, y, z);
            Vector3 P(float u, float up, float v) => at + new Vector3(u * w * 0.5f, up, v * d * 0.5f);
            Worn(pen, of).Block(P(-1f, 0f, -1f), P(-1f, 0f, 1f), P(1f, 0f, 1f), P(1f, 0f, -1f), P(-0.02f, h, -1f), P(-0.02f, h, 1f), P(0.02f, h, 1f), P(0.02f, h, -1f));
        }

        /// <summary>Four sides that meet, over a square tower.</summary>
        static void Pyramid(Pen pen, Color of, float x, float y, float z, float half, float h)
        {
            pen.At(V(x, y, z), 45f);
            Worn(pen, of).Tube(Vector3.zero, new Vector3(0f, h, 0f), half * 1.414f, 0.02f, 4, false);
            pen.At(Vector3.zero);
        }

        class Street_
        {
            public Color[] walls;
            public float half, deep, low, high, lit;
            public bool ruined, snowed;
            public Color? cornice;
            public Color window;
            /// <summary>It goes on behind the camera.</summary>
            public float from = 19f;
            public int count = 14;
        }

        /// <summary>A row of houses down each side. Ruined ones lose their tops, and lit ones keep a few windows.</summary>
        static void Street(Pen pen, Street_ s)
        {
            for (int i = 0; i < s.count; i++)
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    float w = 4f + pen.Next() * 2.5f, h = pen.Next(s.low, s.high), z = s.from - i * 4.6f - w * 0.5f, x = sd * (s.half + s.deep * 0.5f + pen.Next() * 1.5f);
                    var wall = Pen.Shade(s.walls[(i + (sd > 0 ? 1 : 0)) % s.walls.Length], pen.Next(0.88f, 1.1f));
                    Crate(pen.Paint(wall), s.deep, h, w * 0.95f, x, h * 0.5f, z);
                    float face = x - sd * s.deep * 0.5f;
                    // A plinth, and a line at every floor
                    Crate(pen.Paint(Pen.Shade(wall, 0.72f)), 0.16f, 0.9f, w * 0.96f, face - sd * 0.03f, 0.45f, z);
                    int rows = Mathf.Min(5, Mathf.FloorToInt(h / 2.6f));
                    for (int row = 1; row < rows; row++) Crate(pen.Paint(Pen.Shade(wall, 1.18f)), 0.12f, 0.13f, w * 0.95f, face - sd * 0.03f, 0.75f + row * 2.6f, z);
                    if (s.ruined && pen.Next() > 0.45f)
                    {
                        // What is left of the floor above, burnt black where it broke
                        Crate(pen.Paint(Coal), s.deep * 1.01f, 0.35f, w * 0.955f, x, h - 0.12f, z);
                        for (int k = 0; k < 4; k++) Crate(pen.Paint(Pen.Shade(wall, pen.Next(0.5f, 0.9f))), pen.Next(0.4f, 0.9f), pen.Next(0.7f, 2.6f), w * pen.Next(0.12f, 0.26f), face + sd * pen.Next(0.2f, 1.6f), h + 0.45f, z + (k - 1.5f) * w * 0.23f, 0f, pen.Next(0.35f, 0.85f));
                    }
                    else if (s.cornice.HasValue)
                    {
                        Crate(pen.Paint(s.cornice.Value), s.deep + 0.5f, 0.35f, w, x, h + 0.18f, z);
                        Crate(pen.Paint(Pen.Shade(s.cornice.Value, 0.85f)), s.deep + 0.2f, 0.5f, w * 0.5f, x, h + 0.6f, z, 0f, 0.8f);
                    }
                    if (s.snowed) Crate(pen.Paint(Snow_), s.deep + 0.15f, 0.22f, w * 0.97f, x, h + 0.11f, z);
                    for (int row = 0; row < rows; row++)
                        for (int k = 0; k < 2; k++)
                        {
                            float at = z - w * 0.22f + k * w * 0.44f, up = 2f + row * 2.6f;
                            Crate(pen.Paint(Pen.Shade(wall, 1.25f)), 0.10f, 1.45f, 1.06f, face - sd * 0.02f, up, at);
                            if (pen.Next() < s.lit) pen.Shine(s.window); else pen.Paint(Coal);
                            Crate(pen, 0.14f, 1.2f, 0.80f, face - sd * 0.03f, up, at);
                        }
                }
        }

        static void Paving(Pen pen, Color of, float half, float from, float to, float worn, float size = 1.6f)
        {
            pen.Paint(Pen.Shade(of, 0.55f)).Box(0f, -0.62f, -20f, 420f, 1f, 420f);
            int across = Mathf.CeilToInt(half / size);
            for (int i = -across; i < across; i++)
                for (float z = from; z < to; z += size) Worn(pen, of, worn).Box((i + 0.5f) * size, -0.05f, z + size * 0.5f, size - 0.03f, 0.10f, size - 0.03f);
        }

        // ------------------------------------------------------------ nowhere

        /// <summary>A floor in the dark, and nothing on it but whoever is remembered.</summary>
        static void DrawNowhere(Pen pen)
        {
            const int count = 44;
            for (int ring = 0; ring < 14; ring++)
            {
                for (int i = 0; i < count; i++)
                {
                    float a0 = i / (float)count * Mathf.PI * 2f, a1 = (i + 1) / (float)count * Mathf.PI * 2f, r0 = ring * 1.5f, r1 = r0 + 1.5f;
                    Vector3 P(float a, float r) => new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r - 2f);
                    Worn(pen, Pen.Shade(Items.Hex(0x3A2E2A), 1f - ring / 15f), 0.12f).Quad(P(a0, r0), P(a0, r1), P(a1, r1), P(a1, r0));
                }
            }
            pen.Paint(Items.Hex(0x050303)).Box(0f, -0.55f, 0f, 500f, 1f, 500f);
        }

        // ------------------------------------------------------------ New London, November 2090

        /// <summary>The night London fell. The streets burn, and at their end stands the cathedral that the Iron Warden holds.</summary>
        static void DrawLondon(Pen pen)
        {
            Paving(pen, Items.Hex(0x3A322E), 4.8f, -38f, 21f, 0.24f);
            Street(pen, new Street_ { walls = new[] { Items.Hex(0x5A463C), Items.Hex(0x6A564A), Items.Hex(0x473A34) }, half = 4.2f, deep = 4f, low = 5f, high = 12f, ruined = true, lit = 0.18f, window = new Color(1f, 0.55f, 0.20f) });
            // The nave, two west towers with their spires, and a rose window that still burns
            Color stone = Items.Hex(0x7A665C), dark = Items.Hex(0x171010);
            Crate(Worn(pen, stone, 0.04f), 9f, 10f, 14f, 0f, 5f, -28f);
            Gable(pen, Pen.Shade(stone, 0.6f), 0f, 10f, -28f, 9.4f, 14f, 4.4f);
            for (int sd = -1; sd <= 1; sd += 2)
            {
                float x = sd * 4.2f;
                Crate(Worn(pen, stone, 0.04f), 3f, 17f, 3f, x, 8.5f, -21.5f);
                for (int k = 0; k < 4; k++) Crate(pen.Paint(Pen.Shade(stone, 1.15f)), 3.24f, 0.24f, 3.24f, x, 4f + k * 4.2f, -21.5f);
                for (int k = 0; k < 3; k++) { Crate(pen.Paint(dark), 0.5f, 2.6f, 0.1f, x - 0.55f, 6.2f + k * 4.2f, -19.97f); Crate(pen.Paint(dark), 0.5f, 2.6f, 0.1f, x + 0.55f, 6.2f + k * 4.2f, -19.97f); }
                Pyramid(pen, Pen.Shade(stone, 0.72f), x, 17f, -21.5f, 1.55f, 7.2f);
                for (int k = 0; k < 4; k++) Pyramid(pen, stone, x + (k % 2 == 0 ? -1.3f : 1.3f), 17f, -21.5f + (k < 2 ? -1.3f : 1.3f), 0.24f, 1.9f);
            }
            Crate(Worn(pen, stone, 0.04f), 5.6f, 12.6f, 1f, 0f, 6.3f, -21.3f);
            for (int k = 0; k < 4; k++) Crate(pen.Paint(Pen.Shade(stone, 0.95f - k * 0.17f)), 4.4f - k * 0.62f, 6.8f - k * 0.55f, 0.12f, 0f, (6.8f - k * 0.55f) * 0.5f, -20.76f + k * 0.06f);
            Crate(pen.Paint(dark), 2.2f, 4.6f, 0.12f, 0f, 2.3f, -20.48f);
            pen.Within(V(0f, 9.9f, -20.74f), Vector3.right, Vector3.forward, Vector3.down);
            pen.Paint(Pen.Shade(stone, 1.2f)).Ring(Vector3.zero, 1.55f, 1.86f, 0.24f, 32);
            pen.Shine(new Color(1f, 0.44f, 0.16f)).Ring(Vector3.zero, 0.52f, 1.55f, 0.06f, 32).Ring(Vector3.zero, 0f, 0.38f, 0.10f, 20);
            for (int k = 0; k < 12; k++) { float a = k * Mathf.PI / 6f; var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); pen.Paint(dark).Tube(way * 0.40f + Vector3.up * 0.05f, way * 1.58f + Vector3.up * 0.05f, 0.05f, 0.07f, 4, false); }
            pen.At(Vector3.zero);
            // The square is held with sandbags, and there is a beacon to signal with
            Bags(pen, Sandbag, -4f, -6.5f, 2); Bags(pen, Sandbag, 2.4f, -6.5f, 2);
            Rubble(pen, Items.Hex(0x4A3F39), 46, 2.4f, 1.9f, -18f, 1.6f);
            Crate(pen.Paint(SteelBar), 0.14f, 2.4f, 0.14f, -3.2f, 1.2f, 1.4f);
            pen.Shine(new Color(0.34f, 0.76f, 1f)).Dome(V(-3.2f, 2.55f, 1.4f), Vector3.one * 0.17f, -1f, 1f, 12, 6);
            foreach (var (x, y, z, size) in new[] { (-4.6f, 0f, -4f, 0.9f), (4.7f, 0f, -12f, 1.2f), (-4.6f, 0f, -19f, 1.3f), (2.5f, 0f, -17f, 0.8f), (-6.4f, 8.5f, -9f, 1.4f), (6.6f, 9.5f, -21f, 1.6f), (5.8f, 7.5f, -3f, 1.2f), (0.8f, 13.6f, -29f, 1.7f) }) Fire(pen, V(x, y, z), size);
        }

        // ------------------------------------------------------------ Dover, December 2090

        /// <summary>The inner bailey of the castle at night: the Great Tower, the curtain wall, the Roman lighthouse and braziers in the wind.</summary>
        static void DrawDover(Pen pen)
        {
            Color rock = Items.Hex(0x7A766C), dark = Items.Hex(0x24221F);
            Paving(pen, Items.Hex(0x45443E), 17f, -26f, 8f, 0.22f, 1.9f);
            for (int i = 0; i < 14; i++)
            {
                float a = Mathf.PI * 0.15f + i / 13f * Mathf.PI * 1.7f, x = Mathf.Cos(a) * 15f, z = Mathf.Sin(a) * 15f - 6f;
                if (z > 3f) continue;
                float turn = -a + Mathf.PI * 0.5f;
                Crate(Worn(pen, rock, 0.08f), 6.8f, 7f, 1.6f, x, 3.5f, z, turn);
                Crate(pen.Paint(Pen.Shade(rock, 0.8f)), 6.9f, 0.3f, 1.9f, x, 6.2f, z, turn);
                for (int k = -2; k <= 2; k++) Crate(Worn(pen, rock, 0.1f), 0.8f, 0.9f, 1.7f, x + Mathf.Cos(turn) * k * 1.4f, 7.4f, z - Mathf.Sin(turn) * k * 1.4f, turn);
            }
            // The Great Tower
            Crate(Worn(pen, rock, 0.04f), 11f, 14f, 10f, 0f, 7f, -15f);
            for (int k = 1; k < 4; k++) Crate(pen.Paint(Pen.Shade(rock, 0.84f)), 11.2f, 0.22f, 10.2f, 0f, k * 3.5f, -15f);
            for (int i = -4; i <= 4; i++) Crate(Worn(pen, rock, 0.1f), 0.7f, 0.9f, 0.7f, i * 1.2f, 14.4f, -10.3f);
            foreach (var (x, z) in new[] { (-5.5f, -10f), (5.5f, -10f), (-5.5f, -20f), (5.5f, -20f) })
            {
                Crate(Worn(pen, rock, 0.05f), 2.2f, 16f, 2.2f, x, 8f, z);
                for (int k = 0; k < 4; k++) Crate(pen.Paint(rock), 0.6f, 0.8f, 0.6f, x + (k % 2 == 0 ? -0.8f : 0.8f), 16.4f, z + (k < 2 ? -0.8f : 0.8f));
            }
            for (int row = 0; row < 3; row++)
                for (int k = -1; k <= 1; k++)
                {
                    if (row == 0 && k == 0) continue;
                    Crate(pen.Paint(Pen.Shade(rock, 1.15f)), 1.0f, 1.7f, 0.14f, k * 3f, 4.2f + row * 3.4f, -9.97f);
                    if (row == 1 && k != 0) pen.Shine(new Color(0.80f, 0.42f, 0.14f)); else pen.Paint(dark);
                    Crate(pen, 0.56f, 1.3f, 0.18f, k * 3f, 4.2f + row * 3.4f, -9.96f);
                }
            Crate(pen.Paint(Pen.Shade(rock, 1.1f)), 2.7f, 3.7f, 0.3f, 0f, 1.85f, -9.95f);
            Crate(pen.Paint(dark), 1.9f, 3.1f, 0.4f, 0f, 1.55f, -9.93f);
            // The flag of the Pact, where there used to be another
            for (int sd = -1; sd <= 1; sd += 2)
            {
                Crate(pen.Paint(Items.Hex(0x7A1010)), 1.5f, 5.2f, 0.06f, sd * 3.9f, 7.2f, -9.72f);
                pen.Within(V(sd * 3.9f, 8.1f, -9.66f), Vector3.right, Vector3.forward, Vector3.down);
                pen.Paint(Items.Hex(0xD9A62E)).Ring(Vector3.zero, 0f, 0.42f, 0.03f, 20);
                pen.At(Vector3.zero);
            }
            // The Roman lighthouse
            pen.Paint(Pen.Shade(rock, 0.86f)).Tube(V(-11f, 0f, -9f), V(-11f, 11f, -9f), 2.4f, 1.8f, 8);
            for (int k = 0; k < 3; k++) pen.Paint(Pen.Shade(rock, 1.05f)).Tube(V(-11f, 2.6f + k * 3f, -9f), V(-11f, 2.85f + k * 3f, -9f), 2.36f - k * 0.16f, 2.36f - k * 0.16f, 8);
            // A gun of the Pact
            Crate(Worn(pen, Items.Hex(0x3A3E36)), 1.8f, 1f, 2.4f, 8f, 0.7f, -6f);
            pen.Paint(SteelBar).Tube(V(8f, 1.2f, -6f), V(8f, 2.7f, -10.4f), 0.17f, 0.12f, 10);
            for (int sd = -1; sd <= 1; sd += 2) { pen.Within(V(8f - sd * 1.05f, 0.62f, -5.8f), Vector3.forward * sd, Vector3.right * sd, Vector3.up); pen.Paint(Coal).Ring(Vector3.zero, 0.30f, 0.62f, 0.22f, 18).Ring(Vector3.zero, 0f, 0.16f, 0.30f, 10); pen.At(Vector3.zero); }
            foreach (var (x, z) in new[] { (-3.6f, -1f), (3.6f, -1.5f), (-2.8f, -7.5f), (3f, -8f) })
            {
                var at = V(x, 0f, z);
                pen.Paint(dark).Tube(at, at + new Vector3(0f, 0.9f, 0f), 0.07f, 0.07f, 8).Tube(at + new Vector3(0f, 0.9f, 0f), at + new Vector3(0f, 1.25f, 0f), 0.16f, 0.38f, 12).Tube(at, at + new Vector3(0f, 0.1f, 0f), 0.34f, 0.28f, 10);
                Fire(pen, at + new Vector3(0f, 1.16f, 0f), 0.40f);
            }
            pen.Shine(new Color(0.86f, 0.92f, 1f)).Dome(V(-62f, 74f, -160f), Vector3.one * 5.2f, -1f, 1f, 24, 12);
        }

        /// <summary>
        /// The shingle under the white cliffs in the grey of a morning, with the landing ships of the Pact. The Tidebreaker stands over it,
        /// or lies on its side and burns.
        /// </summary>
        static void DrawBeach(Pen pen, bool wrecked)
        {
            float High(float x, float z) => 0.05f * Mathf.Sin(x * 0.7f + z * 0.2f) * Mathf.Clamp01((Mathf.Abs(x) - 2f) / 3f) - 1.1f * Mathf.Clamp01((-x - 8f) / 8f);
            Ground(pen, Items.Hex(0x736C60), High, 1.6f, 30, 0.20f);
            for (int i = 0; i < 130; i++)
            {
                float x = pen.Next(-9f, 11f), z = pen.Next(-34f, 6f), r = pen.Next(0.05f, 0.17f);
                if (Mathf.Abs(x) < 1.6f && z > -7f) r *= 0.5f;
                pen.Paint(Pen.Shade(Items.Hex(0x86807A), pen.Next(0.6f, 1.25f))).Boulder(new Vector3(x, High(x, z) + r * 0.25f, z), new Vector3(r * 2.6f, r * 1.3f, r * 2f), 0.18f);
            }
            // The cliffs, all the way down the left: chalk, streaked where the rain runs down it
            const int Along = 64, Up = 7;
            float Tall(int i) => 19f + 4.5f * Mathf.Sin(i * 0.23f + 0.6f) + 1.6f * Mathf.Sin(i * 0.71f);
            var rough = new float[(Along + 1) * (Up + 1)];
            for (int i = 0; i < rough.Length; i++) rough[i] = pen.Next(-1f, 1f);
            Vector3 Face(int i, int k)
            {
                float v = k / (float)Up, out_ = 1.5f * Mathf.Sin(i * 0.37f) + 1.0f * Mathf.Sin(i * 0.93f + 1.4f) + 0.55f * rough[i * (Up + 1) + k];
                // It leans back, and what has come down lies at its foot
                return new Vector3(10.4f + out_ - 1.7f * Mathf.Pow(1f - v, 6f) + 2.6f * v, Tall(i) * v - 0.4f, 26f - i * 2.1f);
            }
            for (int i = 0; i < Along; i++)
            {
                float streak = 0.90f + 0.10f * Mathf.Sin(i * 2.3f) * Mathf.Sin(i * 0.7f);
                for (int k = 0; k < Up; k++)
                {
                    var chalk = Color.Lerp(Items.Hex(0xE4E1D6), Items.Hex(0xA9A698), k == 0 ? 0.6f : pen.Next(0f, 0.35f));
                    pen.Paint(Pen.Shade(chalk, streak * pen.Next(0.94f, 1.05f))).Triangle(Face(i, k), Face(i, k + 1), Face(i + 1, k + 1));
                    pen.Paint(Pen.Shade(chalk, streak * pen.Next(0.88f, 1.02f))).Triangle(Face(i, k), Face(i + 1, k + 1), Face(i + 1, k));
                }
                Vector3 a = Face(i, Up), b = Face(i + 1, Up);
                Worn(pen, Items.Hex(0x5E6844), 0.14f).Quad(a + new Vector3(-0.35f, -0.5f, 0f), a + new Vector3(-0.1f, 0.35f, 0f), b + new Vector3(-0.1f, 0.35f, 0f), b + new Vector3(-0.35f, -0.5f, 0f))
                    .Quad(a + new Vector3(-0.1f, 0.35f, 0f), a + new Vector3(60f, 3f, 0f), b + new Vector3(60f, 3f, 0f), b + new Vector3(-0.1f, 0.35f, 0f));
                if (i % 2 == 0) pen.Paint(Pen.Shade(Items.Hex(0xCFCBBF), pen.Next(0.8f, 1f))).Boulder(new Vector3(Face(i, 0).x - pen.Next(0.2f, 1.8f), 0.15f, a.z), Vector3.one * pen.Next(0.5f, 1.7f), 0.26f);
            }
            // The Channel, and its edge
            pen.Paint(Items.Hex(0x43545E)).Box(-112f, -0.62f, -60f, 200f, 0.5f, 420f);
            for (int i = 0; i < 3; i++) pen.Paint(Items.Hex(0xD6DDE1)).Box(-12.6f - i * 3.4f, -0.36f, -40f, 0.9f - i * 0.22f, 0.05f, 200f);
            for (int i = 0; i < 8; i++) Hedgehog(pen, V(3f + i % 3 * 2.4f, 0f, 5f - i * 3.6f), i * 37f);
            // Landing ships that came in too far
            foreach (var (x, z, turn) in new[] { (10f, -6f, 0.3f), (12.5f, -20f, -0.2f), (13.5f, -34f, 0.1f) })
            {
                Color hull = Items.Hex(0x3E453C);
                Crate(Worn(pen, hull), 4f, 2.5f, 10f, x, 0.9f, z, turn, 1.10f);
                Crate(pen.Paint(Pen.Shade(hull, 0.6f)), 3.3f, 0.3f, 8.8f, x, 2.2f, z, turn);
                Crate(pen.Paint(Pen.Shade(hull, 1.15f)), 2.4f, 1.8f, 2f, x, 3f, z - 3f, turn);
                Crate(pen.Paint(Items.Hex(0x7A1010)), 0.06f, 0.9f, 1.3f, x, 4.8f, z - 3f, turn);
                pen.Paint(SteelBar).Tube(V(x, 3.8f, z - 2.4f), V(x, 5.4f, z - 2.4f), 0.04f, 0.04f, 6);
            }
            // An old pillbox
            var box = V(-5.5f, 0f, -9f);
            Worn(pen, Items.Hex(0x86867E)).Tube(box, box + new Vector3(0f, 1.9f, 0f), 2.4f, 2.2f, 6);
            pen.Paint(Items.Hex(0x76766E)).Tube(box + new Vector3(0f, 1.9f, 0f), box + new Vector3(0f, 2.25f, 0f), 2.6f, 2.5f, 6);
            Crate(pen.Paint(Coal), 2f, 0.28f, 0.5f, -5.5f, 1.25f, -7.05f);
            if (wrecked) Fallen_(pen); else Tidebreaker(pen);
        }

        static readonly Color Frame_ = Items.Hex(0x33363C), Eye_ = new Color(1f, 0.16f, 0.07f);

        /// <summary>An assault frame that walked out of the sea, nine metres tall, with one red eye.</summary>
        static void Tidebreaker(Pen pen)
        {
            pen.At(V(0.5f, 0f, -13f));
            Worn(pen, Frame_).Box(0f, 5.4f, 0f, 4.6f, 3.2f, 3.4f, 1.12f).Box(0f, 3.5f, 0f, 2.8f, 0.9f, 2.4f, 1.2f);
            pen.Paint(Pen.Shade(Frame_, 1.4f)).Box(0f, 5.8f, 1.75f, 3.2f, 1.6f, 0.35f, 0.8f).Box(0f, 7.05f, 0f, 3.4f, 0.3f, 2.8f);
            Worn(pen, Frame_).Box(0f, 7.55f, 0.6f, 1.9f, 1.05f, 1.7f, 0.82f);
            pen.Shine(Eye_).Box(0f, 7.55f, 1.42f, 1.15f, 0.17f, 0.10f);
            for (int s = -1; s <= 1; s += 2)
            {
                Worn(pen, Frame_).Box(s * 1.6f, 2.9f, 0f, 1.0f, 1.9f, 1.1f, 1.1f).Box(s * 1.7f, 1.1f, 0.15f, 1.15f, 2.0f, 1.25f, 0.8f).Box(s * 1.75f, 0.2f, 0.45f, 1.5f, 0.4f, 2.4f, 0.8f);
                Worn(pen, Pen.Shade(Frame_, 1.25f)).Box(s * 2.75f, 6.6f, 0f, 1.5f, 1.2f, 1.9f, 0.75f);
                pen.Paint(Frame_).Tube(new Vector3(s * 2.8f, 6.1f, 0f), new Vector3(s * 3.0f, 3.6f, 0.7f), 0.45f, 0.38f, 8);
                pen.Paint(Pen.Shade(Frame_, 0.7f)).Tube(new Vector3(s * 3.0f, 3.4f, 0.2f), new Vector3(s * 3.0f, 3.2f, 3.2f), 0.40f, 0.27f, 10);
                pen.Shine(Eye_).Box(s * 2.75f, 6.7f, 0.98f, 0.5f, 0.09f, 0.05f);
                pen.Paint(SteelBar).Tube(new Vector3(s * 0.9f, 6.9f, -1.2f), new Vector3(s * 1.1f, 9.3f, -1.5f), 0.05f, 0.03f, 6);
            }
            pen.At(Vector3.zero);
        }

        static void Fallen_(Pen pen)
        {
            pen.Paint(Items.Hex(0x2A2622)).Tube(V(0.8f, -0.02f, -11f), V(0.8f, 0.03f, -11f), 5.4f, 5f, 20);
            var way = V(0.8f, 0f, -11f);
            // On its side: what was up is to its left now
            pen.On(way, Quaternion_(-34f) * Vector3.up, Quaternion_(-34f) * Vector3.left, Quaternion_(-34f) * Vector3.forward);
            Worn(pen, Pen.Shade(Frame_, 0.8f)).Box(1.7f, 0f, 0f, 3.2f, 4.6f, 3.4f, 0.9f);
            pen.Paint(Pen.Shade(Frame_, 1.2f)).Box(1.6f, 0.2f, 1.75f, 1.9f, 3f, 0.35f, 0.8f);
            Worn(pen, Frame_).Box(0.7f, 3.4f, 0.5f, 1.1f, 1.8f, 1.6f, 0.8f);
            pen.Paint(Items.Hex(0x3A0C08)).Box(0.8f, 3.5f, 1.34f, 0.17f, 1.1f, 0.10f);
            for (int s = -1; s <= 1; s += 2) Worn(pen, Frame_).Box(0.7f + (s > 0 ? 1.7f : 0f), -4.0f, s * 0.7f, 1.0f, 3.9f, 1.1f, 0.9f);
            pen.Paint(Frame_).Tube(new Vector3(3.1f, 1.2f, 0.4f), new Vector3(4.6f, 2.8f, 1.4f), 0.44f, 0.36f, 8).Tube(new Vector3(4.6f, 2.8f, 1.2f), new Vector3(3.6f, 5.4f, 2.0f), 0.36f, 0.24f, 10);
            pen.At(Vector3.zero);
            for (int i = 0; i < 16; i++) pen.Paint(Pen.Shade(Frame_, pen.Next(0.5f, 1.2f))).Boulder(way + new Vector3(pen.Next(-5f, 5f), 0.12f, pen.Next(-3.6f, 3.6f)), new Vector3(pen.Next(0.3f, 1f), 0.3f, pen.Next(0.2f, 0.7f)), 0.3f);
            Fire(pen, V(0.6f, 3.1f, -11f), 1.25f); Fire(pen, V(-1.8f, 0.9f, -9.8f), 0.75f); Fire(pen, V(3.4f, 0.2f, -10.6f), 0.7f);
            // The smoke of it
            for (int i = 0; i < 9; i++) pen.Paint(Pen.Shade(Items.Hex(0x3A3836), 0.7f + i * 0.09f)).Boulder(V(1.2f + i * 0.9f, 5.4f + i * 2.1f, -12.5f - i * 0.9f), Vector3.one * (2.0f + i * 0.75f), 0.16f, 0.06f);
        }

        /// <summary>So many degrees about the vertical, without asking the engine.</summary>
        readonly struct Quarter
        {
            readonly float s, c;
            public Quarter(float turn) { s = Mathf.Sin(turn * Mathf.Deg2Rad); c = Mathf.Cos(turn * Mathf.Deg2Rad); }
            public static Vector3 operator *(Quarter q, Vector3 v) => new Vector3(q.c * v.x + q.s * v.z, v.y, -q.s * v.x + q.c * v.z);
        }
        static Quarter Quaternion_(float turn) => new Quarter(turn);

        // ------------------------------------------------------------ Normandy, June 2091

        /// <summary>The square of a village at the end of the hedges, in the long light of the evening.</summary>
        static void DrawNormandy(Pen pen)
        {
            Color stone = Items.Hex(0x9A8E74), slate = Items.Hex(0x474B54), plaster = Items.Hex(0xBBAB8B), beam = Items.Hex(0x3E2D1E), leaf = Items.Hex(0x55703A);
            Ground(pen, Items.Hex(0x5E6440), (x, z) => 0.35f * Mathf.Clamp01((new Vector2(x, z).magnitude - 22f) / 20f) * Mathf.Sin(x * 0.2f) * Mathf.Cos(z * 0.17f) - 0.04f, 3.4f, 24, 0.16f);
            for (int i = -8; i < 8; i++)
                for (int k = 0; k < 26; k++) Worn(pen, Items.Hex(0x7C7462), 0.17f).Box((i + 0.5f) * 0.78f + (k & 1) * 0.2f, -0.03f, 7f - k * 0.8f, 0.74f, 0.10f, 0.76f);
            // The church: a nave, a square tower and a spire of slate. Its door is open.
            const float Z = -17f;
            Crate(Worn(pen, stone, 0.04f), 7f, 8f, 14f, 0f, 4f, Z - 4f);
            Gable(pen, slate, 0f, 8f, Z - 4f, 7.8f, 14.4f, 3.8f);
            Crate(Worn(pen, stone, 0.04f), 4f, 14f, 4f, 0f, 7f, Z + 2.4f);
            for (int k = 0; k < 3; k++) Crate(pen.Paint(Pen.Shade(stone, 1.14f)), 4.24f, 0.22f, 4.24f, 0f, 4.4f + k * 4.6f, Z + 2.4f);
            Pyramid(pen, slate, 0f, 14f, Z + 2.4f, 2.25f, 9f);
            Crate(pen.Paint(Items.Hex(0xC79B3C)), 0.07f, 1.4f, 0.07f, 0f, 23.4f, Z + 2.4f); Crate(pen, 0.7f, 0.07f, 0.07f, 0f, 23.6f, Z + 2.4f);
            for (int s = -1; s <= 1; s += 2) Crate(pen.Paint(Coal), 0.7f, 2.2f, 0.1f, s * 0.8f, 11.3f, Z + 4.42f);
            Crate(pen.Paint(Pen.Shade(stone, 1.2f)), 2.4f, 3.5f, 0.2f, 0f, 1.75f, Z + 4.42f);
            pen.Shine(new Color(0.95f, 0.58f, 0.24f)); Crate(pen, 1.6f, 2.8f, 0.12f, 0f, 1.4f, Z + 4.5f);
            // Half-timbered houses round the square
            for (int i = 0; i < 8; i++)
            {
                float sd = i % 2 == 0 ? -1f : 1f, z = 4f - (i >> 1) * 5.4f, x = sd * 8.5f, h = 4.4f + pen.Next() * 1.4f, face = x - sd * 2.5f;
                Crate(Worn(pen, plaster, 0.06f), 5f, h, 4.8f, x, h * 0.5f, z);
                for (int k = -2; k <= 2; k++) Crate(pen.Paint(beam), 0.14f, h, 0.15f, face, h * 0.5f, z + k * 1.15f);
                foreach (float up in new[] { 0.12f, 0.5f, 0.97f }) Crate(pen.Paint(beam), 0.15f, 0.16f, 4.8f, face, h * up, z);
                for (int k = 0; k < 2; k++)
                {
                    float at = z - 1.15f + k * 2.3f;
                    Crate(pen.Paint(Coal), 0.12f, 1.0f, 0.75f, face, h * 0.74f, at);
                    for (int s = -1; s <= 1; s += 2) Crate(pen.Paint(Items.Hex(0x4C6A72)), 0.10f, 1.04f, 0.34f, face - sd * 0.05f, h * 0.74f, at + s * 0.58f);
                }
                Crate(pen.Paint(Pen.Shade(beam, 1.3f)), 0.14f, 1.9f, 0.9f, face, 0.95f, z);
                Gable(pen, Pen.Shade(slate, i % 3 == 0 ? 0.85f : 1.1f), x, h, z, 5.8f, 5.0f, 2.7f);
                // One of them took a shell
                if (i == 3) { Fire(pen, V(x - sd * 1.6f, h + 0.6f, z), 0.7f); Rubble(pen, plaster, 10, 5f, 1.2f, z - 1.5f, z + 1.5f); }
            }
            for (int sd = -1; sd <= 1; sd += 2)
                for (int k = 0; k < 14; k++) Worn(pen, Pen.Shade(leaf, 0.72f), 0.2f).Boulder(V(sd * 13f + pen.Next(-0.3f, 0.3f), 0.8f, 12f - k * 1.6f), new Vector3(1.9f, 2.3f, 2.3f), 0.18f, 0.12f);
            for (int i = 0; i < 6; i++)
            {
                float sd = i % 2 == 0 ? -1f : 1f, x = sd * (12.5f + pen.Next() * 4f), z = -2f - i * 3f;
                pen.Paint(beam).Tube(V(x, 0f, z), V(x, 2.3f, z), 0.24f, 0.17f, 7);
                for (int k = 0; k < 4; k++) Worn(pen, leaf, 0.16f).Boulder(V(x + pen.Next(-0.9f, 0.9f), 2.9f + pen.Next(-0.3f, 0.6f), z + pen.Next(-0.9f, 0.9f)), Vector3.one * pen.Next(1.6f, 2.4f), 0.2f, 0.12f);
            }
            // An American tank at the edge of the square
            Color olive = Items.Hex(0x525A3C);
            Crate(Worn(pen, olive), 2.5f, 0.8f, 5.0f, 6f, 1.15f, 6.5f, 0f, 0.86f); Crate(Worn(pen, olive), 2f, 0.75f, 2.3f, 6f, 1.9f, 6.3f, 0f, 0.78f);
            pen.Paint(SteelBar).Tube(V(6f, 1.95f, 5.2f), V(6f, 2.05f, 1.9f), 0.12f, 0.09f, 10);
            for (int s = -1; s <= 1; s += 2) { Crate(pen.Paint(Coal), 0.55f, 0.85f, 5.4f, 6f + s * 1.4f, 0.45f, 6.5f, 0f, 0.92f); for (int k = 0; k < 5; k++) pen.Paint(Pen.Shade(olive, 0.8f)).Tube(V(6f + s * 1.70f, 0.42f, 4.5f + k), V(6f + s * 1.10f, 0.42f, 4.5f + k), 0.34f, 0.34f, 12); }
            pen.Within(V(4.98f, 1.95f, 6.3f), Vector3.forward, Vector3.right, Vector3.up); pen.Paint(Items.Hex(0xE0DDCF)).Ring(Vector3.zero, 0f, 0.26f, 0.04f, 5); pen.At(Vector3.zero);
            // The beacon they came to light
            pen.Paint(SteelBar).Tube(V(-2.1f, 0f, -1.4f), V(-2.1f, 1.5f, -1.4f), 0.06f, 0.05f, 8);
            pen.Shine(new Color(0.34f, 0.76f, 1f)).Dome(V(-2.1f, 1.62f, -1.4f), Vector3.one * 0.15f, -1f, 1f, 12, 6);
        }

        // ------------------------------------------------------------ Kaliningrad, in the winter of 2094

        /// <summary>Old Königsberg under snow, the blocks of flats dark, and the field hospital that the Pact had cut off.</summary>
        static void DrawKaliningrad(Pen pen)
        {
            Ground(pen, Snow_, (x, z) => 0.10f * Mathf.Sin(x * 0.8f + 1f) * Mathf.Sin(z * 0.7f) * Mathf.Clamp01((new Vector2(x, z + 2.4f).magnitude - 2.4f) / 2.5f), 1.4f, 26, 0.05f);
            Street(pen, new Street_ { walls = new[] { Items.Hex(0x767A81), Items.Hex(0x646870), Items.Hex(0x868A8F) }, half = 6f, deep = 6f, low = 9f, high = 16f, lit = 0.10f, window = new Color(1f, 0.74f, 0.42f), snowed = true });
            Color wall = Items.Hex(0x6E6A64), red = Items.Hex(0xB01818);
            Crate(Worn(pen, wall, 0.05f), 12f, 6f, 5f, 0f, 3f, -6.5f); Crate(pen.Paint(Snow_), 12.3f, 0.35f, 5.3f, 0f, 6.15f, -6.5f);
            for (int k = -2; k <= 2; k++) if (k != 0) { Crate(pen.Paint(Pen.Shade(wall, 1.2f)), 1.3f, 1.7f, 0.1f, k * 2.3f, 3.1f, -3.98f); pen.Shine(new Color(0.70f, 0.44f, 0.20f)); Crate(pen, 1.0f, 1.4f, 0.12f, k * 2.3f, 3.1f, -3.97f); Crate(pen.Paint(Pen.Shade(wall, 0.6f)), 0.07f, 1.4f, 0.14f, k * 2.3f, 3.1f, -3.96f); }
            Crate(pen.Paint(Items.Hex(0xE2E4E6)), 2.2f, 2.2f, 0.08f, 0f, 4.7f, -3.98f); Crate(pen.Paint(red), 1.6f, 0.45f, 0.06f, 0f, 4.7f, -3.91f); Crate(pen, 0.45f, 1.6f, 0.06f, 0f, 4.7f, -3.91f);
            // The light spills out of the door
            pen.Shine(new Color(1f, 0.68f, 0.34f)); Crate(pen, 1.8f, 2.6f, 0.08f, 0f, 1.3f, -3.98f);
            for (int s = -1; s <= 1; s += 2) Crate(pen.Paint(Items.Hex(0x4C3A2A)), 0.16f, 2.8f, 0.24f, s * 0.98f, 1.4f, -3.92f);
            Crate(pen.Paint(Items.Hex(0x4C3A2A)), 2.2f, 0.18f, 0.26f, 0f, 2.76f, -3.92f);
            Bags(pen, Items.Hex(0x8E8C82), -4.2f, -3.2f, 2); Bags(pen, Items.Hex(0x8E8C82), 3.1f, -3.2f, 2);
            // A tram that burnt out
            Color tram = Items.Hex(0x3A2A22);
            Crate(Worn(pen, tram, 0.2f), 2.4f, 1.3f, 9f, -5.2f, 0.95f, 3f); Crate(pen.Paint(Coal), 2.3f, 1.1f, 8.8f, -5.2f, 2.1f, 3f); Crate(Worn(pen, tram), 2.5f, 0.25f, 9.1f, -5.2f, 2.75f, 3f); Crate(pen.Paint(Snow_), 2.5f, 0.2f, 9.1f, -5.2f, 2.97f, 3f);
            for (int k = 0; k < 8; k++) Crate(Worn(pen, tram, 0.2f), 2.44f, 1.1f, 0.16f, -5.2f, 2.1f, -1.3f + k * 1.23f);
            for (int i = 0; i < 5; i++) Hedgehog(pen, V(3.8f + i % 2 * 1.6f, 0f, 4f - i * 2.1f), i * 41f);
            pen.Paint(Coal).Tube(V(5.6f, 0f, 1.5f), V(5.6f, 0.8f, 1.5f), 0.34f, 0.36f, 12); Fire(pen, V(5.6f, 0.7f, 1.5f), 0.42f);
        }

        // ------------------------------------------------------------ Harbin, in the spring of 2095

        /// <summary>Central Street with its Russian fronts under the banners of the Pact, neon, and the square before Saint Sophia.</summary>
        static void DrawHarbin(Pen pen)
        {
            Paving(pen, Items.Hex(0x5E5046), 9.6f, -28f, 21f, 0.16f, 1.2f);
            Street(pen, new Street_ { walls = new[] { Items.Hex(0xBBA67C), Items.Hex(0xCCBB96), Items.Hex(0xA98C6C) }, half = 9f, deep = 5f, low = 8f, high = 13f, cornice = Items.Hex(0xDCD0B4), lit = 0.30f, window = new Color(1f, 0.70f, 0.36f) });
            var neon = new[] { new Color(1f, 0.20f, 0.52f), new Color(0.20f, 1f, 0.86f), new Color(1f, 0.34f, 0.20f), new Color(0.72f, 0.36f, 1f) };
            for (int i = 0; i < 9; i++)
            {
                float sd = i % 2 == 0 ? -1f : 1f, x = sd * 8.45f, y = 4f + i % 3, z = 6f - i * 3.4f;
                Crate(pen.Paint(Coal), 0.16f, 2.9f, 0.72f, x + sd * 0.06f, y, z);
                // Signs that read from top to bottom, one stroke next to another
                pen.Shine(neon[i % 4]);
                for (int k = 0; k < 4; k++)
                {
                    float up = y + 1.0f - k * 0.66f;
                    Crate(pen, 0.05f, 0.07f, 0.46f, x - sd * 0.05f, up + 0.2f, z); Crate(pen, 0.05f, 0.44f, 0.07f, x - sd * 0.05f, up, z + (k % 2 == 0 ? 0f : 0.14f)); Crate(pen, 0.05f, 0.07f, k % 2 == 0 ? 0.34f : 0.46f, x - sd * 0.05f, up - 0.1f, z);
                }
            }
            // Saint Sophia: red brick, a great green dome on its drum, four smaller ones, and golden crosses
            Color brick = Items.Hex(0x8E402C), green = Items.Hex(0x2F7050), gold = Items.Hex(0xD8A84A);
            const float Z = -20f;
            Crate(Worn(pen, brick, 0.04f), 8f, 9f, 8f, 0f, 4.5f, Z); Crate(Worn(pen, brick, 0.04f), 14f, 6f, 4.5f, 0f, 3f, Z); Crate(Worn(pen, brick, 0.04f), 4.5f, 6f, 14f, 0f, 3f, Z);
            Gable(pen, green, 0f, 6f, Z, 4.9f, 14.2f, 1.9f);
            foreach (float y in new[] { 3.4f, 5.9f }) { Crate(pen.Paint(Items.Hex(0xC9A27C)), 14.2f, 0.18f, 4.7f, 0f, y, Z); Crate(pen, 4.7f, 0.18f, 14.2f, 0f, y, Z); }
            Crate(pen.Paint(Items.Hex(0xC9A27C)), 8.25f, 0.26f, 8.25f, 0f, 8.9f, Z);
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 2; k++) { Crate(pen.Paint(Coal), 0.55f, 1.7f, 0.12f, s * (1.4f + k * 4.0f), k == 0 ? 7.4f : 4.4f, k == 0 ? Z + 4.02f : Z + 2.27f); }
            pen.Paint(brick).Tube(V(0f, 9f, Z), V(0f, 13f, Z), 2.65f, 2.45f, 16);
            for (int i = 0; i < 12; i++) { float a = i / 12f * Mathf.PI * 2f; pen.Paint(Coal).Box(V(Mathf.Cos(a) * 2.52f, 11.1f, Z + Mathf.Sin(a) * 2.52f), new Vector3(0.42f, 1.7f, 0.42f)); }
            Onion(pen, green, gold, V(0f, 14.6f, Z), 3.1f);
            foreach (var (dx, dz) in new[] { (-3.4f, 3.4f), (3.4f, 3.4f), (-3.4f, -3.4f), (3.4f, -3.4f) }) { Crate(Worn(pen, brick), 1.6f, 2.2f, 1.6f, dx, 10f, Z + dz); Onion(pen, green, gold, V(dx, 12f, Z + dz), 1.1f); }
            for (int k = 0; k < 3; k++) Crate(pen.Paint(k % 2 == 0 ? Items.Hex(0xC9A27C) : brick), 3.8f - k * 0.5f, 5.0f - k * 0.4f, 0.14f, 0f, 2.5f - k * 0.2f, Z + 7.05f + k * 0.05f);
            pen.Shine(new Color(0.86f, 0.46f, 0.18f)); Crate(pen, 2.0f, 3.5f, 0.12f, 0f, 1.75f, Z + 7.22f);
            // Red, with a golden sun
            for (int sd = -1; sd <= 1; sd += 2)
                for (int k = 0; k < 3; k++)
                {
                    float x = sd * 8.42f, z = 0.8f - k * 6.6f;
                    Crate(pen.Paint(Items.Hex(0xA81212)), 0.06f, 5.2f, 1.8f, x, 6.5f, z); Crate(pen.Paint(gold), 0.08f, 0.12f, 1.8f, x, 3.95f, z);
                    pen.Within(V(x - sd * 0.05f, 7.3f, z), Vector3.forward * sd, Vector3.right * sd, Vector3.up);
                    pen.Shine(new Color(1f, 0.66f, 0.16f)).Ring(Vector3.zero, 0f, 0.42f, 0.03f, 20);
                    pen.At(Vector3.zero);
                }
            // The Pact's last line
            Bags(pen, Items.Hex(0x7A6A50), -4.4f, -11.4f, 3); Bags(pen, Items.Hex(0x7A6A50), 1.8f, -11.4f, 3);
            Rubble(pen, Items.Hex(0x7A6656), 30, 4.4f, 4f, -14f, 4f);
            Fire(pen, V(-6.5f, 0f, -4f), 0.9f); Fire(pen, V(6.8f, 0f, -9f), 1.0f);
        }

        /// <summary>A dome that comes to a point, and a cross on it.</summary>
        static void Onion(Pen pen, Color skin, Color gold, Vector3 at, float r)
        {
            pen.Paint(skin).Dome(at, new Vector3(r, r * 1.15f, r), -0.75f, 0.86f, 24, 10);
            pen.Paint(skin).Tube(at + new Vector3(0f, r * 0.97f, 0f), at + new Vector3(0f, r * 1.45f, 0f), r * 0.52f, r * 0.17f, 18, false).Tube(at + new Vector3(0f, r * 1.45f, 0f), at + new Vector3(0f, r * 1.95f, 0f), r * 0.17f, r * 0.03f, 12, false);
            pen.Paint(gold).Dome(at + new Vector3(0f, r * 1.98f, 0f), Vector3.one * r * 0.09f, -1f, 1f, 10, 6).Box(at + new Vector3(0f, r * 2.35f, 0f), new Vector3(r * 0.05f, r * 0.72f, r * 0.05f)).Box(at + new Vector3(0f, r * 2.46f, 0f), new Vector3(r * 0.44f, r * 0.05f, r * 0.05f)).Box(at + new Vector3(0f, r * 2.24f, 0f), new Vector3(r * 0.26f, r * 0.05f, r * 0.05f));
        }

        // ------------------------------------------------------------ what they carry

        /// <summary>A rifle of the war, the grip at the origin and the barrel along +z.</summary>
        public static void DrawRifle(Pen pen, bool pact)
        {
            Color body = pact ? Items.Hex(0x2C3230) : Items.Hex(0x2A2C31), trim = pact ? Items.Hex(0x7A1C16) : Items.Hex(0x4F5A46);
            pen.Paint(body).Box(0f, 0.03f, 0.12f, 0.050f, 0.095f, 0.48f).Box(0f, -0.070f, -0.01f, 0.036f, 0.13f, 0.050f).Box(0f, 0.010f, -0.24f, 0.040f, 0.12f, 0.26f, 0.9f);
            pen.Paint(trim).Box(0f, -0.085f, 0.17f, 0.032f, 0.17f, 0.065f).Box(0f, 0.045f, 0.36f, 0.056f, 0.060f, 0.20f);
            pen.Paint(SteelBar).Tube(new Vector3(0f, 0.045f, 0.40f), new Vector3(0f, 0.045f, 0.72f), 0.014f, 0.014f, 8).Tube(new Vector3(0f, 0.045f, 0.70f), new Vector3(0f, 0.045f, 0.77f), 0.021f, 0.021f, 8).Box(0f, 0.105f, 0.10f, 0.026f, 0.036f, 0.17f);
        }

        /// <summary>Their son, in an army blanket. He lies along x, with his face up and his head at the end of it.</summary>
        public static void DrawChild(Pen pen)
        {
            Color blanket = Items.Hex(0x5A5E3A);
            pen.Paint(blanket).Dome(new Vector3(-0.03f, 0f, 0f), new Vector3(0.21f, 0.078f, 0.094f), -1f, 1f, 18, 9).Dome(new Vector3(0.10f, 0.008f, 0f), new Vector3(0.14f, 0.086f, 0.102f), -1f, 1f, 18, 9);
            pen.Paint(Pen.Shade(blanket, 1.18f)).Dome(new Vector3(0.232f, -0.008f, 0f), new Vector3(0.095f, 0.068f, 0.090f), -1f, 0.5f, 18, 8);
            pen.Paint(Items.Hex(0xD8A488)).Dome(new Vector3(0.235f, 0.036f, 0f), new Vector3(0.066f, 0.060f, 0.058f), -1f, 1f, 16, 9).Dome(new Vector3(0.236f, 0.095f, 0f), new Vector3(0.010f, 0.010f, 0.009f), -1f, 1f, 8, 4);
            pen.Paint(Items.Hex(0x1E1614)).Dome(new Vector3(0.268f, 0.036f, 0f), new Vector3(0.056f, 0.059f, 0.060f), -1f, 1f, 14, 7);
        }
    }
}
