using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>The seven wonders, and the one that is left of the old seven. x is east, z is north, in metres.</summary>
    public static class Marvels
    {
        static Color Hex(int rgb) => Mason.Hex(rgb);
        static readonly Color Leaf = Hex(0x4F7A3C), Marble = Hex(0xF1EEE6), Bronze = Hex(0x6B5A3E);

        /// <summary>A board that says what this is.</summary>
        static void Board(Mason m, float x, float z, float way, params string[] lines)
        {
            m.Go(x, z, way).Keep(4f, 2f);
            m.Paint(Hex(0x4A3A2C)).Box(-1.5f, 0f, 0f, 0.14f, 1.1f, 0.14f).Box(1.5f, 0f, 0f, 0.14f, 1.1f, 0.14f).Box(0f, 1f, 0f, 3.4f, 1.3f, 0.12f);
            for (int i = 0; i < lines.Length; i++) { m.Paint(Hex(i == 0 ? 0xF4DFA6 : 0xE6E0D2)); m.pen.Write(lines[i], new Vector3(0f, 2.02f - i * 0.32f, -0.08f), i == 0 ? 0.24f : 0.17f); }
        }

        static void Torch(Mason m, float x, float z, float h = 1.8f)
        {
            m.Go(x, z); m.Paint(Hex(0x3E3329)).Column(0f, 0f, 0f, 0.09f, h, 0.13f, 6);
            m.Shine(Hex(0xFF9A3C)); m.pen.Dome(new Vector3(0f, h + 0.15f, 0f), new Vector3(0.17f, 0.3f, 0.17f), -0.7f, 1f, 7, 4);
            m.lamps.Add((new Vector3(x, m.Ground(x, z) + h + 0.4f, z), new Color(1f, 0.62f, 0.3f)));
        }

        // ============================================================ the Colosseum

        /// <summary>You stand in the arena; the outer wall is whole on the north side only.</summary>
        public static void Colosseum(Mason m)
        {
            Color stone = Hex(0xCDB894), dark = Hex(0xB39C77), sand = Hex(0xD9C08E);
            m.Go(0f, 0f).Paint(Hex(0xA9A08C)).Disc(0f, 0f, 74f, 0.06f, 44);
            const int Bays = 44;
            // Quarter turns are kept open: these are the gates.
            bool Gate(int i) => i % (Bays / 4) == 0;
            float Rx(float t) => Mathf.Lerp(23f, 46f, t);
            float Rz(float t) => Mathf.Lerp(16f, 38f, t);
            Vector3 P(float a, float t, float y) => new Vector3(Mathf.Cos(a) * Rx(t), y, Mathf.Sin(a) * Rz(t));
            for (int i = 0; i < 48; i++) { float a = i * Mathf.PI / 24f, b = (i + 1) * Mathf.PI / 24f; m.Paint(sand); m.pen.Triangle(new Vector3(0f, 0.12f, 0f), P(b, 0f, 0.12f), P(a, 0f, 0.12f)); }
            for (int i = 0; i < Bays; i++)
            {
                float a = i * Mathf.PI * 2f / Bays, half = Mathf.PI / Bays;
                bool gate = Gate(i);
                // The seats, seven rows of them, with the odd one missing
                for (int k = 0; k < 7; k++)
                {
                    float t = 0.02f + k * 0.092f, t1 = t + 0.096f, y = 2.4f + k * 1.7f;
                    if (gate && k < 5 || k > 3 && m.Luck() < 0.22f) continue;
                    var mid = P(a, (t + t1) * 0.5f, 0f);
                    // Square to the ellipse, not to its middle.
                    float way = Mathf.Atan2(Mathf.Cos(a) * Rz(t), Mathf.Sin(a) * Rx(t)) * Mathf.Rad2Deg, wide = (P(a + half, t1, 0f) - P(a - half, t1, 0f)).magnitude * 1.01f;
                    m.Go(mid.x, mid.z, way).Paint(Pen.Shade(k == 0 ? Marble : stone, 0.86f + 0.05f * ((i + k) % 3))).Box(0f, gate ? 7.5f : 0f, 0f, wide, gate ? y - 7.5f : y, 2.35f);
                }
                // The outer ring: arches over arches
                bool whole = Mathf.Sin(a) > -0.15f;
                int storeys = whole ? 4 : 2;
                for (int ring = 0; ring < 2; ring++)
                {
                    float t = ring == 0 ? 0.80f : 1f;
                    if (ring == 1 && !whole && (i % 7) < 3) continue;
                    var at = P(a, t, 0f);
                    float way = Mathf.Atan2(-Mathf.Cos(a) * Rz(t), -Mathf.Sin(a) * Rx(t)) * Mathf.Rad2Deg, wide = (P(a + half, t, 0f) - P(a - half, t, 0f)).magnitude * 1.02f;
                    m.Go(at.x, at.z, way);
                    int most = ring == 0 ? Mathf.Min(storeys, 2) : storeys;
                    for (int s = 0; s < Mathf.Min(most, 3); s++)
                    {
                        float y = s * 8.6f;
                        m.Paint(Pen.Shade(ring == 0 ? dark : stone, 0.94f + 0.05f * (i % 3)));
                        m.Arch(0f, y, 0f, wide, 8.6f, 2.4f, wide * 0.62f, 6.4f, s == 0 && !gate || s == 0);
                        if (m.plain) continue;
                        m.Paint(Pen.Shade(stone, 1.08f)).Trim(0f, y + 8.1f, 0f, wide, 0.5f, 3f);
                        if (ring == 1) m.pen.Tube(new Vector3(wide * 0.5f, y, -1.35f), new Vector3(wide * 0.5f, y + 8.1f, -1.35f), 0.34f, 0.28f, 6);
                    }
                    if (ring == 1 && most == 4)
                    {
                        m.Paint(Pen.Shade(stone, 0.98f)).Trim(0f, 25.8f, 0f, wide, 7.6f, 2f).Paint(Pen.Shade(stone, 1.08f)).Trim(0f, 33.2f, 0f, wide, 0.7f, 2.8f);
                        if ((i & 1) == 0) m.Paint(Hex(0x4A4034)).Trim(0f, 28.6f, 0f, 1.2f, 1.7f, 2.05f);
                    }
                }
            }
            // The cellars under half of the arena's floor show where the boards are gone
            m.Go(0f, 6.5f); m.Paint(Hex(0x8F7C5E)); for (int i = 0; i < 6; i++) m.Box(-10f + i * 4f, 0f, 0f, 0.6f, 0.7f, 5f);
            Fallen(m, stone);
            // The arch of Constantine and the umbrella pines
            m.Go(-62f, -46f, 40f).Keep(18f, 10f); m.Paint(Marble).Arch(0f, 0f, 0f, 9f, 13f, 5f, 4.6f, 8f).Arch(-6.5f, 0f, 0f, 5f, 13f, 5f, 2.2f, 5f).Arch(6.5f, 0f, 0f, 5f, 13f, 5f, 2.2f, 5f).Box(0f, 13f, 0f, 18.4f, 3.4f, 5.4f); m.Paint(Hex(0xD9B98C)); foreach (float x in new[] { -8.4f, -3.7f, 3.7f, 8.4f }) m.Column(x, 0f, -3f, 0.4f, 11.6f, 0.34f, 8);
            for (int i = 0; i < 22; i++) { float a = i * 0.91f, r = m.Luck(60f, 88f); m.Go(Mathf.Cos(a) * r, Mathf.Sin(a) * r); if (!m.Free(new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r), 3f)) continue; float h = m.Luck(7f, 10f); m.Paint(Hex(0x6B4F3A)).Column(0f, 0f, 0f, 0.3f, h, 0.2f, 6); m.Paint(Hex(0x3F6535)); m.pen.Dome(new Vector3(0f, h - 0.6f, 0f), new Vector3(3.9f, 2f, 3.9f), -0.2f, 1f, 10, 4); }
            Board(m, 12f, -58f, 0f, "THE COLOSSEUM", "ROME  80 AD", "FIFTY THOUSAND SEATS");
            foreach (var (x, z) in new[] { (18f, 0f), (-18f, 0f), (0f, 12f), (9f, -11f), (-9f, -11f) }) Torch(m, x, z);
            m.Go(0f, 0f); m.Haunt(0f, 0f, 9f); m.Haunt(-10f, 4f, 5f); m.Haunt(0f, -56f, 9f); m.Haunt(58f, 0f, 8f); m.Haunt(-52f, -44f, 6f);
        }

        static void Fallen(Mason m, Color stone)
        {
            for (int i = 0; i < 18; i++) { float a = Mathf.PI * (1.1f + i * 0.045f), r = m.Luck(50f, 60f); if (Mathf.Abs(Mathf.Cos(a)) < 0.14f) continue; m.Go(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.86f, m.Luck(0f, 90f)); m.Paint(Pen.Shade(stone, m.Luck(0.8f, 1f))); if ((i & 3) == 0) { m.pen.Tube(new Vector3(-1.3f, 0.4f, 0f), new Vector3(1.3f, 0.4f, 0f), 0.45f, 0.45f, 10); m.Block(0f, 0f, 0f, 2.6f, 0.8f, 0.9f); } else m.Box(0f, -0.1f, 0f, m.Luck(0.9f, 2.2f), m.Luck(0.5f, 1.1f), m.Luck(0.8f, 1.6f)); }
        }

        // ============================================================ the Taj Mahal

        public static void Taj(Mason m)
        {
            Color red = Hex(0xA85A44), path = Hex(0xC9A58C), pool = Hex(0x2F7E9E);
            m.Go(0f, 0f).Paint(path).Disc(0f, 0f, 17f, 0.12f, 32).Paint(Marble).Disc(0f, 0f, 17f, 0.14f, 32, 16f);
            foreach (var (z, d) in new[] { (-54f, 68f), (27f, 16f) }) { m.Go(0f, z); m.Pool(0f, 0f, 6f, d, Marble, 0.36f); foreach (int s in new[] { -1, 1 }) m.Paint(path).Sheet(s * 7f, 0f, 6f, d + 4f, 0.1f); for (float k = -d * 0.5f + 3f; k < d * 0.5f; k += 6f) { foreach (int s in new[] { -1, 1 }) { m.Paint(Hex(0x2E5233)); m.pen.Tube(new Vector3(s * 11.5f, 0.4f, k), new Vector3(s * 11.5f, 5.4f, k), 0.85f, 0.04f, 8, false); m.Paint(Hex(0x54402F)).Column(s * 11.5f, 0f, k, 0.12f, 0.6f, -1f, 5); } m.Paint(Hex(0xD5EEF7)).Bar(new Vector3(0f, 0.2f, k), new Vector3(0f, 1.2f, k), 0.04f, 4); } }
            foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { -52f, 24f }) { m.Go(s * 42f, z); m.Paint(Hex(0x588640)).Sheet(0f, 0f, 46f, z < 0f ? 66f : 14f, 0.08f); for (int i = 0; i < (z < 0f ? 15 : 3); i++) { m.Go(s * 42f, z); m.Tree(-16f + i % 3 * 16f, z < 0f ? -26f + i / 3 * 13f : 0f, m.Luck(0.9f, 1.2f), Leaf); } }
            m.Go(0f, 0f); foreach (int s in new[] { -1, 1 }) m.Paint(path).Sheet(s * 45f, 0f, 60f, 6f, 0.1f);

            foreach (int s in new[] { -1, 1 }) m.Paint(Hex(0x7A9150)).Sheet(s * 42f, -26f, 76f, 128f, 0.05f);

            // The platform with its four minarets
            m.Go(0f, 78f); m.Paint(red).Box(0f, -0.4f, 0f, 116f, 1.4f, 60f); m.Steps(0f, 0f, -31f, 14f, 1f, 2f, 0f, 3); m.Paint(Marble).Box(0f, 1f, 0f, 56f, 4f, 54f); m.Steps(0f, 1f, -31f + 1.4f, 7f, 4f, 5.2f, 0f, 12);
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 })
            {
                float x = a * 25f, z = b * 24f; m.Paint(Marble).Column(x, 5f, z, 2f, 25f, 1.35f, 14); foreach (float y in new[] { 12.5f, 20.5f, 28.6f }) m.Column(x, y, z, 2.5f, 0.6f, 2.5f, 14, false);
                for (int i = 0; i < 6; i++) { float q = i * Mathf.PI / 3f; m.pen.Tube(new Vector3(x + Mathf.Cos(q) * 1.1f, 29.2f, z + Mathf.Sin(q) * 1.1f), new Vector3(x + Mathf.Cos(q) * 1.1f, 31.4f, z + Mathf.Sin(q) * 1.1f), 0.12f, 0.12f, 5); } m.pen.Dome(new Vector3(x, 31.4f, z), new Vector3(1.6f, 1.8f, 1.6f), 0f, 1f, 14, 4); m.Paint(Hex(0xD8B24A)).Bar(new Vector3(x, 33f, z), new Vector3(x, 34.4f, z), 0.08f);
            }
            // The tomb: a square with its corners cut, a great arch in each face
            for (int s = 0; s < 4; s++)
            {
                m.Go(0f, 78f, s * 90f); m.Paint(Marble);
                m.Arch(0f, 5f, -15.6f, 13f, 19f, 2.6f, 8.4f, 14.5f, true); m.Paint(Hex(0xCFC9BC)).Trim(0f, 5f, -13.4f, 8.6f, 15f, 0.4f); m.Paint(Hex(0x5A4C42)).Trim(0f, 5f, -13.65f, 3f, 5.4f, 0.12f); m.Shine(Mason.WarmWindow).Trim(0f, 11.6f, -13.66f, 2.6f, 2.6f, 0.1f);
                m.Paint(Hex(0xC2A878)).Trim(0f, 22.4f, -16.95f, 12f, 0.35f, 0.08f).Trim(-5.5f, 6f, -16.95f, 0.3f, 16.4f, 0.08f).Trim(5.5f, 6f, -16.95f, 0.3f, 16.4f, 0.08f);
                foreach (int k in new[] { -1, 1 }) foreach (float y in new[] { 5f, 13.4f }) { m.Paint(Marble).Arch(k * 9.4f, y, -14.4f, 6f, 8.4f, 1.8f, 3.4f, 6.4f, false); m.Paint(Hex(0xB9B1A2)).Trim(k * 9.4f, y, -13.4f, 3.6f, 6.6f, 0.2f); }
                m.Paint(Marble); foreach (int k in new[] { -1, 1 }) m.pen.Tube(new Vector3(k * 6.6f, 5f, -16.8f), new Vector3(k * 6.6f, 26.4f, -16.8f), 0.3f, 0.12f, 6);
                m.Go(0f, 78f, 45f + s * 90f); m.Paint(Pen.Shade(Marble, 0.97f)).Arch(0f, 5f, -16.6f, 7f, 8.4f, 2f, 3.4f, 6.4f, false).Arch(0f, 13.4f, -16.6f, 7f, 8.4f, 2f, 3.4f, 6.4f, false); m.Paint(Hex(0xB9B1A2)).Trim(0f, 5f, -15.6f, 6.6f, 16.6f, 0.4f);
                float cx = 0f, cz = -11.6f; m.Paint(Marble).Column(cx, 21.8f, cz, 2.6f, 2.4f, 2.6f, 14, false); Onion(m, cx, 24.2f, cz, 2.6f);
            }
            m.Go(0f, 78f); m.Paint(Marble).Box(0f, 5f, 0f, 27f, 16.8f, 27f).Trim(0f, 21.4f, 0f, 28.4f, 0.8f, 28.4f).Column(0f, 21.8f, 0f, 7.4f, 6f, 7.4f, 30); m.Paint(Hex(0xC2A878)).Column(0f, 26.6f, 0f, 7.6f, 0.4f, 7.6f, 30, false); Onion(m, 0f, 27.6f, 0f, 7.6f);
            // The mosque and its mirror image
            foreach (int s in new[] { -1, 1 }) { m.Go(s * 50f, 78f, s * 90f); m.Paint(red).Box(0f, 1f, 2f, 36f, 11f, 9f); for (int i = -1; i <= 1; i++) { m.Paint(red).Arch(i * 11f, 1f, -3.4f, 9.6f, i == 0 ? 13.4f : 10.6f, 2f, 5.4f, 8f, false); m.Paint(Marble).Column(i * 11f, 12f, 2f, 3f, 1.2f, 3f, 16, false); Onion(m, i * 11f, 13.2f, 2f, i == 0 ? 3.6f : 2.8f); } }
            // The great gate behind you
            m.Go(0f, -108f, 180f).Keep(44f, 16f); m.Paint(red).Arch(0f, 0f, 0f, 16f, 19f, 9f, 7f, 12f).Box(-13f, 0f, 0f, 10f, 15f, 9f).Box(13f, 0f, 0f, 10f, 15f, 9f); m.Paint(Marble).Trim(0f, 18.4f, 0f, 16.6f, 0.6f, 9.6f); for (int i = 0; i < 8; i++) { m.Column(-6.6f + i * 1.9f, 19f, 0f, 0.5f, 0.6f, 0.5f, 8, false); m.pen.Dome(new Vector3(-6.6f + i * 1.9f, 19.6f, 0f), new Vector3(0.8f, 0.9f, 0.8f), 0f, 1f, 8, 3); }
            foreach (int s in new[] { -1, 1 }) { m.Go(s * 74f, -108f); m.Paint(red).Box(s * -8f, 0f, 0f, 92f - 20f, 5f, 1.4f); }
            Board(m, -14f, -14f, -45f, "TAJ MAHAL", "AGRA  1653", "FOR MUMTAZ MAHAL");
            for (int i = 0; i < 6; i++) { Torch(m, i < 3 ? -16f : 16f, -78f + i % 3 * 26f, 1.4f); }
            m.Go(0f, 0f); m.Haunt(0f, 0f, 11f); m.Haunt(8f, -40f, 8f); m.Haunt(-8f, -70f, 8f); m.Haunt(30f, 0f, 8f); m.Haunt(-34f, 0f, 8f); m.Haunt(0f, 41f, 6f);
        }

        static void Onion(Mason m, float x, float y, float z, float r)
        {
            float[] at = { 0f, 0.3f, 0.7f, 1.1f, 1.45f, 1.75f, 2.0f }, wide = { 0.94f, 1.08f, 1.12f, 0.94f, 0.58f, 0.24f, 0.07f };
            m.Paint(Pen.Shade(Marble, 1.02f)); for (int i = 0; i + 1 < at.Length; i++) m.pen.Tube(new Vector3(x, y + at[i] * r, z), new Vector3(x, y + at[i + 1] * r, z), wide[i] * r, wide[i + 1] * r, r > 4f ? 30 : 16, false);
            m.Paint(Hex(0xD8B24A)).Bar(new Vector3(x, y + 1.95f * r, z), new Vector3(x, y + 2.5f * r, z), 0.035f * r + 0.03f); m.pen.Dome(new Vector3(x, y + 2.2f * r, z), Vector3.one * (0.09f * r + 0.05f), -1f, 1f, 8, 4);
        }

        // ============================================================ Petra

        /// <summary>The Siq comes in from the south; the Treasury is cut into the north wall of the canyon.</summary>
        public static void Petra(Mason m)
        {
            Color rose = Hex(0xBE7358), pale = Hex(0xD29A78), deep = Hex(0x8F4B3C);
            m.Go(0f, 0f).Paint(Hex(0xD9B08C)).Disc(0f, 0f, 60f, 0.07f, 36);
            void Cliff(float x, float z, float w, float h, float d, float way = 0f)
            {
                m.Go(x, z, way);
                int layers = m.plain ? 7 : 15; float y = -3f;
                for (int i = 0; i < layers; i++)
                {
                    float part = (h + 3f) / layers, k = 1f - i * 0.15f / layers + m.Luck(-0.012f, 0.012f), off = m.Luck(-0.4f, 0.4f);
                    m.Paint(Pen.Shade(Color.Lerp(rose, m.Luck() < 0.5f ? pale : deep, m.Luck(0f, 0.55f)), m.Luck(0.94f, 1.06f))); m.pen.Box(off, y + part * 0.5f, off * 0.6f, w * k, part, d * k, 0.985f); y += part;
                }
                m.Block(0f, -3f, 0f, w, h + 3f, d);
                m.Paint(pale); for (int i = 0; i < (m.plain ? 3 : 7); i++) m.pen.Boulder(new Vector3(m.Luck(-0.42f, 0.42f) * w, h - 0.6f, m.Luck(-0.42f, 0.42f) * d), new Vector3(w * m.Luck(0.2f, 0.45f), m.Luck(4f, 9f), d * m.Luck(0.3f, 0.5f)), 0.2f, 0.2f);
                m.Keep(w, d);
            }
            // The wall with the facade in it, the sides, and the narrow way between two cliffs
            Cliff(-34f, 41f, 40f, 46f, 24f, -6f); Cliff(34f, 41f, 40f, 42f, 24f, 6f); Cliff(0f, 50f, 34f, 52f, 22f); Cliff(-46f, 10f, 24f, 38f, 44f, 8f); Cliff(47f, 8f, 24f, 34f, 46f, -7f); Cliff(-38f, -33f, 34f, 34f, 30f, 14f); Cliff(38f, -36f, 34f, 38f, 30f, -12f); Cliff(-20f, -62f, 32f, 32f, 38f, 3f); Cliff(22f, -64f, 32f, 35f, 38f, -4f);
            m.Go(0f, 39f); m.Paint(rose).Box(0f, 34f, -1f, 30f, 16f, 6f);
            // Al-Khazneh: six columns, a broken gable, and the urn in its little round temple
            m.Go(0f, 32f); m.Paint(pale).Box(0f, 0f, 5f, 28f, 34f, 3f); m.Steps(0f, 0f, -4.6f, 20f, 1.2f, 3f, 0f, 4); m.Paint(pale).Box(0f, 0f, 1f, 26f, 1.2f, 8.4f);
            foreach (float x in new[] { -10.6f, -6.9f, -2.9f, 2.9f, 6.9f, 10.6f }) { m.Paint(Hex(0xDDA684)).Column(x, 1.2f, -1f, 0.95f, 12f, 0.8f, 14); m.Trim(x, 13.2f, -1f, 2.3f, 1f, 2.3f, 1.12f).Trim(x, 1.2f, -1f, 2.3f, 0.5f, 2.3f); }
            m.Paint(Hex(0x5B2F26)).Trim(0f, 1.2f, 3.45f, 4.4f, 9.6f, 0.2f).Trim(-8.8f, 1.2f, 3.45f, 2.6f, 6.4f, 0.2f).Trim(8.8f, 1.2f, 3.45f, 2.6f, 6.4f, 0.2f); m.Shine(Mason.WarmWindow).Trim(0f, 1.3f, 3.3f, 1.1f, 2.4f, 0.1f);
            m.Paint(pale).Box(0f, 14.2f, 0.8f, 25f, 1.8f, 6f).Box(0f, 16f, 1.4f, 26f, 0.7f, 6.6f); m.Paint(Hex(0xDDA684)).Roof(0f, 16.7f, 0f, 14f, 3f, 3.4f, 0f);
            foreach (int s in new[] { -1, 1 }) { m.Paint(pale).Box(s * 9.6f, 16.7f, 2.4f, 5.6f, 11f, 4f); foreach (int k in new[] { -1, 1 }) m.Paint(Hex(0xDDA684)).Column(s * 9.6f + k * 2.1f, 18f, 0f, 0.55f, 8.6f, 0.45f, 10, false); m.Trim(s * 9.6f, 26.6f, 0.6f, 6.4f, 1f, 3f); m.pen.Triangle(new Vector3(s * 6.4f, 27.6f, -0.9f), s < 0 ? new Vector3(s * 12.8f, 27.6f, -0.9f) : new Vector3(s * 6.4f, 31.4f, -0.9f), s < 0 ? new Vector3(s * 6.4f, 31.4f, -0.9f) : new Vector3(s * 12.8f, 27.6f, -0.9f)); }
            m.Paint(Hex(0xDDA684)).Column(0f, 16.7f, 1f, 2.9f, 1.3f, 2.9f, 18, false); for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f; m.Column(Mathf.Cos(a) * 2.6f, 18f, 1f + Mathf.Sin(a) * 2.6f, 0.4f, 8.6f, 0.34f, 8, false); } m.Paint(pale).Column(0f, 18f, 1f, 1.9f, 8.6f, 1.9f, 14, false).Column(0f, 26.6f, 1f, 3.3f, 1f, 3.3f, 18, false).Column(0f, 27.6f, 1f, 3.2f, 3.6f, 0.7f, 18, false); m.pen.Dome(new Vector3(0f, 32.4f, 1f), new Vector3(1.1f, 1.4f, 1.1f), -1f, 1f, 12, 6);
            // Tombs in the side walls
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 2; i++) { m.Go(s * (33.2f + (s < 0 ? i * 1.4f : i * 0.6f)), 1f + i * 15f, s * 90f + (s < 0 ? 8f : -7f)); m.Paint(pale).Box(0f, 0f, 0f, 7f, 10f, 1.6f); m.Paint(Hex(0x5B2F26)).Trim(0f, 0f, -0.85f, 2f, 4f, 0.1f); m.Paint(Hex(0xDDA684)); foreach (int k in new[] { -1, 1 }) m.Column(k * 2.6f, 0f, -1f, 0.35f, 6.4f, 0.3f, 8); m.Trim(0f, 6.4f, -0.9f, 7.4f, 0.8f, 1.4f); for (int k = 0; k < 4; k++) foreach (int q in new[] { -1, 1 }) m.Trim(q * (3f - k * 0.7f), 10f + k * 0.8f, 0f, 0.8f, 0.8f, 1.4f); }
            for (int i = 0; i < 4; i++) { m.Go(-23f + i * 2.2f, -13f + i * 0.8f, 20f); m.Paint(m.Pick(Hex(0x9E3B32), Hex(0x2F5F7A), Hex(0xC79A3B))); if (i % 2 == 0) { m.Trim(0f, 2.3f, 0f, 4f, 0.12f, 3f); m.Paint(Hex(0x6B4F36)); foreach (int s in new[] { -1, 1 }) m.Column(s * 1.8f, 0f, -1.3f, 0.06f, 2.3f, -1f, 5, false); m.Box(0f, 0f, 0f, 2.8f, 0.8f, 1.2f); } }
            Board(m, 20f, 10f, 60f, "PETRA", "THE TREASURY", "CUT IN THE ROCK  1ST CENTURY");
            foreach (var (x, z) in new[] { (-13f, 25f), (13f, 25f), (-3.4f, -40f), (3.6f, -52f), (-3.2f, -66f), (3.4f, -78f) }) Torch(m, x, z);
            m.Go(0f, 0f); m.Haunt(0f, 4f, 11f); m.Haunt(-20f, -8f, 5f); m.Haunt(12f, 14f, 6f); m.Haunt(0f, -84f, 5f);
        }

        // ============================================================ Christ the Redeemer

        public static void Redeemer(Mason m)
        {
            Color soap = Hex(0xC9CCC2), stone = Hex(0x9C9A92);
            m.Go(0f, 0f); m.Paint(Hex(0xB5B1A6)).Disc(0f, 0f, 23f, 0.12f, 36); m.Paint(Hex(0x8F8B80)).Disc(0f, 0f, 14f, 0.14f, 32, 13f);
            // A balustrade around the top, open where the steps come up
            for (int i = 0; i < 40; i++) { float a = (i + 0.5f) * Mathf.PI / 20f; if (i > 27 && i < 32) continue; m.Go(Mathf.Cos(a) * 23f, Mathf.Sin(a) * 23f, 90f - a * Mathf.Rad2Deg); m.Paint(Hex(0xD0CCC0)).Box(0f, -1.6f, 0f, 3.7f, 2f, 0.6f).Box(0f, 1f, 0f, 3.7f, 0.2f, 0.4f); for (int k = 0; k < 4; k++) m.Trim(-1.3f + k * 0.9f, 0.4f, 0f, 0.2f, 0.6f, 0.2f); }
            m.Go(0f, 18f, 0f); m.Keep(12f, 12f); m.Paint(Hex(0x4E4A48)).Box(0f, -0.4f, 0f, 9f, 8.4f, 9f, 0.9f); m.Paint(stone).Trim(0f, 7.8f, 0f, 9f, 0.5f, 9f); m.Paint(Hex(0x2E2A28)).Trim(0f, 0f, -4.45f, 2f, 3.4f, 0.2f); m.Shine(Mason.WarmWindow).Trim(0f, 3.6f, -4.4f, 1.6f, 0.8f, 0.1f);
            m.Paint(soap); var pen = m.pen;
            // The robe, with folds
            for (int i = 0; i < 6; i++) { float t = i / 6f, u = (i + 1) / 6f; pen.Tube(new Vector3(0f, 8.3f + t * 17f, 0f), new Vector3(0f, 8.3f + u * 17f, 0f), Mathf.Lerp(3.3f, 2.5f, t), Mathf.Lerp(3.3f, 2.5f, u), 14, false); }
            for (int i = 0; i < 9; i++) { float a = Mathf.PI * (1.08f + i * 0.105f); m.Bar(new Vector3(Mathf.Cos(a) * 3.2f, 8.4f, Mathf.Sin(a) * 3.2f), new Vector3(Mathf.Cos(a) * 2.5f, 23f, Mathf.Sin(a) * 2.5f), 0.34f, 5); }
            pen.Box(new Vector3(0f, 8.9f, 0f), new Vector3(6.8f, 1.2f, 6.4f), 0.92f); pen.Tube(new Vector3(0f, 25.2f, 0f), new Vector3(0f, 30.4f, 0f), 2.55f, 2.1f, 14); pen.Tube(new Vector3(0f, 30.2f, 0f), new Vector3(0f, 32f, 0f), 2.1f, 0.8f, 14);
            foreach (int s in new[] { -1, 1 })
            {
                pen.Tube(new Vector3(s * 0.8f, 29.6f, 0f), new Vector3(s * 7f, 29.4f, -0.2f), 1.8f, 1.35f, 10); pen.Tube(new Vector3(s * 7f, 29.4f, -0.2f), new Vector3(s * 12.2f, 29.3f, -0.5f), 1.35f, 0.95f, 10); pen.Tube(new Vector3(s * 12f, 29.3f, -0.5f), new Vector3(s * 13f, 29.3f, -0.6f), 0.55f, 0.5f, 8); pen.Box(new Vector3(s * 14f, 29.25f, -0.7f), new Vector3(2.1f, 0.4f, 0.95f));
                // The sleeves hang
                foreach (var (z, back) in new[] { (-1f, 1), (0.8f, -1) })
                {
                    Vector3 p = new Vector3(s * 2f, 28.4f, z * 0.6f), q = new Vector3(s * 2f, 24.6f, z), r = new Vector3(s * 9.4f, 27.4f, z * 0.7f), t = new Vector3(s * 11.6f, 28.6f, z * 0.5f);
                    if (s * back > 0) pen.Quad(q, p, t, r); else pen.Quad(p, q, r, t);
                }
            }
            pen.Dome(new Vector3(0f, 34.2f, -0.35f), new Vector3(1.25f, 1.75f, 1.45f), -1f, 1f, 14, 8); m.Paint(Pen.Shade(soap, 0.9f)); pen.Dome(new Vector3(0f, 34.5f, 0.1f), new Vector3(1.5f, 1.7f, 1.5f), -0.4f, 1f, 14, 6); pen.Tube(new Vector3(0f, 34.6f, 0.4f), new Vector3(0f, 31.4f, 0.9f), 1.3f, 1.1f, 10); pen.Dome(new Vector3(0f, 32.9f, -1.35f), new Vector3(0.7f, 0.95f, 0.55f), -1f, 1f, 8, 4); m.Drum(0f, 8f, 0f, 3f, 25f);
            Board(m, 9f, 11f, 30f, "CRISTO REDENTOR", "RIO DE JANEIRO  1931", "38 METRES");
            foreach (var (x, z) in new[] { (-15f, 0f), (15f, 0f), (-10f, -13f), (10f, -13f) }) { m.Go(x, z); m.Lamp(0f, 0f); m.Bench(1.6f, 0f, Mathf.Atan2(x, z) * Mathf.Rad2Deg); }
            // The steps down towards the forest
            for (int i = 0; i < 8; i++) { float z0 = -23f - i * 7f, z1 = z0 - 7f; m.Paint(Pen.Shade(stone, 0.95f + 0.05f * (i & 1))).Way(new Vector3(0f, m.Ground(0f, z1) + 0.25f, z1), new Vector3(0f, m.Ground(0f, z0) + (i == 0 ? 0.12f : 0.25f), z0), 5f, 3f); }
            for (int i = 0; i < 60; i++) { float a = i * 2.4f, r = m.Luck(34f, 120f), x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r; if (Mathf.Abs(x) < 6f && z < 0f) continue; m.Go(x, z); m.Tree(0f, 0f, m.Luck(1f, 1.7f), m.Pick(Hex(0x3C6B33), Hex(0x4C7C3A), Hex(0x2F5C32))); }
            m.Go(0f, 0f); m.Haunt(0f, 0f, 9f); m.Haunt(-12f, -4f, 5f); m.Haunt(12f, -4f, 5f);
        }

        // ============================================================ Machu Picchu

        public static void MachuPicchu(Mason m)
        {
            Color granite = Hex(0xA7A296), lichen = Hex(0x8C8B78), grass = Hex(0x6F9443), thatch = Hex(0xA98B52);
            m.Go(0f, 0f); m.Paint(grass).Disc(0f, 0f, 24f, 0.07f, 30);
            void Wall(float x, float y, float z, float w, float h, float d) { m.Paint(Pen.Shade(m.Luck() < 0.5f ? granite : lichen, m.Luck(0.88f, 1.06f))).Box(x, y, z, w, h, d); if (!m.plain && w > 3f) { m.Paint(Pen.Shade(granite, 0.7f)); for (float k = -w * 0.5f + 1f; k < w * 0.5f - 0.6f; k += 1.6f) m.Trim(x + k, y + h * m.Luck(0.2f, 0.7f), z, 0.07f, h * 0.3f, d + 0.04f); } }
            void House(float x, float z, float way, float w, float d, bool roof)
            {
                m.Go(x, z, way).Keep(w + 1f, d + 1f); const float H = 2.7f; float t = 0.7f;
                Wall(0f, -0.6f, d * 0.5f, w, H + 0.6f, t); Wall(-w * 0.5f, -0.6f, 0f, t, H + 0.6f, d); Wall(w * 0.5f, -0.6f, 0f, t, H + 0.6f, d); foreach (int s in new[] { -1, 1 }) Wall(s * (w * 0.25f + 0.45f), -0.6f, -d * 0.5f, w * 0.5f - 0.9f, H + 0.6f, t);
                m.Paint(Hex(0x3A352D)); for (float k = -w * 0.5f + 1.2f; k < w * 0.5f - 0.8f; k += 1.7f) m.Trim(k, 1.1f, d * 0.5f - 0.36f, 0.5f, 0.75f, 0.06f, 0.75f);
                // Steep gables, thatched on the ones that were put back
                foreach (int s in new[] { -1, 1 }) { m.Paint(granite); float gx = s * w * 0.5f; foreach (float k in new[] { gx, gx - s * t }) { float side = (k == gx ? s : -s) * d * 0.5f; m.pen.Triangle(new Vector3(k, H, -side), new Vector3(k, H + d * 0.62f, 0f), new Vector3(k, H, side)); } }
                if (roof) m.Paint(Pen.Shade(thatch, m.Luck(0.9f, 1.1f))).Roof(0f, H + 0.05f, 0f, w + 1.6f, d + 1.8f, d * 0.72f, 0.97f);
            }
            // The terraces step down on both sides of the ridge
            for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 9; i++) { float x = s * (52f + i * 5.2f); for (int k = 0; k < 9; k++) { float z = -52f + k * 12f + i * 1.5f * (k - 4) * 0.2f; float y = m.Ground(x, z); if (y < -40f) continue; m.Go(x, z); Wall(0f, -2.4f, 0f, 0.8f, 3.5f, 12.2f); m.Paint(Pen.Shade(grass, 0.94f + 0.06f * ((i + k) % 3))).Box(-s * 2.6f, -1.4f, 0f, 5f, 2.3f, 12.2f); } }
            // The houses in rows, with an alley between
            for (int row = 0; row < 3; row++) for (int i = 0; i < 6; i++) { House(-42f + i * 9.4f - (i > 2 ? -26f : 0f), 28f + row * 10.4f, 0f, 7.4f, 5.6f, (row * 5 + i * 3) % 4 != 0); }
            for (int i = 0; i < 5; i++) House(-40f + i * 3f, -44f + i * 13f - 8f, 90f, 7f, 5.4f, i % 2 == 0); for (int i = 0; i < 4; i++) House(38f, -30f + i * 13f, -90f, 7f, 5.4f, i % 3 != 0);
            // The temple of the sun: a curved wall over a rock
            m.Go(-22f, -16f); m.Keep(14f, 14f); m.Paint(Hex(0x9B968C)); m.pen.Boulder(new Vector3(0f, 0.4f, 0f), new Vector3(9f, 3.4f, 8f), 0.16f); m.Drum(0f, 0f, 0f, 4f, 1.9f); for (int i = 0; i < 12; i++) { float a = Mathf.PI * (0.05f + i * 0.1f); m.Go(-22f + Mathf.Cos(a) * 5f, -16f + Mathf.Sin(a) * 5f, 90f - a * Mathf.Rad2Deg); Wall(0f, -0.4f, 0f, 1.7f, 4.6f, 0.8f); }
            // Intihuatana, where the sun was tied
            m.Go(-34f, 16f); m.Keep(12f, 10f); for (int i = 0; i < 4; i++) Wall(0f, i * 0.9f, 0f, 11f - i * 2.4f, 0.9f, 9f - i * 2f); m.Paint(Hex(0xB8B3A6)).Box(0f, 3.6f, 0f, 2.6f, 0.7f, 1.9f).Box(0.2f, 4.3f, 0f, 0.7f, 1.7f, 0.7f, 0.8f); m.Go(-34f, 16f); m.Steps(0f, 0f, -6.6f, 2.4f, 3.6f, 4.8f, 0f, 9);
            // The temple of the three windows
            m.Go(16f, 20f); m.Keep(16f, 6f); Wall(0f, 0f, 1.5f, 13f, 1.3f, 1f); for (int i = 0; i < 4; i++) Wall(-5.6f + i * 3.75f, 1.3f, 1.5f, 1.9f, 1.8f, 1f); Wall(0f, 3.1f, 1.5f, 13f, 1f, 1f); foreach (int s in new[] { -1, 1 }) Wall(s * 6.4f, 0f, -0.8f, 1f, 3.8f, 4f);
            for (int i = 0; i < 9; i++) { m.Go(30f, -48f + i * 1.5f); }
            foreach (var (x, z) in new[] { (6f, -14f), (-5f, 13f) }) { m.Go(x, z); m.Tree(0f, 0f, 1.1f, Hex(0x5B8440)); }
            Board(m, -8f, -20f, -20f, "MACHU PICCHU", "THE CITY OF PACHACUTI  1450", "2430 METRES ON THE OLD MAPS");
            foreach (var (x, z) in new[] { (-14f, 22f), (20f, 12f), (22f, -20f), (-14f, -30f) }) Torch(m, x, z, 1.5f);
            m.Go(0f, 0f); m.Haunt(0f, 0f, 12f); m.Haunt(-26f, 22f, 4f); m.Haunt(18f, 13f, 5f); m.Haunt(12f, -40f, 7f); m.Haunt(-24f, -28f, 5f);
        }

        // ============================================================ Chichén Itzá

        public static void Chichen(Mason m)
        {
            Color lime = Hex(0xC4BCA6), pale = Hex(0xD6CFBA), dark = Hex(0x9A927C);
            m.Go(0f, 0f); m.Paint(Hex(0x7C9A4C)).Disc(0f, 0f, 96f, 0.05f, 44); m.Paint(Hex(0xC9BD9C)).Sheet(0f, -20f, 7f, 90f, 0.09f);
            // El Castillo: nine terraces, four stairs, the temple on top
            m.Go(0f, 47f).Keep(60f, 60f); const float H = 24f;
            for (int i = 0; i < 9; i++) { float w = 55f - i * 4.55f; m.Paint(Pen.Shade(lime, 0.92f + 0.05f * (i & 1))).Box(0f, i * H / 9f - (i == 0 ? 0.4f : 0f), 0f, w, H / 9f + (i == 0 ? 0.4f : 0f), w, 0.968f); if (m.plain) continue; for (int s = 0; s < 4; s++) { m.Go(0f, 47f, s * 90f); m.Paint(pale); for (float k = 7f; k < w * 0.5f - 2f; k += 4.2f) foreach (int q in new[] { -1, 1 }) m.Trim(q * k, i * H / 9f + 0.5f, -w * 0.5f - 0.02f + 0.25f, 2.6f, 1.6f, 0.4f); } m.Go(0f, 47f); }
            for (int s = 0; s < 4; s++) { m.Go(0f, 47f, s * 90f); m.Paint(pale).Steps(0f, 0f, -21f, 8.6f, H, 24.6f, 0f, 46); m.Paint(Pen.Shade(pale, 0.9f)); foreach (int q in new[] { -1, 1 }) { m.pen.Block(new Vector3(q * 5f - 0.6f, 0f, -33.6f), new Vector3(q * 5f + 0.6f, 0f, -33.6f), new Vector3(q * 5f + 0.6f, 0f, -8.6f), new Vector3(q * 5f - 0.6f, 0f, -8.6f), new Vector3(q * 5f - 0.6f, 1.1f, -33.6f), new Vector3(q * 5f + 0.6f, 1.1f, -33.6f), new Vector3(q * 5f + 0.6f, H + 0.8f, -8.6f), new Vector3(q * 5f - 0.6f, H + 0.8f, -8.6f)); if (s == 0) { m.pen.Box(q * 5f, 0.9f, -35f, 1.7f, 1.8f, 3f, 0.8f); m.Paint(Hex(0x6B6452)); m.pen.Box(q * 5f, 0.8f, -36.52f, 1.3f, 0.3f, 0.1f); m.Paint(Pen.Shade(pale, 0.9f)); m.Block(q * 5f, 0f, -35f, 1.7f, 1.8f, 3f); } } }
            m.Go(0f, 47f); m.Paint(lime).Box(0f, H, 0f, 12.6f, 6f, 12.6f).Paint(pale).Trim(0f, H + 4f, 0f, 13.2f, 0.6f, 13.2f).Trim(0f, H + 6f, 0f, 13f, 0.7f, 13f); for (int s = 0; s < 4; s++) { m.Go(0f, 47f, s * 90f); m.Paint(Hex(0x3A3428)).Trim(0f, H, -6.32f, s == 0 ? 4.4f : 1.8f, 3f, 0.08f); if (s == 0) { m.Paint(pale); foreach (int q in new[] { -1, 1 }) m.Column(q * 0.95f, H, -6.5f, 0.35f, 3f, -1f, 8, false); } }
            // The Temple of the Warriors and its thousand columns
            m.Go(66f, 10f, 90f).Keep(48f, 40f); for (int i = 0; i < 4; i++) m.Paint(Pen.Shade(lime, 0.94f + 0.05f * (i & 1))).Box(0f, i * 2.6f, 4f, 26f - i * 2.6f, 2.6f, 22f - i * 2.6f, 0.97f); m.Paint(pale).Steps(0f, 0f, -8.6f, 6f, 10.4f, 11f, 0f, 20); m.Paint(lime).Box(0f, 10.4f, 6f, 15f, 5f, 9f); m.Paint(pale); foreach (int q in new[] { -1, 1 }) { m.Column(q * 2f, 10.4f, 0.5f, 0.6f, 4f, 0.6f, 8); m.Box(q * 2f, 10.4f, -0.4f, 1f, 1f, 1.8f); }
            m.Paint(Hex(0xCFC7B1)).Box(0f, 10.4f, -2.2f, 1.9f, 0.6f, 0.9f); for (int i = 0; i < 9; i++) for (int k = 0; k < 4; k++) { if (i == 4) continue; m.Paint(Pen.Shade(pale, m.Luck(0.85f, 1.02f))).Column(-20f + i * 5f, 0f, -17f + k * 2.9f, 0.55f, (i * 3 + k) % 7 == 0 ? 1.4f : 3.3f, -1f, 8); }
            // The great ball court
            m.Go(-68f, 18f).Keep(36f, 76f); m.Paint(Hex(0x6E9444)).Sheet(0f, 0f, 14f, 60f, 0.09f); foreach (int s in new[] { -1, 1 }) { m.Paint(lime).Box(s * 11f, 0f, 0f, 7f, 7f, 58f); m.Paint(pale).Box(s * 6.9f, 0f, 0f, 1.4f, 1.6f, 56f); m.Paint(dark); m.pen.Tube(new Vector3(s * 7.5f, 5.4f, 0f), new Vector3(s * 7.0f, 5.4f, 0f), 0.4f, 0.4f, 8); var keep = m.pen.Frame; m.pen.Within(new Vector3(s * 6.6f, 5.4f, 0f), new Vector3(0f, 1f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f)); m.pen.Ring(Vector3.zero, 0.36f, 0.85f, 0.3f, 16); m.pen.Frame = keep; m.Paint(lime).Box(0f, 0f, s * 36f, 16f, 5f, 4f); m.Paint(pale); foreach (int q in new[] { -1, 0, 1 }) m.Column(q * 3f, 0f, s * 32.4f, 0.4f, 3.6f, -1f, 8); }
            // El Caracol, the observatory
            m.Go(52f, -56f).Keep(28f, 28f); m.Paint(lime).Box(0f, 0f, 0f, 24f, 3f, 24f).Box(0f, 3f, 0f, 17f, 2f, 17f).Column(0f, 5f, 0f, 5.6f, 7f, 5.4f, 22); m.Paint(pale).Column(0f, 11.6f, 0f, 6f, 0.7f, 6f, 22, false).Column(0f, 12f, 0f, 3.6f, 4f, 3.2f, 18); m.pen.Dome(new Vector3(0f, 16f, 0f), new Vector3(3.2f, 1.5f, 3.2f), 0f, 1f, 16, 4); m.Paint(Hex(0x3A3428)); for (int s = 0; s < 4; s++) { m.Go(52f, -56f, 20f + s * 90f); m.Paint(Hex(0x3A3428)).Trim(0f, 5f, -5.55f, 1.4f, 2.6f, 0.2f); } m.Go(52f, -56f); m.Paint(pale).Steps(0f, 0f, -11.2f, 6f, 5f, 7f, 0f, 10);
            // The skull platform, and the sacred well at the end of the road
            m.Go(-30f, -36f).Keep(16f, 10f); m.Paint(lime).Box(0f, 0f, 0f, 14f, 1.7f, 8f); m.Paint(pale); for (int i = 0; i < 9; i++) foreach (int s in new[] { -1, 1 }) m.pen.Dome(new Vector3(-6f + i * 1.5f, 0.9f, s * 4f), new Vector3(0.42f, 0.5f, 0.2f), -1f, 1f, 7, 4);
            m.Go(0f, -80f).Keep(26f, 24f); m.Paint(Hex(0x2C7F86)).Disc(0f, 0f, 9f, 0.12f, 24); for (int i = 0; i < 22; i++) { float a = i * Mathf.PI / 11f; m.Paint(Pen.Shade(pale, m.Luck(0.8f, 1f))); m.pen.Boulder(new Vector3(Mathf.Cos(a) * 9.6f, 0.2f, Mathf.Sin(a) * 9.6f), Vector3.one * m.Luck(1.8f, 2.8f), 0.2f); }
            for (int i = 0; i < 90; i++) { float a = i * 2.4f, r = m.Luck(74f, 128f), x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r; if (!m.Free(new Vector2(x, z), 3f)) continue; m.Go(x, z); m.Tree(0f, 0f, m.Luck(1f, 1.7f), m.Pick(Hex(0x3F7036), Hex(0x558239), Hex(0x33612F))); }
            Board(m, 13f, -10f, 40f, "CHICHEN ITZA", "EL CASTILLO", "365 STEPS TO KUKULCAN");
            foreach (var (x, z) in new[] { (-9f, 6f), (9f, 6f), (-9f, -30f), (9f, -34f) }) Torch(m, x, z);
            m.Go(0f, 0f); m.Haunt(0f, -4f, 12f); m.Haunt(36f, 2f, 7f); m.Haunt(-68f, -4f, 5f); m.Haunt(-24f, -20f, 7f); m.Haunt(28f, -34f, 7f);
        }

        // ============================================================ the Great Wall

        /// <summary>It follows the ridges to both sides for as far as the place reaches.</summary>
        public static void GreatWall(Mason m)
        {
            Color brick = Hex(0xA1998A), pale = Hex(0xB9B09E), dark = Hex(0x7D766A);
            m.Go(0f, 0f); m.Paint(Hex(0xA9A08C)).Disc(0f, 0f, 9.5f, 0.12f, 24);
            const float Step = 8f; const int Parts = 27;
            Vector2 At(float i) => new Vector2(i * Step, 17f + 16f * Mathf.Sin(i * 0.13f) * Mathf.Sin(i * 0.13f) * (i > 0f ? 1f : -1.6f) + (Mathf.Cos(i * 0.31f) - 1f) * 4f);
            float High(int i) { float top = -999f; for (int k = -1; k <= 1; k++) { var p = At(i + k * 0.5f); top = Mathf.Max(top, m.Ground(p.x, p.y), m.Ground(p.x, p.y + 3f), m.Ground(p.x, p.y - 3f)); } return top + 5.4f; }
            var line = new Vector3[Parts * 2 + 1];
            for (int i = -Parts; i <= Parts; i++) { var p = At(i); line[i + Parts] = new Vector3(p.x, High(i), p.y); }
            for (int pass = 0; pass < 3; pass++) for (int i = 1; i < line.Length - 1; i++) line[i].y = Mathf.Max(line[i].y, (line[i - 1].y + line[i + 1].y) * 0.5f);
            for (int i = 0; i + 1 < line.Length; i++)
            {
                Vector3 a = line[i], b = line[i + 1];
                m.Paint(Pen.Shade(brick, 0.93f + 0.07f * (i & 1))).Way(a, b, 5.6f, 14f);
                Vector3 side = Vector3.Cross(Vector3.up, (b - a).normalized).normalized;
                foreach (int s in new[] { -1, 1 })
                {
                    Vector3 p = a + side * (s * 2.55f), q = b + side * (s * 2.55f), up = Vector3.up * 0.9f, thick = side * 0.25f;
                    if (i == Parts && s > 0) continue;            // the way up from the camp
                    m.Paint(pale); m.pen.Block(p - thick, p + thick, q + thick, q - thick, p - thick + up, p + thick + up, q + thick + up, q - thick + up);
                    var mid = (a + b) * 0.5f + side * (s * 2.55f); m.Go(mid.x, mid.z, Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg); float lift = Mathf.Min(a.y, b.y) - m.Ground(mid.x, mid.z); m.Block(0f, lift - 0.5f, 0f, 0.5f, Mathf.Abs(a.y - b.y) + 1.4f, Step);
                    int teeth = m.plain ? 2 : 4; m.Go(0f, 0f); for (int k = 0; k < teeth; k++) { var t = Vector3.Lerp(p, q, (k + 0.5f) / teeth) + up; var way = (q - p) / teeth * 0.29f; var h = Vector3.up * 0.75f; m.pen.Block(t - way - thick, t - way + thick, t + way + thick, t + way - thick, t - way - thick + h, t - way + thick + h, t + way + thick + h, t + way - thick + h); }
                }
            }
            foreach (int i in new[] { -24, -15, -7, 7, 15, 24 })
            {
                var p = line[i + Parts]; m.Go(p.x, p.z, Mathf.Atan2(line[i + Parts + 1].z - line[i + Parts - 1].z, line[i + Parts + 1].x - line[i + Parts - 1].x) * -Mathf.Rad2Deg); float y = p.y - m.Ground(p.x, p.z);
                m.Paint(brick).Box(0f, y - 15f, 0f, 10f, 14.4f, 10f);
                // The storey you walk through
                foreach (int s in new[] { -1, 1 }) { m.Paint(brick).Box(0f, y - 0.6f, s * 4.4f, 10f, 5f, 1.2f); m.Go(p.x, p.z, m.pen.Frame.forward.x == 0f ? 0f : Mathf.Atan2(m.pen.Frame.forward.x, m.pen.Frame.forward.z) * Mathf.Rad2Deg); foreach (int q in new[] { -1, 1 }) m.Paint(brick).Box(s * 4.6f, y - 0.6f, q * 2.9f, 0.9f, 5f, 2.4f); m.Paint(Hex(0x37322A)); foreach (int k in new[] { -1, 0, 1 }) m.Trim(k * 2.8f, y + 1.3f, s * 5.02f, 1f, 1.7f, 0.06f); }
                m.Paint(brick).Box(0f, y + 3.4f, 0f, 10f, 1f, 10f); m.Paint(pale).Trim(0f, y + 4.2f, 0f, 10.7f, 0.5f, 10.7f); for (int s = 0; s < 4; s++) for (int k = 0; k < 5; k++) { float u = -4.4f + k * 2.2f; m.Trim((s & 1) == 0 ? u : (s == 1 ? 5f : -5f), y + 4.7f, (s & 1) == 1 ? u : (s == 0 ? 5f : -5f), 1.1f, 1.3f, 1.1f); }
                if (Mathf.Abs(i) == 7) { m.Paint(Hex(0x9C2B22)); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Trim(a * 2.4f, y + 4.4f, b * 2.4f, 0.4f, 3f, 0.4f); m.Eaves(0f, y + 7.4f, 0f, 8f, 8f, 2.6f, true, Hex(0x55585A)); }
            }
            // Up from the camp
            var foot = line[Parts]; var next = line[Parts + 1]; float top = (foot.y + next.y) * 0.5f, x0 = (foot.x + next.x) * 0.5f, z1 = (foot.z + next.z) * 0.5f - 2.4f; m.Paint(pale).Way(new Vector3(x0, m.Ground(x0, z1 - 12f) + 0.1f, z1 - 12f), new Vector3(x0, top, z1), 3.4f, 6f);
            for (int i = 0; i < 14; i++) { float t = (i + 0.5f) / 14f; m.Go(0f, 0f); m.Paint(dark); m.pen.Box(new Vector3(x0, Mathf.Lerp(m.Ground(x0, z1 - 12f) + 0.1f, top, t) + 0.03f, z1 - 12f + 12f * t), new Vector3(3.4f, 0.1f, 0.18f)); }
            for (int i = 0; i < 46; i++) { float x = m.Luck(-190f, 190f), z = m.Luck(-60f, 90f); if (Mathf.Abs(z - At(x / Step).y) < 9f || x * x + z * z < 260f) continue; m.Go(x, z); if (m.Luck() < 0.6f) m.Pine(0f, 0f, m.Luck(0.9f, 1.5f)); else m.Tree(0f, 0f, m.Luck(0.7f, 1.1f), m.Pick(Leaf, Hex(0x7E8C45))); }
            Board(m, -7f, 4f, -30f, "THE GREAT WALL", "BADALING", "21196 KILOMETRES"); foreach (var (x, z) in new[] { (-6f, -6f), (8f, 2f) }) Torch(m, x, z);
            m.Go(0f, 0f); m.Haunt(0f, 0f, 6f); m.Haunt(-14f, -6f, 6f); m.Haunt(18f, -8f, 6f);
        }

        // ============================================================ the pyramids of Giza

        public static void Giza(Mason m)
        {
            Color stone = Hex(0xCDB483), pale = Hex(0xE6D8B4), sand = Hex(0xD9BE8A);
            m.Go(0f, 0f); m.Paint(sand).Disc(0f, 0f, 20f, 0.06f, 30);
            void Pyramid(float x, float z, float half, float h, int courses, bool cased)
            {
                m.Go(x, z).Keep(half * 2f + 6f, half * 2f + 6f);
                if (m.plain) courses = courses * 2 / 3;
                for (int i = 0; i < courses; i++)
                {
                    float t = i / (float)courses, w = (1f - t) * half * 2f, y = t * h, part = h / courses; bool smooth = cased && t > 0.72f;
                    m.Paint(Pen.Shade(smooth ? pale : stone, 0.9f + 0.13f * Residents.Hash($"{x}{i}"))); m.pen.Box(0f, y + part * 0.5f, 0f, w, part, w, smooth ? 1f - 1f / (courses - i) : 0.995f); m.Block(0f, y - (i == 0 ? 2f : 0f), 0f, w, part + (i == 0 ? 2f : 0f), w);
                    if (smooth || m.plain || i > courses * 0.6f) continue;
                    // Joints between the blocks
                    for (int s = 0; s < 4; s++) { m.Go(x, z, s * 90f); m.Paint(Pen.Shade(stone, 0.72f)); for (float k = -w * 0.5f + m.Luck(1f, 4f); k < w * 0.5f - 0.5f; k += m.Luck(3.4f, 6.5f)) m.pen.Quad(new Vector3(k, y, -w * 0.5f - 0.02f), new Vector3(k, y + part, -w * 0.4975f - 0.02f), new Vector3(k + 0.09f, y + part, -w * 0.4975f - 0.02f), new Vector3(k + 0.09f, y, -w * 0.5f - 0.02f)); } m.Go(x, z);
                }
                m.Paint(Pen.Shade(stone, 0.86f)); for (int i = 0; i < 26; i++) { float a = i * 2.4f; float r = half * m.Luck(1.02f, 1.12f); float px = Mathf.Clamp(Mathf.Cos(a) * r * 1.4f, -r, r), pz = Mathf.Clamp(Mathf.Sin(a) * r * 1.4f, -r, r); m.Go(x, z); m.Trim(px, -0.3f, pz, m.Luck(1f, 2.2f), m.Luck(0.7f, 1.5f), m.Luck(1f, 2f)); }
            }
            Pyramid(66f, 86f, 48f, 70f, 34, false); Pyramid(-52f, 66f, 43f, 66f, 32, true); Pyramid(-122f, -22f, 22f, 31f, 18, false);
            for (int i = 0; i < 3; i++) { Pyramid(-150f + i * 5f, -58f - i * 1f + (i == 2 ? 0f : 0f) - i * 14f, 6f, 8f, 7, false); Pyramid(126f, 58f + i * 19f, 7.4f, 10f, 8, false); }
            // The way into the great one
            m.Go(66f, 86f); m.Paint(Hex(0x4A3F2E)).Trim(0f, 6f, -44.2f, 1.6f, 2.4f, 1f); m.Paint(stone); foreach (int s in new[] { -1, 1 }) m.pen.Block(new Vector3(s * 2.6f - 0.5f, 8.4f, -44.4f), new Vector3(s * 2.6f + 0.5f, 8.4f, -44.4f), new Vector3(s * 2.6f + 0.5f, 8.4f, -42f), new Vector3(s * 2.6f - 0.5f, 8.4f, -42f), new Vector3(-0.5f, 11f, -44.4f), new Vector3(0.5f, 11f, -44.4f), new Vector3(0.5f, 11f, -42f), new Vector3(-0.5f, 11f, -42f)); m.Paint(stone).Steps(0f, 0f, -51.4f, 3f, 6f, 9f, 0f, 14);
            // The Sphinx looks east
            m.Go(62f, 4f, 90f).Keep(16f, 46f); var body = Hex(0xD0B27C); var pen = m.pen; for (int i = 0; i < 4; i++) { m.Paint(Pen.Shade(body, 0.86f + 0.07f * (i & 1))).Box(0f, i * 1.5f - 0.3f, -4f, 7.4f - i * 0.9f, 1.6f, 25f - i * 1.6f); }
            foreach (int s in new[] { -1, 1 }) { m.Paint(body).Box(s * 2.7f, -0.3f, 14f, 1.9f, 2.5f, 15f).Trim(s * 2.7f, 0f, 21.6f, 2.2f, 1.7f, 1.6f); m.pen.Boulder(new Vector3(s * 3.6f, 1.6f, -13f), new Vector3(3.4f, 4.6f, 7f), 0.08f); }
            m.Paint(body).Box(0f, 5f, 6.2f, 4.6f, 4f, 4.4f, 0.8f); m.Paint(Pen.Shade(body, 0.95f)); pen.Box(0f, 10.9f, 6.4f, 5.6f, 4.8f, 3.4f, 0.72f); foreach (int s in new[] { -1, 1 }) pen.Block(new Vector3(s * 2.8f - 0.7f, 6.4f, 5f), new Vector3(s * 2.8f + 0.7f, 6.4f, 5f), new Vector3(s * 2.8f + 0.7f, 6.4f, 8f), new Vector3(s * 2.8f - 0.7f, 6.4f, 8f), new Vector3(s * 2f - 0.6f, 12.6f, 5f), new Vector3(s * 2f + 0.6f, 12.6f, 5f), new Vector3(s * 2f + 0.6f, 12.6f, 7.8f), new Vector3(s * 2f - 0.6f, 12.6f, 7.8f));
            m.Paint(Pen.Shade(body, 1.08f)); pen.Box(0f, 10.6f, 8.2f, 3.2f, 4f, 1.6f, 0.9f); m.Paint(Hex(0x5E4C30)); foreach (int s in new[] { -1, 1 }) pen.Box(s * 0.75f, 11.3f, 9f, 0.75f, 0.3f, 0.12f); pen.Box(0f, 9.4f, 9.02f, 1.3f, 0.2f, 0.12f); m.Paint(Pen.Shade(body, 0.9f)); pen.Box(0f, 10.4f, 9.05f, 0.5f, 0.6f, 0.3f); m.Paint(Hex(0xA98F62)); for (int i = 0; i < 5; i++) foreach (int s in new[] { -1, 1 }) pen.Box(s * 2.5f, 7.6f + i * 1f, 8.05f - i * 0.02f, 1.4f - i * 0.12f, 0.16f, 0.1f); m.Paint(Hex(0xB89A66)).Box(0f, 0f, 11f, 1.6f, 3f, 0.5f);
            // The valley temple, the boat, and a camp of the camel drivers
            m.Go(94f, -34f).Keep(26f, 26f); m.Paint(Hex(0xB59D74)); foreach (int s in new[] { -1, 1 }) m.Box(s * 10f, 0f, 0f, 2.4f, 5f, 22f).Box(s * 6.5f, 0f, -10f, 7f, 5f, 2.4f).Box(0f, 0f, s * 0f + 10f, 22f, 5f, 2.4f); for (int i = 0; i < 4; i++) foreach (int s in new[] { -1, 1 }) m.Paint(Hex(0x9C6F5C)).Box(s * 4f, 0f, -6f + i * 4f, 1.2f, 4.4f, 1.2f);
            for (int i = 0; i < 3; i++) { m.Go(-34f + i * 11f, -38f - i % 2 * 6f, m.Luck(-20f, 20f)); m.Keep(8f, 7f); Awning(m, m.Pick(Hex(0x8E3B2E), Hex(0x2D4F66), Hex(0xB98B3A))); }
            for (int i = 0; i < 15; i++) { float a = i * 2.4f, r = m.Luck(24f, 130f), x = Mathf.Cos(a) * r, z = -Mathf.Abs(Mathf.Sin(a)) * r - 22f; if (!m.Free(new Vector2(x, z), 2f)) continue; m.Go(x, z); m.Palm(0f, 0f, m.Luck(0.9f, 1.3f)); }
            Board(m, 10f, 10f, 45f, "GIZA", "THE GREAT PYRAMID OF KHUFU", "2560 BC"); foreach (var (x, z) in new[] { (-13f, 13f), (-14f, -12f), (36f, -10f), (0f, 18f) }) Torch(m, x, z);
            m.Go(0f, 0f); m.Haunt(0f, 0f, 11f); m.Haunt(-24f, -28f, 8f); m.Haunt(44f, -14f, 8f); m.Haunt(88f, 8f, 6f); m.Haunt(66f, 24f, 6f);
        }

        /// <summary>A cloth on poles, with rugs under it.</summary>
        public static void Awning(Mason m, Color cloth)
        {
            m.Paint(Hex(0x6B4F36)); foreach (int a in new[] { -1, 1 }) { m.Column(a * 2.6f, 0f, 0f, 0.06f, 2.7f, -1f, 5, false); foreach (int b in new[] { -1, 1 }) m.Column(a * 2.8f, 0f, b * 2.2f, 0.05f, 1.6f, -1f, 5, false); }
            for (int i = 0; i < 6; i++) foreach (int s in new[] { -1, 1 }) { float x0 = -2.9f + i * 0.967f, x1 = x0 + 0.967f; m.Paint((i & 1) == 0 ? cloth : Pen.Shade(cloth, 1.35f)); Vector3 a = new Vector3(x0, 2.7f, 0f), b = new Vector3(x1, 2.7f, 0f), c = new Vector3(x1, 1.6f, s * 2.4f), d = new Vector3(x0, 1.6f, s * 2.4f); if (s > 0) m.pen.Quad(a, d, c, b); else m.pen.Quad(a, b, c, d); }
            m.Paint(Hex(0x93372E)).Trim(0f, 0.04f, 0f, 4.6f, 0.05f, 2.8f).Paint(Hex(0xD9B36A)).Trim(0f, 0.08f, 0f, 3.6f, 0.03f, 1.9f); foreach (int s in new[] { -1, 1 }) m.Paint(m.Pick(Hex(0x2F6F6A), Hex(0xB4562E), Hex(0x6A3F78))).Trim(s * 1.7f, 0.1f, 0.8f, 0.8f, 0.25f, 0.5f);
        }

        public static void Fire(Mason m, float x, float z)
        {
            m.Go(x, z); for (int i = 0; i < 9; i++) { float a = i * Mathf.PI * 2f / 9f; m.Paint(Pen.Shade(Hex(0x7C7873), m.Luck(0.8f, 1.1f))); m.pen.Boulder(new Vector3(Mathf.Cos(a) * 0.75f, 0.1f, Mathf.Sin(a) * 0.75f), Vector3.one * 0.38f, 0.2f); }
            m.Paint(Hex(0x4A3524)); for (int i = 0; i < 4; i++) { float a = i * Mathf.PI / 2f + 0.3f; m.pen.Tube(new Vector3(Mathf.Cos(a) * 0.55f, 0.06f, Mathf.Sin(a) * 0.55f), new Vector3(0f, 0.5f, 0f), 0.07f, 0.06f, 5); }
            m.Shine(Hex(0xFF7A28)); m.pen.Tube(new Vector3(0f, 0.15f, 0f), new Vector3(0.05f, 1.05f, 0f), 0.27f, 0.02f, 7); m.Shine(Hex(0xFFC64A)); m.pen.Tube(new Vector3(0f, 0.15f, 0f), new Vector3(-0.04f, 0.72f, 0.02f), 0.17f, 0.02f, 7); m.Drum(0f, 0f, 0f, 0.7f, 0.5f); m.lamps.Add((new Vector3(x, m.Ground(x, z) + 1.3f, z), new Color(1f, 0.55f, 0.25f)));
        }
    }
}
