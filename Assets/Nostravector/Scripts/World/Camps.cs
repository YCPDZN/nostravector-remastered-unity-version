using UnityEngine;

namespace Nostravector
{
    /// <summary>The four camps in the wild: under Everest, in the Rocky Mountains, in the Sahara and in the Gobi.</summary>
    public static class Camps
    {
        static Color Hex(int rgb) => Mason.Hex(rgb);
        static readonly Color Wood = Hex(0x7B5637), Bark = Hex(0x5C4330);

        static void Post(Mason m, float x, float z, string first, string second)
        {
            m.Go(x, z, Mathf.Atan2(x, z) * Mathf.Rad2Deg); m.Paint(Bark).Column(0f, 0f, 0f, 0.09f, 2.6f, -1f, 6);
            m.Paint(Wood).Trim(0f, 1.9f, -0.06f, 2.9f, 0.5f, 0.1f).Trim(0f, 1.3f, -0.06f, 2.9f, 0.4f, 0.1f); m.Paint(Hex(0xF2E3B6)); m.pen.Write(first, new Vector3(0f, 2.15f, -0.13f), 0.2f); m.pen.Write(second, new Vector3(0f, 1.5f, -0.13f), 0.15f);
        }

        static void Crate(Mason m, float x, float z, float size, Color c) { m.Paint(c).Box(x, 0f, z, size, size * 0.8f, size).Paint(Pen.Shade(c, 0.7f)).Trim(x, size * 0.32f, z, size + 0.04f, size * 0.12f, size + 0.04f); }

        /// <summary>A round tent for climbers.</summary>
        static void Tent(Mason m, float x, float z, float way, Color c)
        {
            m.Go(x, z, way).Keep(4.4f, 5f); m.Paint(c);
            for (int i = 0; i < 8; i++) { float a = Mathf.PI * i / 8f, b = Mathf.PI * (i + 1) / 8f; m.Paint(Pen.Shade(c, (i & 1) == 0 ? 1f : 0.84f)); Vector3 P(float t, float zz, float k) => new Vector3(-Mathf.Cos(t) * 1.8f * k, Mathf.Sin(t) * 1.7f * k, zz); m.pen.Quad(P(a, -1.6f, 1f), P(a, 1.4f, 1f), P(b, 1.4f, 1f), P(b, -1.6f, 1f)); m.pen.Quad(P(a, 1.4f, 1f), P(a, 2.2f, 0.4f), P(b, 2.2f, 0.4f), P(b, 1.4f, 1f)); m.pen.Triangle(P(a, -1.6f, 1f), P(b, -1.6f, 1f), new Vector3(0f, 0f, -1.6f)); }
            m.Paint(Hex(0x20242A)); m.pen.Triangle(new Vector3(-0.6f, 0f, -1.63f), new Vector3(0f, 1.35f, -1.63f), new Vector3(0.6f, 0f, -1.63f)); m.Block(0f, 0f, 0f, 3f, 1.6f, 3.4f);
        }

        /// <summary>Five colours on a string: sky, cloud, fire, water, earth.</summary>
        static void Flags(Mason m, Vector3 a, Vector3 b)
        {
            m.Go(0f, 0f); Color[] five = { Hex(0x2F6FC4), Hex(0xF3F2EC), Hex(0xC9332E), Hex(0x2F9A58), Hex(0xF0C23A) }; int n = Mathf.Max(6, Mathf.RoundToInt((b - a).magnitude / 0.62f));
            Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (Mathf.Sin(t * Mathf.PI) * (b - a).magnitude * 0.09f);
            m.Paint(Hex(0xD6D2C4)); for (int i = 0; i < 10; i++) m.Bar(P(i / 10f), P((i + 1) / 10f), 0.015f, 3);
            for (int i = 0; i < n; i++) { Vector3 p = P((i + 0.15f) / n), q = P((i + 0.85f) / n), down = Vector3.down * 0.5f + Vector3.Cross(b - a, Vector3.up).normalized * m.Luck(-0.16f, 0.16f); m.Paint(five[i % 5]); m.pen.Quad(p + down, p, q, q + down); }
        }

        static void Rocks(Mason m, int count, float near, float far, float size, Color c) { for (int i = 0; i < count; i++) { float a = i * 2.4f + 0.7f, r = m.Luck(near, far), s = m.Luck(0.4f, 1f) * size; float x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r; if (!m.Free(new Vector2(x, z), s * 0.6f)) continue; m.Go(x, z); m.Paint(Pen.Shade(c, m.Luck(0.8f, 1.1f))); m.pen.Boulder(new Vector3(0f, s * 0.2f, 0f), new Vector3(s, s * 0.75f, s * 0.9f), 0.22f); if (s > 0.8f) m.Drum(0f, 0f, 0f, s * 0.42f, s * 0.5f); } }

        public static void Everest(Mason m)
        {
            // The chorten in the middle of it all, with the lines of flags
            m.Go(0f, 11f).Keep(5f, 5f); var white = Hex(0xEDEBE4); m.Paint(Hex(0x9A948A)).Box(0f, -0.6f, 0f, 4.4f, 1.4f, 4.4f).Paint(white).Box(0f, 0.8f, 0f, 3.2f, 0.9f, 3.2f).Box(0f, 1.7f, 0f, 2.6f, 0.7f, 2.6f); m.pen.Dome(new Vector3(0f, 2.4f, 0f), new Vector3(1.2f, 1.4f, 1.2f), 0f, 1f, 16, 5); m.Paint(Hex(0xE3B53C)).Trim(0f, 3.7f, 0f, 0.8f, 0.7f, 0.8f); m.pen.Tube(new Vector3(0f, 4.4f, 0f), new Vector3(0f, 6.2f, 0f), 0.36f, 0.05f, 10);
            m.Paint(Hex(0x26303C)); for (int s = 0; s < 4; s++) { m.Go(0f, 11f, s * 90f); foreach (int k in new[] { -1, 1 }) m.pen.Box(k * 0.18f, 4.12f, -0.42f, 0.18f, 0.1f, 0.04f); }
            float g = m.Ground(0f, 11f); foreach (var (x, z) in new[] { (15f, 14f), (-15f, 12f), (12f, -5f), (-13f, -6f), (3f, 27f) }) { m.Go(x, z); m.Paint(Bark).Column(0f, 0f, 0f, 0.07f, 3.4f, 0.05f, 5); Flags(m, new Vector3(0f, g + 6f, 11f), new Vector3(x, m.Ground(x, z) + 3.3f, z)); }
            Color[] tents = { Hex(0xF08A24), Hex(0xE2B21F), Hex(0xC93B2F), Hex(0x2E7FC1), Hex(0xF08A24), Hex(0xE2B21F), Hex(0x3E9A5E) }; for (int i = 0; i < tents.Length; i++) { float a = Mathf.PI * (0.98f + i * 0.17f) + (i > 3 ? 0.5f : 0f); Tent(m, Mathf.Cos(a) * 14.6f, Mathf.Sin(a) * 14.6f, 90f - a * Mathf.Rad2Deg, tents[i]); }
            // The big mess tent, stores, a stretcher of ladders for the icefall
            m.Go(-13f, 3f, -90f).Keep(8f, 5f); m.Paint(Hex(0xD9D4C4)).Box(0f, 0f, 0f, 6.4f, 1.9f, 4f); m.Paint(Hex(0x3E6C9E)).Roof(0f, 1.9f, 0f, 7f, 4.6f, 1.3f, 0.96f); m.Shine(Mason.WarmWindow).Trim(0f, 0.2f, -2.03f, 1.4f, 1.5f, 0.05f); m.Go(12f, 3f); for (int i = 0; i < 6; i++) Crate(m, i % 3 * 1.1f, i / 3 * 1.2f, 0.95f, m.Pick(Hex(0x3C6E8F), Wood, Hex(0xC0632C))); m.Go(12f, 6.4f); m.Paint(Hex(0xC9CED4)); foreach (int s in new[] { -1, 1 }) m.Bar(new Vector3(-0.4f, 0.1f, s * 0.25f), new Vector3(2.6f, 2.3f, s * 0.25f), 0.04f); for (int i = 0; i < 8; i++) m.Bar(new Vector3(-0.2f + i * 0.36f, 0.25f + i * 0.264f, -0.25f), new Vector3(-0.2f + i * 0.36f, 0.25f + i * 0.264f, 0.25f), 0.03f, 4);
            for (int i = 0; i < 7; i++) { m.Paint(Hex(i % 2 == 0 ? 0xE6A32A : 0x3E8F6E)); m.pen.Tube(new Vector3(-1.2f + i * 0.26f, 0f, -1.4f), new Vector3(-1.2f + i * 0.26f, 0.75f, -1.4f), 0.11f, 0.08f, 8); }
            Marvels.Fire(m, 0f, 4.5f); Post(m, -5f, -8f, "SAGARMATHA", "EVEREST BASE CAMP"); Rocks(m, 34, 19f, 46f, 2.4f, Hex(0x807B76)); for (int k = 0; k < 6; k++) { m.Go(-6.5f, 9f + k * 0.01f); m.Paint(Pen.Shade(Hex(0x8C867E), 0.85f + 0.05f * k)); m.pen.Boulder(new Vector3(0f, 0.2f + k * 0.34f, 0f), Vector3.one * (1f - k * 0.14f), 0.15f); }
            m.Go(0f, 0f); m.Haunt(0f, 0f, 5f); m.Haunt(-7f, 2f, 4f); m.Haunt(8f, 2f, 4f);
        }

        public static void Rockies(Mason m)
        {
            // The lodge: logs on stone, a tall chimney, a porch
            m.Go(0f, 16f).Keep(20f, 14f); var stone = Hex(0x7E7A75); m.Paint(stone).Box(0f, -2f, 0f, 17f, 2.8f, 10f); for (int i = 0; i < 9; i++) { m.Paint(Pen.Shade(Wood, 0.85f + 0.1f * (i & 1))).Trim(0f, 0.8f + i * 0.46f, 0f, 16f, 0.46f, 9f); m.pen.Tube(new Vector3(-8.5f, 1.03f + i * 0.46f, -4.5f), new Vector3(8.5f, 1.03f + i * 0.46f, -4.5f), 0.24f, 0.24f, 6); m.pen.Tube(new Vector3(-8f, 1.03f + i * 0.46f, -5f), new Vector3(-8f, 1.03f + i * 0.46f, 5f), 0.24f, 0.24f, 6); m.pen.Tube(new Vector3(8f, 1.03f + i * 0.46f, -5f), new Vector3(8f, 1.03f + i * 0.46f, 5f), 0.24f, 0.24f, 6); }
            m.Block(0f, 0.8f, 0f, 16.4f, 4.2f, 9.4f); m.Paint(Hex(0x3F5A46)).Roof(0f, 4.9f, 0f, 19f, 13f, 5f, 0.97f); m.Paint(Wood); foreach (int s in new[] { -1, 1 }) { m.pen.Triangle(new Vector3(s * 8.05f, 4.9f, -4.6f), s < 0 ? new Vector3(s * 8.05f, 4.9f, 4.6f) : new Vector3(s * 8.05f, 8.5f, 0f), s < 0 ? new Vector3(s * 8.05f, 8.5f, 0f) : new Vector3(s * 8.05f, 4.9f, 4.6f)); }
            m.Paint(stone).Box(5.4f, 0f, 2f, 2.2f, 12f, 1.8f, 0.8f); foreach (float x in new[] { -5.4f, -2.8f, 2.8f, 5.4f }) { m.Paint(Hex(0x3A2B1E)).Trim(x, 1.9f, -4.72f, 1.5f, 1.6f, 0.1f); m.Shine(Mason.WarmWindow).Trim(x, 2f, -4.76f, 1.3f, 1.4f, 0.1f); } m.Paint(Hex(0x4A3322)).Trim(0f, 0.8f, -4.74f, 1.5f, 2.5f, 0.12f);
            m.Paint(Pen.Shade(Wood, 0.9f)).Box(0f, 0.4f, -6.4f, 15f, 0.4f, 3f).Steps(0f, 0f, -8.6f, 3f, 0.8f, 1.6f, 0f, 4); foreach (float x in new[] { -7f, -3f, 3f, 7f }) m.Paint(Bark).Column(x, 0.8f, -7.6f, 0.16f, 3.7f, -1f, 7); m.Paint(Hex(0x3F5A46)); m.pen.Block(new Vector3(-8f, 4.4f, -8f), new Vector3(8f, 4.4f, -8f), new Vector3(8f, 5.1f, -4.5f), new Vector3(-8f, 5.1f, -4.5f), new Vector3(-8f, 4.6f, -8f), new Vector3(8f, 4.6f, -8f), new Vector3(8f, 5.3f, -4.5f), new Vector3(-8f, 5.3f, -4.5f));
            m.Paint(Hex(0xEEE8D8)); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) m.Bar(new Vector3(s * 0.15f, 4f, -8.05f), new Vector3(s * (0.5f + i * 0.22f), 4.5f + i * 0.12f, -8.1f), 0.035f, 4); m.Sign(0f, 5f, -8.1f, 7f, 0.9f, "TIMBERLINE", Hex(0x4A3322), Hex(0xF2D79A), 0.52f);
            Marvels.Fire(m, 0f, 0f); for (int i = 0; i < 5; i++) { float a = Mathf.PI * (0.9f + i * 0.3f); m.Go(Mathf.Cos(a) * 3f, Mathf.Sin(a) * 3f, 90f - a * Mathf.Rad2Deg); m.Paint(Bark); m.pen.Tube(new Vector3(-0.9f, 0.28f, 0f), new Vector3(0.9f, 0.28f, 0f), 0.28f, 0.28f, 8); m.Block(0f, 0f, 0f, 1.8f, 0.55f, 0.5f); }
            m.Go(-14f, 6f, 30f); for (int r = 0; r < 4; r++) for (int i = 0; i < 6 - r; i++) { m.Paint(Pen.Shade(Wood, m.Luck(0.8f, 1.15f))); m.pen.Tube(new Vector3(-1.4f + i * 0.5f + r * 0.25f, 0.24f + r * 0.43f, -0.9f), new Vector3(-1.4f + i * 0.5f + r * 0.25f, 0.24f + r * 0.43f, 0.9f), 0.24f, 0.24f, 7); } m.Block(0f, 0f, 0f, 3.2f, 1.6f, 1.8f); m.Go(-11f, 3f); m.Paint(Bark).Column(0f, 0f, 0f, 0.4f, 0.7f, -1f, 9); m.Paint(Hex(0xA8AFB8)).Trim(0.1f, 0.8f, 0f, 0.4f, 0.24f, 0.06f); m.Paint(Wood).Bar(new Vector3(0f, 0.8f, 0f), new Vector3(-0.6f, 1.6f, 0f), 0.03f, 4);
            m.Go(13f, 4f, 60f); m.Paint(Hex(0xA03A28)); for (int i = 0; i < 8; i++) { float t = -1f + i / 4f, u = t + 0.25f, a = 0.55f * Mathf.Sqrt(1f - t * t), b = 0.55f * Mathf.Sqrt(Mathf.Max(0f, 1f - u * u)); float ya = 0.55f + t * t * 0.3f, yb = 0.55f + u * u * 0.3f; foreach (int s in new[] { -1, 1 }) m.pen.Quad(new Vector3(t * 2.6f, 0.05f, 0f), new Vector3(t * 2.6f, ya, s * a), new Vector3(u * 2.6f, yb, s * b), new Vector3(u * 2.6f, 0.05f, 0f)); } m.Block(0f, 0f, 0f, 5f, 0.6f, 0.9f);
            for (int i = 0; i < 90; i++) { float a = i * 2.4f, r = m.Luck(24f, 78f), x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r; if (!m.Free(new Vector2(x, z), 3f)) continue; m.Go(x, z); m.Pine(0f, 0f, m.Luck(1.1f, 2.3f)); }
            Post(m, -6f, -10f, "THE ROCKY MOUNTAINS", "MIND THE BEARS"); Rocks(m, 22, 19f, 60f, 2.6f, stone); m.Go(0f, 0f); m.Haunt(0f, 0f, 6f); m.Haunt(-9f, 2f, 4f); m.Haunt(9f, -4f, 5f);
        }

        public static void Sahara(Mason m)
        {
            m.Go(0f, 17f).Keep(24f, 16f); m.Paint(Hex(0x7E9A4B)); for (int i = 0; i < 28; i++) { float a = i * Mathf.PI / 14f, b = (i + 1) * Mathf.PI / 14f; Vector3 P(float t, float k, float y) => new Vector3(Mathf.Cos(t) * 11f * k, y, Mathf.Sin(t) * 7f * k); m.Paint(Hex(0x2C8391)); m.pen.Triangle(new Vector3(0f, 0.12f, 0f), P(b, 0.8f, 0.12f), P(a, 0.8f, 0.12f)); m.Paint(Hex(0x7E9A4B)); m.pen.Quad(P(a, 0.79f, 0.13f), P(b, 0.79f, 0.13f), P(b, 1.12f, 0.05f), P(a, 1.12f, 0.05f)); if (m.Luck() < 0.7f) for (int k = 0; k < 4; k++) { m.Paint(Pen.Shade(Hex(0x6E9444), m.Luck(0.8f, 1.2f))); var r = P(a + m.Luck(0f, 0.2f), m.Luck(0.8f, 1f), 0.1f); m.pen.Tube(r, r + new Vector3(m.Luck(-0.2f, 0.2f), m.Luck(0.8f, 1.7f), m.Luck(-0.2f, 0.2f)), 0.05f, 0.005f, 3, false); } }
            for (int i = 0; i < 30; i++) { float a = i * 2.4f, r = m.Luck(1.1f, 1.9f), x = Mathf.Cos(a) * 11f * r, z = 17f + Mathf.Sin(a) * 8f * r; if (x * x + z * z < 170f || (x - 11f) * (x - 11f) + (z + 11f) * (z + 11f) < 30f) continue; m.Go(x, z); m.Palm(0f, 0f, m.Luck(0.8f, 1.35f)); }
            // Black tents, a well and the caravan's bundles
            for (int i = 0; i < 4; i++) { float a = Mathf.PI * (1.0f + i * 0.24f); if (i == 3) a += 0.35f; m.Go(Mathf.Cos(a) * 17.5f, Mathf.Sin(a) * 17.5f, 90f - a * Mathf.Rad2Deg); m.Keep(7f, 6f); Marvels.Awning(m, m.Pick(Hex(0x3A2F2A), Hex(0x5E2F28), Hex(0x2F4A5C))); }
            m.Go(-9f, 7f); m.Paint(Hex(0xB99A6C)).Column(0f, 0f, 0f, 1.1f, 0.9f, 1.1f, 14).Paint(Hex(0x1E3B42)).Disc(0f, 0f, 0.8f, 0.92f, 12); m.Paint(Bark); foreach (int s in new[] { -1, 1 }) m.Trim(s * 1f, 0.8f, 0f, 0.14f, 1.8f, 0.14f); m.pen.Tube(new Vector3(-1.1f, 2.5f, 0f), new Vector3(1.1f, 2.5f, 0f), 0.08f, 0.08f, 6); m.Bar(new Vector3(0f, 2.5f, 0f), new Vector3(0f, 1.3f, 0f), 0.02f, 3); m.pen.Tube(new Vector3(0f, 1f, 0f), new Vector3(0f, 1.35f, 0f), 0.16f, 0.2f, 8);
            for (int i = 0; i < 10; i++) { m.Go(9f + i % 4 * 0.9f, 4f + i / 4 * 0.9f, m.Luck(0f, 90f)); m.Paint(m.Pick(Hex(0xA8683A), Hex(0xC79A5A), Hex(0x8E3B2E))); if (i % 3 == 0) { m.pen.Dome(new Vector3(0f, 0.35f, 0f), new Vector3(0.3f, 0.42f, 0.3f), -0.8f, 1f, 10, 5); m.pen.Tube(new Vector3(0f, 0.7f, 0f), new Vector3(0f, 0.95f, 0f), 0.1f, 0.15f, 8); } else m.Box(0f, 0f, 0f, 0.8f, 0.45f, 0.5f); }
            Marvels.Fire(m, 0f, -2f); Post(m, -7f, -8f, "THE SAHARA", "TIMBUKTU 52 DAYS"); Rocks(m, 16, 24f, 50f, 1.8f, Hex(0xB98F5E)); m.Go(0f, 0f); m.Haunt(0f, 0f, 7f); m.Haunt(-10f, 3f, 4f); m.Haunt(9f, 0f, 4f);
        }

        public static void Gobi(Mason m)
        {
            void Ger(float x, float z, float way, Color door)
            {
                m.Go(x, z, way).Keep(8f, 8f); var felt = Hex(0xEDE8DB); m.Paint(felt).Column(0f, 0f, 0f, 3f, 1.75f, 3f, 20); m.pen.Tube(new Vector3(0f, 1.75f, 0f), new Vector3(0f, 2.95f, 0f), 3.15f, 0.6f, 20); m.Paint(Wood); m.pen.Ring(new Vector3(0f, 2.98f, 0f), 0.42f, 0.66f, 0.12f, 14); m.Paint(Hex(0x2F5F9E)); foreach (float y in new[] { 0.5f, 1.3f }) m.pen.Tube(new Vector3(0f, y, 0f), new Vector3(0f, y + 0.09f, 0f), 3.03f, 3.03f, 20, false);
                m.Paint(door).Trim(0f, 0f, -2.98f, 1.1f, 1.6f, 0.2f); m.Paint(Hex(0xE3B53C)).Trim(0f, 0.7f, -3.1f, 0.7f, 0.12f, 0.03f).Trim(0f, 0.3f, -3.1f, 0.12f, 1f, 0.03f); m.Paint(Hex(0x4A4E54)).Column(0.5f, 2.4f, 0.4f, 0.09f, 1.7f, -1f, 6, false);
            }
            for (int i = 0; i < 5; i++) { float a = Mathf.PI * (0.16f + i * 0.21f); Ger(Mathf.Cos(a) * 17f, Mathf.Sin(a) * 17f, 90f - a * Mathf.Rad2Deg, m.Pick(Hex(0xC4551F), Hex(0xB5342B), Hex(0x2F6F8E))); }
            // A saurian that the wind dug out
            m.Go(-25f, -15f, 40f).Keep(16f, 9f); var bone = Hex(0xE9DFC4); m.Paint(Hex(0xC7A877)).Sheet(0f, 0f, 15f, 7f, 0.08f); m.Paint(bone); for (int i = 0; i < 18; i++) { float x = -6.4f + i * 0.72f, y = 0.5f + 0.5f * Mathf.Sin(i / 17f * Mathf.PI); m.pen.Tube(new Vector3(x, y, 0f), new Vector3(x + 0.5f, y, 0f), 0.09f + 0.14f * Mathf.Sin(i / 17f * Mathf.PI), 0.09f + 0.14f * Mathf.Sin(i / 17f * Mathf.PI), 6); if (i > 5 && i < 13) foreach (int s in new[] { -1, 1 }) { float w = 1.5f * Mathf.Sin((i - 4) / 10f * Mathf.PI); m.Bar(new Vector3(x, y, 0f), new Vector3(x + 0.1f, y + 0.25f, s * w), 0.06f, 4).Bar(new Vector3(x + 0.1f, y + 0.25f, s * w), new Vector3(x + 0.25f, 0.05f, s * w * 1.12f), 0.05f, 4); } }
            m.pen.Box(7.2f, 0.75f, 0f, 1.7f, 0.7f, 0.8f, 0.7f); m.Paint(Hex(0x4A3D2A)); foreach (int s in new[] { -1, 1 }) m.pen.Box(6.9f, 0.9f, s * 0.4f, 0.4f, 0.3f, 0.08f); m.Paint(bone); for (int i = 0; i < 6; i++) m.pen.Tube(new Vector3(6.7f + i * 0.25f, 0.42f, 0.33f), new Vector3(6.7f + i * 0.25f, 0.2f, 0.33f), 0.05f, 0.01f, 4); m.Paint(Bark); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Trim(a * 7.6f, 0f, b * 3.6f, 0.08f, 0.7f, 0.08f); m.Paint(Hex(0xE8C547)); foreach (int b in new[] { -1, 1 }) m.Bar(new Vector3(-7.6f, 0.6f, b * 3.6f), new Vector3(7.6f, 0.6f, b * 3.6f), 0.015f, 3);
            // The ovoo: stones, a pole and blue silk
            m.Go(12f, -1f).Keep(5f, 5f); for (int i = 0; i < 40; i++) { float a = i * 2.4f, t = i / 40f, r = (1f - t) * 1.9f; m.Paint(Pen.Shade(Hex(0x9A8F80), m.Luck(0.8f, 1.12f))); m.pen.Boulder(new Vector3(Mathf.Cos(a) * r, 0.15f + t * 1.5f, Mathf.Sin(a) * r), Vector3.one * m.Luck(0.45f, 0.8f), 0.2f); } m.Drum(0f, 0f, 0f, 1.6f, 1.2f); m.Paint(Bark).Bar(new Vector3(0f, 1.2f, 0f), new Vector3(0f, 4.2f, 0f), 0.06f); float g = m.Ground(12f, -1f); for (int i = 0; i < 5; i++) { float a = i * Mathf.PI * 0.4f; Flags(m, new Vector3(12f, g + 4.1f, -1f), new Vector3(12f + Mathf.Cos(a) * 3f, g + 0.3f, -1f + Mathf.Sin(a) * 3f)); }
            // A corral, and the solar panels everybody has here
            m.Go(-14f, 2f).Keep(12f, 12f); m.Paint(Wood); for (int i = 0; i < 16; i++) { if (i == 13) continue; float a = i * Mathf.PI / 8f, b = (i + 1) * Mathf.PI / 8f; Vector3 p = new Vector3(Mathf.Cos(a) * 5f, 0f, Mathf.Sin(a) * 5f), q = new Vector3(Mathf.Cos(b) * 5f, 0f, Mathf.Sin(b) * 5f); m.Trim(p.x, 0f, p.z, 0.14f, 1.3f, 0.14f); foreach (float y in new[] { 0.5f, 1f }) m.Bar(p + Vector3.up * y, q + Vector3.up * y, 0.05f, 4); }
            for (int i = 0; i < 3; i++) { m.Go(23f, 8f + i * 2.4f, -90f); m.Paint(Hex(0x9AA2AC)).Column(0f, 0f, 0f, 0.06f, 1.1f, -1f, 5); m.Paint(Hex(0x1C3560)); m.pen.Block(new Vector3(-1f, 0.7f, -0.6f), new Vector3(1f, 0.7f, -0.6f), new Vector3(1f, 1.5f, 0.6f), new Vector3(-1f, 1.5f, 0.6f), new Vector3(-1f, 0.76f, -0.6f), new Vector3(1f, 0.76f, -0.6f), new Vector3(1f, 1.56f, 0.6f), new Vector3(-1f, 1.56f, 0.6f)); }
            Marvels.Fire(m, 0f, 0f); Post(m, -6f, -10f, "THE GOBI", "ULAANBAATAR 11 DAYS"); Rocks(m, 26, 26f, 54f, 1.5f, Hex(0xA68B6A)); m.Go(0f, 0f); m.Haunt(0f, 0f, 7f); m.Haunt(6f, 7f, 4f); m.Haunt(-18f, -9f, 4f);
        }
    }
}
