using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What Terra Imperia flies, and flies under: the Cygnus Terra Imperius and its banner. The film of her landing on Mars shows them (NightmareSol.cs),
    /// and she hangs over Mercury, is boarded and is flown with the same drawing (ShipModel.cs, SpaceCygnus.cs).
    /// </summary>
    public static partial class NightmareSets
    {
        /// <summary>The middle of the ship's hull, and of the ring that burns in her side.</summary>
        public static readonly Vector3 CygnusAt = new Vector3(10f, 40f, -56f), CygnusHeart = CygnusAt + new Vector3(-48f, 2f, 22.6f);
        /// <summary>Where her three engines burn, and in what.</summary>
        public static readonly (Vector3 at, bool cold)[] Engines = { (CygnusAt + new Vector3(116f, 8f, 14f), false), (CygnusAt + new Vector3(116f, 8f, -14f), false), (CygnusAt + new Vector3(116f, -6f, 0f), true) };
        public static readonly Color CygnusFire = new Color(1f, 0.48f, 0.16f), CygnusTeal = new Color(0.16f, 1f, 0.85f), CygnusCold = new Color(0.35f, 0.86f, 1f);

        /// <summary>Black and crimson, with a hem of two points, hanging down from its bar.</summary>
        public static void DrawImperial(Pen pen)
        {
            Color cloth = Items.Hex(0x86101A), black = Items.Hex(0x120305), light = new Color(1f, 0.20f, 0.18f);
            const int Folds = 8;
            const float Half = 1.72f, Long = 7.2f;
            float Out(float x, float down) => 0.16f * down * Mathf.Sin(x * 2.6f + 0.6f);
            Vector3 P(float x, float down) => new Vector3(x, -down * (Long - 0.8f + 0.8f * Mathf.Abs(x) / Half), Out(x, down));
            for (int i = 0; i < Folds; i++)
                for (int k = 0; k < 5; k++)
                {
                    float x0 = -Half + 2f * Half * i / Folds, x1 = -Half + 2f * Half * (i + 1) / Folds, u0 = k / 5f, u1 = (k + 1) / 5f;
                    Vector3 a = P(x0, u1), b = P(x0, u0), c = P(x1, u0), d = P(x1, u1);
                    Worn(pen, i == 0 || i == Folds - 1 ? black : cloth, 0.10f).Quad(a, b, c, d).Quad(d, c, b, a);
                }
            // A black diamond with an eye in it
            void Diamond(float r, float ahead)
            {
                Vector3 m = new Vector3(0f, -3.1f, ahead);
                pen.Quad(m + new Vector3(r * 0.62f, 0f, 0f), m + new Vector3(0f, r, 0f), m + new Vector3(-r * 0.62f, 0f, 0f), m + new Vector3(0f, -r, 0f));
            }
            pen.Paint(black); Diamond(1.75f, 0.20f);
            pen.Paint(cloth); Diamond(1.35f, 0.22f);
            pen.Paint(black); Diamond(1.10f, 0.24f);
            pen.Shine(light); Diamond(0.42f, 0.26f);
        }

        /// <summary>
        /// The Cygnus Terra Imperius, around the middle of her hull, with her prow at -x: a long hull of gunmetal, a crescent of armour around the
        /// prow, a ring of fire in her side, a tower with a red light on it, three engines, and the four legs she stands on.
        /// </summary>
        /// <param name="flies">Out in space: without her legs, and with a port side as well. In the film nobody sees that one.</param>
        public static void DrawCygnus(Pen pen, bool flies = false)
        {
            Color hull = Items.Hex(0x565C66), dark = Items.Hex(0x1C1F25), pale = Items.Hex(0x747B86), name = new Color(0.86f, 0.13f, 0.15f);
            const float Front = 21f;
            // The hull in layers
            pen.Paint(hull).Box(10f, 0f, 0f, 170f, 24f, 42f, 0.94f).Box(25f, 16f, 0f, 130f, 9f, 32f, 0.9f);
            pen.Paint(dark).Box(0f, -15f, 0f, 150f, 8f, 26f).Box(30f, 4f, 0f, 90f, 6f, 47f);
            // Plates on the side they see, and under her
            for (int i = 0; i < 26; i++)
                for (int k = 0; k < 4; k++)
                {
                    float x = -72f + i * 6.4f, y = -9f + k * 5.7f;
                    if (new Vector2(x + 48f, y - 2f).magnitude < 24f || k == 2 && x > -15f && x < 76f) continue;
                    Worn(pen, (i * 5 + k * 3) % 7 == 0 ? pale : hull, 0.16f).Box(x + pen.Next(-0.5f, 0.5f), y, Front - 0.15f + pen.Next(0f, 0.5f), pen.Next(4.6f, 6.1f), pen.Next(4.2f, 5.4f), 0.8f, 0.96f);
                }
            for (int i = 0; i < 22; i++) for (int k = -2; k <= 2; k++) Worn(pen, dark, 0.3f).Box(-68f + i * 6.7f, -19.2f - pen.Next(0f, 0.6f), k * 5f, pen.Next(4f, 6.3f), 0.9f, 4.5f, 0.94f);
            // What nobody but her crew has a name for
            for (int i = 0; i < 210; i++)
            {
                float x = pen.Next(-66f, 88f), wide = pen.Next(1f, 6f);
                bool top = pen.Next() < 0.4f;
                if (!top && Mathf.Abs(x + 48f) < 25f) continue;
                Worn(pen, dark, 0.35f).Box(x, top ? 21f + pen.Next(0f, 1.6f) : pen.Next(-12f, 11f), top ? pen.Next(-13f, 13f) : Front + 0.4f, wide, pen.Next(0.6f, 2.8f), top ? wide * 0.6f : 0.9f);
            }
            // Her windows, deck by deck
            for (int i = 0; i < 210; i++)
            {
                float x = pen.Next(-14f, 90f), y = -10f + Mathf.Floor(pen.Next(0f, 6.99f)) * 3.1f;
                if (y > 3f && y < 13f && x < 77f) continue;
                pen.Shine(i % 5 == 0 ? new Color(0.35f, 1f, 0.88f) : new Color(1f, 0.68f, 0.36f)).Box(x, y, Front + 0.75f, 1.3f, 0.42f, 0.2f);
            }
            // The tower
            pen.Paint(hull).Box(52f, 26f, 0f, 40f, 14f, 22f, 0.86f).Box(56f, 37f, 0f, 24f, 10f, 16f, 0.84f);
            pen.Paint(dark).Box(58f, 44.5f, 0f, 13f, 6f, 10f, 0.8f);
            for (int k = 0; k < 9; k++) pen.Shine(new Color(1f, 0.68f, 0.36f)).Box(47.5f + k * 2.1f, 38f, 7.5f, 1.4f, 0.7f, 0.4f);
            foreach (var (x, tall) in new[] { (54f, 14f), (58f, 21f), (62f, 11f) }) pen.Paint(dark).Tube(new Vector3(x, 46f, 0f), new Vector3(x, 46f + tall, 0f), 0.45f, 0.15f, 6);
            pen.Shine(new Color(1f, 0.12f, 0.10f)).Box(58f, 67.4f, 0f, 1.5f, 1.5f, 1.5f);
            // The crescent, open towards her stern, and the spear between its horns
            Crescent(pen, hull, new Vector3(-62f, 5f, 0f), 27f, 7.5f, 40f);
            Crescent(pen, dark, new Vector3(-62f, 5f, 0f), 31.5f, 2.6f, 46f);
            pen.Paint(pale).Tube(new Vector3(-72f, 0f, 0f), new Vector3(-138f, -1f, 0f), 9f, 0.2f, 6);
            foreach (int s in new[] { -1, 1 }) pen.Paint(dark).Box(-72f, -2f, s * 14f, 40f, 2f, 9f, 0.7f);
            // The ring at her heart: orange fire, and something cold inside it
            Vector3 heart = new Vector3(-48f, 2f, Front);
            pen.Within(heart, Vector3.right, Vector3.forward, Vector3.down);
            pen.Paint(dark).Ring(new Vector3(0f, 0.2f, 0f), 0f, 11f, 1.6f, 40).Paint(hull).Ring(new Vector3(0f, 0.3f, 0f), 20.5f, 24f, 3.4f, 60);
            pen.Shine(CygnusFire).Ring(new Vector3(0f, 0.8f, 0f), 17.4f, 20.0f, 1.9f, 60);
            pen.Shine(CygnusTeal).Ring(new Vector3(0f, 0.9f, 0f), 11.4f, 12.8f, 1.5f, 48);
            for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6f; Vector3 out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); Worn(pen, hull, 0.2f).Tube(out_ * 12.8f + new Vector3(0f, 0.7f, 0f), out_ * 17.6f + new Vector3(0f, 0.7f, 0f), 0.8f, 1.1f, 6); }
            pen.At(Vector3.zero);
            // Engines
            foreach (var (at, cold) in Engines)
            {
                var m = at - CygnusAt;
                pen.Paint(hull).Tube(new Vector3(88f, m.y, m.z), new Vector3(114f, m.y, m.z), 7.6f, 9f, 24);
                for (int k = 0; k < 4; k++) pen.Paint(dark).Tube(new Vector3(92f + k * 5.4f, m.y, m.z), new Vector3(93.6f + k * 5.4f, m.y, m.z), 8.9f + k * 0.2f, 8.9f + k * 0.2f, 24);
                pen.Shine(cold ? CygnusCold : CygnusFire).Tube(new Vector3(114f, m.y, m.z), new Vector3(115f, m.y, m.z), 7f, 6.2f, 24);
            }
            // Four legs, and what they stand on
            if (!flies)
            foreach (float x in new[] { -34f, 70f })
                foreach (int s in new[] { -1, 1 })
                {
                    pen.Paint(dark).Tube(new Vector3(x, -14f, s * 13f), new Vector3(x + 3f, -39.4f, s * 17f), 2.3f, 1.6f, 10).Tube(new Vector3(x + 12f, -17f, s * 10f), new Vector3(x + 2.4f, -31f, s * 15.8f), 0.9f, 0.9f, 8);
                    pen.Tube(new Vector3(x + 3f, -40.2f, s * 17f), new Vector3(x + 3f, -38.8f, s * 17f), 5.4f, 4.4f, 14);
                }
            // Who she is, for whoever stands in front of her
            pen.Within(new Vector3(30f, 4f, 23.7f), 180f);
            pen.Shine(name).Write("CYGNUS TERRA IMPERIUS", Vector3.zero, 4.2f);
            pen.At(Vector3.zero);
            if (flies) Port(pen, hull, dark, pale, name);
        }

        /// <summary>Her other side: plates, windows and her name once more.</summary>
        static void Port(Pen pen, Color hull, Color dark, Color pale, Color name)
        {
            const float Side = -21f;
            for (int i = 0; i < 26; i++)
                for (int k = 0; k < 4; k++)
                {
                    if (k == 2 && i > 8 && i < 24) continue;
                    Worn(pen, (i * 3 + k * 5) % 7 == 0 ? pale : hull, 0.16f).Box(-72f + i * 6.4f + pen.Next(-0.5f, 0.5f), -9f + k * 5.7f, Side + 0.15f - pen.Next(0f, 0.5f), pen.Next(4.6f, 6.1f), pen.Next(4.2f, 5.4f), 0.8f, 0.96f);
                }
            for (int i = 0; i < 90; i++) Worn(pen, dark, 0.35f).Box(pen.Next(-66f, 88f), pen.Next(-12f, 3f), Side - 0.4f, pen.Next(1f, 6f), pen.Next(0.6f, 2.8f), 0.9f);
            for (int i = 0; i < 150; i++)
            {
                float x = pen.Next(-60f, 90f), y = -10f + Mathf.Floor(pen.Next(0f, 6.99f)) * 3.1f;
                if (y > 3f && y < 13f && x < 77f && x > -18f) continue;
                pen.Shine(i % 5 == 0 ? new Color(0.35f, 1f, 0.88f) : new Color(1f, 0.68f, 0.36f)).Box(x, y, Side - 0.75f, 1.3f, 0.42f, 0.2f);
            }
            for (int k = 0; k < 9; k++) pen.Shine(new Color(1f, 0.68f, 0.36f)).Box(47.5f + k * 2.1f, 38f, -7.5f, 1.4f, 0.7f, 0.4f);
            pen.Within(new Vector3(30f, 4f, -23.7f), 0f);
            pen.Shine(name).Write("CYGNUS TERRA IMPERIUS", Vector3.zero, 4.2f);
            pen.At(Vector3.zero);
        }

        /// <summary>An arc of armour around z, thin at both horns: how far out, how thick, and how deep in the middle.</summary>
        static void Crescent(Pen pen, Color of, Vector3 middle, float out_, float thick, float deep)
        {
            const int Pieces = 22;
            Vector3[] At(int i)
            {
                float u = i / (float)Pieces, a = Mathf.Lerp(72f, 288f, u) * Mathf.Deg2Rad, full = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(u * Mathf.PI)), 0.6f), t = thick * (0.08f + 0.46f * full), d = deep * (0.05f + 0.45f * full);
                var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                return new[] { middle + way * (out_ - t) - Vector3.forward * d, middle + way * (out_ - t) + Vector3.forward * d, middle + way * (out_ + t) + Vector3.forward * d * 0.8f, middle + way * (out_ + t) - Vector3.forward * d * 0.8f };
            }
            for (int i = 0; i < Pieces; i++)
            {
                Vector3[] a = At(i), b = At(i + 1);
                Worn(pen, of, 0.10f);
                for (int k = 0; k < 4; k++) { int n = (k + 1) % 4; pen.Quad(a[k], b[k], b[n], a[n]); }
                if (i == 0) pen.Quad(a[0], a[1], a[2], a[3]);
                if (i == Pieces - 1) pen.Quad(b[3], b[2], b[1], b[0]);
            }
        }
    }
}
