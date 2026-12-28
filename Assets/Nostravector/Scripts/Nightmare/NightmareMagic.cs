using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A soft stripe of light between two points, which always turns its face to the camera and adds itself to whatever is behind it:
    /// beams, bolts and their tails, a ward, and the light that comes down from above. In more pieces than one it bends: lightning, and
    /// what a blade leaves behind it.
    /// </summary>
    public class Streak : MonoBehaviour
    {
        /// <summary>What it looks like: a stripe, a ball, a ward with its rings, a wave on the ground, cracks in it, the sweep of a blade, haze over a horizon, or a curtain of the aurora.</summary>
        public enum Kind { Stripe, Ball, Ward, Wave, Cracks, Sweep, Haze, Aurora }

        static readonly int Picture = Shader.PropertyToID("_BaseMap"), Tint = Shader.PropertyToID("_Tint");
        static readonly Texture2D[] pictures = new Texture2D[8];

        Vector3[] points;
        Mesh mesh;
        MeshRenderer view;
        Material skin;
        Color colour;

        public static Streak Begin(Transform parent, Color colour, Kind kind, string name, int pieces = 1)
        {
            var o = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(parent, false);
            var s = o.AddComponent<Streak>();
            s.colour = colour;
            s.mesh = new Mesh { name = name };
            // Left and right, left and right, all the way along
            s.points = new Vector3[pieces * 2 + 2];
            var ups = new Vector3[s.points.Length];
            var uv = new Vector2[s.points.Length];
            var triangles = new int[pieces * 6];
            for (int i = 0; i <= pieces; i++)
            {
                ups[i * 2] = ups[i * 2 + 1] = Vector3.up;
                uv[i * 2] = new Vector2(0f, (float)i / pieces); uv[i * 2 + 1] = new Vector2(1f, (float)i / pieces);
                if (i == pieces) break;
                int at = i * 6, p = i * 2;
                triangles[at] = p; triangles[at + 1] = p + 2; triangles[at + 2] = p + 3; triangles[at + 3] = p; triangles[at + 4] = p + 3; triangles[at + 5] = p + 1;
            }
            s.mesh.MarkDynamic();
            s.mesh.vertices = s.points;
            s.mesh.normals = ups;
            s.mesh.uv = uv;
            s.mesh.triangles = triangles;
            s.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 400f);
            o.GetComponent<MeshFilter>().sharedMesh = s.mesh;
            s.skin = Skin(kind, name);
            s.view = o.GetComponent<MeshRenderer>();
            s.view.sharedMaterial = s.skin;
            s.view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            s.view.receiveShadows = false;
            s.view.enabled = false;
            return s;
        }

        /// <summary>The galaxy's material, which is added to what is behind it, with a picture of its own.</summary>
        public static Material Skin(Kind kind, string name)
        {
            var skin = new Material(Resources.Load<Material>("Nightmare/CyrannusSky")) { name = name };
            skin.SetTexture(Picture, Of(kind));
            return skin;
        }

        /// <summary>Colours such a material, so bright.</summary>
        public static void Lit(Material skin, Color colour, float bright)
        {
            var c = colour.linear * bright;
            c.a = 1f;
            skin.SetColor(Tint, c);
        }

        /// <summary>From here to there, so wide and so bright. No brightness hides it.</summary>
        public void Between(Vector3 from, Vector3 to, float wide, float bright)
        {
            view.enabled = bright > 0.001f;
            if (!view.enabled) return;
            var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            var side = Vector3.Cross(to - from, eye - (from + to) * 0.5f).normalized * (wide * 0.5f);
            Put(from - side, to - side, to + side, from + side, bright);
        }

        /// <summary>Around one point, as a square that faces the camera.</summary>
        public void Around(Vector3 middle, float wide, float bright)
        {
            view.enabled = bright > 0.001f;
            if (!view.enabled) return;
            var eye = Camera.main != null ? Camera.main.transform : transform;
            Vector3 r = eye.right * (wide * 0.5f), u = eye.up * (wide * 0.5f);
            Put(middle - r - u, middle - r + u, middle + r + u, middle + r - u, bright);
        }

        /// <summary>A round thing that stands upright and faces one way, seen from both sides.</summary>
        public void Facing(Vector3 middle, Vector3 way, float wide, float turn, float bright)
        {
            view.enabled = bright > 0.001f;
            if (!view.enabled) return;
            var look = Quaternion.LookRotation(way, Vector3.up) * Quaternion.Euler(0f, 0f, turn);
            Vector3 r = look * Vector3.right * (wide * 0.5f), u = look * Vector3.up * (wide * 0.5f);
            Put(middle - r - u, middle - r + u, middle + r + u, middle + r - u, bright);
        }

        /// <summary>Flat on the ground.</summary>
        public void Flat(Vector3 middle, float wide, float turn, float bright)
        {
            view.enabled = bright > 0.001f;
            if (!view.enabled) return;
            var look = Quaternion.Euler(0f, turn, 0f);
            Vector3 r = look * Vector3.right * (wide * 0.5f), u = look * Vector3.forward * (wide * 0.5f);
            Put(middle - r - u, middle - r + u, middle + r + u, middle + r - u, bright);
        }

        /// <summary>Along as many points as it has pieces, and one more, with its face to the camera.</summary>
        public void Along(Vector3[] way, float wide, float bright)
        {
            view.enabled = bright > 0.001f;
            if (!view.enabled) return;
            var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            for (int i = 0; i < points.Length / 2; i++)
            {
                var on = way[Mathf.Min(i + 1, points.Length / 2 - 1)] - way[Mathf.Max(i - 1, 0)];
                var side = Vector3.Cross(on, eye - way[i]).normalized * (wide * 0.5f);
                points[i * 2] = transform.InverseTransformPoint(way[i] - side); points[i * 2 + 1] = transform.InverseTransformPoint(way[i] + side);
            }
            Show(bright);
        }

        /// <summary>Between two edges, point by point.</summary>
        public void Edges(Vector3[] near, Vector3[] far, float bright)
        {
            view.enabled = bright > 0.001f;
            if (!view.enabled) return;
            for (int i = 0; i < points.Length / 2; i++) { points[i * 2] = transform.InverseTransformPoint(near[i]); points[i * 2 + 1] = transform.InverseTransformPoint(far[i]); }
            Show(bright);
        }

        public void Hide() => view.enabled = false;

        void Put(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float bright)
        {
            points[0] = transform.InverseTransformPoint(a); points[2] = transform.InverseTransformPoint(b);
            points[3] = transform.InverseTransformPoint(c); points[1] = transform.InverseTransformPoint(d);
            Show(bright);
        }

        void Show(float bright)
        {
            mesh.SetVertices(points);
            var c0 = colour.linear * bright;
            // As in NVCommon.hlsl: it keeps its colour, and does not burn out to white
            float most = c0.maxColorComponent;
            if (most > 0.8f) c0 *= (0.8f + (most - 0.8f) * 0.12f) / most;
            c0.a = 1f;
            skin.SetColor(Tint, c0);
        }

        public void Colour(Color to) => colour = to;

        void OnDestroy() { Destroy(mesh); Destroy(skin); }

        /// <summary>Painted once, and kept for as long as the game runs.</summary>
        static Texture2D Of(Kind kind)
        {
            if (pictures[(int)kind] != null) return pictures[(int)kind];
            const int Size = 128;
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size * 2f - 1f, v = (y + 0.5f) / Size * 2f - 1f, r = Mathf.Sqrt(u * u + v * v), k;
                    if (kind == Kind.Stripe) k = Bell(u, 0.30f) * Mathf.SmoothStep(0f, 1f, (1f - Mathf.Abs(v)) * 9f);
                    else if (kind == Kind.Ball) k = Bell(r, 0.30f);
                    else if (kind == Kind.Wave) k = Bell(r - 0.84f, 0.035f) + (r < 0.84f ? 0.45f * Mathf.Pow(r / 0.84f, 5f) : 0f);
                    else if (kind == Kind.Sweep)
                    {
                        // New at the bottom and old at the top; the hand is on the left and the point on the right
                        float old = v * 0.5f + 0.5f, out_ = u * 0.5f + 0.5f;
                        k = Mathf.Pow(1f - old, 1.4f) * (0.55f * out_ * out_ + 0.8f * Bell(out_ - 0.90f, 0.05f));
                    }
                    else if (kind == Kind.Haze)
                    {
                        // The ground is on the left and the sky on the right; it goes round, so both ends are alike
                        float high = u * 0.5f + 0.5f, a = (v + 1f) * Mathf.PI;
                        float thick = 0.62f + 0.20f * Mathf.Sin(a * 3f + 1f + high * 3f) + 0.14f * Mathf.Sin(a * 7f - high * 5f) + 0.08f * Mathf.Sin(a * 13f + 2f + high * 9f);
                        float glow = Mathf.Exp(-high * 4.2f / thick) * (1f - high) * thick;
                        byte g = (byte)(Mathf.Clamp01(glow) * 255f);
                        pixels[y * Size + x] = new Color32(g, g, g, 255);
                        continue;
                    }
                    else if (kind == Kind.Aurora)
                    {
                        // A sharp hem on the left, and rays that run up from it to the right
                        float high = u * 0.5f + 0.5f, a = v * 0.5f + 0.5f;
                        float rays = 0.52f + 0.22f * Mathf.Sin(a * 61f + 3f * Mathf.Sin(a * 9f)) + 0.16f * Mathf.Sin(a * 143f + 2f) + 0.10f * Mathf.Sin(a * 27f);
                        k = Mathf.SmoothStep(0f, 1f, high * 14f) * Mathf.Exp(-high * Mathf.Lerp(5.2f, 2.3f, rays)) * (0.35f + 0.85f * rays) * Mathf.SmoothStep(0f, 1f, (1f - Mathf.Abs(v)) * 4f);
                    }
                    else if (kind == Kind.Cracks)
                    {
                        // Eleven of them run out from where it hit, and none of them runs straight
                        k = 0.9f * Bell(r, 0.10f);
                        for (int i = 0; i < 11; i++)
                        {
                            float way = i / 11f * Mathf.PI * 2f + 0.35f * Mathf.Sin(i * 12.9f), end = 0.62f + 0.34f * Mathf.Sin(i * 7.7f + 1f);
                            float off = Mathf.DeltaAngle(Mathf.Atan2(v, u) * Mathf.Rad2Deg, (way + 0.16f * Mathf.Sin(r * 17f + i * 3f) + 0.07f * Mathf.Sin(r * 41f + i)) * Mathf.Rad2Deg) * Mathf.Deg2Rad * r;
                            if (r < end) k = Mathf.Max(k, Bell(off, 0.030f * (1f - r / end) + 0.008f) * (1f - 0.6f * r / end));
                        }
                    }
                    else
                    {
                        // Two rings, nine spokes between them for the nine points of the crown, and a faint pane
                        float a = Mathf.Atan2(u, v) / (Mathf.PI * 2f) * 9f, spoke = Mathf.Abs(Mathf.Repeat(a, 1f) - 0.5f) * r;
                        k = Bell(r - 0.88f, 0.022f) + 0.8f * Bell(r - 0.52f, 0.016f) + (r > 0.52f && r < 0.88f ? 0.55f * Bell(spoke, 0.018f) : 0f) + (r < 0.88f ? 0.10f + 0.10f * r : 0f);
                    }
                    byte b = (byte)(Mathf.Clamp01(k * Mathf.SmoothStep(0f, 1f, (1f - Mathf.Max(Mathf.Abs(u), Mathf.Abs(v))) * 12f)) * 255f);
                    pixels[y * Size + x] = new Color32(b, b, b, 255);
                }
            var picture = new Texture2D(Size, Size, TextureFormat.RGBA32, true) { name = "Light " + kind, wrapMode = TextureWrapMode.Clamp };
            picture.SetPixels32(pixels);
            picture.Apply();
            return pictures[(int)kind] = picture;
        }

        static float Bell(float x, float wide) => Mathf.Exp(-x * x / (2f * wide * wide));
    }

    /// <summary>What a blade leaves in the air behind it, from somewhere above the hand to the point.</summary>
    public class Sweep
    {
        const int Pieces = 14;
        const float Lasts = 0.17f;
        readonly System.Collections.Generic.List<(Vector3 near, Vector3 far, float at)> been = new System.Collections.Generic.List<(Vector3, Vector3, float)>();
        readonly Vector3[] near = new Vector3[Pieces + 1], far = new Vector3[Pieces + 1];
        readonly Streak shown;
        float t, bright;
        Vector3 lastHand, lastWay;
        bool swung;

        public Sweep(Transform parent, Color colour) => shown = Streak.Begin(parent, colour, Streak.Kind.Sweep, "Sweep", Pieces);

        public void End() { been.Clear(); bright = 0f; if (shown != null) shown.Hide(); }
        /// <summary>Gone for good.</summary>
        public void Drop() { if (shown != null) Object.Destroy(shown.gameObject); }
        /// <summary>Something of it can still be seen.</summary>
        public bool Shown => bright > 0f;

        public void Follow(Vector3 hand, Vector3 point, bool swings, float dt, float light = 4.6f)
        {
            if (shown == null) return;
            t += dt;
            bright = Mathf.MoveTowards(bright, swings ? 1f : 0f, dt / (swings ? 0.05f : 0.16f));
            // It stays where the cut was, and does not follow the blade back.
            var way = point - hand;
            if (swings && !swung) been.Clear();
            swung = swings;
            // A slow picture skips most of a blow. What lies between two of them goes round the hand, and not straight across.
            if (been.Count > 0 && swings && dt > 0.009f)
            {
                int more = Mathf.Min(Mathf.CeilToInt(dt * 120f), 8);
                for (int i = 1; i < more; i++)
                {
                    float u = (float)i / more;
                    Vector3 at = Vector3.Lerp(lastHand, hand, u), to = at + Vector3.Slerp(lastWay, way, u);
                    been.Insert(0, (Vector3.Lerp(at, to, 0.30f), to, t - dt * (1f - u)));
                }
            }
            (lastHand, lastWay) = (hand, way);
            if (swings || been.Count == 0) been.Insert(0, (Vector3.Lerp(hand, point, 0.30f), point, t));
            while (been.Count > 2 && t - been[been.Count - 1].at > Lasts * 1.5f) been.RemoveAt(been.Count - 1);
            if (bright <= 0f) { shown.Hide(); return; }
            for (int i = 0, k = 0; i <= Pieces; i++)
            {
                float then = t - Lasts * i / Pieces;
                while (k < been.Count - 2 && been[k + 1].at > then) k++;
                if (been.Count < 2) { near[i] = been[0].near; far[i] = been[0].far; continue; }
                float u = Mathf.Clamp01(Mathf.InverseLerp(been[k].at, been[k + 1].at, then));
                // Round, however few pictures a second there are.
                var (a, b, c, d) = (been[Mathf.Max(k - 1, 0)], been[k], been[k + 1], been[Mathf.Min(k + 2, been.Count - 1)]);
                near[i] = Bend(a.near, b.near, c.near, d.near, u); far[i] = Bend(a.far, b.far, c.far, d.far, u);
            }
            shown.Edges(near, far, light * bright);
        }

        /// <summary>From b to c, on a curve that also comes from a and goes on to d.</summary>
        static Vector3 Bend(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float u) =>
            b + 0.5f * u * (c - a + u * (2f * a - 5f * b + 4f * c - d + u * (3f * (b - c) + d - a)));
    }

    /// <summary>
    /// Light and dark, as two of the oldest enemies use them: dark bolts that a ward of light catches or does not, the light that
    /// answers a prayer, and a beam of each that push against one another; and what that does to the ground and the sky around them.
    /// NightmareDirector.cs says when, and what becomes of whom.
    /// </summary>
    public class NightmareMagic : MonoBehaviour
    {
        public static readonly Color Gold = new Color(1f, 0.80f, 0.38f), Violet = new Color(0.56f, 0.16f, 1f);
        /// <summary>What the two of them look like in this nightmare.</summary>
        public static Color Light_ = Gold, Dark = Violet;

        class Bolt { public Streak ball, tail; public Func from, to; public float gone = -1f; public System.Action lands; }
        /// <summary>Somewhere that moves.</summary>
        public delegate Vector3 Func();

        const float Flight = 0.34f, High = 30f;
        readonly Bolt[] bolts = new Bolt[3];
        readonly Streak[] good = new Streak[2], bad = new Streak[2];
        Streak ward, heart, shaft, core;
        Light above, middle, struck;

        // What a duel does to the ground it is fought on, and a war above it
        class Wave { public Streak ring, cracks; public Vector3 at; public float gone = -1f, wide, turn; }
        class Rock { public Transform body; public Vector3 way, turning; public float left; }
        class Fork { public Streak glow, core; public readonly Vector3[] way = new Vector3[Bends + 1]; public float left; public float wide; }
        class Shot { public Streak tail; public Vector3 from, to; public float gone = -1f, high; }

        const int Bends = 13;
        const float Spreads = 0.62f, Glows = 2.6f, Strikes = 0.34f, Falls = 1.25f;
        readonly Wave[] waves = new Wave[4];
        readonly Fork[] forks = new Fork[4];
        Rock[] rocks;
        Shot[] shots;
        float flashing, nextShot, nextFork;

        /// <summary>How much of a war there is around them, 0 to 1: shots from host to host, and lightning over the citadel.</summary>
        [System.NonSerialized] public float war;

        Func warded, wardWay, shining;
        float wardLeft, wardTurn, shine, shineTo;

        Func one, other;
        System.Action broken, answered;
        float pushing = -1f, meet;
        bool called;

        public static NightmareMagic Begin(Transform parent)
        {
            var m = new GameObject("Light and dark").AddComponent<NightmareMagic>();
            var t = m.transform;
            t.SetParent(parent, false);
            for (int i = 0; i < m.bolts.Length; i++) m.bolts[i] = new Bolt { ball = Streak.Begin(t, Dark, Streak.Kind.Ball, "Bolt"), tail = Streak.Begin(t, Dark, Streak.Kind.Stripe, "Tail") };
            for (int i = 0; i < 2; i++)
            {
                m.good[i] = Streak.Begin(t, i == 0 ? Light_ : Color.white, Streak.Kind.Stripe, "Beam of light");
                m.bad[i] = Streak.Begin(t, i == 0 ? Dark : new Color(0.86f, 0.62f, 1f), Streak.Kind.Stripe, "Beam of dark");
            }
            m.ward = Streak.Begin(t, new Color(0.45f, 1f, 0.94f), Streak.Kind.Ward, "Ward");
            m.heart = Streak.Begin(t, Color.white, Streak.Kind.Ball, "Where they meet");
            m.shaft = Streak.Begin(t, Light_, Streak.Kind.Stripe, "Light from above");
            m.core = Streak.Begin(t, new Color(1f, 0.94f, 0.78f), Streak.Kind.Stripe, "Its heart");
            m.above = VillainMenu.Lamp("Answer", LightType.Spot, new Color(1f, 0.86f, 0.58f), false, t);
            m.middle = VillainMenu.Lamp("Struggle", LightType.Point, Color.white, false, t);
            m.struck = VillainMenu.Lamp("Lightning", LightType.Point, new Color(0.78f, 0.60f, 1f), false, t);
            m.above.intensity = m.middle.intensity = m.struck.intensity = 0f;
            m.middle.range = 9f;
            m.struck.range = 16f;
            for (int i = 0; i < m.waves.Length; i++) m.waves[i] = new Wave { ring = Streak.Begin(t, Light_, Streak.Kind.Wave, "Wave"), cracks = Streak.Begin(t, Dark, Streak.Kind.Cracks, "Cracks") };
            for (int i = 0; i < m.forks.Length; i++) m.forks[i] = new Fork { glow = Streak.Begin(t, Dark, Streak.Kind.Stripe, "Lightning", Bends), core = Streak.Begin(t, new Color(0.90f, 0.80f, 1f), Streak.Kind.Stripe, "Lightning", Bends) };
            m.shots = new Shot[PhoneGraphics.Sparing ? 6 : 14];
            // Teal goes one way and violet the other.
            for (int i = 0; i < m.shots.Length; i++) m.shots[i] = new Shot { tail = Streak.Begin(t, i % 2 == 0 ? new Color(0.30f, 1f, 0.92f) : new Color(0.72f, 0.28f, 1f), Streak.Kind.Stripe, "Shot") };
            m.rocks = new Rock[PhoneGraphics.Sparing ? 14 : 34];
            for (int i = 0; i < m.rocks.Length; i++)
            {
                var pen = new Pen().Seed(i * 13 + 5);
                pen.Paint(Pen.Shade(new Color(0.20f, 0.17f, 0.29f), pen.Next(0.8f, 1.7f))).Tube(new Vector3(0f, -0.5f, 0f), new Vector3(pen.Next(-0.2f, 0.2f), 0.5f, pen.Next(-0.2f, 0.2f)), pen.Next(0.35f, 0.6f), pen.Next(0.12f, 0.4f), 5);
                var body = new GameObject("Rock").transform;
                body.SetParent(t, false);
                Shown.Under(body, pen, "Rock", false);
                body.gameObject.SetActive(false);
                m.rocks[i] = new Rock { body = body };
            }
            return m;
        }

        /// <summary>Something hits the ground: a wave runs out over it, it cracks, and pieces of it fly.</summary>
        public void Break(Vector3 where, bool light, float wide, int pieces)
        {
            var w = waves[0];
            foreach (var one in waves) if (one.gone < 0f || one.gone > w.gone && w.gone >= 0f) w = one;
            w.at = new Vector3(where.x, 0.05f, where.z);
            w.wide = wide; w.gone = 0f; w.turn = Random.value * 360f;
            w.ring.Colour(light ? Light_ : Color.Lerp(Dark, Color.white, 0.22f));
            w.cracks.Colour(light ? Light_ : Dark);
            foreach (var rock in rocks)
            {
                if (pieces <= 0) break;
                if (rock.left > 0f) continue;
                pieces--;
                float a = Random.value * Mathf.PI * 2f, out_ = Random.Range(0.8f, 1f) * wide * 0.36f;
                rock.way = new Vector3(Mathf.Sin(a) * out_, Random.Range(2.6f, 6.4f), Mathf.Cos(a) * out_);
                rock.turning = Random.insideUnitSphere * 720f;
                rock.left = Random.Range(1.1f, 1.7f);
                rock.body.position = w.at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * Random.Range(0.2f, 0.9f);
                rock.body.rotation = Random.rotation;
                rock.body.localScale = Vector3.one * Random.Range(0.08f, 0.34f);
                rock.body.gameObject.SetActive(true);
            }
        }

        /// <summary>Lightning, from there to here.</summary>
        public void Lightning(Vector3 from, Vector3 to, float wide)
        {
            var f = forks[0];
            foreach (var one in forks) if (one.left < f.left) f = one;
            float far = (to - from).magnitude;
            for (int i = 0; i <= Bends; i++)
            {
                float k = (float)i / Bends, off = i == 0 || i == Bends ? 0f : far * 0.045f;
                f.way[i] = Vector3.Lerp(from, to, k) + new Vector3(Random.Range(-off, off), Random.Range(-off, off) * 0.4f, Random.Range(-off, off));
            }
            f.wide = wide;
            f.left = Strikes;
            flashing = 1f;
            struck.transform.position = to + Vector3.up * 1.4f;
        }

        /// <summary>How bright the sky still is from the last lightning, 0 to 1.</summary>
        public float Flashing => flashing;

        /// <summary>One bolt, from a hand to a heart. It says when it is there.</summary>
        public void Throw(Func from, Func to, System.Action lands)
        {
            foreach (var b in bolts)
            {
                if (b.gone >= 0f) continue;
                b.from = from; b.to = to; b.lands = lands; b.gone = 0f;
                return;
            }
        }

        /// <summary>A ward flares up in front of somebody.</summary>
        public void Ward(Func where, Func way, bool breaks)
        {
            warded = where; wardWay = way;
            wardLeft = breaks ? 0.28f : 0.62f;
        }

        /// <summary>The light is on somebody: at once, or it comes down.</summary>
        public void Shine(Func on, bool atOnce) { shining = on; shineTo = 1f; if (atOnce) shine = 1f; }

        /// <summary>
        /// One pushes light and the other dark. The dark gets nearly all the way, until the light is answered from above; then it goes
        /// through. Both moments are told.
        /// </summary>
        public void Push(Func light, Func dark, System.Action answered, System.Action broken)
        {
            one = light; other = dark;
            this.answered = answered; this.broken = broken;
            pushing = 0f;
            called = false;
        }

        /// <summary>Nothing of it is left for the next shot.</summary>
        public void End()
        {
            foreach (var b in bolts) { b.gone = -1f; b.ball.Hide(); b.tail.Hide(); }
            for (int i = 0; i < 2; i++) { good[i].Hide(); bad[i].Hide(); }
            ward.Hide(); heart.Hide(); shaft.Hide(); core.Hide();
            wardLeft = 0f;
            shine = shineTo = 0f;
            shining = null;
            pushing = -1f;
            above.intensity = middle.intensity = struck.intensity = 0f;
            foreach (var w in waves) { w.gone = -1f; w.ring.Hide(); w.cracks.Hide(); }
            foreach (var f in forks) { f.left = 0f; f.glow.Hide(); f.core.Hide(); }
            foreach (var s in shots) { s.gone = -1f; s.tail.Hide(); }
            foreach (var r in rocks) { r.left = 0f; r.body.gameObject.SetActive(false); }
            war = flashing = 0f;
            nextShot = 0f; nextFork = 0.3f;
        }

        /// <summary>How much of the light from above there is, 0 to 1.</summary>
        public float Shining => shine;

        /// <summary>Seconds that light and dark have been pushing, or below 0 while nobody does.</summary>
        public float Pushing => pushing;

        public void Tick(float dt)
        {
            float t = Time.time, lamp = 0f;
            Broken(dt);
            War(dt);
            foreach (var b in bolts)
            {
                if (b.gone < 0f) continue;
                b.gone += dt;
                float k = Mathf.Clamp01(b.gone / Flight);
                Vector3 from = b.from(), to = b.to(), at = Vector3.Lerp(from, to, k), back = Vector3.Lerp(from, to, Mathf.Max(0f, k - 0.45f));
                b.ball.Around(at, 1.05f + 0.12f * Mathf.Sin(t * 60f), 7f);
                b.tail.Between(back, at, 0.42f, 4.5f);
                middle.transform.position = at;
                middle.color = Dark;
                lamp = 9f;
                if (k < 1f) continue;
                b.gone = -1f;
                b.ball.Hide(); b.tail.Hide();
                b.lands?.Invoke();
            }

            if (wardLeft > 0f)
            {
                wardLeft -= dt;
                wardTurn += dt * 40f;
                float k = Mathf.Clamp01(wardLeft / 0.45f);
                ward.Facing(warded(), wardWay(), 2.5f + 0.25f * (1f - k), wardTurn, 3.4f * k * (0.85f + 0.15f * Mathf.Sin(t * 70f)));
            }
            else ward.Hide();

            Struggle(dt, t, ref lamp);
            middle.intensity = lamp;

            shine = Mathf.MoveTowards(shine, shineTo, dt / 0.55f);
            if (shine > 0f && shining != null)
            {
                var foot = shining();
                float k = Mathf.SmoothStep(0f, 1f, shine), alive = 0.94f + 0.06f * Mathf.Sin(t * 2.3f);
                // It reaches the ground first, and widens after that.
                var top = foot + Vector3.up * High;
                shaft.Between(foot + Vector3.down * 1.2f, top, 4.6f * k, 0.62f * k * alive);
                core.Between(foot + Vector3.down * 0.8f, top, 1.5f * k, 0.50f * k * alive);
                above.transform.SetPositionAndRotation(foot + new Vector3(0f, 9f, 0f), Quaternion.LookRotation(Vector3.down, Vector3.forward));
                above.range = 16f;
                above.spotAngle = 46f;
                above.innerSpotAngle = 20f;
                above.intensity = 210f * k;
            }
            else { shaft.Hide(); core.Hide(); above.intensity = 0f; }
        }

        void Broken(float dt)
        {
            foreach (var w in waves)
            {
                if (w.gone < 0f) continue;
                w.gone += dt;
                float k = Mathf.Clamp01(w.gone / Spreads), left = 1f - k, glow = 1f - Mathf.Clamp01(w.gone / Glows);
                w.ring.Flat(w.at, w.wide * (1f - left * left * left) + 0.4f, 0f, 3.6f * left);
                w.cracks.Flat(w.at, w.wide * 0.62f, w.turn, 3.2f * glow * glow);
                if (w.gone >= Glows) w.gone = -1f;
            }
            foreach (var r in rocks)
            {
                if (r.left <= 0f) continue;
                r.left -= dt;
                r.way += Vector3.down * (9.8f * dt);
                r.body.position += r.way * dt;
                r.body.Rotate(r.turning * dt, Space.World);
                // They bounce once or twice, and lie there
                if (r.body.position.y < 0.05f && r.way.y < 0f) { r.way = new Vector3(r.way.x * 0.5f, r.way.y < -1.2f ? -r.way.y * 0.32f : 0f, r.way.z * 0.5f); r.turning *= 0.45f; r.body.position = new Vector3(r.body.position.x, 0.05f, r.body.position.z); }
                if (r.left <= 0f) r.left = 0.0001f;
            }
        }

        void War(float dt)
        {
            flashing = Mathf.MoveTowards(flashing, 0f, dt / 0.45f);
            foreach (var f in forks)
            {
                if (f.left <= 0f) continue;
                f.left -= dt;
                float k = Mathf.Clamp01(f.left / Strikes);
                f.glow.Along(f.way, f.wide * 5f, 2.6f * k); f.core.Along(f.way, f.wide, 9f * k);
            }
            struck.intensity = 26f * flashing * flashing;
            foreach (var s in shots)
            {
                if (s.gone < 0f) continue;
                s.gone += dt / Falls;
                Vector3 On(float k) => Vector3.Lerp(s.from, s.to, k) + Vector3.up * (4f * s.high * k * (1f - k));
                float at = Mathf.Clamp01(s.gone);
                s.tail.Between(On(Mathf.Max(0f, at - 0.075f)), On(at), 0.26f, 4.4f);
                if (s.gone >= 1f) { s.gone = -1f; s.tail.Hide(); }
            }
            if (war <= 0f) return;
            if ((nextShot -= dt) <= 0f)
            {
                nextShot = Random.Range(0.06f, 0.24f) / war;
                int first = Random.Range(0, shots.Length);
                for (int i = 0; i < shots.Length; i++)
                {
                    int n = (first + i) % shots.Length;
                    var s = shots[n];
                    if (s.gone >= 0f) continue;
                    float x = Random.Range(-17f, 17f), side = n % 2 == 0 ? 1f : -1f;
                    // Not where a camera stands
                    s.from = new Vector3(x, 2f, side * Random.Range(13f, 22f)); s.to = new Vector3(x + Random.Range(-5f, 5f), 0.3f, -side * Random.Range(15f, 26f));
                    s.high = Random.Range(5f, 10f);
                    s.gone = 0f;
                    break;
                }
            }
            if ((nextFork -= dt) <= 0f)
            {
                nextFork = Random.Range(0.9f, 2.4f) / war;
                float x = Random.Range(-52f, 46f);
                Lightning(new Vector3(x + Random.Range(-14f, 14f), 60f, -92f), new Vector3(x, Random.Range(8f, 22f), -76f), 0.55f);
            }
        }

        void Struggle(float dt, float t, ref float lamp)
        {
            if (pushing < 0f) return;
            const float Starts = 0.35f, Lost = 2.9f, Turns = 3.3f, Through = 4.35f;
            pushing += dt;
            if (pushing < Starts) return;
            Vector3 a = one(), b = other();
            if (!called && pushing >= Lost) { called = true; answered?.Invoke(); }
            float press = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Starts, Lost, pushing)), won = Mathf.Pow(Mathf.InverseLerp(Turns, Through, pushing), 1.8f);
            meet = Mathf.Lerp(Mathf.Lerp(0.52f, 0.13f, press) + Mathf.Sin(t * 23f) * 0.012f, 1f, won);
            var at = Vector3.Lerp(a, b, meet);
            float hot = 1f + won, shiver = 1f + 0.10f * Mathf.Sin(t * 47f);
            good[0].Between(a, at, 0.95f * hot * shiver, 3.6f * hot); good[1].Between(a, at, 0.30f * hot, 5f);
            bad[0].Between(b, at, 1.05f * shiver, 4.2f); bad[1].Between(b, at, 0.28f, 3.4f);
            heart.Around(at, 2.1f * hot * shiver, 3.4f);
            middle.transform.position = at + Vector3.up * 0.2f;
            middle.color = Color.Lerp(Dark, Light_, Mathf.Lerp(0.35f, 1f, won));
            lamp = 16f * shiver;
            if (pushing < Through) return;
            pushing = -1f;
            for (int i = 0; i < 2; i++) { good[i].Hide(); bad[i].Hide(); }
            heart.Hide();
            broken?.Invoke();
        }
    }
}
