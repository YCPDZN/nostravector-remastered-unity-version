using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The edge of the ice at night, where Thomas Hawthorne has James Brown taken out of the Southern Ocean and makes his Pontifex Maximus of
    /// him. The slab stands on the ice at -z, under the machine; the sea begins at z 2.4. The words and the voices are from the browser game.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Sea = "sea";
        /// <summary>Where the ice ends, how high the water stands, and how high the slab is.</summary>
        public const float Brink = 2.4f, Water = -0.6f, SlabTop = 1.08f;

        static readonly Mood Drowned = new Mood
        {
            sky = new Color(0.075f, 0.105f, 0.155f), middle = new Color(0.055f, 0.080f, 0.120f), ground = new Color(0.030f, 0.042f, 0.062f),
            key = new Color(0.62f, 0.78f, 1f), rim = new Color(0.55f, 0.82f, 1f), other = new Color(1f, 0.22f, 0.17f), power = 0.55f, rims = 26f
        };

        static Mood MoodOfSea(string set) => set == Sea ? Drowned : null;

        static bool DrawSea(Pen pen, string set)
        {
            if (set != Sea) return false;
            Color ice = Items.Hex(0x9FB6C8), wall = Items.Hex(0x5F8CA8), steel = Items.Hex(0x3A3E46), dark = Items.Hex(0x15171A);
            // The shelf: worn smooth where they work, and rougher further in
            float High(float x, float z)
            {
                float far = Mathf.SmoothStep(0f, 1f, (new Vector2(x, z + 2f).magnitude - 9f) / 30f);
                return far * (0.9f * Mathf.Sin(x * 0.11f + 0.4f) * Mathf.Cos(z * 0.13f) + 0.4f * Mathf.Sin(x * 0.27f - z * 0.21f));
            }
            float Edge(float x) => Mathf.Abs(x) < 7f ? Brink : Brink + 1.7f * Mathf.Sin(x * 0.35f) + 0.8f * Mathf.Sin(x * 0.91f);
            const float Step = 2.6f;
            for (int i = -46; i < 46; i++)
            {
                float x = i * Step, u = x + Step;
                for (int k = 0; k < 30; k++)
                {
                    float z1 = k == 0 ? Edge(x) : Brink - 2.4f - (k - 1) * Step, w1 = k == 0 ? Edge(u) : z1, z0 = Brink - 2.4f - k * Step;
                    Worn(pen, ice, 0.09f).Quad(new Vector3(x, High(x, z0), z0), new Vector3(x, High(x, z1), z1), new Vector3(u, High(u, w1), w1), new Vector3(u, High(u, z0), z0));
                }
                float a = Edge(x), b = Edge(u);
                Worn(pen, wall, 0.2f).Quad(new Vector3(u, -5f, b - 0.3f), new Vector3(u, High(u, b), b), new Vector3(x, High(x, a), a), new Vector3(x, -5f, a - 0.3f));
            }
            // Ridges further in, against the sky
            for (int i = 0; i < 34; i++)
            {
                float x = pen.Next(-115f, 115f), z = pen.Next(-74f, -34f), r = pen.Next(4f, 13f);
                Worn(pen, Items.Hex(0x44586B), 0.2f).Boulder(new Vector3(x, r * 0.1f, z), new Vector3(r * 2.6f, r * 1.3f, r * 1.8f), 0.3f);
            }
            // The slab, and what holds the machine over it
            pen.Paint(steel).Box(0f, SlabTop - 0.125f, -2f, 1.5f, 0.25f, 2.8f).Paint(dark).Box(0f, SlabTop - 0.30f, -2f, 1.2f, 0.12f, 2.4f);
            foreach (float s in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -0.9f, -3.1f }) pen.Paint(dark).Box(s * 0.6f, 0.47f, z, 0.12f, 0.95f, 0.12f);
                pen.Paint(dark).Box(s * 1.42f, 2.2f, -2.9f, 0.2f, 4.4f, 0.2f).Box(s * 1.42f, 0.08f, -2.9f, 0.7f, 0.16f, 0.7f);
                pen.Paint(steel).Tube(new Vector3(s * 1.42f, 3.5f, -2.9f), new Vector3(s * 0.7f, 4.25f, -2.4f), 0.05f, 0.05f, 6);
                pen.Shine(new Color(1f, 0.14f, 0.12f)).Box(s * 1.42f, 2.6f, -2.79f, 0.05f, 0.5f, 0.02f);
            }
            pen.Paint(dark).Box(0f, 4.35f, -2.9f, 3.1f, 0.28f, 0.34f).Box(0f, 4.35f, -2.3f, 1.5f, 0.24f, 1.1f);
            pen.Shine(new Color(0.86f, 0.94f, 1f)).Box(0f, 4.215f, -2.1f, 0.62f, 0.02f, 0.42f);
            // The crane's post, halfway between the water and the slab
            pen.Paint(dark).Box(Revival.Post.x, Revival.Top * 0.5f, Revival.Post.z, 0.32f, Revival.Top, 0.32f).Box(Revival.Post.x, 0.12f, Revival.Post.z - 0.2f, 1.2f, 0.25f, 1.2f);
            for (int i = 0; i < 6; i++) pen.Paint(i % 2 == 0 ? Items.Hex(0xB98A1C) : dark).Box(Revival.Post.x, 0.6f + i * 0.2f, Revival.Post.z, 0.34f, 0.2f, 0.34f);
            // What the machine runs on
            foreach (var (x, z, turn) in new[] { (-3.9f, -5.9f, 12f), (3.7f, -6.2f, -9f), (4.9f, -3.4f, -24f) })
            {
                pen.Within(new Vector3(x, 0f, z), turn);
                pen.Paint(dark).Box(0f, 0.55f, 0f, 1.3f, 1.1f, 0.8f, 0.96f).Paint(steel).Box(0f, 1.13f, 0f, 1.36f, 0.08f, 0.86f);
                pen.Shine(new Color(1f, 0.18f, 0.14f)).Box(-0.35f, 0.75f, 0.405f, 0.22f, 0.05f, 0.02f).Box(0.05f, 0.75f, 0.405f, 0.22f, 0.05f, 0.02f);
                pen.At(Vector3.zero);
            }
            foreach (var (a, b) in new[] { (new Vector3(-3.6f, 0.04f, -5.4f), new Vector3(-1.5f, 0.04f, -3.1f)), (new Vector3(3.5f, 0.04f, -5.8f), new Vector3(1.5f, 0.04f, -3.1f)) }) pen.Paint(dark).Tube(a, b, 0.045f, 0.045f, 6);
            foreach (float x in new[] { -6.4f, 6.4f }) pen.Paint(dark).Tube(new Vector3(x, -0.1f, -7.4f), new Vector3(x, 7.6f, -7.4f), 0.10f, 0.08f, 8).Tube(new Vector3(x - 1.2f, 7.2f, -7.3f), new Vector3(x + 1.2f, 7.2f, -7.3f), 0.05f, 0.05f, 6);
            return true;
        }

        static void Surface(Transform root, string set)
        {
            if (set != Sea) return;
            Sky(root, (0f, 0x04070B), (0.5f, 0x101C28), (0.53f, 0x0D1722), (0.62f, 0x070D15), (1f, 0x020408));
            Revival.Begin(root, DrawImperial);
        }
    }

    /// <summary>
    /// Everything there that moves: the sea, the crane that brings him in, the machine that opens him, and the heart it puts into him. The
    /// file says what happens next with "cue". Until he stands up again he is the James of Chapter I, and the plates go on over his parka.
    /// </summary>
    public class Revival : MonoBehaviour
    {
        /// <summary>The crane: where it stands, how high, how far its boom reaches, and which way that points over the water and over the slab.</summary>
        public static readonly Vector3 Post = new Vector3(3.2f, 0f, 1.985f);
        public const float Top = 4.6f;
        const float Reach = 5.134f, Out = -38.6f, In = -141.4f;
        /// <summary>His feet, when he lies on it.</summary>
        static readonly Vector3 Feet = new Vector3(0f, NightmareSets.SlabTop, -1.08f), Chest = new Vector3(0f, 1.42f, -2.4f);
        static readonly Color Crimson = new Color(1f, 0.13f, 0.16f), Cold = new Color(0.72f, 0.90f, 1f);
        const int Bends = 7;

        /// <summary>For the director: how hard the picture shakes, a flash and its colour, and a frame in which there is nothing to be seen.</summary>
        [System.NonSerialized] public float shake, flash;
        [System.NonSerialized] public Color hue = Color.red;
        public bool Dark => gone > 0f;
        /// <summary>Heartbeats a second. There are none until he has a heart again.</summary>
        public float Rate => cue switch { "wake" or "thrash" or "rebuild" => 2.6f, "silence" => 1.25f, "rise" or "stands" => 1.4f, _ => 0f };

        string cue = "float";
        float since, time, lowered, gone, nextBolt, nextClank, hot, u;
        int plates;
        bool Works => cue is "open" or "shock" or "wake" or "thrash" or "rebuild";
        bool Screams => cue is "wake" or "thrash" or "rebuild";

        Transform boom, litter, cable, ship, heart, straps;
        readonly Transform[] slings = new Transform[4], rods = new Transform[3], drills = new Transform[3];
        readonly List<Transform> armour = new List<Transform>(), rime = new List<Transform>();
        readonly Dictionary<string, (Vector3 at, float yaw)> hands = new Dictionary<string, (Vector3, float)>();
        Mesh sea;
        Vector3[] flat, waves;
        Streak glow;
        readonly Streak[] beams = new Streak[2], bolts = new Streak[2];
        readonly Vector3[][] paths = { new Vector3[Bends + 1], new Vector3[Bends + 1] };
        Light search, over, strobe, inner;
        Motes sparks, steam;
        AudioSource wind, tide, drill, blows;
        AudioClip zap, clank, sear, thud;
        PrologueActor james;
        NightmareSets.Mood mood;

        static float Ease(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
        static float Loud => GameSettings.Master * GameSettings.Effects;
        static float Calm => GameSettings.ReducedMotion ? 0.25f : 1f;

        public static Revival Begin(Transform root, System.Action<Pen> banner)
        {
            var r = new GameObject("The edge of the ice").AddComponent<Revival>();
            r.transform.SetParent(root, false);
            r.Draw(banner);
            return r;
        }

        Transform Part(string name, System.Action<Pen> draw, Transform under = null, bool shadows = false)
        {
            var o = new GameObject(name).transform;
            o.SetParent(under != null ? under : transform, false);
            var pen = new Pen().Seed(name.Length * 77);
            draw(pen);
            Shown.Under(o, pen, name, shadows);
            return o;
        }

        AudioSource Source(AudioClip clip, bool loop, float pitch = 1f)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false; s.loop = loop; s.volume = 0f; s.clip = clip; s.pitch = pitch;
            return s;
        }

        void Draw(System.Action<Pen> banner)
        {
            mood = NightmareSets.Of(NightmareSets.Sea);
            bool few = PhoneGraphics.Sparing;
            Color steel = Items.Hex(0x4A4F59), dark = Items.Hex(0x15171A), orange = Items.Hex(0xC8501A);
            var water = Part("The Southern Ocean", pen =>
            {
                float step = few ? 6.5f : 4.2f;
                int wide = Mathf.CeilToInt(130f / step), deep = Mathf.CeilToInt(150f / step);
                for (int i = -wide; i < wide; i++)
                    for (int k = 0; k < deep; k++)
                    {
                        float x = i * step, z = k * step - 1.5f;
                        for (int half = 0; half < 2; half++)
                        {
                            pen.Paint(Pen.Shade(Items.Hex(0x0B2230), pen.Next(0.75f, 1.35f)));
                            var a = new Vector3(x, 0f, z); var c = new Vector3(x + step, 0f, z + step);
                            if (half == 0) pen.Triangle(a, new Vector3(x, 0f, z + step), c); else pen.Triangle(a, c, new Vector3(x + step, 0f, z));
                        }
                    }
            });
            sea = water.GetComponentInChildren<MeshFilter>().sharedMesh;
            sea.MarkDynamic();
            flat = sea.vertices;
            waves = (Vector3[])flat.Clone();
            sea.bounds = new Bounds(new Vector3(0f, 0f, 75f), new Vector3(400f, 20f, 400f));
            Part("Floes", pen =>
            {
                for (int i = 0; i < (few ? 26 : 54); i++)
                {
                    float x = pen.Next(-46f, 46f), z = pen.Next(5f, 64f), s = pen.Next(0.8f, 3.6f);
                    if (Mathf.Abs(x) < 4.5f && z < 13f) continue;
                    pen.Paint(Pen.Shade(Items.Hex(0x9DB8CA), pen.Next(0.8f, 1.1f))).Boulder(new Vector3(x, NightmareSets.Water + 0.05f, z), new Vector3(s * 2f, 0.55f, s * pen.Next(1.2f, 2.2f)), 0.16f);
                }
            });

            boom = Part("Boom", pen =>
            {
                pen.Paint(steel).Box(0f, 0f, Reach * 0.5f, 0.22f, 0.26f, Reach + 0.3f).Paint(dark).Tube(new Vector3(0f, -0.9f, 0.1f), new Vector3(0f, -0.1f, 1.5f), 0.06f, 0.06f, 6);
                pen.Tube(new Vector3(-0.08f, -0.12f, Reach), new Vector3(0.08f, -0.12f, Reach), 0.16f, 0.16f, 12);
                pen.Shine(new Color(1f, 0.55f, 0.15f)).Box(0f, 0.2f, Reach, 0.08f, 0.08f, 0.08f);
            });
            boom.localPosition = new Vector3(Post.x, Top, Post.z);
            litter = Part("Litter", pen =>
            {
                pen.Paint(dark).Box(0f, 0f, 0f, 0.75f, 0.06f, 2.15f).Paint(orange);
                foreach (float s in new[] { -1f, 1f }) pen.Box(s * 0.38f, 0.06f, 0f, 0.05f, 0.16f, 2.2f).Box(0f, 0.06f, s * 1.1f, 0.8f, 0.16f, 0.05f);
            });
            Transform Rope(string name, float r) => Part(name, pen => pen.Paint(dark).Tube(Vector3.zero, Vector3.forward, r, r, 5));
            cable = Rope("Cable", 0.018f);
            for (int i = 0; i < 4; i++) slings[i] = Rope("Sling", 0.012f);

            for (int i = 0; i < 3; i++)
            {
                rods[i] = Part("Arm of the machine", pen => pen.Paint(steel).Tube(Vector3.zero, Vector3.forward, 0.042f, 0.055f, 8));
                drills[i] = Part("Drill", pen =>
                {
                    pen.Paint(dark).Tube(new Vector3(0f, 0f, 0.20f), new Vector3(0f, 0f, 0.46f), 0.085f, 0.07f, 8).Paint(steel).Tube(Vector3.zero, new Vector3(0f, 0f, 0.22f), 0.004f, 0.05f, 6);
                    for (int k = 0; k < 3; k++) pen.Paint(dark).Box(0.055f * Mathf.Cos(k * 2.1f), 0.055f * Mathf.Sin(k * 2.1f), 0.28f, 0.025f, 0.025f, 0.24f);
                });
            }
            heart = Part("A better one", pen =>
            {
                pen.Paint(dark).Tube(new Vector3(0f, 0f, -0.05f), new Vector3(0f, 0f, 0.05f), 0.085f, 0.085f, 12);
                pen.Shine(Crimson).Tube(new Vector3(0f, 0f, -0.056f), new Vector3(0f, 0f, 0.056f), 0.058f, 0.058f, 12);
                for (int k = 0; k < 4; k++) { float a = k * Mathf.PI * 0.5f; pen.Paint(steel).Box(0.095f * Mathf.Cos(a), 0.095f * Mathf.Sin(a), 0f, 0.03f, 0.03f, 0.13f); }
            });
            straps = Part("Straps", pen => { foreach (float z in new[] { -1.40f, -1.95f, -2.62f }) pen.Paint(Items.Hex(0x0A0A0B)).Box(0f, 1.405f, z, 0.62f, 0.022f, 0.085f).Block(new Vector3(-0.74f, 1.08f, z - 0.042f), new Vector3(-0.70f, 1.08f, z - 0.042f), new Vector3(-0.70f, 1.08f, z + 0.042f), new Vector3(-0.74f, 1.08f, z + 0.042f), new Vector3(-0.33f, 1.416f, z - 0.042f), new Vector3(-0.30f, 1.394f, z - 0.042f), new Vector3(-0.30f, 1.394f, z + 0.042f), new Vector3(-0.33f, 1.416f, z + 0.042f)).Block(new Vector3(0.70f, 1.08f, z - 0.042f), new Vector3(0.74f, 1.08f, z - 0.042f), new Vector3(0.74f, 1.08f, z + 0.042f), new Vector3(0.70f, 1.08f, z + 0.042f), new Vector3(0.30f, 1.394f, z - 0.042f), new Vector3(0.33f, 1.416f, z - 0.042f), new Vector3(0.33f, 1.416f, z + 0.042f), new Vector3(0.30f, 1.394f, z + 0.042f)); });

            ship = Part("Cygnus Terra Imperius", pen => NightmareSets.DrawCygnus(pen));
            ship.localScale = Vector3.one * 0.22f;
            ship.localRotation = Quaternion.Euler(0f, 28f, 0f);
            foreach (float x in new[] { -6.4f, 6.4f })
            {
                var cloth = Part("Banner", banner);
                cloth.localPosition = new Vector3(x, 7.2f, -7.2f);
                cloth.localScale = Vector3.one * 0.62f;
            }

            glow = Streak.Begin(transform, Crimson, Streak.Kind.Ball, "The heart");
            for (int i = 0; i < 2; i++) { beams[i] = Streak.Begin(transform, Cold, Streak.Kind.Stripe, "Searchlight"); bolts[i] = Streak.Begin(transform, i == 0 ? Crimson : Cold, Streak.Kind.Stripe, "Current", Bends); }
            sparks = Motes.Begin(transform, new Color(1f, 0.62f, 0.28f), few ? 160 : 420, "Sparks");
            steam = Motes.Begin(transform, new Color(0.34f, 0.40f, 0.45f), 60, "Steam");
            Motes.Begin(transform, new Color(0.62f, 0.70f, 0.78f), few ? 260 : 800, "Snow").Drift(few ? 260 : 800, new Bounds(new Vector3(0f, 9f, 4f), new Vector3(60f, 20f, 56f)), 1.7f, new Vector3(2.6f, 0f, -0.8f));

            search = VillainMenu.Lamp("Searchlight", LightType.Spot, Cold, !few, transform);
            search.spotAngle = 26f; search.innerSpotAngle = 13f;
            over = VillainMenu.Lamp("Over the slab", LightType.Spot, new Color(0.90f, 0.96f, 1f), false, transform);
            over.spotAngle = 74f; over.innerSpotAngle = 34f;
            strobe = VillainMenu.Lamp("Alarm", LightType.Point, new Color(1f, 0.10f, 0.08f), false, transform);
            strobe.transform.localPosition = new Vector3(-1.7f, 3.4f, -3.7f); strobe.range = 16f;
            inner = VillainMenu.Lamp("In his chest", LightType.Point, Crimson, false, transform);
            inner.range = 6f;

            wind = Source(Sounds.Gale(), true); tide = Source(Sounds.Waves(), true); drill = Source(Sounds.Motor(), true, 2.6f); blows = Source(null, false);
            blows.volume = 1f;
            zap = Sounds.Zap(); clank = Sounds.Clash(); sear = Sounds.Sear(); thud = Sounds.Thud();
            LateUpdate();
        }

        void Sound(AudioClip clip, float volume, float pitch = 1f) { blows.pitch = pitch; blows.PlayOneShot(clip, volume * Loud); }

        /// <summary>What happens from here on: "float", "winch", "slab", "open", "shock", "wake", "thrash", "rebuild", "silence", "rise" and "stands".</summary>
        public void Cue(string what)
        {
            cue = what;
            since = 0f;
            switch (what)
            {
                case "open": Sound(thud, 1f); flash = 0.35f; hue = Crimson; break;
                case "wake": Sound(thud, 1f); Sound(zap, 0.8f); flash = 0.75f; hue = Crimson; shake = 0.8f; break;
                case "rebuild": Sound(sear, 0.5f); break;
                case "silence": gone = 0.7f; break;
                case "rise": Sound(thud, 1f, 0.7f); flash = 0.8f; hue = Color.white; shake = 0.5f; break;
            }
        }

        // ------------------------------------------------------------ the people

        /// <summary>Just before somebody is posed: what their arms do, and where they are.</summary>
        public void Ready(string id, PrologueActor a, float dt)
        {
            float t = time;
            if (id == "james")
            {
                if (james != a) Fit(a);
                bool sunk = cue is "float" or "winch";
                a.pace = -1f;
                a.supine = sunk ? 0f : 1f;
                a.hunch = a.sway = a.headPitch = 0f;
                a.headYaw = sunk ? 24f : 9f;
                a.leftArm = a.rightArm = (Vector3.zero, Vector3.zero, 0f);
                if (sunk) { a.leftArm = (new Vector3(-20f, 0f, -52f), new Vector3(-16f, 0f, 0f), 1f); a.rightArm = (new Vector3(-28f, 0f, 38f), new Vector3(-30f, 0f, 0f), 1f); return; }
                a.ground = Feet;
                a.yaw = 0f;
                // On his back with his arms where they were laid; and then he fights the straps
                Vector3 l = new Vector3(4f, 0f, -16f), r = new Vector3(4f, 0f, 16f), lf = new Vector3(-12f, 0f, 0f), rf = lf;
                float w = (cue == "rebuild" ? 0.75f : Screams ? 1f : 0f) * Mathf.Lerp(Calm, 1f, 0.4f);
                if (w > 0f)
                {
                    l += new Vector3(-22f + Mathf.Sin(t * 19f + 1f) * 24f, 0f, -Mathf.Abs(Mathf.Sin(t * 8f)) * 20f) * w;
                    r += new Vector3(-22f + Mathf.Sin(t * 21f) * 24f, 0f, Mathf.Abs(Mathf.Sin(t * 7.3f)) * 20f) * w;
                    lf.x -= (26f + 24f * Mathf.Sin(t * 16f)) * w; rf.x -= (26f + 24f * Mathf.Sin(t * 14f + 2f)) * w;
                    a.headYaw = Mathf.Sin(t * 11f) * 34f * w;
                    a.headPitch = -10f + Mathf.Sin(t * 6.1f) * 12f * w;
                }
                a.leftArm = (l, lf, 1f); a.rightArm = (r, rf, 1f);
            }
            else if (id == "risen" && cue == "rise")
            {
                u = Mathf.Clamp01((since - 0.3f) / 3.4f);
                float s = Ease(u);
                a.supine = 1f - s;
                a.pace = u < 1f ? -1f : 0f;
                a.ground = Vector3.Lerp(Feet, new Vector3(1.6f, 0f, -2f), s) + Vector3.up * (0.25f * Mathf.Sin(u * Mathf.PI));
                a.yaw = -100f * s;
                a.headPitch += 16f * (1f - s) + Mathf.Sin(t * 8f) * 5f * (1f - u);
                a.hunch += 16f * (1f - Ease((since - 3f) / 3f));
            }
            else if (id is "crox" or "malia")
            {
                bool left = id == "crox";
                Vector3 rest = left ? new Vector3(-1.55f, 0f, -4.5f) : new Vector3(1.75f, 0f, -4.3f), hold = left ? new Vector3(-1.10f, 0f, -1.85f) : new Vector3(1.10f, 0f, -2.15f);
                float home = left ? 32f : -34f;
                if (!hands.TryGetValue(id, out var was)) was = (rest, home);
                var goal = Screams ? hold : rest;
                // Around the corner of the slab, not through it
                if (Screams && was.at.z < -3.6f) goal = new Vector3(left ? -1.25f : 1.25f, 0f, -3.4f);
                var at = Vector3.MoveTowards(was.at, goal, dt * 3.4f);
                float far = (goal - at).magnitude, yaw = Mathf.MoveTowardsAngle(was.yaw, Screams ? left ? 90f : -90f : home, dt * 320f);
                hands[id] = (at, yaw);
                a.ground = at; a.yaw = yaw;
                a.pace = far > 0.02f ? 3.4f : 0f;
                float on = Screams ? Mathf.Clamp01(1.4f - (hold - at).magnitude) : 0f;
                a.hunch += 24f * on;
                a.headPitch += 12f * on;
                a.leftArm = (new Vector3(-58f + 5f * Mathf.Sin(t * 12f), 0f, 6f), new Vector3(-14f, 0f, 0f), on);
                a.rightArm = (new Vector3(-58f + 5f * Mathf.Sin(t * 11f + 1f), 0f, -6f), new Vector3(-14f, 0f, 0f), on);
            }
            else if (id == "hawthorne" && (cue is "winch" or "open" or "shock" or "rebuild"))
            {
                // He points, and it is done
                float k = Ease(since / 0.7f);
                a.rightArm = (new Vector3(-76f + 3f * Mathf.Sin(t * 2f), 0f, 8f), new Vector3(-8f, 0f, 0f), k);
            }
            else if (id == "hawthorne") a.rightArm.much = Mathf.MoveTowards(a.rightArm.much, 0f, dt * 2f);
        }

        /// <summary>And just after it: face down in the water and on the litter, or thrown about by what goes through him.</summary>
        public void Settle(string id, PrologueActor a)
        {
            if (id != "james") return;
            float t = time;
            if (cue is "float" or "winch")
            {
                Swing(out _, out var low, out float sway);
                float roll = cue == "float" ? Mathf.Sin(t * 0.9f) * 7f : Mathf.Sin(t * 0.7f) * sway * 40f;
                var turn = Quaternion.AngleAxis(roll * 0.5f, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
                a.transform.SetPositionAndRotation(low + new Vector3(0f, 0.17f, 0f) - turn * Vector3.up * 0.93f, turn);
                return;
            }
            float w = cue == "rebuild" ? 0.7f : cue == "shock" ? 0.8f : Screams ? 1f : 0f;
            if (w <= 0f) return;
            w *= Mathf.Lerp(Calm, 1f, 0.3f);
            float arch = Mathf.Max(0f, Mathf.Sin(t * 17f) * Mathf.Sin(t * 5.3f)) * 0.09f * w;
            a.transform.SetPositionAndRotation(a.transform.position + Vector3.up * arch, Quaternion.Euler(Mathf.Sin(t * 9.1f) * 2.2f * w, 0f, Mathf.Sin(t * 13.7f) * 3.4f * w) * a.transform.rotation);
        }

        /// <summary>The first time that he is seen: the ice on him, and the plates that he will wear, on the bones they belong to.</summary>
        void Fit(PrologueActor a)
        {
            james = a;
            a.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            a.AtRest();
            Color plate = Items.Hex(0x23262D), edge = Items.Hex(0x6E7682), light = new Color(1f, 0.15f, 0.15f);
            Transform On(string bone, string name, System.Action<Pen> draw)
            {
                if (a.Bone(bone) == null) return null;
                var o = Part(name, draw);
                o.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                o.SetParent(a.Bone(bone), true);
                return o;
            }
            Vector3 P(string bone, Vector3 otherwise) => a.Bone(bone) != null ? a.Bone(bone).position : otherwise;
            Vector3 head = P("Head", new Vector3(0f, 1.6f, 0f)), chest = P("Chest", new Vector3(0f, 1.2f, 0f));
            float neck = head.y - 0.03f;
            void Ice(string bone, Vector3 at, float wide, int count)
            {
                var o = On(bone, "Rime", pen =>
                {
                    for (int i = 0; i < count; i++)
                    {
                        var way = new Vector3(pen.Next(-0.6f, 0.6f), pen.Next(-0.5f, 0.6f), pen.Next(0.5f, 1f)).normalized;
                        pen.Paint(Pen.Shade(Items.Hex(0xBFD6E6), pen.Next(0.85f, 1.1f))).Crystal(at + new Vector3(pen.Next(-wide, wide), pen.Next(-wide, wide), 0f), way, pen.Next(0.010f, 0.022f), pen.Next(0.025f, 0.06f));
                    }
                });
                if (o != null) rime.Add(o);
            }
            Ice("Chest", new Vector3(0f, neck - 0.30f, 0.145f), 0.13f, 22);
            Ice("Head", head + new Vector3(0f, 0.17f, 0.07f), 0.05f, 9);
            foreach (string s in new[] { "L", "R" })
            {
                Vector3 thigh = P("Thigh_" + s, new Vector3(s == "L" ? -0.1f : 0.1f, 0.9f, 0f)), shin = P("Shin_" + s, thigh + Vector3.down * 0.42f), arm = P("Arm_" + s, new Vector3(s == "L" ? -0.2f : 0.2f, 1.45f, 0f)), fore = P("Forearm_" + s, arm + Vector3.down * 0.28f), hand = P("Hand_" + s, fore + Vector3.down * 0.25f);
                Ice("Thigh_" + s, Vector3.Lerp(thigh, shin, 0.5f) + new Vector3(0f, 0f, 0.09f), 0.05f, 8);
                // A plate around a limb, open at the back, with bolts in it
                void Limb(string bone, Vector3 from, Vector3 to, float r0, float r1) => armour.Add(On(bone, "Plate", pen =>
                {
                    Vector3 way = (to - from).normalized, f = Vector3.ProjectOnPlane(Vector3.forward, way).normalized, x = Vector3.Cross(way, f);
                    const int Sides = 6;
                    Vector3 R(int i, Vector3 at, float r) { float g = Mathf.Lerp(-118f, 118f, i / (float)Sides) * Mathf.Deg2Rad; return at + (f * Mathf.Cos(g) + x * Mathf.Sin(g)) * r; }
                    for (int i = 0; i < Sides; i++)
                    {
                        pen.Paint(Pen.Shade(plate, i % 2 == 0 ? 1f : 1.25f));
                        Vector3 p = R(i, from, r0), q = R(i, to, r1), r = R(i + 1, to, r1), o = R(i + 1, from, r0);
                        pen.Quad(p, q, r, o).Quad(o, r, q, p);
                    }
                    pen.Paint(edge);
                    foreach (int i in new[] { 1, 3, 5 }) foreach (float k in new[] { 0.14f, 0.86f }) { var at = Vector3.Lerp(R(i, from, r0), R(i, to, r1), k); pen.Box(at, Vector3.one * 0.026f); }
                    pen.Shine(light).Box(Vector3.Lerp(from, to, 0.5f) + f * (Mathf.Lerp(r0, r1, 0.5f) + 0.002f), new Vector3(0.014f, Mathf.Abs(from.y - to.y) * 0.5f, 0.012f));
                }));
                Limb("Thigh_" + s, Vector3.Lerp(thigh, shin, 0.16f), Vector3.Lerp(thigh, shin, 0.86f), 0.118f, 0.100f);
                Limb("Shin_" + s, Vector3.Lerp(shin, new Vector3(shin.x, 0.05f, shin.z), 0.08f), Vector3.Lerp(shin, new Vector3(shin.x, 0.05f, shin.z), 0.78f), 0.100f, 0.088f);
                Limb("Forearm_" + s, Vector3.Lerp(fore, hand, 0.10f), Vector3.Lerp(fore, hand, 0.88f), 0.082f, 0.068f);
                armour.Add(On("Arm_" + s, "Shoulder", pen =>
                {
                    float side = Mathf.Sign(arm.x);
                    pen.Paint(plate).Dome(arm + new Vector3(side * 0.035f, 0.005f, 0f), new Vector3(0.135f, 0.105f, 0.135f), 0f, 90f, 10, 3);
                    pen.Paint(edge).Box(arm + new Vector3(side * 0.05f, 0.105f, 0f), new Vector3(0.10f, 0.02f, 0.03f));
                }));
            }
            armour.Add(On("Chest", "Breastplate", pen =>
            {
                float y = neck - 0.25f;
                // Two halves around the place where the heart went in
                foreach (float s in new[] { -1f, 1f })
                {
                    pen.Paint(plate).Box(s * 0.125f, y, 0.150f, 0.145f, 0.30f, 0.055f, 0.9f).Box(s * 0.085f, y - 0.24f, 0.150f, 0.15f, 0.13f, 0.045f, 0.92f);
                    pen.Paint(edge).Box(s * 0.175f, y + 0.12f, 0.182f, 0.026f, 0.026f, 0.02f).Box(s * 0.175f, y - 0.12f, 0.182f, 0.026f, 0.026f, 0.02f).Box(s * 0.13f, y - 0.24f, 0.178f, 0.024f, 0.024f, 0.02f);
                }
            }));
            armour.RemoveAll(p => p == null);
            // The breastplate last
            foreach (var p in armour) p.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------ the crane, the machine and the sea

        /// <summary>Where the boom points, where the litter hangs, and how much it swings.</summary>
        void Swing(out float turn, out Vector3 low, out float sway)
        {
            float y = -0.48f, k = since;
            turn = Out; sway = 0f;
            if (cue == "float") y = -0.48f + Mathf.Sin(time * 1.3f) * 0.05f;
            else if (cue == "winch")
            {
                if (k < 0.8f) y = -0.48f;
                else if (k < 3.6f) { float v = Ease((k - 0.8f) / 2.8f); y = -0.48f + v * 2.05f; sway = (1f - v * 0.4f) * 0.1f; }
                else if (k < 5.6f) { float v = Ease((k - 3.6f) / 2f); turn = Mathf.Lerp(Out, In, v); y = 1.57f; sway = 0.07f * Mathf.Sin(v * Mathf.PI); }
                else { float v = Ease(k - 5.6f); turn = In; y = 1.57f - v * 0.44f; sway = 0.02f * (1f - v); }
            }
            else { turn = In; y = 1.13f; }
            float a = turn * Mathf.Deg2Rad;
            low = new Vector3(Post.x + Mathf.Sin(a) * Reach + Mathf.Cos(time * 1.5f) * sway * 0.6f, y, Post.z + Mathf.Cos(a) * Reach + Mathf.Sin(time * 1.9f) * sway);
        }

        static void Between(Transform rope, Vector3 a, Vector3 b)
        {
            rope.localPosition = a;
            rope.localRotation = Quaternion.LookRotation(b - a);
            rope.localScale = new Vector3(1f, 1f, (b - a).magnitude);
        }

        void OnEnable() { if (wind == null) return; wind.Play(); tide.Play(); drill.Play(); }
        void OnDisable() { if (wind == null) return; wind.Stop(); tide.Stop(); drill.Stop(); }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            time += dt; since += dt; gone -= dt;
            float t = time;
            bool quiet = cue == "silence";
            if (!wind.isPlaying) { wind.Play(); tide.Play(); drill.Play(); }
            wind.volume = Mathf.MoveTowards(wind.volume, (quiet ? 0f : 0.30f) * Loud, dt * 1.5f);
            tide.volume = Mathf.MoveTowards(tide.volume, (quiet ? 0f : cue is "float" or "winch" ? 0.5f : 0.22f) * Loud, dt * 1.5f);
            drill.volume = Mathf.MoveTowards(drill.volume, (cue is "open" or "rebuild" ? 0.30f : Works ? 0.12f : 0f) * Loud, dt * 1.2f);

            for (int i = 0; i < flat.Length; i++)
            {
                var p = flat[i];
                waves[i].y = NightmareSets.Water + Mathf.Sin(p.x * 0.18f + t * 1.1f) * 0.18f + Mathf.Sin(p.z * 0.23f - t * 0.9f) * 0.22f + Mathf.Sin((p.x + p.z) * 0.61f + t * 1.9f) * 0.06f;
            }
            sea.vertices = waves;
            sea.RecalculateNormals();

            Swing(out float turn, out var low, out float sway);
            bool hangs = cue is "float" or "winch";
            boom.localRotation = Quaternion.Euler(0f, turn, 0f);
            litter.gameObject.SetActive(hangs);
            litter.localPosition = low;
            litter.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 0.7f) * sway * 40f, sway * Mathf.Sin(t * 1.9f) * 30f);
            float at = turn * Mathf.Deg2Rad;
            var end = new Vector3(Post.x + Mathf.Sin(at) * Reach, Top - 0.2f, Post.z + Mathf.Cos(at) * Reach);
            var hook = hangs ? Vector3.Lerp(new Vector3(end.x, 0f, end.z), new Vector3(low.x, 0f, low.z), 0.8f) + new Vector3(0f, low.y + 1.05f, 0f) : new Vector3(end.x, 3.5f, end.z);
            Between(cable, end, hook);
            for (int i = 0; i < 4; i++) { slings[i].gameObject.SetActive(hangs); if (hangs) Between(slings[i], hook, litter.localPosition + litter.localRotation * new Vector3(i % 2 == 0 ? -0.38f : 0.38f, 0.10f, i < 2 ? -1.1f : 1.1f)); }
            // What runs off him on the way up
            if (cue == "winch" && since > 1f && since < 5f && Random.value < dt * 22f) steam.Burst(low + new Vector3(Random.Range(-0.3f, 0.3f), -0.1f, Random.Range(-0.9f, 0.9f)), 1, 0.3f, 0.8f, 0.018f, 0.1f);

            // The machine: down into him, and up again
            lowered = Mathf.MoveTowards(lowered, Works ? 1f : 0f, dt / 1.3f);
            float deep = Ease(lowered);
            for (int i = 0; i < 3; i++)
            {
                float s = i - 1;
                var root = new Vector3(s * 0.42f, 4.22f, i == 1 ? -2.55f : -2.15f);
                Vector3 park = new Vector3(s * 0.62f, 3.05f, i == 1 ? -2.6f : -2.1f), goal = i == 1 ? Chest + new Vector3(0f, 0.16f, 0f) : new Vector3(s * 0.30f, 1.50f, cue == "rebuild" ? -1.9f + 0.55f * Mathf.Sin(t * 1.7f + i) : -2.1f);
                var tip = Vector3.Lerp(park, goal, deep) + new Vector3(0f, (cue is "open" or "rebuild" ? 0.05f : 0.01f) * Mathf.Sin(t * (6f + i)), 0f);
                var back = (root - tip).normalized;
                drills[i].localPosition = tip;
                drills[i].localRotation = Quaternion.LookRotation(back) * Quaternion.Euler(0f, 0f, t * (Works ? 1700f : 40f));
                Between(rods[i], tip + back * 0.42f, root);
                if (deep > 0.95f && Works && Random.value < dt * (cue == "rebuild" ? 26f : cue == "open" ? 16f : 7f)) sparks.Burst(tip, 9, 3.4f, 0.55f, 0.016f, 0.04f);
            }
            // The middle one brings what he will have for a heart
            bool has = cue is "shock" or "wake" or "thrash" or "rebuild" or "silence" || cue == "open" && since > 4.6f;
            heart.gameObject.SetActive(cue == "open" && since > 1.2f || has);
            var in_ = james != null && !hangs ? james.Bone("Chest").position + james.transform.forward * 0.155f + james.transform.up * 0.06f : Chest;
            float sink = Ease((since - 2.2f) / 2.4f);
            heart.localPosition = has ? in_ : Vector3.Lerp(new Vector3(0f, 3.0f, -2.55f), in_, sink);
            heart.localRotation = james != null && has ? Quaternion.LookRotation(james.transform.forward) : Quaternion.LookRotation(Vector3.up);
            float beat = 0.75f + 0.25f * Mathf.Sin(t * (Screams ? 16f : quiet ? 7.85f : 9f));
            hot = Mathf.MoveTowards(hot, cue == "open" ? 0.35f + 0.65f * sink : has ? 1f : cue is "rise" or "stands" ? 0.4f : 0f, dt * 2f);
            var burns = cue is "rise" or "stands" ? new Vector3(0f, 1.45f, -2.4f) : heart.localPosition;
            glow.Around(burns + Vector3.up * 0.05f, 0.95f, heart.gameObject.activeSelf ? hot * beat * 0.9f : 0f);
            inner.transform.localPosition = burns + new Vector3(0f, 0.30f, 0.05f);
            inner.intensity = heart.gameObject.activeSelf ? hot * beat * 3.4f : 0f;
            straps.gameObject.SetActive(Screams || quiet);

            // Current through him
            bool struck = cue is "shock" or "wake";
            if (struck && (nextBolt -= dt) <= 0f)
            {
                nextBolt = Random.Range(0.06f, 0.20f);
                for (int i = 0; i < 2; i++)
                {
                    Vector3 a = drills[i * 2].localPosition, b = Chest + new Vector3(Random.Range(-0.2f, 0.2f), 0.02f, Random.Range(-0.3f, 0.7f));
                    for (int k = 0; k <= Bends; k++) paths[i][k] = Vector3.Lerp(a, b, k / (float)Bends) + (k > 0 && k < Bends ? Random.insideUnitSphere * 0.12f : Vector3.zero);
                }
                sparks.Burst(Chest, 8, 2.6f, 0.4f, 0.014f, 0.3f);
                if (Random.value < 0.4f) { Sound(zap, 0.55f, Random.Range(0.75f, 1.1f)); shake = Mathf.Max(shake, 0.35f); if (Calm > 0.5f) { flash = 0.22f; hue = Random.value < 0.5f ? Crimson : Cold; } }
            }
            for (int i = 0; i < 2; i++) bolts[i].Along(paths[i], 0.035f, struck && nextBolt < 0.12f ? 2.2f : 0f);
            foreach (var r in rime) if (r.gameObject.activeSelf && (Works && cue != "open" && since > 1.4f)) { r.gameObject.SetActive(false); steam.Burst(r.position, 22, 0.9f, 1.3f, 0.016f, 0.3f); }
            if (!hangs && !quiet && Random.value < dt * (Works ? 11f : 4f)) steam.Burst(Chest + new Vector3(Random.Range(-0.3f, 0.3f), 0.05f, Random.Range(-0.6f, 0.9f)), 1, 0.6f, 1.5f, 0.017f, 0.1f);

            // Plate after plate
            if (cue == "rebuild" && (nextClank -= dt) <= 0f && plates < armour.Count)
            {
                nextClank = 0.62f;
                var p = armour[plates++];
                p.gameObject.SetActive(true);
                Sound(clank, 0.8f, Random.Range(0.6f, 0.8f)); Sound(thud, 0.7f, 1.2f);
                sparks.Burst(p.GetComponentInChildren<MeshRenderer>().bounds.center, 26, 3.6f, 0.6f, 0.016f, 0.1f);
                shake = Mathf.Max(shake, 0.4f);
            }
            if (quiet) foreach (var p in armour) p.gameObject.SetActive(true);

            // Light that cannot be trusted
            if (Screams) { shake = Mathf.Max(shake, 0.30f); if (gone <= 0f && Calm > 0.5f && Random.value < dt * 1.4f) gone = Random.Range(0.04f, 0.09f); }
            VillainMenu.Rim(over, new Vector3(0f, 4.15f, -1.7f), new Vector3(0f, 1f, -2.2f), quiet || hangs && cue == "float" ? 0f : Random.value < (Screams ? 0.16f : 0.03f) * Calm ? 2f : 34f);
            strobe.intensity = Works && Mathf.Sin(t * 9f) > 0.4f ? 20f * Mathf.Lerp(Calm, 1f, 0.4f) : 0f;
            ship.localPosition = new Vector3(4f, 26f + Mathf.Sin(t * 0.6f) * 0.4f, -34f);
            var eye = new Vector3(2f, 24f, -14f);
            var spot = cue == "float" ? new Vector3(Mathf.Sin(t * 0.55f) * 5f * Mathf.Clamp01(1.3f - since * 0.3f), NightmareSets.Water, 6f) : cue == "winch" ? new Vector3(low.x, 0f, low.z) : new Vector3(0f, 0f, -1f);
            VillainMenu.Rim(search, eye, spot, quiet ? 0f : hangs ? 1500f : 420f);
            beams[0].Between(eye, spot, 3.4f, quiet ? 0f : hangs ? 0.16f : 0.05f);
            beams[1].Between(eye + new Vector3(-9f, 2f, -4f), new Vector3(-15f + 7f * Mathf.Sin(t * 0.31f), NightmareSets.Water, 26f + 8f * Mathf.Cos(t * 0.23f)), 3.0f, quiet ? 0f : 0.10f);
            float dim = quiet ? 0.35f : 1f;
            RenderSettings.ambientSkyColor = mood.sky * dim;
            RenderSettings.ambientEquatorColor = mood.middle * dim;
        }
    }
}
