using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The Ross Sea ferry terminal, with the pier of the browser game and a second berth further along the shore. z points away from the
    /// station, out to sea, and x points north. <see cref="Scene"/> turns such a spot into the scene. The other end of the crossing is in
    /// AdNostra.cs.
    /// </summary>
    public static class Harbours
    {
        /// <summary>The planks of the pier, above the shore.</summary>
        public const float Deck = 0.35f;
        /// <summary>The sea, below the shore.</summary>
        public const float Sea = -2.2f;
        /// <summary>The second berth: how far north, and from where to where it runs out.</summary>
        public const float Jetty = 120f, JettyEnd = 40f;

        /// <summary>From the frame of the terminal into the scene.</summary>
        public static Vector3 Scene(SightView v, float x, float y, float z) => v.Scene(new Vector3(-z, y, x));
        public static Vector3 Local(SightView v, Vector3 scene) { var q = v.Local(scene); return new Vector3(q.z, q.y, -q.x); }
        /// <summary>The heading in the scene of somebody who looks along this way in the frame of the terminal.</summary>
        public static float Heading(SightView v, float x, float z) => Mathf.Atan2(-z, x) * Mathf.Rad2Deg + v.turn;

        static readonly Color Plank = Mason.Hex(0x6E5A44), Post = Mason.Hex(0x3E3329), Red = Mason.Hex(0xB3202A), Rust = Mason.Hex(0x8A4B2C), Steel = Mason.Hex(0x4A525E), Snow = Mason.Hex(0xE4EDF6), Yellow = Mason.Hex(0xD9A020);
        static readonly Color[] Boxes = { Mason.Hex(0xB3202A), Mason.Hex(0x2F5F8F), Mason.Hex(0x9A8A3A), Mason.Hex(0x4E6B52) };

        /// <summary>Counts from this spot in the frame of the harbour. Heights are above its level, whatever the ground does there.</summary>
        static Mason Set(Mason m, float x, float z, float turn = 0f, float y = 0f) => m.Go(-z, x, turn - 90f, y - m.Ground(-z, x));

        static void Pier(Mason m, float x, float z0, float z1, float wide)
        {
            m.Block(x, -0.6f, (z0 + z1) * 0.5f, wide, 0.6f + Deck, z1 - z0);
            for (float z = z0; z < z1 - 0.1f; z += 0.5f) m.Paint(Pen.Shade(Plank, m.Luck(0.78f, 1.08f))).Trim(x, Deck - 0.10f, z + 0.25f, wide, 0.10f, 0.46f);
            m.Paint(Post);
            foreach (float s in new[] { -1f, 1f }) m.Trim(x + s * (wide * 0.5f - 0.35f), -0.45f, (z0 + z1) * 0.5f, 0.3f, 0.36f, z1 - z0);
            for (float z = z0 + 2f; z < z1; z += 6f)
                foreach (float s in new[] { -1f, 1f })
                {
                    m.Paint(Post).Column(x + s * (wide * 0.5f - 0.05f), -8f, z, 0.19f, 8.95f, 0.17f, 7);
                    m.Paint(Snow).Column(x + s * (wide * 0.5f - 0.05f), 0.95f, z, 0.19f, 0.07f, 0.12f, 7, false);
                }
        }

        static void Crate(Mason m, float x, float y, float z, float size, float turn)
        {
            Set(m, x, z, turn, y).Paint(Pen.Shade(Mason.Hex(0x8A6A45), m.Luck(0.8f, 1.1f))).Box(0f, 0f, 0f, size, size, size);
            m.Paint(Mason.Hex(0x4E3522));
            foreach (float s in new[] { -0.5f, 0.5f }) { m.Trim(s * size, 0f, 0f, 0.05f, size, size * 0.12f); m.Trim(0f, 0f, s * size, size * 0.12f, size, 0.05f); }
        }

        static void Container(Mason m, Color colour, float x, float y, float z, float turn)
        {
            Set(m, x, z, turn, y).Paint(colour).Box(0f, 0f, 0f, 2.4f, 2.6f, 6f);
            m.Paint(Pen.Shade(colour, 0.72f));
            for (float k = -2.7f; k <= 2.8f; k += 0.45f) foreach (float s in new[] { -1.21f, 1.21f }) m.Trim(s, 0.15f, k, 0.05f, 2.3f, 0.16f);
            foreach (float s in new[] { -0.6f, 0.6f }) m.Trim(s, 0.1f, 3.01f, 1.05f, 2.4f, 0.06f);
        }

        // ------------------------------------------------------------ the Ross Sea

        public static void Terminal(Mason m)
        {
            Set(m, 0f, 0f);
            Pier(m, 0f, 3f, 51f, 7f);
            Pier(m, Jetty, 3f, JettyEnd, 5f);

            // Bollards, so nobody drives on.
            foreach (float x in new[] { -2.5f, 0f, 2.5f }) m.Paint(Yellow).Column(x, 0f, 2.1f, 0.17f, 0.95f, 0.15f, 8);
            foreach (float x in new[] { -1.7f, 0f, 1.7f }) m.Paint(Yellow).Column(Jetty + x, 0f, 2.1f, 0.17f, 0.95f, 0.15f, 8);

            // The gate over the pier.
            m.Paint(Steel).Column(-3.9f, 0f, 1f, 0.16f, 4.9f).Column(3.9f, 0f, 1f, 0.16f, 4.9f);
            m.Sign(0f, 3.9f, 1f, 8.2f, 1.05f, "ROSS SEA FERRY", Mason.Hex(0x1C2733), Mason.Hex(0xFFE2B0), 0.60f, true);
            m.Sign(Jetty - 3.6f, 0.9f, 1.4f, 1.9f, 0.7f, "BERTH 2", Mason.Hex(0x1C2733), Mason.Hex(0xFFE2B0), 0.27f, true);
            m.Paint(Steel).Trim(Jetty - 3.6f, 0f, 1.45f, 0.1f, 0.95f, 0.1f);

            foreach (var (x, z) in new[] { (-3.1f, 13f), (3.1f, 21f), (-3.1f, 35f), (3.1f, 44f), (Jetty - 2.1f, 12f), (Jetty - 2.1f, 26f), (Jetty + 2.1f, 38f) }) Light(m, x, Deck, z);
            foreach (var (x, z) in new[] { (22f, 2.4f), (46f, 2.4f), (72f, 2.4f), (97f, 2.4f), (-7f, -14f), (12f, -20f) }) Light(m, x, 0f, z);

            // The waiting room, and what has been waiting there for years.
            Set(m, -14f, -13f).Keep(14f, 10f);
            var wall = Mason.Hex(0x3C5468);
            m.Paint(wall).Box(0f, 0f, 0f, 12f, 3.6f, 7.5f);
            m.Paint(Pen.Shade(wall, 0.7f)); for (float x = -5.75f; x < 6f; x += 0.55f) foreach (float s in new[] { -3.78f, 3.78f }) m.Trim(x, 0f, s, 0.10f, 3.6f, 0.06f);
            m.Paint(Red).Trim(0f, 3.35f, 0f, 12.4f, 0.28f, 7.9f);
            m.Paint(Snow).Trim(0f, 3.63f, 0f, 12.2f, 0.30f, 7.7f, 0.93f);
            m.Paint(Mason.Hex(0x24282F)).Trim(3.6f, 0f, 3.8f, 1.2f, 2.2f, 0.1f);
            m.Shine(Mason.Hex(0xFFC888)); foreach (float x in new[] { -4.4f, -2.2f, 0f }) m.Trim(x, 1.3f, 3.79f, 1.5f, 1.0f, 0.06f);
            foreach (float x in new[] { -3f, 0f, 3f }) m.Trim(x, 1.3f, -3.79f, 1.5f, 1.0f, 0.06f);
            m.Bench(-2.2f, 4.7f, 0f);
            m.Paint(Steel).Column(-6.8f, 0f, 2f, 0.07f, 8.5f, 0.04f, 6);
            m.Shine(Mason.Hex(0xFF4A36)); m.pen.Box(-6.8f, 8.6f, 2f, 0.2f, 0.2f, 0.2f);

            Crate(m, -8f, 0f, -4f, 1.1f, 12f); Crate(m, -9.2f, 0f, -4.4f, 1.1f, 40f); Crate(m, -8.5f, 1.1f, -4.1f, 0.9f, 25f);
            Crate(m, 17f, 0f, 8f, 1.2f, 15f); Crate(m, 18.5f, 0f, 9f, 1.2f, 60f);
            Container(m, Boxes[1], 14f, 0f, -34f, 6f); Container(m, Boxes[0], 17.5f, 0f, -36f, -4f); Container(m, Boxes[3], 15.6f, 2.6f, -35f, 12f);
            Set(m, 0f, 0f);
            for (int i = 0; i < 9; i++) { float x = 15f + (i % 3) * 0.75f, z = -5f - (i / 3) * 0.75f; m.Paint(i % 4 == 0 ? Rust : Mason.Hex(0x2F5F8F)).Column(x, 0f, z, 0.32f, 0.95f, 0.32f, 10); }

            // Floes in the bay, clear of the way the ship takes.
            foreach (var (x, z, s) in new[] { (-22f, 34f, 5f), (-29f, 52f, 7f), (-17f, 62f, 3.6f), (152f, 34f, 6f), (160f, 57f, 8f), (148f, 70f, 3.4f), (32f, 81f, 4f), (68f, 84f, 5f), (100f, 83f, 3f), (-12f, 18f, 2.6f), (60f, 13f, 3.2f), (88f, 9f, 2.4f) })
                m.Paint(Pen.Shade(Snow, m.Luck(0.86f, 1f))).pen.Boulder(new Vector3(x, Sea - 0.10f, z), new Vector3(s, 0.42f, s * m.Luck(0.6f, 0.95f)), 0.35f, 0.12f);
        }

        static void Light(Mason m, float x, float y, float z)
        {
            m.Paint(Post).Column(x, y, z, 0.07f, 3.3f, 0.05f, 6);
            m.Shine(Mason.Hex(0xFFD9A0)); m.pen.Box(x, y + 3.4f, z, 0.30f, 0.28f, 0.30f, 0.7f);
            var p = m.Spot(x, z);
            m.lamps.Add((new Vector3(p.x, y + 3.2f, p.y), new Color(1f, 0.78f, 0.5f)));
        }

        // ------------------------------------------------------------ what grows at the other end

        /// <summary>The flat trees of the Cape, for Ad-Nostra and the farm.</summary>
        internal static void Acacia(Mason m, float x, float z, float s)
        {
            float lean = m.Luck(-0.5f, 0.5f) * s;
            var fork = new Vector3(x + lean * 0.5f, 1.9f * s, z);
            m.Paint(Mason.Hex(0x5A4632)).pen.Tube(new Vector3(x, -0.1f, z), fork, 0.20f * s, 0.14f * s, 7);
            m.Drum(x, 0f, z, 0.2f * s, 2.4f * s);
            foreach (var (dx, dz) in new[] { (-1.3f, 0.3f), (1.1f, -0.6f), (0.3f, 1.2f) }) m.pen.Tube(fork, new Vector3(x + lean + dx * s, 3.5f * s, z + dz * s), 0.11f * s, 0.05f * s, 6);
            m.Paint(Mason.Hex(0x6D7636)).pen.Dome(new Vector3(x + lean, 3.35f * s, z), new Vector3(3.3f, 0.75f, 2.9f) * s, -0.35f, 0.99f, 14, 4);
            m.Paint(Mason.Hex(0x7E8740)).pen.Dome(new Vector3(x + lean * 1.6f, 3.75f * s, z + 0.4f * s), new Vector3(2.0f, 0.7f, 1.9f) * s, -0.3f, 0.99f, 12, 3);
        }
    }
}
