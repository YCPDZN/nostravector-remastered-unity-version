using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Tyrotaronus's house on Tamez Prime, out on the rim, and what he says there. The house one walks into (SpaceTamez.cs) and the one in the films
    /// (Nightmare/NightmareTamez.cs) are drawn by the same hand. Its middle is the middle of the place and its door is at +z. The words and the
    /// recordings are those of the browser game. Nothing here touches the scene, so the ground can be asked from any thread.
    /// </summary>
    public static partial class Tamez
    {
        public const string System_ = "tamez", World = "tamez", Him = "tyrotaronus";
        public static readonly Vector3 Way = Turned(-43.0, -54.0);
        const float Radius = 6600f, Ground = 22f, Flat = 60f, Slope = 52f;
        /// <summary>Metres before the middle of it where a ship is set down.</summary>
        public const float Pad = 40f;

        static Vector3 Turned(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            return new Vector3((float)d.x, (float)d.y, (float)d.z).normalized;
        }

        /// <summary>So many metres before its door, which looks north.</summary>
        public static Vector3 At(float ahead)
        {
            var n = Vector3.ProjectOnPlane(Vector3.up, Way).normalized;
            return (Way + n * (ahead / Radius)).normalized;
        }
        public static float Level => Ground;

        public static float Raise(Vector3 p, float metres)
        {
            float d = (p - Way).sqrMagnitude, edge = (Flat + Slope) / Radius;
            if (d > edge * edge) return metres;
            float u = Mathf.Clamp01((Mathf.Sqrt(d) * Radius - Flat) / Slope);
            return Mathf.Lerp(Ground, metres, u * u * (3f - 2f * u));
        }
        /// <summary>He asks nothing of anyone: no town in sight of it.</summary>
        public static bool Covers(Vector3 p) => (p - Way).magnitude * Radius < 900f;

        // ------------------------------------------------------------ what he says

        static Erisconos.Line T(int n, string text) => new Erisconos.Line { who = Him, text = text, recording = "Tamez/Meet_" + n };
        public static readonly Erisconos.Line[] Meeting =
        {
            T(1, "Come in, wanderer. Mind the door. It was built for an Oilkoumene, and we are not a small people."),
            T(2, "Forgive the bed. Even a Vector must sleep, and I have slept a great deal since I was stranded in this galaxy."),
            T(3, "You have seen Zark on his throne. So have I, long ago, and from far closer than I would like."),
            T(4, "Your uplifted peoples are a beginning. Hak\u2019s fleets, your colonies, your puppets. It is still not enough."),
            T(5, "Zark does not fear armies. He has eaten armies. He fears only what he does not understand."),
            T(6, "There is one person who could help you. One who has stood before Zark and walked away from him."),
            T(7, "The trouble is, he is a fugitive. Every empire in this galaxy wants him in chains, and some of them want him dead."),
            T(8, "I will not say his name under any roof, not even my own. Names travel, wanderer, and Zark listens."),
            T(9, "Find him before they do. Bring him to me, and then, and only then, do we speak of Carax."),
            T(10, "Now go. And close the door behind you. The wind on Tamez gets into everything.")
        };
        /// <summary>Text only, as in the browser game.</summary>
        public static readonly Erisconos.Line Rest = new Erisconos.Line { who = Him, text = "Rest, wanderer. Your bed is made, over by the far wall. We will talk again in the morning.", recording = "" };

        // ------------------------------------------------------------ the house

        /// <summary>Half as wide and half as deep as it is inside, its height, how thick its walls are; half as wide as its door, and how high that is.</summary>
        public const float W = 4.8f, D = 3.8f, H = 3.9f, Thick = 0.36f, Gap = 1.0f, Lintel = 3.1f;
        /// <summary>The end of a bed where the head lies, from the middle of the house, and how high one lies there.</summary>
        public static readonly Vector3 GuestBed = new Vector3(-3.45f, 0.60f, -3.35f), HisBed = new Vector3(3.35f, 0.66f, -3.40f);
        /// <summary>Where he stands when somebody is expected, and where one gets into bed.</summary>
        public static readonly Vector3 HisPlace = new Vector3(0.7f, 0f, -0.9f), Bedside = new Vector3(-2.15f, 0f, -2.2f);
        /// <summary>The lamp on the table between the beds.</summary>
        public static readonly Vector3 LampAt = new Vector3(0f, 1.24f, -3.2f);

        static readonly Color Silver = Items.Hex(0x8B91A3), Pale = Items.Hex(0xA9AFC1), Slate = Items.Hex(0x33364A), Glass = Items.Hex(0x15131F), Night = Items.Hex(0x232538), Wood = Items.Hex(0x4B4660);
        static readonly Color Green = new Color(0.36f, 1f, 0.66f), Blue = new Color(0.34f, 0.60f, 1f), Warm = new Color(1f, 0.80f, 0.52f);

        /// <summary>All of it but the leaf of the door.</summary>
        /// <param name="late">In the middle of the night the windows are dark.</param>
        public static void House(Pen pen, bool late)
        {
            Color window = Pen.Shade(Blue, late ? 0.10f : 0.55f);
            // The floor, slab by slab, and the step before the door
            for (int x = 0; x < 6; x++) for (int z = 0; z < 5; z++) pen.Paint(Pen.Shade(Night, pen.Next(0.80f, 1.14f))).Box(new Vector3(-W + 0.8f + x * 1.6f, -0.1f, -D + 0.76f + z * 1.52f), new Vector3(1.56f, 0.26f, 1.48f), 0.985f);
            pen.Paint(Slate).Box(new Vector3(0f, -0.125f, 0f), new Vector3(W * 2f + 1.5f, 0.28f, D * 2f + 1.5f), 0.97f);
            float outer = W + Thick * 0.5f, front = D + Thick * 0.5f;
            foreach (int s in new[] { -1, 1 })
            {
                Courses(pen, new Vector3(s * outer, 0f, 0f), new Vector3(Thick, H, D * 2f + Thick * 2f));
                // On both sides of the door, with a window in it
                float from = Gap, to = W + Thick, wide = to - from, sill = 1.25f, head = 2.65f, half = 0.62f, at = s * (from + wide * 0.54f);
                Courses(pen, new Vector3(s * (from + wide * 0.5f), 0f, front), new Vector3(wide, sill, Thick));
                Courses(pen, new Vector3(s * (from + wide * 0.5f), head, front), new Vector3(wide, H - head, Thick));
                float near_ = Mathf.Abs(at) - half - from, off = to - Mathf.Abs(at) - half;
                Courses(pen, new Vector3(s * (from + near_ * 0.5f), sill, front), new Vector3(near_, head - sill, Thick));
                Courses(pen, new Vector3(s * (to - off * 0.5f), sill, front), new Vector3(off, head - sill, Thick));
                pen.Shine(window).Box(new Vector3(at, (sill + head) * 0.5f, front), new Vector3(half * 2f, head - sill, 0.05f));
                pen.Paint(Slate).Box(new Vector3(at, (sill + head) * 0.5f, front), new Vector3(0.07f, head - sill, 0.16f)).Box(new Vector3(at, (sill + head) * 0.5f, front), new Vector3(half * 2f, 0.07f, 0.16f));
                foreach (int e in new[] { -1, 1 }) pen.Paint(Pale).Box(new Vector3(at, e < 0 ? sill : head, front), new Vector3(half * 2f + 0.3f, 0.11f, Thick + 0.16f));
                // The frame of the door
                pen.Paint(Slate).Box(new Vector3(s * (Gap + 0.10f), Lintel * 0.5f, front), new Vector3(0.24f, Lintel, Thick + 0.18f));
                pen.Shine(Green).Box(new Vector3(s * (Gap + 0.10f), Lintel * 0.5f, front + Thick * 0.5f + 0.10f), new Vector3(0.06f, Lintel, 0.03f));
                // Four posts at the corners, a little higher than the wall
                foreach (int z in new[] { -1, 1 }) pen.Paint(Pale).Box(new Vector3(s * (W + Thick * 0.6f), H * 0.5f + 0.1f, z * (D + Thick * 0.6f)), new Vector3(0.62f, H + 0.3f, 0.62f), 0.86f);
            }
            Courses(pen, new Vector3(0f, 0f, -front), new Vector3(W * 2f, H, Thick));
            pen.Paint(Silver).Box(new Vector3(0f, (Lintel + H) * 0.5f, front), new Vector3(Gap * 2f + 0.02f, H - Lintel, Thick));
            pen.Paint(Slate).Box(new Vector3(0f, Lintel + 0.10f, front), new Vector3(Gap * 2f + 0.44f, 0.24f, Thick + 0.18f)).Shine(Green).Box(new Vector3(0f, Lintel + 0.10f, front + Thick * 0.5f + 0.10f), new Vector3(Gap * 2f + 0.26f, 0.06f, 0.03f));
            // Beams under a flat ceiling, and over it a roof of black glass
            pen.Paint(Pen.Shade(Slate, 0.8f)).Box(new Vector3(0f, H + 0.09f, 0f), new Vector3(W * 2f + 1.5f, 0.18f, D * 2f + 1.5f));
            for (int i = -2; i <= 2; i++) pen.Paint(Wood).Box(new Vector3(i * 1.9f, H - 0.11f, 0f), new Vector3(0.22f, 0.22f, D * 2f));
            const float up = 3.4f;
            Vector3 top = new Vector3(0f, H + 0.18f + up, 0f), a = new Vector3(-W - 1.0f, H + 0.18f, -D - 1.0f), b = new Vector3(W + 1.0f, H + 0.18f, -D - 1.0f), c = new Vector3(W + 1.0f, H + 0.18f, D + 1.0f), d = new Vector3(-W - 1.0f, H + 0.18f, D + 1.0f);
            pen.Paint(Glass).Triangle(top, b, a).Paint(Pen.Shade(Glass, 1.25f)).Triangle(top, c, b).Paint(Pen.Shade(Glass, 1.5f)).Triangle(top, d, c).Paint(Pen.Shade(Glass, 1.15f)).Triangle(top, a, d);
            foreach (var corner in new[] { a, b, c, d }) pen.Paint(Silver).Tube(corner, top, 0.09f, 0.05f, 6);
            pen.Paint(Pale).Tube(top - Vector3.up * 0.2f, top + Vector3.up * 0.5f, 0.10f, 0.03f, 8).Shine(Pen.Shade(Green, 0.8f)).Box(top + Vector3.up * 0.62f, Vector3.one * 0.16f);

            // His bed is as long as he is, and beside the other wall is one that he has made up for a guest
            Bed(pen, HisBed, 1.75f, 3.5f, Items.Hex(0x3C4A78), false);
            Bed(pen, GuestBed, 1.35f, 2.6f, Items.Hex(0x7C86AA), true);
            // The table between them, with the lamp, and a book that he is in the middle of
            pen.Paint(Silver).Box(new Vector3(0f, 0.42f, -3.2f), new Vector3(1.0f, 0.84f, 0.8f), 0.90f).Paint(Pale).Box(new Vector3(0f, 0.88f, -3.2f), new Vector3(1.25f, 0.09f, 0.98f));
            pen.Paint(Slate).Tube(new Vector3(0f, 0.92f, -3.2f), new Vector3(0f, 1.04f, -3.2f), 0.17f, 0.10f, 12);
            pen.Shine(late ? Pen.Shade(Warm, 0.28f) : Warm).Tube(new Vector3(0f, 1.04f, -3.2f), new Vector3(0f, 1.40f, -3.2f), 0.10f, 0.10f, 12).Paint(Slate).Tube(new Vector3(0f, 1.40f, -3.2f), new Vector3(0f, 1.52f, -3.2f), 0.14f, 0.03f, 12);
            pen.Paint(Items.Hex(0x5A2A3A)).Box(new Vector3(0.38f, 0.955f, -2.98f), new Vector3(0.24f, 0.06f, 0.32f)).Paint(Items.Hex(0xE8E4D8)).Box(new Vector3(0.38f, 0.985f, -2.98f), new Vector3(0.22f, 0.02f, 0.30f));
            // Shelves on his side of the room, and what he has found out there
            for (int i = 0; i < 3; i++)
            {
                float y = 1.0f + i * 0.72f;
                pen.Paint(Wood).Box(new Vector3(W - 0.20f, y, 1.75f), new Vector3(0.40f, 0.06f, 2.5f));
                for (float z = 0.62f; z < 2.85f; z += pen.Next(0.09f, 0.20f))
                {
                    if (pen.Next() < 0.22f) { z += 0.16f; continue; }
                    float tall = pen.Next(0.26f, 0.46f);
                    pen.Paint(Pen.Shade(new[] { Items.Hex(0x55607E), Items.Hex(0x6A4A5C), Items.Hex(0x3E5A58), Items.Hex(0x8A86A0) }[(int)(pen.Next() * 3.99f)], pen.Next(0.7f, 1.1f))).Box(new Vector3(W - 0.21f, y + 0.03f + tall * 0.5f, z), new Vector3(0.28f, tall, 0.075f));
                }
            }
            foreach (float z in new[] { 0.5f, 3.0f }) pen.Paint(Wood).Box(new Vector3(W - 0.20f, 1.35f, z), new Vector3(0.40f, 2.7f, 0.07f));
            // A bench and a low table on the other side, with two cups on it, and one of the glass spires for a lamp in the corner
            pen.Paint(Silver).Box(new Vector3(-W + 0.42f, 0.27f, 1.6f), new Vector3(0.72f, 0.54f, 2.3f), 0.95f).Paint(Items.Hex(0x4A5684)).Box(new Vector3(-W + 0.42f, 0.59f, 1.6f), new Vector3(0.66f, 0.10f, 2.2f), 0.96f);
            pen.Paint(Slate).Box(new Vector3(-W + 1.55f, 0.24f, 1.6f), new Vector3(0.16f, 0.48f, 0.9f)).Paint(Pale).Box(new Vector3(-W + 1.55f, 0.51f, 1.6f), new Vector3(0.74f, 0.07f, 1.25f));
            foreach (float z in new[] { 1.3f, 1.95f }) pen.Paint(Slate).Tube(new Vector3(-W + 1.5f, 0.545f, z), new Vector3(-W + 1.5f, 0.66f, z), 0.05f, 0.065f, 10);
            pen.Shine(Pen.Shade(Blue, late ? 0.12f : 0.7f)).Crystal(new Vector3(-W + 0.42f, 0.02f, 3.3f), new Vector3(0.1f, 1f, -0.05f), 0.13f, 1.5f).Crystal(new Vector3(-W + 0.62f, 0.02f, 3.42f), new Vector3(0.4f, 1f, 0.05f), 0.08f, 0.8f);
            // A rug
            pen.Paint(Items.Hex(0x39406A)).Box(new Vector3(0f, 0.035f, 0.5f), new Vector3(3.0f, 0.016f, 3.4f)).Paint(Items.Hex(0x8088B0)).Box(new Vector3(0f, 0.040f, 0.5f), new Vector3(2.6f, 0.016f, 3.0f)).Paint(Items.Hex(0x2C3154)).Box(new Vector3(0f, 0.045f, 0.5f), new Vector3(2.3f, 0.016f, 2.7f));
        }

        static void Bed(Pen pen, Vector3 at, float wide, float long_, Color cloth, bool guest)
        {
            float z = -D + 0.08f + long_ * 0.5f;
            pen.Paint(Slate).Box(new Vector3(at.x, at.y * 0.36f, z), new Vector3(wide, at.y * 0.72f, long_), 0.97f).Paint(Pale).Box(new Vector3(at.x, 0.70f, -D + 0.09f), new Vector3(wide + 0.1f, 1.4f, 0.16f), 0.94f);
            pen.Paint(cloth).Box(new Vector3(at.x, at.y * 0.86f, z + 0.04f), new Vector3(wide - 0.08f, at.y * 0.28f, long_ - 0.16f), 0.96f);
            pen.Paint(Items.Hex(0xE6E9F2)).Box(new Vector3(at.x, at.y + 0.06f, -D + 0.50f), new Vector3(wide * 0.66f, 0.15f, 0.44f), 0.86f);
            // A blanket, folded at the foot of it
            pen.Paint(guest ? Items.Hex(0xC9CEE0) : Items.Hex(0x59669A)).Box(new Vector3(at.x, at.y + 0.04f, -D + long_ - 0.30f), new Vector3(wide - 0.02f, 0.12f, 0.44f), 0.97f);
        }

        /// <summary>A wall of silver stone, course by course.</summary>
        static void Courses(Pen pen, Vector3 foot, Vector3 size)
        {
            int rows = Mathf.Max(1, Mathf.RoundToInt(size.y / 0.56f));
            bool along = size.z > size.x;
            float span = along ? size.z : size.x, high = size.y / rows;
            for (int r = 0; r < rows; r++)
            {
                int many = Mathf.Max(1, Mathf.RoundToInt(span / 1.5f));
                float one = span / many;
                for (int i = 0; i < many; i++)
                {
                    float u = -span * 0.5f + (i + 0.5f) * one, thick = pen.Next(0.95f, 1.03f);
                    var at = foot + new Vector3(along ? 0f : u, (r + 0.5f) * high, along ? u : 0f);
                    pen.Paint(Pen.Shade(Silver, pen.Next(0.80f, 1.04f))).Box(at, along ? new Vector3(size.x * thick, high - 0.015f, one - 0.02f) : new Vector3(one - 0.02f, high - 0.015f, size.z * thick));
                }
            }
            // What is behind the joints
            pen.Paint(Pen.Shade(Silver, 0.52f)).Box(foot + new Vector3(0f, size.y * 0.5f, 0f), along ? new Vector3(size.x * 0.88f, size.y, size.z) : new Vector3(size.x, size.y, size.z * 0.88f));
        }

        /// <summary>The leaf of the door, from its hinge at the origin along +x.</summary>
        public static void Leaf(Pen pen)
        {
            pen.Paint(Wood).Box(new Vector3(Gap, Lintel * 0.5f, 0f), new Vector3(Gap * 2f - 0.04f, Lintel - 0.04f, 0.12f));
            for (int i = 0; i < 3; i++) pen.Paint(Slate).Box(new Vector3(Gap, 0.5f + i * 1.02f, 0f), new Vector3(Gap * 2f - 0.02f, 0.14f, 0.17f));
            pen.Shine(Pen.Shade(Green, 0.6f)).Box(new Vector3(Gap * 1.78f, 1.35f, 0f), new Vector3(0.06f, 0.34f, 0.21f));
        }
        public static readonly Vector3 Hinge = new Vector3(-Gap, 0f, D + Thick * 0.5f);
        /// <summary>Degrees that it stands open, out into the wind.</summary>
        public const float Open = -112f;

        // ------------------------------------------------------------ round the house

        /// <summary>Clusters of black glass and silver crystal: where, how wide, and how high the middle one is.</summary>
        static readonly (float x, float z, float wide, float high)[] Spires =
        {
            (-13f, -7f, 1.7f, 11f), (14f, -11f, 2.1f, 14f), (-3f, -17f, 2.4f, 17f), (-19f, 9f, 1.2f, 6f), (19f, 6f, 1.4f, 8f), (9f, -21f, 1.3f, 8f), (-26f, -16f, 2.6f, 19f), (28f, -4f, 2.0f, 12f), (-12f, 17f, 0.9f, 3.4f), (13f, 18f, 0.9f, 3.8f)
        };
        public static void Garden(Pen pen)
        {
            foreach (var (x, z, wide, high) in Spires) Cluster(pen, new Vector3(x, -0.3f, z), wide, high);
            // Flat stones to the door, and a light on both sides at the start of them
            for (int i = 0; i < 9; i++) pen.Paint(Pen.Shade(Silver, pen.Next(0.62f, 0.86f))).Box(new Vector3(pen.Next(-0.25f, 0.25f), -0.02f, D + 1.7f + i * 1.55f), new Vector3(pen.Next(1.5f, 2.1f), 0.10f, pen.Next(1.05f, 1.35f)), 0.93f);
            foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { D + 3.4f, D + 13.6f })
            {
                pen.Paint(Slate).Tube(new Vector3(s * 2.2f, 0f, z), new Vector3(s * 2.2f, 1.35f, z), 0.10f, 0.07f, 8).Shine(Pen.Shade(Green, 0.9f)).Box(new Vector3(s * 2.2f, 1.5f, z), new Vector3(0.18f, 0.26f, 0.18f)).Paint(Slate).Box(new Vector3(s * 2.2f, 1.68f, z), new Vector3(0.30f, 0.08f, 0.30f), 0.6f);
            }
        }
        /// <summary>One of them, wherever it stands.</summary>
        public static void Cluster(Pen pen, Vector3 at, float wide, float high)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = i * 2.4f, off = i == 0 ? 0f : wide * pen.Next(0.35f, 0.75f), tall = i == 0 ? high : high * pen.Next(0.22f, 0.62f);
                var lean = new Vector3(Mathf.Cos(a) * (i == 0 ? 0.04f : 0.26f), 1f, Mathf.Sin(a) * (i == 0 ? 0.05f : 0.26f)).normalized;
                pen.Paint(Pen.Shade(i % 3 == 1 ? Pale : Glass, pen.Next(0.8f, 1.5f))).Crystal(at + new Vector3(Mathf.Cos(a) * off, 0f, Mathf.Sin(a) * off), lean, wide * (i == 0 ? 0.42f : pen.Next(0.16f, 0.28f)), tall);
            }
        }

        // ------------------------------------------------------------ what is in the way

        /// <summary>The things in the room: his bed, the guest's, the table with the lamp, the shelves, the bench and the low table.</summary>
        static readonly (float x0, float z0, float x1, float z1)[] Things =
        {
            (2.45f, -3.8f, 4.8f, -0.2f), (-4.8f, -3.8f, -2.75f, -1.1f), (-0.65f, -3.8f, 0.65f, -2.7f), (4.4f, 0.45f, 4.8f, 3.05f), (-4.8f, 0.42f, -4.0f, 2.78f), (-3.65f, 0.95f, -2.85f, 2.25f)
        };

        /// <summary>Whether somebody there is under his roof.</summary>
        public static bool Holds(Vector3 p) => Mathf.Abs(p.x) < W && Mathf.Abs(p.z) < D && p.y > -2f && p.y < H;

        /// <summary>Round the walls and through the door, and round what stands inside and outside. In the numbers of the place.</summary>
        public static bool Around(ref Vector3 p, float wide)
        {
            if (p.y > H + 4f || p.y < -9f || p.x * p.x + p.z * p.z > 34f * 34f) return false;
            var was = p;
            foreach (var (x, z, w, _) in Spires)
            {
                float dx = p.x - x, dz = p.z - z, close = w * 0.95f + wide, d2 = dx * dx + dz * dz;
                if (d2 >= close * close) continue;
                float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                p.x = x + dx / d * close; p.z = z + dz / d * close;
            }
            float X = W + Thick, Z = D + Thick;
            // Whoever comes down on it from above does not come through the roof
            if (p.y > H - 1.9f) { Out(ref p, -X, -Z, X, Z, wide); return p != was; }
            for (int again = 0; again < 2; again++)
            {
                if (Holds(p)) foreach (var t in Things) Out(ref p, t.x0, t.z0, t.x1, t.z1, wide, true);
                Out(ref p, -X, -Z, -W, Z, wide);
                Out(ref p, W, -Z, X, Z, wide);
                Out(ref p, -X, -Z, X, -D, wide);
                Out(ref p, -X, D, -Gap, Z, wide);
                Out(ref p, Gap, D, X, Z, wide);
            }
            // The open leaf
            for (int i = 0; i < 4; i++)
            {
                var at = Hinge + Quaternion.Euler(0f, Open, 0f) * Vector3.right * (0.25f + i * 0.5f);
                float dx = p.x - at.x, dz = p.z - at.z, close = 0.22f + wide * 0.6f, d2 = dx * dx + dz * dz;
                if (d2 >= close * close) continue;
                float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                p.x = at.x + dx / d * close; p.z = at.z + dz / d * close;
            }
            return p != was;
        }
        static void Out(ref Vector3 p, float x0, float z0, float x1, float z1, float wide, bool thing = false)
        {
            x0 -= wide; x1 += wide; z0 -= wide; z1 += wide;
            if (p.x <= x0 || p.x >= x1 || p.z <= z0 || p.z >= z1) return;
            float l = p.x - x0, r = x1 - p.x, n = p.z - z0, f = z1 - p.z;
            // What stands against a wall is not left into it
            if (thing) { if (x0 < -W) l = 99f; if (x1 > W) r = 99f; if (z0 < -D) n = 99f; }
            float least = Mathf.Min(Mathf.Min(l, r), Mathf.Min(n, f));
            if (least == l) p.x = x0; else if (least == r) p.x = x1; else if (least == n) p.z = z0; else p.z = z1;
        }

        /// <summary>For the camera: from whoever it looks at as far as it may go before there is a wall.</summary>
        public static Vector3 Seen(Vector3 from, Vector3 to)
        {
            var way = to - from;
            const int steps = 40;
            var last = from;
            for (int i = 1; i <= steps; i++)
            {
                var q = from + way * (i / (float)steps);
                if (!Free(q)) return last;
                last = q;
            }
            return to;
        }
        static bool Free(Vector3 q)
        {
            const float m = 0.22f;
            if (Mathf.Abs(q.x) > W + Thick + m || Mathf.Abs(q.z) > D + Thick + m) return true;
            if (q.y > H + 4f) return true;
            if (Mathf.Abs(q.x) < W - m && Mathf.Abs(q.z) < D - m) return q.y < H - 0.3f;
            return q.z > 0f && Mathf.Abs(q.x) < Gap - 0.12f && q.y < Lintel - 0.2f;
        }
    }
}
