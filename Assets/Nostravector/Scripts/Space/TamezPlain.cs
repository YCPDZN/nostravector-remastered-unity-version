using UnityEngine;

namespace Nostravector
{
    /// <summary>The country round his house as the films show it (Nightmare/NightmareTamez.cs): silver grass, black glass, and Tamez II low in the sky.</summary>
    public static partial class Tamez
    {
        /// <summary>The middle of the house, out on that plain. Its door looks to +z, as everywhere.</summary>
        public static readonly Vector3 HomeAt = new Vector3(-9f, 0f, -27f);

        static Pen Worn(Pen pen, Color c, float by) => pen.Paint(Pen.Shade(c, pen.Next(1f - by, 1f + by)));

        static float Meadow(float x, float z)
        {
            float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 9f) / 40f), home = Mathf.Clamp01((new Vector2(x - HomeAt.x, z - HomeAt.z).magnitude - 9f) / 9f);
            return (far * (3.4f * Mathf.PerlinNoise(x * 0.028f + 5f, z * 0.028f + 2f) - 1.0f) + 0.10f * Mathf.PerlinNoise(x * 0.34f, z * 0.34f)) * home - 0.04f;
        }

        public static void Plain(Pen pen, bool late, bool sparing)
        {
            Color soil = Items.Hex(0x737A94), blade = Items.Hex(0xB9C0D4), glass = Items.Hex(0x1C1A2A);
            const float step = 1.8f;
            for (int i = -50; i < 50; i++)
                for (int k = -50; k < 50; k++)
                {
                    float x = i * step, z = k * step;
                    Vector3 P(float u, float v) => new Vector3(u, Meadow(u, v), v);
                    Worn(pen, soil, 0.07f).Quad(P(x, z), P(x, z + step), P(x + step, z + step), P(x + step, z));
                }
            pen.Paint(Pen.Shade(soil, 0.6f)).Box(0f, -4.4f, 0f, 600f, 1f, 600f);
            // Silver grass in tufts, thick where the camera is and thinner further out
            int many = sparing ? 1300 : 4600;
            for (int i = 0; i < many; i++)
            {
                float r = 0.9f + 52f * Mathf.Pow(pen.Next(), 1.35f), a = pen.Next(0f, Mathf.PI * 2f), x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r + 3f;
                if (new Vector2(x - HomeAt.x, z - HomeAt.z).magnitude < 7.4f || r > 40f && z > 20f) continue;
                Worn(pen, blade, 0.24f);
                for (int k = 0; k < 3; k++)
                {
                    float tall = pen.Next(0.24f, 0.70f) * (new Vector2(x, z).magnitude < 1.6f ? 0.5f : 1f), wide = 0.020f + r * 0.0011f, turn = pen.Next(0f, 6.28f);
                    float u = x + pen.Next(-0.16f, 0.16f), v = z + pen.Next(-0.16f, 0.16f);
                    var foot = new Vector3(u, Meadow(u, v) - 0.02f, v);
                    // All of it leans with the wind
                    var tip = foot + new Vector3(pen.Next(0.05f, 0.34f), tall, pen.Next(-0.12f, 0.16f));
                    var side = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * wide;
                    pen.Triangle(foot - side, tip, foot + side).Triangle(foot + side, tip, foot - side);
                }
            }
            foreach (var (x, z, wide, high) in new[] { (-24f, -22f, 2.4f, 17f), (12f, -31f, 2.8f, 21f), (27f, -20f, 2.0f, 12f), (-15f, -44f, 3.4f, 28f), (33f, -46f, 4.2f, 34f), (-42f, -40f, 4.6f, 38f), (17f, -9f, 1.0f, 4.6f), (-13f, -8f, 0.9f, 3.6f), (3f, -58f, 4f, 30f), (-31f, 4f, 1.6f, 9f), (30f, 12f, 1.8f, 11f), (-9f, 24f, 1.3f, 7f), (14f, 27f, 1.6f, 9f) })
                Cluster(pen, new Vector3(x, Meadow(x, z) - 0.6f, z), wide, high);
            // Black peaks along the edge of it
            for (int i = 0; i < 64; i++)
            {
                float a = i * 0.0982f + pen.Next(-0.05f, 0.05f), far = pen.Next(88f, 126f), tall = pen.Next(8f, 24f) * (1f + 0.7f * Mathf.Sin(i * 0.9f)) + 5f;
                var foot = new Vector3(Mathf.Cos(a) * far, -5f, Mathf.Sin(a) * far);
                Worn(pen, glass, 0.35f).Tube(foot, foot + new Vector3(pen.Next(-0.18f, 0.18f) * tall, tall, pen.Next(-0.18f, 0.18f) * tall), tall * pen.Next(0.26f, 0.44f), 0.02f, 5);
            }
            var had = pen.Frame;
            pen.Within(HomeAt, 0f);
            House(pen, late);
            pen.Frame = had;
            // Tamez II, low in the sky, with its rings
            var at = new Vector3(66f, 52f, -140f);
            float dim = late ? 0.5f : 1f;
            int[] bands = { 0x4A3A8A, 0x6A5AB0, 0x8A7AD0, 0x6A5AB0, 0xB0A0F0, 0x8A7AD0, 0xB0A0F0, 0x6A5AB0, 0x8A7AD0, 0x4A3A8A };
            pen.Within(at, new Vector3(0.93f, 0.34f, 0.12f).normalized, Vector3.Cross(new Vector3(0.12f, 0.05f, -0.99f).normalized, new Vector3(0.93f, 0.34f, 0.12f).normalized).normalized, new Vector3(0.12f, 0.05f, -0.99f).normalized);
            for (int i = 0; i < bands.Length; i++) pen.Paint(Pen.Shade(Color.Lerp(Items.Hex(bands[i]), Items.Hex(0xC8CCF4), late ? 0f : 0.35f), dim)).Dome(Vector3.zero, Vector3.one * 24f, -1f + i * 0.2f, -0.8f + i * 0.2f, 40, 3);
            pen.Frame = had;
            // A ring has only the one side, so that is the one that looks down here
            var up = new Vector3(0.30f, -0.88f, 0.24f).normalized;
            var along = Vector3.Cross(up, Vector3.forward).normalized;
            pen.Within(at, along, up, Vector3.Cross(along, up));
            foreach (var (from, to, c) in new[] { (30f, 36f, 0x9488C8), (36.8f, 44f, 0xC4BCEC), (45.4f, 48f, 0x7E74B4) }) pen.Paint(Pen.Shade(Items.Hex(c), dim)).Ring(Vector3.zero, from, to, 0.12f, 72);
            pen.Frame = had;
        }
    }
}
