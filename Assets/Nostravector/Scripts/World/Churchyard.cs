using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The churchyard of Uxbridge, a short walk west of New London, where the Williams family comes from: a small church of flint, a gate with a
    /// roof of its own, and the old stones of the village. x points east and z north. Once the two years are over one of them is new: the one
    /// where Josiah Williams II stands (Ferry/Graveside.cs).
    /// </summary>
    public static class Churchyard
    {
        public const string Id = "churchyard";
        /// <summary>The stone of his father, on the quiet side; where the son stands before it; and the gate.</summary>
        public static readonly Vector2 Stone = new Vector2(13f, 3.2f), Son = new Vector2(13.15f, 0.75f), Gate = new Vector2(-4f, -17f);
        /// <summary>The occupation is over, and it has taken him. Says the save, before the place is built.</summary>
        public static bool Taken;

        const float East = 21f, North = 17f;
        static readonly Color Flint = Mason.Hex(0x7C7A74), Pale = Mason.Hex(0xA9A498), Slate = Mason.Hex(0x474C55), Oak = Mason.Hex(0x5A4431), Gravel = Mason.Hex(0x9A9080), Yew = Mason.Hex(0x2C4630), Leaf = Mason.Hex(0x5C7A3C);

        public static void Build(Mason m)
        {
            m.Go(0f, 0f);
            Wall(m);
            Paths(m);
            Church(m);
            Stones(m);
            m.Go(0f, 0f);
            m.Tree(17.6f, 8.2f, 1.25f, Leaf).Tree(-16.5f, 11f, 1.05f, Yew).Tree(-17.5f, -1.5f, 0.85f, Yew).Tree(9f, 13f, 0.95f, Yew);
            m.Bench(17.6f, -0.6f, -90f);
            if (Taken) Father(m);
        }

        static void Wall(Mason m)
        {
            void Along(float x, float z, float w, float d) { m.Paint(Pen.Shade(Flint, m.Luck(0.93f, 1.05f))).Box(x, -0.6f, z, w, 1.5f, d); m.Paint(Pale).Trim(x, 0.9f, z, w + 0.14f, 0.12f, d + 0.14f, 0.92f); }
            float left = Gate.x - 1.3f, right = Gate.x + 1.3f;
            Along((left - East) * 0.5f, -North, left + East, 0.45f); Along((right + East) * 0.5f, -North, East - right, 0.45f);
            Along(0f, North, East * 2f, 0.45f); Along(-East, 0f, 0.45f, North * 2f); Along(East, 0f, 0.45f, North * 2f);

            // The gate: four posts of oak under a roof, and nobody has shut it in years
            m.Paint(Oak);
            foreach (float x in new[] { -1.3f, 1.3f }) foreach (float z in new[] { -0.95f, 0.95f }) m.Box(Gate.x + x, -0.2f, Gate.y + z, 0.2f, 2.6f, 0.2f);
            m.Trim(Gate.x, 2.3f, Gate.y - 0.95f, 2.9f, 0.2f, 0.2f).Trim(Gate.x, 2.3f, Gate.y + 0.95f, 2.9f, 0.2f, 0.2f);
            m.Paint(Slate).Roof(Gate.x, 2.5f, Gate.y, 3.7f, 3.1f, 1.15f, 0.75f);
            m.Sign(Gate.x, 1.92f, Gate.y - 1.02f, 2.3f, 0.34f, "ALL SOULS UXBRIDGE", Oak, Mason.Hex(0xE8DEC4), 0.13f);
            foreach (float s in new[] { -1f, 1f }) { m.Go(Gate.x + s * 1.1f, Gate.y + 0.95f, s * 78f); m.Paint(Pen.Shade(Oak, 1.2f)); for (int i = 0; i < 5; i++) m.Trim(s * -0.12f - s * i * 0.2f, 0.12f, 0f, 0.09f, 1.0f, 0.05f); m.Trim(s * -0.52f, 0.95f, 0f, 1.05f, 0.09f, 0.07f).Trim(s * -0.52f, 0.3f, 0f, 1.05f, 0.09f, 0.07f); }
            m.Go(0f, 0f);
        }

        static void Paths(Mason m)
        {
            m.Paint(Gravel).Sheet(Gate.x, -10.4f, 1.9f, 21f, 0.05f);
            m.Paint(Pen.Shade(Gravel, 0.92f)).Sheet(4.4f, -0.9f, 15f, 0.95f, 0.045f);
            m.Lamp(Gate.x - 1.9f, -13.6f);
        }

        /// <summary>One room under a steep roof, and a short tower that is older than the rest.</summary>
        static void Church(Mason m)
        {
            m.Go(Gate.x, 5.6f).Keep(8f, 18f, 0f, 2f);
            m.Paint(Flint).Box(0f, -0.5f, 0f, 6f, 4f, 9.6f);
            m.Paint(Slate).Roof(0f, 3.5f, 0f, 6.9f, 10.4f, 3.3f, 0.98f);
            m.Paint(Pale);
            foreach (float s in new[] { -1f, 1f })
            {
                // Buttresses, and tall windows between them
                foreach (float z in new[] { -4.4f, -1.5f, 1.5f, 4.4f }) { m.Paint(Pale).Box(s * 3.2f, -0.4f, z, 0.5f, 2.9f, 0.5f, 0.7f); }
                foreach (float z in new[] { -2.95f, 0f, 2.95f })
                {
                    m.Paint(Pale).Trim(s * 3.02f, 0.95f, z, 0.1f, 1.95f, 1.0f);
                    m.Shine(Mason.WarmWindow).Trim(s * 3.05f, 1.05f, z, 0.1f, 1.7f, 0.74f);
                    m.Paint(Slate).Trim(s * 3.08f, 1.05f, z, 0.1f, 1.7f, 0.06f).Trim(s * 3.08f, 1.85f, z, 0.1f, 0.06f, 0.74f);
                }
            }
            // The door, and a cross of stone above it
            m.Paint(Pale).Trim(0f, 0f, -4.82f, 1.9f, 2.6f, 0.16f);
            m.Paint(Pen.Shade(Oak, 0.85f)).Trim(0f, 0f, -4.88f, 1.4f, 2.25f, 0.16f);
            m.Paint(Mason.Hex(0x2B2B2E)).Trim(0f, 0.5f, -4.97f, 1.3f, 0.07f, 0.03f).Trim(0f, 1.65f, -4.97f, 1.3f, 0.07f, 0.03f).Trim(0.45f, 1.05f, -4.98f, 0.09f, 0.14f, 0.05f);
            m.Paint(Pale).Trim(0f, 6.7f, -5.0f, 0.13f, 0.95f, 0.13f).Trim(0f, 7.18f, -5.0f, 0.55f, 0.13f, 0.13f);
            // The tower
            m.Paint(Pen.Shade(Flint, 0.9f)).Box(0f, -0.5f, 6.5f, 3.6f, 8.6f, 3.6f);
            m.Paint(Pale).Trim(0f, 5.0f, 6.5f, 3.8f, 0.16f, 3.8f).Trim(0f, 8.0f, 6.5f, 3.9f, 0.2f, 3.9f);
            foreach (float x in new[] { -1.65f, 1.65f }) foreach (float z in new[] { -1.65f, 1.65f }) m.Trim(x, 8.2f, 6.5f + z, 0.45f, 0.6f, 0.45f);
            m.Paint(Mason.Hex(0x22242A)); foreach (float s in new[] { -1f, 1f }) m.Trim(s * 1.8f, 5.7f, 6.5f, 0.06f, 1.5f, 0.8f).Trim(0f, 5.7f, 6.5f + s * 1.8f, 0.8f, 1.5f, 0.06f);
            m.Paint(Slate).Roof(0f, 8.2f, 6.5f, 3.2f, 3.2f, 1.7f, 0.02f);
            m.Go(0f, 0f);
        }

        /// <summary>Nobody can read most of them any more.</summary>
        static void Stones(Mason m)
        {
            foreach (float z in new[] { -4.4f, -8.4f, -12.4f })
                for (float x = -18.6f; x < 19.5f; x += 2.75f)
                {
                    if (Mathf.Abs(x - Gate.x) < 2.2f || m.Luck() < 0.22f) continue;
                    Old(m, x + m.Luck(-0.25f, 0.25f), z + m.Luck(-0.3f, 0.3f));
                }
            foreach (var (x, z) in new[] { (4.6f, 4.0f), (7.3f, 3.6f), (4.9f, 8.3f), (13.6f, 10.4f), (-13.4f, 4.4f), (-10.8f, 8.2f), (-14f, 7.8f) }) Old(m, x, z);
            m.Go(0f, 0f);
        }

        static void Old(Mason m, float x, float z)
        {
            m.Go(x, z, m.Luck(-7f, 7f));
            var tone = Pen.Shade(Pale, m.Luck(0.62f, 0.92f));
            float w = m.Luck(0.55f, 0.8f), h = m.Luck(0.55f, 0.95f);
            if (m.Luck() < 0.2f)
            {
                // A cross on two steps
                m.Paint(tone).Box(0f, -0.2f, 0f, 0.8f, 0.4f, 0.6f).Trim(0f, 0.2f, 0f, 0.5f, 0.16f, 0.4f).Trim(0f, 0.36f, 0f, 0.14f, h + 0.25f, 0.12f).Trim(0f, 0.3f + h * 0.75f, 0f, 0.56f, 0.14f, 0.12f);
                return;
            }
            Slab(m, tone, w, h, 0.13f);
            m.Paint(Pen.Shade(tone, 0.72f));
            for (int i = 0; i < 3; i++) m.Trim(0f, h * (0.88f - i * 0.2f), -0.068f, w * m.Luck(0.4f, 0.68f), 0.025f, 0.006f);
        }

        /// <summary>A headstone with a round top. h is where it begins to be round.</summary>
        static void Slab(Mason m, Color tone, float w, float h, float thick)
        {
            m.Paint(tone).Trim(0f, -0.2f, 0f, w, h + 0.2f, thick);
            m.pen.Tube(new Vector3(0f, h, -thick * 0.5f), new Vector3(0f, h, thick * 0.5f), w * 0.5f, w * 0.5f, 22);
            m.Block(0f, 0f, 0f, w, h + w * 0.45f, thick);
        }

        /// <summary>Plain, grey and new, and somebody keeps the grass short.</summary>
        static void Father(Mason m)
        {
            m.Go(Stone.x, Stone.y);
            var grey = Mason.Hex(0xB4B6B8);
            m.Paint(Pen.Shade(grey, 0.86f)).Box(0f, -0.1f, 0f, 1.24f, 0.24f, 0.42f);
            m.Go(Stone.x, Stone.y, 0f, 0.14f);
            Slab(m, grey, 1.02f, 0.62f, 0.16f);
            m.Paint(Mason.Hex(0x33363B));
            foreach (var (text, y, letter) in new[] { ("JOSIAH WILLIAMS", 0.80f, 0.066f), ("BELOVED FATHER", 0.63f, 0.050f), ("TAKEN BY TERRA IMPERIA", 0.40f, 0.043f), ("DURING THE OCCUPATION OF EARTH", 0.30f, 0.034f) })
                m.pen.Write(text, new Vector3(0f, y, -0.084f), letter);
            m.Go(Stone.x, Stone.y);
            m.Paint(Mason.Hex(0x5E7B3E)).Trim(0f, -0.05f, -1.2f, 0.86f, 0.15f, 1.7f, 0.82f);
            m.Paint(Pen.Shade(grey, 0.7f)).Trim(-0.5f, -0.05f, -1.2f, 0.07f, 0.13f, 1.8f).Trim(0.5f, -0.05f, -1.2f, 0.07f, 0.13f, 1.8f).Trim(0f, -0.05f, -2.08f, 1.07f, 0.13f, 0.07f);

            // Three flowers, from the last time he remembered to bring any
            Color white = Mason.Hex(0xE9E4DA), yellow = Mason.Hex(0xE2B93B);
            foreach (var (x, lean, petal) in new[] { (-0.20f, -0.10f, white), (0.02f, 0.03f, yellow), (0.22f, 0.12f, white) })
            {
                Vector3 foot = new Vector3(x, 0.10f, -0.52f), head = new Vector3(x + lean, 0.24f, -0.27f);
                m.Paint(Mason.Hex(0x4C6B34)).Bar(foot, head, 0.008f, 4);
                m.Paint(petal);
                m.pen.Dome(head, new Vector3(0.055f, 0.032f, 0.055f), -1f, 1f, 8, 4);
                m.Paint(Mason.Hex(0xA9792A));
                m.pen.Dome(head + new Vector3(0f, 0.022f, 0f), new Vector3(0.02f, 0.016f, 0.02f), -1f, 1f, 6, 3);
            }
        }
    }
}
