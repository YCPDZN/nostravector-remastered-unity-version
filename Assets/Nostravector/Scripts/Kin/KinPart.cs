using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Everything that can be put on a species. Each draws itself, in the measure of the body where it sits: 1 is half as thick as the body is there.</summary>
    public class KinPart
    {
        public enum Kind { Mouth, Eye, Ear, Arm, Leg, Wing, Horn, Detail }
        public static readonly string[] Kinds = { "Mouths", "Eyes", "Ears", "Arms", "Legs", "Wings", "Horns", "Details" };

        public string id, name, about, eats;
        public Kind kind;
        public Action<Site> draw;
        public bool Limb => kind is Kind.Arm or Kind.Leg;
        /// <summary>It looks the same way up wherever it sits, like a face. The rest follows the body.</summary>
        public bool Face => kind is Kind.Mouth or Kind.Eye or Kind.Ear;

        /// <summary>Where one of them is being drawn. x is outwards to the side, y up, or ahead along the body, and z away from the skin.</summary>
        public class Site
        {
            public Flesh f;
            public Vector3 at, x, y, z;
            public float k;
            /// <summary>1 on the right, -1 on the left, 0 in the middle.</summary>
            public int side, bone;
            public Color skin, mark, trim, pale;
            /// <summary>Simpler, for phones and crowds.</summary>
            public bool plain;
            /// <summary>A joint of its own, by its name and what it hangs on.</summary>
            public Func<string, int, Vector3, int> joint;
            public Vector3 P(float a, float b, float c) => at + (x * a + y * b + z * c) * k;
            Vector3 D(float a, float b, float c) => (x * a + y * b + z * c).normalized;
            public int Joint(string name, float a, float b, float c, int on = -1) => joint(name, on < 0 ? bone : on, P(a, b, c));

            /// <summary>An egg, as wide, high and deep as it says.</summary>
            public void Ball(float a, float b, float c, float wide, float high, float deep, Color colour, int on = -1, int sides = 12, int rows = 7) => Ball(a, b, c, wide, high, deep, (_, _) => colour, on, sides, rows);
            public void Ball(float a, float b, float c, float wide, float high, float deep, Flesh.Coat coat, int on = -1, int sides = 12, int rows = 7)
            {
                if (plain) { sides = Mathf.Max(5, sides * 2 / 3); rows = Mathf.Max(4, rows * 2 / 3); }
                var rings = new Flesh.Ring[rows];
                var mid = P(a, b, c);
                for (int i = 0; i < rows; i++) { float t = Mathf.PI * (i + 0.35f) / (rows - 0.3f), s = Mathf.Max(Mathf.Sin(t), 0.05f); rings[i] = new Flesh.Ring(mid - z * (Mathf.Cos(t) * deep * k), s * wide * k, s * high * k, on < 0 ? bone : on); }
                f.Loft(rings, sides, coat, x);
            }
            public void Tube(Color colour, float from, float to, int on, params Vector3[] way)
            {
                var pts = new Vector3[way.Length];
                for (int i = 0; i < way.Length; i++) pts[i] = P(way[i].x, way[i].y, way[i].z);
                f.Tube(on < 0 ? bone : on, colour, from * k, to * k, plain ? 5 : 8, pts);
            }
            /// <summary>A leaf from its foot to its tip, flat along the given way.</summary>
            public void Leaf(Vector3 foot, Vector3 tip, float wide, float thick, Vector3 across, Color front, Color back, float round = 0.5f, int on = -1, int second = -1) =>
                f.Leaf(on < 0 ? bone : on, P(foot.x, foot.y, foot.z), P(tip.x, tip.y, tip.z), wide * k, Mathf.Max(thick * k, 0.003f), D(across.x, across.y, across.z), front, back, round, second);
        }

        static readonly Color Ivory = new Color(0.86f, 0.80f, 0.66f), Dark = new Color(0.03f, 0.025f, 0.03f), Gum = new Color(0.36f, 0.09f, 0.10f), Eyeball = new Color(0.80f, 0.80f, 0.76f), Tongue = new Color(0.62f, 0.20f, 0.22f);
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Color Mix(Color a, Color b, float t) => Color.Lerp(a, b, t);

        public static readonly KinPart[] All =
        {
            // ------------------------------------------------------------ mouths
            new KinPart { id = "grin", name = "Grin", kind = Kind.Mouth, eats = "anything at all", about = "Wide, friendly and full of teeth.", draw = s =>
            {
                int jaw = s.Joint("Jaw", 0f, 0.02f, -0.25f);
                s.Ball(0f, 0.20f, 0.02f, 0.66f, 0.24f, 0.44f, s.skin); s.Ball(0f, 0f, 0.0f, 0.58f, 0.16f, 0.42f, Gum);
                s.Ball(0f, -0.17f, 0.0f, 0.58f, 0.18f, 0.42f, s.pale, jaw); s.Ball(0f, -0.06f, 0.06f, 0.30f, 0.06f, 0.32f, Tongue, jaw, 8, 5);
                for (int i = -3; i <= 3; i++) { float a = i * 0.30f; s.Ball(Mathf.Sin(a) * 0.52f, 0.06f, Mathf.Cos(a) * 0.36f, 0.065f, 0.075f, 0.05f, Ivory, -1, 6, 4); s.Ball(Mathf.Sin(a) * 0.48f, -0.07f, Mathf.Cos(a) * 0.34f, 0.055f, 0.06f, 0.05f, Ivory, jaw, 6, 4); }
                foreach (int e in new[] { -1, 1 }) s.Ball(e * 0.15f, 0.36f, 0.30f, 0.05f, 0.04f, 0.06f, Dark, -1, 6, 4);
            } },
            new KinPart { id = "muzzle", name = "Muzzle", kind = Kind.Mouth, eats = "meat, mostly", about = "A long nose with a wet end. Good for smelling trouble.", draw = s =>
            {
                int jaw = s.Joint("Jaw", 0f, -0.12f, -0.1f);
                var over = new List<Flesh.Ring>(); var under = new List<Flesh.Ring>();
                for (int i = 0; i <= 5; i++) { float t = i / 5f, w = Mathf.Lerp(0.62f, 0.34f, t); over.Add(new Flesh.Ring(s.P(0f, 0.12f - 0.03f * t, -0.3f + 1.35f * t), w * s.k, w * 0.62f * s.k, s.bone)); under.Add(new Flesh.Ring(s.P(0f, -0.22f + 0.04f * t, -0.2f + 1.15f * t), w * 0.86f * s.k, w * 0.30f * s.k, jaw)); }
                s.f.Loft(over, s.plain ? 8 : 12, (_, n) => Mix(s.skin, s.pale, Mathf.InverseLerp(0f, -0.6f, n.y)), s.x); s.f.Loft(under, s.plain ? 7 : 10, (_, _) => s.pale, s.x);
                s.Ball(0f, 0.22f, 1.02f, 0.19f, 0.14f, 0.13f, Dark, -1, 9, 6);
                foreach (int e in new[] { -1, 1 }) { s.Tube(Ivory, 0.05f, 0.008f, -1, V(e * 0.24f, -0.10f, 0.86f), V(e * 0.25f, -0.32f, 0.88f)); s.Tube(Ivory, 0.045f, 0.008f, jaw, V(e * 0.18f, -0.16f, 0.80f), V(e * 0.18f, 0.02f, 0.82f)); }
            } },
            new KinPart { id = "beak", name = "Beak", kind = Kind.Mouth, eats = "seeds, fruit and whatever is shiny", about = "Two halves of horn that shut with a click.", draw = s =>
            {
                int jaw = s.Joint("Jaw", 0f, -0.08f, 0f);
                var horn = Mix(s.trim, Ivory, 0.15f);
                var top = new List<Flesh.Ring>(); var low = new List<Flesh.Ring>();
                for (int i = 0; i <= 6; i++) { float t = i / 6f, w = 0.44f * Mathf.Pow(1f - t, 0.65f) + 0.02f; top.Add(new Flesh.Ring(s.P(0f, 0.12f + 0.10f * Mathf.Sin(t * 2.4f) - 0.42f * t * t * t, -0.2f + 1.25f * t), w * s.k, w * 0.72f * s.k, s.bone)); if (i < 6) low.Add(new Flesh.Ring(s.P(0f, -0.14f + 0.02f * t, -0.2f + 0.98f * t), w * 0.80f * s.k, w * 0.36f * s.k, jaw)); }
                s.f.Loft(top, s.plain ? 7 : 10, (_, _) => horn, s.x); s.f.Loft(low, s.plain ? 7 : 10, (_, _) => Mix(horn, Dark, 0.25f), s.x);
                foreach (int e in new[] { -1, 1 }) s.Ball(e * 0.24f, 0.32f, 0.16f, 0.04f, 0.03f, 0.08f, Dark, -1, 6, 4);
            } },
            new KinPart { id = "maw", name = "Maw", kind = Kind.Mouth, eats = "meat, and is not shy about it", about = "All fangs. It can smile, but nobody believes it.", draw = s =>
            {
                int jaw = s.Joint("Jaw", 0f, 0f, -0.35f);
                s.Ball(0f, 0.28f, 0f, 0.76f, 0.30f, 0.62f, s.skin); s.Ball(0f, 0.02f, 0f, 0.68f, 0.24f, 0.56f, Gum); s.Ball(0f, -0.26f, 0.02f, 0.72f, 0.24f, 0.64f, s.skin, jaw);
                for (int i = -4; i <= 4; i++) { float a = i * 0.27f, l = i % 2 == 0 ? 0.30f : 0.18f; s.Tube(Ivory, 0.06f, 0.006f, -1, V(Mathf.Sin(a) * 0.66f, 0.12f, Mathf.Cos(a) * 0.54f), V(Mathf.Sin(a) * 0.68f, 0.12f - l, Mathf.Cos(a) * 0.60f)); s.Tube(Ivory, 0.055f, 0.006f, jaw, V(Mathf.Sin(a + 0.13f) * 0.64f, -0.12f, Mathf.Cos(a + 0.13f) * 0.56f), V(Mathf.Sin(a + 0.13f) * 0.66f, -0.12f + l, Mathf.Cos(a + 0.13f) * 0.60f)); }
            } },
            new KinPart { id = "trunk", name = "Trunk", kind = Kind.Mouth, eats = "leaves, by the armful", about = "A nose that is also a hand, with a small mouth under it.", draw = s =>
            {
                int a = s.Joint("Trunk", 0f, 0.05f, 0.1f), b = s.Joint("Trunk2", 0f, -0.55f, 0.75f, a), jaw = s.Joint("Jaw", 0f, -0.25f, 0f);
                var rings = new List<Flesh.Ring>();
                for (int i = 0; i <= 9; i++) { float t = i / 9f, w = Mathf.Lerp(0.40f, 0.14f, Mathf.Sqrt(t)); rings.Add(new Flesh.Ring(s.P(0f, 0.08f - 1.5f * t * t + 0.35f * Mathf.Pow(t, 5f), -0.1f + 1.05f * Mathf.Sin(t * 1.75f)), w * s.k, w * s.k, a, b, Mathf.Clamp01(t * 2f - 0.5f))); }
                int n = 0; s.f.Loft(rings, s.plain ? 7 : 11, (p, _) => n++ / (s.plain ? 7 : 11) % 2 == 0 ? s.skin : Mix(s.skin, s.mark, 0.35f), s.x);
                s.Ball(0f, -0.34f, 0.02f, 0.34f, 0.14f, 0.30f, s.pale, jaw);
            } },
            new KinPart { id = "pincers", name = "Mandibles", kind = Kind.Mouth, eats = "wood, bone and the odd table", about = "They close from the sides. Conversation takes some getting used to.", draw = s =>
            {
                s.Ball(0f, 0f, 0f, 0.38f, 0.30f, 0.26f, Gum);
                foreach (int e in new[] { -1, 1 })
                {
                    int j = s.Joint(e < 0 ? "MandibleL" : "MandibleR", e * 0.42f, 0f, 0f);
                    var horn = Mix(s.trim, Dark, 0.25f);
                    s.Tube(horn, 0.17f, 0.02f, j, V(e * 0.42f, 0f, -0.05f), V(e * 0.62f, -0.02f, 0.45f), V(e * 0.45f, -0.05f, 0.85f), V(e * 0.10f, -0.07f, 1.0f));
                    s.Tube(horn, 0.07f, 0.01f, j, V(e * 0.52f, -0.03f, 0.62f), V(e * 0.28f, -0.03f, 0.66f));
                }
            } },
            // ------------------------------------------------------------ eyes
            new KinPart { id = "eye", name = "Round eye", kind = Kind.Eye, about = "Sees well by day, and looks honest.", draw = s => Look(s, 0f, 0f, 0f, 1f, 0) },
            new KinPart { id = "cat", name = "Slit eye", kind = Kind.Eye, about = "Made for the night.", draw = s => Look(s, 0f, 0f, 0f, 1f, 1) },
            new KinPart { id = "sleepy", name = "Sleepy eye", kind = Kind.Eye, about = "It has seen everything, and was not impressed.", draw = s => { Look(s, 0f, 0f, 0f, 1f, 0); s.Ball(0f, 0.11f, 0.03f, 0.36f, 0.24f, 0.32f, Mix(s.skin, s.mark, 0.3f)); } },
            new KinPart { id = "stalk", name = "Stalk eye", kind = Kind.Eye, about = "Looks round corners without leaving the house.", draw = s =>
            {
                int j = s.Joint("Stalk", 0f, 0f, 0f);
                s.Tube(s.skin, 0.17f, 0.11f, j, V(0f, 0f, -0.1f), V(0.06f, 0.45f, 0.30f), V(0.12f, 0.95f, 0.42f)); int was = s.bone; s.bone = j; Look(s, 0.13f, 1.08f, 0.44f, 0.9f, 0); s.bone = was;
            } },
            new KinPart { id = "many", name = "Cluster", kind = Kind.Eye, about = "Four small ones in place of a big one.", draw = s => { Look(s, -0.17f, 0.15f, 0f, 0.60f, 2); Look(s, 0.20f, 0.17f, -0.02f, 0.50f, 2); Look(s, -0.13f, -0.20f, 0f, 0.44f, 2); Look(s, 0.18f, -0.14f, 0f, 0.38f, 2); } },
            // ------------------------------------------------------------ ears
            new KinPart { id = "leaf", name = "Leaf ear", kind = Kind.Ear, about = "Turns towards whoever speaks.", draw = s => { int j = s.Joint("Ear", 0f, 0f, 0f); s.Leaf(V(0f, 0f, -0.05f), V(0.25f, 0.85f, 0.45f), 0.34f, 0.05f, V(0.4f, -0.2f, -0.6f), s.skin, Mix(s.trim, s.skin, 0.3f), 0.5f, j); } },
            new KinPart { id = "round", name = "Round ear", kind = Kind.Ear, about = "Soft, and good at hearing its own name.", draw = s => { int j = s.Joint("Ear", 0f, 0f, 0f); s.Ball(0.05f, 0.28f, 0.12f, 0.40f, 0.42f, 0.10f, s.skin, j); s.Ball(0.05f, 0.28f, 0.17f, 0.27f, 0.29f, 0.08f, Mix(s.trim, s.skin, 0.35f), j); } },
            new KinPart { id = "long", name = "Long ear", kind = Kind.Ear, about = "Hangs down, and flies up when it runs.", draw = s => { int j = s.Joint("Ear", 0f, 0f, 0f); s.Leaf(V(0f, 0.05f, -0.05f), V(0.35f, -1.15f, 0.55f), 0.30f, 0.06f, V(0.2f, 0.1f, -1f), s.skin, Mix(s.trim, s.skin, 0.4f), 0.25f, j); } },
            new KinPart { id = "feeler", name = "Feeler", kind = Kind.Ear, about = "Feels the air. Nobody knows what for.", draw = s => { int j = s.Joint("Ear", 0f, 0f, 0f); s.Tube(Mix(s.skin, s.mark, 0.5f), 0.06f, 0.03f, j, V(0f, 0f, -0.05f), V(0.12f, 0.55f, 0.35f), V(0.30f, 1.05f, 0.75f), V(0.42f, 1.25f, 1.15f)); s.Ball(0.43f, 1.27f, 1.20f, 0.12f, 0.12f, 0.12f, s.trim, j, 8, 6); } },
            new KinPart { id = "frill", name = "Frill", kind = Kind.Ear, about = "Opens when it is cross, or in love.", draw = s => { int j = s.Joint("Ear", 0f, 0f, 0f); for (int i = 0; i < 4; i++) { float a = -0.9f + i * 0.6f; s.Leaf(V(0f, 0f, -0.05f), V(0.15f, Mathf.Sin(a) * 0.95f, 0.35f + Mathf.Cos(a) * 0.55f), 0.24f, 0.03f, V(0.1f, Mathf.Cos(a), -Mathf.Sin(a)), s.trim, Mix(s.trim, s.mark, 0.4f), 0.35f, j); } } },
            // ------------------------------------------------------------ arms: the hand at the end of them
            new KinPart { id = "hand", name = "Hand", kind = Kind.Arm, about = "Four fingers. Can hold any tool there is.", draw = s =>
            {
                s.Ball(0f, 0f, 0.22f, 0.30f, 0.16f, 0.34f, s.skin);
                for (int i = 0; i < 3; i++) { float a = (i - 1) * 0.42f; s.Tube(Mix(s.skin, s.trim, 0.25f), 0.10f, 0.06f, -1, V(a * 0.5f, 0f, 0.42f), V(a * 0.85f, 0.04f, 0.76f), V(a * 0.95f, -0.10f, 1.04f)); }
                s.Tube(Mix(s.skin, s.trim, 0.25f), 0.10f, 0.06f, -1, V(-0.22f, -0.04f, 0.16f), V(-0.46f, -0.14f, 0.36f), V(-0.42f, -0.22f, 0.60f));
            } },
            new KinPart { id = "claw", name = "Pincer", kind = Kind.Arm, about = "Opens bottles, doors and arguments.", draw = s =>
            {
                var horn = Mix(s.trim, s.skin, 0.2f);
                s.Ball(0f, 0f, 0.35f, 0.40f, 0.24f, 0.44f, horn);
                s.Tube(horn, 0.22f, 0.03f, -1, V(0.16f, 0f, 0.55f), V(0.34f, 0f, 0.95f), V(0.10f, 0f, 1.40f)); s.Tube(horn, 0.16f, 0.03f, -1, V(-0.20f, 0f, 0.55f), V(-0.32f, 0f, 0.90f), V(-0.04f, 0f, 1.32f));
            } },
            new KinPart { id = "talon", name = "Talon", kind = Kind.Arm, about = "Three long hooks. Careful with balloons.", draw = s =>
            {
                s.Ball(0f, 0f, 0.18f, 0.28f, 0.18f, 0.30f, s.skin);
                for (int i = -1; i <= 1; i++) { s.Tube(s.skin, 0.10f, 0.07f, -1, V(i * 0.18f, 0f, 0.34f), V(i * 0.34f, 0.05f, 0.66f)); s.Tube(Dark, 0.075f, 0.008f, -1, V(i * 0.34f, 0.05f, 0.64f), V(i * 0.40f, 0f, 0.92f), V(i * 0.38f, -0.18f, 1.10f)); }
            } },
            new KinPart { id = "mitten", name = "Mitten", kind = Kind.Arm, about = "Soft paws with round tips. Best hugs in the galaxy.", draw = s =>
            {
                s.Ball(0f, 0f, 0.30f, 0.36f, 0.26f, 0.44f, s.skin); s.Ball(0f, -0.20f, 0.34f, 0.20f, 0.08f, 0.22f, s.trim, -1, 8, 5);
                for (int i = -1; i <= 1; i++) s.Ball(i * 0.22f, 0.02f, 0.68f, 0.13f, 0.13f, 0.15f, Mix(s.skin, s.trim, 0.2f), -1, 8, 5);
            } },
            new KinPart { id = "sucker", name = "Tentacle", kind = Kind.Arm, about = "No bones, no elbows, no secrets.", draw = s =>
            {
                s.Tube(s.skin, 0.20f, 0.03f, -1, V(0f, 0f, 0f), V(0.05f, 0.02f, 0.5f), V(0.22f, 0.02f, 0.95f), V(0.48f, 0.02f, 1.20f), V(0.62f, 0.02f, 1.05f));
                for (int i = 0; i < 5; i++) { float t = i / 5f; s.Ball(0.02f + 0.30f * t * t, -0.17f + 0.10f * t, 0.12f + 0.95f * t, 0.09f - 0.05f * t, 0.05f, 0.09f - 0.05f * t, s.trim, -1, 7, 4); }
            } },
            // ------------------------------------------------------------ legs: the foot at the end of them. z is ahead there, y up
            new KinPart { id = "paw", name = "Paw", kind = Kind.Leg, about = "Quiet, and good on snow.", draw = s =>
            {
                s.Ball(0f, 0.16f, 0.16f, 0.34f, 0.20f, 0.44f, s.skin);
                for (int i = -1; i <= 1; i++) { s.Ball(i * 0.20f, 0.12f, 0.52f, 0.13f, 0.12f, 0.16f, Mix(s.skin, s.trim, 0.25f), -1, 8, 5); s.Tube(Dark, 0.04f, 0.006f, -1, V(i * 0.21f, 0.12f, 0.64f), V(i * 0.22f, 0.05f, 0.76f)); }
            } },
            new KinPart { id = "hoof", name = "Hoof", kind = Kind.Leg, about = "For long roads.", draw = s =>
            {
                var horn = Mix(s.trim, Dark, 0.55f);
                foreach (int e in new[] { -1, 1 }) s.f.Loft(new[] { new Flesh.Ring(s.P(e * 0.13f, 0.44f, 0.04f), 0.14f * s.k, 0.17f * s.k, s.bone), new Flesh.Ring(s.P(e * 0.15f, 0.20f, 0.10f), 0.17f * s.k, 0.24f * s.k, s.bone), new Flesh.Ring(s.P(e * 0.17f, 0.01f, 0.14f), 0.19f * s.k, 0.28f * s.k, s.bone) }, 9, (_, _) => horn);
            } },
            new KinPart { id = "bird", name = "Bird foot", kind = Kind.Leg, about = "Three toes ahead and one behind.", draw = s =>
            {
                var horn = Mix(s.trim, s.skin, 0.15f);
                foreach (var (x, z) in new[] { (-0.40f, 0.72f), (0f, 0.88f), (0.40f, 0.72f), (0f, -0.42f) }) { s.Tube(horn, 0.11f, 0.075f, -1, V(0f, 0.20f, 0f), V(x * 0.6f, 0.13f, z * 0.55f), V(x, 0.08f, z)); s.Tube(Dark, 0.06f, 0.006f, -1, V(x, 0.08f, z * 0.98f), V(x * 1.12f, 0.02f, z * 1.24f)); }
            } },
            new KinPart { id = "stump", name = "Stump", kind = Kind.Leg, about = "Heavy. The floor will remember it.", draw = s =>
            {
                s.f.Loft(new[] { new Flesh.Ring(s.P(0f, 0.52f, 0f), 0.30f * s.k, 0.30f * s.k, s.bone), new Flesh.Ring(s.P(0f, 0.20f, 0.03f), 0.38f * s.k, 0.40f * s.k, s.bone), new Flesh.Ring(s.P(0f, 0.01f, 0.05f), 0.44f * s.k, 0.48f * s.k, s.bone) }, s.plain ? 8 : 12, (_, _) => s.skin);
                for (int i = -1; i <= 1; i++) s.Ball(i * 0.24f, 0.09f, 0.46f - 0.06f * Mathf.Abs(i), 0.11f, 0.10f, 0.08f, Ivory, -1, 7, 4);
            } },
            new KinPart { id = "web", name = "Webbed foot", kind = Kind.Leg, about = "Slaps on the way to the water, and flies through it.", draw = s =>
            {
                s.Ball(0f, 0.13f, 0.04f, 0.17f, 0.15f, 0.18f, s.skin);
                foreach (float x in new[] { -0.46f, 0f, 0.46f }) s.Tube(Mix(s.trim, s.mark, 0.2f), 0.08f, 0.045f, -1, V(0f, 0.12f, 0.06f), V(x, 0.06f, 0.90f - 0.10f * Mathf.Abs(x)));
                s.f.Loft(new[] { new Flesh.Ring(s.P(0f, 0.10f, 0.05f), 0.10f * s.k, 0.035f * s.k, s.bone), new Flesh.Ring(s.P(0f, 0.07f, 0.45f), 0.27f * s.k, 0.03f * s.k, s.bone), new Flesh.Ring(s.P(0f, 0.05f, 0.78f), 0.43f * s.k, 0.025f * s.k, s.bone) }, 8, (_, _) => s.trim);
            } },
            // ------------------------------------------------------------ wings: y ahead, z out
            new KinPart { id = "feather", name = "Feathered wing", kind = Kind.Wing, about = "Row upon row of feathers.", draw = s =>
            {
                int a = s.Joint("Flap", 0f, 0f, 0f), b = s.Joint("Flap2", 0f, 0.15f, 1.35f, a);
                s.Tube(s.skin, 0.16f, 0.10f, a, V(0f, 0f, -0.1f), V(0f, 0.22f, 0.7f), V(0f, 0.15f, 1.35f)); s.Tube(s.skin, 0.10f, 0.04f, b, V(0f, 0.15f, 1.35f), V(0f, 0.02f, 2.1f), V(0f, -0.30f, 2.7f));
                for (int i = 0; i < 9; i++) { float t = i / 8f, o = 0.25f + 2.35f * t; bool far = o > 1.35f; s.Leaf(V(0f, 0.12f - 0.30f * t * t, o), V(0f, -1.15f - 0.25f * Mathf.Sin(t * 3f), o + 0.15f + 0.75f * t * t), 0.21f, 0.02f, V(0f, 0.1f, 1f), i % 2 == 0 ? s.trim : Mix(s.trim, s.mark, 0.35f), Mix(s.trim, s.skin, 0.4f), 0.2f, far ? b : a); }
            } },
            new KinPart { id = "skin", name = "Leather wing", kind = Kind.Wing, about = "Skin between long fingers.", draw = s =>
            {
                int a = s.Joint("Flap", 0f, 0f, 0f), b = s.Joint("Flap2", 0f, 0.45f, 1.2f, a);
                s.Tube(s.skin, 0.14f, 0.09f, a, V(0f, 0f, -0.1f), V(0f, 0.45f, 1.2f));
                var tips = new[] { V(0f, 0.15f, 3.0f), V(0f, -0.75f, 2.65f), V(0f, -1.25f, 1.9f) }; var knuckle = V(0f, 0.45f, 1.2f);
                foreach (var t in tips) s.Tube(s.skin, 0.075f, 0.02f, b, knuckle, Vector3.Lerp(knuckle, t, 0.5f) + V(0f, 0.10f, 0.05f), t);
                void Sail(Vector3 from, Vector3 p, Vector3 q, int on) { s.f.Loft(new[] { new Flesh.Ring(s.P(from.x, from.y, from.z), 0.04f * s.k, 0.012f * s.k, on), Between(from, p, q, 0.5f, on), Between(from, p, q, 0.97f, on) }, 6, (_, _) => s.trim, (s.P(q.x, q.y, q.z) - s.P(p.x, p.y, p.z)).normalized); }
                Flesh.Ring Between(Vector3 from, Vector3 p, Vector3 q, float t, int on) { var m = Vector3.Lerp(from, (p + q) * 0.5f, t * 0.94f); return new Flesh.Ring(s.P(m.x, m.y, m.z), (q - p).magnitude * 0.5f * t * s.k, 0.012f * s.k, on); }
                Sail(knuckle, tips[0], tips[1], b); Sail(knuckle, tips[1], tips[2], b); Sail(knuckle, tips[2], V(0f, -0.9f, 0.1f), a); s.Tube(Dark, 0.05f, 0.006f, b, knuckle, V(0f, 0.72f, 1.32f));
            } },
            new KinPart { id = "glass", name = "Glass wing", kind = Kind.Wing, about = "Thin as a window. Hums.", draw = s =>
            {
                int a = s.Joint("Flap", 0f, 0f, 0f), b = s.Joint("Flap2", 0f, 0f, 1.2f, a);
                var pale = Mix(s.trim, Color.white, 0.25f);
                s.Leaf(V(0f, 0.10f, 0f), V(0f, 0.55f, 2.5f), 0.46f, 0.012f, V(0f, 1f, -0.15f), pale, Mix(pale, s.mark, 0.25f), 0.3f, a, b); s.Leaf(V(0f, -0.15f, 0f), V(0f, -0.75f, 1.9f), 0.40f, 0.012f, V(0f, 1f, 0.2f), pale, Mix(pale, s.mark, 0.25f), 0.3f, a, b);
                s.Tube(s.mark, 0.04f, 0.01f, a, V(0f, 0.10f, 0f), V(0f, 0.62f, 1.4f)); 
            } },
            // ------------------------------------------------------------ horns
            new KinPart { id = "horn", name = "Horn", kind = Kind.Horn, about = "Straight, with a point to it.", draw = s => s.Tube(Ivory, 0.17f, 0.012f, -1, V(0f, 0f, -0.1f), V(0f, 0.04f, 0.5f), V(0f, 0.16f, 1.1f)) },
            new KinPart { id = "ram", name = "Curled horn", kind = Kind.Horn, about = "Takes years to grow, and it knows.", draw = s => s.Tube(Mix(Ivory, s.trim, 0.3f), 0.26f, 0.04f, -1, V(0f, 0f, -0.1f), V(0.25f, 0.25f, 0.40f), V(0.58f, 0.05f, 0.66f), V(0.78f, -0.42f, 0.56f), V(0.80f, -0.60f, 0.16f), V(0.92f, -0.36f, -0.08f)) },
            new KinPart { id = "antler", name = "Antler", kind = Kind.Horn, about = "A tree of bone. Do not hang your coat on it.", draw = s =>
            {
                var bone = Mix(Ivory, s.mark, 0.25f);
                s.Tube(bone, 0.09f, 0.03f, -1, V(0f, 0f, -0.1f), V(0.35f, 0f, 0.5f), V(0.62f, 0.15f, 1.0f), V(0.60f, 0.45f, 1.5f)); s.Tube(bone, 0.06f, 0.015f, -1, V(0.20f, 0f, 0.28f), V(0.22f, 0.40f, 0.50f), V(0.16f, 0.62f, 0.78f));
                s.Tube(bone, 0.06f, 0.015f, -1, V(0.48f, 0.08f, 0.75f), V(0.90f, 0.20f, 0.98f), V(1.05f, 0.30f, 1.32f)); s.Tube(bone, 0.05f, 0.015f, -1, V(0.60f, 0.20f, 1.08f), V(0.38f, 0.10f, 1.36f), V(0.36f, 0.06f, 1.62f));
            } },
            new KinPart { id = "tusk", name = "Tusk", kind = Kind.Horn, about = "Comes in pairs, and first into every room.", draw = s => s.Tube(Ivory, 0.13f, 0.012f, -1, V(0f, 0f, -0.1f), V(0.06f, -0.12f, 0.45f), V(0.10f, 0f, 0.90f), V(0.08f, 0.32f, 1.20f)) },
            new KinPart { id = "spike", name = "Spike", kind = Kind.Horn, about = "Short and to the point. Best in rows.", draw = s => s.Tube(Mix(s.trim, Dark, 0.2f), 0.20f, 0.012f, -1, V(0f, 0f, -0.1f), V(0f, -0.10f, 0.32f), V(0f, -0.34f, 0.66f)) },
            // ------------------------------------------------------------ details
            new KinPart { id = "plate", name = "Back plate", kind = Kind.Detail, about = "Keeps the sun off, or lets it in.", draw = s => s.Leaf(V(0f, 0f, -0.15f), V(0f, -0.22f, 0.95f), 0.46f, 0.06f, V(0f, 1f, 0.1f), s.trim, Mix(s.trim, s.mark, 0.3f), 0.45f) },
            new KinPart { id = "fin", name = "Fin", kind = Kind.Detail, about = "For water, wind and style.", draw = s => { for (int i = 0; i < 4; i++) { float t = i / 3f; s.Leaf(V(0f, 0.45f - 0.8f * t, -0.12f), V(0f, 0.10f - 1.0f * t, 0.95f - 0.45f * t), 0.22f, 0.025f, V(0f, 1f, 0.3f), i % 2 == 0 ? s.trim : Mix(s.trim, s.mark, 0.3f), s.trim, 0.35f); } } },
            new KinPart { id = "tuft", name = "Tuft", kind = Kind.Detail, about = "Hair, in the one place it needed some.", draw = s => { for (int i = 0; i < 11; i++) { float a = i * 2.4f, r = 0.07f * Mathf.Sqrt(i); s.Tube(i % 3 == 0 ? Mix(s.trim, s.mark, 0.35f) : s.trim, 0.075f, 0.008f, -1, V(Mathf.Cos(a) * r, Mathf.Sin(a) * r, -0.05f), V(Mathf.Cos(a) * r * 2.2f, Mathf.Sin(a) * r * 2.2f - 0.08f, 0.42f), V(Mathf.Cos(a) * r * 3f, Mathf.Sin(a) * r * 3f - 0.38f, 0.70f)); } } },
            new KinPart { id = "shell", name = "Shell", kind = Kind.Detail, about = "Home is where the shell is.", draw = s =>
            {
                s.Ball(0f, 0f, -0.05f, 0.98f, 1.15f, 0.62f, (p, n) => { float d = Vector3.Dot(p - s.at, s.y) / s.k, e = Vector3.Dot(p - s.at, s.x) / s.k; return Mathf.Abs(Mathf.Repeat(d * 2.4f + (Mathf.Repeat(e * 1.2f + 10f, 2f) < 1f ? 0.5f : 0f), 1f) - 0.5f) > 0.38f ? Mix(s.trim, s.mark, 0.6f) : s.trim; }, -1, 18, 10);
            } },
            new KinPart { id = "club", name = "Tail club", kind = Kind.Detail, about = "Made for the end of a tail. Knocks politely, once.", draw = s => { s.Ball(0f, 0f, 0.22f, 0.70f, 0.60f, 0.52f, Mix(s.trim, s.mark, 0.25f)); for (int i = 0; i < 6; i++) { float a = i * 1.047f; s.Tube(Ivory, 0.12f, 0.01f, -1, V(Mathf.Cos(a) * 0.55f, Mathf.Sin(a) * 0.48f, 0.26f), V(Mathf.Cos(a) * 1.02f, Mathf.Sin(a) * 0.92f, 0.36f)); } } },
            new KinPart { id = "wart", name = "Bump", kind = Kind.Detail, about = "Nobody is perfect. This is how it shows.", draw = s => s.Ball(0f, 0f, 0f, 0.20f, 0.20f, 0.16f, Mix(s.skin, s.trim, 0.55f), -1, 8, 5) }
        };

        /// <summary>One eye: 0 for a round pupil, 1 for a slit, 2 for all black.</summary>
        static void Look(Site s, float x, float y, float z, float big, int pupil)
        {
            int j = s.Joint("Eye", x, y, z);
            s.Ball(x, y, z, 0.32f * big, 0.32f * big, 0.30f * big, pupil == 2 ? Dark : Eyeball, j, 14, 8);
            if (pupil == 2) { s.Ball(x + 0.08f * big, y + 0.12f * big, z + 0.24f * big, 0.05f * big, 0.05f * big, 0.03f * big, Eyeball, j, 6, 4); return; }
            s.Ball(x, y, z + 0.16f * big, 0.205f * big, 0.205f * big, 0.155f * big, Mix(s.trim, s.mark, 0.15f), j, 12, 7);
            s.Ball(x, y, z + 0.235f * big, (pupil == 1 ? 0.045f : 0.115f) * big, (pupil == 1 ? 0.16f : 0.115f) * big, 0.092f * big, Dark, j, 10, 6);
            s.Ball(x + 0.07f * big, y + 0.08f * big, z + 0.305f * big, 0.035f * big, 0.035f * big, 0.02f * big, Eyeball, j, 6, 4);
        }

        static readonly Dictionary<string, KinPart> known = new Dictionary<string, KinPart>();
        public static KinPart Get(string id)
        {
            if (known.Count == 0) foreach (var p in All) known[p.id] = p;
            return id != null && known.TryGetValue(id, out var one) ? one : null;
        }
    }
}
