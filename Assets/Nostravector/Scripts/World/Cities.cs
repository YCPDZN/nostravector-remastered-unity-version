using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The cities. Each has its square in the middle, where people meet and the teleporter stands, its landmarks where they belong around
    /// it (closer together than on the old Earth), and houses in its own manner in between. x is east, z is north, in metres.
    /// </summary>
    public static class Cities
    {
        static Color Hex(int rgb) => Mason.Hex(rgb);
        static readonly Color Leaf = Hex(0x4F7A3C), Steel = Hex(0x8E98A6), White = Hex(0xEDEBE4), Glass = Hex(0x33485E), Slate = Hex(0x4A5564), Water = Hex(0x2B6C86);

        /// <summary>The middle of the town: paved, open, with benches and people.</summary>
        static void Square(Mason m, float r, Color stone, Color ring)
        {
            m.Go(0f, 0f).Keep(r * 2f, r * 2f);
            m.Paint(stone).Disc(0f, 0f, r, 0.15f, 36);
            m.Paint(ring).Disc(0f, 0f, r * 0.62f, 0.17f, 36, r * 0.55f).Disc(0f, 0f, r, 0.17f, 36, r - 1.2f);
            for (int i = 0; i < 8; i++)
            {
                float a = (i + 0.5f) * Mathf.PI / 4f;
                if ((i & 1) == 0) m.Bench(Mathf.Cos(a) * r * 0.82f, Mathf.Sin(a) * r * 0.82f, 90f - a * Mathf.Rad2Deg + 180f); else m.Lamp(Mathf.Cos(a) * r * 0.9f, Mathf.Sin(a) * r * 0.9f);
            }
            m.Haunt(0f, 0f, r * 0.75f); m.Haunt(r * 0.5f, 0f, r * 0.5f); m.Haunt(-r * 0.5f, r * 0.2f, r * 0.5f);
        }

        static void Park(Mason m, float x, float z, float w, float d, Action<float, float, float> plant, float apart = 11f, bool yard = false)
        {
            m.Go(x, z).Keep(w, d).Paint(Hex(0x55803F)).Sheet(0f, 0f, w, d, 0.08f);
            if (yard) m.Paint(Hex(0x9A9080)).Sheet(Churchyard.Gate.x, -23.4f, 1.9f, 11.4f, 0.11f);
            else m.Paint(Hex(0xBFAE8C)).Sheet(0f, 0f, 2.6f, d, 0.10f).Sheet(0f, 0f, w, 2.6f, 0.10f);
            for (float a = -w * 0.5f + apart * 0.5f; a < w * 0.5f; a += apart)
                for (float b = -d * 0.5f + apart * 0.5f; b < d * 0.5f; b += apart)
                {
                    float px = a + m.Luck(-2.4f, 2.4f), pz = b + m.Luck(-2.4f, 2.4f);
                    if (Mathf.Abs(px) < 2.6f || Mathf.Abs(pz) < 2.6f) continue;
                    m.Go(x, z);
                    float size = m.Luck(0.8f, 1.35f);
                    // Within the walls of the churchyard, and on the way to its gate, nothing else grows. The dice fall as before, so the city stays as it was
                    if (yard && (Mathf.Abs(px) < 24.5f && Mathf.Abs(pz) < 20.5f || pz < 0f && px > -14f && px < 1f)) continue;
                    plant(px, pz, size);
                }
            if (!yard) m.Go(x, z).Haunt(0f, 0f, Mathf.Min(w, d) * 0.4f);
        }

        // ============================================================ New London

        public static void London(Mason m)
        {
            var wet = Mason.Along(Sights.Thames, 24f);
            m.Pave(212f, Hex(0xA39F95), wet).Quay(Sights.Thames, 21f, Hex(0x8B8579));
            Color stone = Hex(0xC9B78E), dark = Hex(0x4B5058), brick = Hex(0x8A4B38);
            Square(m, 23f, Hex(0xB9B4A8), Hex(0x8E897D));
            // Nelson, with his lions
            m.Go(0f, 9f); m.Paint(Hex(0xB9B2A2)).Box(0f, 0f, 0f, 4.4f, 1.6f, 4.4f).Box(0f, 1.6f, 0f, 2.8f, 1.8f, 2.8f).Column(0f, 3.4f, 0f, 0.85f, 14f, 0.7f, 14).Box(0f, 17.4f, 0f, 1.9f, 0.7f, 1.9f);
            m.Statue(0f, 18.1f, 0f, 1.5f, Hex(0x6B6A62));
            foreach (int s in new[] { -1, 1 }) m.Paint(Hex(0x3E423F)).Box(s * 3.6f, 0f, -1.6f, 1.2f, 1.1f, 2.6f, 0.8f).Trim(s * 3.6f, 0.9f, -2.6f, 0.9f, 0.9f, 0.9f, 0.8f);

            m.Road(-205f, 34f, 205f, 34f, 10f); m.Road(-205f, -44f, -27f, -44f, 9f); m.Road(27f, -30f, 205f, -36f, 9f);
            m.Road(30f, -28f, 30f, 205f, 9f); m.Road(-30f, -40f, -30f, 205f, 9f); m.Road(-120f, 40f, -120f, 175f, 8f); m.Road(112f, 40f, 112f, 175f, 8f); m.Road(-190f, 110f, 190f, 110f, 9f); m.Road(-190f, -160f, 190f, -140f, 9f);

            // The Palace of Westminster and Elizabeth Tower
            m.Go(-84f, -58f, 4f).Keep(78f, 22f);
            m.Paint(stone).Box(0f, -4f, 0f, 70f, 17f, 13f);
            m.Windows(0f, 1f, 0f, 70f, 11f, 13f, 3.6f, 2f, Hex(0x3B3A33), 0.5f, 0.45f, 0.75f);
            m.Paint(dark).Roof(0f, 13f, 0f, 70f, 13f, 4.5f, 0.97f);
            m.Paint(Pen.Shade(stone, 1.06f)); for (int i = 0; i <= 14; i++) foreach (int s in new[] { -1, 1 }) { m.Trim(-35f + i * 5f, 0f, s * 6.9f, 0.7f, 15.4f, 0.8f); m.Trim(-35f + i * 5f, 15.4f, s * 6.9f, 0.6f, 1.8f, 0.6f, 0.05f); }
            m.Paint(stone).Box(-37f, -4f, 0f, 13f, 35f, 13f); m.Windows(-37f, 2f, 0f, 13f, 27f, 13f, 5f, 3f, Hex(0x3B3A33), 0.3f, 0.45f, 0.75f);
            m.Paint(stone); foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) m.Trim(-37f + sx * 6.3f, 0f, sz * 6.3f, 2f, 34f, 2f).Trim(-37f + sx * 6.3f, 34f, sz * 6.3f, 2f, 3.4f, 2f, 0.05f);
            m.Go(-84f, -58f, 4f); m.Paint(stone).Box(41f, -4f, 1f, 8.4f, 40f, 8.4f);
            m.Paint(Pen.Shade(stone, 0.9f)); for (int i = -1; i <= 1; i++) foreach (int s in new[] { -1, 1 }) { m.Trim(41f + i * 2.6f, 0f, 1f + s * 4.25f, 0.5f, 34f, 0.3f); m.Trim(41f + s * 4.25f, 0f, 1f + i * 2.6f, 0.3f, 34f, 0.5f); }
            m.Paint(stone).Box(41f, 36f, 1f, 9.4f, 8.6f, 9.4f);
            for (int side = 0; side < 4; side++)
            {
                m.Go(-84f, -58f, 4f); var keep = m.pen.Frame;
                m.pen.Within(new Vector3(41f, 40.3f, 1f), side * 90f);
                m.pen.Shine(Hex(0xFFF3D0)); m.pen.Tube(new Vector3(0f, 0f, -4.72f), new Vector3(0f, 0f, -4.84f), 3.3f, 3.3f, 24);
                m.pen.Paint(Hex(0x1E2430)); m.pen.Box(0f, 0.9f, -4.92f, 0.28f, 2.4f, 0.06f); m.pen.Box(0.85f, 0f, -4.92f, 1.8f, 0.34f, 0.06f);
                m.pen.Frame = keep;
            }
            m.Paint(dark).Box(41f, 44.6f, 1f, 8.6f, 3.4f, 8.6f, 0.72f); m.Paint(Hex(0xC9A24A)).Trim(41f, 48f, 1f, 5.4f, 2.4f, 5.4f); m.Paint(dark).Trim(41f, 50.4f, 1f, 6f, 8.4f, 6f, 0.03f);
            m.Haunt(20f, 14f, 9f);
            Commons(m, stone, dark);

            // Westminster Bridge and the Eye beyond it
            m.Bridge(-27f, -48f, -33f, -112f, 9f, Hex(0x8E8F86), Hex(0x4E7A58));
            m.Wheel(22f, -118f, 8f, 27f, Hex(0xD9DEE6), Hex(0x7FB8FF));

            // St Paul's
            m.Go(72f, 74f).Keep(38f, 62f);
            var portland = Hex(0xDAD4C4);
            m.Paint(portland).Box(0f, -0.5f, 0f, 17f, 14f, 54f).Box(0f, -0.5f, 2f, 34f, 14f, 15f);
            m.Windows(0f, 1f, 0f, 17f, 11f, 54f, 5.4f, 4f, Hex(0x3A4148), 0.3f, 0.35f, 0.6f);
            m.Paint(Hex(0x6E7680)).Roof(0f, 13.5f, -14f, 17f, 25f, 3.6f, 0.05f).Column(0f, 13f, 2f, 9.4f, 5f, 9.4f, 24).Paint(portland);
            for (int i = 0; i < 20; i++) { float a = i * Mathf.PI / 10f; m.Column(Mathf.Cos(a) * 8.6f, 18f, 2f + Mathf.Sin(a) * 8.6f, 0.4f, 6f, -1f, 6, false); }
            m.Column(0f, 18f, 2f, 7.4f, 6.5f, 7.4f, 24).Column(0f, 24f, 2f, 9.2f, 0.8f, 9.2f, 24);
            m.Paint(Hex(0x7F8A92)); m.pen.Dome(new Vector3(0f, 24.8f, 2f), new Vector3(8f, 9.4f, 8f), 0f, 1f, 26, 7); m.Drum(0f, 24.8f, 2f, 6.4f, 6f);
            m.Paint(portland).Column(0f, 33.6f, 2f, 1.5f, 4f, 1.2f, 10, false).Paint(Hex(0xD8B24A)); m.pen.Dome(new Vector3(0f, 38.4f, 2f), Vector3.one * 0.9f, -1f, 1f, 10, 5); m.Trim(0f, 39f, 2f, 0.2f, 2.4f, 0.2f).Trim(0f, 40.2f, 2f, 1.2f, 0.2f, 0.2f);
            foreach (int s in new[] { -1, 1 }) { m.Paint(portland).Box(s * 9f, -0.5f, -25f, 7f, 22f, 7f).Column(s * 9f, 21.5f, -25f, 2.6f, 5f, 2.2f, 10, false); m.Paint(Hex(0x7F8A92)); m.pen.Dome(new Vector3(s * 9f, 26.4f, -25f), new Vector3(2.4f, 3.4f, 2.4f), 0f, 1f, 12, 4); }
            m.Paint(portland).Steps(0f, 0f, -30.5f, 22f, 1.6f, 4f, 0f, 6); for (int i = 0; i < 6; i++) m.Column(-6.5f + i * 2.6f, 0f, -28f, 0.6f, 11f, 0.5f, 8);
            m.Roof(0f, 11.4f, -28f, 17f, 3.6f, 3.4f, 0f);

            // Tower Bridge
            var steelBlue = Hex(0x5C87A8);
            m.Bridge(124f, -38f, 130f, -122f, 9f, Hex(0x565B62), steelBlue, 1.4f);
            foreach (int s in new[] { -1, 1 })
            {
                m.Go(127f, -80f, 176f); m.Paint(Hex(0xB7AA8C));
                m.Arch(0f, -7f, s * 15f, 12.4f, 33f, 7f, 7.4f, 16f);
                m.Windows(0f, 14f, s * 15f, 12.4f, 11f, 7f, 3.6f, 2.6f, Hex(0x35393C), 0.4f);
                foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Paint(Hex(0xC4B897)).Trim(a * 6f, 0f, s * 15f + b * 3.3f, 1.7f, 28f, 1.7f).Trim(a * 6f, 28f, s * 15f + b * 3.3f, 1.7f, 4.4f, 1.7f, 0.05f);
                m.Paint(dark).Trim(0f, 26f, s * 15f, 9.6f, 8.4f, 5.4f, 0.1f);
                m.Paint(steelBlue); m.Go(127f, -80f, 176f);
                foreach (int a in new[] { -1, 1 }) for (int i = 0; i < 6; i++) { float t = i / 6f, u = (i + 1) / 6f; m.Bar(new Vector3(a * 4.4f, 18f * (1f - t) * (1f - t) + 2f, s * (18.5f + 22f * t)), new Vector3(a * 4.4f, 18f * (1f - u) * (1f - u) + 2f, s * (18.5f + 22f * u)), 0.32f); m.Bar(new Vector3(a * 4.4f, 1.4f, s * (18.5f + 22f * u)), new Vector3(a * 4.4f, 18f * (1f - u) * (1f - u) + 2f, s * (18.5f + 22f * u)), 0.09f, 4); }
            }
            m.Go(127f, -80f, 176f); m.Paint(steelBlue).Box(-3f, 19f, 0f, 2.2f, 2.8f, 24f).Box(3f, 19f, 0f, 2.2f, 2.8f, 24f);

            // The White Tower, and the glass that came later
            m.Go(172f, -14f).Keep(26f, 26f); m.Paint(Hex(0xC8C2B2)).Box(0f, -0.5f, 0f, 18f, 16f, 18f); m.Windows(0f, 2f, 0f, 18f, 12f, 18f, 4.5f, 4f, Hex(0x2C2F31), 0.2f, 0.25f, 0.5f);
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { m.Paint(Hex(0xC8C2B2)).Box(a * 9f, -0.5f, b * 9f, 4.4f, 20f, 4.4f); m.Paint(Hex(0x6A7078)); m.pen.Dome(new Vector3(a * 9f, 19.5f, b * 9f), new Vector3(2.2f, 2.8f, 2.2f), 0f, 1f, 10, 4); }
            m.Go(92f, -172f).Keep(28f, 28f); m.Paint(Hex(0x7FA3B8)); Spire(m, 13f, 92f, 8);
            m.Go(148f, 74f).Keep(22f, 22f); m.Paint(Hex(0x3F6478));
            for (int i = 0; i < 9; i++) { float a = i / 9f, b = (i + 1) / 9f, r0 = Swell(a) * 9f, r1 = Swell(b) * 9f; m.Paint(Hex((i & 1) == 0 ? 0x3F6478 : 0x2E4C5E)); m.pen.Tube(new Vector3(0f, a * 52f, 0f), new Vector3(0f, b * 52f, 0f), r0, Mathf.Max(r1, 0.2f), 18, false); }
            m.Drum(0f, 0f, 0f, 8f, 46f);
            static float Swell(float t) => t < 0.35f ? Mathf.Lerp(0.82f, 1f, t / 0.35f) : Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((t - 0.35f) / 0.65f, 2.2f)));

            // The green in the west, round the churchyard of All Souls (Churchyard.cs, which stands there on its own)
            Park(m, -158f, 74f, 64f, 58f, (x, z, s) => m.Tree(x, z, s, Leaf), 11f, true);
            foreach (var (x, z) in new[] { (22f, -8f), (-22f, 6f), (-20f, 40f) }) Phone(m, x, z);
            foreach (var (x, z) in new[] { (-60f, 32f), (64f, 36f), (28f, 128f) }) { m.Go(x, z, Mathf.Abs(x) > 40f ? 90f : 0f); Bus(m); }
            m.Quarter(-200f, 40f, 200f, 205f, 22f, 5f, wet, (w, d) => { if (m.Luck() < 0.16f) m.Tower(w * 0.8f, d * 0.8f, m.Luck(30f, 62f), Glass, Steel, Hex(0x6FB4FF)); else m.House(w, d, m.Luck(9f, 16f), m.Pick(brick, Hex(0xD8D0BE), Hex(0xA7654A), Hex(0xC9C2B4)), White, dark, m.Luck(1.5f, 3f)); });
            m.Quarter(-200f, -205f, 200f, -118f, 22f, 5f, wet, (w, d) => { if (m.Luck() < 0.2f) m.Tower(w * 0.8f, d * 0.8f, m.Luck(28f, 54f), Glass, Steel); else m.House(w, d, m.Luck(8f, 15f), m.Pick(brick, Hex(0xBFB4A2), Hex(0x94563F)), White, dark, 2.2f); }, 0.85f);
            m.Quarter(-200f, -36f, 200f, 28f, 20f, 5f, wet, (w, d) => m.House(w, d, m.Luck(9f, 14f), m.Pick(Hex(0xDCD5C6), brick, Hex(0xCFC7B5)), White, dark, 2.4f));
            m.Loop(46f, 15f, -150f, -78f, 150f, -78f, 150f, 110f, -150f, 110f).Loop(34f, 12f, -190f, 34f, 190f, 34f, 190f, 112f, -190f, 112f);
        }

        /// <summary>Just outside the door of the Houses of Parliament, and which way it faces, in degrees.</summary>
        public static readonly Vector2 Parliament = new Vector2(-70.75f, -47.8f);
        public const float ParliamentFaces = 4f;

        /// <summary>The way into the House of Commons: a porch with a pointed arch in the north front of the Palace. It throws no dice, so the rest of the city stays as it was.</summary>
        static void Commons(Mason m, Color stone, Color dark)
        {
            const float X = 12.5f, Front = 6.5f;
            Color pale = Pen.Shade(stone, 1.1f), oak = Hex(0x3E2616), gold = Hex(0xC9A24A);
            m.Go(-84f, -58f, ParliamentFaces);
            // The doorway, deep in shadow, and two leaves of oak in it.
            m.Paint(Pen.Shade(dark, 0.45f)).Trim(X, 0f, Front + 0.12f, 3.5f, 5.0f, 0.24f);
            m.Paint(oak); foreach (int s in new[] { -1, 1 }) m.Trim(X + s * 0.79f, 0.3f, Front + 0.34f, 1.5f, 3.5f, 0.14f);
            m.Paint(gold); foreach (int s in new[] { -1, 1 }) { foreach (float y in new[] { 0.9f, 2.0f, 3.1f }) m.Trim(X + s * 0.79f, y, Front + 0.42f, 1.42f, 0.07f, 0.04f); m.pen.Dome(new Vector3(X + s * 0.16f, 1.45f, Front + 0.46f), Vector3.one * 0.07f, -1f, 1f, 8, 4); }
            m.Shine(Mason.WarmWindow).Trim(X, 3.95f, Front + 0.36f, 2.9f, 0.5f, 0.06f);
            // Piers, an arch over them, and a gable with pinnacles.
            m.Paint(pale);
            foreach (int s in new[] { -1, 1 })
            {
                m.Box(X + s * 2.3f, -0.5f, Front + 1.0f, 0.95f, 5.9f, 2.0f);
                m.Trim(X + s * 2.3f, 0f, Front + 2.1f, 1.15f, 0.8f, 0.35f).Trim(X + s * 2.3f, 5.4f, Front + 1.0f, 1.1f, 0.35f, 2.2f).Trim(X + s * 2.3f, 5.7f, Front + 1.0f, 0.62f, 1.5f, 0.62f).Trim(X + s * 2.3f, 7.2f, Front + 1.0f, 0.62f, 1.7f, 0.62f, 0.04f);
                for (int i = 0; i < 5; i++)
                {
                    float a = i / 5f, b = (i + 1) / 5f;
                    m.Bar(new Vector3(X + s * 1.82f * (1f - a * a), 3.4f + 1.9f * a, Front + 1.75f), new Vector3(X + s * 1.82f * (1f - b * b), 3.4f + 1.9f * b, Front + 1.75f), 0.2f, 6);
                }
            }
            m.Trim(X, 5.15f, Front + 1.0f, 3.8f, 0.95f, 1.9f);
            m.Paint(Pen.Shade(dark, 1.1f)); m.Go(-84f, -58f, ParliamentFaces); m.Roof(X, 6.1f, Front + 1.0f, 4.0f, 2.0f, 1.5f, 0f);
            m.Paint(Pen.Shade(stone, 0.92f)).Steps(X, 0f, Front + 2.4f, 4.6f, 0.3f, 0.9f, 180f, 2);
            var board = m.Spot(X, Front + 2.02f);
            m.Go(board.x, board.y, ParliamentFaces + 180f).Sign(0f, 5.24f, 0f, 3.5f, 0.72f, "HOUSES OF PARLIAMENT", Hex(0x1E2430), Hex(0xF1D9A8), 0.19f);
            m.Go(-84f, -58f, ParliamentFaces);
            foreach (int s in new[] { -1, 1 })
            {
                m.Paint(dark).Trim(X + s * 2.3f, 3.3f, Front + 2.12f, 0.1f, 0.7f, 0.1f); m.Shine(Mason.WarmWindow).Trim(X + s * 2.3f, 3.0f, Front + 2.25f, 0.24f, 0.42f, 0.24f, 0.7f);
                var lamp = m.Spot(X + s * 2.3f, Front + 2.4f);
                m.lamps.Add((new Vector3(lamp.x, 3.1f, lamp.y), new Color(1f, 0.78f, 0.5f)));
            }
        }

        /// <summary>A pyramid of glass with an open top.</summary>
        static void Spire(Mason m, float r, float h, int sides)
        {
            for (int i = 0; i < 8; i++) { float a = i / 8f, b = (i + 1) / 8f; m.Paint(Hex((i & 1) == 0 ? 0x8FB2C6 : 0x7497AC)); m.pen.Tube(new Vector3(0f, a * h, 0f), new Vector3(0f, b * h, 0f), r * (1f - a * 0.93f), r * (1f - b * 0.93f), sides, false); m.Drum(0f, a * h, 0f, r * (1f - a) * 0.9f, h / 8f); }
            m.Shine(Hex(0xBFE4FF)); m.pen.Tube(new Vector3(0f, h * 0.93f, 0f), new Vector3(0f, h, 0f), r * 0.11f, 0.05f, sides, false);
        }

        static void Phone(Mason m, float x, float z)
        {
            m.Go(x, z); m.Paint(Hex(0xB51E1E)).Box(0f, 0f, 0f, 1f, 2.5f, 1f).Trim(0f, 2.5f, 0f, 1.1f, 0.18f, 1.1f);
            m.Paint(Hex(0xBFD2DC)); foreach (int s in new[] { -1, 1 }) m.Trim(0f, 0.4f, s * 0.5f, 0.66f, 1.7f, 0.05f).Trim(s * 0.5f, 0.4f, 0f, 0.05f, 1.7f, 0.66f);
        }

        static void Bus(Mason m)
        {
            m.Paint(Hex(0xBB2222)).Box(2.4f, 0.35f, 0f, 2.5f, 4f, 9.6f).Paint(Hex(0x24303C)).Trim(2.4f, 1.3f, 0f, 2.56f, 0.8f, 8.8f).Trim(2.4f, 2.9f, 0f, 2.56f, 0.8f, 8.8f).Paint(Hex(0x17191D));
            foreach (int s in new[] { -1, 1 }) m.pen.Tube(new Vector3(1.1f, 0.45f, s * 3f), new Vector3(3.7f, 0.45f, s * 3f), 0.48f, 0.48f, 12);
        }

        // ============================================================ New Paris

        public static void Paris(Mason m)
        {
            var wet = Mason.Along(Sights.Seine, 21f);
            m.Pave(212f, Hex(0xB9B1A0), wet).Quay(Sights.Seine, 18f, Hex(0xB3A88F));
            Color lime = Hex(0xDCD0B4), zinc = Hex(0x5E6B7A), iron = Hex(0x7A6248);
            Square(m, 23f, Hex(0xC7BEA9), Hex(0x9E947E));
            m.Go(0f, 6f); m.Paint(Hex(0xC8A27C)).Box(0f, 0f, 0f, 3f, 1.8f, 3f).Box(0f, 1.8f, 0f, 1.9f, 13f, 1.9f, 0.66f); m.Paint(Hex(0xE0B84C)).Trim(0f, 14.8f, 0f, 1.25f, 1.6f, 1.25f, 0.02f);
            foreach (int s in new[] { -1, 1 }) Fountain(m, s * 13f, 4f, 3.4f);

            m.Road(-24f, 10f, -150f, 66f, 13f); m.Road(24f, 0f, 205f, 0f, 10f); m.Road(0f, 26f, 0f, 118f, 10f); m.Road(-205f, 0f, -26f, 0f, 8f);
            m.Road(-150f, 82f, -150f, 180f, 9f); m.Road(-134f, 74f, 180f, 74f, 9f); m.Road(-40f, -68f, 190f, -78f, 8f); m.Road(-190f, -140f, 190f, -140f, 9f); m.Road(100f, 4f, 100f, 170f, 8f);

            // Eiffel's tower
            m.Go(-108f, -100f, 45f).Keep(38f, 38f);
            float Half(float t) => Mathf.Lerp(17f, 0.9f, 1f - Mathf.Pow(1f - t, 2.6f));
            const float High = 104f;
            m.Paint(iron);
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 })
            {
                for (int i = 0; i < 14; i++)
                {
                    float t = i / 14f, u = (i + 1) / 14f, h0 = Half(t), h1 = Half(u), w0 = Mathf.Lerp(3.4f, 0.4f, t), w1 = Mathf.Lerp(3.4f, 0.4f, u);
                    Vector3 P(float h, float y, float w, int s, int q) => new Vector3(a * (h - (s < 0 ? w : 0f)), y, b * (h - (q < 0 ? w : 0f)));
                    foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) m.Bar(P(h0, t * High, w0, s, q), P(h1, u * High, w1, s, q), Mathf.Lerp(0.36f, 0.13f, t), 4);
                    m.Shine(Hex(0xFFC46B)); m.pen.Box(P(h1, u * High, w1, 1, 1), Vector3.one * Mathf.Lerp(0.55f, 0.3f, t)); m.Paint(iron);
                    if (m.plain) continue;
                    m.Bar(P(h0, t * High, w0, -1, 1), P(h1, u * High, w1, 1, 1), 0.12f, 3); m.Bar(P(h0, t * High, w0, 1, 1), P(h1, u * High, w1, -1, 1), 0.12f, 3);
                    m.Bar(P(h0, t * High, w0, 1, -1), P(h1, u * High, w1, 1, 1), 0.12f, 3); m.Bar(P(h0, t * High, w0, 1, 1), P(h1, u * High, w1, 1, -1), 0.12f, 3);
                }
                m.Paint(Hex(0xA79A84)).Box(a * 15.3f, -0.4f, b * 15.3f, 5f, 1.6f, 5f).Paint(iron).Block(a * 14.3f, 1.2f, b * 14.3f, 4f, 10f, 4f);
            }
            for (int side = 0; side < 4; side++)
            {
                m.Go(-108f, -100f, 45f + side * 90f);
                for (int i = 0; i < 12; i++) { float a = Mathf.PI * i / 12f, b = Mathf.PI * (i + 1) / 12f; m.Bar(new Vector3(-Mathf.Cos(a) * 11.4f, 4f + Mathf.Sin(a) * 12f, -14f + Mathf.Sin(a) * 3.4f), new Vector3(-Mathf.Cos(b) * 11.4f, 4f + Mathf.Sin(b) * 12f, -14f + Mathf.Sin(b) * 3.4f), 0.26f, 4); }
            }
            m.Go(-108f, -100f, 45f);
            foreach (var (t, extra) in new[] { (0.19f, 1.6f), (0.38f, 1.2f), (0.88f, 1.1f) }) { float w = (Half(t) + extra) * 2f; m.Paint(Hex(0x67523B)).Box(0f, t * High, 0f, w, 1.7f, w); m.Shine(Hex(0xFFC46B)).Trim(0f, t * High + 0.5f, 0f, w + 0.12f, 0.3f, w + 0.12f); }
            m.Paint(iron).Bar(new Vector3(0f, High, 0f), new Vector3(0f, High + 9f, 0f), 0.25f); m.Shine(Hex(0xFFF0C0)); m.pen.Dome(new Vector3(0f, High + 1.5f, 0f), Vector3.one * 1.1f, -1f, 1f, 10, 5);
            m.Go(-108f, -100f).Haunt(0f, 0f, 12f);
            Park(m, -80f, -166f, 62f, 40f, (x, z, s) => m.Tree(x, z, s, Leaf));

            // The Arc de Triomphe at the end of the avenue
            m.Go(-164f, 72f, 114f).Keep(30f, 26f); m.Paint(Hex(0xBDB3A0)).Disc(0f, 0f, 22f, 0.16f, 32);
            m.Paint(lime).Arch(0f, 0f, 0f, 18f, 19f, 9f, 6.4f, 12f); m.Trim(0f, 14f, 0f, 19f, 0.9f, 10f).Trim(0f, 18.6f, 0f, 19.4f, 0.8f, 10.4f).Box(0f, 19.4f, 0f, 17f, 2.6f, 8.4f);
            m.Paint(Pen.Shade(lime, 0.85f)); foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) m.Trim(s * 6.1f, 3f, f * 4.6f, 3.4f, 6.4f, 0.7f);
            m.Shine(Hex(0xFF9A3C)); m.pen.Dome(new Vector3(0f, 0.3f, 0f), new Vector3(0.5f, 0.8f, 0.5f), 0f, 1f, 8, 3);
            m.Haunt(0f, -14f, 6f);

            // The Louvre and its pyramid
            m.Go(66f, 36f).Keep(66f, 54f); m.Paint(Hex(0xCFC5B0)).Sheet(0f, 0f, 64f, 52f, 0.12f);
            void Wing(float x, float z, float w, float d) { m.Paint(lime).Box(x, -0.4f, z, w, 13f, d); m.Windows(x, 0.8f, z, w, 11f, d, 5.4f, 3.4f, Hex(0x3A4048), 0.4f, 0.4f, 0.65f); m.Paint(Pen.Shade(lime, 1.05f)).Trim(x, 12.4f, z, w + 0.8f, 0.6f, d + 0.8f); m.Paint(zinc).Box(x, 13f, z, w, 4f, d, 0.8f); }
            Wing(0f, 22f, 62f, 9f); Wing(-27f, -2f, 9f, 39f); Wing(27f, -2f, 9f, 39f);
            for (int i = 0; i < 4; i++) { m.Go(66f, 32f, i * 90f); for (int k = 0; k < 5; k++) for (int j = 0; j < 5 - k; j++) { float y0 = k * 1.7f, y1 = y0 + 1.7f, r0 = 8f - k * 1.6f, r1 = r0 - 1.6f, x0 = -r0 + j * r0 * 2f / (5 - k), x1 = x0 + r0 * 2f / (5 - k); m.Paint(Hex((j + k & 1) == 0 ? 0x9FC4D2 : 0x86B0C2)); m.pen.Quad(new Vector3(x0, y0, -r0), new Vector3(x0 * r1 / r0, y1, -r1), new Vector3(x1 * r1 / r0, y1, -r1), new Vector3(x1, y0, -r0)); } }
            m.Go(66f, 32f); for (int k = 0; k < 5; k++) m.Block(0f, k * 1.7f, 0f, 15f - k * 3.2f, 1.7f, 15f - k * 3.2f);
            m.Shine(Hex(0xCFF1FF)); m.Trim(0f, 8.3f, 0f, 0.7f, 0.7f, 0.7f); m.Haunt(14f, -12f, 7f); m.Haunt(-14f, -10f, 7f);

            // Notre-Dame
            m.Go(140f, -108f, -8f).Keep(24f, 56f); m.Paint(lime).Box(0f, -0.4f, 4f, 12f, 17f, 42f).Box(0f, -0.4f, 8f, 21f, 15f, 9f); m.Paint(zinc).Roof(0f, 16.6f, 6f, 12.6f, 40f, 6f, 0.02f);
            foreach (int s in new[] { -1, 1 }) { m.Paint(lime).Box(s * 6.4f, -0.4f, -20f, 7f, 31f, 8f); m.Windows(s * 6.4f, 15f, -20f, 7f, 14f, 8f, 12f, 3f, Hex(0x35332F), 0f, 0.5f, 0.8f); for (int i = 0; i < 6; i++) { m.Paint(lime).Bar(new Vector3(s * 11f, 6f, -8f + i * 6f), new Vector3(s * 6f, 13f, -8f + i * 6f), 0.4f, 4); m.Trim(s * 11.2f, 0f, -8f + i * 6f, 1.3f, 8f, 1f); } }
            m.Paint(lime).Box(0f, -0.4f, -20f, 7f, 23f, 7f); m.Paint(Hex(0x35332F)); foreach (int i in new[] { -1, 0, 1 }) m.Trim(i * 6.2f, 0f, -24.05f, 2.6f, 5.4f, 0.2f);
            m.Shine(Hex(0x9A6CFF)); m.pen.Tube(new Vector3(0f, 14f, -23.5f), new Vector3(0f, 14f, -23.7f), 2.7f, 2.7f, 20); m.Paint(lime); for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 6f; m.Bar(new Vector3(Mathf.Cos(a) * 2.7f, 14f + Mathf.Sin(a) * 2.7f, -23.8f), new Vector3(-Mathf.Cos(a) * 2.7f, 14f - Mathf.Sin(a) * 2.7f, -23.8f), 0.12f, 4); }
            m.Paint(zinc); m.pen.Tube(new Vector3(0f, 21f, 8f), new Vector3(0f, 44f, 8f), 1.4f, 0.05f, 8); m.Haunt(0f, -30f, 6f);

            // Sacre-Coeur on its hill
            m.Go(60f, 150f, 0f).Keep(40f, 40f); m.pen.At(new Vector3(60f, 17.6f, 150f)); m.Go(60f, 150f, 0f, 17.6f);
            m.Paint(Hex(0xC9C2B2)).Disc(0f, 0f, 16f, 0.1f, 24); m.Paint(Hex(0xF2EFE6)).Box(0f, -1f, 0f, 15f, 11f, 17f); Egg(m, 0f, 10f, 0f, 5.2f, 15f); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Egg(m, a * 6f, 9f, b * 6.5f, 2.3f, 7.5f);
            m.Arch(0f, 0f, -9.6f, 9f, 6.4f, 2.4f, 2.6f, 4f); m.Haunt(0f, -14f, 5f);
            void Egg(Mason q, float x, float y, float z, float r, float h) { q.Paint(Hex(0xF2EFE6)).Column(x, y, z, r, h * 0.4f, r, 14); q.pen.Dome(new Vector3(x, y + h * 0.4f, z), new Vector3(r, h * 0.55f, r), 0f, 1f, 16, 6); q.Column(x, y + h * 0.92f, z, r * 0.22f, h * 0.13f, r * 0.1f, 8, false); }

            foreach (var (x, z) in new[] { (-28f, -10f), (44f, -20f) }) m.Bridge(x, z, x - 6f, z - 66f, 8f, Hex(0xC6BBA2), Hex(0xD8CDB2), 1.1f);
            // La Defense
            for (int i = 0; i < 5; i++) { float x = -188f + i % 3 * 24f, z = 118f + i / 3 * 32f; if (Mathf.Abs(x + 150f) < 12f) x -= 18f; m.Go(x, z).Keep(16f, 16f); m.Tower(13f, 13f, 48f + i * 9f, Hex(0x3A5A70), Steel, Hex(0x8FD0FF)); }
            m.Quarter(-200f, 8f, 205f, 205f, 21f, 3.6f, wet, Block); m.Quarter(-205f, -205f, 205f, -64f, 21f, 3.6f, wet, Block, 0.95f); m.Quarter(100f, -30f, 205f, 30f, 21f, 3.6f, wet, Block);
            void Block(float w, float d) { float h = m.Luck(13f, 17f); m.House(w, d, h, m.Pick(lime, Hex(0xE4D9C0), Hex(0xD1C4A6)), Hex(0xEFE8D8), zinc, 4.2f, 3.4f); if (!m.plain) { m.Paint(Hex(0x2A2E33)); m.Trim(0f, 4.2f, -d * 0.5f - 0.35f, w * 0.9f, 0.7f, 0.08f).Trim(0f, h - 3.4f, -d * 0.5f - 0.35f, w * 0.9f, 0.7f, 0.08f); } if (m.Luck() < 0.3f) Cafe(m, w, d); }
            m.Grove(-90f, 46f, 100f, 8f, 13f, (x, z, s) => m.Tree(x, z, s * 0.9f, Hex(0x5F8B45)));
            m.Loop(38f, 13f, -140f, 60f, 0f, 4f, 180f, 0f, 180f, 74f, -120f, 100f).Loop(52f, 9f, -190f, -36f, 190f, -70f, 100f, -140f, -150f, -150f);
        }

        static void Fountain(Mason m, float x, float z, float r)
        {
            m.Go(x, z).Paint(Hex(0xBDB5A4)).Column(0f, 0f, 0f, r, 0.55f, r, 20).Paint(Water).Disc(0f, 0f, r - 0.3f, 0.6f, 20);
            m.Paint(Hex(0x4E6A5E)).Column(0f, 0.5f, 0f, 0.35f, 1.8f, 0.25f, 8).Column(0f, 2.1f, 0f, 1.5f, 0.2f, 1.6f, 14, false);
            m.Paint(Hex(0xBFE2F0)); for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f; m.Bar(new Vector3(Mathf.Cos(a) * 1.4f, 2.4f, Mathf.Sin(a) * 1.4f), new Vector3(Mathf.Cos(a) * r * 0.75f, 0.6f, Mathf.Sin(a) * r * 0.75f), 0.045f, 3); }
        }

        static void Cafe(Mason m, float w, float d)
        {
            m.Paint(m.Pick(Hex(0x9C2F2F), Hex(0x2F5F4A), Hex(0x2C4A78))).Trim(0f, 2.7f, -d * 0.5f - 0.9f, w * 0.5f, 0.12f, 1.8f);
            foreach (int s in new[] { -1, 1 }) { m.Paint(Hex(0xE8E2D4)).Column(s * w * 0.14f, 0f, -d * 0.5f - 1.1f, 0.4f, 0.75f, 0.4f, 8); m.Paint(Hex(0x6A4A30)).Trim(s * w * 0.14f + 0.7f, 0f, -d * 0.5f - 1.1f, 0.4f, 0.5f, 0.4f); }
        }

        // ============================================================ New York

        public static void NewYork(Mason m)
        {
            Func<Vector2, bool> wet = p => p.x < -158f || p.x > 144f || p.y < -192f;
            m.Pave(218f, Hex(0x8F8E8A), wet);
            foreach (var (x, a, b) in new[] { (-160f, -188f, 150f), (146f, -188f, 160f) }) { m.Go(x, (a + b) * 0.5f); m.Paint(Hex(0x77736B)).Box(0f, -6f, 0f, 1.4f, 6.5f, b - a); }
            m.Go(-7f, -194f); m.Paint(Hex(0x77736B)).Box(0f, -6f, 0f, 305f, 6.5f, 1.4f);
            Square(m, 19f, Hex(0x8B8A88), Hex(0xB8862F));
            for (int i = -2; i <= 2; i++) { if (i == 0) { m.Road(0f, -186f, 0f, -22f, 12f); m.Road(0f, 22f, 0f, 66f, 12f); } else m.Road(i * 56f, -186f, i * 56f, Mathf.Abs(i) == 1 ? 66f : 150f, 11f); }
            foreach (float z in new[] { -150f, -100f, -50f, 72f }) m.Road(-155f, z, 140f, z, 8f);
            m.Road(-155f, 0f, -22f, 0f, 9f); m.Road(22f, 0f, 140f, 0f, 9f);

            // Times Square: a canyon of light
            Color[] neon = { Hex(0xFF3D7A), Hex(0x3DD6FF), Hex(0xFFC93D), Hex(0x7CFF6B), Hex(0xB06BFF) };
            string[] says = { "NOSTRAVECTOR", "MARS TOURS", "ERIS COLA", "BROADWAY", "NEW YORK", "SOL NEWS" };
            for (int i = 0; i < 6; i++)
            {
                float x = (i & 1) == 0 ? -26f : 26f, z = i < 2 ? 32f : i < 4 ? -16f - 12f : 14f; if (i >= 4) { x *= 1.12f; }
                m.Go(x, z, x < 0f ? -90f : 90f); if (!m.Free(new Vector2(x, z), 4f)) { m.Go(x < 0f ? -29f : 29f, z, x < 0f ? -90f : 90f); }
                m.Keep(13f, 13f); m.Tower(12f, 12f, 34f + i * 7f, Hex(0x2A2F3A), Slate, neon[i % 5]);
                m.Go(m.Spot(0f, 0f).x, m.Spot(0f, 0f).y, x < 0f ? 90f + 180f : 90f);
                m.Sign(0f, 7f, -7.2f, 10f, 5f, says[i], Hex(0x10131C), neon[i % 5], 1.1f, true); m.Sign(0f, 14f, -7.2f, 7f, 7f, "\u2019\u2019", Hex(0x161A26), neon[(i + 2) % 5], 3f, true);
                m.Shine(neon[(i + 1) % 5]).Trim(0f, 13f, -7.3f, 10.2f, 0.25f, 0.2f).Trim(0f, 6.6f, -7.3f, 10.2f, 0.25f, 0.2f);
            }
            m.Go(0f, 15f); m.Paint(Hex(0xA22020)); for (int i = 0; i < 7; i++) m.Box(0f, i * 0.36f, i * 0.55f, 9f, 0.36f, 0.6f); m.Haunt(0f, -5f, 6f);

            // The Empire State Building
            void Shaft(float w, float d, float y, float h, Color c) { m.Paint(c).Box(0f, y, 0f, w, h, d); m.Windows(0f, y, 0f, w, h, d, 3.7f, 2.3f, Hex(0x39414C), 0.4f, 0.4f, 0.68f); }
            var limestone = Hex(0xB9B2A4);
            m.Go(28f, -75f).Keep(34f, 34f); Shaft(32f, 32f, -0.5f, 16f, limestone); Shaft(25f, 25f, 15.5f, 14f, limestone); Shaft(19f, 19f, 29.5f, 70f, limestone); Shaft(14f, 14f, 99.5f, 10f, limestone);
            m.Paint(Steel).Column(0f, 109.5f, 0f, 3.4f, 9f, 2.6f, 12).Column(0f, 118.5f, 0f, 1.3f, 4f, 0.6f, 10, false).Bar(new Vector3(0f, 122f, 0f), new Vector3(0f, 138f, 0f), 0.22f); m.Shine(Hex(0x6FA8FF)).Trim(0f, 108.8f, 0f, 14.4f, 0.5f, 14.4f);
            // The Chrysler Building
            m.Go(84f, 36f).Keep(24f, 24f); Shaft(23f, 23f, -0.5f, 20f, Hex(0xC4C2BC)); Shaft(15f, 15f, 19.5f, 56f, Hex(0xD2D0CA));
            for (int k = 0; k < 6; k++) { float r = 7.4f - k * 1.05f, y = 75.5f + k * 3.1f; m.Paint(Hex(0xC9D2DC)).Box(0f, y, 0f, r * 2f, 3.1f, r * 2f, 0.86f); for (int s = 0; s < 4; s++) { m.Go(84f, 36f, s * 90f); m.Shine(Hex(0xFFE9B0)); for (int i = -1; i <= 1; i++) m.pen.Triangle(new Vector3(i * r * 0.55f - 0.7f, y + 0.4f, -r - 0.05f), new Vector3(i * r * 0.55f, y + 2.4f, -r - 0.02f + 0.25f), new Vector3(i * r * 0.55f + 0.7f, y + 0.4f, -r - 0.05f)); } m.Go(84f, 36f); }
            m.Paint(Hex(0xDDE5EE)); m.pen.Tube(new Vector3(0f, 93f, 0f), new Vector3(0f, 118f, 0f), 1.2f, 0.04f, 8);
            // One World Trade Center: a square that turns as it rises
            m.Go(-84f, -125f).Keep(26f, 26f); m.Paint(Hex(0x7F95A6)).Box(0f, -0.5f, 0f, 22f, 12f, 22f);
            Vector3 Low(int i) { float a = (i + 0.5f) * Mathf.PI / 2f; return new Vector3(Mathf.Cos(a) * 15.5f, 11.5f, Mathf.Sin(a) * 15.5f); }
            Vector3 High(int i) { float a = i * Mathf.PI / 2f; return new Vector3(Mathf.Cos(a) * 11f, 128f, Mathf.Sin(a) * 11f); }
            for (int i = 0; i < 4; i++) { m.Paint(Hex(0x6E8DA6)); m.pen.Triangle(Low(i), High(i + 1), Low(i + 1)); m.Paint(Hex(0x9AB8CC)); m.pen.Triangle(High(i + 1), Low(i), High(i)); }
            m.Paint(Steel); m.pen.Quad(High(3), High(2), High(1), High(0)); m.Block(0f, 11f, 0f, 19f, 60f, 19f).Block(0f, 71f, 0f, 15f, 57f, 15f); m.Bar(new Vector3(0f, 128f, 0f), new Vector3(0f, 152f, 0f), 0.4f); m.Shine(Hex(0xFFFFFF)).Trim(0f, 128f, 0f, 1.2f, 1.2f, 1.2f);

            // Liberty on her island
            m.Go(-70f, -262f); m.Paint(Hex(0x5B8046)).Disc(0f, 0f, 20f, 0.05f, 24); m.Paint(Hex(0xA89F8C));
            for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f; m.Go(-70f, -262f, i * 45f); m.Box(0f, -0.3f, 0f, i < 4 ? 22f : 9f, 3f, 9f); }
            m.Go(-70f, -262f, 180f); m.Box(0f, 2.7f, 0f, 9f, 13f, 9f, 0.78f).Trim(0f, 15.2f, 0f, 8f, 1f, 8f);
            var copper = Hex(0x6FA592); m.Paint(copper);
            m.pen.Tube(new Vector3(0f, 16f, 0f), new Vector3(0f, 27f, 0f), 3f, 1.9f, 12); m.pen.Tube(new Vector3(0f, 27f, 0f), new Vector3(0f, 32f, 0f), 1.9f, 1.5f, 12); m.pen.Dome(new Vector3(0f, 34.2f, 0f), new Vector3(1.15f, 1.5f, 1.2f), -1f, 1f, 12, 6);
            m.pen.Tube(new Vector3(1.4f, 31f, 0f), new Vector3(3.1f, 39f, -0.6f), 0.75f, 0.45f, 8); m.pen.Tube(new Vector3(3.1f, 39f, -0.6f), new Vector3(3.1f, 40.4f, -0.6f), 0.4f, 0.95f, 10);
            m.pen.Tube(new Vector3(-1.5f, 31f, 0f), new Vector3(-2.6f, 27f, -1.8f), 0.8f, 0.5f, 8); m.pen.Box(new Vector3(-2.5f, 27.6f, -2.4f), new Vector3(1.5f, 2.6f, 0.45f));
            for (int i = 0; i < 7; i++) { float a = Mathf.PI * (i + 0.5f) / 7f; m.pen.Tube(new Vector3(0f, 35f, 0f), new Vector3(Mathf.Cos(a) * 3f, 35.4f + Mathf.Sin(a) * 2f, -0.4f), 0.2f, 0.02f, 4); }
            m.Drum(0f, 15f, 0f, 2.6f, 20f); m.Shine(Hex(0xFFB03C)); m.pen.Dome(new Vector3(3.1f, 41.2f, -0.6f), new Vector3(0.8f, 1.3f, 0.8f), -0.8f, 1f, 10, 5); m.Haunt(0f, -14f, 4f);

            // The Brooklyn Bridge
            m.Go(172f, -125f, 90f); m.Keep(12f, 100f); m.Paint(Hex(0x8C8578)).Box(0f, 4.6f, 0f, 9f, 0.9f, 74f).Steps(0f, 0f, -45f, 9f, 5.5f, 17f, 0f, 18).Steps(0f, 0f, 45f, 9f, 5.5f, 17f, 180f, 18);
            foreach (int s in new[] { -1, 1 })
            {
                m.Paint(Hex(0xA4937A)); foreach (int a in new[] { -1, 1 }) m.Arch(a * 3.2f, 5.5f, s * 19f, 6.4f, 21f, 4f, 3.4f, 14f); m.Box(0f, -8f, s * 19f, 13f, 12.6f, 5f);
                m.Paint(Hex(0x6E7681));
                foreach (int a in new[] { -1, 1 })
                {
                    for (int i = 0; i < 8; i++) { float t = i / 8f, u = (i + 1) / 8f; m.Bar(new Vector3(a * 4.6f, 26f - 19f * (1f - (1f - t) * (1f - t)), s * (19f + 20f * t)), new Vector3(a * 4.6f, 26f - 19f * (1f - (1f - u) * (1f - u)), s * (19f + 20f * u)), 0.22f); m.Bar(new Vector3(a * 4.6f, 6f, s * (19f + 20f * u)), new Vector3(a * 4.6f, 26f - 19f * (1f - (1f - u) * (1f - u)), s * (19f + 20f * u)), 0.05f, 3); }
                    for (int i = 0; i < 6; i++) { float t = i / 6f, u = (i + 1) / 6f; m.Bar(new Vector3(a * 4.6f, 9f + 17f * (1f - t) * (1f - t), s * 19f * (1f - t)), new Vector3(a * 4.6f, 9f + 17f * (1f - u) * (1f - u), s * 19f * (1f - u)), 0.22f); }
                }
            }
            m.Go(172f, -125f, 90f); m.Paint(Hex(0x6E7681)); foreach (int a in new[] { -1, 1 }) m.Box(a * 4.4f, 5.5f, 0f, 0.2f, 1f, 74f);

            Park(m, 0f, 130f, 104f, 98f, (x, z, s) => m.Tree(x, z, s * 1.1f, m.Pick(Leaf, Hex(0x5E8A40), Hex(0x6B8F3E))), 12f);
            m.Go(-22f, 146f); m.Paint(Hex(0x2F7690)).Disc(0f, 0f, 10f, 0.13f, 24); m.Paint(Hex(0xA59C86)).Disc(0f, 0f, 11f, 0.12f, 24, 10f);
            for (int i = 0; i < 9; i++) { m.Go(i % 3 * 56f - 52f, -140f + i / 3 * 88f); Taxi(m); }
            m.Quarter(-152f, -186f, 140f, 205f, 24.5f, 4f, wet, (w, d) =>
            {
                float t = m.Luck();
                if (t < 0.42f) m.Tower(w * 0.92f, d * 0.92f, m.Luck(34f, 78f), m.Pick(Glass, Hex(0x2D3C4E), Hex(0x4A6070)), m.Pick(Steel, Slate), m.Luck() < 0.5f ? Hex(0x7FC4FF) : (Color?)null);
                else m.House(w, d, m.Luck(18f, 44f), m.Pick(Hex(0x8E5A45), Hex(0xA98F74), Hex(0xB9AE9C), Hex(0x77503F)), Hex(0xCFC6B4), Slate);
            });
            m.Loop(58f, 17f, -140f, -170f, 130f, -170f, 130f, 60f, -140f, 60f).Loop(30f, 14f, 0f, -180f, 0f, 60f, 56f, 60f, 56f, -180f).Loop(41f, 13f, -150f, 0f, 135f, 0f, 135f, -50f, -150f, -50f);
        }

        static void Taxi(Mason m)
        {
            m.Paint(Hex(0xE8B420)).Box(0f, 0.35f, 0f, 1.9f, 0.75f, 4.4f).Paint(Hex(0x26313D)).Trim(0f, 1.1f, 0.2f, 1.7f, 0.6f, 2.3f, 0.82f).Paint(Hex(0x15171A));
            foreach (int s in new[] { -1, 1 }) m.pen.Tube(new Vector3(-1f, 0.38f, s * 1.4f), new Vector3(1f, 0.38f, s * 1.4f), 0.38f, 0.38f, 10);
            m.Shine(Hex(0xFFE08A)).Trim(0f, 1.7f, 0.2f, 0.7f, 0.22f, 0.3f);
        }

        // ============================================================ New Los Angeles

        public static void LosAngeles(Mason m)
        {
            Func<Vector2, bool> wet = p => p.x < -192f;
            m.Pave(210f, Hex(0xB0AAA0), p => p.x < -176f);
            Color stucco = Hex(0xE9DCC6), tile = Hex(0xB4603C);
            Square(m, 21f, Hex(0x3B3A40), Hex(0xC9A24A));
            // Stars in the pavement
            for (int i = 0; i < 26; i++)
            {
                float x = (i / 2 - 6) * 9f, z = (i & 1) == 0 ? -29.4f : -38.6f; m.Go(x, z, i * 7f % 40f - 20f); m.Paint(Hex(0xD98A8A));
                for (int k = 0; k < 5; k++) { float a = k * Mathf.PI * 0.4f + Mathf.PI / 2f; Vector3 P(float t, float r) => new Vector3(Mathf.Cos(t) * r, 0.14f, Mathf.Sin(t) * r); m.pen.Triangle(P(a - 0.63f, 0.32f), P(a + 0.63f, 0.32f), P(a, 0.8f)); m.pen.Triangle(P(0f, 0f), P(a + 0.63f, 0.32f), P(a - 0.63f, 0.32f)); }
            }
            m.Road(-170f, -34f, 205f, -34f, 12f); m.Road(-170f, 60f, 205f, 60f, 10f); m.Road(-170f, 140f, 140f, 140f, 9f); m.Road(-170f, -120f, 180f, -120f, 10f);
            m.Road(-36f, -200f, -36f, 180f, 10f); m.Road(48f, -200f, 48f, 180f, 10f); m.Road(-120f, -190f, -120f, 170f, 9f); m.Road(130f, -160f, 130f, 150f, 9f);
            m.Road(-166f, -150f, -166f, 140f, 8f);
            for (float x = -160f; x < 180f; x += 15f) foreach (float z in new[] { -25.6f, -42.6f }) { m.Go(x, z); if (Mathf.Abs(x + 36f) > 9f && Mathf.Abs(x - 48f) > 9f && Mathf.Abs(x + 120f) > 9f && Mathf.Abs(x - 130f) > 9f) m.Palm(0f, 0f, m.Luck(1.25f, 1.7f)); }

            // Beach, pier and wheel
            m.Go(-186f, -20f).Keep(22f, 330f); m.Paint(Hex(0xE4CF9E)).Sheet(0f, 0f, 26f, 300f, 0.07f);
            for (int i = 0; i < 7; i++) { m.Go(-184f, -120f + i * 36f); m.Paint(m.Pick(Hex(0xE2574C), Hex(0x3FA7D6), Hex(0xF2C14E))); m.pen.Tube(new Vector3(0f, 2.1f, 0f), new Vector3(0f, 2.8f, 0f), 1.7f, 0.05f, 10, false); m.Paint(White).Column(0f, 0f, 0f, 0.05f, 2.6f, -1f, 5); m.Paint(Hex(0xEFE7DA)).Trim(1.6f, 0.1f, 0f, 0.8f, 0.3f, 2f); }
            m.Go(-186f, 70f); m.Paint(Hex(0x7FC4D6)).Box(0f, 1.6f, 0f, 3.6f, 2.6f, 3.6f).Paint(White).Roof(0f, 4.2f, 0f, 4.8f, 4.8f, 1.2f, 0f); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Box(a * 1.6f, 0f, b * 1.6f, 0.3f, 1.6f, 0.3f);
            m.Go(-232f, -70f); m.Keep(110f, 20f); m.Paint(Hex(0x8A6E50)).Box(0f, 0.1f, 0f, 104f, 0.7f, 17f); m.Paint(Hex(0x5E4A36)); for (int i = 0; i < 9; i++) foreach (int s in new[] { -1, 1 }) m.Trim(-48f + i * 12f, -11f, s * 6.6f, 0.8f, 11f, 0.8f);
            m.Paint(White); foreach (int s in new[] { -1, 1 }) m.Box(-6f, 0.8f, s * 8.2f, 90f, 1f, 0.2f); m.Steps(54f, 0f, 0f, 14f, 0.8f, 6f, -90f, 3);
            m.Haunt(20f, 0f, 6f); m.Haunt(-30f, 0f, 6f);
            m.Wheel(-258f, -70f, 90f, 13f, Hex(0xE7E3D8), Hex(0xFF5F8A));

            // The sign on the hill
            string word = "HOLLYWOOD";
            for (int i = 0; i < word.Length; i++) { float x = 54f + i * 10.4f, z = 292f + Mathf.Sin(i * 1.3f) * 1.6f; m.Go(x, z, 0f, m.Rise(x, z)); m.pen.Paint(Hex(0xF4F2EC)); m.pen.Write(word[i].ToString(), new Vector3(0f, 5.5f, 0f), 9.6f); m.pen.Paint(Hex(0x8E8A80)); m.pen.Box(0f, 4.2f, 0.7f, 5f, 8f, 0.12f); }
            // The observatory
            m.Go(-22f, 172f).Keep(46f, 30f); m.Paint(Hex(0xF0EADB)).Box(0f, -0.4f, 0f, 38f, 6.6f, 11f); m.Windows(0f, 0.8f, 0f, 38f, 4.8f, 11f, 4.8f, 4f, Hex(0x39434D), 0.5f, 0.3f, 0.7f);
            foreach (var (x, r) in new[] { (0f, 7f), (-19f, 4.2f), (19f, 4.2f) }) { m.Paint(Hex(0xF0EADB)).Column(x, -0.4f, 0f, r, r + 2.4f, r, 20); m.Paint(Hex(0x4E8C7A)); m.pen.Dome(new Vector3(x, r + 2f, 0f), new Vector3(r, r * 0.95f, r), 0f, 1f, 22, 6); }
            m.Haunt(0f, -12f, 6f);
            // The theatre with the pagoda front
            m.Go(-78f, -62f, 180f).Keep(26f, 24f); m.Paint(Hex(0x9A3227)).Box(0f, -0.4f, 4f, 24f, 13f, 14f); m.Go(-78f, -58f, 180f); m.Hall(11f, 6f, 9f, 1, Hex(0x9A3227), Hex(0x3E7A64), 0.3f); m.Haunt(0f, -9f, 5f);
            // Downtown
            m.Go(92f, 100f).Keep(24f, 24f); m.Paint(Hex(0xCFD6DA)); for (int i = 0; i < 5; i++) { float r = 11f - i * 1.5f; m.Paint(Hex(0xC4CED6)).Column(0f, i * 20f - 0.5f, 0f, r, 20.5f, r, 20); for (int f = 0; f < 5; f++) { m.Paint(Glass); m.pen.Tube(new Vector3(0f, i * 20f + 1.4f + f * 4f, 0f), new Vector3(0f, i * 20f + 3.2f + f * 4f, 0f), r + 0.06f, r + 0.06f, 20, false); } } m.Shine(Hex(0xFFF2C8)).Trim(0f, 99.5f, 0f, 7f, 1.6f, 7f);
            m.Quarter(66f, 66f, 122f, 135f, 23f, 4f, wet, (w, d) => m.Tower(w * 0.86f, d * 0.86f, m.Luck(40f, 78f), m.Pick(Glass, Hex(0x5B7486), Hex(0x3B4A58)), Steel, Hex(0xFFB86B)));
            m.Quarter(-160f, -200f, 205f, 190f, 21f, 6f, wet, (w, d) =>
            {
                float t = m.Luck();
                if (t < 0.6f) { m.Cottage(w * 0.86f, d * 0.72f, m.Luck(3.4f, 6.8f), m.Pick(stucco, Hex(0xF2E6D2), Hex(0xE7C9A9), Hex(0xD9E0DC), Hex(0xF0D6C8)), tile); if (m.Luck() < 0.5f) { m.Paint(Hex(0x59C3DC)).Sheet(w * 0.2f, d * 0.44f, 4.6f, 2.6f, 0.14f); m.Paint(White).Sheet(w * 0.2f, d * 0.44f, 5.4f, 3.4f, 0.12f); } }
                else if (t < 0.86f) m.House(w * 0.9f, d * 0.8f, m.Luck(7f, 14f), m.Pick(stucco, Hex(0xE7C9A9), Hex(0xF2E6D2)), White, Hex(0xC9BBA4));
                else m.Tower(w * 0.8f, d * 0.8f, m.Luck(22f, 36f), Hex(0x4F6C80), Steel, Hex(0xFF8A5C));
            }, 0.92f);
            m.Grove(0f, 0f, 370f, 370f, 37f, (x, z, s) => m.Palm(x, z, s * 1.2f));
            m.Loop(33f, 16f, -160f, -34f, 190f, -34f, 190f, 60f, -160f, 60f).Loop(48f, 12f, -36f, -180f, -36f, 160f, 130f, 140f, 130f, -140f);
        }

        // ============================================================ New Kingston

        public static void Kingston(Mason m)
        {
            Func<Vector2, bool> wet = p => p.y < -160f;
            m.Pave(200f, Hex(0xBDB29C), wet);
            m.Go(0f, -164f); m.Paint(Hex(0x8C8578)).Box(0f, -7f, 0f, 238f, 7.5f, 1.6f);
            Color green = Hex(0x1E8A4A), gold = Hex(0xF2C230), black = Hex(0x17181A), red = Hex(0xC8322B);
            // Emancipation Park
            Square(m, 24f, Hex(0xC9BFA8), green);
            m.Go(0f, 0f); m.Paint(Hex(0x9A9486)).Column(0f, 0f, 6f, 3.6f, 0.7f, 3.6f, 22).Paint(Water).Disc(0f, 6f, 3.3f, 0.75f, 22); m.Statue(-0.8f, 0.6f, 6f, 1.9f, Hex(0x5B4631), 90f); m.Statue(0.9f, 0.6f, 6f, 1.75f, Hex(0x5B4631), -90f);
            m.Go(17f, 12f); m.Flag(0f, 0f, 11f); m.Go(17f, 12f); Saltire(1.05f, 9.6f);
            void Saltire(float x, float y) { m.Paint(green); m.pen.Box(x, y, 0f, 3f, 1.7f, 0.03f); m.Paint(black); foreach (int s in new[] { -1, 1 }) m.pen.Triangle(new Vector3(x + s * 1.5f, y - 0.62f * s, -0.03f), new Vector3(x + s * 1.5f, y + 0.62f * s, -0.03f), new Vector3(x + s * 0.2f, y, -0.03f)); m.Paint(gold); foreach (int s in new[] { -1, 1 }) m.pen.Tube(new Vector3(x - 1.5f, y - s * 0.85f, -0.05f), new Vector3(x + 1.5f, y + s * 0.85f, -0.05f), 0.14f, 0.14f, 4); }

            m.Road(-195f, -36f, 195f, -36f, 10f); m.Road(-190f, 46f, 190f, 46f, 9f); m.Road(-40f, -150f, -40f, 180f, 9f); m.Road(46f, -150f, 46f, 180f, 9f); m.Road(-170f, -104f, 170f, -104f, 9f); m.Road(-140f, 116f, 140f, 116f, 8f); m.Road(-116f, -98f, -116f, 110f, 8f); m.Road(118f, -98f, 118f, 110f, 8f);

            // Devon House
            m.Go(-78f, 78f).Keep(42f, 40f); m.Paint(Hex(0x5E9447)).Sheet(0f, 0f, 42f, 40f, 0.08f); m.Paint(White).Box(0f, -0.4f, 4f, 20f, 9f, 11f); m.Windows(0f, 0.8f, 4f, 20f, 7.4f, 11f, 3.7f, 2.8f, Hex(0x4A3B2C), 0.5f, 0.34f, 0.62f);
            m.Paint(Hex(0xF6F3EA)).Box(0f, 4.2f, -3.2f, 12f, 0.35f, 4f); for (int i = 0; i < 5; i++) m.Column(-5.4f + i * 2.7f, 0f, -4.8f, 0.2f, 4.2f, -1f, 8).Column(-5.4f + i * 2.7f, 4.5f, -4.8f, 0.16f, 3.4f, -1f, 8, false); m.Trim(0f, 7.9f, -3.2f, 12.4f, 0.3f, 4.4f);
            m.Paint(Hex(0x7A6A58)).Roof(0f, 8.6f, 4f, 21.4f, 12.4f, 3f, 0.4f); m.Steps(0f, 0f, -6.4f, 4f, 0.5f, 1.6f, 0f, 3); m.Haunt(0f, -12f, 7f);
            foreach (var (x, z) in new[] { (-16f, -14f), (16f, -14f), (-17f, 14f), (17f, 14f) }) { m.Go(-78f, 78f); m.Palm(x, z, 1.4f); }
            // The Bob Marley Museum and Tuff Gong
            m.Go(84f, 82f).Keep(34f, 34f); m.Paint(Hex(0xB9A98C)).Sheet(0f, 0f, 34f, 34f, 0.09f); m.Paint(Hex(0xEADCC0)).Box(0f, -0.4f, 5f, 15f, 6.4f, 11f); m.Windows(0f, 0.6f, 5f, 15f, 5.4f, 11f, 2.8f, 2.8f, Hex(0x3B4A3E), 0.5f); m.Paint(red).Roof(0f, 6f, 5f, 16.4f, 12.4f, 2.8f, 0.5f);
            foreach (var (i, c) in new[] { (0, red), (1, gold), (2, green) }) { m.Paint(c).Trim(0f, 0.4f + i * 0.6f, -16.6f, 32f, 0.6f, 0.4f); foreach (int s in new[] { -1, 1 }) m.Paint(c).Box(s * 3f, i * 1.4f, -16.6f, 0.9f, 1.4f, 0.9f); } m.Block(-10f, 0f, -16.6f, 12.6f, 2.2f, 0.4f).Block(10f, 0f, -16.6f, 12.6f, 2.2f, 0.4f);
            m.Statue(-8f, 0f, -7f, 1.35f, Hex(0x5A4B34)); foreach (int s in new[] { -1, 1 }) Speakers(m, 9f + s * 1.6f, -8f); m.Haunt(4f, -10f, 5f); m.Haunt(-4f, -4f, 5f);
            // The Ward Theatre and the Parade
            m.Go(0f, -72f, 180f).Keep(36f, 30f); m.Paint(Hex(0x8CC6E8)).Box(0f, -0.4f, 2f, 28f, 11f, 18f); m.Windows(0f, 0.8f, 2f, 28f, 9f, 18f, 4.6f, 3.4f, Hex(0x31566E), 0.5f, 0.4f, 0.65f);
            m.Paint(White).Trim(0f, 10.2f, 2f, 29f, 0.7f, 19f).Trim(0f, 5f, 2f, 28.6f, 0.4f, 18.6f); for (int i = 0; i < 5; i++) m.Arch(-10.4f + i * 5.2f, 0f, -8.6f, 5.2f, 5.2f, 1.6f, 3.4f, 4f, false); foreach (int s in new[] { -1, 1 }) { m.Paint(Hex(0x8CC6E8)).Box(s * 11.5f, 10.6f, -4f, 5f, 4f, 5f); m.Paint(White); m.pen.Dome(new Vector3(s * 11.5f, 14.6f, -4f), new Vector3(2.4f, 2.6f, 2.4f), 0f, 1f, 14, 4); } m.Haunt(0f, -13f, 6f);
            // Half Way Tree clock
            m.Go(-40f, 46f).Paint(Hex(0xC05A3C)).Box(0f, 0f, 0f, 3.6f, 13f, 3.6f, 0.86f); m.Paint(White).Trim(0f, 13f, 0f, 4.2f, 3.4f, 4.2f).Paint(Hex(0x3E6A5A)).Trim(0f, 16.4f, 0f, 4.4f, 3.2f, 4.4f, 0.04f); for (int s = 0; s < 4; s++) { m.Go(-40f, 46f, s * 90f); m.Shine(Hex(0xFFF1CC)); m.pen.Tube(new Vector3(0f, 14.7f, -2.12f), new Vector3(0f, 14.7f, -2.2f), 1.2f, 1.2f, 16); m.Paint(black); m.pen.Box(0f, 15.1f, -2.24f, 0.12f, 0.8f, 0.03f); m.pen.Box(0.3f, 14.7f, -2.24f, 0.6f, 0.12f, 0.03f); }
            // The National Stadium
            m.Go(152f, 146f).Keep(66f, 66f); m.Paint(Hex(0xC9523A)).Disc(0f, 0f, 21f, 0.12f, 36); m.Paint(Hex(0x57A046)).Disc(0f, 0f, 15f, 0.14f, 36);
            for (int k = 0; k < 6; k++) for (int i = 0; i < 28; i++) { if (i == 21 || i == 7) continue; float a = (i + 0.5f) * Mathf.PI * 2f / 28f, r = 22f + k * 1.5f; m.Go(152f + Mathf.Cos(a) * r, 146f + Mathf.Sin(a) * r, 90f - a * Mathf.Rad2Deg); m.Paint(k % 3 == 0 ? green : k % 3 == 1 ? gold : Hex(0xD8D4CC)).Box(0f, -0.2f, 0f, r * 0.226f, 0.8f + k * 0.8f, 1.52f); }
            m.Go(152f, 108f, 0f); m.Paint(Hex(0xA8A294)).Box(0f, 0f, 0f, 2.4f, 1.1f, 2.4f); m.Statue(0f, 1.1f, 0f, 1.5f, Hex(0x6E5236)); m.Bar(new Vector3(0.4f, 3f, 0f), new Vector3(1.8f, 4.3f, 0f), 0.12f); m.Haunt(0f, -5f, 4f);
            // The port: cranes, containers
            for (int i = 0; i < 3; i++) { m.Go(-92f + i * 34f, -148f); m.Paint(Hex(0xE07A2A)); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Box(a * 4f, 0f, b * 4f, 0.8f, 21f, 0.8f); m.Trim(0f, 20f, 0f, 9f, 1.2f, 9f).Trim(0f, 21f, -7f, 1.6f, 1.4f, 42f); m.Bar(new Vector3(0f, 32f, 1f), new Vector3(0f, 22f, -27f), 0.18f).Bar(new Vector3(0f, 32f, 1f), new Vector3(0f, 21f, 4f), 0.35f); m.Keep(12f, 14f); }
            for (int i = 0; i < 34; i++) { float x = -108f + i % 12 * 7.4f, z = -128f - i / 12 * 4f; m.Go(x, z); if (m.Free(new Vector2(x, z), 0.5f)) for (int k = 0; k < 1 + m.Luck() * 3f; k++) m.Paint(m.Pick(red, Hex(0x2F6FA8), gold, green, Hex(0xD9D6CE))).Box(0f, k * 2.5f, 0f, 6f, 2.5f, 2.4f); }
            m.Go(-68f, -132f).Keep(98f, 22f);
            // A pier with stalls, and the ones along the road
            for (int i = 0; i < 9; i++) { m.Go(62f + i * 10f, -120f); m.Keep(5f, 4f); m.Paint(Hex(0x7E5A3A)).Box(0f, 0f, 0f, 3.4f, 1f, 1.4f); m.Paint(m.Pick(red, gold, green, Hex(0x3FA7D6))).Trim(0f, 2.5f, 0f, 4.2f, 0.12f, 3f); foreach (int s in new[] { -1, 1 }) m.Paint(White).Column(s * 1.9f, 0f, -1.3f, 0.05f, 2.5f, -1f, 4, false); foreach (int s in new[] { -1, 0, 1 }) { m.Paint(m.Pick(Hex(0xF2A33A), Hex(0xE4572E), Hex(0x8CBF3F))); m.pen.Dome(new Vector3(s * 1f, 1.12f, 0f), Vector3.one * 0.32f, -0.5f, 1f, 8, 3); } if (i % 2 == 0) m.Haunt(0f, 4f, 5f); }
            foreach (var (x, z) in new[] { (28f, -20f), (-28f, 20f), (60f, -90f) }) { m.Go(x, z); Speakers(m, 0f, 0f); m.Keep(4f, 3f); }

            for (int i = 0; i < 5; i++) { m.Go(62f + i % 3 * 22f, -4f + i / 3 * 26f - 12f); m.Keep(15f, 15f); m.Tower(13f, 13f, 30f + i * 6f, Hex(0x3E7F8E), White, green); }
            Park(m, -150f, 0f, 50f, 56f, (x, z, s) => m.Palm(x, z, s * 1.2f), 12f);
            m.Quarter(-190f, -156f, 190f, 190f, 17f, 5.5f, wet, (w, d) =>
            {
                m.Cottage(w * 0.9f, d * 0.8f, m.Luck(3.2f, 6.4f), m.Pick(Hex(0xF4B6A6), Hex(0xF6DD8C), Hex(0x9FD8CB), Hex(0xA9CBE8), Hex(0xEBE3D0), Hex(0xD7B3E0), Hex(0xF7C59F)), m.Pick(Hex(0xA8483A), Hex(0x8E979D), Hex(0x5B7F8C)), 0.45f);
                if (m.Luck() < 0.35f) m.Paint(black).Column(w * 0.42f, 0f, d * 0.4f, 0.7f, 3.4f, 0.7f, 10);
            }, 0.88f);
            m.Grove(0f, 0f, 370f, 310f, 24f, (x, z, s) => { if (wet(m.Spot(x, z))) return; if (m.Luck() < 0.6f) m.Palm(x, z, s * 1.15f); else m.Tree(x, z, s, Hex(0x3F7A38)); });
            m.Loop(29f, 12f, -170f, -36f, 170f, -36f, 170f, 46f, -170f, 46f).Loop(42f, 10f, -40f, -140f, -40f, 170f, 46f, 170f, 46f, -140f);
        }

        /// <summary>A sound system, stacked as high as it goes.</summary>
        static void Speakers(Mason m, float x, float z)
        {
            for (int i = 0; i < 3; i++)
            {
                m.Paint(Hex(0x1E1F22)).Box(x, i * 1.15f, z, 1.5f, 1.12f, 1f); m.Paint(Hex(i == 0 ? 0xC8322B : i == 1 ? 0xF2C230 : 0x1E8A4A)).Trim(x, i * 1.15f + 1.02f, z - 0.02f, 1.52f, 0.1f, 1.02f);
                m.Paint(Hex(0x4C4F55)); foreach (int s in new[] { -1, 1 }) m.pen.Tube(new Vector3(x + s * 0.36f, i * 1.15f + 0.52f, z - 0.5f), new Vector3(x + s * 0.36f, i * 1.15f + 0.52f, z - 0.56f), 0.3f, 0.24f, 12);
            }
        }

        // ============================================================ New Beijing

        public static void Beijing(Mason m)
        {
            m.Pave(212f, Hex(0xB3ADA2), p => (p - new Vector2(0f, 238f)).magnitude < 40f);
            Color wall = Hex(0xA8362B), yellow = Hex(0xD99A2B), grey = Hex(0x8B8D8C), marble = Hex(0xE4E0D6);
            Square(m, 24f, Hex(0xBBB4A6), Hex(0x9B9486));
            m.Go(0f, -14f); m.Paint(marble).Box(0f, 0f, 0f, 5f, 1.6f, 5f).Box(0f, 1.6f, 0f, 2.6f, 14f, 1.8f, 0.86f).Trim(0f, 15.6f, 0f, 2.8f, 0.9f, 2f);
            m.Go(0f, 18f); m.Flag(0f, 0f, 14f, Hex(0xC9282D)); m.Go(0f, 18f); m.Paint(Hex(0xF2C230)); m.pen.Box(0.5f, 13.6f, -0.03f, 0.3f, 0.3f, 0.02f);
            m.Road(-205f, 40f, 205f, 40f, 14f); m.Road(-70f, 34f, -70f, -190f, 10f); m.Road(70f, 34f, 70f, -190f, 10f); m.Road(-190f, -80f, 190f, -80f, 10f); m.Road(-190f, -160f, 190f, -160f, 9f); m.Road(-104f, 48f, -104f, 180f, 9f); m.Road(104f, 48f, 104f, 180f, 9f);

            // The Gate of Heavenly Peace
            m.Go(0f, 62f).Keep(64f, 24f); m.Paint(wall);
            for (int i = -2; i <= 2; i++) m.Arch(i * 11f, 0f, 0f, 11f, 9f, 12f, i == 0 ? 5f : 4f, i == 0 ? 6f : 5f);
            m.Paint(marble).Trim(0f, 9f, -5.8f, 55f, 0.9f, 0.3f).Trim(0f, 9f, 5.8f, 55f, 0.9f, 0.3f); m.Go(0f, 62f, 0f, 9f); m.Hall(38f, 9f, 5.4f, 2, wall, yellow, 0.2f);
            m.Go(0f, 62f); m.Paint(Hex(0xC9282D)); for (int i = 0; i < 8; i++) if (i != 3 && i != 4) m.pen.Dome(new Vector3(-15.4f + i * 4.4f, 12.8f, -5.2f), new Vector3(0.75f, 0.85f, 0.75f), -1f, 1f, 10, 5);
            m.Haunt(0f, -14f, 9f);
            // The Forbidden City: a moat, walls with towers on the corners, and the halls behind each other
            m.Go(0f, 132f).Keep(136f, 128f); m.Paint(Hex(0xC4BCAC)).Sheet(0f, 0f, 108f, 110f, 0.09f);
            foreach (int s in new[] { -1, 1 }) m.Pool(s * 62f, 0f, 9f, 122f, marble); foreach (int s in new[] { -1, 1 }) m.Pool(s * 36f, 60f, 44f, 8f, marble);
            m.Paint(wall); foreach (int s in new[] { -1, 1 }) m.Box(s * 54f, -0.4f, 0f, 3f, 8f, 112f).Box(s * 32f, -0.4f, 54.5f, 42f, 8f, 3f).Box(s * 32f, -0.4f, -54.5f, 42f, 8f, 3f);
            m.Paint(yellow); foreach (int s in new[] { -1, 1 }) m.Trim(s * 54f, 7.6f, 0f, 4f, 0.6f, 113f).Trim(s * 32f, 7.6f, 54.5f, 43f, 0.6f, 4f).Trim(s * 32f, 7.6f, -54.5f, 43f, 0.6f, 4f);
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { m.Go(a * 54f, 132f + b * 54.5f); m.Paint(grey).Box(0f, -0.4f, 0f, 8f, 9f, 8f); m.Go(a * 54f, 132f + b * 54.5f, 0f, 8.6f); m.Hall(6f, 6f, 3f, 2, wall, yellow, 0f); }
            foreach (var (z, w, d, h, r) in new[] { (104f, 32f, 13f, 6f, 2), (134f, 46f, 17f, 8f, 2), (164f, 28f, 12f, 5.4f, 1) }) { m.Go(0f, z); m.Hall(w, d, h, r, wall, yellow, z == 134f ? 3.4f : 2f); m.Haunt(0f, -d * 0.5f - 10f, 6f); }
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) { m.Go(s * 40f, 94f + i * 25f, s * 90f); m.Hall(18f, 7f, 3.6f, 1, wall, yellow, 0.4f); }
            // Jingshan
            m.Go(0f, 238f, 0f, 17.4f); m.Paint(marble).Disc(0f, 0f, 8f, 0.7f, 20); m.Hall(8f, 8f, 4f, 3, wall, Hex(0x2F7F6A), 0.5f); m.Haunt(6f, -5f, 2f);

            // The Temple of Heaven
            m.Go(120f, -120f).Keep(58f, 58f); m.Paint(Hex(0x4F7F42)).Sheet(0f, 0f, 56f, 56f, 0.08f); m.Paint(marble); for (int i = 0; i < 3; i++) m.Column(0f, i * 1.3f - 0.1f, 0f, 21f - i * 4f, 1.4f, 21f - i * 4f, 36);
            for (int s = 0; s < 4; s++) { m.Go(120f, -120f, s * 90f); m.Paint(marble).Steps(0f, 0f, -19.4f, 5f, 3.9f, 11f, 0f, 9); }
            m.Go(120f, -120f, 0f, 3.9f); m.Paint(wall).Column(0f, 0f, 0f, 8.6f, 7f, 8.6f, 28); m.Shine(Mason.WarmWindow); for (int i = 0; i < 14; i++) { float a = (i + 0.5f) * Mathf.PI / 7f; m.pen.Box(Mathf.Cos(a) * 8.5f, 3f, Mathf.Sin(a) * 8.5f, 0.5f, 3f, 0.5f); }
            for (int i = 0; i < 3; i++) { float r = 12f - i * 2.7f, y = 6.8f + i * 4f; m.Paint(Hex(0x2E4F8E)); m.pen.Tube(new Vector3(0f, y, 0f), new Vector3(0f, y + (i == 2 ? 5.4f : 2.2f), 0f), r, i == 2 ? 0.4f : r - 3f, 30); if (i < 2) m.Paint(Hex(0x9C3A2C)).Column(0f, y + 2f, 0f, r - 3.4f, 2.1f, r - 3.4f, 26); }
            m.Paint(Hex(0xE4B23C)); m.pen.Dome(new Vector3(0f, 20.6f, 0f), new Vector3(0.8f, 1.1f, 0.8f), -1f, 1f, 10, 5); m.Haunt(14f, 0f, 3f);
            // The Bird's Nest
            m.Go(150f, 132f).Keep(64f, 60f); m.Paint(Hex(0x9E2B22)); for (int i = 0; i < 30; i++) { float a = i * Mathf.PI / 15f, b = (i + 1) * Mathf.PI / 15f; Vector3 P(float t, float r, float y) => new Vector3(Mathf.Cos(t) * r * 27f, y + Mathf.Sin(t * 2f) * 1.6f, Mathf.Sin(t) * r * 23f); m.Paint(Hex(0x9E2B22)); m.pen.Quad(P(a, 0.86f, 0f), P(a, 0.90f, 13f), P(b, 0.90f, 13f), P(b, 0.86f, 0f)); }
            m.Paint(Hex(0xC9CDD2)); for (int i = 0; i < 64; i++) { float a = i * Mathf.PI / 32f, lean = (i & 1) == 0 ? 0.34f : -0.42f, c = a + lean; m.Bar(new Vector3(Mathf.Cos(a) * 25f, 0f, Mathf.Sin(a) * 21f), new Vector3(Mathf.Cos(c) * 27.6f, 15f + Mathf.Sin(c * 2f) * 1.8f, Mathf.Sin(c) * 23.6f), 0.42f, 4); if ((i & 1) == 0) m.Bar(new Vector3(Mathf.Cos(c) * 27.6f, 15f + Mathf.Sin(c * 2f) * 1.8f, Mathf.Sin(c) * 23.6f), new Vector3(Mathf.Cos(c + 0.5f) * 17f, 17.4f, Mathf.Sin(c + 0.5f) * 13.6f), 0.36f, 4); }
            for (int i = 0; i < 22; i++) { float a = (i + 0.5f) * Mathf.PI / 11f; if (i % 11 == 5) continue; m.Go(150f + Mathf.Cos(a) * 24f, 132f + Mathf.Sin(a) * 20.4f, 90f - a * Mathf.Rad2Deg); m.Block(0f, 0f, 0f, 7f, 14f, 2f); } m.Go(150f, 132f); m.Paint(Hex(0x4F9B44)).Disc(0f, 0f, 15f, 0.12f, 30); m.Shine(Hex(0xFF4A3A)); m.pen.Ring(new Vector3(0f, 12f, 0f), 19.6f, 20f, 0.4f, 30); m.Haunt(0f, 0f, 8f);
            // The loop
            m.Go(-150f, -40f).Keep(36f, 36f); var loop = Hex(0x5D6873); m.Paint(loop).Box(-11f, -0.5f, -9f, 12f, 62f, 12f).Box(11f, -0.5f, 9f, 12f, 56f, 12f).Box(0f, 48f, 9f, 34f, 13f, 12f).Box(-11f, 48.4f, 0f, 12f, 13f, 30f).Box(0f, -0.5f, -9f, 34f, 10f, 12f).Box(11f, -0.5f, 0f, 12f, 10f, 30f);
            foreach (var (x, y, z, w, h, d) in new[] { (-11f, 9f, -9f, 12f, 39f, 12f), (11f, 9f, 9f, 12f, 39f, 12f), (0f, 48.2f, 9f, 34f, 12.4f, 12f), (-11f, 48.6f, 0f, 12f, 12.4f, 30f) }) m.Windows(x, y, z, w, h, d, 3.8f, 3f, Hex(0x2F3C4A), 0.4f, 0.8f, 0.62f);

            m.Quarter(-205f, -205f, 205f, 200f, 25f, 5f, p => p.y > 190f && Mathf.Abs(p.x) < 60f, (w, d) =>
            {
                float t = m.Luck(), far = m.Spot(0f, 0f).magnitude;
                if (t < 0.34f && far > 95f) m.Tower(w * 0.8f, d * 0.8f, m.Luck(34f, 82f), m.Pick(Glass, Hex(0x41505E)), Steel, Hex(0xFF5A46));
                else if (t < 0.66f) Courtyard(w, d);
                else m.House(w, d, m.Luck(12f, 22f), m.Pick(Hex(0xC7BBA8), Hex(0xA9A39A), Hex(0xB98F76)), Hex(0xDDD6C8), grey);
            });
            void Courtyard(float w, float d) { float t = 4.4f; foreach (int s in new[] { -1, 1 }) { m.Paint(grey).Box(0f, -0.4f, s * (d - t) * 0.5f, w, 3.8f, t).Box(s * (w - t) * 0.5f, -0.4f, 0f, t, 3.6f, d - t * 2f); m.Paint(Hex(0x55585A)).Roof(0f, 3.4f, s * (d - t) * 0.5f, w + 0.8f, t + 1.2f, 1.7f, 0.96f); m.Paint(Hex(0x5E6163)).Trim(s * (w - t) * 0.5f, 3.2f, 0f, t + 1f, 0.8f, d - t * 2f, 0.5f); } m.Paint(wall).Trim(w * 0.28f, 0f, -d * 0.5f - 0.05f, 1.8f, 2.6f, 0.2f); m.Paint(Hex(0xC9282D)); foreach (int s in new[] { -1, 1 }) m.pen.Dome(new Vector3(w * 0.28f + s * 1.5f, 2.2f, -d * 0.5f - 0.35f), new Vector3(0.26f, 0.32f, 0.26f), -1f, 1f, 8, 4); }
            m.Grove(0f, 0f, 380f, 360f, 26f, (x, z, s) => { if (m.Spot(x, z).y < 190f) m.Tree(x, z, s, m.Pick(Leaf, Hex(0x6C8B45), Hex(0x85994B))); });
            m.Loop(50f, 15f, -180f, 40f, 180f, 40f, 180f, -80f, -180f, -80f).Loop(66f, 11f, -190f, -160f, 190f, -160f, 104f, 170f, -104f, 170f);
        }

        // ============================================================ Harbin

        public static void Harbin(Mason m)
        {
            m.Pave(202f, Hex(0xA9A193), p => p.y > 116f && p.y < 156f);
            Color butter = Hex(0xE8CF93), mint = Hex(0xA9C9B4), rose = Hex(0xD9A08C), roof = Hex(0x4E6E62), white = Hex(0xF0ECE0), ice = Hex(0xBFE4F5);
            Square(m, 24f, Hex(0xB9AF9C), Hex(0x8F8672));
            // Central Street, straight down to the river
            m.Go(0f, 0f); m.Road(0f, 26f, 0f, 98f, 12f); m.Road(0f, -26f, 0f, -195f, 12f); m.Road(-195f, -40f, 195f, -40f, 10f); m.Road(-190f, 60f, 190f, 60f, 9f); m.Road(-80f, -34f, -80f, 104f, 9f); m.Road(96f, -34f, 96f, 104f, 9f); m.Road(-180f, -120f, 180f, -120f, 9f); m.Road(-188f, 106f, 188f, 106f, 8f);

            // Saint Sophia
            m.Go(50f, 12f, 90f).Keep(44f, 44f); var brick = Hex(0x9C4F3C); m.Paint(Hex(0xC2B7A2)).Disc(0f, 0f, 22f, 0.13f, 30);
            m.Paint(brick).Box(0f, -0.4f, 0f, 14f, 15f, 14f).Box(0f, -0.4f, 0f, 25f, 11f, 9f).Box(0f, -0.4f, 0f, 9f, 11f, 25f);
            for (int s = 0; s < 4; s++)
            {
                m.Go(50f, 12f, 90f + s * 90f); m.Paint(brick).Arch(0f, 0f, -12.9f, 9.4f, 12f, 1.2f, 4.4f, 8f, false); m.Paint(Hex(0x3A2A24)).Trim(0f, 0f, -12.45f, 4.4f, 5.6f, 0.1f);
                m.Shine(Mason.WarmWindow); foreach (int i in new[] { -1, 1 }) m.Trim(i * 5.6f, 6f, -7.06f, 1f, 4.4f, 0.08f); m.Paint(white).Trim(0f, 10.6f, -12.9f, 9.8f, 0.5f, 1.5f).Trim(0f, 14.4f, -6.9f, 14.6f, 0.5f, 0.5f);
                m.Paint(roof).Roof(0f, 10.6f, -8.8f, 9.6f, 9f, 3.4f, 0.02f);
                m.Go(50f, 12f, 90f); float a = (s + 0.5f) * Mathf.PI / 2f; var c = new Vector3(Mathf.Cos(a) * 8.6f, 0f, Mathf.Sin(a) * 8.6f); m.Paint(brick).Column(c.x, 0f, c.z, 2f, 15f, 1.9f, 8); m.Paint(roof); m.pen.Tube(new Vector3(c.x, 15f, c.z), new Vector3(c.x, 21f, c.z), 2.4f, 0.35f, 8); Onion(c.x, 21f, c.z, 0.9f);
            }
            m.Go(50f, 12f, 90f); m.Paint(brick).Column(0f, 14.6f, 0f, 6.2f, 6f, 6.2f, 20); m.Shine(Mason.WarmWindow); for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6f; m.pen.Box(Mathf.Cos(a) * 6.1f, 17.6f, Mathf.Sin(a) * 6.1f, 0.6f, 3f, 0.6f); } m.Paint(white); m.pen.Ring(new Vector3(0f, 20.6f, 0f), 5.6f, 6.8f, 0.5f, 24); m.Drum(0f, 20f, 0f, 5f, 7f); Onion(0f, 20.6f, 0f, 6.4f);
            void Onion(float x, float y, float z, float r) { m.Paint(Hex(0x3F8266)); float[] at = { 0f, 0.35f, 0.75f, 1.2f, 1.6f, 1.95f, 2.4f }, wide = { 0.86f, 1.08f, 1.12f, 0.86f, 0.46f, 0.18f, 0.05f }; for (int i = 0; i + 1 < at.Length; i++) m.pen.Tube(new Vector3(x, y + at[i] * r, z), new Vector3(x, y + at[i + 1] * r, z), wide[i] * r, wide[i + 1] * r, 20, false); m.Paint(Hex(0xE0B84C)); float t = y + 2.3f * r, k = Mathf.Clamp(r * 0.3f, 0.5f, 1.7f); m.pen.Box(x, t + k, z, k * 0.14f, k * 2f, k * 0.14f); m.pen.Box(x, t + k * 1.35f, z, k * 0.14f, k * 0.14f, k * 1.1f); m.pen.Box(x, t + k * 0.95f, z, k * 0.14f, k * 0.14f, k * 0.7f); }
            m.Go(50f, 12f, 90f); m.Haunt(0f, -18f, 5f); m.Haunt(18f, 2f, 4f);

            // The fallen of 2095
            m.Go(-14f, 12f); m.Paint(Hex(0x4A4C50)).Box(0f, 0f, 0f, 5f, 0.8f, 2.4f).Box(0f, 0.8f, 0f, 3.6f, 3.4f, 0.7f, 0.92f); m.pen.Paint(Hex(0xD8D2C2)); m.pen.Write("HARBIN 2095", new Vector3(0f, 3.4f, -0.4f), 0.32f); m.pen.Write("THE LAST BATTLE", new Vector3(0f, 2.8f, -0.4f), 0.26f); m.pen.Write("OF THE LAST WAR", new Vector3(0f, 2.4f, -0.4f), 0.26f); m.Haunt(0f, -4f, 3f);

            // The Songhua, its embankment and the column of the flood
            m.Go(0f, 136f).Keep(410f, 46f); m.Paint(Hex(0x8B857A)); foreach (int s in new[] { -1, 1 }) m.Box(0f, -3f, s * 20f, 290f, 3.7f, 1.4f); m.Paint(Hex(0x9CCDE2)).Sheet(0f, 0f, 292f, 39f, 0.10f); m.Paint(Hex(0xD6EEF7)); for (int i = 0; i < 26; i++) { m.Go(m.Luck(-135f, 135f), 136f + m.Luck(-14f, 14f), m.Luck(0f, 180f)); m.Paint(Hex(0xD6EEF7)).Sheet(0f, 0f, m.Luck(5f, 16f), m.Luck(0.1f, 0.35f), 0.125f); }
            m.Go(0f, 136f); m.Steps(0f, 0f, -18.6f, 9f, 0.72f, 1.6f, 180f, 2); m.Haunt(0f, 0f, 14f); m.Haunt(-50f, 2f, 12f); m.Haunt(60f, 0f, 12f);
            m.Go(0f, 100f); m.Paint(white).Column(0f, 0f, 0f, 2.6f, 1.6f, 2.4f, 16).Column(0f, 1.6f, 0f, 1.1f, 15f, 0.9f, 14); m.Statue(0f, 16.6f, 0f, 1.7f, Hex(0x7B7F84)); for (int i = 0; i < 9; i++) { float a = Mathf.PI * (i + 0.5f) / 9f; m.Column(Mathf.Cos(a) * 14f, 0f, Mathf.Sin(a) * 3.4f - 1f, 0.35f, 5f, -1f, 8); } m.Paint(white).Trim(0f, 5f, 0.6f, 29f, 0.7f, 5.2f);
            // The Ice Palace, kept frozen all year
            m.Go(0f, 182f); m.Keep(150f, 46f); Color[] glows = { Hex(0x4FD2FF), Hex(0xFF5FA8), Hex(0x8C6BFF), Hex(0x5CFFB0), Hex(0xFFC44F) };
            for (int i = 0; i < 9; i++)
            {
                float x = -56f + i * 14f, h = 12f + 15f * Mathf.Sin((i + 0.5f) / 9f * Mathf.PI); m.Paint(ice).Box(x, -0.4f, 6f, 8f, h, 8f, 0.86f); for (int k = 0; k < 3; k++) { m.Shine(glows[(i + k) % 5]).Trim(x, h * (0.22f + k * 0.28f), 6f, 8.1f - k * 0.4f, 0.4f, 8.1f - k * 0.4f); }
                m.Paint(Hex(0xDDF3FB)); for (int a = -1; a <= 1; a += 2) for (int b = -1; b <= 1; b += 2) m.Trim(x + a * 3f, h - 0.4f, 6f + b * 3f, 1.2f, 1.5f, 1.2f); m.pen.Crystal(new Vector3(x, h - 0.6f, 6f), Vector3.up, 2.2f, 8f); if (i < 8) { m.Paint(ice).Box(x + 7f, -0.4f, 6f, 7f, 7f, 3f); m.Shine(glows[(i + 3) % 5]).Trim(x + 7f, 6.2f, 6f, 7f, 0.3f, 3.1f); }
            }
            m.Paint(ice).Arch(0f, 0f, -12f, 13f, 9f, 3f, 6f, 6.4f); m.Shine(glows[0]).Trim(0f, 9f, -12f, 13.2f, 0.4f, 3.2f); m.Sign(0f, 9.5f, -12f, 14f, 2f, "ICE PALACE", Hex(0xBFE4F5), Hex(0x2F6FFF), 1.2f, true); m.Haunt(0f, -5f, 7f); m.Haunt(-30f, -8f, 6f); m.Haunt(30f, -8f, 6f);
            m.Wheel(-128f, 176f, 0f, 20f, Hex(0xE4E9EE), Hex(0xFF7A5C));
            // The hall of the Pact: red banners
            m.Go(-46f, 8f, -90f).Keep(24f, 36f); m.Go(-46f, 8f, -90f); m.House(32f, 15f, 15f, butter, white, roof, 3.6f, 4.4f); m.Paint(Hex(0xB3242A)); for (int i = 0; i < 4; i++) m.Trim(-10.5f + i * 7f, 5f, -7.75f, 1.6f, 8.6f, 0.1f); m.Haunt(0f, -12f, 5f);

            string[] shops = { "MODERN HOTEL", "RED SAUSAGE", "FURS", "BREAD", "BOOKS", "TEA", "SKATES", "CHURIN" };
            int shop = 0;
            m.Quarter(-196f, -198f, 196f, 112f, 22f, 4f, p => p.y > 100f, (w, d) =>
            {
                float t = m.Luck();
                if (t < 0.2f && m.Spot(0f, 0f).magnitude > 80f) { m.Tower(w * 0.8f, d * 0.8f, m.Luck(30f, 58f), Glass, Steel, m.Pick(glows)); return; }
                var c = m.Pick(butter, mint, rose, Hex(0xC9B8D8), Hex(0xE3DCC8)); float h = m.Luck(9f, 14f); m.House(w, d, h, c, white, roof, 3f, 4f);
                m.Paint(white); foreach (int s in new[] { -1, 1 }) m.Trim(s * (w * 0.5f - 0.5f), 0f, -d * 0.5f - 0.1f, 0.8f, h, 0.35f); if (t < 0.45f) { m.Paint(c).Column(w * 0.5f - 1.6f, h, -d * 0.5f + 1.6f, 1.9f, 2.6f, 1.9f, 10, false); m.Paint(roof); m.pen.Dome(new Vector3(w * 0.5f - 1.6f, h + 2.6f, -d * 0.5f + 1.6f), new Vector3(2.2f, 3f, 2.2f), 0f, 1f, 12, 4); }
                if (t > 0.5f) m.Sign(0f, 3.4f, -d * 0.5f - 0.35f, Mathf.Min(w * 0.8f, 9f), 1.2f, shops[shop++ % shops.Length], Hex(0x1C2028), m.Pick(glows), 0.62f, true);
            });
            m.Grove(0f, -10f, 370f, 200f, 25f, (x, z, s) => m.Tree(x, z, s, m.Pick(Leaf, Hex(0x7B9A4E))));
            m.Loop(36f, 13f, -170f, -40f, 170f, -40f, 170f, 60f, -170f, 60f).Loop(52f, 10f, -160f, 110f, 160f, 110f, 160f, 160f, -160f, 160f);
        }

        // ============================================================ New Tokyo

        public static void Tokyo(Mason m)
        {
            var river = Mason.Along(Sights.Sumida, 20f);
            Func<Vector2, bool> wet = p => p.y < -204f || river(p);
            m.Pave(212f, Hex(0x9B9C9C), wet).Quay(Sights.Sumida, 17f, Hex(0x85888A));
            m.Go(0f, -210f); m.Paint(Hex(0x85888A)).Box(0f, -7f, 0f, 130f, 7.5f, 1.4f);
            Color[] neon = { Hex(0xFF2E88), Hex(0x28E0FF), Hex(0xFFE14A), Hex(0x9B5CFF), Hex(0x4DFF9A), Hex(0xFF6A3C) };
            Color blossom = Hex(0xF2B6CB), red = Hex(0xC4342B), slate = Hex(0x3F4A54);
            // Shibuya Crossing
            Square(m, 22f, Hex(0x4B4E54), Hex(0x5B5F66));
            m.Go(0f, 0f); for (int s = 0; s < 4; s++) { m.Go(0f, 0f, s * 90f); m.Zebra(0f, -16.5f, 13f, 4.4f); m.Go(0f, 0f, 45f + s * 90f); m.Zebra(0f, -7f, 5.6f, 12f); }
            m.Road(0f, -26f, 0f, -200f, 13f); m.Road(0f, 26f, 0f, 200f, 13f); m.Road(-26f, 0f, -205f, 0f, 13f); m.Road(26f, 0f, 138f, 0f, 13f);
            m.Road(-86f, -190f, -86f, 190f, 10f); m.Road(76f, -190f, 76f, 190f, 10f); m.Road(-190f, 100f, 136f, 100f, 9f); m.Road(-190f, -100f, 138f, -100f, 9f);
            string[] says = { "\u30fb", "SHIBUYA", "RAMEN", "KARAOKE", "NEW TOKYO", "ARCADE", "SUSHI", "HOTEL" };
            for (int i = 0; i < 4; i++)
            {
                float x = (i & 1) == 0 ? -34f : 34f, z = i < 2 ? 34f : -34f; m.Go(x, z).Keep(26f, 26f); float h = 30f + i * 8f; m.Tower(21f, 21f, h, Hex(0x2C3340), Slate, neon[i]);
                m.Go(x, z, Mathf.Atan2(x, z) * Mathf.Rad2Deg); m.Paint(Hex(0x12141C)).Trim(0f, 8f, -16.6f, 15f, 9f, 0.4f); for (int k = 0; k < 5; k++) m.Shine(neon[(i + k) % 6]).Trim(-6f + k * 3f, 9.4f + (k * 7 % 3), -16.85f, 2.2f, 2.4f + k * 7 % 4, 0.1f); m.Sign(0f, 17.4f, -16.6f, 15f, 2.6f, says[i + 1], Hex(0x12141C), neon[(i + 1) % 6], 1.7f, true); m.Shine(neon[(i + 3) % 6]).Trim(0f, 7.6f, -16.8f, 15.2f, 0.3f, 0.2f);
            }
            m.Go(-15f, -15f, 45f); m.Paint(Hex(0x77736B)).Box(0f, 0f, 0f, 1.6f, 1.1f, 1.6f); m.Paint(Hex(0x6B5A3E)); m.pen.Tube(new Vector3(0f, 1.1f, 0.25f), new Vector3(0f, 1.7f, -0.05f), 0.3f, 0.2f, 8); m.pen.Dome(new Vector3(0f, 1.9f, -0.15f), new Vector3(0.2f, 0.2f, 0.25f), -1f, 1f, 8, 4); foreach (int s in new[] { -1, 1 }) m.pen.Tube(new Vector3(s * 0.12f, 2f, -0.08f), new Vector3(s * 0.15f, 2.22f, -0.08f), 0.07f, 0.01f, 4);

            // Tokyo Tower
            m.Go(-46f, -152f).Keep(38f, 34f); float Half(float t) => Mathf.Lerp(14f, 0.8f, 1f - Mathf.Pow(1f - t, 2.3f)); const float High = 92f;
            for (int i = 0; i < 12; i++)
            {
                m.Paint(i % 4 < 2 ? Hex(0xE8542A) : White); float t = i / 12f, u = (i + 1) / 12f, a = Half(t), b = Half(u), r = Mathf.Lerp(0.6f, 0.16f, t);
                for (int s = 0; s < 4; s++) { m.Go(-46f, -152f, s * 90f); m.Bar(new Vector3(-a, t * High, -a), new Vector3(-b, u * High, -b), r, 5); m.Bar(new Vector3(-a, t * High, -a), new Vector3(b, u * High, -b), r * 0.45f, 3); m.Bar(new Vector3(a, t * High, -a), new Vector3(-b, u * High, -b), r * 0.45f, 3); m.Bar(new Vector3(-b, u * High, -b), new Vector3(b, u * High, -b), r * 0.5f, 3); }
            }
            m.Go(-46f, -152f); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Block(a * 13f, 0f, b * 13f, 2.4f, 9f, 2.4f); m.Paint(White).Box(0f, High * 0.44f, 0f, 12f, 4.4f, 12f).Box(0f, High * 0.74f, 0f, 5f, 2.4f, 5f); m.Shine(Hex(0xFFB45C)).Trim(0f, High * 0.44f + 1.6f, 0f, 12.2f, 1.2f, 12.2f).Trim(0f, High * 0.74f + 0.8f, 0f, 5.2f, 0.7f, 5.2f); m.Paint(White).Bar(new Vector3(0f, High, 0f), new Vector3(0f, High + 13f, 0f), 0.3f); m.Haunt(0f, 0f, 9f);
            // The Skytree, over the river
            m.Go(196f, 62f).Keep(26f, 26f); for (int i = 0; i < 16; i++) { float t = i / 16f, u = (i + 1) / 16f, a = Mathf.Lerp(9.5f, 3f, Mathf.Sqrt(t)), b = Mathf.Lerp(9.5f, 3f, Mathf.Sqrt(u)); m.Paint(Hex(0xE4EAF0)); for (int k = 0; k < 9; k++) { float p = k * Mathf.PI * 2f / 9f, q = p + 0.35f, s = p - 0.35f; m.Bar(new Vector3(Mathf.Cos(p) * a, t * 128f, Mathf.Sin(p) * a), new Vector3(Mathf.Cos(q) * b, u * 128f, Mathf.Sin(q) * b), 0.2f, 4); m.Bar(new Vector3(Mathf.Cos(p) * a, t * 128f, Mathf.Sin(p) * a), new Vector3(Mathf.Cos(s) * b, u * 128f, Mathf.Sin(s) * b), 0.2f, 4); } }
            m.Paint(Hex(0xB9C4CE)).Column(0f, 0f, 0f, 2.4f, 128f, 2f, 12); foreach (var (y, r) in new[] { (98f, 7.6f), (118f, 5.6f) }) { m.Paint(Hex(0xD6DEE6)); m.pen.Tube(new Vector3(0f, y, 0f), new Vector3(0f, y + 4.6f, 0f), r * 0.6f, r, 22); m.pen.Tube(new Vector3(0f, y + 4.6f, 0f), new Vector3(0f, y + 6.4f, 0f), r, r * 0.8f, 22); m.Drum(0f, y + 3f, 0f, r * 0.9f, 3.2f); m.Shine(y < 100f ? Hex(0x5CC8FF) : Hex(0xB07CFF)); m.pen.Tube(new Vector3(0f, y + 4.1f, 0f), new Vector3(0f, y + 4.7f, 0f), r + 0.08f, r + 0.08f, 22, false); }
            m.Paint(White); m.pen.Tube(new Vector3(0f, 128f, 0f), new Vector3(0f, 158f, 0f), 1f, 0.2f, 8); m.Shine(Hex(0xFFFFFF)).Trim(0f, 158f, 0f, 0.6f, 0.6f, 0.6f);

            // Senso-ji: the Thunder Gate, the hall and the pagoda
            m.Go(112f, 142f).Keep(56f, 74f); m.Paint(Hex(0xBDB6A8)).Sheet(0f, 0f, 54f, 72f, 0.10f); m.Go(112f, 116f); m.Paint(red); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 0, 1 }) m.Column(a * (b == 0 ? 2.8f : 5.4f), 0f, b * 1.9f, 0.4f, 5.6f, -1f, 8); m.Trim(0f, 4.9f, 0f, 12.4f, 0.8f, 4.6f); m.Eaves(0f, 5.7f, 0f, 16f, 8f, 3.6f, true, slate);
            m.Paint(Hex(0xD8352A)); m.pen.Tube(new Vector3(0f, 1.7f, 0f), new Vector3(0f, 2.1f, 0f), 0.9f, 1.4f, 16); m.pen.Tube(new Vector3(0f, 2.1f, 0f), new Vector3(0f, 4.3f, 0f), 1.4f, 1.4f, 16); m.pen.Tube(new Vector3(0f, 4.3f, 0f), new Vector3(0f, 4.7f, 0f), 1.4f, 0.9f, 16); m.Paint(Hex(0x17181A)); m.pen.Tube(new Vector3(0f, 1.5f, 0f), new Vector3(0f, 1.8f, 0f), 0.95f, 0.95f, 16); m.pen.Tube(new Vector3(0f, 4.6f, 0f), new Vector3(0f, 4.9f, 0f), 0.95f, 0.95f, 16);
            m.Go(112f, 160f); m.Hall(27f, 15f, 6.4f, 2, red, slate, 1.8f); m.Go(112f, 116f); m.Haunt(0f, -6f, 4f); m.Haunt(0f, 16f, 7f);
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) { m.Go(112f + s * 7.6f, 126f + i * 6f, s * 90f); m.Paint(Hex(0x7A4E32)).Box(0f, 0f, 0f, 4.8f, 2.4f, 2.4f); m.Paint(neon[i]).Trim(0f, 2.4f, -0.5f, 5f, 0.14f, 3.4f); m.Shine(Hex(0xFFB35C)).Trim(-1.6f, 1.7f, -1.5f, 0.35f, 0.5f, 0.35f).Trim(1.6f, 1.7f, -1.5f, 0.35f, 0.5f, 0.35f); }
            m.Go(92f, 142f); for (int i = 0; i < 5; i++) { float w = 7f - i * 0.75f, y = i * 4.3f; m.Paint(red).Box(0f, y, 0f, w, 3.4f, w); m.Shine(Mason.WarmWindow).Trim(0f, y + 1f, 0f, w * 0.5f, 1.4f, w + 0.1f); m.Eaves(0f, y + 3.4f, 0f, w + 4f, w + 4f, i == 4 ? 3f : 1f, i == 4, slate); } m.Paint(Hex(0xD9A93C)).Bar(new Vector3(0f, 23.6f, 0f), new Vector3(0f, 31f, 0f), 0.16f);

            // The Imperial Palace: moat, stone walls, the white keep
            m.Go(-140f, 52f).Keep(82f, 74f); m.Paint(Hex(0x55803F)).Sheet(0f, 0f, 60f, 52f, 0.12f); foreach (int s in new[] { -1, 1 }) { m.Pool(s * 35f, 0f, 9f, 70f, Hex(0x8E8E86)); m.Pool(0f, s * 31f + 0f, 60f, 8f, Hex(0x8E8E86)); }
            m.Bridge(-140f, 14f, -140f, 34f, 5f, Hex(0x9A9486), Hex(0x6B665C), 1.2f); m.Go(-140f, 56f); m.Paint(Hex(0x8D8C84)).Box(0f, -0.4f, 0f, 26f, 7.4f, 24f, 0.8f); for (int i = 0; i < 3; i++) { float w = 17f - i * 3.6f, y = 7f + i * 5f; m.Paint(White).Box(0f, y, 0f, w, 3.8f, w * 0.9f); m.Windows(0f, y + 0.4f, 0f, w, 3f, w * 0.9f, 3f, 2.6f, Hex(0x2A2F34), 0.4f, 0.4f, 0.4f); m.Eaves(0f, y + 3.8f, 0f, w + 4.4f, w * 0.9f + 4.4f, i == 2 ? 4f : 1.3f, i == 2, Hex(0x47626A)); }
            m.Steps(0f, 0f, -15.6f, 5f, 7f, 12f, 0f, 16); m.Go(-140f, 52f); foreach (var (x, z) in new[] { (-22f, -18f), (22f, -18f), (-23f, 4f), (23f, 6f), (-20f, 20f), (20f, 21f), (-12f, -20f), (12f, -20f) }) { m.Go(-140f, 52f); m.Tree(x, z, 1.1f, blossom); } m.Haunt(10f, -14f, 6f);
            // Shinjuku's twin towers
            m.Go(-130f, 148f).Keep(38f, 24f); foreach (int s in new[] { -1, 1 }) { m.Go(-130f + s * 9.4f, 148f); m.Tower(13f, 15f, 84f, Hex(0x5C6A78), Hex(0xAEB6BE), neon[s + 1]); } m.Go(-130f, 148f); m.Paint(Hex(0x8E98A4)).Box(0f, -0.4f, 0f, 34f, 34f, 13f); m.Windows(0f, 1f, 0f, 34f, 31f, 13f, 3.7f, 2.6f, Hex(0x2D3A48), 0.4f, 0.7f, 0.6f);
            // The Rainbow Bridge
            m.Go(110f, -262f, 90f); m.Paint(White).Box(0f, 11f, 0f, 9f, 1.4f, 220f); foreach (int s in new[] { -1, 1 })
            {
                m.Paint(White); foreach (int a in new[] { -1, 1 }) m.Box(a * 5.4f, -9f, s * 42f, 2f, 54f, 3f); m.Trim(0f, 36f, s * 42f, 11f, 2f, 2.4f).Trim(0f, 22f, s * 42f, 11f, 1.4f, 2.4f);
                foreach (int a in new[] { -1, 1 }) for (int i = 0; i < 10; i++) { float t = i / 10f, u = (i + 1) / 10f, y0 = 44f - 31f * (1f - (1f - t) * (1f - t)), y1 = 44f - 31f * (1f - (1f - u) * (1f - u)); m.Paint(White); m.Bar(new Vector3(a * 5.2f, y0, s * (42f + 60f * t)), new Vector3(a * 5.2f, y1, s * (42f + 60f * u)), 0.3f, 4).Bar(new Vector3(a * 5.2f, y0, s * 42f * (1f - t)), new Vector3(a * 5.2f, y1, s * 42f * (1f - u)), 0.3f, 4); m.Shine(neon[i % 6]).Trim(a * 5.2f, y1, s * (42f + 60f * u), 0.5f, 0.5f, 0.5f).Trim(a * 5.2f, y1, s * 42f * (1f - u), 0.5f, 0.5f, 0.5f); }
            }
            Park(m, -44f, 66f, 42f, 36f, (x, z, s) => m.Tree(x, z, s, blossom), 9f);
            m.Go(-44f, 44f); m.Paint(red); foreach (int s in new[] { -1, 1 }) m.Column(s * 2.6f, 0f, 0f, 0.28f, 5.4f, 0.24f, 8); m.Trim(0f, 4.2f, 0f, 6f, 0.35f, 0.35f).Trim(0f, 5.3f, 0f, 7.6f, 0.45f, 0.6f);
            m.Quarter(-205f, -202f, 134f, 205f, 20f, 3.6f, wet, (w, d) =>
            {
                float t = m.Luck(); int k = (int)(m.Luck() * 6f) % 6;
                if (t < 0.36f) m.Tower(w * 0.9f, d * 0.9f, m.Luck(26f, 66f), m.Pick(Glass, Hex(0x39424E), Hex(0x55677A)), Steel, neon[k]);
                else { float h = m.Luck(9f, 24f); m.House(w, d, h, m.Pick(Hex(0xCBC6BC), Hex(0xAFA9A0), Hex(0xDAD6CC), Hex(0x9BA3A8)), White, Hex(0x6E747A)); if (t > 0.55f) { m.Paint(Hex(0x14161C)).Trim(w * 0.5f - 1f, 4f, -d * 0.5f - 0.7f, 1.3f, h * 0.6f, 0.4f); for (int i = 0; i < h * 0.6f / 1.6f - 0.5f; i++) m.Shine(neon[(k + i) % 6]).Trim(w * 0.5f - 1f, 4.4f + i * 1.6f, -d * 0.5f - 0.93f, 0.85f, 0.95f, 0.06f); } if (t > 0.8f) m.Sign(-w * 0.15f, 3.2f, -d * 0.5f - 0.3f, Mathf.Min(w * 0.6f, 6f), 1f, says[2 + k], Hex(0x14161C), neon[(k + 2) % 6], 0.55f, true); }
            });
            m.Grove(0f, 0f, 380f, 380f, 31f, (x, z, s) => { if (!wet(m.Spot(x, z))) m.Tree(x, z, s, m.Luck() < 0.6f ? blossom : Leaf); });
            m.Loop(48f, 16f, -180f, 0f, 130f, 0f, 130f, 100f, -180f, 100f).Loop(34f, 13f, 0f, -190f, 0f, 190f, 76f, 190f, 76f, -190f).Loop(62f, 11f, -86f, -180f, -86f, 180f, -190f, 100f, -190f, -100f);
        }
    }
}
