using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Before the siege of Ulmira I, on the user's plot: Draven on his knees before his prince in 1792, and in the same place on the same knee three hundred and thirty-five years
    /// later; Darius Ancin before the House of Commons; and Arixal Chompjak, whom everybody thought dead, with his three sons. "needle" is the hall of Draven, at the top of the
    /// needle of Ulmira, where he keeps the sword of the Usurper as others keep an altar. The words are in Tools/Films/ulmira.py.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Needle = "needle";

        static readonly Mood Devout = new Mood
        {
            sky = new Color(0.150f, 0.062f, 0.058f), middle = new Color(0.105f, 0.046f, 0.046f), ground = new Color(0.056f, 0.022f, 0.022f),
            key = new Color(1f, 0.74f, 0.62f), rim = new Color(1f, 0.20f, 0.12f), other = new Color(1f, 0.34f, 0.14f), power = 0.95f, rims = 66f, high = 40f
        };

        /// <summary>Ribs of black metal that close overhead, slits of red light between them, and at -z the sword, upright in a block of stone.</summary>
        static void DrawNeedle(Pen pen)
        {
            Color metal = Items.Hex(0x1A1518), plate = Items.Hex(0x2A2226), bone = Items.Hex(0x3A3032), red = new Color(1f, 0.16f, 0.08f);
            const float Half_ = 7.2f;
            for (int x = -5; x < 5; x++)
                for (int z = -12; z < 9; z++)
                    Worn(pen, plate, 0.16f).Box(x * 1.5f + 0.75f, -0.06f, z * 1.5f + 0.75f, 1.46f, 0.12f, 1.46f);
            pen.Shine(Pen.Shade(red, 0.5f)).Box(0f, -0.13f, -2f, 15.4f, 0.02f, 32f);
            for (int s = -1; s <= 1; s += 2)
            {
                pen.Shine(Pen.Shade(red, 0.9f)).Box(s * 1.9f, 0.006f, -2f, 0.05f, 0.012f, 27f);
                for (int i = 0; i < 9; i++)
                {
                    float z = -17f + i * 3.6f;
                    // One rib, in six pieces, from the floor to where it meets the other
                    var last = new Vector3(s * Half_, 0f, z);
                    for (int k = 1; k <= 6; k++)
                    {
                        float u = k / 6f * Mathf.PI * 0.5f;
                        var next = new Vector3(s * Half_ * Mathf.Cos(u), 9.6f * Mathf.Sin(u), z);
                        Worn(pen, metal).Tube(last, next, 0.44f - 0.035f * k, 0.41f - 0.035f * k, 6);
                        last = next;
                    }
                    pen.Crystal(new Vector3(s * (Half_ - 0.3f), 0f, z), new Vector3(-s * 0.35f, 1f, 0f), 0.30f, 2.2f);
                    if (i == 8) continue;
                    // The wall behind them, and a slit in it
                    Worn(pen, metal, 0.08f).Box(s * (Half_ + 0.2f), 3.4f, z + 1.8f, 0.3f, 6.8f, 3.4f);
                    pen.Shine(Pen.Shade(red, 1.1f)).Box(s * (Half_ + 0.03f), 3.1f, z + 1.8f, 0.06f, 4.2f, 0.16f);
                    Worn(pen, metal, 0.08f).On(new Vector3(s * 4.6f, 8.0f, z + 1.8f), new Vector3(0.7f, -s * 0.72f, 0f), new Vector3(s * 0.72f, 0.7f, 0f), Vector3.forward).Box(0f, 0f, 0f, 6.4f, 0.2f, 3.5f).At(Vector3.zero);
                }
            }
            // Where he prays
            for (int i = 0; i < 3; i++) Worn(pen, bone, 0.06f).Box(0f, 0.08f + i * 0.16f, -13.6f - i * 0.2f, 6.4f - i * 1.1f, 0.16f, 3.6f - i * 0.7f);
            Worn(pen, metal).Box(0f, 0.86f, -14.0f, 1.3f, 0.8f, 0.9f, 0.82f);
            pen.Paint(Items.Hex(0x0E0B10)).Box(0f, 2.05f, -14.0f, 0.16f, 1.75f, 0.035f, 1.0f).Box(0f, 2.98f, -14.0f, 0.62f, 0.09f, 0.10f).Box(0f, 3.20f, -14.0f, 0.06f, 0.36f, 0.06f);
            pen.Shine(Pen.Shade(red, 1.2f)).Box(0f, 2.05f, -13.975f, 0.03f, 1.6f, 0.02f).Box(0f, 3.40f, -14.0f, 0.10f, 0.10f, 0.10f);
            Worn(pen, metal, 0.05f).Box(0f, 4.8f, -17.4f, 15f, 9.6f, 0.4f);
            for (int i = -2; i <= 2; i++) pen.Shine(Pen.Shade(red, 0.8f - 0.16f * Mathf.Abs(i))).Box(i * 1.5f, 5.0f - Mathf.Abs(i) * 0.5f, -17.16f, 0.14f, 6.4f - Mathf.Abs(i) * 1.1f, 0.05f);
        }

        static void Prays_there(Transform root)
        {
            Flicker.Begin(root, new Vector3(0f, 2.4f, -12.8f), new Color(1f, 0.20f, 0.10f), 9f, 15f, 0.08f);
            foreach (float s in new[] { -1f, 1f }) { Flicker.Begin(root, new Vector3(s * 5.6f, 2.6f, -8f), new Color(1f, 0.24f, 0.12f), 9f, 9f, 0.05f); Flicker.Begin(root, new Vector3(s * 5.6f, 2.6f, 2f), new Color(1f, 0.24f, 0.12f), 9f, 7f, 0.05f); }
            bool few = PhoneGraphics.Sparing;
            Motes.Begin(root, new Color(1f, 0.30f, 0.12f), few ? 50 : 160, "Embers").Drift(few ? 50 : 160, new Bounds(new Vector3(0f, 3.5f, -6f), new Vector3(13f, 7f, 22f)));
        }
    }

    public partial class NightmareDirector
    {
        /// <summary>On the way to Ulmira I, from where nobody turns back.</summary>
        public const string Ulmira = "Ulmira";
    }
}
