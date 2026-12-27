using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Khazglar's place on the northern shelf of Olympus Mons: the hut he built into the red rock, what stands around it, and behind it the
    /// door that leads down into the mountain. North is +z and the hut looks that way.
    /// </summary>
    public static class Hermitage
    {
        static readonly Color Stone = Items.Hex(0x9A5638), Dark = Items.Hex(0x5E3222), Brass = Items.Hex(0xB07A38), Iron = Items.Hex(0x4A4746), Wood = Items.Hex(0x5A3C28), Cloth = Items.Hex(0x7E2A2E), Ember = new Color(1f, 0.46f, 0.14f), Leaf = Items.Hex(0x4E8A4A);

        /// <summary>What nobody can walk through: where, and how wide.</summary>
        public static readonly (Vector2 at, float wide)[] Solids =
        {
            (new Vector2(0f, Olympus.Hut), 4.5f), (new Vector2(10f, -8f), 1.0f), (new Vector2(-15f, 3f), 2.6f), (new Vector2(6.4f, -2f), 1.0f), (new Vector2(14f, 9f), 0.9f), (new Vector2(-8.6f, -13f), 1.5f), (new Vector2(-10.5f, -9f), 1.5f),
            (new Vector2(-4.4f, Olympus.Door - 0.6f), 2.5f), (new Vector2(4.4f, Olympus.Door - 0.6f), 2.5f), (new Vector2(0f, Olympus.Door - 2.6f), 2.6f), (new Vector2(-8.6f, Olympus.Door - 1f), 3.4f), (new Vector2(8.6f, Olympus.Door - 1f), 3.4f)
        };

        /// <param name="radius">Of the world: the shelf is level, but the world is round.</param>
        public static Transform Build(Transform parent, float radius)
        {
            var root = new GameObject("Hermitage").transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(41);
            void Stand(float x, float z, float turn) => pen.At(new Vector3(x, -(x * x + z * z) / (2f * radius), z), turn);

            Hut(pen, Stand);
            Portal(pen, Stand);

            // The telescope, turned to where the voice comes from
            Stand(10f, -8f, 150f);
            for (int i = 0; i < 3; i++) { float a = i * 2.094f; pen.Paint(Wood).Tube(new Vector3(Mathf.Sin(a) * 0.8f, 0f, Mathf.Cos(a) * 0.8f), new Vector3(0f, 1.45f, 0f), 0.045f, 0.04f, 6); }
            var had = pen.Frame;
            pen.Within(new Vector3(0f, 1.62f, 0f), Vector3.right, Quaternion.Euler(-42f, 0f, 0f) * Vector3.up, Quaternion.Euler(-42f, 0f, 0f) * Vector3.forward);
            pen.Paint(Brass).Tube(new Vector3(0f, 0f, -0.75f), new Vector3(0f, 0f, 0.55f), 0.10f, 0.12f, 14).Tube(new Vector3(0f, 0f, 0.55f), new Vector3(0f, 0f, 1.35f), 0.15f, 0.16f, 14).Tube(new Vector3(0f, 0f, -1.0f), new Vector3(0f, 0f, -0.75f), 0.05f, 0.06f, 10);
            pen.Paint(Pen.Shade(Brass, 1.3f)).Ring(new Vector3(0f, 0f, 0f), 0.10f, 0.16f, 0.08f, 14).Paint(Items.Hex(0x223040)).Tube(new Vector3(0f, 0f, 1.35f), new Vector3(0f, 0f, 1.36f), 0.145f, 0.145f, 14);
            pen.Frame = had;

            // A probe from the old Earth that came down here before there was anybody to ask him
            Stand(-15f, 3f, 24f);
            pen.Paint(Items.Hex(0xC8BFB0)).Box(0f, 0.75f, 0f, 1.9f, 0.7f, 1.3f, 0.9f).Paint(Items.Hex(0x8A6A34)).Box(0f, 0.36f, 0f, 1.7f, 0.12f, 1.1f);
            foreach (float s in new[] { -1f, 1f }) for (int i = -1; i <= 1; i++) pen.Paint(Iron).Tube(new Vector3(s * 1.15f, 0.27f, i * 0.75f), new Vector3(s * 1.38f, 0.27f, i * 0.75f), 0.27f, 0.27f, 12);
            had = pen.Frame;
            pen.Within(new Vector3(1.5f, 1.25f, -0.2f), Quaternion.Euler(0f, 0f, -24f) * Vector3.right, Quaternion.Euler(0f, 0f, -24f) * Vector3.up, Vector3.forward).Paint(Items.Hex(0x1E2A4A)).Box(0f, 0f, 0f, 2.6f, 0.05f, 1.6f);
            for (int i = -2; i <= 2; i++) pen.Paint(Items.Hex(0x6E7C9C)).Box(i * 0.52f, 0.03f, 0f, 0.02f, 0.01f, 1.6f);
            pen.Frame = had;
            pen.Paint(Iron).Tube(new Vector3(-0.5f, 1.1f, 0.3f), new Vector3(-0.7f, 2.3f, 0.5f), 0.035f, 0.03f, 6).Paint(Items.Hex(0xB8B0A4)).Box(-0.7f, 2.4f, 0.5f, 0.34f, 0.22f, 0.24f);

            // The fire, still warm
            Stand(6.4f, -2f, 0f);
            for (int i = 0; i < 9; i++) { float a = i * 0.698f; pen.Paint(Pen.Shade(Dark, 0.9f)).Boulder(new Vector3(Mathf.Sin(a) * 0.8f, 0.10f, Mathf.Cos(a) * 0.8f), new Vector3(0.42f, 0.34f, 0.36f), 0.2f); }
            pen.Shine(Ember).Dome(new Vector3(0f, 0.04f, 0f), new Vector3(0.45f, 0.12f, 0.45f), 0f, 1f, 10, 3);
            for (int i = 0; i < 4; i++) { float a = i * 1.57f + 0.4f; pen.Paint(new Color(0.12f, 0.09f, 0.08f)).Tube(new Vector3(Mathf.Sin(a) * 0.5f, 0.08f, Mathf.Cos(a) * 0.5f), new Vector3(0f, 0.38f, 0f), 0.06f, 0.05f, 6); }
            Stand(8.3f, -1.2f, 60f);
            pen.Paint(Wood).Box(0f, 0.42f, 0f, 1.5f, 0.10f, 0.42f).Box(-0.55f, 0.2f, 0f, 0.12f, 0.4f, 0.36f).Box(0.55f, 0.2f, 0f, 0.12f, 0.4f, 0.36f);

            // His garden, which nobody believes until they see it
            foreach (var (x, z) in new[] { (-8.6f, -13f), (-10.5f, -9f) })
            {
                Stand(x, z, 12f);
                for (int i = 0; i < 10; i++) { float a = i * 0.628f; pen.Paint(Pen.Shade(Stone, pen.Next(0.8f, 1.1f))).Boulder(new Vector3(Mathf.Sin(a) * 1.35f, 0.12f, Mathf.Cos(a) * 1.35f), new Vector3(0.6f, 0.42f, 0.5f), 0.18f); }
                pen.Paint(Items.Hex(0x3A2018)).Tube(new Vector3(0f, 0f, 0f), new Vector3(0f, 0.16f, 0f), 1.3f, 1.25f, 14);
                for (int i = 0; i < 16; i++)
                {
                    float a = pen.Next(0f, 6.28f), r = pen.Next(0f, 1.05f), tall = pen.Next(0.25f, 0.85f);
                    var foot = new Vector3(Mathf.Sin(a) * r, 0.14f, Mathf.Cos(a) * r);
                    var top = foot + new Vector3(pen.Next(-0.18f, 0.18f), tall, pen.Next(-0.18f, 0.18f));
                    pen.Paint(Leaf).Tube(foot, top, 0.022f, 0.012f, 5);
                    for (int k = 0; k < 3; k++) pen.Crystal(Vector3.Lerp(foot, top, 0.35f + 0.25f * k), new Vector3(pen.Next(-1f, 1f), 0.5f, pen.Next(-1f, 1f)), 0.035f, 0.26f);
                    if (i % 2 == 0) pen.Shine(i % 4 == 0 ? new Color(0.30f, 0.86f, 0.90f) : new Color(1f, 0.62f, 0.30f)).Dome(top, Vector3.one * pen.Next(0.05f, 0.09f), -1f, 1f, 7, 4);
                }
            }

            // A cairn at the edge, where the climbers come up
            Stand(14f, 9f, 20f);
            float up = 0f;
            for (int i = 0; i < 7; i++) { float w = 1.25f - i * 0.15f; pen.Paint(Pen.Shade(Stone, pen.Next(0.7f, 1.1f))).Boulder(new Vector3(pen.Next(-0.06f, 0.06f), up + 0.16f, pen.Next(-0.06f, 0.06f)), new Vector3(w, 0.42f, w * 0.9f), 0.12f); up += 0.31f; }
            pen.Paint(Wood).Tube(new Vector3(0f, up, 0f), new Vector3(0.05f, up + 1.1f, 0f), 0.03f, 0.025f, 6).Paint(Cloth).Box(0.32f, up + 0.88f, 0f, 0.5f, 0.32f, 0.015f);

            // Loose stones beside the path to the door
            for (int i = 0; i < 26; i++)
            {
                float z = pen.Next(Olympus.Door + 3f, 12f), side = i % 2 == 0 ? 1f : -1f, x = side * pen.Next(z < Olympus.Hut + 6f ? 5.6f : 3f, 7f);
                if (z > Olympus.Hut - 6f && z < Olympus.Hut + 7f) x = side * pen.Next(16f, 24f);
                Stand(x, z, 0f);
                pen.Paint(Pen.Shade(Dark, pen.Next(0.8f, 1.3f))).Boulder(Vector3.zero, new Vector3(1f, 0.6f, 0.9f) * pen.Next(0.25f, 0.8f), 0.25f);
            }
            for (int i = 0; i < 5; i++)
                foreach (float s in new[] { -1f, 1f })
                {
                    // Lamps along the way to the door
                    float z = Mathf.Lerp(Olympus.Hut - 7.5f, Olympus.Door + 5f, i / 4f);
                    Stand(s * 2.6f, z, 0f);
                    pen.Paint(Dark).Box(0f, 0.32f, 0f, 0.26f, 0.64f, 0.26f, 0.8f).Shine(Ember).Box(0f, 0.72f, 0f, 0.14f, 0.16f, 0.14f).Paint(Iron).Box(0f, 0.83f, 0f, 0.26f, 0.05f, 0.26f, 0.6f);
                }
            pen.At(Vector3.zero);
            Shown.Under(root, pen, "Hermitage");
            return root;
        }

        static void Hut(Pen pen, System.Action<float, float, float> stand)
        {
            stand(0f, Olympus.Hut, 0f);
            const float R = 4.2f;
            // Courses of red stone, each a little further in than the one below
            for (int row = 0; row < 11; row++)
            {
                float a0 = row / 11f * 1.45f, y = Mathf.Sin(a0) * 3.7f, y1 = Mathf.Sin((row + 1) / 11f * 1.45f) * 3.7f, r = Mathf.Cos(a0) * R;
                int many = Mathf.Max(6, Mathf.RoundToInt(r * 6.283f / 0.95f));
                for (int i = 0; i < many; i++)
                {
                    float a = (i + 0.5f * (row % 2)) * Mathf.PI * 2f / many;
                    // The doorway looks north, and there is a window to the east
                    if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 0f)) * Mathf.Deg2Rad * r < 0.98f && y < 1.9f) continue;
                    if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 70f)) < 10f && row is 3 or 4) continue;
                    var had = pen.Frame;
                    pen.Within(new Vector3(Mathf.Sin(a) * r, (y + y1) * 0.5f, Mathf.Cos(a) * r), a * Mathf.Rad2Deg);
                    pen.Paint(Pen.Shade(Stone, pen.Next(0.78f, 1.12f))).Box(0f, 0f, -0.1f, 6.283f * r / many * 0.97f, (y1 - y) * 1.05f + 0.03f, 0.62f + pen.Next(-0.05f, 0.08f), 0.94f);
                    pen.Frame = had;
                }
            }
            pen.Paint(Pen.Shade(Dark, 0.55f)).Dome(new Vector3(0f, -0.1f, 0f), new Vector3(R - 0.42f, 3.45f, R - 0.42f), 0f, 1f, 20, 8);
            pen.Paint(Pen.Shade(Stone, 0.9f)).Dome(new Vector3(0f, 3.5f, 0f), new Vector3(1.0f, 0.42f, 1.0f), 0f, 1f, 12, 3);
            // The doorway, with a cloth in it and warm light behind
            foreach (float s in new[] { -1f, 1f }) pen.Paint(Pen.Shade(Stone, 0.72f)).Box(s * 0.98f, 1.0f, R - 0.12f, 0.42f, 2.0f, 0.75f);
            pen.Box(0f, 2.12f, R - 0.2f, 2.5f, 0.36f, 0.85f);
            pen.Shine(new Color(0.55f, 0.26f, 0.10f)).Box(0f, 1f, R - 0.42f, 1.5f, 1.9f, 0.03f);
            for (int i = 0; i < 6; i++) pen.Paint(Pen.Shade(Cloth, 0.8f + 0.25f * (i % 2))).Box(-0.62f + i * 0.21f, 1.02f, R - 0.12f + 0.05f * (i % 2), 0.20f, 1.86f, 0.05f);
            pen.Paint(Items.Hex(0xC89A4A)).Box(0f, 1.62f, R - 0.02f, 1.28f, 0.10f, 0.02f);
            float w = 70f * Mathf.Deg2Rad;
            pen.Shine(new Color(1f, 0.62f, 0.26f)).Dome(new Vector3(Mathf.Sin(w) * 3.7f, 1.62f, Mathf.Cos(w) * 3.7f), Vector3.one * 0.34f, -1f, 1f, 10, 6);
            // The chimney, and the chimes over the door
            pen.Paint(Pen.Shade(Dark, 1.1f)).Tube(new Vector3(-1.6f, 2.4f, -1.6f), new Vector3(-1.6f, 4.9f, -1.6f), 0.40f, 0.30f, 8).Paint(Iron).Tube(new Vector3(-1.6f, 4.9f, -1.6f), new Vector3(-1.6f, 5.05f, -1.6f), 0.38f, 0.38f, 8);
            for (int i = 0; i < 5; i++) pen.Paint(Brass).Tube(new Vector3(1.25f + i * 0.09f, 2.0f - 0.35f - 0.05f * i, R + 0.32f), new Vector3(1.25f + i * 0.09f, 2.0f, R + 0.32f), 0.016f, 0.016f, 6);
            pen.Paint(Wood).Tube(new Vector3(1.1f, 2.02f, R + 0.32f), new Vector3(1.8f, 2.02f, R + 0.32f), 0.03f, 0.03f, 6);
            // Half of it is dug in: the slope leans against its back
            for (int i = 0; i < 7; i++) { float a = (150f + i * 10f) * Mathf.Deg2Rad; pen.Paint(Pen.Shade(Dark, pen.Next(1.0f, 1.3f))).Boulder(new Vector3(Mathf.Sin(a) * 4.3f, 0.2f, Mathf.Cos(a) * 4.3f), new Vector3(1.8f, pen.Next(1.0f, 2.2f), 1.5f), 0.2f); }
        }

        static void Portal(Pen pen, System.Action<float, float, float> stand)
        {
            stand(0f, Olympus.Door, 0f);
            Color rock = Items.Hex(0x7A4028), dark = new Color(0.03f, 0.015f, 0.01f), glow = new Color(1f, 0.38f, 0.10f);
            // The face of the mountain
            foreach (var (x, y, z, w, h, d) in new[] { (-5.4f, 1.6f, -1.6f, 5.6f, 7.6f, 5f), (5.4f, 1.6f, -1.6f, 5.6f, 7.6f, 5f), (0f, 6.7f, -2.0f, 8.2f, 4.4f, 5f), (-9.4f, 0.8f, -1.8f, 6.4f, 5.4f, 5f), (9.4f, 0.8f, -1.8f, 6.4f, 5.4f, 5f), (-3.4f, 7.2f, -3.4f, 5f, 3.8f, 4f), (4.2f, 7.4f, -3.4f, 4.6f, 3.4f, 4f), (0f, 3f, -5.4f, 9f, 9f, 5f) })
                pen.Paint(Pen.Shade(rock, pen.Next(0.85f, 1.1f))).Boulder(new Vector3(x, y, z), new Vector3(w, h, d), 0.12f, 0.12f);
            // The arch he cut, stone by stone
            const float Half = 1.75f, Tall = 2.9f;
            pen.Paint(dark).Box(0f, 2.4f, -1.4f, Half * 2.3f, 5.2f, 0.2f);
            foreach (float s in new[] { -1f, 1f })
                for (int i = 0; i < 5; i++) pen.Paint(Pen.Shade(Stone, 0.86f + 0.12f * (i % 2))).Box(s * (Half + 0.36f), 0.3f + i * 0.58f, 0.35f, 0.78f, 0.57f, 1.7f - 0.06f * (i % 2));
            for (int i = 0; i < 9; i++)
            {
                float a = (i + 0.5f) / 9f * Mathf.PI, r = Half + 0.36f;
                var had = pen.Frame;
                pen.Within(new Vector3(Mathf.Cos(a) * r, Tall + Mathf.Sin(a) * r, 0.35f), new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0f), new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f), Vector3.forward).Paint(Pen.Shade(Stone, i == 4 ? 1.2f : 0.86f + 0.1f * (i % 2))).Box(0f, 0f, 0f, 0.74f, 0.76f, i == 4 ? 1.95f : 1.65f);
                pen.Frame = had;
            }
            // A hammer over the arch, and the glow from below
            pen.Shine(glow).Box(0f, Tall + Half + 0.36f, 1.36f, 0.62f, 0.22f, 0.04f).Box(0f, Tall + Half - 0.06f, 1.36f, 0.09f, 0.66f, 0.04f);
            for (int i = 0; i < 6; i++) pen.Paint(Pen.Shade(Stone, 0.8f - i * 0.1f)).Box(0f, 0.02f - i * 0.02f, 0.9f - i * 0.36f, Half * 2f, 0.10f, 0.36f);
            for (int i = 0; i < 9; i++)
            {
                // Brighter towards the bottom of the stairs
                float u = 1f - i / 9f;
                pen.Shine(new Color(0.46f * u * u + 0.015f, 0.15f * u * u, 0.035f * u * u)).Box(0f, 0.17f + i * 0.34f, -1.24f - i * 0.004f, Half * 1.95f, 0.36f, 0.02f);
            }
            foreach (float s in new[] { -1f, 1f }) pen.Paint(Iron).Tube(new Vector3(s * 2.9f, 0f, 1.7f), new Vector3(s * 2.9f, 1.5f, 1.7f), 0.07f, 0.06f, 8).Dome(new Vector3(s * 2.9f, 1.72f, 1.7f), new Vector3(0.36f, 0.28f, 0.36f), -1f, 0f, 10, 3).Shine(Ember).Dome(new Vector3(s * 2.9f, 1.68f, 1.7f), new Vector3(0.28f, 0.34f, 0.28f), 0f, 1f, 9, 4);
        }
    }
}
