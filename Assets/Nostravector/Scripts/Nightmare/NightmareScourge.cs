using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The places of the Minotaurus nightmare: the plains of Steca on the day the Scourge came down on them, and Mintropolis four times
    /// over. First its gate is whole and a king stands before it; then it is broken; then nobody is left outside but whoever comes next;
    /// and then every fire in the city is out. Horpmala's side of Steca is +z, and the gate of Mintropolis is at -z.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Invasion = "steca", Mintropolis = "mintropolis", Breach = "breach", Vigil = "vigil", Quenched = "quenched";

        /// <summary>Over the gate, where Horpmala stands.</summary>
        public const float GateTop = 6.4f, GateAt = -10f;

        static readonly Mood
            Plains = new Mood
            {
                sky = new Color(0.300f, 0.270f, 0.480f), middle = new Color(0.290f, 0.220f, 0.360f), ground = new Color(0.150f, 0.130f, 0.300f),
                key = new Color(1f, 0.90f, 0.84f), rim = new Color(1f, 0.44f, 0.20f), other = new Color(0.52f, 0.56f, 1f), power = 1.75f, rims = 58f
            },
            Forge = new Mood
            {
                sky = new Color(0.250f, 0.120f, 0.085f), middle = new Color(0.270f, 0.105f, 0.052f), ground = new Color(0.260f, 0.082f, 0.026f),
                key = new Color(1f, 0.84f, 0.70f), rim = new Color(1f, 0.40f, 0.10f), other = new Color(1f, 0.26f, 0.08f), power = 1.45f, rims = 58f
            },
            Extinct = new Mood
            {
                sky = new Color(0.165f, 0.190f, 0.235f), middle = new Color(0.120f, 0.138f, 0.170f), ground = new Color(0.070f, 0.078f, 0.095f),
                key = new Color(0.82f, 0.89f, 1f), rim = new Color(0.62f, 0.76f, 1f), other = new Color(0.50f, 0.60f, 0.78f), power = 0.95f, rims = 30f
            };

        static readonly Color Bluegrass = Items.Hex(0x474C92), Reds = Items.Hex(0xB8281A), Bronze_ = Items.Hex(0x8A6A34), Toga = Items.Hex(0x7E1C1C), Basalt = Items.Hex(0x352D2E), Cinder = Items.Hex(0x4A3D3E), Horn_ = Items.Hex(0xA8957A),
            Lava_ = new Color(1f, 0.34f, 0.06f), Hot = new Color(1f, 0.62f, 0.20f), Crust = Items.Hex(0x3B3E45);

        /// <summary>Whether it is one of theirs.</summary>
        static bool DrawScourge(Pen pen, string set)
        {
            if (set == Invasion) DrawInvasion(pen);
            else if (set == Mintropolis) DrawMintropolis(pen, false, true, false);
            else if (set == Breach) DrawMintropolis(pen, true, true, false);
            else if (set == Vigil) DrawMintropolis(pen, true, false, false);
            else if (set == Quenched) DrawMintropolis(pen, true, false, true);
            else return false;
            return true;
        }

        static void Smoulder(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            void Drifts(Color colour, string name, int most, Vector3 middle, Vector3 size, float falling = 0f) => Motes.Begin(root, colour, most, name).Drift(few ? most / 3 : most, new Bounds(middle, size), falling);
            void Lit(float x, float y, float z, float range, float power) => Flicker.Begin(root, new Vector3(x, y, z), Lava_, range, power);
            switch (set)
            {
                case Invasion:
                    Sky(root, (0f, 0x2A2858), (0.5f, 0x96606A), (0.53f, 0x80566A), (0.62f, 0x4A3C62), (0.78f, 0x23203F), (1f, 0x080B27));
                    Glow(root, new Color(0.86f, 0.34f, 0.22f), 30f, 0.45f);
                    Drifts(new Color(1f, 0.46f, 0.14f), "Embers", 200, new Vector3(0f, 6f, 4f), new Vector3(30f, 13f, 26f));
                    Lit(-6.5f, 1.6f, 6.5f, 12f, 22f); Lit(7f, 1.6f, 8f, 12f, 22f);
                    Swarm.Begin(root, new Vector3(0f, 15f, -6f), few ? 9 : 26);
                    break;
                case Mintropolis:
                case Breach:
                case Vigil:
                    Sky(root, (0f, 0x240A04), (0.5f, 0x9A3410), (0.53f, 0x7E260C), (0.62f, 0x40140A), (0.8f, 0x1C0A08), (1f, 0x0C0506));
                    Glow(root, new Color(1f, 0.40f, 0.12f), 40f, 0.8f);
                    Drifts(new Color(1f, 0.50f, 0.16f), "Embers", 240, new Vector3(0f, 6f, -2f), new Vector3(30f, 13f, 30f));
                    // It rains fire there. Nobody minds.
                    Drifts(new Color(1f, 0.36f, 0.08f), "Rain", 150, new Vector3(0f, 9f, -4f), new Vector3(34f, 18f, 34f), 6.5f);
                    foreach (int s in new[] { -1, 1 }) { Lit(s * 10.5f, 2.2f, -7f, 15f, 34f); Lit(s * 10f, 1.4f, 5f, 12f, 22f); }
                    Lit(0f, 4f, -16f, 16f, set == Mintropolis ? 0f : 30f);
                    if (set != Vigil) Swarm.Begin(root, new Vector3(0f, 21f, -24f), few ? 6 : 16);
                    break;
                case Quenched:
                    Sky(root, (0f, 0x0B0E15), (0.5f, 0x465162), (0.54f, 0x363F4E), (0.66f, 0x1C222D), (1f, 0x080A10));
                    // What is left of a fire that burned since anyone can remember
                    Drifts(new Color(0.46f, 0.48f, 0.53f), "Ash", 900, new Vector3(0f, 6f, -2f), new Vector3(28f, 13f, 28f), 0.75f);
                    break;
            }
        }

        // ------------------------------------------------------------ Steca

        /// <summary>Blue plains and red rivers. Two empires are at -z: the Conqrix on the left with their citadel behind them, the legions of Hamadalia on the right behind their shields. The Scourge is at +z.</summary>
        static void DrawInvasion(Pen pen)
        {
            float High(float x, float z)
            {
                float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 13f) / 32f);
                return far * (1.2f * Mathf.Sin(x * 0.10f + 0.9f) * Mathf.Cos(z * 0.08f) + 0.4f * Mathf.Sin(x * 0.33f + z * 0.19f)) - 0.4f * far;
            }
            Ground(pen, Bluegrass, High, 4f, 26, 0.14f);
            // One river behind the two empires, and an arm of it that comes past the field on the left
            void River(System.Func<float, Vector2> way, float wide, int steps)
            {
                Vector3 On(int i, float side)
                {
                    float t = i / (float)steps;
                    Vector2 at = way(t), to = way(t + 0.01f) - at;
                    to.Normalize();
                    at += new Vector2(-to.y, to.x) * side;
                    return new Vector3(at.x, High(at.x, at.y) + 0.07f, at.y);
                }
                for (int i = 0; i < steps; i++)
                {
                    float w = wide * (1f + 0.18f * Mathf.Sin(i * 0.9f));
                    pen.Paint(Pen.Shade(Bluegrass, 0.42f)).Quad(On(i, -w - 0.5f), On(i, w + 0.5f), On(i + 1, w + 0.5f), On(i + 1, -w - 0.5f)).Quad(On(i + 1, -w - 0.5f), On(i + 1, w + 0.5f), On(i, w + 0.5f), On(i, -w - 0.5f));
                    Vector3 up = Vector3.up * 0.04f;
                    pen.Shine(Pen.Shade(Reds, 0.48f + 0.08f * (i % 3))).Quad(On(i, -w) + up, On(i, w) + up, On(i + 1, w) + up, On(i + 1, -w) + up).Quad(On(i + 1, -w) + up, On(i + 1, w) + up, On(i, w) + up, On(i, -w) + up);
                }
            }
            River(t => new Vector2(-90f + 180f * t, -28f + 3f * Mathf.Sin(t * 9f)), 5.2f, 46);
            River(t => new Vector2(-17f + 4f * Mathf.Sin(t * 7f + 1f) + 2f * t, -30f + 78f * t), 2.6f, 36);

            // Grass, in tufts that lean with the wind
            for (int i = 0; i < 620; i++)
            {
                float x = pen.Next(-34f, 34f), z = pen.Next(-30f, 34f), tall = pen.Next(0.16f, 0.46f);
                // Short where they fight
                if (Mathf.Abs(x) < 6f && Mathf.Abs(z) < 8f) tall *= 0.4f;
                var foot = new Vector3(x, High(x, z), z);
                pen.Paint(Pen.Shade(Bluegrass, pen.Next(0.8f, 1.7f)));
                for (int k = 0; k < 3; k++)
                {
                    float a = pen.Next(0f, Mathf.PI * 2f);
                    Vector3 side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.05f, tip = foot + new Vector3(0.18f * tall + side.z * 2f, tall, side.x * 2f);
                    pen.Triangle(foot - side, tip, foot + side).Triangle(foot + side, tip, foot - side);
                }
            }
            for (int i = 0; i < 40; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(12f, 44f), size = pen.Next(0.3f, 1.1f);
                var at = new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                at.y = High(at.x, at.z);
                pen.Paint(Pen.Shade(Items.Hex(0x3A3560), pen.Next(0.8f, 1.3f))).Boulder(at, new Vector3(size * 1.5f, size, size * 1.2f), 0.24f);
            }

            // Obsidnia's citadel, on the far side of the river
            for (int i = 0; i < 11; i++)
            {
                float x = -76f + i * 9f + pen.Next(-2f, 2f), z = -88f - pen.Next(0f, 20f), tall = i == 4 ? 54f : pen.Next(14f, 34f), wide = i == 4 ? 7f : pen.Next(2.8f, 5f);
                var foot = new Vector3(x, -3f, z);
                for (int k = 0; k < 3; k++)
                {
                    float y0 = tall * (k == 0 ? 0f : k == 1 ? 0.46f : 0.78f), y1 = tall * (k == 0 ? 0.46f : k == 1 ? 0.78f : 1f), w = wide * (1f - k * 0.27f);
                    Worn(pen, Items.Hex(0x2D2C4E), 0.2f).Tube(foot + new Vector3(0f, y0, 0f), foot + new Vector3(0f, y1, 0f), w, w * 0.84f, 6, false);
                    for (int l = 0; l < 3; l++) pen.Shine(Violet).Box(foot + new Vector3(pen.Next(-0.55f, 0.55f) * w, Mathf.Lerp(y0, y1, pen.Next(0.15f, 0.85f)), w * 0.93f), new Vector3(0.5f, 1.4f, 0.5f));
                }
                pen.Paint(Items.Hex(0x1C1A34)).Tube(foot + new Vector3(0f, tall, 0f), foot + new Vector3(0f, tall * 1.22f, 0f), wide * 0.34f, 0.05f, 6, false);
            }

            for (int row = 0; row < 5; row++)
                for (int i = 0; i < 9; i++)
                {
                    float z = -11.5f - row * 2.2f + pen.Next(-0.25f, 0.25f), x = -2.4f - i * 1.2f - (i > 4 ? 1f : 0f) + pen.Next(-0.3f, 0.3f) - (row & 1) * 1.1f;
                    Soldier(pen, new Vector3(x, High(x, z), z), pen.Next(-7f, 7f), pen.Next(2.3f, 2.6f), Iron, Brass, Violet, i % 2 == 0);
                    x = 2.8f + i * 1.7f + (row & 1) * 0.8f;
                    z = -11f - row * 2.1f;
                    Legionary(pen, new Vector3(x, High(x, z), z), pen.Next(-3f, 3f));
                }
            for (int i = 0; i < 3; i++) Eagle(pen, new Vector3(4.4f + i * 5.2f, 0f, -10.1f - i * 0.3f));

            // Where the Scourge has come down it burns already
            foreach (var (x, z, size) in new[] { (-6.6f, 7.4f, 0.8f), (7.2f, 9f, 1f), (-11f, 1f, 0.7f), (11.5f, -1.5f, 0.6f), (-15f, 12f, 1.3f), (14f, 15f, 1.2f), (0.5f, 19f, 1f) })
            {
                pen.Paint(Coal).Ring(new Vector3(x, High(x, z) - 0.02f, z), 0f, size * 2.6f, 0.05f, 11);
                Fire(pen, new Vector3(x, High(x, z), z), size);
            }
            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 11; i++)
                {
                    float x = (i - 5) * 2.9f + pen.Next(-0.5f, 0.5f) + (row & 1) * 1.4f, z = 10.8f + row * 3f + pen.Next(-0.5f, 0.5f);
                    // Not in the river, and not in front of the camera
                    if (x < -11.5f) continue;
                    Fiend(pen, new Vector3(x, High(x, z), z), 180f + pen.Next(-14f, 14f), pen.Next(2.4f, 2.8f), i % 3 == 0, row < 2);
                }
        }

        /// <summary>One of the legions of Hamadalia: bronze, crimson, and a shield nearly as tall as he is.</summary>
        static void Legionary(Pen pen, Vector3 at, float turn)
        {
            Soldier(pen, at, turn, 1.95f, Bronze_, Toga, new Color(0.95f, 0.70f, 0.28f), true);
            pen.At(at, turn);
            pen.Paint(Items.Hex(0x4F7A3A)).Box(0f, 1.74f, 0.13f, 0.17f, 0.17f, 0.06f);
            Worn(pen, Toga, 0.12f).Box(-0.12f, 0.84f, 0.42f, 0.78f, 1.36f, 0.07f, 0.94f);
            pen.Paint(Gold).Box(-0.12f, 0.84f, 0.46f, 0.10f, 1.20f, 0.03f).Box(-0.12f, 0.90f, 0.465f, 0.30f, 0.30f, 0.05f, 0.7f);
            pen.At(Vector3.zero);
        }

        /// <summary>What the legions carry in front of them.</summary>
        static void Eagle(Pen pen, Vector3 at)
        {
            pen.At(at);
            pen.Paint(Dark).Tube(Vector3.zero, new Vector3(0f, 4.3f, 0f), 0.05f, 0.04f, 6);
            pen.Paint(Toga).Box(0f, 3.35f, 0.05f, 0.86f, 0.80f, 0.04f, 0.92f);
            pen.Paint(Gold).Box(0f, 3.80f, 0.05f, 1.05f, 0.07f, 0.08f).Crystal(new Vector3(0f, 4.25f, 0f), Vector3.up, 0.12f, 0.46f);
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 4; k++) pen.Tube(new Vector3(s * 0.05f, 4.48f, 0f), new Vector3(s * (0.66f - k * 0.10f), 4.86f - k * 0.17f, -0.03f), 0.05f, 0.012f, 4, false);
            pen.At(Vector3.zero);
        }

        /// <summary>One of the Scourge from far enough away: horns, and wings that are half open.</summary>
        static void Fiend(Pen pen, Vector3 at, float turn, float tall, bool spear, bool wings, bool cold = false)
        {
            Bull(pen, at, turn, tall, spear, cold);
            if (!wings) return;
            pen.At(at, turn);
            Wing(pen, tall / 2f, new Vector3(0f, 1.45f, -0.16f) * (tall / 2f), 0f, -1);
            Wing(pen, tall / 2f, new Vector3(0f, 1.45f, -0.16f) * (tall / 2f), 0f, 1);
            pen.At(Vector3.zero);
        }

        /// <summary>Four fingers and the skin between them, seen from both sides.</summary>
        static void Wing(Pen pen, float s, Vector3 root, float open, int side)
        {
            var tips = new[] { new Vector3(0.62f, 0.95f, -0.15f), new Vector3(1.20f, 0.62f, -0.28f), new Vector3(1.24f, -0.05f, -0.34f), new Vector3(0.92f, -0.55f, -0.30f), new Vector3(0.42f, -0.70f, -0.18f) };
            Vector3 T(int i) => root + new Vector3(tips[i].x * side * (1f + open * 0.45f), tips[i].y * (1f - open * 0.35f), tips[i].z) * s;
            for (int i = 0; i < tips.Length - 1; i++)
            {
                Vector3 a = T(i), b = T(i + 1), dip = Vector3.Lerp(Vector3.Lerp(a, b, 0.5f), root, 0.20f);
                Worn(pen, Items.Hex(0x5A1A12), 0.2f).Triangle(root, a, dip).Triangle(root, dip, a).Triangle(root, dip, b).Triangle(root, b, dip);
                pen.Paint(Items.Hex(0x261412)).Tube(root, a, 0.045f * s, 0.012f * s, 4, false);
            }
        }

        /// <summary>One that flies, in two parts: what stays as it is, and a wing that beats.</summary>
        public static void DrawFlyer(Pen pen, int part)
        {
            if (part == 0)
            {
                Color hide = Items.Hex(0x4A1A14);
                pen.Paint(hide).Box(0f, 0f, 0f, 0.62f, 0.44f, 1.05f, 0.8f).Box(0f, 0.10f, 0.72f, 0.30f, 0.30f, 0.36f);
                for (int s = -1; s <= 1; s += 2)
                {
                    pen.Paint(Horn_).Tube(new Vector3(s * 0.12f, 0.22f, 0.72f), new Vector3(s * 0.38f, 0.44f, 0.86f), 0.06f, 0.006f, 5, false);
                    pen.Paint(hide).Tube(new Vector3(s * 0.18f, -0.05f, -0.45f), new Vector3(s * 0.24f, -0.22f, -1.35f), 0.13f, 0.05f, 5);
                    pen.Shine(Hot).Box(s * 0.07f, 0.13f, 0.91f, 0.05f, 0.03f, 0.02f);
                }
                pen.Paint(hide).Tube(new Vector3(0f, 0f, -0.5f), new Vector3(0f, -0.10f, -2.0f), 0.08f, 0.01f, 5, false);
                return;
            }
            Vector3 root = Vector3.zero;
            var tips = new[] { new Vector3(1.7f, 0f, 0.55f), new Vector3(2.35f, 0f, -0.25f), new Vector3(1.65f, 0f, -0.95f), new Vector3(0.75f, 0f, -1.05f), new Vector3(0f, 0f, -0.55f) };
            for (int i = 0; i < tips.Length - 1; i++)
            {
                Vector3 a = tips[i], b = tips[i + 1], dip = Vector3.Lerp((a + b) * 0.5f, root, 0.18f);
                pen.Paint(Pen.Shade(Items.Hex(0x5A1A12), 1f + i * 0.08f)).Triangle(root, a, dip).Triangle(root, dip, a).Triangle(root, dip, b).Triangle(root, b, dip);
                pen.Paint(Items.Hex(0x261412)).Tube(root, a, 0.05f, 0.012f, 4, false);
            }
        }

        // ------------------------------------------------------------ Mintropolis

        /// <summary>
        /// A square of basalt before a gate that two horns stand over, between two rivers of lava. Behind it the city climbs to a mountain
        /// that burns as well. The road the others come by is at +z.
        /// </summary>
        static void DrawMintropolis(Pen pen, bool broken, bool host, bool cold)
        {
            // Where there was fire there is only what it leaves behind.
            Pen Burns(Color c, float by = 1f) => cold ? pen.Paint(Pen.Shade(Crust, 0.75f + by * 0.3f)) : pen.Shine(Pen.Shade(c, by));
            void Pyre(Vector3 at, float size) { if (!cold) Fire(pen, at, size); else for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(Coal, 1.8f)).Boulder(at + new Vector3(pen.Next(-0.4f, 0.4f), 0.05f, pen.Next(-0.4f, 0.4f)) * size, Vector3.one * (0.30f * size), 0.3f); }
            Color stone = cold ? Color.Lerp(Basalt, Items.Hex(0x4A5058), 0.35f) : Basalt, slab = cold ? Color.Lerp(Cinder, Items.Hex(0x565C66), 0.4f) : Cinder;

            // Six-sided stones, as basalt breaks, with the fire showing in between
            const float R = 1.15f;
            Burns(Lava_, 0.72f).Box(0f, -0.20f, 0f, 19.4f, 0.16f, 44f);
            for (int row = -14; row <= 15; row++)
                for (int i = -5; i <= 5; i++)
                {
                    float x = i * R * 1.76f + ((row & 1) == 0 ? 0f : R * 0.88f), z = row * R * 1.525f;
                    if (Mathf.Abs(x) > 9.6f) continue;
                    // Nobody stands on the ones that have come up
                    float up = Mathf.Abs(x) > 5.6f ? pen.Next(0f, 0.16f) : pen.Next(-0.012f, 0.012f);
                    pen.At(new Vector3(x, 0f, z), 0f);
                    Worn(pen, slab, 0.20f).Tube(new Vector3(0f, -0.5f, 0f), new Vector3(0f, up, 0f), R * 0.955f, R * 0.925f, 6);
                }
            pen.At(Vector3.zero);
            pen.Paint(Pen.Shade(stone, 0.6f)).Box(0f, -3.6f, 0f, 600f, 1f, 600f);

            for (int s = -1; s <= 1; s += 2)
            {
                // The rivers, and the falls that feed them out of the wall
                for (int k = 0; k < 24; k++)
                {
                    float z0 = GateAt + 1.6f + k * 2.2f, w0 = 1.9f + 0.35f * Mathf.Sin(k * 0.9f + s), w1 = 1.9f + 0.35f * Mathf.Sin((k + 1) * 0.9f + s), x = s * 11.8f;
                    Burns(Color.Lerp(Lava_, Hot, 0.2f * (k % 3)), 0.70f + 0.1f * (k % 3)).Quad(new Vector3(x - w0, -0.42f, z0), new Vector3(x - w1, -0.42f, z0 + 2.2f), new Vector3(x + w1, -0.42f, z0 + 2.2f), new Vector3(x + w0, -0.42f, z0));
                    for (int q = 0; q < 2; q++) Worn(pen, stone, 0.25f).Boulder(new Vector3(x + (q == 0 ? -1f : 1f) * pen.Next(2.1f, 2.7f), -0.25f, z0 + pen.Next(0f, 2f)), new Vector3(pen.Next(0.6f, 1.1f), pen.Next(0.4f, 0.8f), pen.Next(0.7f, 1.2f)), 0.25f);
                }
                for (int k = 0; k < 5; k++)
                {
                    float x = s * 11.8f + (k - 2) * 0.62f;
                    Vector3 lip = new Vector3(x, 4.9f - Mathf.Abs(k - 2) * 0.12f, GateAt + 0.9f), foot = new Vector3(x * 1.01f, -0.45f, GateAt + 2.0f + pen.Next(0f, 0.4f)), wide = new Vector3(0.33f, 0f, 0f);
                    Burns(k % 2 == 0 ? Hot : Lava_, 0.9f).Quad(foot - wide, lip - wide, lip + wide, foot + wide).Quad(foot + wide, lip + wide, lip - wide, foot - wide);
                }
                Worn(pen, slab, 0.1f).Box(s * 11.8f, 5.15f, GateAt + 0.6f, 4.0f, 0.45f, 1.6f);
                // Land beyond, with more of the same in it
                for (int i = 0; i < 30; i++)
                {
                    float x = s * pen.Next(16f, 60f), z = pen.Next(-6f, 50f), size = pen.Next(1f, 3.6f);
                    Worn(pen, stone, 0.25f).Boulder(new Vector3(x, -1.6f, z), new Vector3(size * 1.8f, size, size * 1.5f), 0.28f);
                    if (i % 3 == 0) Burns(Lava_, 0.6f).Box(x + size, -3.05f, z, pen.Next(2f, 6f), 0.06f, pen.Next(2f, 9f));
                }
                // The wall, columns side by side
                for (int i = 0; i < 26; i++)
                    for (int d = 0; d < 2; d++)
                    {
                        float x = s * (7.4f + i * 1.72f + d * 0.86f), tall = 7.4f + pen.Next(-0.5f, 0.9f) + d * 0.9f;
                        pen.At(new Vector3(x, 0f, GateAt - 0.4f - d * 1.4f), 30f);
                        Worn(pen, stone, 0.24f).Tube(new Vector3(0f, -3f, 0f), new Vector3(0f, tall, 0f), 1.02f, 0.98f, 6);
                    }
                pen.At(Vector3.zero);

                // A tower to each side of the gate, and the horn on it
                var tower = new Vector3(s * 5.0f, 0f, GateAt);
                Worn(pen, slab, 0.08f).Tube(tower + new Vector3(0f, -0.4f, 0f), tower + new Vector3(0f, 6.2f, 0f), 2.05f, 1.75f, 8).Tube(tower + new Vector3(0f, 6.2f, 0f), tower + new Vector3(0f, 6.9f, 0f), 2.05f, 2.05f, 8).Tube(tower + new Vector3(0f, 6.9f, 0f), tower + new Vector3(0f, 8.6f, 0f), 1.6f, 1.35f, 8);
                for (int k = 0; k < 3; k++) Burns(Lava_, 0.95f).Box(tower + new Vector3(s * -0.3f, 1.7f + k * 1.55f, 1.86f - k * 0.06f), new Vector3(0.30f, 0.85f, 0.12f), 0.5f);
                Horned(pen, tower + new Vector3(0f, 8.4f, 0f), s, broken && s > 0);
                Pyre(new Vector3(s * 7.0f, 0f, GateAt + 2.6f), 0.85f);
                pen.Paint(Dark).Tube(new Vector3(s * 7.0f, -0.1f, GateAt + 2.6f), new Vector3(s * 7.0f, 0.12f, GateAt + 2.6f), 0.95f, 0.8f, 9);
                for (int k = 0; k < 4; k++)
                {
                    // Posts along the road, each with a skull's worth of fire
                    var post = new Vector3(s * 7.9f, 0f, -2.5f + k * 7f);
                    Worn(pen, stone, 0.2f).Tube(post, post + new Vector3(0f, 2.5f, 0f), 0.30f, 0.20f, 6);
                    for (int q = -1; q <= 1; q += 2) pen.Paint(Horn_).Tube(post + new Vector3(q * 0.12f, 2.45f, 0f), post + new Vector3(q * 0.52f, 3.05f, 0f), 0.09f, 0.01f, 6, false);
                    Pyre(post + new Vector3(0f, 2.5f, 0f), 0.32f);
                }
            }

            // What Horpmala stands on, over the doors
            Worn(pen, slab, 0.06f).Box(0f, GateTop - 0.35f, GateAt, 7.4f, 0.70f, 3.2f);
            if (!broken)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Worn(pen, Iron, 0.05f).Box(s * 1.62f, 2.85f, GateAt + 0.2f, 3.16f, 5.7f, 0.40f);
                    for (int k = 0; k < 4; k++) pen.Paint(Pen.Shade(Iron, 0.6f)).Box(s * 1.62f, 0.7f + k * 1.4f, GateAt + 0.44f, 3.1f, 0.24f, 0.10f);
                    for (int k = 0; k < 12; k++) pen.Paint(Brass).Crystal(new Vector3(s * (0.6f + k % 3 * 1.02f), 0.7f + k / 3 * 1.4f, GateAt + 0.46f), Vector3.forward, 0.09f, 0.34f);
                }
                Burns(Lava_).Box(0f, 2.85f, GateAt + 0.24f, 0.07f, 5.6f, 0.40f);
            }
            else
            {
                // One leaf hangs, and the other lies where it fell
                pen.At(new Vector3(-3.0f, 0f, GateAt + 0.2f), 62f);
                Worn(pen, Iron, 0.05f).Box(1.0f, 2.6f, 0f, 2.2f, 5.2f, 0.36f, 0.96f);
                pen.At(new Vector3(4.3f, 0.14f, GateAt + 3.6f), 24f);
                Worn(pen, Iron, 0.05f).Box(0f, 0.12f, 0f, 3.0f, 0.34f, 3.6f, 0.97f);
                for (int k = 0; k < 3; k++) pen.Paint(Pen.Shade(Iron, 0.6f)).Box(0f, 0.32f, -1.2f + k * 1.2f, 2.9f, 0.10f, 0.24f);
                pen.At(Vector3.zero);
                for (int i = 0; i < 46; i++)
                {
                    float x = pen.Next(2.4f, 6.8f) * (i % 2 == 0 ? 1f : -1f), size = pen.Next(0.15f, 0.62f);
                    Worn(pen, stone, 0.3f).Boulder(new Vector3(x, size * 0.3f, GateAt + pen.Next(0.4f, 5.4f)), new Vector3(size * 1.3f, size, size), 0.28f);
                }
                Pyre(new Vector3(-5.2f, 0.1f, GateAt + 3.6f), 0.55f);
            }

            // The city: towers that taper, with the fire inside them
            Burns(Lava_, 0.7f).Box(0f, 0.02f, -34f, 1.6f, 0.05f, 44f);
            for (int i = 0; i < 46; i++)
            {
                float z = -17f - pen.Next(0f, 62f), x = (i % 2 == 0 ? 1f : -1f) * (3.4f + pen.Next(0f, 1f) * (6f + (-z - 14f) * 0.75f)), tall = pen.Next(8f, 17f) + (-z - 16f) * 0.36f, wide = pen.Next(1.5f, 3.2f);
                var foot = new Vector3(x, -0.5f, z);
                Worn(pen, Pen.Shade(stone, 0.9f), 0.25f).Tube(foot, foot + new Vector3(0f, tall, 0f), wide, wide * 0.62f, 6, false);
                Worn(pen, Pen.Shade(stone, 1.15f), 0.2f).Tube(foot + new Vector3(0f, tall, 0f), foot + new Vector3(0f, tall + 0.8f, 0f), wide * 0.80f, wide * 0.74f, 6);
                for (int q = -1; q <= 1; q += 2) pen.Paint(Pen.Shade(stone, 1.3f)).Tube(foot + new Vector3(q * wide * 0.6f, tall + 0.6f, 0f), foot + new Vector3(q * wide * 1.05f, tall + 0.6f + wide * 1.2f, 0f), wide * 0.16f, 0.02f, 5, false);
                for (int l = 0; l < 6; l++)
                {
                    float v = pen.Next(0.12f, 0.92f), u = pen.Next(-0.5f, 0.5f), w = wide * Mathf.Lerp(1f, 0.62f, v);
                    Burns(l % 3 == 0 ? Hot : Lava_, 0.9f).Box(foot + new Vector3(u * w, tall * v, w * 0.86f), new Vector3(0.26f, 0.85f, 0.35f), 0.6f);
                }
                if (i % 3 == 0) Pyre(foot + new Vector3(0f, tall + 0.7f, 0f), wide * 0.55f);
            }
            // The throne of the Scourge, under the mountain
            var keep = new Vector3(0f, -0.5f, -86f);
            Worn(pen, stone, 0.1f).Tube(keep, keep + new Vector3(0f, 34f, 0f), 11f, 6.5f, 8, false).Tube(keep + new Vector3(0f, 34f, 0f), keep + new Vector3(0f, 46f, 0f), 7.6f, 4.4f, 8);
            for (int s = -1; s <= 1; s += 2) Curve(pen, Pen.Shade(stone, 1.5f), keep + new Vector3(s * 4f, 42f, 0f), s, 15f, 2.1f);
            for (int k = 0; k < 6; k++) Burns(k % 2 == 0 ? Hot : Lava_).Box(keep + new Vector3((k % 3 - 1) * 3.2f, 12f + k * 4.2f, 9.4f - k * 0.7f), new Vector3(1.1f, 3.2f, 1f), 0.6f);
            Pyre(keep + new Vector3(0f, 46f, 0f), 4.2f);
            for (int i = 0; i < 9; i++)
            {
                float a = (i - 4) * 0.27f, r = 150f + pen.Next(0f, 16f);
                pen.Paint(Pen.Shade(stone, 0.55f)).Boulder(new Vector3(Mathf.Sin(a) * r, -6f, -Mathf.Cos(a) * r), new Vector3(pen.Next(30f, 46f), i == 5 ? 82f : pen.Next(26f, 44f), 26f), 0.22f, 0.10f);
            }

            // Whoever is outside
            if (host)
            {
                for (int row = 0; row < 5; row++)
                    for (int i = 0; i < 8; i++)
                    {
                        float x = (i - 3.5f) * 2.3f + pen.Next(-0.25f, 0.25f) + (row & 1) * 0.8f, z = 12f + row * 2.4f + pen.Next(-0.3f, 0.3f);
                        Soldier(pen, new Vector3(x, 0f, z), 180f + pen.Next(-6f, 6f), pen.Next(1.86f, 2.05f), Indigo, Teal, Lit, row < 3 && i % 2 == 0);
                    }
                for (int i = 0; i < 6; i++) Standard(pen, new Vector3((i - 2.5f) * 3.3f, 0f, 11f + (i & 1) * 4f), 180f, Teal, Lit, 6.4f);
                if (!broken) for (int i = 0; i < 14; i++) Fiend(pen, new Vector3((i < 7 ? -1f : 1f) * (8.2f + i % 7 * 2.3f), 8.0f, GateAt - 0.6f), pen.Next(-10f, 10f), pen.Next(2.4f, 2.8f), i % 2 == 0, true);
                return;
            }
            // His own, along both sides
            for (int s = -1; s <= 1; s += 2)
                for (int row = 0; row < 2; row++)
                    for (int i = 0; i < 8; i++)
                        Fiend(pen, new Vector3(s * (6.6f + row * 1.3f) + pen.Next(-0.2f, 0.2f), 0f, -6.2f + i * 2.7f + row * 1.2f), s * -90f + pen.Next(-10f, 10f), pen.Next(2.35f, 2.75f), (i + row) % 3 == 0, row == 1, cold);
        }

        /// <summary>A horn as tall as a house, or what is left of one.</summary>
        static void Horned(Pen pen, Vector3 foot, int s, bool snapped)
        {
            pen.Paint(Dark).Tube(foot, foot + new Vector3(0f, 0.6f, 0f), 1.15f, 1.0f, 9);
            Curve(pen, Horn_, foot + new Vector3(0f, 0.4f, 0f), s, 7.2f, 0.92f, snapped ? 4 : 10);
        }

        /// <summary>Out, up, and in again.</summary>
        static void Curve(Pen pen, Color of, Vector3 foot, int s, float tall, float thick, int until = 10)
        {
            Vector3 On(int i) { float k = i / 10f; return foot + new Vector3(s * Mathf.Sin(k * Mathf.PI * 0.92f) * tall * 0.40f, tall * k, tall * 0.10f * k * k); }
            for (int i = 0; i < until; i++) Worn(pen, Pen.Shade(of, 0.65f + 0.05f * i), 0.10f).Tube(On(i), On(i + 1), thick * (1f - i * 0.095f), thick * (1f - (i + 1) * 0.095f), 9, i == until - 1);
        }
    }

    /// <summary>The Scourge in the air: they come over in a loose circle, and every one of them beats its wings to its own time.</summary>
    public class Swarm : MonoBehaviour
    {
        class Flyer { public Transform it, left, right; public float round, wide, high, speed, seed, size; }

        Flyer[] all;
        Vector3 middle;

        public static void Begin(Transform parent, Vector3 middle, int count)
        {
            var swarm = new GameObject("The Scourge").AddComponent<Swarm>();
            swarm.transform.SetParent(parent, false);
            swarm.middle = middle;
            swarm.all = new Flyer[count];
            var pen = new Pen().Seed(count);
            for (int i = 0; i < count; i++)
            {
                var f = swarm.all[i] = new Flyer { round = i * 2.399f, wide = pen.Next(12f, 34f), high = pen.Next(-3f, 9f), speed = pen.Next(6f, 9f), seed = pen.Next(0f, 9f), size = pen.Next(1f, 1.5f) };
                f.it = Part("One of them", swarm.transform, 0);
                f.right = Part("Wing", f.it, 1);
                f.left = Part("Wing", f.it, 1);
                f.right.localPosition = new Vector3(0.16f, 0.16f, 0.15f);
                f.left.localPosition = new Vector3(-0.16f, 0.16f, 0.15f);
                f.it.localScale = Vector3.one * f.size;
            }
            swarm.Update();
        }

        static Transform Part(string name, Transform under, int part)
        {
            var o = new GameObject(name).transform;
            o.SetParent(under, false);
            var pen = new Pen();
            NightmareSets.DrawFlyer(pen, part);
            Shown.Under(o, pen, name, false);
            return o;
        }

        void Update()
        {
            float t = Time.time;
            foreach (var f in all)
            {
                float a = f.round + t * f.speed / f.wide, beat = Mathf.Sin(t * 5.2f + f.seed * 3f);
                f.it.localPosition = middle + new Vector3(Mathf.Sin(a) * f.wide, f.high + Mathf.Sin(t * 0.6f + f.seed) * 1.2f - beat * 0.22f, Mathf.Cos(a) * f.wide * 0.7f);
                f.it.localRotation = Quaternion.LookRotation(new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a) * 0.7f)) * Quaternion.Euler(-6f, 0f, -16f);
                f.right.localRotation = Quaternion.Euler(0f, 0f, 14f + 34f * beat);
                // The other one is the same wing turned over
                f.left.localRotation = Quaternion.Euler(0f, 0f, -14f - 34f * beat);
                f.left.localScale = new Vector3(-1f, 1f, 1f);
            }
        }
    }
}
