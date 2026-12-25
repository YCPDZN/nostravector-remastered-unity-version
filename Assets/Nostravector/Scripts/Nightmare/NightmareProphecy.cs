using UnityEngine;

namespace Nostravector
{
    /// <summary>The visions of the Grek: a world on fire among the stars, a black banner under a sky full of ships, and an empire of glass.</summary>
    public static partial class NightmareSets
    {
        public const string Stars = "stars", Black = "banner", Shards = "glass";

        static readonly Mood
            Void_ = new Mood
            {
                sky = new Color(0.060f, 0.095f, 0.080f), middle = new Color(0.050f, 0.070f, 0.060f), ground = new Color(0.045f, 0.030f, 0.020f),
                key = new Color(0.80f, 1f, 0.90f), rim = new Color(1f, 0.36f, 0.14f), other = new Color(1f, 0.46f, 0.18f), power = 0.60f, rims = 44f, stars = 1.8f
            },
            Conquest = new Mood
            {
                sky = new Color(0.180f, 0.110f, 0.095f), middle = new Color(0.190f, 0.090f, 0.065f), ground = new Color(0.090f, 0.045f, 0.036f),
                key = new Color(1f, 0.76f, 0.62f), rim = new Color(1f, 0.38f, 0.20f), other = new Color(1f, 0.30f, 0.16f), power = 0.85f, rims = 40f
            },
            Glazed = new Mood
            {
                sky = new Color(0.150f, 0.270f, 0.260f), middle = new Color(0.105f, 0.200f, 0.195f), ground = new Color(0.060f, 0.115f, 0.110f),
                key = new Color(0.80f, 1f, 0.96f), rim = new Color(0.46f, 1f, 0.88f), other = new Color(0.40f, 0.90f, 1f), power = 1.20f, rims = 44f, stars = 0.8f
            };

        static readonly Color Mirror = Items.Hex(0x6FA9AE), Edge_ = new Color(0.40f, 0.96f, 0.90f);

        static void Foretell(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            if (set == Stars)
            {
                // It fills the sky, and they stand against it
                Ball(root, "BurningWorld", V(0f, 9f, -30f), 20f, "The burning world");
                Flicker.Begin(root, V(0f, 6f, -17f), Flame_, 26f, 30f, 0.12f);
                Motes.Begin(root, new Color(1f, 0.46f, 0.16f), 160, "Embers").Drift(few ? 60 : 160, new Bounds(new Vector3(0f, 6f, -9f), new Vector3(26f, 13f, 22f)));
            }
            else if (set == Black)
            {
                Sky(root, (0f, 0x2A1412), (0.5f, 0x8A3E2A), (0.53f, 0x74301F), (0.62f, 0x4E241E), (1f, 0x24110F));
                Glow(root, new Color(1f, 0.46f, 0.24f), 36f, 0.9f);
                Pennant.Begin(root, V(0f, 0f, -8f), 11.8f);
                Armada.Begin(root, few ? 9 : 26);
                Motes.Begin(root, new Color(1f, 0.44f, 0.18f), 140, "Embers").Drift(few ? 50 : 140, new Bounds(new Vector3(0f, 6f, -6f), new Vector3(24f, 13f, 22f)));
            }
            else if (set == Shards)
            {
                Glow(root, new Color(0.24f, 0.80f, 0.72f), 44f, 0.55f);
                Shatter.Begin(root, few ? 2 : 4);
                Motes.Begin(root, new Color(0.46f, 0.92f, 0.86f), 140, "Dust of glass").Drift(few ? 50 : 140, new Bounds(new Vector3(0f, 5f, -3f), new Vector3(18f, 10f, 18f)));
            }
        }

        /// <summary>A plain of ash at the end of everything.</summary>
        static void DrawStars(Pen pen)
        {
            const int count = 48;
            for (int ring = 0; ring < 12; ring++)
            {
                for (int i = 0; i < count; i++)
                {
                    float a0 = i / (float)count * Mathf.PI * 2f, a1 = (i + 1) / (float)count * Mathf.PI * 2f, r0 = ring * 1.3f, r1 = r0 + 1.3f;
                    Vector3 P(float a, float r) => new Vector3(Mathf.Sin(a) * r, r > 11.7f ? (11.7f - r) * 0.12f : 0f, Mathf.Cos(a) * r);
                    Worn(pen, Items.Hex(0x1C1A1C), 0.28f).Quad(P(a0, r0), P(a0, r1), P(a1, r1), P(a1, r0));
                }
            }
            for (int i = 0; i < 34; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(9f, 15.5f), size = pen.Next(0.2f, 0.9f);
                if (Mathf.Abs(Mathf.Sin(a) * r) < 3f && Mathf.Cos(a) > 0f) continue;
                pen.Paint(Pen.Shade(Items.Hex(0x1C1A1C), pen.Next(0.6f, 1.2f))).Boulder(new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), new Vector3(size * 1.4f, size, size), 0.24f);
            }
        }

        /// <summary>A field where something was lost. The golden banner lies where it fell.</summary>
        static void DrawBlack(Pen pen)
        {
            Ground(pen, Items.Hex(0x3A2420), (x, z) => 0.9f * Mathf.Clamp01((new Vector2(x, z + 6f).magnitude - 10f) / 26f) * Mathf.Sin(x * 0.17f + 1f) * Mathf.Cos(z * 0.14f), 3f, 26, 0.20f);
            pen.Paint(Items.Hex(0x15110F)).Tube(V(0f, 0f, -8f), V(0f, 12.2f, -8f), 0.14f, 0.10f, 10).Dome(V(0f, 12.3f, -8f), Vector3.one * 0.22f, -1f, 1f, 12, 6);
            for (int i = 0; i < 9; i++) pen.Paint(Items.Hex(0x2A1E1A)).Boulder(V(pen.Next(-0.9f, 0.9f), 0.1f, -8f + pen.Next(-0.9f, 0.9f)), Vector3.one * pen.Next(0.4f, 0.9f), 0.24f);
            // Torn down, and its pole broken
            Color cloth = Items.Hex(0xC8962E);
            const int Folds = 9;
            for (int i = 0; i < Folds; i++)
                for (int k = 0; k < 5; k++)
                {
                    if (i > 5 && (i * 5 + k * 3) % 4 == 0) continue;
                    Vector3 P(int u, int v) => V(2.0f + u * 0.40f + v * 0.12f, 0.06f + 0.11f * Mathf.Abs(Mathf.Sin(u * 1.9f + v * 0.8f)), -5.6f + v * 0.42f + 0.10f * Mathf.Sin(u * 1.3f));
                    Vector3 a = P(i, k), b = P(i, k + 1), c = P(i + 1, k + 1), d = P(i + 1, k);
                    Worn(pen, cloth, 0.16f).Quad(a, b, c, d).Quad(d, c, b, a);
                }
            pen.Paint(Items.Hex(0x4A3524)).Tube(V(1.7f, 0.09f, -6.6f), V(2.2f, 0.12f, -2.8f), 0.075f, 0.07f, 8);
            // Whoever stood here before
            for (int i = 0; i < 40; i++)
            {
                float x = pen.Next(-22f, 22f), z = pen.Next(-40f, -11f), lean = pen.Next(-0.5f, 0.5f);
                pen.Paint(Items.Hex(0x17110F)).Tube(new Vector3(x, -0.2f, z), new Vector3(x + lean, pen.Next(1.2f, 2.6f), z + pen.Next(-0.4f, 0.4f)), 0.035f, 0.02f, 5, false);
            }
            for (int i = 0; i < 5; i++) Fire(pen, V(-16f + i * 8.5f, 0f, -24f - i % 2 * 7f), 0.9f + i % 3 * 0.3f);
        }

        /// <summary>One of the fleet, nose at -z. The browser game's prophecy uses the shape of the Federation's dropships.</summary>
        public static void DrawShip(Pen pen)
        {
            Color hull = Items.Hex(0x0E0D10);
            pen.Paint(hull).Box(0f, 0f, 0f, 6f, 3f, 14f, 0.88f).Box(0f, 1.6f, -4.6f, 4.2f, 1.2f, 4f, 0.7f);
            pen.Block(new Vector3(-3f, -1.5f, -7f), new Vector3(3f, -1.5f, -7f), new Vector3(0.6f, -1.1f, -12f), new Vector3(-0.6f, -1.1f, -12f), new Vector3(-2.7f, 1.4f, -7f), new Vector3(2.7f, 1.4f, -7f), new Vector3(0.6f, -0.5f, -12f), new Vector3(-0.6f, -0.5f, -12f));
            for (int s = -1; s <= 1; s += 2)
            {
                pen.Paint(hull).Box(s * 5.0f, 0.4f, 2f, 5f, 0.5f, 6f, 0.7f).Tube(new Vector3(s * 7.2f, 0.3f, -1.5f), new Vector3(s * 7.2f, 0.3f, 6f), 1.05f, 1.2f, 10);
                pen.Shine(new Color(1f, 0.32f, 0.16f)).Tube(new Vector3(s * 7.2f, 0.3f, 6.0f), new Vector3(s * 7.2f, 0.3f, 6.2f), 0.85f, 0.85f, 10);
            }
            pen.Shine(new Color(1f, 0.32f, 0.16f)).Box(0f, -0.1f, 7.05f, 3.4f, 0.9f, 0.10f);
        }

        /// <summary>A floor like dark water. What stands on it is hung there by Shatter.</summary>
        static void DrawShards(Pen pen)
        {
            for (int ring = 0; ring < 11; ring++)
            {
                int count = 8 + ring * 6;
                for (int i = 0; i < count; i++)
                {
                    float a0 = (i + 0.03f) / count * Mathf.PI * 2f, a1 = (i + 0.97f) / count * Mathf.PI * 2f, r0 = ring * 1.6f + 0.02f, r1 = r0 + 1.56f;
                    Vector3 P(float a, float r) => new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r - 3f);
                    Worn(pen, Items.Hex(0x1E3E40), 0.18f).Quad(P(a0, r0), P(a0, r1), P(a1, r1), P(a1, r0));
                }
            }
            pen.Shine(Pen.Shade(Edge_, 0.35f)).Ring(new Vector3(0f, 0.01f, -3f), 4.72f, 4.80f, 0.01f, 48).Ring(new Vector3(0f, 0.01f, -3f), 9.5f, 9.6f, 0.01f, 64);
            pen.Paint(Items.Hex(0x040A0A)).Box(0f, -0.55f, 0f, 500f, 1f, 500f);
        }

        /// <summary>One length of a column: six sides of glass, of which no two catch the light alike, and light along some of its edges.</summary>
        public static void DrawPane(Pen pen, float wide, float tall, bool top)
        {
            const int Sides = 6, Rows = 3;
            Vector3 On(int side, float v)
            {
                float a = side * Mathf.PI * 2f / Sides + 0.26f, r = wide * 0.56f * (top ? 1f - 0.96f * v : 1f);
                return new Vector3(Mathf.Sin(a) * r, (v - 0.5f) * tall, Mathf.Cos(a) * r);
            }
            for (int side = 0; side < Sides; side++)
                for (int row = 0; row < Rows; row++)
                {
                    // Deep in the middle of it and pale where it is cut
                    float v0 = row / (float)Rows, v1 = (row + 1f) / Rows, cut = pen.Next(-0.10f, 0.10f);
                    Vector3 a = On(side, v0), b = On(side, v1), c = On(side + 1, v1), d = On(side + 1, v0), m = Vector3.Lerp(Vector3.Lerp(a, d, 0.5f + cut), Vector3.Lerp(b, c, 0.5f - cut), 0.5f);
                    float shade = side % 2 == 0 ? 0.34f : 0.62f;
                    pen.Paint(Pen.Shade(Mirror, shade * pen.Next(0.7f, 1.2f))).Triangle(a, b, m);
                    pen.Paint(Pen.Shade(Mirror, shade * pen.Next(1.1f, 1.9f))).Triangle(b, c, m);
                    pen.Paint(Pen.Shade(Mirror, shade * pen.Next(0.6f, 1.0f))).Triangle(c, d, m);
                    pen.Paint(Pen.Shade(Mirror, shade * pen.Next(0.4f, 0.8f))).Triangle(d, a, m);
                }
            // Inside, for when it breaks
            for (int s = -1; s <= 1; s += 2)
                for (int side = 0; side < Sides && !(top && s > 0); side++)
                {
                    Vector3 a = On(side, s < 0 ? 0f : 1f), b = On(side + 1, s < 0 ? 0f : 1f), m = new Vector3(0f, s * tall * 0.5f, 0f);
                    pen.Paint(Pen.Shade(Mirror, 1.5f));
                    if (s > 0) pen.Triangle(m, a, b); else pen.Triangle(m, b, a);
                }
            pen.Shine(Pen.Shade(Edge_, 0.8f));
            for (int side = 0; side < Sides; side += top ? 2 : 3) pen.Tube(On(side, 0f), On(side, 1f), 0.016f, 0.016f, 4, false);
        }
    }

    // ------------------------------------------------------------ what moves in these places

    /// <summary>Lets go of what was made for something when it goes.</summary>
    public class Owned : MonoBehaviour
    {
        Object[] all = System.Array.Empty<Object>();
        public void Has(params Object[] these) => all = these;
        void OnDestroy() { foreach (var o in all) if (o != null) Destroy(o); }
    }

    /// <summary>A light like that of a fire.</summary>
    public class Flicker : MonoBehaviour
    {
        Light lamp;
        float power, much, seed;

        public static void Begin(Transform parent, Vector3 at, Color colour, float range, float power, float much = 0.28f)
        {
            var f = new GameObject("Firelight").AddComponent<Flicker>();
            f.transform.SetParent(parent, false);
            f.transform.localPosition = at;
            f.lamp = f.gameObject.AddComponent<Light>();
            f.lamp.type = LightType.Point;
            f.lamp.color = colour;
            f.lamp.range = range;
            f.lamp.shadows = LightShadows.None;
            f.power = power;
            f.much = GameSettings.ReducedMotion ? 0f : much;
            f.seed = at.x * 3.1f + at.z;
            f.Update();
        }

        void Update()
        {
            float t = Time.time;
            lamp.intensity = power * (1f + much * (Mathf.Sin(t * 11f + seed) * 0.5f + (Mathf.PerlinNoise(t * 7f, seed) - 0.5f) * 1.6f));
        }
    }

    /// <summary>The guns, a long way off: the sky behind the houses lights up, again and again.</summary>
    public class Barrage : MonoBehaviour
    {
        const int Pieces = 10;
        Streak light_;
        readonly Vector3[] low = new Vector3[Pieces + 1], high = new Vector3[Pieces + 1];
        float wait = 0.6f, bright;

        public static void Begin(Transform parent)
        {
            if (GameSettings.ReducedMotion) return;
            var b = new GameObject("Guns").AddComponent<Barrage>();
            b.transform.SetParent(parent, false);
            b.light_ = Streak.Begin(b.transform, new Color(1f, 0.66f, 0.38f), Streak.Kind.Haze, "Flash", Pieces);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            bright *= Mathf.Exp(-dt * 6f);
            if ((wait -= dt) <= 0f)
            {
                wait = Random.Range(1.2f, 4.2f);
                bright = Random.Range(0.6f, 1.2f);
                float middle = Mathf.PI + Random.Range(-0.5f, 0.5f);
                for (int i = 0; i <= Pieces; i++)
                {
                    float a = middle + (i / (float)Pieces - 0.5f) * 0.9f, hump = Mathf.Sin(i / (float)Pieces * Mathf.PI);
                    low[i] = new Vector3(Mathf.Sin(a) * 160f, -6f, Mathf.Cos(a) * 160f);
                    high[i] = low[i] + Vector3.up * (4f + 62f * hump);
                }
            }
            light_.Edges(low, high, bright);
        }
    }

    /// <summary>A black banner that climbs its pole and spreads in the wind.</summary>
    public class Pennant : MonoBehaviour
    {
        const int Across = 16, Down = 8;
        const float Wide = 4.6f, Tall = 3f;
        Mesh cloth;
        readonly Vector3[] points = new Vector3[(Across + 1) * (Down + 1) * 2];
        float top, age;

        public static void Begin(Transform parent, Vector3 foot, float top)
        {
            var o = new GameObject("Banner", typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(parent, false);
            o.transform.localPosition = foot;
            var b = o.AddComponent<Pennant>();
            b.top = top;
            int sheet = b.points.Length / 2;
            var triangles = new int[Across * Down * 12];
            var colours = new Color32[b.points.Length];
            for (int i = 0; i < colours.Length; i++) colours[i] = new Color32(9, 8, 10, 0);
            for (int y = 0, t = 0; y < Down; y++)
                for (int x = 0; x < Across; x++)
                {
                    int a = y * (Across + 1) + x, c = a + Across + 1;
                    foreach (int k in new[] { a, a + 1, c + 1, a, c + 1, c }) triangles[t++] = k;
                    foreach (int k in new[] { a, c + 1, a + 1, a, c, c + 1 }) triangles[t++] = sheet + k;
                }
            b.cloth = new Mesh { name = "Banner" };
            b.cloth.MarkDynamic();
            b.cloth.vertices = b.points;
            b.cloth.colors32 = colours;
            b.cloth.triangles = triangles;
            b.cloth.bounds = new Bounds(new Vector3(0f, 6f, 0f), Vector3.one * 24f);
            o.GetComponent<MeshFilter>().sharedMesh = b.cloth;
            o.GetComponent<MeshRenderer>().sharedMaterial = Resources.Load<Material>("Planet/Gear");
            b.Update();
        }

        void OnEnable() => age = 0f;

        void Update()
        {
            age += Time.deltaTime;
            float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age / 4.6f)), open = Mathf.SmoothStep(0.12f, 1f, Mathf.Clamp01((age - 1.6f) / 3.4f)), y0 = Mathf.Lerp(3.6f, top, up), t = Time.time;
            int sheet = points.Length / 2;
            for (int y = 0; y <= Down; y++)
                for (int x = 0; x <= Across; x++)
                {
                    float u = x / (float)Across, v = y / (float)Down, wave = Mathf.Sin(u * 7.5f - t * 5.2f + v * 1.3f) * 0.34f * u + Mathf.Sin(u * 15f - t * 8.3f) * 0.08f * u;
                    // Until the wind has it, it hangs
                    var at = new Vector3(-(0.12f + u * Wide * open), y0 - v * Tall - u * (1f - open) * 1.5f - 0.25f * u * u, wave * open + (1f - open) * 0.15f * Mathf.Sin(u * 20f));
                    int k = y * (Across + 1) + x;
                    points[k] = points[sheet + k] = at;
                }
            cloth.vertices = points;
            cloth.RecalculateNormals();
        }

        void OnDestroy() => Destroy(cloth);
    }

    /// <summary>Ships beyond counting, on their way over.</summary>
    public class Armada : MonoBehaviour
    {
        Transform[] ships;
        Vector3[] from;

        public static void Begin(Transform parent, int count)
        {
            var a = new GameObject("Fleet").AddComponent<Armada>();
            a.transform.SetParent(parent, false);
            a.ships = new Transform[count];
            a.from = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                // The nine of the browser game first, and the others behind them
                int row = i / 5;
                var at = i < 9 ? new Vector3(12f - i % 5 * 6f, 14f + i % 3 * 2.5f, -26f - row * 6f) : new Vector3(((i * 7) % 13 - 6) * 7.5f, 19f + i % 4 * 4.5f, -48f - (i * 5) % 11 * 7f);
                var ship = a.ships[i] = new GameObject("Ship").transform;
                ship.SetParent(a.transform, false);
                ship.localScale = Vector3.one * (i < 9 ? 0.22f : 0.30f);
                ship.localRotation = Quaternion.Euler(0f, 180f, 0f);
                a.from[i] = at;
                var pen = new Pen().Seed(3);
                NightmareSets.DrawShip(pen);
                Shown.Under(ship, pen, "Ship", false);
            }
            a.Update();
        }

        float age;
        void OnEnable() => age = 0f;

        void Update()
        {
            age += Time.deltaTime;
            for (int i = 0; i < ships.Length; i++) ships[i].localPosition = from[i] + new Vector3(0f, 0.12f * Mathf.Sin(Time.time * 0.8f + i * 1.7f), age * (i < 9 ? 0.55f : 0.9f) - 3f);
        }
    }

    /// <summary>Fourteen columns of glass in a ring. Then they break.</summary>
    public class Shatter : MonoBehaviour
    {
        class Piece { public Transform it; public Vector3 at, way, spin; }

        Piece[] pieces;
        bool broken;
        float age;

        public static void Begin(Transform parent, int lengths)
        {
            var s = new GameObject("Columns").AddComponent<Shatter>();
            s.transform.SetParent(parent, false);
            s.pieces = new Piece[14 * lengths];
            var pen = new Pen().Seed(77);
            for (int i = 0; i < 14; i++)
            {
                float a = i / 14f * Mathf.PI * 2f, tall = 6f + i % 4 * 2f, part = tall / lengths;
                for (int k = 0; k < lengths; k++)
                {
                    var it = new GameObject("Pane").transform;
                    it.SetParent(s.transform, false);
                    var draw = new Pen().Seed(i * 9 + k);
                    NightmareSets.DrawPane(draw, 1.2f, part * 0.985f, k == lengths - 1);
                    Shown.Under(it, draw, "Pane");
                    var out_ = new Vector3(-Mathf.Cos(a), 0f, Mathf.Sin(a));
                    s.pieces[i * lengths + k] = new Piece
                    {
                        it = it, at = new Vector3(out_.x * 7f, (k + 0.5f) * part, out_.z * 7f - 3f),
                        way = (out_ + Vector3.up * pen.Next(1.0f, 2.2f) * (0.5f + 0.3f * k)) * pen.Next(1.6f, 3.6f) + new Vector3(pen.Next(-0.8f, 0.8f), 0f, pen.Next(-0.8f, 0.8f)),
                        spin = new Vector3(pen.Next(-140f, 140f), pen.Next(-60f, 60f), pen.Next(-110f, 110f))
                    };
                }
            }
            s.Whole();
        }

        void OnEnable() { if (pieces != null) Whole(); }

        void Whole()
        {
            broken = false;
            age = 0f;
            foreach (var p in pieces) p.it.SetLocalPositionAndRotation(p.at, Quaternion.identity);
        }

        public void Break() { broken = true; age = 0f; }

        void Update()
        {
            if (!broken) return;
            age += Time.deltaTime;
            foreach (var p in pieces)
            {
                var at = p.at + p.way * age + Vector3.down * (0.5f * 9.8f * 0.3f * age * age);
                bool lies = at.y < 0.35f;
                if (lies) at.y = 0.35f;
                p.it.localPosition = at;
                if (!lies) p.it.localRotation = Quaternion.Euler(p.spin * age);
            }
        }
    }
}
