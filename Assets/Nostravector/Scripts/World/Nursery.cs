using UnityEngine;

namespace Nostravector
{
    /// <summary>What moves, or is carried, in the back room of the farmhouse. Ferry/Birth.cs puts it where it belongs.</summary>
    public static class Nursery
    {
        static readonly Color Wood = Mason.Hex(0x6B5038), Linen = Mason.Hex(0xEDE7D8), Iron = Mason.Hex(0x4A4F55), Blue = Mason.Hex(0x5E86A0);

        /// <summary>Planks, a latch, and the bolt on the inside. It hangs from its own z axis and reaches south.</summary>
        public static void Door(Pen p)
        {
            for (int i = 0; i < 5; i++) p.Paint(Pen.Shade(Wood, 0.9f + 0.06f * (i * 3 % 4))).Box(0f, 0.97f, -0.105f - i * 0.208f, 0.045f, 1.92f, 0.204f);
            p.Paint(Pen.Shade(Wood, 0.7f)).Box(0.03f, 0.35f, -0.52f, 0.03f, 0.10f, 1.0f).Box(0.03f, 1.55f, -0.52f, 0.03f, 0.10f, 1.0f).Paint(Iron).Box(-0.035f, 0.95f, -0.94f, 0.03f, 0.12f, 0.03f).Box(0.045f, 1.0f, -0.88f, 0.03f, 0.05f, 0.26f);
        }

        public static void Cradle(Pen p)
        {
            p.Paint(Wood).Box(0f, 0.30f, 0f, 0.40f, 0.05f, 0.74f);
            foreach (float s in new[] { -1f, 1f })
            {
                p.Paint(Wood).Box(s * 0.22f, 0.42f, 0f, 0.035f, 0.24f, 0.78f).Box(0f, s > 0f ? 0.50f : 0.45f, s * 0.38f, 0.44f, s > 0f ? 0.42f : 0.30f, 0.035f);
                // Two rockers under it.
                for (int i = 0; i < 6; i++) { float a = (i - 3f) * 0.21f, b = a + 0.21f; p.Paint(Pen.Shade(Wood, 0.8f)).Tube(new Vector3(Mathf.Sin(a) * 0.55f, 0.57f - Mathf.Cos(a) * 0.55f, s * 0.28f), new Vector3(Mathf.Sin(b) * 0.55f, 0.57f - Mathf.Cos(b) * 0.55f, s * 0.28f), 0.022f, 0.022f, 6); }
                p.Box(0f, 0.16f, s * 0.28f, 0.05f, 0.26f, 0.05f);
            }
            p.Paint(Linen).Box(0f, 0.36f, 0f, 0.38f, 0.08f, 0.70f);
        }

        public static void Kettle(Pen p)
        {
            p.Paint(Iron).Dome(new Vector3(0f, 0.09f, 0f), new Vector3(0.12f, 0.10f, 0.12f), -0.85f, 1f, 14, 5).Tube(new Vector3(0f, 0.18f, 0f), new Vector3(0f, 0.215f, 0f), 0.02f, 0.015f, 8);
            p.Tube(new Vector3(0.09f, 0.08f, 0f), new Vector3(0.19f, 0.17f, 0f), 0.026f, 0.014f, 8).Paint(Wood).Tube(new Vector3(-0.09f, 0.16f, 0f), new Vector3(-0.05f, 0.28f, 0f), 0.010f, 0.010f, 6).Tube(new Vector3(-0.05f, 0.28f, 0f), new Vector3(0.05f, 0.28f, 0f), 0.013f, 0.013f, 6).Tube(new Vector3(0.05f, 0.28f, 0f), new Vector3(0.09f, 0.16f, 0f), 0.010f, 0.010f, 6);
        }

        public static void Sheets(Pen p)
        {
            for (int i = 0; i < 4; i++) p.Paint(i % 2 == 0 ? Linen : Pen.Shade(Linen, 0.9f)).Box((i % 2) * 0.012f, 0.03f + i * 0.056f, 0f, 0.36f, 0.05f, 0.46f);
        }

        /// <summary>A newborn, wrapped up to the chin, on his back along x.</summary>
        public static void Child(Pen p)
        {
            // The head is at the end of x. The blanket is one long bundle, with a fold round his head.
            p.Paint(Blue).Dome(new Vector3(-0.02f, 0f, 0f), new Vector3(0.20f, 0.072f, 0.088f), -1f, 1f, 18, 9).Dome(new Vector3(0.10f, 0.008f, 0f), new Vector3(0.13f, 0.080f, 0.096f), -1f, 1f, 18, 9);
            p.Paint(Pen.Shade(Blue, 1.12f)).Dome(new Vector3(0.232f, -0.008f, 0f), new Vector3(0.090f, 0.064f, 0.086f), -1f, 0.5f, 18, 8);
            p.Paint(Mason.Hex(0xC99A7C)).Dome(new Vector3(0.235f, 0.034f, 0f), new Vector3(0.066f, 0.060f, 0.058f), -1f, 1f, 16, 9);
            p.Paint(Mason.Hex(0xBE8C6E)).Dome(new Vector3(0.236f, 0.093f, 0f), new Vector3(0.010f, 0.010f, 0.009f), -1f, 1f, 8, 4);
            p.Paint(Mason.Hex(0x2A1D18)).Dome(new Vector3(0.268f, 0.036f, 0f), new Vector3(0.056f, 0.059f, 0.060f), -1f, 1f, 14, 7);
            foreach (float s in new[] { -1f, 1f }) p.Box(0.250f, 0.092f, s * 0.024f, 0.004f, 0.006f, 0.020f);
        }

        /// <summary>A heavy blanket over her knees, down to the bed on every side.</summary>
        public static void Blanket(Pen p)
        {
            const int Long = 14, Wide = 12;
            p.Paint(Mason.Hex(0x9A4B3A));
            Vector3 At(int i, int j)
            {
                float u = i / (float)Long, v = j / (float)Wide * 2f - 1f;
                float ridge = Mathf.Sin(Mathf.Clamp01(u * 1.02f) * Mathf.PI * 0.72f + 0.42f), round = Mathf.Pow(Mathf.Max(0f, 1f - v * v), 0.55f);
                float fold = 0.012f * Mathf.Sin(u * 19f + v * 7f) + 0.010f * Mathf.Sin(v * 23f - u * 5f);
                return new Vector3(u * 1.16f, i == 0 ? 0.01f : Mathf.Max(0.02f, 0.50f * ridge * round + fold * round), v * 0.70f);
            }
            for (int i = 0; i < Long; i++)
                for (int j = 0; j < Wide; j++)
                {
                    p.Paint(Pen.Shade(i == Long - 1 ? Mason.Hex(0xD9B45A) : Mason.Hex(0x9A4B3A), 0.985f + 0.03f * ((i + j) % 2)));
                    p.Quad(At(i, j), At(i, j + 1), At(i + 1, j + 1), At(i + 1, j));
                }
        }
    }
}
