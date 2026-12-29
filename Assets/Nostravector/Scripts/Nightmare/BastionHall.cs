using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The throne room of Carax, at the top of the Bastion, as Lord Zark has it: black stone, a ring of pillars of which some are broken, fire, and no roof. The
    /// way in is at +z and the throne at -z. It was made for him, who has wings and a tail: the seat has no back, and what towers over it stands well behind
    /// him. The plan (a ring of pillars, a carpet, a round dais, a red sky with the black hole in it) is the browser game's.
    /// </summary>
    public static class BastionHall
    {
        /// <summary>The middle of the dais and how high it is; and how much larger he is than his model.</summary>
        public static readonly Vector3 Dais = new Vector3(0f, 0.9f, -8.4f);
        public const float Him = 1.35f;
        /// <summary>Where the fires are.</summary>
        public static readonly Vector3[] Fires = { new Vector3(-4.6f, 1.75f, -3.6f), new Vector3(4.6f, 1.75f, -3.6f), new Vector3(-6.2f, 1.75f, 3.4f), new Vector3(6.2f, 1.75f, 3.4f) };
        static readonly Vector3 Middle = new Vector3(0f, 0f, -3f);
        const float Ring = 12.6f;
        const int Pillars = 12;

        static readonly Color Stone = Items.Hex(0x2C242A), Dark = Items.Hex(0x17121A), Glass = Items.Hex(0x100C12), Cloth = Items.Hex(0x4C0A0C), Bone = Items.Hex(0x6E6258), Red = new Color(1f, 0.16f, 0.07f), Fire = new Color(1f, 0.40f, 0.10f);
        static Pen Worn(Pen pen, Color c, float by = 0.12f) => pen.Paint(Pen.Shade(c, pen.Next(1f - by, 1f + by)));

        public static void Draw(Pen pen)
        {
            Floor(pen);
            for (int i = 0; i < Pillars; i++) Pillar(pen, i);
            Doors(pen);
            Steps(pen);
            Seat(pen);
            Blades(pen);
            foreach (var f in Fires) Bowl(pen, f);
        }

        static void Floor(Pen pen)
        {
            const float Slab = 1.7f;
            for (int x = -10; x <= 10; x++)
                for (int z = -10; z <= 10; z++)
                {
                    var at = new Vector3(x * Slab, 0f, Middle.z + z * Slab);
                    if ((at - Middle).magnitude > 17.2f) continue;
                    // It has cracked, and it glows in there
                    float sunk = pen.Next() < 0.14f ? 0.05f : 0f;
                    Worn(pen, Stone, 0.20f).Box(at - new Vector3(0f, 0.1f + sunk, 0f), new Vector3(Slab - 0.035f, 0.2f, Slab - 0.035f));
                }
            pen.Shine(Pen.Shade(Red, 0.35f)).Box(Middle - new Vector3(0f, 0.16f, 0f), new Vector3(34f, 0.02f, 34f));
            foreach (var (x, z, turn, wide) in new[] { (-4.4f, -0.6f, 24f, 4.6f), (5.2f, -6.4f, -38f, 5.4f), (-7.4f, -7.4f, 62f, 4.2f), (7.6f, 0.8f, 12f, 3.8f), (3.1f, 5.2f, -64f, 3.4f), (-3.6f, 7.2f, 40f, 3.6f) })
            {
                Vector3 at = new Vector3(x, 0.006f, z), way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
                float side = 0f;
                for (int i = 0; i < 7; i++)
                {
                    float next = pen.Next(-0.34f, 0.34f), a = (i / 7f - 0.5f) * wide, b = ((i + 1) / 7f - 0.5f) * wide, thin = 0.045f * (1f - Mathf.Abs(i - 3f) / 4.5f);
                    var over = new Vector3(way.z, 0f, -way.x);
                    pen.Shine(Pen.Shade(Fire, 0.85f)).Quad(at + way * a + over * (side - thin), at + way * b + over * (next - thin), at + way * b + over * (next + thin), at + way * a + over * (side + thin));
                    side = next;
                }
            }
            // The carpet, from the doors to the steps, with a thin line of fire down both sides
            pen.Paint(Cloth).Box(new Vector3(0f, 0.012f, 2.9f), new Vector3(2.9f, 0.024f, 15.6f));
            foreach (int s in new[] { -1, 1 }) pen.Paint(Dark).Box(new Vector3(s * 1.36f, 0.016f, 2.9f), new Vector3(0.10f, 0.026f, 15.6f)).Shine(Pen.Shade(Red, 0.7f)).Box(new Vector3(s * 1.52f, 0.01f, 2.9f), new Vector3(0.035f, 0.022f, 15.6f));
        }

        static void Pillar(Pen pen, int i)
        {
            float a = (i + 0.5f) / Pillars * Mathf.PI * 2f;
            var at = Middle + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * Ring;
            // The two behind the throne are gone, or nobody would see what hangs in the sky there
            bool gone = at.z < -14f, broken = gone || i % 3 == 1;
            float tall = gone ? 1.6f + 0.7f * (i % 2) : broken ? 3.4f + (i % 2) * 2.7f : 15.5f;
            pen.At(at, a * Mathf.Rad2Deg);
            Worn(pen, Dark).Tube(Vector3.zero, new Vector3(0f, 0.55f, 0f), 1.55f, 1.35f, 8);
            Worn(pen, Dark).Tube(new Vector3(0f, 0.55f, 0f), new Vector3(0f, tall, 0f), 1.08f, broken ? 1.0f : 0.82f, 8);
            // Ribs up the corners, as on what they grow themselves
            for (int k = 0; k < 4; k++)
            {
                float b = k * Mathf.PI * 0.5f + 0.4f;
                var off = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b));
                pen.Paint(Glass).Tube(off * 1.12f, off * (broken ? 1.02f : 0.86f) + new Vector3(0f, tall * 0.97f, 0f), 0.17f, 0.10f, 5);
                if (!broken) for (float y = 3f; y < tall - 1f; y += 3.1f) pen.Paint(Bone).Tube(off * 1.05f + new Vector3(0f, y, 0f), off * 1.75f + new Vector3(0f, y + 0.75f, 0f), 0.12f, 0.005f, 5);
            }
            pen.Shine(Pen.Shade(Red, 0.8f)).Box(new Vector3(0f, tall * 0.36f, -1.02f), new Vector3(0.07f, tall * 0.42f, 0.10f));
            if (broken) for (int k = 0; k < 5; k++) { float b = k * 1.3f; pen.Paint(Pen.Shade(Dark, pen.Next(0.9f, 1.3f))).Tube(new Vector3(Mathf.Cos(b) * 0.5f, tall - 0.2f, Mathf.Sin(b) * 0.5f), new Vector3(Mathf.Cos(b) * 0.62f, tall + pen.Next(0.2f, 1.1f), Mathf.Sin(b) * 0.62f), 0.42f, 0.06f, 5); }
            else pen.Paint(Dark).Tube(new Vector3(0f, tall, 0f), new Vector3(0f, tall + 0.8f, 0f), 0.9f, 1.45f, 8).Tube(new Vector3(0f, tall + 0.8f, 0f), new Vector3(0f, tall + 3.6f, 0f), 0.7f, 0.02f, 6);
            pen.At(Vector3.zero);
            // What came down lies at its foot
            if (broken) for (int k = 0; k < 7; k++) { float r = pen.Next(0.25f, 0.8f); Worn(pen, Dark, 0.3f).Boulder(at + new Vector3(pen.Next(-2.4f, 2.4f), r * 0.3f, pen.Next(-2.4f, 2.4f)), new Vector3(r * 1.5f, r, r * 1.2f), 0.2f); }
            // A wall to the next one, and none behind the throne: there the sky is
            float half = Mathf.PI / Pillars, m = a + half;
            var wall = Middle + new Vector3(Mathf.Sin(m), 0f, Mathf.Cos(m)) * (Ring + 0.5f);
            float high = 3.2f + 2.6f * ((i * 5) % 4) / 3f;
            if (wall.z < -11f) high = 1.1f;
            if (wall.z > 8.5f && Mathf.Abs(wall.x) < 3f) return;
            pen.At(wall, m * Mathf.Rad2Deg);
            for (int k = -2; k <= 2; k++) { float h = high * pen.Next(0.72f, 1.12f); Worn(pen, Dark, 0.2f).Box(new Vector3(k * 1.12f, h * 0.5f, 0f), new Vector3(1.10f, h, 0.8f), 0.94f); }
            pen.At(Vector3.zero);
        }

        /// <summary>Two leaves, twice as high as he is, and shut.</summary>
        static void Doors(Pen pen)
        {
            const float Z = 10.4f;
            pen.Paint(Glass).Box(new Vector3(0f, 8.6f, Z), new Vector3(7.6f, 1.2f, 1.1f));
            foreach (int s in new[] { -1, 1 })
            {
                Worn(pen, Dark).Box(new Vector3(s * 3.4f, 4.3f, Z), new Vector3(1.0f, 8.6f, 1.2f));
                pen.Paint(Pen.Shade(Dark, 0.8f)).Box(new Vector3(s * 1.46f, 4.0f, Z), new Vector3(2.86f, 8.0f, 0.4f));
                for (int k = 0; k < 4; k++) pen.Paint(Glass).Box(new Vector3(s * 1.46f, 1.1f + k * 1.95f, Z - 0.24f), new Vector3(2.7f, 0.30f, 0.12f)).Paint(Bone).Tube(new Vector3(s * 0.6f, 1.1f + k * 1.95f, Z - 0.28f), new Vector3(s * 0.6f, 1.1f + k * 1.95f, Z - 0.72f), 0.10f, 0.004f, 5).Tube(new Vector3(s * 2.3f, 1.1f + k * 1.95f, Z - 0.28f), new Vector3(s * 2.3f, 1.1f + k * 1.95f, Z - 0.72f), 0.10f, 0.004f, 5);
            }
            pen.Shine(Pen.Shade(Fire, 0.9f)).Box(new Vector3(0f, 4.0f, Z), new Vector3(0.05f, 8.0f, 0.42f));
        }

        static void Steps(Pen pen)
        {
            var at = new Vector3(Dais.x, 0f, Dais.z);
            for (int i = 0; i < 3; i++)
            {
                float r = 4.3f - i * 0.62f, y = i * 0.3f;
                Worn(pen, Stone, 0.05f).Tube(at + new Vector3(0f, y, 0f), at + new Vector3(0f, y + 0.3f, 0f), r + 0.06f, r, 40);
                pen.Shine(Pen.Shade(Red, 0.55f)).Ring(at + new Vector3(0f, y + 0.02f, 0f), r + 0.05f, r + 0.10f, 0.03f, 48);
            }
        }

        /// <summary>He sits on the edge of it, with his claws over the ends of two horns. The tail goes out behind.</summary>
        static void Seat(Pen pen)
        {
            pen.At(Dais);
            Worn(pen, Dark, 0.04f).Block(new Vector3(-0.78f, 0f, -1.25f), new Vector3(0.78f, 0f, -1.25f), new Vector3(0.92f, 0f, -0.02f), new Vector3(-0.92f, 0f, -0.02f),
                new Vector3(-0.70f, 0.52f, -1.15f), new Vector3(0.70f, 0.52f, -1.15f), new Vector3(0.74f, 0.80f, 0.06f), new Vector3(-0.74f, 0.80f, 0.06f));
            pen.Shine(Pen.Shade(Red, 0.6f)).Box(new Vector3(0f, 0.40f, 0.03f), new Vector3(0.9f, 0.035f, 0.05f));
            foreach (int s in new[] { -1, 1 })
            {
                Worn(pen, Dark, 0.04f).Box(new Vector3(s * 1.10f, 0.74f, -0.30f), new Vector3(0.34f, 1.48f, 1.0f), 0.82f);
                Vector3 P(float t) => new Vector3(s * (1.10f - 0.05f * t), 1.60f + 0.20f * Mathf.Sin(t * 2.2f) - 0.34f * Mathf.Max(0f, t - 0.75f), -1.35f + 2.62f * t);
                for (int i = 0; i < 8; i++) { float a = i / 8f, b = (i + 1) / 8f; pen.Paint(Pen.Shade(Bone, 0.62f + 0.05f * i)).Tube(P(a), P(b), 0.20f - 0.012f * i, 0.20f - 0.012f * (i + 1), 9); }
                pen.Paint(Bone).Tube(P(1f), P(1f) + new Vector3(0f, -0.26f, 0.30f), 0.10f, 0.004f, 8);
            }
            pen.At(Vector3.zero);
        }

        /// <summary>Thirteen blades of black glass, like the crown on his head, with fire between them.</summary>
        static void Blades(Pen pen)
        {
            var root = Dais + new Vector3(0f, -0.1f, -3.1f);
            Worn(pen, Dark, 0.05f).Box(root + new Vector3(0f, 0.35f, 0f), new Vector3(5.2f, 1.1f, 0.9f), 0.86f);
            for (int i = -6; i <= 6; i++)
            {
                float a = i * 11.5f * Mathf.Deg2Rad, size = (i % 2 == 0 ? 8.6f : 6.9f) - Mathf.Abs(i) * 0.30f;
                Vector3 way = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f), from = root + new Vector3(i * 0.36f, 0.5f, 0f);
                var tip = from + way * size + new Vector3(0f, 0f, 0.55f + 0.04f * Mathf.Abs(i));
                var bend = from + way * (size * 0.55f) + new Vector3(0f, 0f, -0.30f);
                pen.Paint(Pen.Shade(Glass, 1f + 0.5f * ((i + 6) % 2))).Tube(from, bend, 0.36f, 0.25f, 5).Tube(bend, tip, 0.25f, 0.004f, 5);
                pen.Shine(Pen.Shade(Red, 0.75f)).Tube(from + new Vector3(0f, 0f, 0.33f), bend + new Vector3(0f, 0f, 0.24f), 0.03f, 0.012f, 4);
            }
        }

        static void Bowl(Pen pen, Vector3 fire)
        {
            pen.At(new Vector3(fire.x, 0f, fire.z));
            for (int k = 0; k < 3; k++) { float a = k * 2.094f + 0.5f; var off = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); pen.Paint(Glass).Tube(off * 0.55f, off * 0.20f + new Vector3(0f, 0.75f, 0f), 0.07f, 0.06f, 5).Tube(off * 0.20f + new Vector3(0f, 0.75f, 0f), off * 0.62f + new Vector3(0f, 1.65f, 0f), 0.07f, 0.01f, 5); }
            pen.Paint(Dark).Tube(new Vector3(0f, 0.86f, 0f), new Vector3(0f, 1.20f, 0f), 0.16f, 0.52f, 12);
            pen.Shine(Fire).Tube(new Vector3(0f, 1.18f, 0f), new Vector3(0.05f, 2.00f, 0f), 0.36f, 0.01f, 9, false).Shine(new Color(1f, 0.66f, 0.26f)).Tube(new Vector3(0.05f, 1.18f, 0.03f), new Vector3(0f, 1.66f, 0f), 0.20f, 0.01f, 8, false);
            pen.At(Vector3.zero);
        }
    }
}
