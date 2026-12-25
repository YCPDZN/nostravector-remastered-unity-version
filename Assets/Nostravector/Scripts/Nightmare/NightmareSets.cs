using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Where the nightmares of Chapter III take place, drawn with the pen: the plain of Carax under its black hole, the throne hall of
    /// Alphinos on Aridaxx, and the cabin in which the wanderer wakes up. The throne is at -z; the hole is there too.
    /// </summary>
    public static class NightmareSets
    {
        /// <summary>How a place is lit. The two lights behind people follow the camera; the key comes over its shoulder.</summary>
        public class Mood
        {
            public Color sky, middle, ground, key, rim, other;
            public float power, rims, stars;
            /// <summary>Degrees that the key stands to the side of the camera, and above it.</summary>
            public float side = 38f, high = 34f;
        }

        public const string Carax = "carax", Alphinos = "alphinos", Cabin = "cabin";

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

        public static Mood Of(string set) => set == Carax ? Fields : set == Alphinos ? Hall : Ship;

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
            else DrawCabin(pen);
            // Indoors only people throw shadows: the key light comes from behind the camera, straight through the roof.
            Shown.Under(root, pen, set, set == Carax);
            if (set == Carax) Hole(root);
            if (set == Cabin) Earth(root);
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
