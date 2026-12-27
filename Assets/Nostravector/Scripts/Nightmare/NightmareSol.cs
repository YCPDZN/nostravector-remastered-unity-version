using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The plain below Olympus Mons, where Thomas Hawthorne comes down on Mars in the Cygnus Terra Imperius and tells nobody at all whose Sol
    /// is. It is no nightmare, but it is told in the same way. He stands on a dais at the foot of the ramp, in the middle; the ship is
    /// behind him at -z, and at +z there is only the storm, until his army stands there. The words and the voice are from the browser game.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Sol = "sol";

        /// <summary>The middle of the ship's hull, and of the ring that burns in her side.</summary>
        public static readonly Vector3 CygnusAt = new Vector3(10f, 40f, -56f), CygnusHeart = CygnusAt + new Vector3(-48f, 2f, 22.6f);
        /// <summary>Where her three engines burn, and in what.</summary>
        public static readonly (Vector3 at, bool cold)[] Engines = { (CygnusAt + new Vector3(116f, 8f, 14f), false), (CygnusAt + new Vector3(116f, 8f, -14f), false), (CygnusAt + new Vector3(116f, -6f, 0f), true) };
        public static readonly Color CygnusFire = new Color(1f, 0.48f, 0.16f), CygnusTeal = new Color(0.16f, 1f, 0.85f), CygnusCold = new Color(0.35f, 0.86f, 1f);

        static readonly Mood Storming = new Mood
        {
            sky = new Color(0.185f, 0.078f, 0.056f), middle = new Color(0.205f, 0.080f, 0.050f), ground = new Color(0.085f, 0.030f, 0.020f),
            key = new Color(1f, 0.66f, 0.48f), rim = new Color(1f, 0.20f, 0.12f), other = new Color(0.42f, 0.60f, 1f), power = 0.95f, rims = 62f
        };

        static Mood MoodOfSol(string set) => set == Sol ? Storming : null;

        /// <summary>Flat where he and his army stand, and dunes further out.</summary>
        static float Dunes(float x, float z)
        {
            float far = Mathf.SmoothStep(0f, 1f, (new Vector2(x, z - 10f).magnitude - 38f) / 60f);
            return far * (2.3f * Mathf.Sin(x * 0.047f + 0.6f) * Mathf.Cos(z * 0.055f) + 0.8f * Mathf.Sin(x * 0.13f + z * 0.09f)) - 0.02f;
        }

        static bool DrawSol(Pen pen, string set)
        {
            if (set != Sol) return false;
            Color dust = Items.Hex(0x6E3018), stone = Items.Hex(0x43200F), plate = Items.Hex(0x23252B), edge = new Color(1f, 0.16f, 0.12f);
            Ground(pen, dust, Dunes, 4.2f, 41, 0.10f);
            Mountain(pen, Items.Hex(0x2C130C));
            for (int i = 0; i < 260; i++)
            {
                float x = pen.Next(-130f, 130f), z = pen.Next(-110f, 130f), r = 0.25f + 2.6f * Mathf.Pow(pen.Next(), 4f);
                // Nothing where they stand, and nothing in front of the cameras
                if (Mathf.Abs(x) < 24f && z > -14f && z < 60f || z > 40f && r > 1f) continue;
                Worn(pen, stone, 0.2f).Boulder(new Vector3(x, Dunes(x, z) + r * 0.15f, z), new Vector3(r * 2.2f, r * 1.4f, r * 1.9f), 0.24f);
            }
            // The dais, with a line of red light around it
            pen.Paint(plate).Tube(new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.6f, 0f), 4.8f, 4.3f, 28);
            pen.Shine(edge).Ring(new Vector3(0f, 0.605f, 0f), 3.92f, 4.02f, 0.012f, 40);
            // The ramp out of her belly, down to the dust behind him
            Vector3 high = new Vector3(0f, 25.6f, -39f), low = new Vector3(0f, 0.55f, -4.0f), way = (low - high).normalized, over = Vector3.Cross(way, Vector3.right).normalized;
            if (over.y < 0f) over = -over;
            pen.Within(high, Vector3.right, over, way);
            float length = (low - high).magnitude;
            pen.Paint(plate).Box(0f, -0.45f, length * 0.5f, 9f, 0.8f, length);
            for (float z = 0.8f; z < length - 0.6f; z += 1.25f) Worn(pen, Items.Hex(0x33363E), 0.12f).Box(0f, -0.02f, z, 7.6f, 0.10f, 0.72f);
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(plate).Box(s * 4.35f, 0.18f, length * 0.5f, 0.34f, 0.62f, length);
                pen.Shine(edge).Box(s * 4.35f, 0.52f, length * 0.5f, 0.10f, 0.06f, length - 0.4f);
            }
            pen.At(Vector3.zero);
            foreach (var at in Poles)
            {
                pen.Paint(plate).Tube(new Vector3(at.x, -0.2f, at.z), new Vector3(at.x, at.y + 0.6f, at.z), 0.16f, 0.12f, 8).Box(at.x, 0.12f, at.z, 1.1f, 0.5f, 1.1f, 0.8f);
                pen.Tube(new Vector3(at.x - 1.9f, at.y, at.z + 0.22f), new Vector3(at.x + 1.9f, at.y, at.z + 0.22f), 0.08f, 0.08f, 6);
                pen.Shine(edge).Box(at.x, at.y + 0.72f, at.z, 0.18f, 0.18f, 0.18f);
            }
            return true;
        }

        /// <summary>The banners of Terra Imperia, either side of him: where each hangs from.</summary>
        static readonly Vector3[] Poles = { new Vector3(-7.6f, 10.6f, -2.4f), new Vector3(7.6f, 10.6f, -2.4f), new Vector3(-13.6f, 12.6f, -5.6f), new Vector3(13.6f, 12.6f, -5.6f) };

        /// <summary>Black and crimson, with a hem of two points, hanging down from its bar.</summary>
        public static void DrawImperial(Pen pen)
        {
            Color cloth = Items.Hex(0x86101A), black = Items.Hex(0x120305), light = new Color(1f, 0.20f, 0.18f);
            const int Folds = 8;
            const float Half = 1.72f, Long = 7.2f;
            float Out(float x, float down) => 0.16f * down * Mathf.Sin(x * 2.6f + 0.6f);
            Vector3 P(float x, float down) => new Vector3(x, -down * (Long - 0.8f + 0.8f * Mathf.Abs(x) / Half), Out(x, down));
            for (int i = 0; i < Folds; i++)
                for (int k = 0; k < 5; k++)
                {
                    float x0 = -Half + 2f * Half * i / Folds, x1 = -Half + 2f * Half * (i + 1) / Folds, u0 = k / 5f, u1 = (k + 1) / 5f;
                    Vector3 a = P(x0, u1), b = P(x0, u0), c = P(x1, u0), d = P(x1, u1);
                    Worn(pen, i == 0 || i == Folds - 1 ? black : cloth, 0.10f).Quad(a, b, c, d).Quad(d, c, b, a);
                }
            // A black diamond with an eye in it
            void Diamond(float r, float ahead)
            {
                Vector3 m = new Vector3(0f, -3.1f, ahead);
                pen.Quad(m + new Vector3(r * 0.62f, 0f, 0f), m + new Vector3(0f, r, 0f), m + new Vector3(-r * 0.62f, 0f, 0f), m + new Vector3(0f, -r, 0f));
            }
            pen.Paint(black); Diamond(1.75f, 0.20f);
            pen.Paint(cloth); Diamond(1.35f, 0.22f);
            pen.Paint(black); Diamond(1.10f, 0.24f);
            pen.Shine(light); Diamond(0.42f, 0.26f);
        }

        /// <summary>
        /// The Cygnus Terra Imperius, around the middle of her hull, with her prow at -x: a long hull of gunmetal, a crescent of armour around the
        /// prow, a ring of fire in her side, a tower with a red light on it, three engines, and the four legs she stands on.
        /// </summary>
        public static void DrawCygnus(Pen pen)
        {
            Color hull = Items.Hex(0x565C66), dark = Items.Hex(0x1C1F25), pale = Items.Hex(0x747B86), name = new Color(0.86f, 0.13f, 0.15f);
            const float Front = 21f;
            // The hull in layers
            pen.Paint(hull).Box(10f, 0f, 0f, 170f, 24f, 42f, 0.94f).Box(25f, 16f, 0f, 130f, 9f, 32f, 0.9f);
            pen.Paint(dark).Box(0f, -15f, 0f, 150f, 8f, 26f).Box(30f, 4f, 0f, 90f, 6f, 47f);
            // Plates on the side they see, and under her
            for (int i = 0; i < 26; i++)
                for (int k = 0; k < 4; k++)
                {
                    float x = -72f + i * 6.4f, y = -9f + k * 5.7f;
                    if (new Vector2(x + 48f, y - 2f).magnitude < 24f || k == 2 && x > -15f && x < 76f) continue;
                    Worn(pen, (i * 5 + k * 3) % 7 == 0 ? pale : hull, 0.16f).Box(x + pen.Next(-0.5f, 0.5f), y, Front - 0.15f + pen.Next(0f, 0.5f), pen.Next(4.6f, 6.1f), pen.Next(4.2f, 5.4f), 0.8f, 0.96f);
                }
            for (int i = 0; i < 22; i++) for (int k = -2; k <= 2; k++) Worn(pen, dark, 0.3f).Box(-68f + i * 6.7f, -19.2f - pen.Next(0f, 0.6f), k * 5f, pen.Next(4f, 6.3f), 0.9f, 4.5f, 0.94f);
            // What nobody but her crew has a name for
            for (int i = 0; i < 210; i++)
            {
                float x = pen.Next(-66f, 88f), wide = pen.Next(1f, 6f);
                bool top = pen.Next() < 0.4f;
                if (!top && Mathf.Abs(x + 48f) < 25f) continue;
                Worn(pen, dark, 0.35f).Box(x, top ? 21f + pen.Next(0f, 1.6f) : pen.Next(-12f, 11f), top ? pen.Next(-13f, 13f) : Front + 0.4f, wide, pen.Next(0.6f, 2.8f), top ? wide * 0.6f : 0.9f);
            }
            // Her windows, deck by deck
            for (int i = 0; i < 210; i++)
            {
                float x = pen.Next(-14f, 90f), y = -10f + Mathf.Floor(pen.Next(0f, 6.99f)) * 3.1f;
                if (y > 3f && y < 13f && x < 77f) continue;
                pen.Shine(i % 5 == 0 ? new Color(0.35f, 1f, 0.88f) : new Color(1f, 0.68f, 0.36f)).Box(x, y, Front + 0.75f, 1.3f, 0.42f, 0.2f);
            }
            // The tower
            pen.Paint(hull).Box(52f, 26f, 0f, 40f, 14f, 22f, 0.86f).Box(56f, 37f, 0f, 24f, 10f, 16f, 0.84f);
            pen.Paint(dark).Box(58f, 44.5f, 0f, 13f, 6f, 10f, 0.8f);
            for (int k = 0; k < 9; k++) pen.Shine(new Color(1f, 0.68f, 0.36f)).Box(47.5f + k * 2.1f, 38f, 7.5f, 1.4f, 0.7f, 0.4f);
            foreach (var (x, tall) in new[] { (54f, 14f), (58f, 21f), (62f, 11f) }) pen.Paint(dark).Tube(new Vector3(x, 46f, 0f), new Vector3(x, 46f + tall, 0f), 0.45f, 0.15f, 6);
            pen.Shine(new Color(1f, 0.12f, 0.10f)).Box(58f, 67.4f, 0f, 1.5f, 1.5f, 1.5f);
            // The crescent, open towards her stern, and the spear between its horns
            Crescent(pen, hull, new Vector3(-62f, 5f, 0f), 27f, 7.5f, 40f);
            Crescent(pen, dark, new Vector3(-62f, 5f, 0f), 31.5f, 2.6f, 46f);
            pen.Paint(pale).Tube(new Vector3(-72f, 0f, 0f), new Vector3(-138f, -1f, 0f), 9f, 0.2f, 6);
            foreach (int s in new[] { -1, 1 }) pen.Paint(dark).Box(-72f, -2f, s * 14f, 40f, 2f, 9f, 0.7f);
            // The ring at her heart: orange fire, and something cold inside it
            Vector3 heart = new Vector3(-48f, 2f, Front);
            pen.Within(heart, Vector3.right, Vector3.forward, Vector3.down);
            pen.Paint(dark).Ring(new Vector3(0f, 0.2f, 0f), 0f, 11f, 1.6f, 40).Paint(hull).Ring(new Vector3(0f, 0.3f, 0f), 20.5f, 24f, 3.4f, 60);
            pen.Shine(CygnusFire).Ring(new Vector3(0f, 0.8f, 0f), 17.4f, 20.0f, 1.9f, 60);
            pen.Shine(CygnusTeal).Ring(new Vector3(0f, 0.9f, 0f), 11.4f, 12.8f, 1.5f, 48);
            for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6f; Vector3 out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); Worn(pen, hull, 0.2f).Tube(out_ * 12.8f + new Vector3(0f, 0.7f, 0f), out_ * 17.6f + new Vector3(0f, 0.7f, 0f), 0.8f, 1.1f, 6); }
            pen.At(Vector3.zero);
            // Engines
            foreach (var (at, cold) in Engines)
            {
                var m = at - CygnusAt;
                pen.Paint(hull).Tube(new Vector3(88f, m.y, m.z), new Vector3(114f, m.y, m.z), 7.6f, 9f, 24);
                for (int k = 0; k < 4; k++) pen.Paint(dark).Tube(new Vector3(92f + k * 5.4f, m.y, m.z), new Vector3(93.6f + k * 5.4f, m.y, m.z), 8.9f + k * 0.2f, 8.9f + k * 0.2f, 24);
                pen.Shine(cold ? CygnusCold : CygnusFire).Tube(new Vector3(114f, m.y, m.z), new Vector3(115f, m.y, m.z), 7f, 6.2f, 24);
            }
            // Four legs, and what they stand on
            foreach (float x in new[] { -34f, 70f })
                foreach (int s in new[] { -1, 1 })
                {
                    pen.Paint(dark).Tube(new Vector3(x, -14f, s * 13f), new Vector3(x + 3f, -39.4f, s * 17f), 2.3f, 1.6f, 10).Tube(new Vector3(x + 12f, -17f, s * 10f), new Vector3(x + 2.4f, -31f, s * 15.8f), 0.9f, 0.9f, 8);
                    pen.Tube(new Vector3(x + 3f, -40.2f, s * 17f), new Vector3(x + 3f, -38.8f, s * 17f), 5.4f, 4.4f, 14);
                }
            // Who she is, for whoever stands in front of her
            pen.Within(new Vector3(30f, 4f, 23.7f), 180f);
            pen.Shine(name).Write("CYGNUS TERRA IMPERIUS", Vector3.zero, 4.2f);
            pen.At(Vector3.zero);
        }

        /// <summary>An arc of armour around z, thin at both horns: how far out, how thick, and how deep in the middle.</summary>
        static void Crescent(Pen pen, Color of, Vector3 middle, float out_, float thick, float deep)
        {
            const int Pieces = 22;
            Vector3[] At(int i)
            {
                float u = i / (float)Pieces, a = Mathf.Lerp(72f, 288f, u) * Mathf.Deg2Rad, full = Mathf.Pow(Mathf.Sin(u * Mathf.PI), 0.6f), t = thick * (0.08f + 0.46f * full), d = deep * (0.05f + 0.45f * full);
                var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                return new[] { middle + way * (out_ - t) - Vector3.forward * d, middle + way * (out_ - t) + Vector3.forward * d, middle + way * (out_ + t) + Vector3.forward * d * 0.8f, middle + way * (out_ + t) - Vector3.forward * d * 0.8f };
            }
            for (int i = 0; i < Pieces; i++)
            {
                Vector3[] a = At(i), b = At(i + 1);
                Worn(pen, of, 0.10f);
                for (int k = 0; k < 4; k++) { int n = (k + 1) % 4; pen.Quad(a[k], b[k], b[n], a[n]); }
                if (i == 0) pen.Quad(a[0], a[1], a[2], a[3]);
                if (i == Pieces - 1) pen.Quad(b[3], b[2], b[1], b[0]);
            }
        }

        /// <summary>The sky, the ship, the banners and the storm.</summary>
        static void Land_(Transform root, string set)
        {
            if (set != Sol) return;
            Sky(root, (0f, 0x2A0E07), (0.5f, 0x8A3A1C), (0.53f, 0x74301A), (0.60f, 0x4C1D12), (0.72f, 0x2A0F0C), (1f, 0x0E0403));
            Glow(root, new Color(1f, 0.34f, 0.12f), 46f, 0.42f);
            Tempest.Begin(root, Poles, DrawImperial);
        }
    }

    /// <summary>Everything on that plain that moves: the light of the ship, the banners, the dust, and the lightning in it.</summary>
    public class Tempest : MonoBehaviour
    {
        readonly Transform[] banners = new Transform[4];
        readonly Streak[] burns = new Streak[3], veils = new Streak[5];
        readonly Vector3[] low = new Vector3[Folds + 1], high = new Vector3[Folds + 1], bolt = new Vector3[Bends + 1], fork = new Vector3[Bends + 1];
        const int Folds = 24, Bends = 9;
        Streak halo, beacon, stroke, branch;
        Light heart, engine, lamp, sheet;
        NightmareSets.Mood mood;
        AudioSource gale, thunder;
        float time, next = 3.5f, struck = 9f;

        public static Tempest Begin(Transform root, Vector3[] poles, System.Action<Pen> banner)
        {
            var t = new GameObject("The storm").AddComponent<Tempest>();
            t.transform.SetParent(root, false);
            t.mood = NightmareSets.Of(NightmareSets.Sol);
            var ship = Part(t.transform, "Cygnus Terra Imperius", NightmareSets.DrawCygnus);
            ship.localPosition = NightmareSets.CygnusAt;
            for (int i = 0; i < poles.Length; i++)
            {
                t.banners[i] = Part(t.transform, "Banner", banner);
                t.banners[i].localPosition = poles[i] + new Vector3(0f, 0f, 0.22f);
            }
            bool few = PhoneGraphics.Sparing;
            Motes.Begin(root, new Color(0.46f, 0.19f, 0.085f), few ? 260 : 900, "Dust on the wind").Drift(few ? 260 : 900, new Bounds(new Vector3(0f, 7f, 14f), new Vector3(90f, 14f, 80f)), 0.15f, new Vector3(11f, 0f, -1.6f));
            for (int i = 0; i < 3; i++) t.burns[i] = Streak.Begin(t.transform, NightmareSets.Engines[i].cold ? NightmareSets.CygnusCold : NightmareSets.CygnusFire, Streak.Kind.Ball, "Engine");
            for (int i = 0; i < t.veils.Length; i++) t.veils[i] = Streak.Begin(t.transform, i % 2 == 0 ? new Color(0.74f, 0.26f, 0.10f) : new Color(0.52f, 0.17f, 0.08f), Streak.Kind.Haze, "Veil", Folds);
            t.halo = Streak.Begin(t.transform, NightmareSets.CygnusFire, Streak.Kind.Ball, "Her heart");
            t.beacon = Streak.Begin(t.transform, new Color(1f, 0.10f, 0.08f), Streak.Kind.Ball, "Beacon");
            t.stroke = Streak.Begin(t.transform, new Color(1f, 0.74f, 0.62f), Streak.Kind.Stripe, "Lightning", Bends);
            t.branch = Streak.Begin(t.transform, new Color(1f, 0.60f, 0.48f), Streak.Kind.Stripe, "Lightning", Bends);

            t.heart = VillainMenu.Lamp("Her heart", LightType.Point, NightmareSets.CygnusFire, false, t.transform);
            t.heart.transform.localPosition = NightmareSets.CygnusHeart + new Vector3(4f, -8f, 14f);
            t.heart.range = 75f;
            t.engine = VillainMenu.Lamp("Her engines", LightType.Point, NightmareSets.CygnusFire, false, t.transform);
            t.engine.transform.localPosition = NightmareSets.Engines[0].at + new Vector3(12f, -8f, 6f);
            t.engine.range = 80f;
            // The red light he has himself stood in
            t.lamp = VillainMenu.Lamp("Over him", LightType.Spot, new Color(1f, 0.26f, 0.18f), !few, t.transform);
            t.lamp.spotAngle = 42f; t.lamp.innerSpotAngle = 22f;
            VillainMenu.Rim(t.lamp, new Vector3(-1.5f, 15f, 5.5f), new Vector3(0f, 1f, 0f), 260f);
            t.sheet = VillainMenu.Lamp("Sheet lightning", LightType.Directional, new Color(1f, 0.70f, 0.58f), false, t.transform);
            t.sheet.transform.localRotation = Quaternion.Euler(38f, 150f, 0f);
            t.sheet.intensity = 0f;

            t.gale = Source(t, true); t.gale.clip = Sounds.Gale();
            t.thunder = Source(t, false); t.thunder.clip = Sounds.Thunder();
            return t;
        }

        static AudioSource Source(Tempest t, bool loop)
        {
            var s = t.gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.volume = 0f;
            return s;
        }

        static Transform Part(Transform under, string name, System.Action<Pen> draw)
        {
            var o = new GameObject(name).transform;
            o.SetParent(under, false);
            var pen = new Pen().Seed(name.Length * 57);
            draw(pen);
            Shown.Under(o, pen, name, false);
            return o;
        }

        static float Loud => GameSettings.Master * GameSettings.Effects;

        /// <summary>Lightning somewhere behind the ship, now.</summary>
        public void Strike()
        {
            struck = 0f;
            next = Random.Range(6f, 12f);
            var foot = new Vector3(Random.Range(-90f, 90f), 0f, Random.Range(-150f, -115f));
            var top = foot + new Vector3(Random.Range(-28f, 28f), 105f, 0f);
            for (int i = 0; i <= Bends; i++)
            {
                float u = i / (float)Bends, wild = Mathf.Sin(u * Mathf.PI) * 9f;
                bolt[i] = Vector3.Lerp(top, foot, u) + new Vector3(Random.Range(-wild, wild), Random.Range(-2f, 2f), 0f);
            }
            var from = bolt[3];
            var side = new Vector3(Random.value < 0.5f ? -34f : 34f, -44f, 0f);
            for (int i = 0; i <= Bends; i++) fork[i] = from + side * (i / (float)Bends) + new Vector3(Random.Range(-3f, 3f), Random.Range(-2f, 2f), 0f) * Mathf.Min(i, 2);
            thunder.volume = 0.75f * Loud;
            thunder.Stop();
            thunder.PlayDelayed(0.18f);
        }

        void OnEnable()
        {
            if (gale == null) return;
            gale.Play();
        }

        void OnDisable() { if (gale != null) gale.Stop(); }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f), calm = GameSettings.ReducedMotion ? 0.3f : 1f;
            time += dt;
            struck += dt;
            if ((next -= dt) <= 0f) Strike();
            if (!gale.isPlaying) gale.Play();
            gale.volume = 0.34f * Loud;

            // Twice, the second time not as bright
            float flash = calm * (struck < 0.10f ? 1f : struck < 0.17f ? 0.15f : struck < 0.26f ? 0.65f : Mathf.Clamp01(1f - (struck - 0.26f) / 0.35f) * 0.4f);
            stroke.Along(bolt, 2.6f, struck < 0.30f ? 2.4f * flash : 0f);
            branch.Along(fork, 1.4f, struck < 0.22f ? 1.5f * flash : 0f);
            sheet.intensity = 1.5f * flash;
            RenderSettings.ambientSkyColor = mood.sky * (1f + 1.6f * flash);
            RenderSettings.ambientEquatorColor = mood.middle * (1f + 1.2f * flash);

            float breath = 1f + 0.22f * Mathf.Sin(time * 2.1f);
            halo.Around(NightmareSets.CygnusHeart + new Vector3(0f, 0f, 3f), 78f, 0.62f * breath);
            heart.intensity = 330f * breath;
            engine.intensity = 360f * (1f + 0.10f * Mathf.Sin(time * 13f) * calm);
            for (int i = 0; i < 3; i++) burns[i].Around(NightmareSets.Engines[i].at + new Vector3(2f, 0f, 0f), 34f, 0.8f + 0.08f * Mathf.Sin(time * 17f + i * 2f) * calm);
            beacon.Around(NightmareSets.CygnusAt + new Vector3(58f, 67.4f, 0f), 15f, Mathf.Sin(time * 4f) > 0f ? 1.1f : 0.08f);

            for (int i = 0; i < banners.Length; i++) banners[i].localRotation = Quaternion.Euler(-7f + (4f * Mathf.Sin(time * 1.7f + i * 1.3f) + 2f * Mathf.Sin(time * 4.1f + i)) * calm, 0f, 1.6f * Mathf.Sin(time * 1.1f + i * 2f) * calm);

            // Sheets of dust that go by, one behind the other
            for (int k = 0; k < veils.Length; k++)
            {
                float z = -26f - k * 21f, tall = 15f + 6f * k;
                for (int i = 0; i <= Folds; i++)
                {
                    float u = i / (float)Folds, x = (u - 0.5f) * 300f, w = x - time * (7f + k * 1.5f) * calm;
                    low[i] = new Vector3(x, -2f, z);
                    high[i] = new Vector3(x, tall * (0.62f + 0.30f * Mathf.Sin(w * 0.043f + k * 1.9f) + 0.20f * Mathf.Sin(w * 0.11f + k)), z);
                }
                veils[k].Edges(low, high, 0.13f + 0.03f * Mathf.Sin(time * 0.5f + k));
            }
        }
    }
}
