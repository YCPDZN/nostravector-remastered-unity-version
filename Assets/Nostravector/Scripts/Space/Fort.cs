using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Terra Imperia's base on Janira Prime, and the others of its kind (Bastion.cs): a ring of black walls with four towers, tents, banners and a command post. The same pen draws it as it
    /// stands on the world, with its gate shut, and as they fight in it (CampView.cs). In here its middle is at zero and its gate at -z.
    /// </summary>
    public static class Fort
    {
        /// <summary>Drawn for Nox Imperia: the same walls, painted over in black and cold blue, with the night on every banner.</summary>
        public static bool Night { get; private set; }
        /// <summary>Whatever is drawn in there is drawn for whoever holds that base.</summary>
        public static void For(Bastion whose, System.Action draw) { Night = whose != null && whose.nox; try { draw(); } finally { Night = false; } }

        static Color Two(Color his, Color theirs) => Night ? theirs : his;
        static Color Black => Two(Items.Hex(0x17171D), Items.Hex(0x101218));
        static Color Plate => Two(Items.Hex(0x2A2A33), Items.Hex(0x20252F));
        static Color Steel => Two(Items.Hex(0x4A4C57), Items.Hex(0x46505E));
        static Color Crimson => Two(Items.Hex(0x7A0F19), Items.Hex(0x10263E));
        static Color Cloth => Two(Items.Hex(0x3A2A30), Items.Hex(0x232A38));
        static Color Red => Two(new Color(1f, 0.16f, 0.13f), new Color(0.16f, 0.66f, 1f));
        static readonly Color Bag = Items.Hex(0x5A4C46), Brass = Items.Hex(0x9A7434), Warm = new Color(1f, 0.74f, 0.46f), Blue = new Color(0.42f, 0.74f, 1f);

        /// <summary>
        /// The banner of Nox Imperia: one of his, painted over. His crimson still shows at the edges and at the hem, and where the black
        /// diamond was there is an eclipse: a dark moon with a thin cold ring of light.
        /// </summary>
        public static void DrawNox(Pen pen)
        {
            Color was = Items.Hex(0x5A0C14), night = Items.Hex(0x0C1322), light = new Color(0.36f, 0.78f, 1f);
            const int Folds = 8;
            const float Wide = 1.72f, Long = 7.2f;
            float Out_(float x, float down) => 0.16f * down * Mathf.Sin(x * 2.6f + 0.6f);
            Vector3 P(float x, float down) => new Vector3(x, -down * (Long - 0.8f + 0.8f * Mathf.Abs(x) / Wide), Out_(x, down));
            for (int i = 0; i < Folds; i++)
                for (int k = 0; k < 6; k++)
                {
                    float x0 = -Wide + 2f * Wide * i / Folds, x1 = -Wide + 2f * Wide * (i + 1) / Folds, u0 = k / 6f, u1 = (k + 1) / 6f;
                    Vector3 a = P(x0, u1), b = P(x0, u0), c = P(x1, u0), d = P(x1, u1);
                    // They were in a hurry, and the brush did not reach everywhere
                    bool bare = i == 0 || i == Folds - 1 || k == 5 && i % 3 != 1;
                    pen.Paint(Pen.Shade(bare ? was : night, pen.Next(0.88f, 1.12f))).Quad(a, b, c, d).Quad(d, c, b, a);
                }
            var m = new Vector3(0f, -2.9f, 0.24f);
            void Disc(float r, float ahead) { for (int i = 0; i < 28; i++) { float a0 = i * Mathf.PI / 14f, a1 = (i + 1) * Mathf.PI / 14f; Vector3 q = m + new Vector3(0f, 0f, ahead), p0 = q + new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * r, p1 = q + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * r; pen.Triangle(q, p1, p0); pen.Triangle(q, p0, p1); } }
            pen.Shine(light); Disc(1.12f, 0f);
            pen.Paint(night); Disc(1.02f, 0.02f);
            // Brighter on one side, the way an eclipse is before it ends
            pen.Shine(light);
            for (int i = 0; i < 9; i++) { float a = (18f + i * 8f) * Mathf.Deg2Rad; pen.Box(m + new Vector3(Mathf.Cos(a) * 1.07f, Mathf.Sin(a) * 1.07f, 0.03f), Vector3.one * (0.10f + 0.06f * Mathf.Sin(i * Mathf.PI / 8f))); }
        }
        /// <summary>Half as wide as the way in, and how far out the walls stand.</summary>
        public const float Half = 7.7f, Out = 29.4f;

        static Vector3 On(float degrees, float r, float y = 0f) { float a = degrees * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r); }

        /// <param name="shut">With doors in the gate, for whoever stands before it.</param>
        public static void Draw(Pen pen, bool shut)
        {
            const int Panels = 36;
            for (int i = 0; i < Panels; i++)
            {
                float a = (i + 0.5f) * 360f / Panels;
                var at = On(a, Out);
                if (at.z < 0f && Mathf.Abs(at.x) < Half + 0.6f) continue;
                Wall(pen, at, a + 180f, i);
            }
            foreach (float s in new[] { -1f, 1f }) Post(pen, new Vector3(s * (Half + 0.9f), 0f, -Mathf.Sqrt(Out * Out - Half * Half) + 0.4f), 7.4f);
            if (shut) Doors(pen);
            // A beam over the gate, and his sign on it
            float front = -Mathf.Sqrt(Out * Out - Half * Half) + 0.4f;
            pen.Paint(Black).Box(new Vector3(0f, 7.1f, front), new Vector3(Half * 2f + 3f, 1.1f, 1.5f)).Shine(Red).Box(new Vector3(0f, 7.1f, front - 0.77f), new Vector3(Half * 2f, 0.12f, 0.06f)).Box(new Vector3(0f, 7.1f, front + 0.77f), new Vector3(Half * 2f, 0.12f, 0.06f));
            foreach (float a in new[] { 45f, 135f, 225f, 315f }) Tower(pen, On(a, 33.4f), a);
            foreach (float a in new[] { 62f, 90f, 118f, 242f, 270f, 298f }) Tent(pen, On(a, 26.2f), a + 180f, a is 90f or 270f ? 1.15f : 1f);
            Tent(pen, On(0f, 26.4f), 180f, 1.75f);
            foreach (float a in new[] { 26f, 334f, 150f, 210f }) Banner(pen, On(a, 27.2f), a + 180f, 8.4f, 0.92f);
            foreach (float a in new[] { 40f, 76f, 104f, 256f, 284f, 320f }) Crates(pen, On(a, 25.6f), a * 3f);
            Command(pen, new Vector3(0f, 0f, 21.1f));
        }

        static void Wall(Pen pen, Vector3 at, float turn, int i)
        {
            var had = pen.Frame;
            pen.Within(at, turn);
            pen.Paint(Pen.Shade(Black, i % 2 == 0 ? 1f : 1.2f)).Box(0f, 2.45f, 0f, 5.3f, 5.4f, 0.7f, 0.99f).Paint(Plate).Box(0f, 1.2f, 0.42f, 4.4f, 1.9f, 0.16f, 0.94f).Box(0f, 5.2f, 0f, 5.4f, 0.36f, 1.0f);
            pen.Paint(Steel).Box(-2.5f, 2.6f, 0.36f, 0.34f, 5.2f, 0.34f).Tube(new Vector3(-2.5f, 5.3f, 0f), new Vector3(-2.5f, 6.1f, -0.2f), 0.05f, 0.03f, 5);
            if (i % 3 == 0) pen.Shine(Red).Box(0f, 3.35f, 0.38f, 2.6f, 0.09f, 0.05f);
            pen.Frame = had;
        }

        static void Post(Pen pen, Vector3 at, float tall) => pen.Paint(Black).Box(at + new Vector3(0f, tall * 0.5f, 0f), new Vector3(1.7f, tall, 1.9f), 0.88f).Paint(Steel).Box(at + new Vector3(0f, 0.4f, 0f), new Vector3(2.2f, 0.9f, 2.4f), 0.9f)
            .Shine(Red).Box(at + new Vector3(0f, tall * 0.55f, -0.93f), new Vector3(0.16f, tall * 0.6f, 0.08f)).Box(at + new Vector3(0f, tall * 0.55f, 0.93f), new Vector3(0.16f, tall * 0.6f, 0.08f));

        static void Doors(Pen pen)
        {
            float front = -Mathf.Sqrt(Out * Out - Half * Half) + 0.4f;
            foreach (float s in new[] { -1f, 1f })
            {
                pen.Paint(Plate).Box(new Vector3(s * Half * 0.5f, 3.2f, front), new Vector3(Half - 0.08f, 6.5f, 0.5f));
                for (int i = 0; i < 3; i++) pen.Paint(Black).Box(new Vector3(s * Half * 0.5f, 1.2f + i * 2f, front - 0.3f), new Vector3(Half - 0.9f, 0.5f, 0.16f));
                pen.Shine(Red).Box(new Vector3(s * 0.18f, 3.2f, front - 0.28f), new Vector3(0.08f, 6.2f, 0.06f));
            }
        }

        /// <summary>A mast with a crimson platform, and a red light on it that can be seen from the city.</summary>
        static void Tower(Pen pen, Vector3 at, float turn)
        {
            var had = pen.Frame;
            pen.Within(at, turn + 180f);
            foreach (float x in new[] { -1f, 1f })
                foreach (float z in new[] { -1f, 1f }) pen.Paint(Black).Tube(new Vector3(x * 1.9f, -0.2f, z * 1.9f), new Vector3(x * 1.2f, 10f, z * 1.2f), 0.18f, 0.14f, 6);
            for (int i = 0; i < 4; i++) { float y = 1.6f + i * 2.3f, w = Mathf.Lerp(3.6f, 2.5f, y / 10f); pen.Paint(Steel).Box(0f, y, w * 0.5f, w, 0.12f, 0.12f).Box(0f, y, -w * 0.5f, w, 0.12f, 0.12f).Box(w * 0.5f, y, 0f, 0.12f, 0.12f, w).Box(-w * 0.5f, y, 0f, 0.12f, 0.12f, w); }
            pen.Paint(Crimson).Box(0f, 10.1f, 0f, 4.4f, 0.4f, 4.4f).Paint(Black).Box(0f, 10.9f, 2.1f, 4.4f, 1.2f, 0.16f).Box(0f, 10.9f, -2.1f, 4.4f, 1.2f, 0.16f).Box(2.1f, 10.9f, 0f, 0.16f, 1.2f, 4.4f).Box(-2.1f, 10.9f, 0f, 0.16f, 1.2f, 4.4f);
            pen.Paint(Steel).Tube(new Vector3(0f, 10.3f, 0f), new Vector3(0f, 12.6f, 0f), 0.14f, 0.10f, 6).Paint(Black).Box(0f, 12.7f, 0.2f, 1.1f, 0.6f, 0.7f, 0.8f).Shine(Warm).Box(0f, 12.7f, 0.58f, 0.8f, 0.36f, 0.05f);
            pen.Shine(Red).Dome(new Vector3(0f, 13.3f, 0f), Vector3.one * 0.26f, -1f, 1f, 10, 5);
            pen.Frame = had;
        }

        static void Tent(Pen pen, Vector3 at, float turn, float size)
        {
            var had = pen.Frame;
            pen.Within(at, turn);
            float w = 2.1f * size, d = 1.8f * size, h = 2.7f * size, e = 1.1f * size;
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 a = new Vector3(s * w, 0f, -d), b = new Vector3(s * w, 0f, d), c = new Vector3(s * w * 0.94f, e, d), g = new Vector3(s * w * 0.94f, e, -d), p = new Vector3(0f, h, d), q = new Vector3(0f, h, -d);
                pen.Paint(Pen.Shade(Cloth, 0.9f)).Quad(a, b, c, g).Quad(g, c, b, a).Paint(Pen.Shade(Cloth, 1.15f)).Quad(g, c, p, q).Quad(q, p, c, g);
                // The ends, and a dark way in at the front
                foreach (float z in new[] { -d, d }) { Vector3 o = new Vector3(s * w, 0f, z), r = new Vector3(s * w * 0.94f, e, z), t = new Vector3(0f, h, z), m = new Vector3(z > 0f ? s * 0.55f * size : 0f, 0f, z); pen.Paint(Cloth).Quad(o, r, t, m).Quad(m, t, r, o); }
            }
            pen.Paint(Crimson).Box(0f, h, 0f, 0.5f * size, 0.10f, d * 2.06f).Paint(Black).Box(0f, 1.0f * size, d - 0.35f, 1.0f * size, 2.0f * size, 0.05f).Shine(Warm).Box(0f, 1.9f * size, d + 0.04f, 0.22f, 0.22f, 0.05f);
            pen.Frame = had;
        }

        static void Banner(Pen pen, Vector3 at, float turn, float tall, float size)
        {
            var had = pen.Frame;
            pen.Within(at, turn);
            pen.Paint(Black).Tube(Vector3.zero, new Vector3(0f, tall + 0.5f, 0f), 0.13f, 0.09f, 7).Tube(new Vector3(-1.8f * size, tall, 0.14f), new Vector3(1.8f * size, tall, 0.14f), 0.07f, 0.07f, 6).Shine(Red).Box(0f, tall + 0.6f, 0f, 0.16f, 0.16f, 0.16f);
            pen.Within(new Vector3(0f, tall, 0.24f), Vector3.right * size, Vector3.up * size, Vector3.forward * size);
            if (Night) DrawNox(pen); else NightmareSets.DrawImperial(pen);
            pen.Frame = had;
        }

        static void Crates(Pen pen, Vector3 at, float turn)
        {
            var had = pen.Frame;
            pen.Within(at, turn);
            pen.Paint(Plate).Box(0f, 0.5f, 0f, 1.5f, 1f, 1f, 0.97f).Paint(Pen.Shade(Plate, 1.3f)).Box(0.2f, 1.32f, 0.05f, 1.0f, 0.62f, 0.8f, 0.97f).Paint(Crimson).Box(0f, 0.5f, 0.51f, 1.2f, 0.16f, 0.03f).Paint(Brass).Box(-1.1f, 0.32f, 0.3f, 0.5f, 0.64f, 0.5f);
            pen.Frame = had;
        }

        /// <summary>A table with the world they came for over it, in red light.</summary>
        static void Command(Pen pen, Vector3 at)
        {
            var had = pen.Frame;
            pen.Within(at, 0f);
            pen.Paint(Black).Tube(new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.18f, 0f), 2.7f, 2.6f, 20).Tube(new Vector3(0f, 0.18f, 0f), new Vector3(0f, 0.95f, 0f), 1.1f, 1.5f, 12).Paint(Plate).Tube(new Vector3(0f, 0.95f, 0f), new Vector3(0f, 1.1f, 0f), 1.7f, 1.7f, 20);
            pen.Shine(Red).Ring(new Vector3(0f, 1.12f, 0f), 1.2f, 1.32f, 0.04f, 28).Ring(new Vector3(0f, 2.35f, 0f), 0.98f, 1.02f, 0.03f, 28);
            pen.Shine(Pen.Shade(Red, 0.5f)).Dome(new Vector3(0f, 2.35f, 0f), Vector3.one * 0.7f, -1f, 1f, 14, 8).Shine(Blue).Box(0.32f, 2.75f, -0.48f, 0.10f, 0.10f, 0.10f);
            foreach (float s in new[] { -1f, 1f }) pen.Paint(Black).Box(s * 2.0f, 1.0f, 0.9f, 0.7f, 2.0f, 0.5f, 0.92f).Shine(Blue).Box(s * 2.0f, 1.35f, 0.64f, 0.5f, 0.6f, 0.04f);
            pen.Frame = had;
        }

        /// <summary>Bags and plates on both sides of the way in.</summary>
        public static void Barricades(Pen pen, float from, float to)
        {
            for (float z = from; z < to; z += 3.1f)
                foreach (float s in new[] { -1f, 1f })
                {
                    float x = s * (Half + 0.55f);
                    pen.Paint(Plate).Box(new Vector3(x, 0.75f, z), new Vector3(0.36f, 1.5f, 2.7f), 0.9f).Shine(Red).Box(new Vector3(x - s * 0.2f, 1.2f, z), new Vector3(0.04f, 0.07f, 1.9f));
                    for (int i = 0; i < 3; i++) pen.Paint(Pen.Shade(Bag, pen.Next(0.8f, 1.15f))).Box(new Vector3(x + s * 0.55f, 0.2f, z - 0.9f + i * 0.9f), new Vector3(0.55f, 0.4f, 0.86f), 0.84f);
                }
        }

        /// <summary>One of the ships that brought them, for as long as they hold the sky over the city. Its nose is at +z.</summary>
        public static void Ship(Pen pen, Vector3 at, float turn, float size)
        {
            var had = pen.Frame;
            pen.Within(at, turn);
            pen.Within(Vector3.zero, Vector3.right * size, Vector3.up * size, Vector3.forward * size);
            pen.Paint(Black).Box(0f, 0f, 0f, 5f, 2.6f, 22f, 0.86f).Paint(Plate).Box(0f, 1.6f, -4f, 3.4f, 1.6f, 9f, 0.8f).Box(0f, -0.4f, 13f, 2.6f, 1.5f, 6f, 0.8f).Paint(Crimson).Box(0f, 0.2f, 3f, 5.3f, 0.5f, 8f);
            foreach (float s in new[] { -1f, 1f })
            {
                pen.Paint(Plate).Box(s * 5.2f, -0.2f, -5f, 6f, 0.5f, 7f, 0.8f).Paint(Black).Box(s * 8.2f, -0.2f, -4f, 0.8f, 2.6f, 10f, 0.9f);
                pen.Shine(Red).Box(s * 8.2f, 0.2f, 1.2f, 0.3f, 0.3f, 0.3f).Box(s * 2.62f, 0.2f, 3f, 0.06f, 0.14f, 7f).Box(s * 1.5f, 0f, -11.1f, 1.5f, 1.2f, 0.2f);
            }
            pen.Shine(Warm).Box(0f, 1.9f, 0.6f, 2.2f, 0.4f, 0.1f);
            pen.Frame = had;
        }

        /// <param name="whose">The one on Janira Prime without it.</param>
        public static Transform Build(Transform parent, Bastion whose = null)
        {
            whose ??= Bastion.Janira;
            var root = new GameObject(whose.name).transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(217);
            // Its gate looks north, before the world turns it
            pen.At(Vector3.zero, 180f);
            For(whose, () =>
            {
                var bare = whose == Bastion.Janira ? Items.Hex(0x3A3038) : Pen.Shade(whose.look.floor, 0.62f);
                pen.Paint(bare).Tube(new Vector3(0f, -0.6f, 0f), new Vector3(0f, 0.05f, 0f), 37f, 36f, 40).Box(new Vector3(0f, -0.25f, -41f), new Vector3(13f, 0.6f, 16f));
                Draw(pen, true);
                Barricades(pen, -46f, -30f);
                Ship(pen, new Vector3(-58f, 78f, 30f), 32f, 1.9f);
                Ship(pen, new Vector3(66f, 104f, -40f), -20f, 2.3f);
                if (whose != Bastion.Janira) Spire(pen);
            });
            Shown.Under(root, pen, whose.name);
            return root;
        }

        /// <summary>Behind the base, from the middle of it. The gate is at +z.</summary>
        public static readonly Vector3 SpireAt = new Vector3(0f, 0f, -47f);
        public const float SpireTall = 190f;

        /// <summary>
        /// On a small world the horizon is close, and a wall of five metres is gone behind it after a few hundred. So a blade of black stone stands
        /// behind the base, which one sees from kilometres away, with their banner down both sides of it.
        /// </summary>
        static void Spire(Pen pen)
        {
            var had = pen.Frame;
            pen.Within(new Vector3(0f, 0f, 47f), 0f);
            Color stone = Pen.Shade(Black, 0.8f);
            pen.Paint(Black).Box(0f, 1.5f, 0f, 15f, 5f, 15f, 0.8f).Paint(Plate).Box(0f, 5f, 0f, 11f, 3f, 11f, 0.8f);
            // Three lengths, each narrower than the one below it, and a point
            float[] y = { 5f, 62f, 118f, 160f, SpireTall }, w = { 8.6f, 7.0f, 5.4f, 3.8f, 0.3f };
            for (int i = 0; i < 4; i++)
            {
                float tall = y[i + 1] - y[i], mid = (y[i + 1] + y[i]) * 0.5f;
                pen.Paint(i % 2 == 0 ? stone : Black).Box(0f, mid, 0f, w[i], tall, w[i] * 0.62f, w[i + 1] / w[i]);
                if (i < 3) pen.Paint(Plate).Box(0f, y[i + 1], 0f, w[i + 1] + 2.2f, 1.6f, w[i + 1] * 0.62f + 2.2f).Shine(Red).Box(0f, y[i + 1] - 1.1f, 0f, w[i + 1] + 2.4f, 0.5f, w[i + 1] * 0.62f + 2.4f);
                // Light up its edges
                foreach (float s in new[] { -1f, 1f }) foreach (float t in new[] { -1f, 1f })
                    pen.Shine(Red).Tube(new Vector3(s * w[i] * 0.5f, y[i], t * w[i] * 0.31f), new Vector3(s * w[i + 1] * 0.5f, y[i + 1], t * w[i + 1] * 0.31f), 0.34f, 0.26f, 5, false);
            }
            pen.Shine(Red).Dome(new Vector3(0f, SpireTall, 0f), Vector3.one * 2.6f, -1f, 1f, 12, 8);
            foreach (float turn in new[] { 0f, 180f })
            {
                var one = pen.Frame;
                pen.Within(Vector3.zero, turn);
                pen.Within(new Vector3(0f, 58f, 3.4f), Vector3.right * 4.6f, Vector3.up * 5.4f, Vector3.forward * 2f);
                if (Night) DrawNox(pen); else NightmareSets.DrawImperial(pen);
                pen.Frame = one;
            }
            pen.Frame = had;
        }

        /// <summary>A rover of the Chompy Empire, violet and pale blue, for whoever does not want to walk there.</summary>
        public static Transform Rover(Transform parent)
        {
            var root = new GameObject("Chompy rover").transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(23);
            Color violet = Items.Hex(0x4B2A86), pale = Items.Hex(0x9CC9F2), tyre = Items.Hex(0x15151A), gold = Items.Hex(0xC29544);
            pen.Paint(violet).Box(0f, 0.95f, 0f, 1.9f, 0.62f, 3.7f, 0.92f).Paint(pale).Box(0f, 1.30f, 1.15f, 1.5f, 0.12f, 1.1f).Box(0f, 0.98f, -1.88f, 1.5f, 0.3f, 0.08f).Paint(tyre).Box(0f, 1.34f, -0.35f, 1.5f, 0.2f, 1.5f);
            foreach (float s in new[] { -1f, 1f })
            {
                for (int i = 0; i < 3; i++) { float z = -1.35f + i * 1.35f; pen.Paint(tyre).Tube(new Vector3(s * 0.88f, 0.46f, z), new Vector3(s * 1.24f, 0.46f, z), 0.46f, 0.46f, 16).Paint(pale).Tube(new Vector3(s * 1.24f, 0.46f, z), new Vector3(s * 1.27f, 0.46f, z), 0.2f, 0.18f, 10); }
                pen.Paint(violet).Box(s * 0.42f, 1.62f, -0.5f, 0.62f, 0.5f, 0.2f).Paint(gold).Tube(new Vector3(s * 0.86f, 1.2f, 0.55f), new Vector3(s * 0.70f, 2.25f, -0.2f), 0.04f, 0.04f, 6).Tube(new Vector3(s * 0.70f, 2.25f, -0.2f), new Vector3(s * 0.86f, 1.2f, -1.4f), 0.04f, 0.04f, 6);
                pen.Shine(new Color(0.62f, 0.86f, 1f)).Box(s * 0.62f, 1.0f, 1.86f, 0.3f, 0.16f, 0.05f);
            }
            pen.Paint(gold).Tube(new Vector3(-0.70f, 2.25f, -0.2f), new Vector3(0.70f, 2.25f, -0.2f), 0.04f, 0.04f, 6).Paint(tyre).Ring(new Vector3(-0.42f, 1.55f, 0.35f), 0.15f, 0.19f, 0.05f, 14);
            Shown.Under(root, pen, "Rover");
            return root;
        }
    }
}
