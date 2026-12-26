using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The places of the Grob nightmare, which goes through ten billion years: Steca on the day the machines rise; Haeca, the city that
    /// Roximus built, in its best years and on its last day; the winter that his son made; the ice before Eris; and Steca once more, when
    /// Shakhak Chompjak comes for it. The Grob are at +z, and whoever they fight is at -z.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Machines = "machines", Haeca = "haeca", Unrest = "unrest", Arsenal = "arsenal", Fallout = "fallout", Ashes = "ashes", Campaign = "campaign", Collective = "collective";

        static readonly Color Signal = new Color(0.32f, 1f, 0.52f), Lantern = new Color(1f, 0.68f, 0.30f), Alarm = new Color(1f, 0.10f, 0.06f), Bronze_ = Items.Hex(0x8A6238), Ochre = Items.Hex(0x7A5E44), Rust = Items.Hex(0x5A3A2C), Flag_ = Items.Hex(0x9A1418), Sable = Items.Hex(0x1A171C);

        /// <summary>The panel with the red button, and where the button is on it. Whoever presses it stands before it with an arm out.</summary>
        public static readonly Vector3 ButtonAt = new Vector3(0.62f, 1.62f, -5.60f);
        /// <summary>Where the missiles stand, and what they come down on.</summary>
        public static readonly Vector3[] Silos = { new Vector3(-13f, 0f, -36f), new Vector3(12f, 0f, -40f), new Vector3(-29f, 0f, -52f), new Vector3(27f, 0f, -56f), new Vector3(-3f, 0f, -66f), new Vector3(45f, 0f, -74f), new Vector3(-48f, 0f, -76f) };
        public static readonly Vector3[] Clouds = { new Vector3(24f, -6f, 122f), new Vector3(-58f, -6f, 150f), new Vector3(92f, -6f, 160f) };

        static readonly Mood
            Risen = new Mood
            {
                sky = new Color(0.260f, 0.230f, 0.440f), middle = new Color(0.240f, 0.170f, 0.330f), ground = new Color(0.130f, 0.110f, 0.220f),
                key = new Color(0.97f, 0.93f, 1f), rim = new Color(0.34f, 1f, 0.52f), other = new Color(0.66f, 0.30f, 1f), power = 1.95f, rims = 64f
            },
            Golden = new Mood
            {
                sky = new Color(0.330f, 0.270f, 0.270f), middle = new Color(0.340f, 0.225f, 0.150f), ground = new Color(0.190f, 0.120f, 0.080f),
                key = new Color(1f, 0.90f, 0.76f), rim = new Color(1f, 0.60f, 0.22f), other = new Color(0.36f, 0.86f, 0.80f), power = 1.75f, rims = 58f
            },
            Rising = new Mood
            {
                sky = new Color(0.270f, 0.170f, 0.170f), middle = new Color(0.290f, 0.135f, 0.095f), ground = new Color(0.170f, 0.075f, 0.050f),
                key = new Color(1f, 0.88f, 0.78f), rim = new Color(1f, 0.30f, 0.14f), other = new Color(1f, 0.58f, 0.24f), power = 1.65f, rims = 60f
            },
            Judged = new Mood
            {
                sky = new Color(0.360f, 0.180f, 0.120f), middle = new Color(0.420f, 0.170f, 0.080f), ground = new Color(0.170f, 0.075f, 0.050f),
                key = new Color(1f, 0.74f, 0.52f), rim = new Color(1f, 0.44f, 0.12f), other = new Color(1f, 0.26f, 0.10f), power = 1.30f, rims = 70f, high = 22f
            },
            Frozen = new Mood
            {
                sky = new Color(0.300f, 0.330f, 0.380f), middle = new Color(0.250f, 0.275f, 0.320f), ground = new Color(0.200f, 0.215f, 0.250f),
                key = new Color(0.84f, 0.92f, 1f), rim = new Color(0.62f, 0.78f, 1f), other = new Color(1f, 0.36f, 0.24f), power = 1.05f, rims = 34f
            },
            Marching = new Mood
            {
                sky = new Color(0.240f, 0.320f, 0.480f), middle = new Color(0.190f, 0.290f, 0.380f), ground = new Color(0.230f, 0.250f, 0.380f),
                key = new Color(0.92f, 0.96f, 1f), rim = new Color(0.34f, 1f, 0.62f), other = new Color(0.62f, 0.54f, 1f), power = 1.75f, rims = 60f, stars = 1.5f
            },
            Reckoned = new Mood
            {
                sky = new Color(0.290f, 0.230f, 0.420f), middle = new Color(0.310f, 0.190f, 0.270f), ground = new Color(0.160f, 0.120f, 0.230f),
                key = new Color(1f, 0.93f, 0.86f), rim = new Color(1f, 0.52f, 0.24f), other = new Color(0.62f, 0.46f, 1f), power = 1.90f, rims = 64f
            };

        /// <summary>Null for a place that is not one of these.</summary>
        static Mood MoodOfGrob(string set) => set switch { Machines => Risen, Haeca => Golden, Unrest => Rising, Arsenal => Rising, Fallout => Judged, Ashes => Frozen, Campaign => Marching, Collective => Reckoned, _ => null };

        static bool DrawGrob(Pen pen, string set)
        {
            if (set == Machines) DrawMachines(pen);
            else if (set == Haeca) DrawTerrace(pen, false);
            else if (set == Unrest) DrawTerrace(pen, true);
            else if (set == Arsenal) DrawArsenal(pen);
            else if (set == Fallout) DrawFallout(pen);
            else if (set == Ashes) DrawAshes(pen);
            else if (set == Campaign) DrawCampaign(pen);
            else if (set == Collective) DrawCollective(pen);
            else return false;
            return true;
        }

        /// <summary>Everything in these places that moves or shines by itself.</summary>
        static void Awaken(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            void Drifts(Color colour, string name, int most, Vector3 middle, Vector3 size, float falling = 0f) => Motes.Begin(root, colour, most, name).Drift(few ? most / 3 : most, new Bounds(middle, size), falling);
            if (set == Machines)
            {
                Sky(root, (0f, 0x141230), (0.5f, 0x6A3F86), (0.53f, 0x573275), (0.63f, 0x33235C), (0.8f, 0x1A1640), (1f, 0x080820));
                Glow(root, new Color(0.60f, 0.26f, 0.95f), 32f, 0.50f);
                Drifts(NightmareMagic.Dark, "Sparks", 110, new Vector3(0f, 4f, -8f), new Vector3(32f, 9f, 14f));
                Drifts(Signal, "Signals", 110, new Vector3(0f, 4f, 9f), new Vector3(32f, 9f, 14f));
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 8.6f, 3.2f, 9.6f), Signal, 13f, 24f, 0.10f);
            }
            if (set == Haeca || set == Unrest)
            {
                bool red = set == Unrest;
                if (red) Sky(root, (0f, 0x2A1210), (0.5f, 0xB2442A), (0.53f, 0x8A3428), (0.62f, 0x4A2028), (0.8f, 0x221422), (1f, 0x0C0A14));
                else Sky(root, (0f, 0x4A3020), (0.5f, 0xE8AA68), (0.525f, 0xC98A6A), (0.58f, 0x8C6C80), (0.68f, 0x4E5682), (0.84f, 0x2A3260), (1f, 0x141A3A));
                Glow(root, red ? new Color(1f, 0.26f, 0.10f) : new Color(1f, 0.62f, 0.26f), 26f, red ? 0.60f : 0.26f);
                Drifts(red ? new Color(1f, 0.34f, 0.10f) : Lantern, "Embers", red ? 200 : 90, new Vector3(0f, 4f, 9f), new Vector3(34f, 14f, 20f));
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 5.4f, 2.4f, 5.6f), Lantern, 9f, 15f);
            }
            if (set == Arsenal)
            {
                Sky(root, (0f, 0x2A1210), (0.5f, 0xA83E26), (0.53f, 0x843024), (0.62f, 0x4A2026), (0.8f, 0x201420), (1f, 0x0A0912));
                Glow(root, new Color(1f, 0.28f, 0.10f), 30f, 0.60f);
                Drifts(new Color(1f, 0.40f, 0.12f), "Embers", 240, new Vector3(0f, 6f, 0f), new Vector3(36f, 13f, 34f));
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 7.4f, 1.8f, 6.4f), new Color(1f, 0.42f, 0.14f), 13f, 26f);
                Reckoning.Begin(root, true);
            }
            if (set == Fallout)
            {
                Sky(root, (0f, 0x3A1A10), (0.5f, 0xE07838), (0.54f, 0xB85634), (0.64f, 0x6A3438), (0.8f, 0x2E1E34), (1f, 0x100E1E));
                Glow(root, new Color(1f, 0.46f, 0.16f), 34f, 0.45f);
                Reckoning.Begin(root, false);
            }
            if (set == Ashes)
            {
                Sky(root, (0f, 0x4A5058), (0.5f, 0x7E868E), (0.56f, 0x656D76), (0.7f, 0x454C56), (1f, 0x23282F));
                Drifts(new Color(0.42f, 0.45f, 0.50f), "Ash", 900, new Vector3(0f, 7f, 1f), new Vector3(34f, 15f, 32f), 1.1f);
                Drifts(new Color(0.30f, 0.32f, 0.36f), "More of it", 500, new Vector3(0f, 9f, 10f), new Vector3(60f, 20f, 40f), 0.8f);
            }
            if (set == Campaign)
            {
                Northern(root, true);
                Drifts(Signal, "Signals", 70, new Vector3(0f, 4f, 10f), new Vector3(30f, 9f, 12f));
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 8.8f, 3.2f, 9.4f), Signal, 12f, 20f, 0.10f);
            }
            if (set == Collective)
            {
                Sky(root, (0f, 0x241A34), (0.5f, 0xC0603E), (0.53f, 0x98486A), (0.62f, 0x523A78), (0.78f, 0x241E48), (1f, 0x0A0A22));
                Glow(root, new Color(1f, 0.44f, 0.22f), 28f, 0.50f);
                Drifts(new Color(1f, 0.56f, 0.20f), "Embers", 200, new Vector3(0f, 5f, 4f), new Vector3(34f, 12f, 30f));
                Drifts(new Color(0.36f, 0.30f, 0.40f), "Smoke", 200, new Vector3(0f, 6f, 6f), new Vector3(36f, 13f, 30f));
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 8.6f, 3.2f, 9.6f), Signal, 13f, 22f, 0.10f);
            }
        }

        // ------------------------------------------------------------ what the Grob build

        /// <summary>A gear on a flag: what the Republic of the workers marched under.</summary>
        static void Colours(Pen pen, Vector3 at, float turn, float tall, float lean = 0f)
        {
            pen.At(at, turn);
            var top = new Vector3(lean, tall, 0f);
            pen.Paint(Sable).Tube(Vector3.zero, top, 0.045f, 0.035f, 6);
            const int Folds = 7;
            Vector3 P(int i, float down) => Vector3.Lerp(Vector3.zero, top, 1f - down * 0.34f) + new Vector3(i * 0.26f, -0.10f - 0.035f * i, 0.13f * Mathf.Sin(i * 1.15f + at.x + down) * (i / (float)Folds));
            for (int i = 0; i < Folds; i++)
            {
                Vector3 a = P(i, 1f), b = P(i, 0f), c = P(i + 1, 0f), d = P(i + 1, 1f);
                Worn(pen, Flag_, 0.16f).Quad(d, c, b, a).Quad(a, b, c, d);
            }
            var middle = Vector3.Lerp(P(3, 0f), P(3, 1f), 0.5f) + new Vector3(0.05f, 0f, 0f);
            pen.Shine(new Color(1f, 0.72f, 0.26f));
            foreach (float z in new[] { -0.13f, 0.13f })
                for (int k = 0; k < 10; k++)
                {
                    float a = k / 10f * Mathf.PI * 2f, b = (k + 1) / 10f * Mathf.PI * 2f;
                    Vector3 u = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f), v = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f), here = middle + new Vector3(0f, 0f, z);
                    pen.Tube(here + u * 0.24f, here + v * 0.24f, 0.028f, 0.028f, 4, false);
                    if (k % 2 == 0) pen.Tube(here + u * 0.24f, here + u * 0.34f, 0.035f, 0.025f, 4);
                }
            pen.At(Vector3.zero);
        }

        /// <summary>A war machine on four legs, with a gun and one green eye.</summary>
        static void Walker(Pen pen, Vector3 at, float turn, float size, bool dead = false)
        {
            pen.At(at, turn);
            float up = (dead ? 0.9f : 2.9f) * size, s = size;
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 hip = new Vector3(x * 0.75f * s, up, z * 0.95f * s), knee = new Vector3(x * 1.75f * s, up + (dead ? -0.2f : 0.75f) * s, z * 1.55f * s), foot = new Vector3(x * 2.05f * s, 0.05f, z * 2.1f * s);
                    Worn(pen, Iron, 0.15f).Tube(hip, knee, 0.24f * s, 0.18f * s, 7).Tube(knee, foot, 0.20f * s, 0.10f * s, 7);
                    pen.Paint(Brass).Ring(knee, 0.10f * s, 0.27f * s, 0.30f * s, 10);
                    Worn(pen, Iron, 0.15f).Box(foot + new Vector3(0f, 0.05f, 0f), new Vector3(0.62f, 0.18f, 0.72f) * s, 0.7f);
                }
            Worn(pen, Slag, 0.10f).Box(0f, up + 0.15f * s, 0f, 1.9f * s, 1.15f * s, 2.5f * s, 0.78f);
            pen.Paint(Brass).Box(0f, up + 0.02f * s, 1.27f * s, 1.5f * s, 0.12f * s, 0.10f * s);
            Worn(pen, Iron, 0.10f).Box(0f, up + 0.98f * s, 0.10f * s, 1.15f * s, 0.62f * s, 1.3f * s, 0.8f);
            pen.Shine(dead ? Pen.Shade(Signal, 0.12f) : Signal).Box(0f, up + 0.98f * s, 0.78f * s, 0.62f * s, 0.15f * s, 0.10f * s);
            for (int k = 0; k < 3; k++) pen.Box(new Vector3((k - 1) * 0.5f * s, up - 0.22f * s, 1.24f * s), new Vector3(0.10f, 0.30f, 0.06f) * s);
            for (int x = -1; x <= 1; x += 2) Worn(pen, Iron, 0.1f).Tube(new Vector3(x * 0.80f * s, up + 0.72f * s, 0.2f * s), new Vector3(x * 0.80f * s, up + 0.85f * s, 2.4f * s), 0.17f * s, 0.13f * s, 9);
            pen.Paint(Sable).Tube(new Vector3(-0.45f * s, up + 0.7f * s, -1.0f * s), new Vector3(-0.45f * s, up + 1.9f * s, -1.1f * s), 0.15f * s, 0.13f * s, 8);
            pen.At(Vector3.zero);
        }

        /// <summary>A tower of Haeca: stone in steps, bronze around every one of them, a gear at the top and a line of light all the way up.</summary>
        static void Storeys(Pen pen, Vector3 foot, float wide, float tall, Color stone, Color light, float lit, bool broken = false)
        {
            // Every colour of light is a mesh of its own, so there are only three to a kind of tower.
            const int Steps = 4;
            float y = 0f;
            for (int k = 0; k < Steps; k++)
            {
                float high = tall * (0.40f - k * 0.10f), w = wide * (1f - k * 0.19f);
                if (broken && k >= 2) break;
                Worn(pen, stone, 0.16f).Tube(foot + new Vector3(0f, y, 0f), foot + new Vector3(0f, y + high, 0f), w, w * 0.92f, 6, false);
                pen.Paint(broken ? Pen.Shade(Rust, 0.8f) : Bronze_).Ring(foot + new Vector3(0f, y + high, 0f), w * 0.55f, w * 1.06f, 0.045f * wide + 0.3f, 12);
                if (lit > 0f)
                    for (int l = 0; l < 7; l++)
                    {
                        float a = (pen.Next(-1.2f, 1.2f) + Mathf.PI) , r = w * 0.93f;
                        pen.Shine(Pen.Shade(light, (0.62f + 0.19f * (l % 3)) * lit)).Box(foot + new Vector3(Mathf.Sin(a) * r, y + pen.Next(0.12f, 0.9f) * high, Mathf.Cos(a) * r), new Vector3(0.10f * wide + 0.25f, 0.14f * wide + 0.5f, 0.10f * wide + 0.25f));
                    }
                y += high;
            }
            if (broken)
            {
                // Where it broke off
                for (int i = 0; i < 6; i++)
                {
                    float a = i / 6f * Mathf.PI * 2f;
                    Worn(pen, stone, 0.2f).Tube(foot + new Vector3(Mathf.Sin(a) * wide * 0.55f, y - 0.6f, Mathf.Cos(a) * wide * 0.55f), foot + new Vector3(Mathf.Sin(a) * wide * 0.62f, y + pen.Next(0.05f, 0.22f) * tall, Mathf.Cos(a) * wide * 0.62f), wide * 0.20f, wide * 0.03f, 5, false);
                }
                return;
            }
            pen.Shine(Pen.Shade(light, 0.8f * Mathf.Max(lit, 0.3f))).Tube(foot + new Vector3(0f, y, 0f), foot + new Vector3(0f, y + tall * 0.16f, 0f), wide * 0.10f, 0.02f, 6, false);
        }

        /// <summary>A floor of iron and bronze plates.</summary>
        static void Plates(Pen pen, Color of, float x0, float x1, float z0, float z1, float size, float y = 0f)
        {
            for (float x = x0; x < x1 - 0.01f; x += size)
                for (float z = z0; z < z1 - 0.01f; z += size)
                    Worn(pen, of, 0.20f).Box(x + size * 0.5f, y - 0.06f, z + size * 0.5f, size * 0.975f, 0.12f, size * 0.975f);
        }

        /// <summary>Two rows or more of Grob, shoulder to shoulder.</summary>
        static void Ranks(Pen pen, Army army, float x0, float x1, float z, float back, int rows, float gap, float turn, string[] arms, System.Func<float, float, float> high = null)
        {
            int n = 0;
            for (int row = 0; row < rows; row++)
                for (float x = x0 + (row & 1) * gap * 0.5f; x <= x1; x += gap, n++)
                {
                    float at = x + pen.Next(-0.22f, 0.22f), deep = z + row * back + pen.Next(-0.25f, 0.25f);
                    Muster(pen, army, new Vector3(at, high != null ? high(at, deep) : 0f, deep), turn + pen.Next(-8f, 8f), 0.96f, 1.05f, n % 3 == 1 ? "StandB" : "StandA", arms[n % arms.Length]);
                }
        }

        static readonly string[] Forged = { "weapon.axe.metal", "weapon.spear.metal", "weapon.sword.metal", "weapon.spear.metal" };

        // ------------------------------------------------------------ eleven billion years before Christ

        /// <summary>Steca, in front of Obsidnia's own towers. What he built to keep his empire has come to take it.</summary>
        static void DrawMachines(Pen pen)
        {
            Steca(pen, 0.20f);
            Towers(pen, Items.Hex(0x2B2644), Violet);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int k = 0; k < 3; k++) Standard(pen, new Vector3(s * (4.6f + k * 4.6f), 0f, -9.2f - k * 0.6f), 0f, Purple, Violet, 6.4f);
                Walker(pen, new Vector3(s * 8.6f, 0f, 9.8f), 180f - s * 6f, 1f);
                Walker(pen, new Vector3(s * 17.5f, Plain(s * 17.5f, 16f), 16f), 180f - s * 14f, 1.25f);
            }
            Ranks(pen, Army.Conqrix, -5.6f, 5.8f, -8.4f, -2.7f, 3, 2.2f, 0f, new[] { "weapon.axe.obsidian" }, Plain);
            Ranks(pen, Army.Hamadalian, -15.4f, -7.4f, -6.8f, -2.4f, 3, 1.9f, 12f, new[] { "weapon.spear.gold" }, Plain);
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < 4; i++)
                {
                    float x = 7.8f + i * 2.5f + row * 1.2f, z = -6.8f - row * 3.0f + pen.Next(-0.4f, 0.4f);
                    Muster(pen, Army.Minotaurus, new Vector3(x, Plain(x, z), z), -12f + pen.Next(-10f, 10f), 0.96f, 1.08f, new[] { "Roar", "StandA", "Low", "StandB" }[(i + row) % 4]);
                }
            // Every one of them was made in the same place
            Ranks(pen, Army.Grob, -6.2f, 6.4f, 8.0f, 2.3f, 5, 1.75f, 180f, Forged, Plain);
            for (int s = -1; s <= 1; s += 2) Ranks(pen, Army.Grob, s < 0 ? -17f : 11.5f, s < 0 ? -11.5f : 17f, 9.4f, 2.4f, 3, 1.9f, 180f, Forged, Plain);
        }

        /// <summary>The towers around Obsidnia's citadel, in a half circle at -z.</summary>
        static void Towers(Pen pen, Color stone, Color light)
        {
            for (int i = 0; i < 26; i++)
            {
                float a = (i - 12.5f) * 0.115f, r = 54f + pen.Next(0f, 34f), tall = i == 12 ? 66f : pen.Next(16f, 38f), wide = i == 12 ? 8f : pen.Next(2.6f, 5f);
                if (i == 12) { a = 0f; r = 86f; }
                var foot = new Vector3(Mathf.Sin(a) * r, -2.5f, -Mathf.Cos(a) * r);
                for (int k = 0; k < 3; k++)
                {
                    float y0 = tall * (k == 0 ? 0f : k == 1 ? 0.46f : 0.78f), y1 = tall * (k == 0 ? 0.46f : k == 1 ? 0.78f : 1f), w = wide * (1f - k * 0.25f);
                    Worn(pen, stone, 0.2f).Tube(foot + new Vector3(0f, y0, 0f), foot + new Vector3(0f, y1, 0f), w, w * 0.86f, 8, false);
                    pen.Paint(Brass).Ring(foot + new Vector3(0f, y1, 0f), w * 0.7f, w * 0.98f, 0.35f, 12);
                    for (int l = 0; l < 4; l++) pen.Shine(light).Box(foot + new Vector3(pen.Next(-0.55f, 0.55f) * w, Mathf.Lerp(y0, y1, pen.Next(0.12f, 0.88f)), w * 0.92f), new Vector3(0.45f, 1.5f, 0.5f));
                }
                pen.Paint(Pen.Shade(stone, 0.7f)).Tube(foot + new Vector3(0f, tall, 0f), foot + new Vector3(0f, tall * 1.22f, 0f), wide * 0.36f, 0.05f, 8, false);
            }
        }

        // ------------------------------------------------------------ Haeca

        /// <summary>The king's terrace, high over the city. The city is at +z. On a bad evening there are red lights down there.</summary>
        static void DrawTerrace(Pen pen, bool red)
        {
            Plates(pen, Ochre, -7.8f, 7.8f, -9.1f, 6.5f, 1.3f);
            Worn(pen, Pen.Shade(Ochre, 0.6f), 0.05f).Box(0f, -3.2f, -1.3f, 16.4f, 6.2f, 16.4f);
            pen.Paint(Pen.Shade(Bronze_, 0.8f)).Ring(new Vector3(0f, 0.012f, 1.2f), 2.55f, 2.75f, 0.02f, 40).Ring(new Vector3(0f, 0.012f, 1.2f), 1.5f, 1.6f, 0.02f, 32);
            // The wall at the edge comes up to the hip
            for (int i = 0; i < 13; i++)
            {
                float x = (i - 6) * 1.25f;
                Worn(pen, Ochre, 0.10f).Box(x, 0.36f, 6.45f, 0.34f, 0.72f, 0.34f, 0.8f);
                pen.Paint(Bronze_).Tube(new Vector3(x, 0.70f, 6.45f), new Vector3(x, 0.80f, 6.45f), 0.20f, 0.16f, 8);
            }
            Worn(pen, Ochre, 0.05f).Box(0f, 0.80f, 6.45f, 16f, 0.16f, 0.5f).Box(0f, 0.08f, 6.45f, 16f, 0.16f, 0.5f);
            for (int s = -1; s <= 1; s += 2)
            {
                Worn(pen, Ochre, 0.06f).Tube(new Vector3(s * 5.4f, 0f, 6.0f), new Vector3(s * 5.4f, 1.7f, 6.0f), 0.36f, 0.26f, 8);
                pen.Paint(Bronze_).Tube(new Vector3(s * 5.4f, 1.7f, 6.0f), new Vector3(s * 5.4f, 2.0f, 6.0f), 0.24f, 0.52f, 12);
                Fire(pen, new Vector3(s * 5.4f, 1.95f, 6.0f), 0.42f);
                for (int k = 0; k < 2; k++) Standard(pen, new Vector3(s * 7.3f, 0f, 3.4f - k * 5.4f), s * -90f, Sable, Pen.Shade(Gold, 1.4f), 6.2f);
                for (int k = 0; k < 5; k++) Muster(pen, Army.Grob, new Vector3(s * 6.1f, 0f, 4.4f - k * 2.3f), s * -90f, 1.0f, 1.04f, "StandA", "weapon.spear.gold");
            }
            // His seat
            for (int k = 0; k < 3; k++) Worn(pen, Pen.Shade(Ochre, 0.8f), 0.05f).Box(0f, 0.12f + k * 0.24f, -7.2f - k * 0.3f, 6.2f - k * 1.1f, 0.24f, 3.6f - k * 0.6f);
            pen.At(new Vector3(0f, 0.72f, -7.9f));
            Worn(pen, Sable, 0.05f).Box(0f, 0.36f, 0f, 1.5f, 0.72f, 1.2f).Box(0f, 1.7f, -0.55f, 1.5f, 2.6f, 0.24f, 0.86f);
            pen.Paint(Gold).Box(0f, 0.74f, 0f, 1.2f, 0.06f, 1.1f).Box(0f, 3.02f, -0.55f, 1.3f, 0.12f, 0.3f);
            for (int k = -4; k <= 4; k++) pen.Tube(new Vector3(k * 0.15f, 3.05f, -0.55f), new Vector3(k * 0.18f, 3.95f - Mathf.Abs(k) * 0.10f, -0.55f), 0.06f, 0.006f, 5, false);
            pen.At(Vector3.zero);
            City(pen, new Vector3(0f, -44f, 26f), red);
            if (!red) return;
            for (int i = 0; i < 5; i++) Fire(pen, new Vector3(-40f + i * 19f + pen.Next(-4f, 4f), -17f + pen.Next(-3f, 3f), 52f + (i % 2) * 14f), 5.4f);
        }

        /// <summary>Nine hundred towers, and not one of them leans. This is as many of them as anybody will count. It lies at +z of the place.</summary>
        static void City(Pen pen, Vector3 at, bool red)
        {
            var stone = red ? Pen.Shade(Ochre, 0.55f) : Pen.Shade(Ochre, 0.9f);
            pen.Paint(Pen.Shade(stone, 0.5f)).Box(at + new Vector3(0f, -1f, 80f), new Vector3(420f, 2f, 230f));
            for (int i = 0; i < 92; i++)
            {
                float z = 4f + i * 1.45f + pen.Next(-3f, 3f), x = pen.Next(-1f, 1f) * (30f + z * 0.95f), tall = pen.Next(22f, 44f) + z * 0.16f, wide = pen.Next(2.8f, 5.6f);
                // The avenue, straight to the middle of it
                if (Mathf.Abs(x) < 7f + wide) x = Mathf.Sign(x) * (7f + wide + pen.Next(0f, 6f));
                bool theirs = red && i % 3 == 0;
                Storeys(pen, at + new Vector3(x, 0f, z), wide, tall, stone, theirs ? Alarm : Lantern, theirs ? 1f : 0.85f);
            }
            // The one with the great gear, which he was proudest of
            var great = at + new Vector3(0f, 0f, 118f);
            Storeys(pen, great, 12f, 104f, Pen.Shade(stone, 1.1f), Signal, 1f);
            for (int s = -1; s <= 1; s += 2) Storeys(pen, great + new Vector3(s * 19f, 0f, -6f), 6.4f, 70f, stone, Lantern, 0.9f);
            pen.At(great + new Vector3(0f, 58f, -11.5f));
            var (origin, right, up, forward) = pen.Frame;
            pen.On(origin, right, forward, -up);
            pen.Paint(Bronze_).Ring(Vector3.zero, 9.6f, 12.4f, 1.4f, 32).Ring(Vector3.zero, 1.6f, 3.4f, 1.6f, 16);
            for (int i = 0; i < 16; i++)
            {
                float a = i / 16f * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                pen.Paint(Bronze_).Tube(way * 12.2f, way * 14.4f, 1.3f, 0.95f, 4);
                if (i % 4 == 0) pen.Tube(way * 3f, way * 10f, 0.7f, 0.7f, 6, false);
            }
            pen.At(Vector3.zero);
            // What drives by between them
            for (int i = 0; i < 40; i++) pen.Shine(red && i % 2 == 0 ? Alarm : i % 3 == 0 ? Signal : Lantern).Box(at + new Vector3(pen.Next(-3.4f, 3.4f), 0.6f, 8f + i * 2.8f), new Vector3(0.7f, 0.5f, 1.5f));
        }

        // ------------------------------------------------------------ the king's arsenal

        /// <summary>
        /// A yard at the edge of Haeca, on the day of the uprising. At -z is the wall of the king's arsenal with the panel in it, and behind
        /// that the missiles. At +z the workers' barricade and the city.
        /// </summary>
        static void DrawArsenal(Pen pen)
        {
            Plates(pen, Rust, -20.8f, 20.8f, -20.8f, 20.8f, 2.6f);
            pen.Paint(Pen.Shade(Rust, 0.4f)).Box(0f, -0.30f, 0f, 420f, 0.2f, 420f);

            // The wall, as thick as a house, and the panel
            for (int s = -1; s <= 1; s += 2)
            {
                Worn(pen, Slag, 0.06f).Box(s * 7.4f, 2.6f, -8.4f, 10.4f, 5.4f, 4.4f, 0.90f);
                Worn(pen, Iron, 0.08f).Box(s * 2.55f, 2.3f, -6.3f, 0.7f, 4.6f, 1.2f, 0.9f);
                for (int k = 0; k < 4; k++) pen.Paint(k % 2 == 0 ? new Color(0.86f, 0.62f, 0.10f) : Sable).Box(s * (3.6f + k * 0.62f), 0.55f, -6.16f, 0.6f, 0.34f, 0.06f);
                pen.Shine(Alarm).Dome(new Vector3(s * 2.55f, 4.72f, -6.2f), new Vector3(0.22f, 0.30f, 0.22f), 0f, 1f, 10, 4);
            }
            Worn(pen, Slag, 0.04f).Box(0f, 2.6f, -7.6f, 5.0f, 5.2f, 3.0f, 0.96f);
            // A door behind it that nobody has opened for a billion years
            pen.Paint(Pen.Shade(Iron, 0.7f)).Box(0f, 2.0f, -6.12f, 3.9f, 3.9f, 0.16f);
            for (int k = 0; k < 5; k++) pen.Paint(Pen.Shade(Iron, 0.5f)).Box(0f, 0.55f + k * 0.76f, -6.02f, 3.7f, 0.07f, 0.05f);
            var b = ButtonAt;
            Worn(pen, Iron, 0.04f).Box(b.x, 0.68f, b.z - 0.22f, 0.46f, 1.36f, 0.30f, 0.86f);
            pen.Paint(Pen.Shade(Iron, 1.5f)).Box(b.x, b.y, b.z - 0.18f, 0.66f, 0.66f, 0.16f);
            pen.Paint(new Color(0.86f, 0.62f, 0.10f)).Box(b.x, b.y, b.z - 0.095f, 0.56f, 0.56f, 0.02f);
            pen.Paint(Sable).Box(b.x, b.y, b.z - 0.083f, 0.44f, 0.44f, 0.02f);
            for (int s = -1; s <= 1; s += 2) pen.Shine(Signal).Box(b.x + s * 0.21f, b.y + 0.36f, b.z - 0.10f, 0.05f, 0.05f, 0.04f);
            // The gold crown over it says whose it is
            pen.Paint(Gold).Box(b.x, b.y + 0.52f, b.z - 0.16f, 0.36f, 0.06f, 0.06f);
            for (int k = -4; k <= 4; k++) pen.Tube(new Vector3(b.x + k * 0.04f, b.y + 0.54f, b.z - 0.16f), new Vector3(b.x + k * 0.047f, b.y + 0.76f - Mathf.Abs(k) * 0.025f, b.z - 0.16f), 0.016f, 0.002f, 4, false);

            // The wells they stand in
            foreach (var at in Silos)
            {
                Worn(pen, Slag, 0.1f).Tube(new Vector3(at.x, -0.4f, at.z), new Vector3(at.x, 3.4f, at.z), 5.4f, 4.4f, 14, false);
                pen.Paint(Brass).Ring(new Vector3(at.x, 3.35f, at.z), 2.9f, 4.6f, 0.5f, 20);
                for (int k = 0; k < 4; k++) { float a = k * Mathf.PI * 0.5f + 0.7f; Worn(pen, Iron, 0.1f).Tube(new Vector3(at.x + Mathf.Cos(a) * 4.4f, 0f, at.z + Mathf.Sin(a) * 4.4f), new Vector3(at.x + Mathf.Cos(a) * 3.7f, 17f, at.z + Mathf.Sin(a) * 3.7f), 0.30f, 0.18f, 6); }
            }

            // Whoever came out to see it done
            for (int s = -1; s <= 1; s += 2)
                for (int row = 0; row < 3; row++)
                    for (int i = 0; i < 5; i++)
                    {
                        float x = s * (6.0f + row * 1.8f), z = -3.6f + i * 2.0f + (row & 1);
                        Muster(pen, Army.Haecan, new Vector3(x, 0f, z), s * -90f + pen.Next(-14f, 14f), 0.95f, 1.04f, (i + row) % 3 == 0 ? "StandB" : "StandA", i % 2 == 0 ? "weapon.spear.metal" : "");
                    }

            // The barricade of the Republic, which was too late
            for (int i = 0; i < 13; i++)
            {
                float x = (i - 6) * 1.8f + pen.Next(-0.2f, 0.2f);
                if (Mathf.Abs(x) < 2.6f) continue;
                Worn(pen, Ochre, 0.3f).Box(x, pen.Next(0.42f, 0.7f), 11.4f + pen.Next(-0.3f, 0.3f), 1.7f, pen.Next(0.95f, 1.5f), 0.9f, 0.86f);
                pen.Paint(Pen.Shade(Iron, 1.2f)).Tube(new Vector3(x - 0.7f, 0.2f, 10.7f), new Vector3(x + 0.5f, 1.8f, 11.7f), 0.07f, 0.07f, 6);
            }
            foreach (var (x, z, turn, lean) in new[] { (-8.8f, 11.8f, 160f, 0.5f), (-4.2f, 12.2f, 186f, -0.2f), (4.8f, 12.0f, 172f, 0.3f), (9.6f, 11.6f, 195f, -0.5f) }) Colours(pen, new Vector3(x, 0.3f, z), turn, 5.2f, lean);
            foreach (var (x, y, z, r, turn) in new[] { (-12.6f, 2.0f, 14f, 2.9f, 18f), (13.4f, 1.6f, 13.6f, 2.5f, -24f) }) Gear(pen, new Vector3(x, y, z), r, turn);
            for (int s = -1; s <= 1; s += 2) Fire(pen, new Vector3(s * 7.4f, 0f, 9.4f), 0.9f);
            City(pen, new Vector3(0f, -3f, 26f), true);
        }

        // ------------------------------------------------------------ what came of it

        /// <summary>A hill a long way from Haeca, from which all of it can be seen at once.</summary>
        static void DrawFallout(Pen pen)
        {
            float High(float x, float z)
            {
                float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 9f) / 40f);
                return -7f * far + far * (1.6f * Mathf.Sin(x * 0.07f + 1f) * Mathf.Cos(z * 0.06f));
            }
            Ground(pen, Pen.Shade(Rust, 0.9f), High, 4f, 30, 0.16f);
            for (int i = 0; i < 40; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(5f, 44f), size = pen.Next(0.3f, 1.4f);
                var at = new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                if (Mathf.Abs(at.x) < 2.2f) continue;
                at.y = High(at.x, at.z);
                Worn(pen, Pen.Shade(Rust, 0.7f), 0.2f).Boulder(at, new Vector3(size * 1.5f, size, size * 1.2f), 0.24f);
            }
            for (int i = 0; i < 74; i++)
            {
                float x = pen.Next(-1f, 1f) * 92f, z = 88f + pen.Next(0f, 60f), tall = pen.Next(12f, 30f) * (1.25f - Mathf.Abs(x) / 150f);
                Storeys(pen, new Vector3(x, -8f, z), pen.Next(1.9f, 3.8f), tall, Pen.Shade(Ochre, 0.62f), Lantern, 0.9f);
            }
            Storeys(pen, new Vector3(4f, -8f, 128f), 7f, 62f, Pen.Shade(Ochre, 0.7f), Signal, 1f);
        }

        /// <summary>The avenue of Haeca, afterwards. It has been snowing for a long time, and it is not snow.</summary>
        static void DrawAshes(Pen pen)
        {
            Color snow = Items.Hex(0x9AA2AA), stone = Items.Hex(0x4A4C50);
            float High(float x, float z)
            {
                float side = Mathf.Clamp01((Mathf.Abs(x) - 3.4f) / 7f);
                return side * (0.75f + 0.5f * Mathf.Sin(x * 0.5f + z * 0.23f)) + 0.05f * Mathf.Sin(z * 0.9f + x);
            }
            Ground(pen, snow, High, 2f, 34, 0.06f);
            for (int i = 0; i < 44; i++)
            {
                int s = i % 2 == 0 ? -1 : 1;
                float z = -26f + i * 3.6f, x = s * pen.Next(12.5f, 34f), wide = pen.Next(2.8f, 5.2f);
                Storeys(pen, new Vector3(x, -1f, z), wide, pen.Next(24f, 54f), stone, Lantern, 0f, i % 3 != 2);
                // It lies on whatever still stands
                pen.Paint(Pen.Shade(snow, pen.Next(0.85f, 1f))).Dome(new Vector3(x, -0.8f, z), new Vector3(wide * 1.9f, pen.Next(1.4f, 3f), wide * 1.9f), 0f, 1f, 12, 4);
            }
            // The great gear has come down, and lies across the end of the street
            Gear(pen, new Vector3(-3f, 5.2f, 58f), 13f, 14f);
            Storeys(pen, new Vector3(6f, -1f, 84f), 12f, 90f, stone, Lantern, 0f, true);
            foreach (var (x, z, turn, lean) in new[] { (-4.6f, 6.5f, 150f, 0.9f), (5.2f, 13f, 200f, -1.1f) })
            {
                pen.At(new Vector3(x, 0.2f, z), turn);
                pen.Paint(Sable).Tube(Vector3.zero, new Vector3(lean, 3.8f, 0f), 0.05f, 0.035f, 6);
                for (int i = 0; i < 3; i++) Worn(pen, Pen.Shade(Flag_, 0.55f), 0.2f).Box(new Vector3(lean * 0.9f + 0.2f + i * 0.22f, 3.2f - i * 0.18f, 0.02f * i), new Vector3(0.2f, 0.9f - i * 0.22f, 0.02f));
                pen.At(Vector3.zero);
            }
            // They had been on their way somewhere
            foreach (var (x, z, turn) in new[] { (-3.2f, 4.2f, 20f), (-4.4f, 5.4f, 34f), (3.6f, 7.8f, -30f), (4.8f, 8.4f, -12f), (-2.8f, 12.5f, 8f), (2.6f, 15f, 170f), (-5.2f, 16f, 60f), (5.6f, 19f, -70f), (-1.4f, 22f, 12f), (3.4f, 25f, -8f), (-4.6f, 28f, 25f), (1.2f, 31f, 190f) })
                Muster(pen, Army.Haecan, new Vector3(x, High(x, z) - pen.Next(0.22f, 0.5f), z), turn, 0.96f, 1.03f, z > 14f && turn > 30f ? "StandB" : "StandA", "", true);
            for (int i = 0; i < 46; i++)
            {
                float x = pen.Next(-11f, 11f), z = pen.Next(-14f, 44f), size = pen.Next(0.2f, 0.8f);
                if (Mathf.Abs(x) < 2.4f) continue;
                Worn(pen, i % 3 == 0 ? snow : stone, 0.1f).Boulder(new Vector3(x, High(x, z), z), new Vector3(size * 1.6f, size, size * 1.3f), 0.22f);
            }
        }

        // ------------------------------------------------------------ the ice before Eris

        /// <summary>The camp of the Grob Empire. Far off, at -z, is the Citadel that belongs to the clan of Erisconos.</summary>
        static void DrawCampaign(Pen pen)
        {
            float High(float x, float z)
            {
                float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 16f) / 22f);
                return far * (0.9f + 1.4f * Mathf.Sin(x * 0.13f + 1f) * Mathf.Cos(z * 0.11f)) - 0.02f;
            }
            Ground(pen, Frost, High, 4f, 34, 0.12f);
            var middle = new Vector3(0f, 0f, -104f);
            Lit_(pen, middle, Vector3.up, 6.4f, 74f, Items.Hex(0xBDB2E6), 1f);
            for (int i = 0; i < 6; i++)
            {
                float a = (i + 0.5f) / 6f * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                Lit_(pen, middle + way * 9.5f, way * 0.13f + Vector3.up, 3.5f, 42f + (i % 3) * 5f, Lilac, 0.9f);
            }
            for (int i = 0; i < 46; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(14f, 40f);
                Lit_(pen, middle + new Vector3(Mathf.Sin(a) * r * 1.3f, -0.3f, Mathf.Cos(a) * r * 0.7f), new Vector3(pen.Next(-0.08f, 0.08f), 1f, pen.Next(-0.08f, 0.08f)), pen.Next(0.8f, 2.0f), pen.Next(6f, 20f), Pen.Shade(Lilac, pen.Next(0.6f, 1f)), i % 3 == 0 ? 0.7f : 0f);
            }
            for (int i = 0; i < 96; i++)
            {
                float x = pen.Next(-60f, 60f), z = pen.Next(-60f, 50f);
                if (new Vector2(x, z).magnitude < 14f || Mathf.Abs(x) < 9f && z > 0f && z < 22f) continue;
                pen.Paint(Pen.Shade(Frost, pen.Next(0.6f, 1.15f))).Crystal(new Vector3(x, High(x, z) - 0.2f, z), new Vector3(pen.Next(-0.7f, 0.7f), 1f, pen.Next(-0.7f, 0.7f)).normalized, pen.Next(0.25f, 0.9f), pen.Next(0.8f, 3.2f));
            }
            for (int s = -1; s <= 1; s += 2)
            {
                Walker(pen, new Vector3(s * 8.8f, 0f, 9.6f), 180f - s * 6f, 1f);
                Walker(pen, new Vector3(s * 19f, High(s * 19f, 14f), 14f), 180f - s * 12f, 1.3f);
                for (int k = 0; k < 3; k++) Standard(pen, new Vector3(s * (4.4f + k * 4.4f), 0f, 13.6f), 180f, Sable, Pen.Shade(Gold, 1.4f), 6.4f);
                // Those who went first
                Walker(pen, new Vector3(s * 13f, 0f, -11f - s * 3f), 180f + s * 24f, 1f, true);
            }
            Ranks(pen, Army.Grob, -6.2f, 6.4f, 8.6f, 2.3f, 4, 1.75f, 180f, Forged);
            Ranks(pen, Army.Erisian, -13f, 13f, -20f, -2.3f, 3, 1.9f, 0f, new[] { "weapon.spear.lunar", "weapon.spear.lunar", "weapon.sword.lunar" }, High);
        }

        // ------------------------------------------------------------ Steca, for the last time

        /// <summary>What the Collective made of Steca, and those who have come for it: the Chompy of Shakhak, and Eris beside them.</summary>
        static void DrawCollective(Pen pen)
        {
            Steca(pen, 0.26f);
            // Two hundred million years of work, behind them at +z
            for (int i = 0; i < 24; i++)
            {
                float a = (i - 11.5f) * 0.125f, r = 50f + pen.Next(0f, 36f), tall = i == 12 ? 58f : pen.Next(14f, 34f), wide = i == 12 ? 8f : pen.Next(2.8f, 5.4f);
                var foot = new Vector3(Mathf.Sin(a) * r, -2.5f, Mathf.Cos(a) * r);
                Storeys(pen, foot, wide, tall, Items.Hex(0x3A3640), Signal, i % 4 == 0 ? 0f : 0.9f, i % 4 == 0);
                if (i % 4 == 0) Fire(pen, foot + new Vector3(0f, tall * 0.62f, -1f), wide * 0.6f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                Gear(pen, new Vector3(s * 23f, 5f, 24f), 8f, 180f - s * 28f);
                Walker(pen, new Vector3(s * 8.6f, 0f, 10f), 180f - s * 6f, 1f);
                Walker(pen, new Vector3(s * 17f, Plain(s * 17f, 15f), 15f), 180f - s * 12f, 1.25f, s > 0);
                for (int k = 0; k < 2; k++) Standard(pen, new Vector3(s * (4.4f + k * 5.4f), 0f, 14.6f), 180f, Items.Hex(0x1C2A24), Signal, 6.4f);
                for (int k = 0; k < 3; k++) Standard(pen, new Vector3(s * (3.6f + k * 4.4f), 0f, -9.8f - k * 0.5f), 0f, s < 0 ? Purple : Items.Hex(0x2C4A86), s < 0 ? Pen.Shade(Gold, 1.4f) : Cold, 6.8f);
            }
            Ranks(pen, Army.Grob, -6.2f, 6.4f, 8.8f, 2.3f, 4, 1.8f, 180f, Forged, Plain);
            Ranks(pen, Army.Chompy, -15f, -1.6f, -10.6f, -2.3f, 3, 1.8f, 0f, new[] { "weapon.sword.service", "weapon.spear.metal" }, Plain);
            Ranks(pen, Army.Erisian, 1.6f, 15f, -10.6f, -2.3f, 3, 1.8f, 0f, new[] { "weapon.spear.lunar" }, Plain);
            // The ships that brought them
            foreach (var (x, y, z, size, turn) in new[] { (-34f, 34f, -92f, 1.5f, 24f), (6f, 48f, -128f, 2.2f, 4f), (44f, 30f, -100f, 1.4f, -28f), (-74f, 44f, -130f, 1.6f, 34f), (86f, 52f, -136f, 1.7f, -36f) }) Cruiser(pen, new Vector3(x, y, z), turn, size);
        }

        /// <summary>A ship of the Chompy Empire that was not yet one.</summary>
        static void Cruiser(Pen pen, Vector3 at, float turn, float size)
        {
            pen.At(at, turn);
            float s = size;
            Worn(pen, Items.Hex(0x3C3650), 0.06f).Box(new Vector3(0f, 0f, 0f), new Vector3(5.2f, 2.2f, 17f) * s, 0.72f).Tube(new Vector3(0f, 0f, 8f) * s, new Vector3(0f, -0.4f, 15f) * s, 2.3f * s, 0.3f * s, 7);
            Worn(pen, Items.Hex(0x4A4362), 0.06f).Box(new Vector3(0f, 1.8f, -3f) * s, new Vector3(2.6f, 1.8f, 6f) * s, 0.7f);
            for (int k = -1; k <= 1; k += 2)
            {
                Worn(pen, Items.Hex(0x33304A), 0.06f).Box(new Vector3(k * 5.0f, -0.3f, -3.4f) * s, new Vector3(6.0f, 0.5f, 6.4f) * s, 0.6f);
                pen.Shine(new Color(0.66f, 0.42f, 1f)).Tube(new Vector3(k * 1.5f, 0f, -8.5f) * s, new Vector3(k * 1.5f, 0f, -9.6f) * s, 0.85f * s, 0.6f * s, 10);
                pen.Shine(new Color(1f, 0.80f, 0.42f)).Box(new Vector3(k * 2.45f, 0.2f, 1f) * s, new Vector3(0.12f, 0.18f, 12f) * s);
            }
            pen.At(Vector3.zero);
        }
    }

    /// <summary>
    /// The king's missiles: how they stand in the arsenal, how they rise out of it, and the clouds that stand over Haeca afterwards. The
    /// button is here as well, because it moves.
    /// </summary>
    public class Reckoning : MonoBehaviour
    {
        class Missile { public Transform body, flame; public Vector3 foot; public float gone = Still, wait, lean; }
        class Cloud { public Transform all, stem, cap; public Streak ring; public Vector3 at; public float gone = Still, wait, size; }

        /// <summary>For what has not been set off.</summary>
        const float Still = -99f;

        readonly List<Missile> missiles = new List<Missile>();
        readonly List<Cloud> clouds = new List<Cloud>();
        Transform button;
        Motes smoke;
        float pressed = -1f;

        public static Reckoning Begin(Transform root, bool arsenal)
        {
            var r = new GameObject("What the king kept").AddComponent<Reckoning>();
            r.transform.SetParent(root, false);
            if (arsenal) r.Arm(); else r.Gather();
            return r;
        }

        static Transform Part(Transform under, string name, System.Action<Pen> draw)
        {
            var o = new GameObject(name).transform;
            o.SetParent(under, false);
            var pen = new Pen().Seed(name.Length * 57);
            draw(pen);
            Shown.Under(o, pen, name, false);
            return o;
        }

        void Arm()
        {
            smoke = Motes.Begin(transform, new Color(1f, 0.56f, 0.26f), 900, "Exhaust");
            button = Part(transform, "The button", pen =>
            {
                // It looks along +z, at whoever is about to do it
                pen.Paint(new Color(0.30f, 0.30f, 0.32f)).Tube(new Vector3(0f, 0f, -0.08f), new Vector3(0f, 0f, -0.03f), 0.17f, 0.16f, 24);
                pen.Shine(new Color(0.92f, 0.035f, 0.02f)).Tube(new Vector3(0f, 0f, -0.04f), new Vector3(0f, 0f, 0.045f), 0.125f, 0.115f, 24);
            });
            button.localPosition = NightmareSets.ButtonAt;
            for (int i = 0; i < NightmareSets.Silos.Length; i++)
            {
                var m = new Missile { foot = NightmareSets.Silos[i], wait = i * 0.34f, lean = (i % 3 - 1) * 2.4f };
                m.body = Part(transform, "Missile", pen =>
                {
                    pen.Paint(new Color(0.62f, 0.60f, 0.58f)).Tube(new Vector3(0f, 1f, 0f), new Vector3(0f, 10.5f, 0f), 1.05f, 1.05f, 14, false).Tube(new Vector3(0f, 10.5f, 0f), new Vector3(0f, 14f, 0f), 1.05f, 0.05f, 14, false);
                    pen.Paint(new Color(0.60f, 0.08f, 0.07f)).Ring(new Vector3(0f, 10.1f, 0f), 0.9f, 1.10f, 0.7f, 14).Ring(new Vector3(0f, 3.0f, 0f), 0.9f, 1.10f, 0.5f, 14);
                    pen.Paint(new Color(0.20f, 0.19f, 0.21f)).Tube(new Vector3(0f, 0.1f, 0f), new Vector3(0f, 1f, 0f), 0.62f, 0.95f, 12);
                    for (int k = 0; k < 4; k++)
                    {
                        float a = k * Mathf.PI * 0.5f;
                        var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                        pen.Box(way * 1.5f + new Vector3(0f, 1.9f, 0f), new Vector3(Mathf.Abs(way.x) * 1.2f + 0.12f, 2.1f, Mathf.Abs(way.z) * 1.2f + 0.12f), 0.55f);
                    }
                });
                m.body.localPosition = m.foot;
                m.body.localScale = Vector3.one * 1.5f;
                m.flame = Part(m.body, "Flame", pen =>
                {
                    pen.Shine(new Color(1f, 0.50f, 0.14f)).Tube(new Vector3(0f, 0.2f, 0f), new Vector3(0f, -7f, 0f), 0.95f, 0.04f, 10, false);
                    pen.Shine(new Color(1f, 0.92f, 0.70f)).Tube(new Vector3(0f, 0.25f, 0f), new Vector3(0f, -3.6f, 0f), 0.98f, 0.04f, 10, false);
                });
                m.flame.gameObject.SetActive(false);
                missiles.Add(m);
            }
        }

        void Gather()
        {
            for (int i = 0; i < NightmareSets.Clouds.Length; i++)
            {
                var c = new Cloud { at = NightmareSets.Clouds[i], wait = i * 0.85f, size = i == 0 ? 1.45f : 1.0f };
                c.all = new GameObject("Cloud").transform;
                c.all.SetParent(transform, false);
                c.all.localPosition = c.at;
                Color hot = new Color(1f, 0.52f, 0.16f), warm = new Color(0.80f, 0.24f, 0.07f), smokes = new Color(0.66f, 0.40f, 0.28f);
                c.stem = Part(c.all, "Stem", pen =>
                {
                    pen.Shine(warm).Tube(Vector3.zero, new Vector3(0f, 46f, 0f), 6.4f, 4.6f, 14, false);
                    for (int k = 0; k < 26; k++)
                    {
                        float a = k * 2.4f, y = k * 1.75f, r = 6.0f - y * 0.03f;
                        pen.Paint(Pen.Shade(smokes, pen.Next(0.8f, 1.25f))).Boulder(new Vector3(Mathf.Cos(a) * r, y - 2f, Mathf.Sin(a) * r), Vector3.one * pen.Next(4.2f, 7f), 0.18f, 0.14f);
                    }
                    for (int k = 0; k < 18; k++)
                    {
                        float a = k / 18f * Mathf.PI * 2f, r = pen.Next(13f, 19f);
                        pen.Paint(Pen.Shade(smokes, pen.Next(0.6f, 0.95f))).Boulder(new Vector3(Mathf.Cos(a) * r, -2.4f, Mathf.Sin(a) * r), new Vector3(pen.Next(9f, 14f), pen.Next(5f, 9f), pen.Next(9f, 14f)), 0.18f, 0.14f);
                    }
                });
                c.cap = Part(c.all, "Cap", pen =>
                {
                    pen.Shine(hot).Dome(new Vector3(0f, 1f, 0f), new Vector3(17.5f, 9.5f, 17.5f), -1f, 0.25f, 22, 6);
                    for (int ring = 0; ring < 4; ring++)
                    {
                        int n = 20 - ring * 5;
                        for (int k = 0; k < n; k++)
                        {
                            float a = (k + ring * 0.5f) / n * Mathf.PI * 2f, r = 18.5f - ring * 5.2f, y = 1.6f + ring * 4.3f;
                            pen.Paint(Pen.Shade(smokes, pen.Next(0.85f, 1.35f))).Boulder(new Vector3(Mathf.Cos(a) * r, y - 4f, Mathf.Sin(a) * r), new Vector3(pen.Next(9f, 12f), pen.Next(8f, 11f), pen.Next(9f, 12f)), 0.16f, 0.14f);
                        }
                    }
                    pen.Paint(smokes).Boulder(new Vector3(0f, 12f, 0f), new Vector3(16f, 9f, 16f), 0.14f, 0.12f);
                });
                c.ring = Streak.Begin(transform, new Color(1f, 0.72f, 0.42f), Streak.Kind.Wave, "Shock");
                c.ring.Hide();
                c.all.gameObject.SetActive(false);
                clouds.Add(c);
            }
        }

        public void Press() => pressed = 0f;
        public void Launch() { foreach (var m in missiles) { m.gone = -m.wait; m.flame.gameObject.SetActive(false); } }
        public void Burst() { foreach (var c in clouds) c.gone = -c.wait; }

        /// <summary>Everything stands as it stood. A shot that comes after another in the same place begins with it.</summary>
        public void Rest()
        {
            foreach (var m in missiles) { m.gone = Still; m.body.gameObject.SetActive(true); m.body.localPosition = m.foot; m.flame.gameObject.SetActive(false); }
            foreach (var c in clouds) { c.gone = Still; c.all.gameObject.SetActive(false); c.ring.Hide(); }
            smoke?.Quench();
        }

        void OnEnable() => Rest();

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (pressed >= 0f && button != null)
            {
                pressed += dt;
                button.localPosition = NightmareSets.ButtonAt - new Vector3(0f, 0f, 0.055f * Mathf.Clamp01(pressed / 0.08f));
            }
            foreach (var m in missiles)
            {
                if (m.gone <= Still) continue;
                float was = m.gone;
                m.gone += dt;
                if (m.gone < 0f) continue;
                if (was < 0f) { m.flame.gameObject.SetActive(true); smoke.Burst(m.foot + new Vector3(0f, 2f, 0f), 60, 9f, 2.0f, 0.42f, 2.4f); }
                // They hang there for a moment before they go.
                float t = m.gone, up = t < 0.8f ? t * t * 1.4f : 0.9f + 2.24f * (t - 0.8f) + 4.6f * (t - 0.8f) * (t - 0.8f);
                m.body.localPosition = m.foot + new Vector3(Mathf.Sin(m.lean * Mathf.Deg2Rad) * -up, up, 0f);
                m.body.localRotation = Quaternion.Euler(0f, 0f, m.lean * Mathf.Clamp01(t));
                m.flame.localScale = new Vector3(1f, 0.8f + 0.3f * Mathf.Sin(t * 47f + m.wait * 9f), 1f);
                if (up < 90f) smoke.Burst(m.body.localPosition + new Vector3(0f, -3.4f, 0f), 3, 2.4f, 1.9f, 0.34f, 0.9f);
                else if (up > 260f) m.body.gameObject.SetActive(false);
            }
            foreach (var c in clouds)
            {
                if (c.gone <= Still) continue;
                c.gone += dt;
                if (c.gone < 0f) continue;
                c.all.gameObject.SetActive(true);
                float t = c.gone, k = 1f - Mathf.Exp(-t * 0.80f), wide = 1f - Mathf.Exp(-t * 1.0f);
                c.stem.localScale = new Vector3(0.35f + 0.65f * wide, 0.10f + 0.90f * k, 0.35f + 0.65f * wide) * c.size;
                c.cap.localPosition = new Vector3(0f, (5f + 45f * k) * c.size, 0f);
                c.cap.localScale = new Vector3(0.18f + 0.86f * wide, 0.22f + 0.80f * k, 0.18f + 0.86f * wide) * c.size;
                c.cap.localRotation = Quaternion.Euler(0f, t * 3f, 0f);
                if (t < 3.2f) c.ring.Flat(c.at + new Vector3(0f, 5f, 0f), 260f * c.size * Mathf.Sqrt(t / 3.2f), 0f, 1.5f * (1f - t / 3.2f)); else c.ring.Hide();
            }
        }
    }

    /// <summary>
    /// The stars of Shakhak: they come down out of an evening sky, one after the other, and where they land the ground breaks. His
    /// descendants still fight with them.
    /// </summary>
    public class Starfall : MonoBehaviour
    {
        class Star { public Streak tail, head; public Vector3 from, to; public float gone = 9f; }

        const float Falls = 0.42f;
        readonly Star[] stars = new Star[9];
        System.Action<Vector3> lands;
        Vector3 around;
        float left, next, wide;
        int turn;

        public static Starfall Begin(Transform parent, Color colour, System.Action<Vector3> lands)
        {
            var s = new GameObject("The stars of Shakhak").AddComponent<Starfall>();
            s.transform.SetParent(parent, false);
            s.lands = lands;
            for (int i = 0; i < s.stars.Length; i++)
                s.stars[i] = new Star { tail = Streak.Begin(s.transform, colour, Streak.Kind.Stripe, "Tail of a star"), head = Streak.Begin(s.transform, Color.white, Streak.Kind.Ball, "Star") };
            s.End();
            return s;
        }

        /// <summary>For so many seconds, in a ring around a spot. Never on it: whoever stands there is meant to see them.</summary>
        public void Fall(Vector3 where, float seconds, float far) { around = where; left = seconds; wide = far; next = 0f; }

        public void End()
        {
            left = 0f;
            foreach (var s in stars) { s.gone = 9f; s.tail.Hide(); s.head.Hide(); }
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (left > 0f)
            {
                left -= dt;
                if ((next -= dt) <= 0f)
                {
                    next = Random.Range(0.13f, 0.24f);
                    var s = stars[turn++ % stars.Length];
                    float a = Random.value * Mathf.PI * 2f, r = wide * Random.Range(0.45f, 1f);
                    s.to = new Vector3(around.x + Mathf.Sin(a) * r, 0.05f, around.z + Mathf.Cos(a) * r);
                    s.from = s.to + new Vector3(Random.Range(-14f, -8f), 46f, Random.Range(-24f, -14f));
                    s.gone = 0f;
                }
            }
            foreach (var s in stars)
            {
                if (s.gone > 1f) continue;
                float was = s.gone;
                s.gone += dt / Falls;
                if (s.gone < 1f)
                {
                    var at = Vector3.Lerp(s.from, s.to, s.gone);
                    s.tail.Between(at + (s.from - s.to).normalized * 13f, at, 0.8f, 2.6f);
                    s.head.Around(at, 1.7f, 3.4f);
                    continue;
                }
                s.gone = 9f;
                s.tail.Hide(); s.head.Hide();
                if (was < 1f) lands(s.to);
            }
        }
    }
}
