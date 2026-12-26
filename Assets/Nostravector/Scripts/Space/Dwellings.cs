using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The houses of the five peoples, drawn with a pen. Each stands on its own floor at the height of the ground, with its door towards +z
    /// and a foot that goes down into the soil, because no ground is ever quite level.
    /// </summary>
    public static class Dwellings
    {
        static Color Hex(int c) => Items.Hex(c);
        static readonly Color Warm = Items.Hex(0xFFD9A0), Ice = Items.Hex(0x9FE8FF), Ruby = Items.Hex(0xFF5A6E), Leaf = Items.Hex(0x7CFFB0), Blue = Items.Hex(0x58B8FF), Sun = Items.Hex(0xFFB45A);

        /// <param name="kind">0 for a small one, 1 for a large one, 2 for something else.</param>
        /// <returns>How far it reaches from its middle, in metres.</returns>
        public static float House(Pen pen, Species people, int kind)
        {
            switch (people)
            {
                case Species.Chompy: return Tower(pen, kind);
                case Species.Grek: return Drum(pen, kind);
                case Species.Erisian: return Spire(pen, kind);
                case Species.Taredesiban: return Disc(pen, kind);
                default: return Module(pen, kind);
            }
        }

        static void Door(Pen pen, float z, float wide, float high, Color frame, Color light)
        {
            pen.Paint(Pen.Shade(frame, 0.35f)).Box(0f, high * 0.5f, z, wide, high, 0.18f);
            pen.Paint(frame).Box(-wide * 0.5f - 0.12f, high * 0.5f, z + 0.03f, 0.24f, high + 0.2f, 0.3f).Box(wide * 0.5f + 0.12f, high * 0.5f, z + 0.03f, 0.24f, high + 0.2f, 0.3f).Box(0f, high + 0.12f, z + 0.03f, wide + 0.48f, 0.24f, 0.34f);
            pen.Shine(light).Box(0f, high + 0.12f, z + 0.22f, wide * 0.7f, 0.08f, 0.05f);
        }

        /// <summary>Humans: it came in a box, and the box is the house.</summary>
        static float Module(Pen pen, int kind)
        {
            Color wall = Hex(0xD9D6CC), dark = Hex(0x4A505A), stripe = pen.Next() < 0.5f ? Hex(0xD9702E) : Hex(0x3F6FA8);
            if (kind == 2)
            {
                // A greenhouse: a glass vault with something growing in it
                pen.Paint(dark).Tube(new Vector3(0f, -2.4f, 0f), new Vector3(0f, 0.35f, 0f), 3.7f, 3.6f, 20);
                pen.Paint(Hex(0x9CC7B8)).Dome(new Vector3(0f, 0.3f, 0f), new Vector3(3.4f, 2.9f, 3.4f), 0f, 1f, 18, 5);
                for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3f; for (int k = 0; k < 4; k++) { float p = k * 0.392f, q = (k + 1) * 0.392f; Vector3 On(float e) => new Vector3(Mathf.Cos(a) * Mathf.Cos(e) * 3.48f, 0.3f + Mathf.Sin(e) * 2.98f, Mathf.Sin(a) * Mathf.Cos(e) * 3.48f); pen.Paint(wall).Tube(On(p), On(q), 0.07f, 0.07f, 5, false); } }
                pen.Shine(Leaf).Ring(new Vector3(0f, 0.42f, 0f), 3.45f, 3.56f, 0.06f, 30);
                pen.Paint(wall).Box(0f, 1.05f, 3.5f, 1.9f, 2.5f, 1.7f, 0.94f);
                Door(pen, 4.36f, 1.1f, 2.0f, stripe, Warm);
                return 4.6f;
            }
            float w = kind == 1 ? 8.4f : 6.2f, d = 4.6f;
            pen.Paint(dark).Box(0f, -1.1f, 0f, w + 0.3f, 2.8f, d + 0.3f);
            pen.Paint(wall).Box(0f, 1.75f, 0f, w, 2.9f, d, 0.95f);
            pen.Paint(stripe).Box(0f, 2.35f, 0f, w + 0.06f, 0.34f, d + 0.06f, 0.99f);
            foreach (int s in new[] { -1, 1 }) pen.Paint(dark).Box(s * (w * 0.5f - 0.3f), 1.75f, d * 0.5f - 0.02f, 0.4f, 2.9f, 0.3f).Box(s * (w * 0.5f - 0.3f), 1.75f, -d * 0.5f + 0.02f, 0.4f, 2.9f, 0.3f);
            pen.Paint(dark).Box(0f, 3.28f, 0f, w * 0.93f, 0.18f, d * 0.93f);
            Door(pen, d * 0.5f, 1.2f, 2.1f, stripe, Warm);
            foreach (int s in new[] { -1, 1 }) pen.Paint(dark).Box(s * (w * 0.31f), 1.7f, d * 0.5f, 1.3f, 0.85f, 0.14f).Shine(Warm).Box(s * (w * 0.31f), 1.7f, d * 0.5f + 0.08f, 1.12f, 0.66f, 0.04f);
            if (kind == 1)
            {
                // A second box on the first, turned
                pen.Paint(wall).Box(-1.5f, 4.55f, 0f, 4.4f, 2.4f, 4.0f, 0.95f).Paint(stripe).Box(-1.5f, 5.0f, 0f, 4.46f, 0.26f, 4.06f);
                pen.Shine(Warm).Box(-1.5f, 4.5f, 2.0f, 2.4f, 0.6f, 0.05f);
            }
            // The sun and the wire
            foreach (int s in new[] { -1, 1 }) { float x = kind == 1 ? 2.7f + s * 0.7f : s * 1.5f; pen.Paint(Hex(0x26406E)).Quad(new Vector3(x - 0.62f, 3.5f, 1.3f), new Vector3(x - 0.62f, 4.3f, -1.1f), new Vector3(x + 0.62f, 4.3f, -1.1f), new Vector3(x + 0.62f, 3.5f, 1.3f)); pen.Paint(dark).Tube(new Vector3(x, 3.3f, -0.8f), new Vector3(x, 4.15f, -0.8f), 0.05f, 0.05f, 5); }
            pen.Paint(dark).Tube(new Vector3(w * 0.42f, 3.2f, -d * 0.3f), new Vector3(w * 0.42f, 6.4f, -d * 0.3f), 0.05f, 0.02f, 5).Shine(Ruby).Box(w * 0.42f, 6.45f, -d * 0.3f, 0.12f, 0.12f, 0.12f);
            return w * 0.5f + 0.6f;
        }

        /// <summary>Chompy: purple stone that goes up, and gold at the top, where the Emperor could see it.</summary>
        static float Tower(Pen pen, int kind)
        {
            Color stone = Hex(0x5B3C7A), deep = Hex(0x33214A), gold = Hex(0xD8A93E);
            float r = kind == 1 ? 3.7f : 2.9f, h = kind == 1 ? 6.4f : kind == 2 ? 9.2f : 4.4f;
            if (kind == 2) r = 2.2f;
            pen.Paint(deep).Tube(new Vector3(0f, -2.6f, 0f), new Vector3(0f, 0.5f, 0f), r + 0.7f, r + 0.45f, 8);
            pen.Paint(stone).Tube(new Vector3(0f, 0.4f, 0f), new Vector3(0f, h, 0f), r, r * 0.78f, 8);
            for (int i = 1; i <= (kind == 2 ? 3 : 2); i++) { float y = h * i / (kind == 2 ? 3.4f : 2.4f), at = Mathf.Lerp(r, r * 0.78f, y / h); pen.Paint(gold).Tube(new Vector3(0f, y - 0.13f, 0f), new Vector3(0f, y + 0.13f, 0f), at + 0.14f, at + 0.14f, 8); }
            // The roof: a cap that swings out and ends in a point
            float top = r * 0.78f;
            pen.Paint(gold).Tube(new Vector3(0f, h, 0f), new Vector3(0f, h + 0.35f, 0f), top + 0.55f, top + 0.42f, 8).Tube(new Vector3(0f, h + 0.35f, 0f), new Vector3(0f, h + 1.7f, 0f), top + 0.42f, 0.55f, 8, false).Tube(new Vector3(0f, h + 1.7f, 0f), new Vector3(0f, h + 3.4f, 0f), 0.55f, 0.03f, 8, false);
            pen.Shine(Ruby).Box(0f, h + 3.5f, 0f, 0.16f, 0.3f, 0.16f);
            for (int i = 0; i < 8; i++)
            {
                float a = (i + 0.5f) * Mathf.PI / 4f;
                Vector3 out_ = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), low = out_ * (r + 0.28f), high = out_ * (top + 0.24f);
                pen.Paint(deep).Tube(low + new Vector3(0f, 0.3f, 0f), high + new Vector3(0f, h, 0f), 0.24f, 0.13f, 5);
            }
            foreach (int i in new[] { 2, 6, 4 }) { float a = i * Mathf.PI / 4f, y = h * 0.62f, at = Mathf.Lerp(r, top, 0.62f) * 0.95f; pen.Shine(Sun).Box(Mathf.Sin(a) * at, y, Mathf.Cos(a) * at, i == 4 ? 0.5f : 0.1f, 1.0f, i == 4 ? 0.1f : 0.5f); }
            pen.Paint(deep).Box(0f, 1.25f, r * 0.96f, 2.3f, 2.9f, 0.9f, 0.9f);
            Door(pen, r * 0.96f + 0.46f, 1.2f, 2.15f, gold, Ruby);
            return r + 0.9f;
        }

        /// <summary>Grek: a drum of stones, a dome of green glass, and moss wherever it likes to grow.</summary>
        static float Drum(Pen pen, int kind)
        {
            Color stone = Hex(0x8C8672), dark = Hex(0x57523F), moss = Hex(0x5E7A3A), glass = Hex(0x4FAF7C);
            if (kind == 2)
            {
                // The stones they ask before they build
                pen.Paint(dark).Tube(new Vector3(0f, -1.6f, 0f), new Vector3(0f, 0.16f, 0f), 3.4f, 3.2f, 16);
                for (int i = 0; i < 5; i++)
                {
                    float a = (i + 0.5f) * Mathf.PI * 0.4f, high = 2.2f + 1.5f * pen.Next();
                    var at = new Vector3(Mathf.Sin(a) * 2.5f, 0f, Mathf.Cos(a) * 2.5f);
                    pen.Paint(stone).Box(at + new Vector3(0f, high * 0.5f, 0f), new Vector3(0.8f, high, 0.62f), 0.72f).Paint(moss).Box(at + new Vector3(0f, high + 0.02f, 0f), new Vector3(0.62f, 0.12f, 0.5f), 0.8f);
                    pen.Shine(Leaf).Box(at * 0.86f + new Vector3(0f, high * 0.55f, 0f), new Vector3(0.12f, 0.5f, 0.12f));
                }
                pen.Paint(dark).Tube(Vector3.zero, new Vector3(0f, 0.7f, 0f), 0.75f, 0.6f, 9).Shine(Leaf).Ring(new Vector3(0f, 0.74f, 0f), 0.3f, 0.5f, 0.06f, 16);
                return 3.6f;
            }
            float r = kind == 1 ? 4.5f : 3.4f, h = kind == 1 ? 3.0f : 2.5f;
            pen.Paint(dark).Tube(new Vector3(0f, -2.4f, 0f), new Vector3(0f, 0.3f, 0f), r + 0.5f, r + 0.35f, 14);
            // In courses, each a little out of line with the one below
            for (int k = 0; k < 4; k++) { float y0 = 0.2f + (h - 0.2f) * k / 4f, y1 = 0.2f + (h - 0.2f) * (k + 1) / 4f, off = (pen.Next() - 0.5f) * 0.14f; pen.Paint(Pen.Shade(stone, 0.82f + 0.24f * pen.Next())).Tube(new Vector3(off, y0, -off), new Vector3(off, y1 - 0.03f, -off), r - 0.05f * k, r - 0.05f * k - 0.05f, 14); }
            pen.Paint(moss).Tube(new Vector3(0f, h, 0f), new Vector3(0f, h + 0.22f, 0f), r + 0.12f, r - 0.1f, 14);
            pen.Paint(glass).Dome(new Vector3(0f, h + 0.15f, 0f), new Vector3(r * 0.86f, r * 0.62f, r * 0.86f), 0f, 1f, 16, 5);
            pen.Shine(Leaf).Ring(new Vector3(0f, h + 0.3f, 0f), r * 0.87f, r * 0.87f + 0.1f, 0.08f, 28);
            for (int i = 0; i < 7; i++) { float a = i * 0.9f + 0.7f; if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 0f)) < 28f) continue; pen.Paint(Color.Lerp(moss, dark, pen.Next() * 0.5f)).Boulder(new Vector3(Mathf.Sin(a) * (r + 0.4f), 0.1f, Mathf.Cos(a) * (r + 0.4f)), new Vector3(0.7f + pen.Next() * 0.6f, 0.5f + pen.Next() * 0.4f, 0.7f), 0.25f); }
            pen.Paint(stone).Box(0f, 1.25f, r - 0.1f, 2.5f, 2.6f, 1.1f, 0.9f).Paint(moss).Box(0f, 2.62f, r - 0.1f, 2.5f, 0.16f, 1.2f);
            Door(pen, r + 0.46f, 1.25f, 2.0f, dark, Leaf);
            return r + 0.9f;
        }

        /// <summary>Erisians: cut and not built, pale, and with nothing in the windows that anybody could see.</summary>
        static float Spire(Pen pen, int kind)
        {
            Color ice = Hex(0xCFE3EE), pale = Hex(0xE9F2F6), deep = Hex(0x7FA5BD);
            int many = kind == 1 ? 7 : kind == 2 ? 3 : 5;
            float r = kind == 1 ? 3.4f : kind == 2 ? 1.9f : 2.7f, h = kind == 1 ? 7.5f : kind == 2 ? 10.5f : 5.6f;
            pen.Paint(deep).Tube(new Vector3(0f, -2.4f, 0f), new Vector3(0f, 0.25f, 0f), r + 0.7f, r + 0.5f, 6);
            pen.Paint(pale).Tube(new Vector3(0f, 0.2f, 0f), new Vector3(0f, h * 0.55f, 0f), r * 0.86f, r * 0.62f, 6);
            pen.Paint(ice).Tube(new Vector3(0f, h * 0.55f, 0f), new Vector3(0f, h, 0f), r * 0.62f, 0.05f, 6, false);
            for (int i = 0; i < many; i++)
            {
                float a = (i + 0.5f) / many * Mathf.PI * 2f;
                if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 0f)) < 24f) continue;
                var out_ = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                pen.Paint(Color.Lerp(ice, deep, pen.Next() * 0.45f)).Crystal(out_ * r * 0.9f + new Vector3(0f, -0.6f, 0f), (Vector3.up + out_ * 0.24f).normalized, 0.5f + 0.4f * pen.Next(), h * (0.45f + 0.35f * pen.Next()));
            }
            pen.Shine(Ice).Ring(new Vector3(0f, h * 0.55f, 0f), r * 0.63f, r * 0.63f + 0.08f, 0.07f, 24).Box(0f, h * 0.36f, r * 0.68f, 0.14f, 1.3f, 0.12f);
            pen.Paint(pale).Box(0f, 1.25f, r * 0.72f, 1.9f, 2.7f, 1.0f, 0.72f);
            Door(pen, r * 0.72f + 0.52f, 0.95f, 2.1f, deep, Ice);
            return r + 0.9f;
        }

        /// <summary>Taredesibans: discs of slate that lean to the sky, with the ring of the Republic over the door.</summary>
        static float Disc(Pen pen, int kind)
        {
            Color slate = Hex(0x566072), dark = Hex(0x2E3542), silver = Hex(0xB9C4D2);
            float r = kind == 1 ? 4.6f : kind == 2 ? 2.4f : 3.6f, h = kind == 2 ? 5.6f : 2.5f;
            pen.Paint(dark).Tube(new Vector3(0f, -2.4f, 0f), new Vector3(0f, 0.3f, 0f), r * 0.86f, r * 0.8f, 20);
            pen.Paint(slate).Tube(new Vector3(0f, 0.25f, 0f), new Vector3(0f, h, 0f), r * 0.74f, r * 0.7f, 20);
            void Roof(float y, float wide, float lean)
            {
                var (o, x, up, z) = pen.Frame;
                pen.Within(new Vector3(0f, y, 0f), Quaternion.Euler(lean, 0f, 0f) * Vector3.right, Quaternion.Euler(lean, 0f, 0f) * Vector3.up, Quaternion.Euler(lean, 0f, 0f) * Vector3.forward);
                pen.Paint(dark).Tube(new Vector3(0f, -0.3f, 0f), Vector3.zero, wide * 0.8f, wide, 24).Paint(slate).Dome(Vector3.zero, new Vector3(wide, wide * 0.24f, wide), 0f, 1f, 24, 4);
                pen.Shine(Blue).Ring(new Vector3(0f, 0.02f, 0f), wide, wide + 0.09f, 0.07f, 36);
                pen.Frame = (o, x, up, z);
            }
            Roof(h + 0.1f, r * 1.04f, -7f);
            if (kind == 1) { pen.Paint(silver).Tube(new Vector3(0f, h + 0.9f, -0.5f), new Vector3(0f, h + 2.3f, -0.5f), r * 0.40f, r * 0.36f, 18); Roof(h + 2.4f, r * 0.62f, -11f); }
            if (kind == 2) Roof(h * 0.55f, r * 1.25f, 0f);
            for (int i = 1; i < 8; i++) { float a = i * Mathf.PI / 4f; pen.Paint(silver).Box(Mathf.Sin(a) * r * 0.74f, h * 0.5f, Mathf.Cos(a) * r * 0.74f, 0.22f, h, 0.22f); }
            pen.Paint(slate).Box(0f, 1.2f, r * 0.78f, 2.1f, 2.5f, 0.9f, 0.94f);
            Door(pen, r * 0.78f + 0.46f, 1.15f, 2.05f, silver, Blue);
            // The ring over it
            pen.Within(new Vector3(0f, 3.0f, r * 0.78f + 0.4f), Vector3.right, Vector3.forward, Vector3.down).Shine(Blue).Ring(Vector3.zero, 0.42f, 0.54f, 0.06f, 24);
            return r * 1.04f + 0.5f;
        }

        /// <summary>What stands in the middle of a town, where everybody meets.</summary>
        public static void Middle(Pen pen, Species people)
        {
            Color stone = people switch { Species.Chompy => Hex(0x33214A), Species.Grek => Hex(0x7A745F), Species.Erisian => Hex(0xBFD6E2), Species.Taredesiban => Hex(0x4B5567), _ => Hex(0x6A7078) };
            pen.Paint(Pen.Shade(stone, 0.8f)).Tube(new Vector3(0f, -2.2f, 0f), new Vector3(0f, 0.12f, 0f), 2.9f, 2.8f, 24).Paint(stone).Tube(new Vector3(0f, 0.1f, 0f), new Vector3(0f, 0.42f, 0f), 1.5f, 1.4f, 24);
            switch (people)
            {
                case Species.Chompy:
                    pen.Paint(stone).Box(0f, 2.6f, 0f, 1.1f, 4.4f, 1.1f, 0.45f).Paint(Hex(0xD8A93E)).Box(0f, 5.0f, 0f, 0.7f, 0.7f, 0.7f, 0.1f).Shine(Ruby).Box(0f, 1.9f, 0f, 1.16f, 0.1f, 1.16f);
                    break;
                case Species.Grek:
                    pen.Paint(stone).Box(0f, 1.9f, 0f, 1.2f, 3.2f, 0.8f, 0.7f).Paint(Hex(0x5E7A3A)).Box(0f, 3.52f, 0f, 0.9f, 0.16f, 0.62f).Shine(Leaf).Box(0f, 1.5f, 0.42f, 0.70f, 0.10f, 0.06f).Box(0f, 1.9f, 0.40f, 0.52f, 0.10f, 0.06f).Box(0f, 2.3f, 0.38f, 0.36f, 0.10f, 0.06f).Box(0f, 2.7f, 0.36f, 0.20f, 0.10f, 0.06f);
                    break;
                case Species.Erisian:
                    pen.Paint(Hex(0xE9F2F6)).Crystal(new Vector3(0f, 0.2f, 0f), Vector3.up, 0.7f, 5.2f).Crystal(new Vector3(0.5f, 0.2f, 0.2f), new Vector3(0.3f, 1f, 0.1f).normalized, 0.35f, 2.4f).Shine(Ice).Ring(new Vector3(0f, 0.46f, 0f), 1.1f, 1.22f, 0.06f, 24);
                    break;
                case Species.Taredesiban:
                    pen.Paint(Hex(0xB9C4D2)).Tube(new Vector3(0f, 0.4f, 0f), new Vector3(0f, 2.4f, 0f), 0.22f, 0.14f, 10).Shine(Blue).Ring(new Vector3(0f, 2.9f, 0f), 0.9f, 1.05f, 0.1f, 36).Ring(new Vector3(0f, 3.4f, 0f), 0.5f, 0.6f, 0.08f, 28);
                    break;
                default:
                    pen.Paint(Hex(0x8A9099)).Tube(new Vector3(0f, 0.4f, 0f), new Vector3(0f, 6.6f, 0f), 0.12f, 0.06f, 8).Box(0.75f, 5.7f, 0f, 1.4f, 0.8f, 0.04f).Paint(Hex(0xD9702E)).Box(0.75f, 5.5f, 0.03f, 1.4f, 0.2f, 0.02f).Shine(Warm).Box(0f, 6.7f, 0f, 0.2f, 0.2f, 0.2f);
                    break;
            }
        }

        /// <summary>The colour of their lamps.</summary>
        public static Color Lamp(Species people) => people switch { Species.Chompy => Sun, Species.Grek => Leaf, Species.Erisian => Ice, Species.Taredesiban => Blue, _ => Warm };

        /// <summary>A post with a light on it.</summary>
        public static void Post(Pen pen, Species people)
        {
            pen.Paint(Hex(0x3A4048)).Tube(new Vector3(0f, -1.4f, 0f), new Vector3(0f, 2.7f, 0f), 0.08f, 0.05f, 6).Shine(Lamp(people)).Box(0f, 2.8f, 0f, 0.22f, 0.3f, 0.22f);
        }
    }
}
