using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The escape pod of the Nostra, after the browser game's: a blunt white teardrop with panel seams, a dark band of glass across the nose, a
    /// ring of four thrusters, a hatch, and a light on its spine. Drawn in metres with its nose at +z and its lowest point at y 0.
    /// </summary>
    public static class EscapePod
    {
        /// <summary>Half as wide as it is, and as long.</summary>
        public const float Wide = 1.72f, Long = 6f;
        public static readonly Color White = Items.Hex(0xEDF0F4), Flame = new Color(0.62f, 0.85f, 1f);
        /// <summary>Where the thrusters are.</summary>
        public static Vector3 Thruster(int i) { float a = (i + 0.5f) * Mathf.PI * 0.5f; return new Vector3(Mathf.Cos(a) * 0.62f, Wide + Mathf.Sin(a) * 0.62f, -Long * 0.5f - 0.34f); }

        /// <summary>How wide it is that far from the stern, 0 to 1.</summary>
        static float Round(float u) => Wide * (u < 0.46f ? Mathf.Lerp(0.66f, 1f, Mathf.Sin(u / 0.46f * Mathf.PI * 0.5f)) : Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((u - 0.46f) / 0.54f, 2.3f))));

        /// <summary>What the air has done to the paint: long streaks of soot from the nose back, and a black belly.</summary>
        static Color Scorched(Color white, float u, float a)
        {
            float streak = Mathf.PerlinNoise(a * 3.2f + 20f, u * 1.6f + 4f), spots = Mathf.PerlinNoise(a * 9f + 60f, u * 7f + 9f);
            float soot = Mathf.Clamp01(0.10f + 1.5f * (streak - 0.42f) + 0.5f * (spots - 0.5f) + 0.75f * Mathf.Clamp01(-Mathf.Sin(a) + 0.15f) + 0.45f * Mathf.Clamp01((u - 0.80f) / 0.2f));
            return Color.Lerp(white, Items.Hex(0x1B1715), soot * 0.92f);
        }

        /// <param name="burnt">It has come down through somebody's sky.</param>
        public static void Draw(Pen pen, bool burnt = false)
        {
            Color white = burnt ? Items.Hex(0xD2D0CE) : White, panel = burnt ? Items.Hex(0x7E776F) : Items.Hex(0xD3D8DF), dark = Items.Hex(0x1C2026), glass = Items.Hex(0x0C141C);
            int Rows = burnt ? 52 : 26, Sides = burnt ? 60 : 30;
            Vector3 On(float u, float a, float out_ = 0f) { float r = Round(u) + out_; return new Vector3(Mathf.Cos(a) * r, Wide + Mathf.Sin(a) * r, (u - 0.5f) * Long); }
            for (int i = 0; i < Rows; i++)
            {
                float u0 = i / (float)Rows, u1 = (i + 1) / (float)Rows, um = (u0 + u1) * 0.5f;
                for (int k = 0; k < Sides; k++)
                {
                    float a0 = k * Mathf.PI * 2f / Sides, a1 = (k + 1) * Mathf.PI * 2f / Sides, am = (a0 + a1) * 0.5f;
                    // The window goes round the front of the nose, above the middle
                    bool pane = um > 0.72f && um < 0.87f && Mathf.Sin(am) > 0.02f;
                    bool seam = !pane && (!burnt && i is 7 or 15 || burnt && i is 15 or 31 || um > 0.695f && um < 0.90f && Mathf.Sin(am) > -0.14f);
                    if (pane) pen.Paint(glass); else pen.Paint(seam ? panel : burnt ? Scorched(white, um, am) : white);
                    if (u1 >= 1f) pen.Triangle(On(u0, a0), On(1f, 0f), On(u0, a1)); else pen.Quad(On(u0, a0), On(u1, a0), On(u1, a1), On(u0, a1));
                }
            }
            // A glimmer behind the glass
            if (!burnt) for (int k = 2; k < 13; k++) { float a = k * Mathf.PI / 15f; pen.Shine(new Color(0.16f, 0.42f, 0.56f)).Box(On(0.795f, a, 0.01f), new Vector3(0.10f, 0.03f, 0.10f)); }
            // The stern, and what pushes it
            float s = -Long * 0.5f;
            pen.Paint(dark).Tube(new Vector3(0f, Wide, s + 0.05f), new Vector3(0f, Wide, s - 0.18f), Round(0f) * 0.98f, Round(0f) * 0.84f, 28);
            for (int i = 0; i < 4; i++)
            {
                var t = Thruster(i);
                pen.Paint(dark).Tube(new Vector3(t.x, t.y, s - 0.12f), t + new Vector3(0f, 0f, -0.10f), 0.16f, 0.25f, 14, false);
                if (!burnt) pen.Shine(Flame).Tube(t + new Vector3(0f, 0f, 0.05f), t + new Vector3(0f, 0f, 0.02f), 0.17f, 0.17f, 14);
            }
            // The hatch on its right, the spine, and the light on it
            float side = Round(0.44f);
            if (burnt) pen.Paint(Items.Hex(0x0A0908)).Box(side - 0.02f, Wide - 0.05f, -0.35f, 0.08f, 1.5f, 1.05f);
            else pen.Paint(panel).Box(side + 0.01f, Wide - 0.05f, -0.35f, 0.07f, 1.5f, 1.05f, 0.96f).Paint(dark).Box(side + 0.05f, Wide - 0.05f, 0.02f, 0.04f, 0.26f, 0.07f);
            pen.Paint(dark).Box(0f, Wide * 2f + 0.01f, -0.3f, 0.52f, 0.09f, 1.2f, 0.9f);
            pen.Shine(burnt ? new Color(1f, 0.20f, 0.10f) : Color.white).Box(0f, Wide * 2f + 0.09f, -0.3f, 0.12f, 0.08f, 0.12f);
        }

        /// <summary>Three short legs, which hold it as high above the ground as any other ship.</summary>
        public static void Legs(Transform under, float stand)
        {
            var pen = new Pen();
            foreach (var p in new[] { new Vector3(0f, 0.32f, 1.5f), new Vector3(-0.95f, 0.42f, -1.3f), new Vector3(0.95f, 0.42f, -1.3f) })
            {
                var foot = new Vector3(p.x * 1.6f, -stand, p.z * 1.25f);
                pen.Paint(Items.Hex(0x2E333B)).Tube(p, Vector3.Lerp(p, foot, 0.6f), 0.11f, 0.11f, 8).Paint(Items.Hex(0x8E959E)).Tube(Vector3.Lerp(p, foot, 0.5f), foot + new Vector3(0f, 0.12f, 0f), 0.07f, 0.07f, 8);
                pen.Paint(Items.Hex(0x3A4049)).Tube(foot + new Vector3(0f, 0.13f, 0f), foot, 0.28f, 0.36f, 12);
            }
            var o = new GameObject("Legs").transform;
            o.SetParent(under, false);
            Shown.Under(o, pen, "Legs", false);
        }
    }
}
