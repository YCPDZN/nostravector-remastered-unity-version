using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The places of the Conqrix nightmare: Steca three times over. First as it was under the tribes, with their lodges and fires; then
    /// with the rift open and Obsidnia's own soldiers on both sides of it; and then as the heart of an empire, where the tribes kneel.
    /// The tribes are at +z, and whoever comes for them is at -z.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string Tribes = "tribes", Landed = "landed", Empire = "empire";

        /// <summary>The hill with Alenia's light on it. Once there is an empire, the light is beside the throne.</summary>
        public static readonly Vector3 LightAt = new Vector3(46f, 9.5f, 57f);
        /// <summary>How high Obsidnia stands over those who kneel, and where the front of it is.</summary>
        public const float DaisTop = 1.2f, DaisAt = -8.6f;

        static readonly Mood
            Free = new Mood
            {
                sky = new Color(0.330f, 0.270f, 0.480f), middle = new Color(0.350f, 0.215f, 0.300f), ground = new Color(0.190f, 0.130f, 0.270f),
                key = new Color(1f, 0.87f, 0.74f), rim = new Color(1f, 0.56f, 0.20f), other = new Color(0.62f, 0.34f, 1f), power = 1.85f, rims = 62f
            },
            Bound = new Mood
            {
                sky = new Color(0.225f, 0.185f, 0.400f), middle = new Color(0.205f, 0.125f, 0.310f), ground = new Color(0.125f, 0.075f, 0.225f),
                key = new Color(0.89f, 0.87f, 1f), rim = new Color(0.62f, 0.28f, 1f), other = new Color(1f, 0.52f, 0.26f), power = 1.75f, rims = 66f
            };

        static readonly Color Hide = Items.Hex(0x6A4A34), Bronze = Items.Hex(0x6E5444), Peak = Items.Hex(0x3E3370), Quartz = new Color(0.90f, 0.42f, 1f), QuartzHeart = new Color(1f, 0.82f, 1f), Amber = new Color(1f, 0.60f, 0.18f);

        static bool DrawTribal(Pen pen, string set)
        {
            if (set == Tribes) DrawTribes(pen, false);
            else if (set == Landed) DrawTribes(pen, true);
            else if (set == Empire) DrawEmpire(pen);
            else return false;
            return true;
        }

        static void Kindle(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            void Drifts(Color colour, string name, int most, Vector3 middle, Vector3 size) => Motes.Begin(root, colour, most, name).Drift(few ? most / 3 : most, new Bounds(middle, size));
            if (set == Tribes || set == Landed)
            {
                Sky(root, (0f, 0x2A2858), (0.5f, 0xC07A5A), (0.53f, 0xA0628A), (0.62f, 0x5A4288), (0.78f, 0x2A2458), (1f, 0x0B0C2C));
                Glow(root, new Color(1f, 0.50f, 0.30f), 26f, 0.40f);
                Drifts(new Color(1f, 0.60f, 0.20f), "Embers", 180, new Vector3(0f, 5f, 12f), new Vector3(34f, 11f, 24f));
                Drifts(Quartz, "Sparks off the crystal", 60, LightAt + new Vector3(0f, 7f, 0f), new Vector3(12f, 16f, 12f));
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 7.4f, 1.8f, 7.6f), Amber, 13f, 24f);
                if (set == Landed) Drifts(NightmareMagic.Dark, "Sparks out of the rift", 110, new Vector3(0f, 3.5f, -9f), new Vector3(22f, 8f, 9f));
            }
            if (set == Empire)
            {
                Sky(root, (0f, 0x14102A), (0.5f, 0x5E3080), (0.53f, 0x4A286E), (0.64f, 0x2A1C4C), (0.8f, 0x161132), (1f, 0x070616));
                Glow(root, new Color(0.56f, 0.20f, 0.95f), 34f, 0.55f);
                Drifts(new Color(0.30f, 0.26f, 0.38f), "Smoke", 300, new Vector3(0f, 6f, 0f), new Vector3(34f, 13f, 34f));
                Drifts(NightmareMagic.Dark, "Sparks", 120, new Vector3(0f, 4f, -4f), new Vector3(30f, 9f, 26f));
                Flicker.Begin(root, new Vector3(1.95f, DaisTop + 2.6f, DaisAt - 0.2f), Quartz, 8f, 16f);
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 6.4f, 2.4f, -5.4f), new Color(0.62f, 0.26f, 1f), 13f, 26f);
            }
        }

        // ------------------------------------------------------------ what all three have

        /// <summary>Flat where they fight, and rolling further out.</summary>
        static float Plain(float x, float z)
        {
            float far = Mathf.Clamp01((new Vector2(x, z).magnitude - 15f) / 32f);
            return far * (1.4f * Mathf.Sin(x * 0.09f + 0.4f) * Mathf.Cos(z * 0.075f) + 0.4f * Mathf.Sin(x * 0.31f + z * 0.17f)) - 0.4f * far;
        }

        /// <summary>One of the red rivers.</summary>
        static void Stream(Pen pen, Func<float, float, float> high, Func<float, Vector2> way, float wide, int steps)
        {
            Vector3 On(int i, float side)
            {
                float t = i / (float)steps;
                Vector2 at = way(t), to = way(t + 0.01f) - at;
                to.Normalize();
                at += new Vector2(-to.y, to.x) * side;
                return new Vector3(at.x, high(at.x, at.y) + 0.07f, at.y);
            }
            for (int i = 0; i < steps; i++)
            {
                float w = wide * (1f + 0.18f * Mathf.Sin(i * 0.9f));
                pen.Paint(Pen.Shade(Bluegrass, 0.42f)).Quad(On(i, -w - 0.5f), On(i, w + 0.5f), On(i + 1, w + 0.5f), On(i + 1, -w - 0.5f)).Quad(On(i + 1, -w - 0.5f), On(i + 1, w + 0.5f), On(i, w + 0.5f), On(i, -w - 0.5f));
                Vector3 up = Vector3.up * 0.04f;
                pen.Shine(Pen.Shade(Reds, 0.48f + 0.08f * (i % 3))).Quad(On(i, -w) + up, On(i, w) + up, On(i + 1, w) + up, On(i + 1, -w) + up).Quad(On(i + 1, -w) + up, On(i + 1, w) + up, On(i, w) + up, On(i, -w) + up);
            }
        }

        /// <summary>Blue grass, in tufts that lean with the wind, and short where they fight.</summary>
        static void Meadow(Pen pen, Func<float, float, float> high, int tufts)
        {
            for (int i = 0; i < tufts; i++)
            {
                float x = pen.Next(-34f, 34f), z = pen.Next(-30f, 34f), tall = pen.Next(0.16f, 0.46f);
                if (Mathf.Abs(x) < 6f && Mathf.Abs(z) < 8f) tall *= 0.4f;
                var foot = new Vector3(x, high(x, z), z);
                pen.Paint(Pen.Shade(Bluegrass, pen.Next(0.8f, 1.7f)));
                for (int k = 0; k < 3; k++)
                {
                    float a = pen.Next(0f, Mathf.PI * 2f);
                    Vector3 side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.05f, tip = foot + new Vector3(0.18f * tall + side.z * 2f, tall, side.x * 2f);
                    pen.Triangle(foot - side, tip, foot + side).Triangle(foot + side, tip, foot - side);
                }
            }
        }

        static void Steca(Pen pen, float worn)
        {
            Ground(pen, Bluegrass, Plain, 4f, 26, worn);
            Stream(pen, Plain, t => new Vector2(-90f + 180f * t, 45f + 4f * Mathf.Sin(t * 8f)), 4.6f, 46);
            Stream(pen, Plain, t => new Vector2(-19f + 4f * Mathf.Sin(t * 7f + 0.6f), 45f - 100f * t), 2.8f, 44);
            Meadow(pen, Plain, 620);
            for (int i = 0; i < 44; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(14f, 46f), size = pen.Next(0.3f, 1.2f);
                var at = new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                at.y = Plain(at.x, at.z);
                pen.Paint(Pen.Shade(Items.Hex(0x3A3560), pen.Next(0.8f, 1.3f))).Boulder(at, new Vector3(size * 1.5f, size, size * 1.2f), 0.24f);
            }
            // Purple mountains, all the way around
            for (int i = 0; i < 30; i++)
            {
                float a = (i + pen.Next(-0.3f, 0.3f)) / 30f * Mathf.PI * 2f, r = 150f + pen.Next(0f, 18f);
                pen.Paint(Pen.Shade(Peak, pen.Next(0.8f, 1.15f))).Boulder(new Vector3(Mathf.Sin(a) * r, -7f, Mathf.Cos(a) * r), new Vector3(pen.Next(30f, 48f), pen.Next(20f, 48f), pen.Next(20f, 30f)), 0.22f, 0.10f);
            }
            // The hill
            pen.Paint(Pen.Shade(Bluegrass, 0.72f)).Boulder(new Vector3(LightAt.x, -1.6f, LightAt.z), new Vector3(46f, 2f * (LightAt.y + 1.5f), 38f), 0.05f, 0.06f);
        }

        /// <summary>A cluster of living crystal that shines by itself, like the one Alenia wears.</summary>
        static void Cluster(Pen pen, Vector3 foot, float size)
        {
            pen.Shine(Quartz);
            for (int i = 0; i < 9; i++)
            {
                float a = i * 2.399f, lean = 0.10f + 0.07f * i;
                pen.Crystal(foot + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * size * 0.16f, new Vector3(Mathf.Cos(a) * lean, 1f, Mathf.Sin(a) * lean).normalized, size * (0.15f - i * 0.008f), size * (1.5f - i * 0.12f));
            }
            pen.Shine(QuartzHeart).Crystal(foot, Vector3.up, size * 0.13f, size * 1.85f);
        }

        // ------------------------------------------------------------ the tribes

        static void DrawTribes(Pen pen, bool landed)
        {
            Steca(pen, 0.14f);
            // Alenia's light, which no night has ever put out
            Cluster(pen, LightAt, 6.2f);
            pen.Shine(Pen.Shade(Quartz, 0.55f)).Tube(LightAt + new Vector3(0f, 9f, 0f), LightAt + new Vector3(0f, 80f, 0f), 0.40f, 0.06f, 6, false);
            for (int i = 0; i < 6; i++)
            {
                float a = i / 6f * Mathf.PI * 2f + 0.3f;
                var foot = LightAt + new Vector3(Mathf.Cos(a) * 6.4f, -1.4f, Mathf.Sin(a) * 5.4f);
                Worn(pen, Peak, 0.2f).Tube(foot, foot + new Vector3(0f, 5.2f, 0f), 0.75f, 0.40f, 5);
                Cluster(pen, foot + new Vector3(0f, 5f, 0f), 0.9f);
            }

            foreach (var (x, z, size, turn) in new[] { (-10.5f, 25f, 1.05f, 160f), (-2.5f, 29.5f, 1.25f, 180f), (7f, 27f, 1f, 195f), (15.5f, 24f, 1.1f, 215f), (-13f, 35f, 1.15f, 170f), (12.5f, 36f, 1.3f, 190f), (3.5f, 38f, 0.95f, 180f) })
                Lodge(pen, new Vector3(x, Plain(x, z) - 0.1f, z), turn, size);
            for (int s = -1; s <= 1; s += 2)
            {
                Totem(pen, new Vector3(s * 5.6f, 0f, 10.4f), 180f, 5.4f);
                Totem(pen, new Vector3(s * 16.5f, Plain(s * 16.5f, 17f), 17f), 180f + s * 12f, 6.6f);
                Pit(pen, new Vector3(s * 7.4f, 0f, 7.6f), 1f);
                Cannon(pen, new Vector3(s * 9.8f, 0f, 9.4f), 180f + s * 7f);
            }
            Pit(pen, new Vector3(2.2f, Plain(2.2f, 22f), 22f), 1.3f);

            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 9; i++)
                {
                    float x = (i - 4) * 2.7f + pen.Next(-0.35f, 0.35f) + (row & 1) * 1.35f, z = 12.6f + row * 2.7f + pen.Next(-0.4f, 0.4f);
                    // Where the totems stand
                    if (row == 0 && Mathf.Abs(Mathf.Abs(x) - 5.6f) < 0.9f) continue;
                    Muster(pen, Army.Tribes, new Vector3(x, Plain(x, z), z), 180f + pen.Next(-12f, 12f), 0.95f, 1.07f, (i + row) % 3 == 1 ? "StandB" : "StandA", (i + row) % 4 == 2 ? "weapon.spear.metal" : "weapon.axe.metal");
                }
            if (!landed) return;

            // He has not brought many. He did not think he would need them.
            for (int s = -1; s <= 1; s += 2)
                for (int row = 0; row < 2; row++)
                    for (int i = 0; i < 4; i++)
                    {
                        float x = s * (4.1f + i * 2.0f + (row & 1)), z = -10.4f - row * 2.3f + i * 0.35f;
                        Muster(pen, Army.Oilkoumene, new Vector3(x, Plain(x, z), z), pen.Next(-5f, 5f), 0.97f, 1.05f, (i + row) % 2 == 0 ? "StandA" : "StandB", i % 2 == 0 ? "weapon.spear.obsidian" : "weapon.sword.obsidian");
                    }
            // The grass is dead where they stepped out
            pen.Paint(Coal).Ring(new Vector3(0f, 0.03f, -9.2f), 0f, 3.4f, 0.05f, 15);
            for (int i = 0; i < 16; i++)
            {
                float a = i / 16f * Mathf.PI * 2f, r = pen.Next(2.6f, 5.2f);
                pen.Shine(Pen.Shade(Violet, 0.8f)).Box(new Vector3(Mathf.Cos(a) * r * 0.8f, 0.05f, -9.2f + Mathf.Sin(a) * r * 0.6f), new Vector3(pen.Next(0.4f, 1.3f), 0.04f, 0.07f));
            }
        }

        /// <summary>A round house of hide between bronze ribs, with a chimney and a fire inside.</summary>
        static void Lodge(Pen pen, Vector3 at, float turn, float size)
        {
            pen.At(at, turn);
            float wide = 3.1f * size, tall = 3.5f * size;
            Worn(pen, Pen.Shade(Bronze, 0.6f), 0.1f).Tube(new Vector3(0f, -0.4f, 0f), new Vector3(0f, 0.55f * size, 0f), wide * 1.05f, wide * 1.02f, 14);
            Worn(pen, Hide, 0.12f).Dome(new Vector3(0f, 0.45f * size, 0f), new Vector3(wide, tall, wide), 0f, 1f, 14, 6);
            for (int i = 0; i < 7; i++)
            {
                float a = (i + 0.5f) / 7f * Mathf.PI * 2f;
                var last = new Vector3(Mathf.Sin(a) * wide * 1.03f, 0.3f * size, Mathf.Cos(a) * wide * 1.03f);
                for (int k = 1; k <= 6; k++)
                {
                    float up = k / 6f * Mathf.PI * 0.5f, r = Mathf.Cos(up) * wide * 1.03f;
                    var next = new Vector3(Mathf.Sin(a) * r, 0.45f * size + Mathf.Sin(up) * tall * 1.02f, Mathf.Cos(a) * r);
                    Worn(pen, Bronze, 0.12f).Tube(last, next, 0.12f * size, 0.10f * size, 6, false);
                    last = next;
                }
            }
            for (int k = 0; k < 2; k++) pen.Paint(Brass).Ring(new Vector3(0f, (1.6f + k * 1.25f) * size, 0f), wide * (0.90f - k * 0.17f), wide * (0.97f - k * 0.17f), 0.14f * size, 22);
            // The way in, and the light behind it
            pen.Shine(Amber).Box(0f, 1.05f * size, wide * 0.93f, 1.05f * size, 1.9f * size, 0.25f * size, 0.8f);
            for (int s = -1; s <= 1; s += 2) Worn(pen, Bronze, 0.1f).Tube(new Vector3(s * 0.78f * size, -0.1f, wide * 1.04f), new Vector3(s * 0.46f * size, 2.35f * size, wide * 0.90f), 0.15f * size, 0.10f * size, 6);
            for (int s = -1; s <= 1; s += 2) pen.Paint(Horn_).Tube(new Vector3(s * 0.2f * size, 2.35f * size, wide * 0.92f), new Vector3(s * 0.95f * size, 3.05f * size, wide * 0.96f), 0.12f * size, 0.01f, 7, false);
            pen.Paint(Iron).Tube(new Vector3(0.7f * size, tall * 0.8f, -0.5f * size), new Vector3(0.7f * size, tall * 1.42f, -0.5f * size), 0.27f * size, 0.24f * size, 9);
            pen.Paint(Brass).Ring(new Vector3(0.7f * size, tall * 1.40f, -0.5f * size), 0.22f * size, 0.34f * size, 0.12f * size, 12);
            pen.Shine(Amber).Ring(new Vector3(0.7f * size, tall * 1.425f, -0.5f * size), 0f, 0.22f * size, 0.02f, 10);
            pen.At(Vector3.zero);
        }

        /// <summary>One for every tribe: a mask of bronze with horns, over the rings of those who came before.</summary>
        static void Totem(Pen pen, Vector3 at, float turn, float tall)
        {
            pen.At(at, turn);
            Worn(pen, Items.Hex(0x4A3426), 0.1f).Tube(new Vector3(0f, -0.4f, 0f), new Vector3(0f, tall, 0f), 0.24f, 0.15f, 9);
            for (int k = 0; k < 5; k++) pen.Paint(k % 2 == 0 ? Brass : Bronze).Ring(new Vector3(0f, tall * (0.16f + k * 0.10f), 0f), 0.12f, 0.31f - k * 0.02f, 0.10f, 12);
            float y = tall * 0.84f;
            Worn(pen, Bronze, 0.06f).Box(0f, y, 0.16f, 0.74f, 0.98f, 0.30f, 0.74f);
            pen.Paint(Brass).Box(0f, y + 0.18f, 0.33f, 0.66f, 0.10f, 0.08f).Box(0f, y - 0.08f, 0.34f, 0.10f, 0.52f, 0.08f, 0.6f);
            for (int s = -1; s <= 1; s += 2)
            {
                pen.Shine(Amber).Box(new Vector3(s * 0.19f, y + 0.05f, 0.32f), new Vector3(0.17f, 0.07f, 0.06f));
                Curve(pen, Horn_, new Vector3(s * 0.30f, y + 0.42f, 0.10f), s, 1.05f, 0.13f);
                pen.Paint(Hide).Box(new Vector3(s * 0.52f, y - 0.75f, 0.05f), new Vector3(0.20f, 1.15f, 0.03f), 1.3f);
            }
            for (int k = 0; k < 3; k++) pen.Paint(Pen.Shade(Bronze, 0.6f)).Box(0f, y - 0.30f - k * 0.09f, 0.33f, 0.34f - k * 0.05f, 0.035f, 0.05f);
            pen.At(Vector3.zero);
        }

        static void Pit(Pen pen, Vector3 at, float size)
        {
            for (int i = 0; i < 9; i++)
            {
                float a = i / 9f * Mathf.PI * 2f;
                pen.Paint(Pen.Shade(Items.Hex(0x3A3560), pen.Next(0.7f, 1.2f))).Boulder(at + new Vector3(Mathf.Cos(a), 0.05f, Mathf.Sin(a)) * 0.95f * size, new Vector3(0.30f, 0.24f, 0.26f) * size, 0.22f);
            }
            pen.Paint(Coal).Ring(at + new Vector3(0f, 0.03f, 0f), 0f, 0.9f * size, 0.06f, 11);
            Fire(pen, at, size);
        }

        /// <summary>What the tribes answer the sky with.</summary>
        static void Cannon(Pen pen, Vector3 at, float turn)
        {
            pen.At(at, turn);
            Vector3 back = new Vector3(0f, 1.05f, -0.95f), mouth = new Vector3(0f, 1.95f, 1.75f), way = (mouth - back).normalized;
            for (int s = -1; s <= 1; s += 2)
            {
                var hub = new Vector3(s * 0.72f, 0.78f, -0.1f);
                pen.Paint(Iron).Tube(hub - new Vector3(0.09f, 0f, 0f), hub + new Vector3(0.09f, 0f, 0f), 0.78f, 0.78f, 16);
                pen.Paint(Brass).Tube(hub - new Vector3(0.13f, 0f, 0f), hub + new Vector3(0.13f, 0f, 0f), 0.22f, 0.22f, 10);
                for (int k = 0; k < 6; k++)
                {
                    float a = k / 6f * Mathf.PI * 2f;
                    pen.Paint(Bronze).Tube(hub + new Vector3(s * 0.11f, 0f, 0f), hub + new Vector3(s * 0.11f, Mathf.Sin(a) * 0.68f, Mathf.Cos(a) * 0.68f), 0.05f, 0.04f, 5);
                }
                Worn(pen, Bronze, 0.08f).Box(new Vector3(s * 0.44f, 0.95f, -0.35f), new Vector3(0.16f, 0.55f, 1.9f));
            }
            Worn(pen, Items.Hex(0x6B7480), 0.05f).Tube(back, mouth, 0.44f, 0.33f, 14);
            pen.Paint(Dark).Tube(mouth, mouth + way * 0.02f, 0.23f, 0.23f, 12);
            foreach (float k in new[] { 0.10f, 0.42f, 0.72f, 0.95f }) pen.Paint(Brass).Tube(Vector3.Lerp(back, mouth, k), Vector3.Lerp(back, mouth, k) + way * 0.13f, 0.50f - k * 0.10f, 0.50f - k * 0.10f, 14);
            pen.Paint(Iron).Tube(back - way * 0.22f, back, 0.20f, 0.42f, 12);
            for (int s = -1; s <= 1; s += 2) pen.Shine(Amber).Tube(Vector3.Lerp(back, mouth, 0.18f) + new Vector3(s * 0.40f, 0.10f, 0f), Vector3.Lerp(back, mouth, 0.38f) + new Vector3(s * 0.38f, 0.10f, 0f), 0.06f, 0.06f, 6);
            pen.At(Vector3.zero);
        }

        // ------------------------------------------------------------ the empire

        static void DrawEmpire(Pen pen)
        {
            Steca(pen, 0.20f);
            // Nothing shines on the hill any more
            for (int i = 0; i < 6; i++)
            {
                float a = i / 6f * Mathf.PI * 2f + 0.3f;
                var foot = LightAt + new Vector3(Mathf.Cos(a) * 6.4f, -1.4f, Mathf.Sin(a) * 5.4f);
                Worn(pen, Peak, 0.2f).Tube(foot, foot + new Vector3(0f, i % 2 == 0 ? 1.6f : 5.2f, 0f), 0.75f, 0.45f, 5);
            }
            // What they made of the plains: towers, and the smoke of forges
            for (int i = 0; i < 26; i++)
            {
                float a = (i - 12.5f) * 0.115f, r = 52f + pen.Next(0f, 34f), tall = i == 12 ? 64f : pen.Next(16f, 38f), wide = i == 12 ? 8f : pen.Next(2.6f, 5f);
                if (i == 12) { a = 0f; r = 84f; }
                var foot = new Vector3(Mathf.Sin(a) * r, -2.5f, -Mathf.Cos(a) * r);
                for (int k = 0; k < 3; k++)
                {
                    float y0 = tall * (k == 0 ? 0f : k == 1 ? 0.46f : 0.78f), y1 = tall * (k == 0 ? 0.46f : k == 1 ? 0.78f : 1f), w = wide * (1f - k * 0.25f);
                    Worn(pen, Items.Hex(0x2B2644), 0.2f).Tube(foot + new Vector3(0f, y0, 0f), foot + new Vector3(0f, y1, 0f), w, w * 0.86f, 8, false);
                    pen.Paint(Brass).Ring(foot + new Vector3(0f, y1, 0f), w * 0.7f, w * 0.98f, 0.35f, 12);
                    for (int l = 0; l < 4; l++) pen.Shine(Violet).Box(foot + new Vector3(pen.Next(-0.55f, 0.55f) * w, Mathf.Lerp(y0, y1, pen.Next(0.12f, 0.88f)), w * 0.92f), new Vector3(0.45f, 1.5f, 0.5f));
                }
                if (i % 2 == 0) for (int q = -1; q <= 1; q += 2) pen.Paint(Iron).Tube(foot + new Vector3(q * wide * 0.32f, tall * 0.98f, 0f), foot + new Vector3(q * wide * 0.32f, tall * 1.2f, 0f), wide * 0.17f, wide * 0.14f, 8);
                else pen.Paint(Items.Hex(0x1C1A34)).Tube(foot + new Vector3(0f, tall, 0f), foot + new Vector3(0f, tall * 1.22f, 0f), wide * 0.36f, 0.05f, 8, false);
            }

            // Three steps, and two seats. One has never been sat in.
            for (int k = 0; k < 3; k++)
            {
                Worn(pen, Obsidian, 0.05f).Box(0f, DaisTop * (k + 0.5f) / 3f, DaisAt - 1.0f, 11.4f - k * 1.3f, DaisTop / 3f, 7.0f - k * 1.0f);
                pen.Shine(Pen.Shade(Violet, 0.75f)).Box(0f, DaisTop * (k + 1f) / 3f - 0.05f, DaisAt + 2.51f - k * 0.5f, 11.0f - k * 1.3f, 0.035f, 0.03f);
            }
            Seat(pen, new Vector3(-1.9f, DaisTop, DaisAt - 1.1f), 1.25f, false);
            Seat(pen, new Vector3(1.95f, DaisTop, DaisAt - 1.1f), 1.0f, true);
            for (int s = -1; s <= 1; s += 2)
            {
                var post = new Vector3(s * 6.4f, 0f, -5.4f);
                Worn(pen, Obsidian, 0.06f).Tube(post, post + new Vector3(0f, 1.7f, 0f), 0.52f, 0.36f, 8);
                pen.Paint(Brass).Ring(post + new Vector3(0f, 1.7f, 0f), 0.30f, 0.52f, 0.14f, 12);
                pen.Shine(Violet);
                for (int k = 0; k < 7; k++) { float a = k * 0.9f; pen.Crystal(post + new Vector3(Mathf.Cos(a) * 0.17f, 1.7f, Mathf.Sin(a) * 0.17f), new Vector3(Mathf.Cos(a) * 0.2f, 1f, Mathf.Sin(a) * 0.2f).normalized, 0.11f, 0.75f + 0.12f * (k % 3)); }
                for (int k = 0; k < 4; k++) Standard(pen, new Vector3(s * (7.6f + (k & 1) * 0.8f), 0f, -4f + k * 5.4f), s * -90f, Purple, Violet, 6.6f);
                // The totems are still there. Nobody has had time to burn them.
                pen.At(new Vector3(s * 11.4f, 0.2f, 1f + s * 4f), 40f * s);
                Worn(pen, Items.Hex(0x4A3426), 0.1f).Tube(new Vector3(-1.9f, 0.1f, 0f), new Vector3(2.6f, 0.25f, 0.4f), 0.22f, 0.16f, 8);
                Worn(pen, Pen.Shade(Bronze, 0.7f), 0.06f).Box(2.5f, 0.38f, 0.4f, 0.9f, 0.40f, 0.8f, 0.8f);
                pen.At(Vector3.zero);
            }

            // The same tribes in the same rows, and every one of them on a knee
            for (int row = 0; row < 7; row++)
                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i < 3; i++)
                        Muster(pen, Army.Conqrix, new Vector3(s * (2.3f + i * 1.95f), 0f, 1.6f + row * 2.35f), 180f + pen.Next(-2f, 2f), 0.98f, 1.03f, "Kneel");
            // And those who watch them
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 6; i++)
                    Muster(pen, Army.Oilkoumene, new Vector3(s * 9.5f, 0f, -3.4f + i * 3.1f), s * -90f, 1.0f, 1.05f, "StandA", "weapon.spear.obsidian");
        }

        static void Seat(Pen pen, Vector3 at, float size, bool hers)
        {
            pen.At(at);
            Worn(pen, Items.Hex(0x221C34), 0.05f).Box(0f, 0.32f * size, 0f, 1.25f * size, 0.64f * size, 1.05f * size, 0.92f);
            for (int s = -1; s <= 1; s += 2) Worn(pen, Items.Hex(0x221C34), 0.05f).Box(new Vector3(s * 0.60f, 0.66f, 0.02f) * size, new Vector3(0.20f, 0.52f, 1.0f) * size);
            Worn(pen, Items.Hex(0x221C34), 0.05f).Box(0f, 1.45f * size, -0.46f * size, 1.25f * size, 2.0f * size, 0.22f * size, 0.80f);
            pen.Paint(Brass).Box(0f, 0.665f * size, 0.02f, 0.98f * size, 0.05f * size, 0.98f * size).Box(0f, 2.44f * size, -0.46f * size, 1.05f * size, 0.09f * size, 0.27f * size);
            if (hers) Cluster(pen, new Vector3(0f, 2.46f * size, -0.46f * size), 0.78f * size);
            else for (int k = -3; k <= 3; k++) pen.Paint(Items.Hex(0x1C1A34)).Crystal(new Vector3(k * 0.155f * size, 2.44f * size, -0.46f * size), new Vector3(k * 0.10f, 1f, 0f).normalized, 0.085f * size, (1.35f - Mathf.Abs(k) * 0.24f) * size);
            pen.Shine(hers ? Quartz : Violet).Box(0f, 1.55f * size, -0.335f * size, 0.09f * size, 1.15f * size, 0.03f * size);
            pen.At(Vector3.zero);
        }
    }
}
