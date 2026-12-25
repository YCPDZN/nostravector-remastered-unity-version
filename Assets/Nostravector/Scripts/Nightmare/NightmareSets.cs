using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Where the nightmares of Chapter III take place, drawn with the pen: the plain of Carax under its black hole, the throne hall of
    /// Alphinos on Aridaxx, Obra-Spira before and after, a world of the Rim, a rock over Obra-Spira, a world of the Conqrix Empire, a city
    /// of the Grob that is being purged, and the cabin in which the wanderer wakes up. Thrones are at -z; the hole, the galaxy and the
    /// burning world are there too. The war that the Humans remember is in NightmareWar.cs, what the Grek see in
    /// NightmareProphecy.cs, and Steca and Mintropolis in NightmareScourge.cs.
    /// </summary>
    public static partial class NightmareSets
    {
        /// <summary>How a place is lit. The two lights behind people follow the camera; the key comes over its shoulder.</summary>
        public class Mood
        {
            public Color sky, middle, ground, key, rim, other;
            public float power, rims, stars;
            /// <summary>Degrees that the key stands to the side of the camera, and above it.</summary>
            public float side = 38f, high = 34f;
        }

        public const string Carax = "carax", Alphinos = "alphinos", Cabin = "cabin", Spira = "spira", Fallen = "spiraFall", Rim = "rim", Rock_ = "void", Conqrix = "conqrix", Purge = "purge", Eris = "eris", Citadel = "citadel";

        static readonly Mood
            Fields = new Mood
            {
                sky = new Color(0.150f, 0.075f, 0.036f), middle = new Color(0.110f, 0.052f, 0.026f), ground = new Color(0.050f, 0.024f, 0.012f),
                key = new Color(1f, 0.74f, 0.50f), rim = new Color(1f, 0.42f, 0.12f), other = new Color(1f, 0.28f, 0.10f), power = 0.95f, rims = 34f, stars = 1f
            },
            Hall = new Mood
            {
                sky = new Color(0.085f, 0.060f, 0.095f), middle = new Color(0.080f, 0.055f, 0.060f), ground = new Color(0.045f, 0.026f, 0.022f),
                key = new Color(1f, 0.80f, 0.60f), rim = new Color(1f, 0.62f, 0.22f), other = new Color(0.72f, 0.30f, 1f), power = 0.90f, rims = 30f
            },
            Ship = new Mood
            {
                sky = new Color(0.110f, 0.135f, 0.180f), middle = new Color(0.075f, 0.090f, 0.120f), ground = new Color(0.040f, 0.045f, 0.055f),
                key = new Color(0.86f, 0.93f, 1f), rim = new Color(0.45f, 0.72f, 1f), other = new Color(1f, 0.72f, 0.45f), power = 0.80f, rims = 16f, stars = 1f
            };

        static readonly Mood
            Throne_ = new Mood
            {
                sky = new Color(0.085f, 0.075f, 0.170f), middle = new Color(0.050f, 0.046f, 0.105f), ground = new Color(0.026f, 0.040f, 0.050f),
                key = new Color(0.86f, 0.84f, 1f), rim = new Color(0.36f, 1f, 0.70f), other = new Color(0.52f, 0.42f, 1f), power = 0.95f, rims = 40f, stars = 1f
            },
            Lost = new Mood
            {
                sky = new Color(0.135f, 0.055f, 0.075f), middle = new Color(0.105f, 0.042f, 0.040f), ground = new Color(0.065f, 0.026f, 0.014f),
                key = new Color(1f, 0.76f, 0.62f), rim = new Color(1f, 0.34f, 0.16f), other = new Color(1f, 0.22f, 0.12f), power = 0.90f, rims = 46f, stars = 0.6f
            },
            Evening = new Mood
            {
                sky = new Color(0.115f, 0.105f, 0.130f), middle = new Color(0.120f, 0.078f, 0.058f), ground = new Color(0.060f, 0.040f, 0.028f),
                key = new Color(1f, 0.78f, 0.58f), rim = new Color(1f, 0.52f, 0.22f), other = new Color(0.50f, 1f, 0.18f), power = 0.95f, rims = 42f
            },
            Dark_ = new Mood
            {
                sky = new Color(0.065f, 0.058f, 0.085f), middle = new Color(0.080f, 0.044f, 0.038f), ground = new Color(0.120f, 0.044f, 0.016f),
                key = new Color(0.90f, 0.88f, 1f), rim = new Color(1f, 0.40f, 0.16f), other = new Color(0.48f, 1f, 0.16f), power = 0.85f, rims = 46f, stars = 1f
            };

        static readonly Mood
            Young = new Mood
            {
                sky = new Color(0.360f, 0.335f, 0.590f), middle = new Color(0.300f, 0.225f, 0.460f), ground = new Color(0.250f, 0.115f, 0.370f),
                key = new Color(0.90f, 0.90f, 1f), rim = new Color(0.62f, 0.28f, 1f), other = new Color(0.26f, 0.92f, 1f), power = 2.35f, rims = 78f, stars = 1.6f
            },
            Pyres = new Mood
            {
                sky = new Color(0.300f, 0.165f, 0.140f), middle = new Color(0.300f, 0.125f, 0.080f), ground = new Color(0.230f, 0.075f, 0.038f),
                key = new Color(1f, 0.84f, 0.72f), rim = new Color(1f, 0.32f, 0.12f), other = new Color(1f, 0.16f, 0.10f), power = 1.65f, rims = 58f, stars = 0.3f
            };

        static readonly Mood
            Ice = new Mood
            {
                sky = new Color(0.200f, 0.300f, 0.480f), middle = new Color(0.170f, 0.300f, 0.380f), ground = new Color(0.230f, 0.250f, 0.400f),
                key = new Color(0.86f, 0.94f, 1f), rim = new Color(0.30f, 1f, 0.74f), other = new Color(0.68f, 0.46f, 1f), power = 1.55f, rims = 60f, stars = 1.7f
            },
            Court = new Mood
            {
                sky = new Color(0.290f, 0.330f, 0.500f), middle = new Color(0.235f, 0.270f, 0.420f), ground = new Color(0.210f, 0.190f, 0.340f),
                key = new Color(0.94f, 0.95f, 1f), rim = new Color(0.42f, 0.88f, 1f), other = new Color(0.72f, 0.44f, 1f), power = 1.25f, rims = 52f, stars = 1.7f
            };

        public static Mood Of(string set) => set switch { Eris => Ice, Citadel => Court, Conqrix => Young, Purge => Pyres, Carax => Fields, Alphinos => Hall, Spira => Throne_, Fallen => Lost, Rim => Evening, Rock_ => Dark_,
            Nowhere => Nothing, London => Blitz, Dover => Moonlit, Beach => Grey, Wreck => Grey, Normandy => Summer, Kaliningrad => Winter, Harbin => Neon, Stars => Void_, Black => Conquest, Shards => Glazed, Invasion => Plains, Mintropolis => Forge, Breach => Forge, Vigil => Forge, Quenched => Extinct, _ => Ship };

        static readonly Color Soil = Items.Hex(0x4A2C17), Rock = Items.Hex(0x33200F), Shell = Items.Hex(0x6B5D4C), Stone = Items.Hex(0x3C3540), Pale = Items.Hex(0x6A6070), Gold = Items.Hex(0xB98532),
            Carpet = Items.Hex(0x5E0F16), Purple = Items.Hex(0x35124E), Dark = Items.Hex(0x17141B), Hull = Items.Hex(0x59626E), Deep = Items.Hex(0x262B33);

        /// <summary>Builds it under a new object.</summary>
        public static Transform Build(string set, Transform parent)
        {
            var root = new GameObject(set).transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(set.Length * 31);
            if (set == Carax) DrawCarax(pen);
            else if (set == Alphinos) DrawAlphinos(pen);
            else if (set == Spira) DrawSpira(pen, false);
            else if (set == Fallen) DrawSpira(pen, true);
            else if (set == Rim) DrawRim(pen);
            else if (set == Rock_) DrawRock(pen);
            else if (set == Conqrix) DrawConqrix(pen);
            else if (set == Purge) DrawPurge(pen);
            else if (set == Eris) DrawEris(pen);
            else if (set == Citadel) DrawCitadel(pen);
            else if (set == Nowhere) DrawNowhere(pen);
            else if (set == London) DrawLondon(pen);
            else if (set == Dover) DrawDover(pen);
            else if (set == Beach || set == Wreck) DrawBeach(pen, set == Wreck);
            else if (set == Normandy) DrawNormandy(pen);
            else if (set == Kaliningrad) DrawKaliningrad(pen);
            else if (set == Harbin) DrawHarbin(pen);
            else if (set == Stars) DrawStars(pen);
            else if (set == Black) DrawBlack(pen);
            else if (set == Shards) DrawShards(pen);
            else if (!DrawScourge(pen, set)) DrawCabin(pen);
            // Indoors only people throw shadows: the key light comes from behind the camera, straight through the roof.
            Shown.Under(root, pen, set, set == Carax);
            if (set == Carax) Hole(root);
            Furnish(root, set);
            Foretell(root, set);
            Smoulder(root, set);
            if (set == Cabin) Earth(root);
            if (set == Spira || set == Fallen) Galaxy(root, new Vector3(-14f, 46f, -95f), set == Spira ? 82f : 60f, -23f);
            if (set == Fallen)
            {
                Ball(root, "BurningWorld", new Vector3(30f, 23f, -70f), 20f, "A world of the empire");
                Motes.Begin(root, new Color(1f, 0.50f, 0.16f), 220, "Embers").Drift(PhoneGraphics.Sparing ? 90 : 220, new Bounds(new Vector3(0f, 6f, -9f), new Vector3(34f, 13f, 30f)));
            }
            if (set == Rim) Dusk(root);
            if (set == Conqrix)
            {
                Galaxy(root, new Vector3(-46f, 58f, -120f), 74f, 31f);
                Haze(root);
                Motes.Begin(root, NightmareMagic.Dark, 160, "Sparks out of the ground").Drift(PhoneGraphics.Sparing ? 60 : 160, new Bounds(new Vector3(0f, 4f, 0f), new Vector3(36f, 9f, 34f)));
                Motes.Begin(root, new Color(1f, 0.42f, 0.12f), 80, "Embers").Drift(PhoneGraphics.Sparing ? 30 : 80, new Bounds(CragAt + new Vector3(0f, 1.6f, 0f), new Vector3(9f, 7f, 6f)));
            }
            if (set == Eris || set == Citadel) Northern(root, set == Eris);
            if (set == Purge)
            {
                Dusk(root);
                Motes.Begin(root, new Color(1f, 0.42f, 0.12f), 260, "Embers").Drift(PhoneGraphics.Sparing ? 100 : 260, new Bounds(new Vector3(0f, 6f, -2f), new Vector3(34f, 13f, 34f)));
            }
            if (set == Rock_)
            {
                Galaxy(root, new Vector3(48f, 34f, 150f), 80f, -29f);
                Ball(root, "BurningWorld", World, WorldSize * 2f, "Obra-Spira").localRotation = Quaternion.Euler(18f, 40f, 0f);
                Fleet.Begin(root, World, WorldSize, PhoneGraphics.Sparing ? 16 : 36);
            }
            return root;
        }

        static Pen Worn(Pen pen, Color c, float by = 0.10f) => pen.Paint(Pen.Shade(c, pen.Next(1f - by, 1f + by)));

        // ------------------------------------------------------------ Carax

        public static readonly Vector3 HoleAt = new Vector3(-9f, 22f, -88f);
        public const float HoleSize = 11f;

        static void Hole(Transform root)
        {
            var sheet = new Mesh { name = "Hole" };
            sheet.vertices = new[] { new Vector3(-5f, -5f, 0f), new Vector3(-5f, 5f, 0f), new Vector3(5f, 5f, 0f), new Vector3(5f, -5f, 0f) };
            sheet.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
            sheet.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            sheet.RecalculateBounds();
            var hole = Shown.Mesh(root, sheet, Resources.Load<Material>("Nightmare/BlackHole"), "The black hole", false).transform;
            hole.localPosition = HoleAt;
            hole.localRotation = Quaternion.LookRotation(HoleAt - new Vector3(0f, 1.4f, 2f)) * Quaternion.Euler(0f, 0f, 14f);
            hole.localScale = Vector3.one * HoleSize;
        }

        /// <summary>Nothing grows, and there is no air. Six homes, and rock.</summary>
        static void DrawCarax(Pen pen)
        {
            // The ground swells a little further out. Where people stand it is flat.
            float High(float x, float z)
            {
                float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 7f) / 26f);
                return far * (1.5f * Mathf.Sin(x * 0.13f + 1.3f) * Mathf.Cos(z * 0.11f) + 0.5f * Mathf.Sin(x * 0.41f) * Mathf.Sin(z * 0.37f + 2f)) - 1.1f * far * far;
            }
            const float Step = 3.2f;
            for (int i = -22; i < 22; i++)
                for (int k = -26; k < 14; k++)
                {
                    float x = i * Step, z = k * Step;
                    Vector3 P(float u, float v) => new Vector3(u, High(u, v), v);
                    Worn(pen, Soil, 0.13f).Quad(P(x, z), P(x, z + Step), P(x + Step, z + Step), P(x + Step, z));
                }
            for (int i = 0; i < 70; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(4.6f, 34f), size = pen.Next(0.15f, 0.55f) * (1f + r * 0.05f);
                Vector3 at = new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                // Nothing in front of the cameras.
                if (at.z > 0.5f && at.z < 8f && Mathf.Abs(at.x) < 6f) continue;
                at.y = High(at.x, at.z) + size * 0.12f;
                pen.Paint(Rock).Boulder(at, new Vector3(size * 1.4f, size * 0.8f, size), 0.20f);
            }
            // The rim of the plain
            for (int i = 0; i < 26; i++)
            {
                float a = i / 26f * Mathf.PI * 2f + pen.Next(-0.08f, 0.08f), r = pen.Next(62f, 74f), tall = pen.Next(7f, 17f);
                pen.Paint(Pen.Shade(Rock, 0.8f)).Boulder(new Vector3(Mathf.Sin(a) * r, -2f, Mathf.Cos(a) * r), new Vector3(pen.Next(15f, 24f), tall, pen.Next(10f, 16f)), 0.24f, 0.10f);
            }
            foreach (var (x, z, turn, size) in new[] { (-7.5f, -9f, 20f, 1f), (7.2f, -7.5f, -25f, 1.1f), (-13f, -17f, 30f, 1.2f), (13.5f, -16f, -15f, 1.15f), (3.8f, -20f, 5f, 1.1f), (-12f, 2.5f, 80f, 1f) })
                Home(pen, new Vector3(x, High(x, z), z), turn, size);
        }

        /// <summary>A pressure dome with a lock, a tank and one lit window.</summary>
        static void Home(Pen pen, Vector3 at, float turn, float s)
        {
            pen.At(at, turn);
            Worn(pen, Shell).Tube(new Vector3(0f, -0.3f, 0f), new Vector3(0f, 0.7f, 0f) * s, 2.35f * s, 2.3f * s, 20, false);
            Worn(pen, Shell).Dome(new Vector3(0f, 0.7f * s, 0f), new Vector3(2.3f, 1.75f, 2.3f) * s, 0f, 1f, 20, 6);
            pen.Paint(Deep).Tube(new Vector3(0f, 0.62f, 0f) * s, new Vector3(0f, 0.80f, 0f) * s, 2.42f * s, 2.42f * s, 20);
            Worn(pen, Shell).Box(0f, 0.85f * s, 2.35f * s, 1.5f * s, 2.0f * s, 1.3f * s, 0.86f);
            pen.Paint(Dark).Box(0f, 0.80f * s, 3.0f * s, 0.95f * s, 1.65f * s, 0.10f * s);
            pen.Paint(Deep).Tube(new Vector3(-2.7f, 0.5f, 0.4f) * s, new Vector3(-2.7f, 0.5f, -1.4f) * s, 0.42f * s, 0.42f * s, 12);
            pen.Paint(Deep).Tube(new Vector3(0.7f, 2.0f, -0.5f) * s, new Vector3(0.7f, 3.7f, -0.5f) * s, 0.05f, 0.03f, 6);
            pen.Shine(new Color(0.85f, 0.42f, 0.14f)).Quad(new Vector3(1.30f, 1.05f, 2.12f) * s, new Vector3(1.24f, 1.55f, 1.98f) * s, new Vector3(1.78f, 1.55f, 1.52f) * s, new Vector3(1.86f, 1.05f, 1.62f) * s);
            pen.Shine(new Color(0.75f, 0.07f, 0.04f)).Box(new Vector3(0.7f, 3.72f, -0.5f) * s, Vector3.one * 0.10f);
            pen.At(Vector3.zero);
        }

        // ------------------------------------------------------------ Alphinos

        /// <summary>Where the hall ends, and how wide and high it is.</summary>
        const float Back = -17f, Front = 13f, Half = 7.4f, High = 9.6f;

        static void DrawAlphinos(Pen pen)
        {
            // Flagstones, darker towards the walls
            for (int i = -5; i < 5; i++)
                for (float z = Back; z < Front - 0.1f; z += 1.5f)
                {
                    float x = i * 1.5f + 0.75f;
                    Worn(pen, Color.Lerp(Pale, Stone, Mathf.Abs(x) / Half), 0.14f).Box(x, -0.05f, z + 0.75f, 1.47f, 0.10f, 1.47f);
                }
            pen.Paint(Dark).Box(0f, -0.16f, (Back + Front) * 0.5f, Half * 2f + 1f, 0.12f, Front - Back);
            pen.Paint(Carpet).Box(0f, 0.008f, -0.6f, 2.9f, 0.016f, 26.4f);
            for (int s = -1; s <= 1; s += 2) pen.Paint(Gold).Box(s * 1.38f, 0.012f, -0.6f, 0.09f, 0.016f, 26.4f);

            // Walls between the columns, and tall windows with the evening behind them
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 7; i++)
                {
                    float z = -14f + i * 4.2f;
                    Column(pen, s * 5.0f, z);
                    float mid = z + 2.1f, x = s * Half;
                    Worn(pen, Stone, 0.05f).Box(x + s * 0.3f, High * 0.5f, mid, 0.6f, High, 2.3f);
                    Worn(pen, Stone, 0.05f).Box(x + s * 0.3f, 1.0f, z, 0.6f, 2.0f, 1.9f);
                    Worn(pen, Stone, 0.05f).Box(x + s * 0.3f, 8.5f, z, 0.6f, 2.2f, 1.9f);
                    pen.Shine(new Color(0.50f, 0.23f, 0.10f)).Quad(new Vector3(x + s * 0.2f, 2.0f, z - 0.95f), new Vector3(x + s * 0.2f, 7.4f, z - 0.95f), new Vector3(x + s * 0.2f, 7.4f, z + 0.95f), new Vector3(x + s * 0.2f, 2.0f, z + 0.95f));
                    for (int b = 1; b < 4; b++) pen.Paint(Dark).Box(x + s * 0.12f, 2f + b * 1.35f, z, 0.08f, 0.09f, 1.9f);
                    pen.Paint(Dark).Box(x + s * 0.12f, 4.7f, z, 0.08f, 5.4f, 0.09f);
                    if (i < 6) Banner(pen, s * (Half - 0.10f), mid, s);
                }
            for (int s = -1; s <= 1; s += 2) Worn(pen, Stone, 0.05f).Box(s * (Half + 0.3f), High * 0.5f, Back + 1.03f, 0.6f, High, 2.1f);
            // The roof is lost in the dark, but for its ribs
            pen.Paint(Dark).Box(0f, High + 0.2f, (Back + Front) * 0.5f, Half * 2f + 1f, 0.4f, Front - Back);
            for (int i = 0; i < 7; i++) Worn(pen, Stone).Box(0f, High - 0.35f, -14f + i * 4.2f, Half * 2f, 0.7f, 0.7f);

            // The end with the throne
            Worn(pen, Stone, 0.03f).Box(0f, High * 0.5f, Back - 0.2f, Half * 2f + 1f, High, 0.5f);
            for (int i = 0; i < 3; i++) Worn(pen, Pale, 0.05f).Box(0f, 0.10f + i * 0.20f, -14.6f - i * 0.25f, 7.2f - i * 0.9f, 0.20f, 4.2f - i * 0.5f);
            Throne(pen, new Vector3(0f, 0.6f, -15.4f));
            for (int s = -1; s <= 1; s += 2)
            {
                Brazier(pen, new Vector3(s * 2.9f, 0f, -12.0f));
                Brazier(pen, new Vector3(s * 3.4f, 0f, -2.0f));
                Brazier(pen, new Vector3(s * 3.4f, 0f, 7.0f));
                pen.Paint(Purple).Box(s * 2.7f, 5.4f, Back + 0.12f, 1.7f, 6.4f, 0.06f);
                pen.Paint(Gold).Box(s * 2.7f, 2.2f, Back + 0.13f, 1.7f, 0.14f, 0.08f);
            }
            // The sun of the Empire over the throne
            pen.Within(new Vector3(0f, 6.6f, Back + 0.12f), Vector3.right, Vector3.forward, Vector3.down);
            pen.Paint(Gold).Ring(Vector3.zero, 0.85f, 1.05f, 0.10f, 40).Ring(Vector3.zero, 0f, 0.38f, 0.12f, 30);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6f;
                Vector3 way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                pen.Paint(Gold).Tube(way * 1.10f, way * (i % 2 == 0 ? 1.75f : 1.42f), 0.075f, 0.004f, 6);
            }
            pen.At(Vector3.zero);

            // The doors they came through stand open
            Worn(pen, Stone, 0.03f).Box(-4.9f, High * 0.5f, Front + 0.2f, 5.2f, High, 0.5f);
            Worn(pen, Stone, 0.03f).Box(4.9f, High * 0.5f, Front + 0.2f, 5.2f, High, 0.5f);
            Worn(pen, Stone, 0.03f).Box(0f, 8.0f, Front + 0.2f, 4.7f, 3.2f, 0.5f);
            for (int s = -1; s <= 1; s += 2) pen.Paint(Purple).Box(s * 2.55f, 3.1f, Front - 1.0f, 0.16f, 6.2f, 2.1f);
// Outside, Alphinos in the last of the light, with its towers black before it
            float far = Front + 16f;
            pen.Shine(new Color(0.40f, 0.13f, 0.07f)).Quad(new Vector3(-22f, -1f, far), new Vector3(22f, -1f, far), new Vector3(22f, 5.5f, far), new Vector3(-22f, 5.5f, far));
            pen.Shine(new Color(0.27f, 0.08f, 0.08f)).Quad(new Vector3(-22f, 5.5f, far), new Vector3(22f, 5.5f, far), new Vector3(22f, 18f, far), new Vector3(-22f, 18f, far));
            pen.Paint(Dark).Box(0f, -0.08f, Front + 8f, 44f, 0.14f, 16f);
            for (int i = 0; i < 22; i++)
            {
                float x = -15.5f + i * 1.5f + pen.Next(-0.4f, 0.4f), wide = pen.Next(0.35f, 0.8f), tall = pen.Next(2.4f, 7.5f), z = far - pen.Next(0.8f, 3.5f);
                pen.Paint(Pen.Shade(Dark, 0.45f)).Tube(new Vector3(x, 0f, z), new Vector3(x, tall, z), wide, wide * 0.8f, 8, false).Tube(new Vector3(x, tall, z), new Vector3(x, tall + wide * 3.2f, z), wide * 0.95f, 0.01f, 8, false);
            }
        }

        static void Column(Pen pen, float x, float z)
        {
            pen.At(new Vector3(x, 0f, z));
            Worn(pen, Pale).Box(0f, 0.22f, 0f, 1.35f, 0.44f, 1.35f, 0.92f);
            Worn(pen, Pale).Tube(new Vector3(0f, 0.44f, 0f), new Vector3(0f, High - 1.6f, 0f), 0.50f, 0.43f, 16, false);
            pen.Paint(Gold).Tube(new Vector3(0f, 0.44f, 0f), new Vector3(0f, 0.60f, 0f), 0.56f, 0.53f, 16);
            pen.Paint(Gold).Tube(new Vector3(0f, High - 1.75f, 0f), new Vector3(0f, High - 1.45f, 0f), 0.47f, 0.60f, 16);
            Worn(pen, Pale).Box(0f, High - 1.05f, 0f, 1.30f, 0.8f, 1.30f);
            pen.At(Vector3.zero);
        }

        static void Banner(Pen pen, float x, float z, int s)
        {
            pen.Paint(Purple).Box(x, 5.2f, z, 0.05f, 4.8f, 1.25f);
            pen.Paint(Gold).Box(x - s * 0.02f, 2.86f, z, 0.06f, 0.12f, 1.25f).Box(x - s * 0.02f, 7.55f, z, 0.08f, 0.10f, 1.45f);
            pen.Within(new Vector3(x - s * 0.03f, 5.6f, z), Vector3.up, new Vector3(-s, 0f, 0f), new Vector3(0f, 0f, s));
            pen.Paint(Gold).Ring(Vector3.zero, 0.24f, 0.32f, 0.03f, 24);
            pen.At(Vector3.zero);
        }

        static void Throne(Pen pen, Vector3 at)
        {
            pen.At(at);
            pen.Paint(Gold).Box(0f, 0.24f, 0f, 1.45f, 0.48f, 1.10f, 0.95f);
            pen.Paint(Purple).Box(0f, 0.53f, 0.05f, 1.05f, 0.12f, 0.95f);
            pen.Paint(Gold).Box(0f, 1.75f, -0.50f, 1.40f, 2.60f, 0.18f, 0.72f);
            pen.Paint(Purple).Box(0f, 1.60f, -0.40f, 0.92f, 1.90f, 0.06f, 0.80f);
            for (int s = -1; s <= 1; s += 2)
            {
                pen.Paint(Gold).Box(s * 0.65f, 0.80f, 0.05f, 0.18f, 0.12f, 1.05f).Box(s * 0.65f, 0.62f, 0.50f, 0.16f, 0.34f, 0.14f);
                pen.Paint(Gold).Tube(new Vector3(s * 0.56f, 2.9f, -0.5f), new Vector3(s * 0.70f, 3.75f, -0.5f), 0.09f, 0.01f, 8);
            }
            pen.Paint(Gold).Tube(new Vector3(0f, 3.0f, -0.5f), new Vector3(0f, 4.1f, -0.5f), 0.13f, 0.01f, 8);
            pen.At(Vector3.zero);
        }

        static void Brazier(Pen pen, Vector3 at)
        {
            pen.At(at);
            pen.Paint(Dark).Tube(Vector3.zero, new Vector3(0f, 0.10f, 0f), 0.30f, 0.26f, 10).Tube(new Vector3(0f, 0.1f, 0f), new Vector3(0f, 1.05f, 0f), 0.05f, 0.05f, 8);
            pen.Paint(Gold).Tube(new Vector3(0f, 1.05f, 0f), new Vector3(0f, 1.32f, 0f), 0.10f, 0.36f, 14);
            pen.Shine(new Color(1f, 0.40f, 0.10f)).Tube(new Vector3(0f, 1.30f, 0f), new Vector3(0.02f, 1.78f, 0f), 0.24f, 0.01f, 10, false);
            pen.Shine(new Color(1f, 0.70f, 0.30f)).Tube(new Vector3(0.03f, 1.30f, 0.02f), new Vector3(0f, 1.58f, 0f), 0.14f, 0.01f, 8, false);
            pen.At(Vector3.zero);
        }

        // ------------------------------------------------------------ Obra-Spira

        static readonly Color Glass = Items.Hex(0x1C182C), Silver = Items.Hex(0x9AA8AE), Way = Items.Hex(0x221D3A), Night = Items.Hex(0x1B1830), Ash = Items.Hex(0x1E1216),
            Mint = new Color(0.36f, 1f, 0.68f), Ember = new Color(1f, 0.36f, 0.16f);

        /// <summary>The square that Cyrannus is on. It is so far away that it does not matter where one stands.</summary>
        static void Galaxy(Transform root, Vector3 at, float size, float turn)
        {
            var sheet = new Mesh { name = "Cyrannus" };
            sheet.vertices = new[] { new Vector3(-1f, -1f, 0f), new Vector3(-1f, 1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(1f, -1f, 0f) };
            sheet.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            sheet.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
            sheet.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            sheet.RecalculateBounds();
            var it = Shown.Mesh(root, sheet, Resources.Load<Material>("Nightmare/CyrannusSky"), "Cyrannus", false).transform;
            it.localPosition = at;
            it.localRotation = Quaternion.LookRotation(at - new Vector3(0f, 2f, 0f)) * Quaternion.Euler(0f, 0f, turn);
            it.localScale = new Vector3(size, size * 0.62f, 1f);
        }

        static Transform Ball(Transform root, string material, Vector3 at, float wide, string name)
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.Destroy(ball.GetComponent<Collider>());
            ball.name = name;
            ball.transform.SetParent(root, false);
            ball.transform.localPosition = at;
            ball.transform.localScale = Vector3.one * wide;
            var skin = ball.GetComponent<MeshRenderer>();
            skin.sharedMaterial = Resources.Load<Material>("Nightmare/" + material);
            skin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return ball.transform;
        }

        /// <summary>
        /// The first world of the Oilkoumene Empire: black glass that twists as it climbs, a road between lights, and at its end a throne
        /// under nine horns. On the night it was lost some of the spires lean, and all of the light is fire.
        /// </summary>
        static void DrawSpira(Pen pen, bool lost)
        {
            var light = lost ? Ember : Mint;
            var floor = lost ? Ash : Night;
            for (int i = -9; i < 9; i++)
                for (int k = -11; k < 7; k++)
                {
                    float x = i * 4f + 2f, z = k * 4f + 2f;
                    Worn(pen, floor, 0.16f).Box(x, -0.05f, z, 3.96f, 0.10f, 3.96f);
                }
            pen.Paint(Pen.Shade(floor, 0.6f)).Box(0f, -0.20f, -8f, 190f, 0.16f, 190f);
            pen.Paint(Way).Box(0f, 0.02f, -2.4f, 3.7f, 0.04f, 30f);
            for (int s = -1; s <= 1; s += 2) pen.Shine(light).Box(s * 1.92f, 0.03f, -2.4f, 0.08f, 0.05f, 30f);
            for (int i = 0; i < 9; i++) pen.Shine(Pen.Shade(light, 0.38f)).Box(0f, 0.045f, 10f - i * 2.7f, 3.0f, 0.006f, 0.035f);

            for (int i = 0; i < 18; i++)
            {
                float a = i / 18f * Mathf.PI * 2f + 0.2f, r = 22f + i % 3 * 9f, tall = 16f + i * 37 % 5 * 7f;
                bool broken = lost && i % 3 == 0;
                Spire(pen, new Vector3(-Mathf.Cos(a) * r, broken ? -tall * 0.10f : -0.2f, Mathf.Sin(a) * r - 10f), tall, broken ? (i % 2 == 0 ? 26f : -26f) : 0f, a * Mathf.Rad2Deg, light, lost && i % 4 == 1);
            }

            // Three steps, and the throne
            for (int i = 0; i < 3; i++)
            {
                float wide = 7.4f - i * 1.3f, deep = 6.2f - i * 1.1f;
                Worn(pen, Silver, 0.04f).Box(0f, 0.2f + i * 0.4f, -14.7f - i * 0.1f, wide, 0.4f, deep, 0.985f);
                pen.Shine(Pen.Shade(light, 0.7f)).Box(0f, 0.36f + i * 0.4f, -14.7f - i * 0.1f + deep * 0.5f + 0.004f, wide * 0.96f, 0.025f, 0.02f);
            }
            pen.At(new Vector3(0f, 1.2f, -16.1f));
            pen.Paint(Glass).Box(0f, 0.55f, 0.35f, 2.3f, 1.1f, 1.5f, 0.94f).Box(0f, 2.35f, -0.35f, 2.5f, 4.7f, 0.42f, 0.74f);
            for (int s = -1; s <= 1; s += 2)
            {
                pen.Paint(Glass).Box(s * 1.22f, 1.35f, 0.35f, 0.34f, 0.55f, 1.5f, 0.9f);
                pen.Paint(Silver).Box(s * 1.22f, 1.66f, 0.35f, 0.42f, 0.08f, 1.56f);
                pen.Shine(light).Quad(new Vector3(s * 1.02f, 0.9f, -0.13f), new Vector3(s * 1.02f, 4.5f, -0.13f), new Vector3(s * 0.94f, 4.5f, -0.13f), new Vector3(s * 0.94f, 0.9f, -0.13f));
                pen.Quad(new Vector3(s * 0.94f, 0.9f, -0.13f), new Vector3(s * 0.94f, 4.5f, -0.13f), new Vector3(s * 1.02f, 4.5f, -0.13f), new Vector3(s * 1.02f, 0.9f, -0.13f));
            }
            for (int k = -4; k <= 4; k++)
            {
                float lean = k * 0.17f, length = 2.6f - Mathf.Abs(k) * 0.22f;
                var foot = new Vector3(k * 0.26f, 4.55f - Mathf.Abs(k) * 0.05f, -0.35f);
                pen.Paint(Silver).Tube(foot, foot + new Vector3(Mathf.Sin(lean), Mathf.Cos(lean), -0.10f) * length, 0.17f, 0.01f, 7, false);
            }
            pen.Shine(light).Crystal(new Vector3(0f, 2.65f, -0.02f), Vector3.up, 0.20f, 0.85f);
            pen.At(Vector3.zero);

            for (int k = 0; k < 5; k++)
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = -11.4f + k * 4.5f;
                    bool down = lost && (k * 2 + s + 1) % 5 == 2;
                    pen.Paint(Silver).Box(s * 4.6f, 0.10f, z, 1.15f, 0.20f, 1.15f, 0.8f);
                    pen.Shine(light).Box(s * 4.6f, 0.215f, z, 0.62f, 0.03f, 0.62f);
                    if (down) pen.Paint(Glass).Block(new Vector3(s * 3.9f, 0.0f, z + 0.5f), new Vector3(s * 5.9f, 0.0f, z + 1.1f), new Vector3(s * 5.7f, 0.0f, z + 1.7f), new Vector3(s * 3.7f, 0.0f, z + 1.0f), new Vector3(s * 4.1f, 0.42f, z + 0.65f), new Vector3(s * 5.6f, 0.30f, z + 1.2f), new Vector3(s * 5.5f, 0.30f, z + 1.55f), new Vector3(s * 4.0f, 0.42f, z + 0.9f));
                    else Obelisk(pen, new Vector3(s * 4.6f, 0.30f, z), 3.4f);
                }
        }

        /// <summary>Eight sides that meet above and below.</summary>
        static void Obelisk(Pen pen, Vector3 foot, float tall)
        {
            pen.Paint(Glass);
            var belly = foot + new Vector3(0f, tall * 0.34f, 0f);
            pen.Tube(foot, belly, 0.05f, 0.46f, 4, false).Tube(belly, foot + new Vector3(0f, tall, 0f), 0.46f, 0.01f, 4, false);
        }

        /// <summary>Five sides, which go once around on the way up, with a seam of light along one of the edges.</summary>
        static void Spire(Pen pen, Vector3 foot, float tall, float lean, float turn, Color light, bool burning)
        {
            const int Rows = 9;
            var way = Quaternion.Euler(0f, turn, lean);
            Vector3 On(int side, int row, float more)
            {
                float k = row / (float)Rows, a = side * Mathf.PI * 0.4f + k * 2.6f, r = Mathf.Lerp(2.3f, 0.22f, Mathf.Pow(k, 0.8f)) + more;
                return foot + way * new Vector3(Mathf.Cos(a) * r, k * tall, Mathf.Sin(a) * r);
            }
            for (int row = 0; row < Rows; row++)
                for (int side = 0; side < 5; side++)
                {
                    pen.Paint(Pen.Shade(Glass, pen.Next(0.8f, 1.35f))).Quad(On(side, row, 0f), On(side, row + 1, 0f), On(side + 1, row + 1, 0f), On(side + 1, row, 0f));
                    if (side % 5 != 0) continue;
                    Vector3 a = On(side, row, 0.03f), b = On(side, row + 1, 0.03f), out_ = way * Vector3.up * 0.14f;
                    pen.Shine(Pen.Shade(light, 0.75f)).Quad(a, a + out_, b + out_, b).Quad(b, b + out_, a + out_, a);
                }
            var top = foot + way * new Vector3(0f, tall, 0f);
            pen.Shine(light).Crystal(top, way * Vector3.up, 0.24f, 1.3f);
            // Windows in which it burns
            if (burning) for (int i = 0; i < 9; i++)
            {
                int row = 1 + i % 6, side = i * 3 % 5;
                Vector3 a = On(side, row, 0.02f), b = On(side + 1, row, 0.02f), c = On(side, row + 1, 0.02f), d = On(side + 1, row + 1, 0.02f);
                float u = pen.Next(0.15f, 0.6f), v = pen.Next(0.1f, 0.6f);
                Vector3 P(float x, float y) => Vector3.Lerp(Vector3.Lerp(a, b, x), Vector3.Lerp(c, d, x), y);
                pen.Shine(new Color(1f, 0.55f, 0.16f)).Quad(P(u, v), P(u, v + 0.3f), P(u + 0.22f, v + 0.3f), P(u + 0.22f, v));
            }
        }

        // ------------------------------------------------------------ a world of the Rim

        /// <summary>From the head bone of an Oilkoumene 2.3 metres tall to the middle of the crown.</summary>
        public static readonly Vector3 CrownAt = new Vector3(0f, 0.285f, 0.045f);

        /// <summary>A band with seven points and a stone in the front.</summary>
        public static void DrawCrown(Pen pen, Color gold)
        {
            const float R = 0.150f;
            const int Sides = 28;
            Vector3 On(float a, float y, float r) => new Vector3(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r * 1.08f);
            for (int i = 0; i < Sides; i++)
            {
                float a = i * Mathf.PI * 2f / Sides, b = (i + 1) * Mathf.PI * 2f / Sides;
                pen.Paint(gold);
                pen.Quad(On(b, 0f, R), On(b, 0.05f, R + 0.006f), On(a, 0.05f, R + 0.006f), On(a, 0f, R));
                pen.Quad(On(a, 0f, R - 0.012f), On(a, 0.05f, R - 0.008f), On(b, 0.05f, R - 0.008f), On(b, 0f, R - 0.012f));
                pen.Quad(On(a, 0.05f, R - 0.008f), On(a, 0.05f, R + 0.006f), On(b, 0.05f, R + 0.006f), On(b, 0.05f, R - 0.008f));
            }
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.PI * 2f / 7f, tall = i == 0 ? 0.135f : 0.095f;
                pen.Paint(gold).Tube(On(a, 0.035f, R), On(a, 0.05f + tall, R + 0.022f), 0.030f, 0.002f, 5, false);
            }
            pen.Shine(new Color(0.85f, 0.45f, 0.10f)).Box(On(0f, 0.034f, R + 0.014f), new Vector3(0.030f, 0.030f, 0.014f));
        }

        /// <summary>The evening all around, with the last of the light behind the one who speaks.</summary>
        static void Dusk(Transform root) => Dome(root, Resources.Load<Material>("Nightmare/DuskSky"), "Evening", 164f);

        /// <summary>A picture all the way around, seen from inside.</summary>
        static Transform Dome(Transform root, Material skin, string name, float turn)
        {
            const int Round = 48, Rows = 24;
            const float Far = 190f;
            var points = new Vector3[(Round + 1) * (Rows + 1)];
            var across = new Vector2[points.Length];
            var triangles = new int[Round * Rows * 6];
            for (int row = 0, t = 0; row <= Rows; row++)
                for (int i = 0; i <= Round; i++)
                {
                    // Seen from inside, so the picture runs the other way.
                    float u = i / (float)Round, v = row / (float)Rows, a = (u - 0.5f) * Mathf.PI * 2f, h = (v - 0.5f) * Mathf.PI;
                    int k = row * (Round + 1) + i;
                    points[k] = new Vector3(Mathf.Sin(a) * Mathf.Cos(h), Mathf.Sin(h), Mathf.Cos(a) * Mathf.Cos(h)) * Far;
                    across[k] = new Vector2(u, v);
                    if (row == Rows || i == Round) continue;
                    foreach (int c in new[] { k, k + Round + 1, k + Round + 2, k, k + Round + 2, k + 1 }) triangles[t++] = c;
                }
            var dome = new Mesh { name = name, vertices = points, uv = across, triangles = triangles };
            dome.RecalculateNormals();
            dome.RecalculateBounds();
            var it = Shown.Mesh(root, dome, skin, name, false).transform;
            it.localRotation = Quaternion.Euler(0f, turn, 0f);
            return it;
        }

        /// <summary>A plain of clay outside a city of domes. Three kings have come out to hear what somebody has to say.</summary>
        static void DrawRim(Pen pen)
        {
            Color clay = Items.Hex(0x5B4636), wall = Items.Hex(0x7A6455), lit = new Color(1f, 0.62f, 0.26f);
            float High(float x, float z)
            {
                float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 10f) / 40f);
                return far * (1.6f * Mathf.Sin(x * 0.09f + 0.7f) * Mathf.Cos(z * 0.08f) + 0.5f * Mathf.Sin(x * 0.31f + z * 0.2f)) - 0.6f * far;
            }
            const float Step = 5f;
            for (int i = -26; i < 26; i++)
                for (int k = -26; k < 26; k++)
                {
                    float x = i * Step, z = k * Step;
                    Vector3 P(float u, float v) => new Vector3(u, High(u, v), v);
                    Worn(pen, clay, 0.09f).Quad(P(x, z), P(x, z + Step), P(x + Step, z + Step), P(x + Step, z));
                }
            pen.Paint(Pen.Shade(clay, 0.8f)).Box(0f, -3.2f, 0f, 700f, 1f, 700f);
            // An old round floor, where the Rim has always met
            for (int ring = 0; ring < 4; ring++)
            {
                int count = 8 + ring * 7;
                for (int i = 0; i < count; i++)
                {
                    float a0 = (i + 0.02f) / count * Mathf.PI * 2f, a1 = (i + 0.98f) / count * Mathf.PI * 2f, r0 = ring * 1.75f + 0.04f, r1 = (ring + 1) * 1.75f - 0.04f;
                    Vector3 P(float a, float r) => new Vector3(Mathf.Sin(a) * r, 0.03f, Mathf.Cos(a) * r + 1.8f);
                    Worn(pen, Pen.Shade(wall, 0.82f), 0.12f).Quad(P(a0, r0), P(a0, r1), P(a1, r1), P(a1, r0));
                }
            }
            for (int i = 0; i < 11; i++)
            {
                float a = (i + 0.5f) / 11f * Mathf.PI * 2f, r = 9.4f;
                Vector3 at = new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r + 1.8f);
                pen.At(at, a * Mathf.Rad2Deg);
                // Eleven stones, one for every world that pays
                Worn(pen, wall, 0.12f).Box(0f, 1.5f, 0f, 1.05f, 3.0f, 0.62f, 0.78f);
                pen.Paint(Gold).Box(0f, 2.35f, -0.30f, 0.46f, 0.46f, 0.05f, 0.7f);
                pen.At(Vector3.zero);
            }
            // The city, near enough to see its lamps
            for (int i = 0; i < 46; i++)
            {
                float a = i / 46f * Mathf.PI * 2f + pen.Next(-0.05f, 0.05f), r = pen.Next(74f, 118f), wide = pen.Next(2.6f, 6.5f), tall = pen.Next(5f, 26f);
                Vector3 at = new Vector3(Mathf.Sin(a) * r, -1.5f, Mathf.Cos(a) * r), up = Vector3.up;
                Worn(pen, Pen.Shade(wall, 0.42f), 0.15f).Tube(at, at + up * tall, wide, wide * 0.86f, 12, false);
                Worn(pen, Pen.Shade(wall, 0.42f), 0.15f).Dome(at + up * tall, new Vector3(wide * 1.06f, wide * 1.1f, wide * 1.06f), 0f, 1f, 12, 5);
                pen.Tube(at + up * (tall + wide), at + up * (tall + wide * 1.9f), wide * 0.10f, 0.02f, 5, false);
                pen.Shine(lit);
                var here = -new Vector3(at.x, 0f, at.z).normalized;
                var side = Vector3.Cross(up, here);
                for (int k = 0; k < 7; k++)
                {
                    float turn = pen.Next(-0.9f, 0.9f), h = pen.Next(0.25f, 0.95f) * tall, w = wide * Mathf.Lerp(1f, 0.86f, h / tall) + 0.05f;
                    pen.Box(at + up * h + (here * Mathf.Cos(turn) + side * Mathf.Sin(turn)) * w, new Vector3(0.30f, 0.55f, 0.30f));
                }
            }
        }

        // ------------------------------------------------------------ over Obra-Spira

        /// <summary>The world that burns below, and where the rift opens.</summary>
        public static readonly Vector3 World = new Vector3(0f, -30f, -78f), RiftAt = new Vector3(0f, 1.95f, -3.7f);
        public const float WorldSize = 34f;

        /// <summary>A rock that nothing lives on, flat enough to stand and watch.</summary>
        static void DrawRock(Pen pen)
        {
            Color stone = Items.Hex(0x2A2632);
            const int Sides = 26, Rows = 7;
            float[] rough = new float[Sides * (Rows + 1)];
            for (int i = 0; i < rough.Length; i++) rough[i] = pen.Next(-1f, 1f);
            Vector3 P(int side, int row)
            {
                side %= Sides;
                float a = side / (float)Sides * Mathf.PI * 2f, n = rough[row * Sides + side];
                float r = new[] { 0f, 2.0f, 3.7f, 5.1f, 5.6f, 4.6f, 2.6f, 0f }[row] * (row == 0 || row == Rows ? 0f : 1f + 0.11f * n * (row > 2 ? 1.5f : 0.6f));
                float y = new[] { 0f, 0f, 0f, -0.16f, -1.0f, -2.4f, -4.2f, -5.6f }[row] + (row < 2 ? 0f : row == 2 ? 0.03f * n : 0.22f * n);
                return new Vector3(Mathf.Sin(a) * r * 1.12f, y, Mathf.Cos(a) * r);
            }
            for (int row = 0; row < Rows; row++)
                for (int side = 0; side < Sides; side++)
                {
                    Worn(pen, stone, 0.22f);
                    if (row > 0) pen.Triangle(P(side, row), P(side + 1, row + 1), P(side + 1, row));
                    if (row < Rows - 1) pen.Triangle(P(side, row), P(side, row + 1), P(side + 1, row + 1));
                }
            for (int i = 0; i < 12; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), size = pen.Next(0.10f, 0.42f);
                pen.Paint(Pen.Shade(stone, 0.8f)).Boulder(new Vector3(Mathf.Sin(a) * 4.5f, 0f, Mathf.Cos(a) * 4.0f), new Vector3(size * 1.3f, size, size), 0.22f);
            }
            // What else is left of whatever it was a part of
            for (int i = 0; i < 26; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(13f, 60f), size = pen.Next(0.3f, 2.2f);
                pen.Paint(Pen.Shade(stone, 0.7f)).Boulder(new Vector3(Mathf.Sin(a) * r, pen.Next(-14f, 12f), Mathf.Cos(a) * r), new Vector3(size * 1.5f, size, size), 0.26f);
            }
        }

        // ------------------------------------------------------------ a world of the Conqrix Empire

        /// <summary>Where Obsidnia gets away.</summary>
        public static readonly Vector3 BreachAt = new Vector3(0f, 1.95f, -9.2f);

        static readonly Color Obsidian = Items.Hex(0x2F2844), Slag = Items.Hex(0x3A3044), Iron = Items.Hex(0x483D3F), Brass = Items.Hex(0x7A5C2E), Teal = Items.Hex(0x1E6E6C), Indigo = Items.Hex(0x23264A),
            Violet = new Color(0.50f, 0.14f, 0.95f), Lit = new Color(0.30f, 0.95f, 0.90f), Blood_ = new Color(0.95f, 0.10f, 0.05f);

        /// <summary>What burns behind the horizon, all the way around. Towers and people stand out against it.</summary>
        static void Haze(Transform root)
        {
            const int Round = 48;
            const float Far = 168f;
            foreach (var (colour, tall, bright) in new[] { (new Color(0.46f, 0.13f, 0.86f), 88f, 2.1f), (new Color(1f, 0.30f, 0.42f), 34f, 1.1f) })
            {
                var low = new Vector3[Round + 1];
                var high = new Vector3[Round + 1];
                for (int i = 0; i <= Round; i++)
                {
                    float a = i / (float)Round * Mathf.PI * 2f;
                    low[i] = new Vector3(Mathf.Sin(a) * Far, -9f, Mathf.Cos(a) * Far);
                    high[i] = low[i] + Vector3.up * tall;
                }
                Streak.Begin(root, colour, Streak.Kind.Haze, "Haze", Round).Edges(low, high, bright);
            }
        }

        /// <summary>The rock that Horpmala watches from, with his Minotaurus around it.</summary>
        public static readonly Vector3 CragAt = new Vector3(-8f, 2.1f, -11.5f);

        static void DrawCrag(Pen pen)
        {
            var foot = new Vector3(CragAt.x, -0.2f, CragAt.z);
            Color stone = Items.Hex(0x2A1D1C), lava = new Color(1f, 0.36f, 0.08f);
            Worn(pen, stone, 0.2f).Tube(foot, foot + new Vector3(0.1f, 1.35f, 0f), 2.7f, 1.95f, 7).Tube(foot + new Vector3(0.1f, 1.2f, 0f), new Vector3(CragAt.x, CragAt.y, CragAt.z), 1.85f, 1.35f, 7);
            for (int i = 0; i < 9; i++)
            {
                float a = i / 9f * Mathf.PI * 2f, r = pen.Next(2.1f, 3.0f);
                var at = foot + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                pen.Paint(Pen.Shade(stone, pen.Next(0.7f, 1.5f))).Crystal(at, new Vector3(Mathf.Sin(a) * 0.5f, 1f, Mathf.Cos(a) * 0.5f).normalized, pen.Next(0.4f, 0.75f), pen.Next(0.9f, 2.0f));
                // It runs down between the stones
                Vector3 way = new Vector3(Mathf.Sin(a + 0.35f), 0f, Mathf.Cos(a + 0.35f)), side = new Vector3(way.z, 0f, -way.x) * pen.Next(0.05f, 0.11f);
                Vector3 top = foot + way * 1.98f + Vector3.up * 1.38f, low = foot + way * 2.74f + Vector3.up * 0.15f;
                pen.Shine(lava).Quad(low - side, top - side * 0.6f, top + side * 0.6f, low + side);
            }
            for (int k = -1; k <= 1; k += 2) Fire(pen, foot + new Vector3(k * 2.9f + 0.6f, 0.2f, 1.7f), 0.55f);
            for (int i = 0; i < 9; i++)
            {
                float a = Mathf.Lerp(-1.9f, 1.9f, i / 8f), r = i % 2 == 0 ? 4.3f : 5.4f;
                var at = foot + new Vector3(Mathf.Sin(a) * r, 0.2f, 1.6f - Mathf.Cos(a) * r * 0.45f);
                Bull(pen, at, pen.Next(8f, 30f), pen.Next(2.5f, 2.8f), i % 2 == 0);
            }
        }

        /// <summary>One of the Minotaurus: a soldier like the others, and horns. When they are cold, there is no fire in them.</summary>
        static void Bull(Pen pen, Vector3 at, float turn, float tall, bool spear, bool cold = false)
        {
            Soldier(pen, at, turn, tall, Items.Hex(cold ? 0x352C2B : 0x4A2A1E), Items.Hex(cold ? 0x3C2522 : 0x6A1D10), cold ? new Color(0.10f, 0.11f, 0.13f) : new Color(1f, 0.42f, 0.10f), spear);
            float s = tall / 2f;
            pen.At(at, turn);
            for (int k = -1; k <= 1; k += 2)
                pen.Paint(Items.Hex(0xB9A68A)).Tube(new Vector3(k * 0.10f, 1.90f, 0.02f) * s, new Vector3(k * 0.34f, 1.98f, 0.06f) * s, 0.060f * s, 0.048f * s, 6).Tube(new Vector3(k * 0.33f, 1.97f, 0.06f) * s, new Vector3(k * 0.42f, 2.30f, 0.14f) * s, 0.048f * s, 0.004f, 6, false);
            pen.At(Vector3.zero);
        }

        /// <summary>
        /// Black glass, split by violet fire, under stars that are nearly all new. Obsidnia's citadel and his legion are at -z, the host of
        /// Timpur with its banners at +z, and between them there is room for two.
        /// </summary>
        static void DrawConqrix(Pen pen)
        {
            float High(float x, float z)
            {
                float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 12f) / 34f);
                return far * (1.3f * Mathf.Sin(x * 0.11f + 0.4f) * Mathf.Cos(z * 0.09f) + 0.5f * Mathf.Sin(x * 0.37f + z * 0.21f)) - 0.5f * far;
            }
            Ground(pen, Obsidian, High, 4f, 24, 0.20f);
            // The fire comes up through cracks that run in from the edge and give out before they meet
            for (int i = 0; i < 17; i++)
            {
                float a = i / 17f * Mathf.PI * 2f + pen.Next(-0.12f, 0.12f), r = pen.Next(34f, 44f), end = i % 3 == 0 ? 3.4f : pen.Next(6f, 15f), wide = pen.Next(0.16f, 0.34f);
                var at = new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                while (r > end)
                {
                    float step = pen.Next(0.9f, 2.3f);
                    r -= step;
                    a += pen.Next(-1f, 1f) * 0.9f / Mathf.Max(r, 3f);
                    var to = new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                    float w0 = wide, w1 = wide = Mathf.Max(0.035f, wide * pen.Next(0.86f, 1.02f));
                    var side = Vector3.Cross(Vector3.up, to - at).normalized;
                    Vector3 P(Vector3 p, float w) => new Vector3(p.x, High(p.x, p.z) + 0.035f, p.z) + side * w;
                    pen.Shine(Pen.Shade(Violet, 0.75f)).Quad(P(at, -w0), P(to, -w1), P(to, w1), P(at, w0));
                    at = to;
                }
            }
            for (int i = 0; i < 64; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(9f, 40f), size = pen.Next(0.25f, 0.75f) * (1f + r * 0.03f);
                var at = new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                // Nobody stands on one, and no camera behind one
                if (Mathf.Abs(at.x) < 8.5f && Mathf.Abs(at.z) < 15f) continue;
                at.y = High(at.x, at.z) - 0.1f;
                pen.Paint(Pen.Shade(Obsidian, pen.Next(0.8f, 1.7f))).Crystal(at, new Vector3(pen.Next(-0.6f, 0.6f), 1f, pen.Next(-0.6f, 0.6f)).normalized, size * 0.45f, size * 2.6f);
            }

            // The citadel: towers in three steps, each with a stack that burns
            for (int i = 0; i < 15; i++)
            {
                float x = -70f + i * 10f + pen.Next(-3f, 3f), z = -74f - pen.Next(0f, 26f), tall = i == 7 ? 58f : pen.Next(17f, 40f), wide = i == 7 ? 7.5f : pen.Next(3f, 5.4f);
                var foot = new Vector3(x, -3f, z);
                for (int k = 0; k < 3; k++)
                {
                    float y0 = tall * (k == 0 ? 0f : k == 1 ? 0.46f : 0.78f), y1 = tall * (k == 0 ? 0.46f : k == 1 ? 0.78f : 1f), w = wide * (1f - k * 0.27f);
                    Worn(pen, Pen.Shade(Iron, 0.85f), 0.2f).Tube(foot + new Vector3(0f, y0, 0f), foot + new Vector3(0f, y1, 0f), w, w * 0.84f, 6, false);
                    pen.Paint(Pen.Shade(Brass, 0.5f)).Tube(foot + new Vector3(0f, y1 - 0.5f, 0f), foot + new Vector3(0f, y1 + 0.25f, 0f), w * 0.95f, w * 0.90f, 6);
                    for (int l = 0; l < 4; l++)
                    {
                        float u = pen.Next(-0.55f, 0.55f), v = pen.Next(0.15f, 0.85f);
                        pen.Shine(Violet).Box(foot + new Vector3(u * w, Mathf.Lerp(y0, y1, v), w * 0.93f), new Vector3(0.5f, 1.5f, 0.5f));
                    }
                }
                pen.Paint(Pen.Shade(Iron, 0.4f)).Tube(foot + new Vector3(0f, tall, 0f), foot + new Vector3(0f, tall * 1.22f, 0f), wide * 0.34f, 0.05f, 6, false);
            }

            // Two hosts, for as far as anybody can see
            for (int row = 0; row < 5; row++)
                for (int i = 0; i < 15; i++)
                {
                    float x = (i - 7) * 2.5f + pen.Next(-0.35f, 0.35f) + (row & 1) * 1.2f, z = 12.4f + row * 2.5f + pen.Next(-0.3f, 0.3f);
                    Soldier(pen, new Vector3(x, High(x, z), z), 180f + pen.Next(-7f, 7f), pen.Next(1.86f, 2.05f), Indigo, Teal, Lit, row < 3 && i % 2 == 0);
                    z = -13.0f - row * 2.8f + pen.Next(-0.3f, 0.3f);
                    // The Minotaurus stand there
                    if (row < 2 && Mathf.Abs(x - CragAt.x) < 6.2f) continue;
                    Soldier(pen, new Vector3(x, High(x, z), z), pen.Next(-7f, 7f), pen.Next(2.3f, 2.6f), Iron, Brass, Violet, row < 3 && i % 2 == 1);
                }
            DrawCrag(pen);
            for (int i = 0; i < 8; i++)
            {
                float x = (i - 3.5f) * 4.6f, z = 11.2f + (i & 1) * 4.2f;
                Standard(pen, new Vector3(x, High(x, z), z), 180f, Teal, Lit, 6.4f);
            }
        }

        /// <summary>Ground that is flat where people stand and swells further out.</summary>
        static void Ground(Pen pen, Color of, System.Func<float, float, float> high, float step, int half, float worn)
        {
            for (int i = -half; i < half; i++)
                for (int k = -half; k < half; k++)
                {
                    float x = i * step, z = k * step;
                    Vector3 P(float u, float v) => new Vector3(u, high(u, v), v);
                    Worn(pen, of, worn).Quad(P(x, z), P(x, z + step), P(x + step, z + step), P(x + step, z));
                }
            pen.Paint(Pen.Shade(of, 0.6f)).Box(0f, -4.4f, 0f, 600f, 1f, 600f);
        }

        /// <summary>One of many, from far enough away: armour, a cape, two points of light, and a spear or not.</summary>
        static void Soldier(Pen pen, Vector3 at, float turn, float tall, Color plate, Color cloth, Color light, bool spear)
        {
            pen.At(at, turn);
            float s = tall / 2f;
            for (int k = -1; k <= 1; k += 2)
            {
                pen.Paint(Pen.Shade(plate, 0.8f)).Box(k * 0.15f * s, 0.46f * s, 0f, 0.20f * s, 0.92f * s, 0.24f * s, 0.86f);
                Worn(pen, plate).Box(k * 0.37f * s, 1.55f * s, 0f, 0.30f * s, 0.24f * s, 0.36f * s, 0.7f);
                pen.Paint(Pen.Shade(plate, 0.85f)).Box(k * 0.41f * s, 1.15f * s, 0.03f * s, 0.15f * s, 0.72f * s, 0.18f * s, 1.15f);
            }
            Worn(pen, plate).Box(0f, 1.24f * s, 0f, 0.56f * s, 0.70f * s, 0.34f * s, 1.18f);
            Worn(pen, plate).Dome(new Vector3(0f, 1.80f * s, 0f), new Vector3(0.13f, 0.20f, 0.15f) * s, -1f, 1f, 8, 4);
            Worn(pen, cloth, 0.16f).Box(0f, 0.92f * s, -0.22f * s, 0.74f * s, 1.30f * s, 0.05f * s, 0.7f);
            pen.Shine(light).Box(0f, 1.36f * s, 0.215f * s, 0.10f * s, 0.10f * s, 0.02f);
            if (spear)
            {
                pen.Paint(Dark).Tube(new Vector3(0.50f, 0f, 0.16f) * s, new Vector3(0.50f, 2.55f, 0.16f) * s, 0.022f, 0.022f, 5, false);
                pen.Shine(light).Tube(new Vector3(0.50f, 2.50f, 0.16f) * s, new Vector3(0.50f, 2.92f, 0.16f) * s, 0.055f, 0.004f, 5, false);
            }
            pen.At(Vector3.zero);
        }

        /// <summary>A long banner on a pole, with the crown of nine points that Timpur has carried ever since.</summary>
        static void Standard(Pen pen, Vector3 at, float turn, Color cloth, Color sign, float tall)
        {
            pen.At(at, turn);
            pen.Paint(Dark).Tube(Vector3.zero, new Vector3(0f, tall, 0f), 0.05f, 0.04f, 6);
            pen.Paint(Gold).Tube(new Vector3(-0.78f, tall - 0.18f, 0.05f), new Vector3(0.78f, tall - 0.18f, 0.05f), 0.035f, 0.035f, 6).Tube(new Vector3(0f, tall, 0f), new Vector3(0f, tall + 0.42f, 0f), 0.10f, 0.004f, 6, false);
            const int Folds = 7;
            float Out(int i, float down) => 0.09f + 0.09f * down * Mathf.Sin(i * 1.7f + at.x);
            for (int i = 0; i < Folds; i++)
            {
                float x0 = -0.70f + 1.40f * i / Folds, x1 = -0.70f + 1.40f * (i + 1) / Folds, top = tall - 0.20f;
                // The hem comes to two points
                float Hem(float x) => tall * 0.40f - 0.42f * Mathf.Abs(Mathf.Sin(x / 0.70f * Mathf.PI));
                Vector3 a = new Vector3(x0, Hem(x0), Out(i, 1f)), b = new Vector3(x0, top, Out(i, 0f)), c = new Vector3(x1, top, Out(i + 1, 0f)), d = new Vector3(x1, Hem(x1), Out(i + 1, 1f));
                Worn(pen, cloth, 0.14f).Quad(d, c, b, a).Quad(a, b, c, d);
            }
            float y = tall * 0.74f;
            pen.Shine(sign).Box(0f, y, 0.20f, 0.72f, 0.09f, 0.02f);
            for (int k = -4; k <= 4; k++) pen.Tube(new Vector3(k * 0.08f, y + 0.03f, 0.20f), new Vector3(k * 0.092f, y + 0.42f - Mathf.Abs(k) * 0.055f, 0.20f), 0.030f, 0.003f, 4, false);
            pen.At(Vector3.zero);
        }

        // ------------------------------------------------------------ the blood purges

        /// <summary>
        /// A square in a city of the Grob Robotic Collective: iron plates, chimneys and gears. The Confederation has set up its altar at -z,
        /// and burns what it finds. At +z the Grob still hold a barricade.
        /// </summary>
        static void DrawPurge(Pen pen)
        {
            for (int i = -9; i < 9; i++)
                for (int k = -9; k < 9; k++)
                {
                    float x = i * 2.6f + 1.3f, z = k * 2.6f + 1.3f;
                    Worn(pen, Iron, 0.26f).Box(x, -0.06f, z, 2.54f, 0.12f, 2.54f);
                    if ((i * 7 + k * 5 & 7) != 0) continue;
                    // Rivets, and what runs under the plates
                    pen.Shine(Pen.Shade(Blood_, 0.45f)).Box(x, 0.004f, z + 1.30f, 2.2f, 0.012f, 0.03f);
                }
            pen.Paint(Pen.Shade(Iron, 0.4f)).Box(0f, -0.24f, 0f, 260f, 0.2f, 260f);
            // The way to the altar has been walked a great many times today
            pen.Paint(Items.Hex(0x3A0A0C)).Box(0f, 0.012f, -4f, 2.7f, 0.02f, 21f);

            Altar(pen, new Vector3(0f, 0f, -15.5f));
            for (int s = -1; s <= 1; s += 2)
            {
                for (int k = 0; k < 4; k++) Standard(pen, new Vector3(s * (6.6f + k * 0.5f), 0f, -13.5f + k * 5.2f), s * -58f, Items.Hex(0x5A0A10), Pen.Shade(Gold, 1.25f), 6.8f);
                for (int row = 0; row < 3; row++)
                    for (int i = 0; i < 8; i++)
                    {
                        float x = s * (8.6f + row * 1.7f), z = -14f + i * 2.3f + (row & 1) * 1.1f;
                        Soldier(pen, new Vector3(x, 0f, z), s * -90f + pen.Next(-8f, 8f), pen.Next(1.9f, 2.06f), Items.Hex(0x141014), Items.Hex(0x6A0D12), Blood_, row == 0 || i % 2 == 0);
                    }
                // Pyres, further off
                for (int k = 0; k < 3; k++) Fire(pen, new Vector3(s * (15f + k * 6f), 0f, -20f + k * 12f), 1.7f + k * 0.4f);
            }

            // The city around it
            for (int i = 0; i < 34; i++)
            {
                float a = i / 34f * Mathf.PI * 2f + pen.Next(-0.06f, 0.06f), r = pen.Next(34f, 62f), wide = pen.Next(3f, 6.5f), tall = pen.Next(9f, 30f);
                bool burning = i % 3 != 1;
                pen.At(new Vector3(Mathf.Sin(a) * r, -0.3f, Mathf.Cos(a) * r), a * Mathf.Rad2Deg + 180f);
                var block = Pen.Shade(Iron, 0.62f);
                Worn(pen, block, 0.2f).Box(0f, tall * 0.5f, 0f, wide * 2f, tall, wide * 1.6f, 0.9f);
                Worn(pen, block, 0.2f).Box(wide * 0.9f, tall * 0.32f, 0f, wide * 1.3f, tall * 0.64f, wide * 1.2f, 0.92f);
                pen.Paint(Pen.Shade(block, 0.8f)).Tube(new Vector3(-wide * 0.5f, tall, 0f), new Vector3(-wide * 0.5f, tall * 1.45f, 0f), wide * 0.17f, wide * 0.14f, 8);
                pen.Tube(new Vector3(wide * 0.2f, tall, 0f), new Vector3(wide * 0.2f, tall * 1.25f, 0f), wide * 0.12f, wide * 0.12f, 8);
                for (int k = 0; k < 9; k++)
                    pen.Shine(burning ? new Color(1f, 0.38f, 0.09f) : Pen.Shade(Blood_, 0.5f)).Box(pen.Next(-0.85f, 0.85f) * wide, pen.Next(0.12f, 0.92f) * tall, wide * 0.80f, burning ? 0.9f : 0.45f, burning ? 1.3f : 0.45f, 0.3f);
                if (burning) pen.Shine(new Color(1f, 0.34f, 0.08f)).Tube(new Vector3(-wide * 0.5f, tall * 1.44f, 0f), new Vector3(-wide * 0.5f + 0.4f, tall * 1.44f + wide * 0.8f, 0f), wide * 0.13f, 0.02f, 7, false);
                pen.At(Vector3.zero);
            }

            // The barricade, behind which there is still somebody
            for (int i = 0; i < 11; i++)
            {
                float x = (i - 5) * 1.75f + pen.Next(-0.2f, 0.2f);
                if (Mathf.Abs(x) < 1.6f) continue;
                Worn(pen, Slag, 0.3f).Box(x, pen.Next(0.42f, 0.62f), 10.6f + pen.Next(-0.3f, 0.3f), 1.7f, pen.Next(0.95f, 1.35f), 0.9f, 0.86f);
                pen.Paint(Pen.Shade(Iron, 1.2f)).Tube(new Vector3(x - 0.7f, 0.2f, 10.0f), new Vector3(x + 0.5f, 1.65f, 10.9f), 0.07f, 0.07f, 6);
            }
            foreach (var (x, y, z, r, turn) in new[] { (-6.6f, 1.6f, 13.6f, 2.3f, 18f), (6.9f, 1.1f, 13.0f, 1.8f, -24f), (-10.5f, 2.6f, 17f, 3.4f, 8f), (10.8f, 3.0f, 18f, 3.7f, -10f) }) Gear(pen, new Vector3(x, y, z), r, turn);
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < 9; i++)
                    if (Mathf.Abs(i - 4) > 0) Soldier(pen, new Vector3((i - 4) * 2.3f + row * 1.1f, 0f, 17.5f + row * 2.4f), 180f + pen.Next(-8f, 8f), pen.Next(1.8f, 2.0f), Items.Hex(0x3A3F48), Items.Hex(0x2A2C34), new Color(0.25f, 0.75f, 0.45f), i % 2 == 0);
        }

        /// <summary>Four black steps, a bowl of fire, and behind it a wall with the crown on it.</summary>
        static void Altar(Pen pen, Vector3 at)
        {
            pen.At(at);
            Color stone = Items.Hex(0x171216);
            for (int i = 0; i < 4; i++)
            {
                Worn(pen, stone, 0.1f).Box(0f, 0.15f + i * 0.30f, -i * 0.35f, 9.6f - i * 1.5f, 0.30f, 5.4f - i * 0.8f);
                pen.Shine(Pen.Shade(Blood_, 0.7f)).Box(0f, 0.27f + i * 0.30f, -i * 0.35f + 2.7f - i * 0.4f + 0.006f, 9.2f - i * 1.5f, 0.022f, 0.02f);
            }
            pen.Paint(Gold).Tube(new Vector3(0f, 1.2f, -0.8f), new Vector3(0f, 1.9f, -0.8f), 0.34f, 0.26f, 10).Tube(new Vector3(0f, 1.9f, -0.8f), new Vector3(0f, 2.45f, -0.8f), 0.30f, 1.15f, 18);
            pen.At(Vector3.zero);
            Fire(pen, at + new Vector3(0f, 2.35f, -0.8f), 1.5f);
            pen.At(at);
            Worn(pen, stone, 0.06f).Box(0f, 5.2f, -3.4f, 7.4f, 10.4f, 0.8f, 0.72f);
            for (int s = -1; s <= 1; s += 2) Worn(pen, stone, 0.06f).Tube(new Vector3(s * 4.4f, 0f, -3.0f), new Vector3(s * 4.0f, 11.6f, -3.2f), 0.62f, 0.05f, 6, false);
            pen.Paint(Gold).Box(0f, 6.1f, -2.86f, 2.9f, 0.42f, 0.14f);
            for (int k = -4; k <= 4; k++) pen.Paint(Gold).Tube(new Vector3(k * 0.33f, 6.25f, -2.86f), new Vector3(k * 0.385f, 8.35f - Mathf.Abs(k) * 0.27f, -2.80f), 0.12f, 0.006f, 6, false);
            pen.Shine(Blood_).Box(0f, 6.1f, -2.77f, 0.34f, 0.30f, 0.06f);
            pen.At(Vector3.zero);
        }

        /// <summary>Tongues of fire, red outside and nearly white inside.</summary>
        static void Fire(Pen pen, Vector3 at, float size)
        {
            for (int i = 0; i < 9; i++)
            {
                float a = i / 9f * Mathf.PI * 2f, r = i == 0 ? 0f : 0.42f * size, tall = size * (i == 0 ? 2.1f : pen.Next(0.8f, 1.6f));
                var foot = at + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                var tip = foot + new Vector3(pen.Next(-0.25f, 0.25f) * size, tall, pen.Next(-0.25f, 0.25f) * size);
                pen.Shine(i % 3 == 0 ? new Color(1f, 0.62f, 0.22f) : new Color(1f, 0.30f, 0.07f)).Tube(foot, tip, 0.34f * size, 0.01f, 7, false);
            }
        }

        /// <summary>A gear on its edge, as tall as a house.</summary>
        static void Gear(Pen pen, Vector3 middle, float r, float turn)
        {
            pen.At(middle, turn);
            var (origin, right, up, forward) = pen.Frame;
            pen.On(origin, right, forward, -up);
            Worn(pen, Slag, 0.15f).Ring(Vector3.zero, r * 0.62f, r * 0.86f, 0.42f, 26).Ring(Vector3.zero, r * 0.10f, r * 0.24f, 0.50f, 14);
            for (int i = 0; i < 13; i++)
            {
                float a = i / 13f * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Worn(pen, Slag, 0.15f).Tube(way * (r * 0.84f) + Vector3.up * 0.1f, way * (r * 1.02f) + Vector3.up * 0.1f, r * 0.12f, r * 0.085f, 4);
                if (i % 2 == 0) pen.Tube(way * (r * 0.20f), way * (r * 0.66f), r * 0.055f, r * 0.055f, 6, false);
            }
            pen.At(Vector3.zero);
        }

        // ------------------------------------------------------------ Eris

        static readonly Color Lilac = Items.Hex(0xA79BD6), Frost = Items.Hex(0x8FA9D2), Midnight = Items.Hex(0x1C2350), Argent = Items.Hex(0xC4D2EE), Cold = new Color(0.42f, 0.86f, 1f), Teal_ = new Color(0.16f, 1f, 0.62f), Plum = new Color(0.60f, 0.26f, 1f);

        /// <summary>The sky over the Citadel, and what glitters in the air below it.</summary>
        static void Northern(Transform root, bool outside)
        {
            if (outside)
                Aurora.Begin(root, (new Vector3(-150f, 34f, -96f), new Vector3(120f, 48f, -150f), 78f, Teal_, 1.5f), (new Vector3(-110f, 52f, -150f), new Vector3(150f, 36f, -120f), 92f, Plum, 1.3f),
                    (new Vector3(130f, 40f, 90f), new Vector3(-120f, 46f, 140f), 80f, Teal_, 1.2f), (new Vector3(150f, 58f, -60f), new Vector3(110f, 44f, 120f), 84f, Plum, 1.0f), (new Vector3(-40f, 60f, -60f), new Vector3(46f, 66f, -70f), 50f, Cold, 0.7f));
            else
                Aurora.Begin(root, (new Vector3(-42f, 3f, -70f), new Vector3(-46f, 6f, 60f), 42f, Teal_, 1.35f), (new Vector3(48f, 5f, -66f), new Vector3(42f, 3f, 62f), 44f, Plum, 1.35f), (new Vector3(-60f, 6f, -64f), new Vector3(60f, 9f, -72f), 48f, Teal_, 1.5f),
                    (new Vector3(-50f, 12f, -84f), new Vector3(56f, 6f, -80f), 60f, Plum, 1.1f), (new Vector3(50f, 5f, 70f), new Vector3(-52f, 8f, 66f), 46f, Cold, 1.1f), (new Vector3(-26f, 34f, -30f), new Vector3(22f, 38f, 30f), 26f, Teal_, 0.8f));
            Motes.Begin(root, new Color(0.70f, 0.92f, 1f), 200, "Frost").Drift(PhoneGraphics.Sparing ? 70 : 200, new Bounds(new Vector3(0f, 4.5f, outside ? 4f : -2f), outside ? new Vector3(30f, 10f, 34f) : new Vector3(13f, 9f, 32f)));
        }

        /// <summary>A crystal that is lit from inside: a thin line of light runs up it.</summary>
        static void Lit_(Pen pen, Vector3 foot, Vector3 way, float radius, float length, Color skin, float glow)
        {
            way = way.normalized;
            Worn(pen, skin, 0.10f).Crystal(foot, way, radius, length);
            if (glow <= 0f) return;
            var side = Vector3.Cross(way, Vector3.forward).normalized;
            for (int i = 0; i < 3; i++)
            {
                var out_ = Quaternion.AngleAxis(i * 120f + 30f, way) * side * (radius * 1.005f);
                pen.Shine(Pen.Shade(i == 1 ? Plum : Cold, glow)).Tube(foot + out_, foot + out_ + way * (length * 0.71f), radius * 0.045f + 0.008f, radius * 0.035f + 0.006f, 4, false);
            }
        }

        /// <summary>
        /// The Citadel el Erisconos from outside: a great spire with six around it, a ring of blades with a gate, and a road over the ice
        /// that leads there from +z.
        /// </summary>
        static void DrawEris(Pen pen)
        {
            float High(float x, float z)
            {
                float off = Mathf.Clamp01((Mathf.Abs(x) - 5f) / 16f), round = Mathf.Clamp01((new Vector2(x, z + 78f).magnitude - 40f) / 12f);
                return off * round * (0.9f + 1.5f * Mathf.Sin(x * 0.13f + 1f) * Mathf.Cos(z * 0.11f) + 0.6f * Mathf.Sin(x * 0.31f + z * 0.23f)) - 0.02f;
            }
            Ground(pen, Frost, High, 4f, 32, 0.12f);
            var middle = new Vector3(0f, 0f, -78f);
            // The road
            for (int i = 0; i < 44; i++) Worn(pen, Midnight, 0.18f).Box(0f, 0.02f, 34f - i * 1.9f, 4.4f, 0.06f, 1.84f);
            for (int s = -1; s <= 1; s += 2)
            {
                pen.Shine(Pen.Shade(Cold, 0.7f)).Box(s * 2.12f, 0.055f, -7f, 0.05f, 0.02f, 84f);
                for (int i = 0; i < 9; i++) Lit_(pen, new Vector3(s * 3.5f, -0.1f, 27f - i * 8f), new Vector3(s * -0.05f, 1f, 0f), 0.34f, 3.6f + (i & 1) * 0.7f, Lilac, 0.9f);
            }
            // A ring of blades that lean inwards, and in it a gate
            for (int i = 0; i < 34; i++)
            {
                float a = i / 34f * Mathf.PI * 2f;
                if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 0f)) < 9f) continue;
                var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                Lit_(pen, middle + way * 36f, -way * 0.16f + Vector3.up, pen.Next(1.5f, 2.3f), pen.Next(11f, 19f), Pen.Shade(Lilac, 0.8f), i % 2 == 0 ? 0.6f : 0f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                Lit_(pen, middle + new Vector3(s * 5.6f, 0f, 35.4f), new Vector3(s * -0.17f, 1f, 0f), 2.1f, 25f, Lilac, 1f);
                Lit_(pen, middle + new Vector3(s * 9.2f, 0f, 34.8f), new Vector3(s * -0.10f, 1f, 0f), 1.6f, 17f, Lilac, 0.6f);
            }
            // The great spire, six that crown it, and the houses at their feet
            Lit_(pen, middle, Vector3.up, 6.4f, 78f, Items.Hex(0xBDB2E6), 1f);
            for (int i = 0; i < 6; i++)
            {
                float a = (i + 0.5f) / 6f * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                Lit_(pen, middle + way * 9.5f, way * 0.13f + Vector3.up, 3.5f, 44f + (i % 3) * 5f, Lilac, 0.9f);
            }
            for (int i = 0; i < 60; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(14f, 31f);
                var at = middle + new Vector3(Mathf.Sin(a) * r, -0.3f, Mathf.Cos(a) * r);
                if (Mathf.Abs(at.x) < 4f && at.z > middle.z) continue;
                Lit_(pen, at, new Vector3(pen.Next(-0.08f, 0.08f), 1f, pen.Next(-0.08f, 0.08f)), pen.Next(0.8f, 2.0f), pen.Next(5f, 20f) * (1.25f - r / 40f), Pen.Shade(Lilac, pen.Next(0.6f, 1f)), i % 3 == 0 ? 0.7f : 0f);
            }
            // Shards that hang in the air, and ice that broke through the plain
            for (int i = 0; i < 26; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(13f, 32f);
                pen.Paint(Pen.Shade(Lilac, 1.1f)).Crystal(middle + new Vector3(Mathf.Sin(a) * r, pen.Next(26f, 60f), Mathf.Cos(a) * r), new Vector3(pen.Next(-0.3f, 0.3f), 1f, pen.Next(-0.3f, 0.3f)).normalized, pen.Next(0.3f, 0.8f), pen.Next(1.6f, 4.4f));
            }
            for (int i = 0; i < 90; i++)
            {
                float x = pen.Next(-60f, 60f), z = pen.Next(-46f, 58f);
                if (Mathf.Abs(x) < 7f) continue;
                pen.Paint(Pen.Shade(Frost, pen.Next(0.6f, 1.15f))).Crystal(new Vector3(x, High(x, z) - 0.2f, z), new Vector3(pen.Next(-0.7f, 0.7f), 1f, pen.Next(-0.7f, 0.7f)).normalized, pen.Next(0.25f, 0.9f), pen.Next(0.8f, 3.4f));
            }
            // The sun is one star among the others from here, only brighter
            pen.Shine(Color.white).Dome(new Vector3(58f, 66f, -168f), Vector3.one * 0.75f, -1f, 1f, 10, 6);
        }

        const float Wide = 7.2f, Foot = -18f, Door = 15f, Tall = 13f, Bay = 4.4f;

        /// <summary>
        /// The Matriarch's hall. Its walls are windows, and it has no roof but ribs, so that whoever is judged here is judged under the
        /// aurora. The throne is at -z, on three steps.
        /// </summary>
        static void DrawCitadel(Pen pen)
        {
            for (int i = -5; i < 5; i++)
                for (float z = Foot; z < Door - 0.1f; z += 1.5f)
                {
                    float x = i * 1.44f + 0.72f;
                    Worn(pen, Color.Lerp(Items.Hex(0x7F7AB2), Items.Hex(0x3A3868), Mathf.Abs(x) / Wide), (i & 1) == 0 ? 0.10f : 0.16f).Box(x, -0.05f, z + 0.75f, 1.42f, 0.10f, 1.47f);
                }
            pen.Shine(Pen.Shade(Cold, 0.16f)).Box(0f, -0.09f, (Foot + Door) * 0.5f, Wide * 2f, 0.06f, Door - Foot);
            Worn(pen, Midnight, 0.06f).Box(0f, 0.008f, 0.6f, 2.8f, 0.016f, 26f);
            for (int s = -1; s <= 1; s += 2) pen.Shine(Pen.Shade(Cold, 0.75f)).Box(s * 1.36f, 0.014f, 0.6f, 0.05f, 0.014f, 26f);
            for (int i = 0; i < 6; i++)
            {
                // Stars of ice in the floor
                pen.At(new Vector3(0f, 0.018f, 11f - i * 4.4f));
                for (int k = 0; k < 6; k++)
                {
                    float a = k * Mathf.PI / 3f;
                    var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                    pen.Shine(Pen.Shade(Cold, 0.45f)).Tube(way * 0.12f, way * 0.95f, 0.022f, 0.006f, 4, false);
                }
                pen.At(Vector3.zero);
            }

            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < 8; i++)
                {
                    float z = Foot + 1.1f + i * Bay;
                    Pillar(pen, new Vector3(s * 5.3f, 0f, z), s);
                    if (i < 7) Lancet(pen, new Vector3(s * Wide, 0f, z + Bay * 0.5f), new Vector3(0f, 0f, 1f), Bay * 0.5f, 1.32f, 1.3f, 6.6f, 10.2f);
                    if (i > 0 && i < 7) Pennon(pen, new Vector3(s * (Wide - 0.12f), 0f, z), s);
                }
                Worn(pen, Lilac, 0.05f).Box(s * Wide, Tall * 0.5f, Foot + 0.55f, 0.4f, Tall, 1.1f).Box(s * Wide, Tall * 0.5f, Door - 0.55f, 0.4f, Tall, 1.1f);
            }
            // Behind the throne, and over the doors
            Lancet(pen, new Vector3(0f, 0f, Foot), Vector3.right, Wide, 3.3f, 2.4f, 7.4f, 12.2f);
            Lancet(pen, new Vector3(0f, 0f, Door), Vector3.right, Wide, 2.3f, 0f, 5.0f, 8.4f);
            for (int s = -1; s <= 1; s += 2) Worn(pen, Argent, 0.05f).Box(s * 2.45f, 2.7f, Door - 1.2f, 0.12f, 5.4f, 2.2f);

            // Three steps, and a crown of crystal over the seat
            for (int i = 0; i < 3; i++)
            {
                Worn(pen, Items.Hex(0xA9A4D2), 0.05f).Box(0f, 0.10f + i * 0.20f, -14.8f - i * 0.25f, 8.4f - i * 0.9f, 0.20f, 6.0f - i * 0.5f);
                pen.Shine(Pen.Shade(Cold, 0.7f)).Box(0f, 0.19f + i * 0.20f, -11.8f - i * 0.5f + 0.006f, 8.2f - i * 0.9f, 0.018f, 0.02f);
            }
            pen.At(new Vector3(0f, 0.6f, -15.9f));
            Worn(pen, Argent, 0.04f).Box(0f, 0.25f, 0f, 1.5f, 0.50f, 1.1f, 0.94f).Box(0f, 1.35f, -0.46f, 1.35f, 1.9f, 0.2f, 0.8f);
            pen.Paint(Midnight).Box(0f, 0.54f, 0.04f, 1.1f, 0.10f, 0.95f).Box(0f, 1.35f, -0.34f, 0.92f, 1.6f, 0.05f, 0.82f);
            for (int s = -1; s <= 1; s += 2) Worn(pen, Argent, 0.04f).Box(s * 0.70f, 0.82f, 0.04f, 0.16f, 0.12f, 1.0f).Box(s * 0.70f, 0.62f, 0.46f, 0.14f, 0.32f, 0.12f);
            for (int k = -5; k <= 5; k++)
            {
                float a = k * 15f * Mathf.Deg2Rad, long_ = 3.9f - Mathf.Abs(k) * 0.24f + (k & 1) * 0.35f;
                var way = new Vector3(Mathf.Sin(a), Mathf.Cos(a), -0.05f);
                Lit_(pen, new Vector3(0f, 1.15f, -0.70f) + way * 0.55f, way, 0.17f, long_, Items.Hex(0xCFC8F2), 1f);
            }
            pen.At(Vector3.zero);

            // Shards in the air over them, and lamps of ice along the way
            for (int i = 0; i < 22; i++)
                pen.Paint(Pen.Shade(Lilac, pen.Next(0.9f, 1.3f))).Crystal(new Vector3(pen.Next(-3.8f, 3.8f), pen.Next(7.2f, 11.5f), pen.Next(Foot + 2f, Door - 2f)), new Vector3(pen.Next(-0.25f, 0.25f), 1f, pen.Next(-0.25f, 0.25f)).normalized, pen.Next(0.06f, 0.17f), pen.Next(0.5f, 1.5f));
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 4; i++)
                {
                    var at = new Vector3(s * 4.0f, 0f, -9.4f + i * 6.6f);
                    Worn(pen, Argent).Tube(at, at + Vector3.up * 1.05f, 0.05f, 0.04f, 8).Tube(at, at + Vector3.up * 0.08f, 0.26f, 0.22f, 10).Tube(at + Vector3.up * 1.05f, at + Vector3.up * 1.18f, 0.06f, 0.20f, 10);
                    pen.Shine(Cold).Crystal(at + Vector3.up * 1.16f, Vector3.up, 0.10f, 0.52f);
                }

            // Outside
            pen.Paint(Pen.Shade(Frost, 0.75f)).Box(0f, -0.65f, 0f, 260f, 0.8f, 260f);
            for (int i = 0; i < 46; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(18f, 40f);
                // Nothing stands before the doors or behind the throne
                if (Mathf.Abs(Mathf.Sin(a) * r) < 6f) continue;
                Lit_(pen, new Vector3(Mathf.Sin(a) * r, -0.4f, Mathf.Cos(a) * r - 2f), new Vector3(pen.Next(-0.1f, 0.1f), 1f, pen.Next(-0.1f, 0.1f)), pen.Next(0.8f, 2.0f), pen.Next(6f, 22f), Pen.Shade(Lilac, pen.Next(0.45f, 0.75f)), i % 3 == 0 ? 0.7f : 0f);
            }
        }

        /// <summary>A column of crystal that turns as it climbs, with smaller ones at its foot, and the rib that springs from it.</summary>
        static void Pillar(Pen pen, Vector3 at, int s)
        {
            const int Parts = 7;
            const float Up = 9.4f;
            for (int i = 0; i < Parts; i++)
            {
                float y0 = Up * i / Parts, y1 = Up * (i + 1) / Parts, r = Mathf.Lerp(0.50f, 0.34f, i / (float)Parts);
                pen.At(at, i * 13f);
                Worn(pen, Lilac, 0.09f).Tube(new Vector3(0f, y0, 0f), new Vector3(0f, y1, 0f), r, r * 0.95f, 6, false);
                pen.Shine(Pen.Shade(Cold, 0.55f)).Tube(new Vector3(0f, y1 - 0.02f, 0f), new Vector3(0f, y1 + 0.02f, 0f), r * 0.99f, r * 0.99f, 6, false);
            }
            pen.At(at);
            for (int k = 0; k < 6; k++)
            {
                float a = k * Mathf.PI / 3f + 0.3f;
                var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                Worn(pen, Lilac, 0.15f).Crystal(way * 0.42f - Vector3.up * 0.05f, way * 0.35f + Vector3.up, 0.15f, pen.Next(0.6f, 1.25f));
            }
            // Up to the middle, where it meets the one from the other side
            var from = new Vector3(0f, Up - 0.1f, 0f);
            for (int i = 1; i <= 6; i++)
            {
                float u = i / 6f;
                var to = new Vector3(-s * 5.3f * Mathf.Pow(u, 1.25f), Up + (Tall - Up) * Mathf.Sin(u * Mathf.PI * 0.5f), 0f);
                Worn(pen, Lilac, 0.06f).Tube(from, to, 0.20f, 0.18f, 6, false);
                from = to;
            }
            pen.At(Vector3.zero);
        }

        /// <summary>A wall with a pointed window in it: how wide the wall is to either side of its middle, the window, its sill, where the arch springs and where it ends.</summary>
        static void Lancet(Pen pen, Vector3 middle, Vector3 along, float half, float open, float sill, float spring, float top)
        {
            const int Steps = 8;
            Vector3 At(float u, float y) => middle + along * u + Vector3.up * y;
            void Both(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => Worn(pen, Lilac, 0.05f).Quad(a, b, c, d).Quad(d, c, b, a);
            if (sill > 0f) Both(At(-half, 0f), At(-half, sill), At(half, sill), At(half, 0f));
            Both(At(-half, top), At(-half, Tall), At(half, Tall), At(half, top));
            float Arch(float k) => open * (1f - Mathf.Pow(k, 1.7f));
            var back = Vector3.Cross(along, Vector3.up) * (middle.x + middle.z > 0f ? 0.02f : -0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                Both(At(s * half, sill), At(s * half, spring), At(s * open, spring), At(s * open, sill));
                for (int i = 0; i < Steps; i++)
                {
                    float k0 = i / (float)Steps, k1 = (i + 1) / (float)Steps, y0 = Mathf.Lerp(spring, top, k0), y1 = Mathf.Lerp(spring, top, k1);
                    Both(At(s * half, y0), At(s * half, y1), At(s * Arch(k1), y1), At(s * Arch(k0), y0));
                    pen.Paint(Argent).Tube(At(s * Arch(k0), y0) + back, At(s * Arch(k1), y1) + back, 0.07f, 0.07f, 5, false);
                }
                pen.Paint(Argent).Tube(At(s * open, sill) + back, At(s * open, spring) + back, 0.07f, 0.07f, 5, false);
                pen.Shine(Pen.Shade(Cold, 0.6f)).Tube(At(s * (open + 0.16f), sill) + back * 3f, At(s * (open + 0.16f), spring) + back * 3f, 0.02f, 0.02f, 4, false);
            }
            if (sill <= 0f) return;
            // Tracery
            pen.Paint(Argent).Tube(At(0f, sill), At(0f, top), 0.045f, 0.045f, 5, false);
            for (int s = -1; s <= 1; s += 2) pen.Tube(At(s * open * 0.5f, sill), At(s * open * 0.5f, spring), 0.03f, 0.03f, 5, false).Tube(At(s * open * 0.5f, spring), At(0f, Mathf.Lerp(spring, top, 0.55f)), 0.03f, 0.03f, 5, false);
            pen.Tube(At(-open, sill), At(open, sill), 0.06f, 0.06f, 5);
        }

        /// <summary>A banner of the house: night blue, silver at the hem, and the crown of ice.</summary>
        static void Pennon(Pen pen, Vector3 at, int s)
        {
            pen.Paint(Midnight).Box(at.x, 5.6f, at.z, 0.05f, 5.2f, 1.15f);
            pen.Paint(Argent).Box(at.x - s * 0.02f, 3.05f, at.z, 0.06f, 0.10f, 1.15f).Box(at.x - s * 0.02f, 8.2f, at.z, 0.08f, 0.09f, 1.35f);
            float x = at.x - s * 0.045f;
            pen.Shine(Cold).Box(x, 5.6f, at.z, 0.02f, 0.07f, 0.66f);
            for (int k = -2; k <= 2; k++) pen.Tube(new Vector3(x, 5.62f, at.z + k * 0.15f), new Vector3(x, 6.30f - Mathf.Abs(k) * 0.14f, at.z + k * 0.17f), 0.05f, 0.004f, 4, false);
        }

        // ------------------------------------------------------------ the cabin

        static void Earth(Transform root)
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.Destroy(ball.GetComponent<Collider>());
            ball.name = "The Earth";
            ball.transform.SetParent(root, false);
            ball.transform.localPosition = new Vector3(26f, -20f, 132f);
            ball.transform.localRotation = Quaternion.Euler(0f, 150f, -23f);
            ball.transform.localScale = Vector3.one * 104f;
            var skin = ball.GetComponent<MeshRenderer>();
            skin.sharedMaterial = Resources.Load<Material>("Menu/EarthInHand");
            skin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// <summary>Six metres long, with a window over the whole of the far end.</summary>
        static void DrawCabin(Pen pen)
        {
            const float W = 2.6f, H = 2.75f, Z0 = -3.4f, Z1 = 2.9f;
            for (int i = 0; i < 4; i++)
                for (int k = 0; k < 5; k++)
                    Worn(pen, Deep, 0.10f).Box(-W + (i + 0.5f) * W * 0.5f, -0.04f, Z0 + (k + 0.5f) * (Z1 - Z0) / 5f, W * 0.5f - 0.02f, 0.08f, (Z1 - Z0) / 5f - 0.02f);
            pen.Paint(Dark).Box(0f, -0.12f, (Z0 + Z1) * 0.5f, W * 2f + 0.4f, 0.1f, Z1 - Z0);
            pen.Paint(Hull).Box(0f, H + 0.05f, (Z0 + Z1) * 0.5f, W * 2f + 0.4f, 0.10f, Z1 - Z0);
            pen.Paint(Hull).Box(0f, H * 0.5f, Z0 - 0.05f, W * 2f + 0.4f, H, 0.1f);
            pen.Paint(Deep).Box(0f, 1.05f, Z0 + 0.03f, 1.15f, 2.1f, 0.06f);
            for (int s = -1; s <= 1; s += 2)
            {
                Worn(pen, Hull, 0.04f).Box(s * (W + 0.05f), H * 0.5f, (Z0 + Z1) * 0.5f, 0.10f, H, Z1 - Z0);
                for (int k = 0; k < 4; k++)
                {
                    float z = Z0 + 0.5f + k * 1.75f;
                    // Ribs that lean in towards the ceiling, with a lamp in every one
                    pen.Paint(Pen.Shade(Hull, 0.75f)).Block(new Vector3(s * W, 0f, z), new Vector3(s * W, 0f, z + 0.22f), new Vector3(s * (W - 0.12f), 0f, z + 0.22f), new Vector3(s * (W - 0.12f), 0f, z),
                        new Vector3(s * W, H, z), new Vector3(s * W, H, z + 0.22f), new Vector3(s * (W - 0.55f), H, z + 0.22f), new Vector3(s * (W - 0.55f), H, z));
                    pen.Shine(new Color(0.24f, 0.38f, 0.52f)).Box(s * (W - 0.62f), H - 0.03f, z + 0.9f, 0.10f, 0.04f, 0.9f);
                }
                // A bunk on one side, a bench with lockers over it on the other
                pen.Paint(Deep).Box(s * (W - 0.42f), 0.24f, -1.0f, 0.80f, 0.42f, 2.1f);
                pen.Paint(s < 0 ? Items.Hex(0x3E5570) : Items.Hex(0x4C4238)).Box(s * (W - 0.42f), 0.50f, -1.0f, 0.76f, 0.12f, 2.05f);
                if (s < 0) pen.Paint(Items.Hex(0xA9B2BC)).Box(-(W - 0.42f), 0.60f, -1.8f, 0.55f, 0.11f, 0.34f);
                else for (int k = 0; k < 3; k++) Worn(pen, Hull, 0.06f).Box(W - 0.22f, 1.85f, -1.72f + k * 0.72f, 0.42f, 0.60f, 0.69f);
            }
            // The window: a sill, a frame, and two bars
            pen.Paint(Hull).Box(0f, 0.28f, Z1, W * 2f + 0.2f, 0.56f, 0.30f).Box(0f, H - 0.12f, Z1, W * 2f + 0.2f, 0.26f, 0.30f);
            for (int s = -1; s <= 1; s += 2) pen.Paint(Hull).Box(s * (W - 0.08f), H * 0.5f, Z1, 0.30f, H, 0.30f).Paint(Deep).Box(s * 1.05f, H * 0.5f, Z1, 0.07f, H, 0.14f);
            pen.Shine(new Color(0.10f, 0.30f, 0.42f)).Box(0f, 0.575f, Z1 - 0.10f, W * 1.7f, 0.012f, 0.03f);
        }
    }
}
