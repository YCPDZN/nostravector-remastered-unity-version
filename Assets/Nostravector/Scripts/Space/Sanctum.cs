using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The inside of the Sanctum Ring of Archiostal, behind the desks of Dock Seven: a garden under glass that goes all the way round, so its far end
    /// climbs up behind the temple and hangs overhead, with the hub, the spokes and the Spire in the middle of the sky. In the terms of the hall:
    /// the gardens begin at its end and lie towards -z. Everything stands where it stands for everybody.
    /// </summary>
    public static class Sanctum
    {
        /// <summary>Metres: to either wall, where the gardens begin and end, and how high one may fly.</summary>
        public const float Wide = 92f, Begin = -58f, End = -352f, Ceiling = 46f, Level = SpaceStation.Terrace;
        const float Round = 760f, Bent = -330f, Half = 104f, Wall = 58f;

        public static readonly Vector3 Temple = new Vector3(0f, Level, -318f), Steps = new Vector3(0f, Level, -286f), Glade = new Vector3(-34f, Level, -158f), Bench = new Vector3(13f, Level, -96f), Track = new Vector3(60f, Level, -168f), Platform = new Vector3(76f, Level, -92f);

        static readonly Color Stone = Items.Hex(0xDAD6C8), Pale = Items.Hex(0xECE8DC), Hull = Items.Hex(0xC6CDD5), Slate = Items.Hex(0x59636F), Gold = Items.Hex(0xD9AE5E), Teal = Items.Hex(0x7FF0FF), His = Items.Hex(0xFFE3A0), Warm = Items.Hex(0xFFD79A), Grass = Items.Hex(0x4E8A3C), Water = Items.Hex(0x2E8FA6);

        // ------------------------------------------------------------ where what stands

        /// <summary>The middle of the lake that winds along the gardens, and how wide it is there.</summary>
        static float Lake(float z) => -50f + 20f * Mathf.Sin((z + 58f) / 44f) + 6f * Mathf.Sin((z + 20f) / 17f);
        static float Broad(float z) => (9f + 3.5f * Mathf.Sin(z / 29f)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Begin - 14f - z) / 16f)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((z + 282f) / 20f));
        /// <summary>The walk from the dock to the temple.</summary>
        static float Path(float z) => 5f * Mathf.Sin((z + 58f) / 38f) * Mathf.Clamp01((z + 296f) / 40f);

        struct Tree { public Vector3 at; public float tall, wide; public int kind; }
        static List<Tree> trees;
        /// <summary>What one walks round: the middle, and how far it reaches.</summary>
        static List<Vector3> solid;
        static readonly (float x, float z, float r, float turn)[] Houses =
        {
            (-66f, -226f, 8f, 60f), (-78f, -256f, 7f, 80f), (-58f, -276f, 8.5f, 50f), (-76f, -300f, 7f, 90f), (-52f, -322f, 8f, 70f), (62f, -238f, 8f, -60f), (78f, -262f, 7f, -80f), (56f, -272f, 8.5f, -50f), (76f, -300f, 7.5f, -90f), (52f, -322f, 8f, -70f)
        };

        static void Plant()
        {
            if (trees != null) return;
            var luck = new System.Random(7107);
            float Next(float a, float b) => a + (b - a) * (float)luck.NextDouble();
            var all = new List<Tree>();
            solid = new List<Vector3>();
            void Block(float x, float z, float r) => solid.Add(new Vector3(x, r, z));
            Block(Temple.x, Temple.z, 24.5f);
            foreach (var h in Houses) Block(h.x, h.z, h.r + 0.6f);
            for (int i = 0; i < 5; i++) Block(82f, -72f - i * 58f, 1.2f);
            for (int i = 0; i < 900 && all.Count < 210; i++)
            {
                float x = Next(-Wide + 3f, Wide - 3f), z = Next(End + 6f, Begin - 6f);
                if (Mathf.Abs(x - Path(z)) < 6.5f || Mathf.Abs(x - Lake(z)) < Broad(z) + 2f || Mathf.Abs(x) > 66f && x > 0f && z > -330f) continue;
                bool Near(Vector3 p, float r) => (x - p.x) * (x - p.x) + (z - p.z) * (z - p.z) < r * r;
                if (!Precincts.Free(x, z, 3.4f)) continue;
                if (Near(Temple, 36f) || Near(Steps, 12f) || Near(Glade, 6f) || Near(Bier, 9f) || Near(Bench, 7f) || Near(Track, 30f) || Near(Platform, 14f)) continue;
                if (System.Array.Exists(Houses, h => Near(new Vector3(h.x, 0f, h.z), h.r + 4f)) || all.Exists(t => Near(t.at, 4.6f))) continue;
                float tall = Next(6f, 13f);
                all.Add(new Tree { at = new Vector3(x, Level, z), tall = tall, wide = tall * Next(0.26f, 0.38f), kind = luck.Next(5) });
                Block(x, z, 0.55f);
            }
            trees = all;
        }

        /// <summary>Between the desks, over the lawns, and round whatever stands there. Its height is that of the ground.</summary>
        public static Vector3 Within(Vector3 p, float wide)
        {
            if (Precincts.Level(p) == 2) return Precincts.Under(p, wide);
            Plant();
            const float Front = -46.2f, Back = -53.8f;
            if (p.z < Front + wide && p.z > Back - wide)
            {
                // Four desks and their boards, with ways between them
                foreach (var d in SpaceStation.Desks)
                {
                    float x = p.x - d.x, room = 5.3f + wide;
                    if (Mathf.Abs(x) >= room) continue;
                    float side = room - Mathf.Abs(x), front = Front + wide - p.z, back = p.z - (Back - wide);
                    if (side < front && side < back) p.x = d.x + Mathf.Sign(x) * room; else p.z = front < back ? Front + wide : Back - wide;
                }
                p.x = Mathf.Clamp(p.x, -SpaceStation.Half + 3.4f, SpaceStation.Half - 3.4f);
            }
            else if (p.z <= Back - wide)
            {
                // Out of the hall there is as much room as the hull leaves
                float most = Mathf.Lerp(SpaceStation.Half - 3.4f, Wide, Mathf.Clamp01((Begin + 2f - p.z) / 3f));
                p.x = Mathf.Clamp(p.x, -most, most);
                p.z = Mathf.Max(p.z, End + 4f);
                Precincts.Around(ref p, wide);
                if (bier != null)
                {
                    float bx = p.x - Bier.x, bz = p.z - Bier.z, rx = 0.8f + wide, rz = 1.4f + wide;
                    if (Mathf.Abs(bx) < rx && Mathf.Abs(bz) < rz) { if (rx - Mathf.Abs(bx) < rz - Mathf.Abs(bz)) p.x = Bier.x + (bx < 0f ? -rx : rx); else p.z = Bier.z + (bz < 0f ? -rz : rz); }
                }
                foreach (var s in solid)
                {
                    float dx = p.x - s.x, dz = p.z - s.z, r = s.y + wide, d2 = dx * dx + dz * dz;
                    if (d2 >= r * r) continue;
                    float d = Mathf.Sqrt(Mathf.Max(d2, 1e-5f));
                    p.x = s.x + dx / d * r; p.z = s.z + dz / d * r;
                }
            }
            p.y = Floor(p.x, p.z);
            return p;
        }
        public static float Floor(float x, float z)
        {
            if (z > Begin - 6f) return SpaceStation.Floor(x, z);
            // One can wade through the lake
            float b = Broad(z), off = Mathf.Abs(x - Lake(z));
            return Level - 0.5f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((b - off) / 2.4f));
        }

        /// <summary>Where a camera may be.</summary>
        public static Vector3 Seen(Vector3 p)
        {
            if (Precincts.Level(p) == 2) return Precincts.Seen(p);
            bool out_ = p.z < Begin + 1.5f;
            float most = out_ ? Wide + 5f : SpaceStation.Half - 2.6f;
            p.x = Mathf.Clamp(p.x, -most, most);
            p.z = Mathf.Clamp(p.z, End - 2f, SpaceStation.Front - 1f);
            p.y = Mathf.Max(p.y, Floor(p.x, p.z) + 0.35f);
            return p;
        }

        // ------------------------------------------------------------ what it looks like

        public static void Draw(Transform hall)
        {
            Plant();
            var root = new GameObject("The Sanctum Ring").transform;
            root.SetParent(hall, false);
            Ground(root);
            Woods(root);
            Works(root);
            City(root);
            Overhead(root);
            Lights(root);
            under = new GameObject("The Underward").transform;
            under.SetParent(hall, false);
            Precincts.Draw(root, under);
            garden = root;
            Shows(1);
        }
        static Transform garden, under;
        /// <summary>Where they lay for two years: on the lawn between the walk and the houses, with the temple behind it.</summary>
        public static readonly Vector3 Bier = new Vector3(17f, Level, -250f);
        static Transform bier;
        /// <summary>A bier of pale stone, with candles, and flowers that somebody has brought every day.</summary>
        public static void Lay(Transform hall)
        {
            if (bier != null) return;
            bier = new GameObject("The bier").transform;
            bier.SetParent(garden != null ? garden : hall, false);
            var pen = new Pen().Seed(2127);
            pen.At(Bier);
            pen.Paint(Stone).Tube(new Vector3(0f, -0.3f, 0f), new Vector3(0f, 0.10f, 0f), 5.4f, 5.2f, 40).Paint(Pen.Shade(Stone, 0.9f)).Tube(new Vector3(0f, 0.10f, 0f), new Vector3(0f, 0.16f, 0f), 2.6f, 2.5f, 32).Paint(Gold).Ring(new Vector3(0f, 0.12f, 0f), 4.7f, 4.9f, 0.05f, 48);
            pen.Paint(Pale).Box(0f, 0.30f, 0f, 1.5f, 0.32f, 2.7f, 0.94f).Paint(Pen.Shade(Stone, 0.94f)).Box(0f, 0.58f, 0f, 1.1f, 0.34f, 2.2f).Paint(Pale).Box(0f, 0.82f, 0f, 1.3f, 0.16f, 2.5f).Paint(Gold).Box(0f, 0.745f, 0f, 1.34f, 0.035f, 2.54f);
            pen.Paint(Items.Hex(0x3E6A4A)).Box(0f, 0.905f, 0.1f, 1.0f, 0.02f, 2.3f).Box(0f, 0.84f, 1.26f, 1.0f, 0.15f, 0.02f);
            foreach (float s in new[] { -1f, 1f })
                foreach (float z in new[] { -1.9f, 1.9f })
                {
                    float x = s * 1.7f;
                    pen.Paint(Gold).Tube(new Vector3(x, 0.1f, z), new Vector3(x, 1.25f, z), 0.05f, 0.04f, 8).Tube(new Vector3(x, 1.25f, z), new Vector3(x, 1.32f, z), 0.13f, 0.16f, 12).Paint(Pale).Tube(new Vector3(x, 1.32f, z), new Vector3(x, 1.56f, z), 0.05f, 0.05f, 8).Shine(Warm).Dome(new Vector3(x, 1.63f, z), new Vector3(0.035f, 0.08f, 0.035f), -1f, 1f, 8, 5);
                }
            var petals = new[] { Items.Hex(0xF4C9DC), Items.Hex(0xF6E7A8), Items.Hex(0xD9C8F0), Items.Hex(0xFFFFFF) };
            for (int i = 0; i < 90; i++)
            {
                float a = pen.Next() * 6.2832f, r = pen.Next(1.0f, 2.3f), h = pen.Next(0.05f, 0.16f);
                var p = new Vector3(Mathf.Cos(a) * r, 0.14f, Mathf.Sin(a) * r * 1.2f);
                if (Mathf.Abs(p.x) < 0.8f && Mathf.Abs(p.z) < 1.4f) continue;
                pen.Paint(Items.Hex(0x5A8A4A)).Tube(p, p + new Vector3(0f, h, 0f), 0.012f, 0.008f, 4, false).Paint(petals[i % 4]).Dome(p + new Vector3(0f, h + 0.02f, 0f), Vector3.one * pen.Next(0.03f, 0.055f), -0.4f, 1f, 6, 3);
            }
            Shown.Under(bier, pen, "Bier");
        }
        public static Transform Garden => garden;
        /// <summary>Only the level somebody is on is drawn.</summary>
        public static void Shows(int level)
        {
            if (garden != null) garden.gameObject.SetActive(level == 1);
            if (under != null) under.gameObject.SetActive(level == 2);
        }

        static void Face(Pen pen, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 way)
        {
            if (Vector3.Dot(Vector3.Cross(c - a, d - b), way) >= 0f) pen.Quad(a, b, c, d); else pen.Quad(d, c, b, a);
        }

        static void Ground(Transform root)
        {
            var pen = new Pen().Seed(58);
            // The lawns, in small pieces that are not all of the same green
            const float Step = 4f;
            for (float z = Begin - 0.5f; z > End - 10f; z -= Step)
                for (float x = -Half; x < Half; x += Step)
                {
                    float mx = x + Step * 0.5f, mz = z - Step * 0.5f, n = Mathf.PerlinNoise(mx * 0.05f + 9f, mz * 0.05f + 40f), m = Mathf.PerlinNoise(mx * 0.23f + 3f, mz * 0.23f + 70f);
                    if (Mathf.Abs(mx) < SpaceStation.Half * 0.97f && mz > Begin - 0.5f) continue;
                    pen.Paint(Pen.Shade(Color.Lerp(Grass, Items.Hex(0x7E9A48), n * 0.7f), 0.70f + 0.42f * m + 0.06f * pen.Next()));
                    Vector3 P(float px, float pz) => new Vector3(px, Floor(px, pz) - 0.01f, pz);
                    Face(pen, P(x, z), P(x + Step, z), P(x + Step, z - Step), P(x, z - Step), Vector3.up);
                }
            // Water, with a shore of pale stones
            for (float z = Begin - 14f; z > -284f; z -= 3f)
            {
                float a = Lake(z), b = Lake(z - 3f), wa = Broad(z), wb = Broad(z - 3f);
                if (wa < 1.4f || wb < 1.4f) continue;
                float y = Level - 0.20f;
                pen.Paint(Pen.Shade(Water, 0.92f + 0.16f * pen.Next()));
                Face(pen, new Vector3(a - wa, y, z), new Vector3(a + wa, y, z), new Vector3(b + wb, y, z - 3f), new Vector3(b - wb, y, z - 3f), Vector3.up);
                foreach (int s in new[] { -1, 1 })
                    if (pen.Next() < 0.62f) pen.Paint(Pen.Shade(Stone, pen.Next(0.6f, 0.95f))).Boulder(new Vector3(a + s * (wa - 0.3f + pen.Next()), Level - 0.08f, z - pen.Next() * 2f), new Vector3(pen.Next(0.5f, 1.4f), pen.Next(0.3f, 0.7f), pen.Next(0.5f, 1.3f)), 0.16f);
                // Lilies, and the light of whatever lives between them
                if (pen.Next() < 0.35f) { float x = a + pen.Next(-0.7f, 0.7f) * wa; pen.Paint(Pen.Shade(Grass, 1.1f)).Tube(new Vector3(x, y, z), new Vector3(x, y + 0.04f, z), 0.5f, 0.5f, 8); if (pen.Next() < 0.5f) pen.Shine(Items.Hex(0xFFB8DC)).Dome(new Vector3(x, y + 0.1f, z), Vector3.one * 0.12f, -1f, 1f, 6, 3); }
            }
            // The walk, with a line of light down both sides of it
            for (float z = Begin + 4f; z > -292f; z -= 2f)
            {
                float a = Path(z), b = Path(z - 2f), y = Level + 0.02f;
                foreach (float u in new[] { -1f, 0f })
                {
                    pen.Paint(Pen.Shade(Stone, pen.Next(0.82f, 1f)));
                    Face(pen, new Vector3(a + u * 2.6f, y, z), new Vector3(a + (u + 1f) * 2.6f, y, z), new Vector3(b + (u + 1f) * 2.6f, y, z - 2f), new Vector3(b + u * 2.6f, y, z - 2f), Vector3.up);
                }
                foreach (int s in new[] { -1, 1 })
                {
                    pen.Shine(Gold);
                    Face(pen, new Vector3(a + s * 2.6f, y + 0.02f, z), new Vector3(a + s * 2.78f, y + 0.02f, z), new Vector3(b + s * 2.78f, y + 0.02f, z - 2f), new Vector3(b + s * 2.6f, y + 0.02f, z - 2f), Vector3.up);
                }
            }
            for (float z = Begin - 6f; z > -290f; z -= 15f)
                foreach (int s in new[] { -1, 1 })
                {
                    var foot = new Vector3(Path(z) + s * 3.5f, Level, z);
                    pen.Paint(Pale).Tube(foot, foot + new Vector3(0f, 3.4f, 0f), 0.13f, 0.08f, 8).Paint(Gold).Tube(foot + new Vector3(0f, 3.4f, 0f), foot + new Vector3(0f, 3.5f, 0f), 0.36f, 0.36f, 7);
                    pen.Shine(His).Dome(foot + new Vector3(0f, 3.78f, 0f), Vector3.one * 0.26f, -1f, 1f, 10, 6);
                }
            // Branches of it, to the glade, the platform and the track
            void Way(Vector3 from, Vector3 to)
            {
                var d = to - from; d.y = 0f;
                int n = Mathf.CeilToInt(d.magnitude / 2.2f);
                for (int i = 1; i < n; i++)
                {
                    var at = Vector3.Lerp(from, to, i / (float)n);
                    if (Mathf.Abs(at.x - Lake(at.z)) < Broad(at.z) + 0.4f) { pen.Paint(Pen.Shade(Stone, 0.95f)).Box(at.x, Level - 0.06f, at.z, 1.7f, 0.32f, 1.7f); continue; }
                    pen.Paint(Pen.Shade(Stone, pen.Next(0.75f, 0.98f))).Box(at.x, Level + 0.01f, at.z, pen.Next(1.1f, 1.7f), 0.07f, pen.Next(1.1f, 1.7f));
                }
            }
            Way(new Vector3(Path(-150f), Level, -150f), Glade); Way(new Vector3(Path(-92f), Level, -92f), Platform); Way(new Vector3(Path(-168f), Level, -168f), Track - new Vector3(14f, 0f, 0f));
            // Grass, and flowers in it
            for (int i = 0; i < 2600; i++)
            {
                float x = pen.Next(-Wide, Wide), z = pen.Next(End, Begin - 3f);
                if (Mathf.Abs(x - Path(z)) < 3.4f || Mathf.Abs(x - Lake(z)) < Broad(z) || (x * x + (z - Temple.z) * (z - Temple.z)) < 27f * 27f) continue;
                float tall = pen.Next(0.25f, 0.62f), a = pen.Next() * 3.14f; var o = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.16f; var foot = new Vector3(x, Level, z); var lean = new Vector3(pen.Next(-0.15f, 0.15f), tall, pen.Next(-0.15f, 0.15f));
                pen.Paint(Pen.Shade(Grass, pen.Next(0.8f, 1.5f))).Triangle(foot - o, foot + lean, foot + o).Triangle(foot + o, foot + lean, foot - o);
                if (i % 9 == 0) pen.Paint(i % 27 == 0 ? Items.Hex(0xF2E9FF) : i % 18 == 0 ? Items.Hex(0xE88AB0) : Items.Hex(0xF2C24A)).Box(foot + lean, Vector3.one * 0.13f);
            }
            Shown.Under(root, pen, "Gardens", false);
        }

        static void Woods(Transform root)
        {
            var pen = new Pen().Seed(911);
            for (int i = 0; i < trees.Count; i++)
            {
                var t = trees[i];
                Color bark = Items.Hex(t.kind == 3 ? 0xCFC8BA : 0x5E4632), leaf = Items.Hex(t.kind switch { 0 => 0x3F7F3A, 1 => 0x5B9A3E, 2 => 0x2F6B45, 3 => 0xE7A7C4, _ => 0x86A83E });
                var top = t.at + new Vector3(pen.Next(-0.5f, 0.5f), t.tall * 0.62f, pen.Next(-0.5f, 0.5f));
                pen.Paint(Pen.Shade(bark, pen.Next(0.8f, 1.1f))).Tube(t.at - new Vector3(0f, 0.2f, 0f), top, 0.32f + t.tall * 0.014f, 0.14f, 6, false);
                if (t.kind == 2)
                {
                    // A cypress: three cones, one in the other
                    for (int k = 0; k < 3; k++) pen.Paint(Pen.Shade(leaf, pen.Next(0.8f, 1.15f))).Tube(t.at + new Vector3(0f, t.tall * (0.16f + 0.24f * k), 0f), t.at + new Vector3(0f, t.tall * (0.62f + 0.24f * k), 0f), t.wide * (0.62f - 0.14f * k), 0.05f, 8, false);
                    continue;
                }
                int crowns = 3;
                for (int k = 0; k < crowns; k++)
                {
                    float a = k * 2.1f + i; var at = top + new Vector3(Mathf.Cos(a) * t.wide * 0.45f, t.tall * (0.10f + 0.09f * k), Mathf.Sin(a) * t.wide * 0.45f);
                    pen.Paint(Pen.Shade(leaf, pen.Next(0.78f, 1.18f))).Boulder(at, new Vector3(t.wide * 1.7f, t.wide * 1.25f, t.wide * 1.7f), 0.13f, 0.12f);
                }
            }
            Shown.Under(root, pen, "Woods");
        }

        /// <summary>The hull on both sides, the glass, the sign at the way in, and the Ward transit.</summary>
        static void Works(Transform root)
        {
            var pen = new Pen().Seed(4004);
            foreach (int s in new[] { -1, 1 })
            {
                Vector3 On(float up, float z, float out_ = 0f) => new Vector3(s * (Half + up * 0.24f + out_), Level + up, z);
                for (float z = Begin + 8f; z > End - 14f; z -= 12f)
                {
                    // Six decks of homes with the lights on, leaning away from the garden
                    for (int d = 0; d < 6; d++)
                    {
                        float a = d * Wall / 6f, b = a + Wall / 6f;
                        pen.Paint(Pen.Shade(d % 2 == 0 ? Hull : Slate, pen.Next(0.72f, 0.92f)));
                        Face(pen, On(a, z), On(b, z), On(b, z - 12f), On(a, z - 12f), new Vector3(-s, 0f, 0f));
                        pen.Paint(Pen.Shade(Pale, 0.9f)).Box(On(b, z - 6f, -0.7f), new Vector3(1.9f, 0.5f, 12f));
                        for (int k = 0; k < 6; k++)
                        {
                            if (pen.Next() < 0.34f) continue;
                            float q = z - 1f - k * 2f; float lo = a + 2.4f, hi = a + 5.8f + pen.Next() * 1.6f;
                            pen.Shine(pen.Next() < 0.86f ? Warm : Teal);
                            Face(pen, On(lo, q, -0.08f), On(hi, q, -0.08f), On(hi, q - 1.2f, -0.08f), On(lo, q - 1.2f, -0.08f), new Vector3(-s, 0f, 0f));
                        }
                        if (d < 5 && pen.Next() < 0.5f) pen.Paint(Pen.Shade(Grass, pen.Next(0.7f, 1.2f))).Boulder(On(b + 0.5f, z - pen.Next(2f, 10f), -1f), new Vector3(1.6f, 1.2f, pen.Next(2f, 5f)), 0.2f);
                    }
                    pen.Shine(Teal).Box(On(0.6f, z - 6f, -0.35f), new Vector3(0.16f, 0.16f, 12f));
                }
                for (float z = Begin - 4f; z > End - 10f; z -= 48f)
                {
                    pen.Paint(Pale).Box(new Vector3(s * (Half + 3f), Level + Wall * 0.5f, z), new Vector3(7f, Wall + 4f, 4.6f), 0.86f);
                    pen.Paint(Gold).Tube(new Vector3(s * (Half + 3f), Level + Wall + 2f, z), new Vector3(s * (Half + 3f), Level + Wall + 13f, z), 2.6f, 0.1f, 7);
                }
                // The wall in which the hall ends
                pen.Paint(Pen.Shade(Hull, 0.86f)).Box(new Vector3(s * (SpaceStation.Half + (Half - SpaceStation.Half) * 0.5f + 1f), Level + Wall * 0.5f, Begin + 5f), new Vector3(Half - SpaceStation.Half + 2f, Wall, 5f));
                for (int k = 0; k < 36; k++) if (pen.Next() < 0.7f) pen.Shine(pen.Next() < 0.8f ? Warm : Teal).Box(new Vector3(s * (SpaceStation.Half + 6f + k % 9 * 5.4f), Level + 8f + k / 9 * 11f, Begin + 2.45f), new Vector3(2.6f, 2f, 0.1f));
            }
            // Over the way out into it
            pen.Paint(Pen.Shade(Hull, 0.8f)).Box(0f, Level + 48f, Begin + 5f, SpaceStation.Half * 2f, 22f, 5f);
            // Ribs, and the thin lines between the panes
            for (float z = Begin + 2f; z > End - 14f; z -= 36f)
            {
                Vector3 Rib(int n) { float a = n / 12f * Mathf.PI; return new Vector3(-Mathf.Cos(a) * (Half + Wall * 0.24f), Level + Wall + Mathf.Sin(a) * 44f, z); }
                for (int n = 0; n < 12; n++)
                {
                    pen.Paint(Pale).Tube(Rib(n), Rib(n + 1), 0.9f, 0.9f, 6, false);
                    if (z > End + 20f) pen.Paint(Slate).Tube(Rib(n), Rib(n) + new Vector3(0f, 0f, -36f), 0.18f, 0.18f, 4, false);
                }
            }
            // The sign. It is read by those who come from the ships
            {
                var had = pen.Frame;
                foreach (float x in new[] { -10.4f, 10.4f }) pen.Paint(Pale).Box(x, Level + 7f, Begin - 1.4f, 1.2f, 14f, 1.2f, 0.9f).Paint(Gold).Tube(new Vector3(x, Level + 14f, Begin - 1.4f), new Vector3(x, Level + 16f, Begin - 1.4f), 0.8f, 0f, 7);
                pen.Paint(Items.Hex(0x1C242E)).Box(0f, Level + 11.4f, Begin - 1.4f, 20f, 3.9f, 0.4f).Paint(Gold).Box(0f, Level + 13.4f, Begin - 1.4f, 20.6f, 0.24f, 0.6f).Box(0f, Level + 9.4f, Begin - 1.4f, 20.6f, 0.24f, 0.6f);
                pen.At(new Vector3(0f, Level + 11.4f, Begin - 1.17f), 180f).Shine(His).Write("ARCHIOSTAL", new Vector3(0f, 0.75f, 0f), 1.4f).Shine(Teal).Write("THE SANCTUM RING - DOCK SEVEN", new Vector3(0f, -0.5f, 0f), 0.5f).Shine(Warm).Write("ARCHAMUS WELCOMES YOU, TRAVELLER", new Vector3(0f, -1.3f, 0f), 0.42f);
                pen.Frame = had;
            }
            // A single rail on posts, a platform under it, and what the board there says
            for (int i = 0; i < 5; i++) { float z = -72f - i * 58f; pen.Paint(Pale).Box(82f, Level + 6.4f, z, 1.5f, 12.8f, 1.5f, 0.8f).Paint(Gold).Box(82f, Level + 12.9f, z, 2.6f, 0.5f, 2.6f); }
            pen.Paint(Slate).Box(82f, Level + 13.6f, (Begin + End) * 0.5f, 1.1f, 0.9f, Begin - End + 30f).Shine(Teal).Box(82f, Level + 13.1f, (Begin + End) * 0.5f, 0.3f, 0.1f, Begin - End + 30f);
            pen.Paint(Stone).Box(Platform.x, Level + 0.1f, Platform.z, 9f, 0.3f, 22f).Paint(Gold).Box(Platform.x - 4.5f, Level + 0.2f, Platform.z, 0.2f, 0.32f, 22f);
            foreach (float z in new[] { -9f, 9f }) pen.Paint(Pale).Tube(new Vector3(Platform.x + 3.6f, Level, Platform.z + z), new Vector3(Platform.x + 3.6f, Level + 5.2f, Platform.z + z), 0.2f, 0.16f, 8);
            pen.Paint(Hull).Box(Platform.x + 1.4f, Level + 5.3f, Platform.z, 6.4f, 0.3f, 21f).Shine(Warm).Box(Platform.x + 1.4f, Level + 5.12f, Platform.z, 0.3f, 0.06f, 19f);
            {
                var had = pen.Frame;
                pen.Paint(Items.Hex(0x1C242E)).Box(Platform.x + 3.9f, Level + 2.9f, Platform.z, 0.2f, 3.4f, 13f);
                pen.At(new Vector3(Platform.x + 3.78f, Level + 2.9f, Platform.z), 90f).Shine(His).Write("WARD TRANSIT", new Vector3(0f, 1.3f, 0f), 0.42f).Shine(Teal);
                for (int i = 0; i < Archiostal.Wards; i++) pen.Write($"{i + 1}  {Archiostal.Names[i]}", new Vector3(0f, 0.75f - i * 0.36f, 0f), 0.21f);
                pen.Frame = had;
            }
            Shown.Under(root, pen, "Works", false);
            // The train
            var train = new GameObject("Ward transit").transform;
            train.SetParent(root, false);
            pen = new Pen().Seed(3);
            for (int i = 0; i < 3; i++)
            {
                float z = (i - 1) * 9.4f;
                pen.Paint(Pale).Box(0f, -1.7f, z, 2.7f, 2.4f, 8.8f, 0.94f).Paint(Gold).Box(0f, -2.75f, z, 2.8f, 0.2f, 8.9f).Shine(Warm);
                foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) pen.Box(s * 1.34f, -1.5f, z - 3f + k * 2f, 0.08f, 0.9f, 1.4f);
            }
            pen.Shine(Teal).Box(0f, -1.6f, 13.7f, 1.8f, 0.7f, 0.1f).Box(0f, -1.6f, -13.7f, 1.8f, 0.7f, 0.1f);
            Shown.Under(train, pen, "Train", false);
            train.gameObject.AddComponent<Transit>().rail = new Vector3(82f, Level + 13f, 0f);
        }

        /// <summary>The temple of Archamus at the end of the walk, and the houses of those who look after it.</summary>
        static void City(Transform root)
        {
            var pen = new Pen().Seed(1700);
            float x0 = Temple.x, z0 = Temple.z;
            for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(Pale, 0.86f + 0.04f * i)).Tube(new Vector3(x0, Level + i * 0.55f - 0.2f, z0), new Vector3(x0, Level + 0.55f + i * 0.55f - 0.2f, z0), 24f - i * 1.5f, 24f - i * 1.5f, 42);
            float up = Level + 2f;
            // Two rings of columns, and one hall for each of the seven Wards
            for (int i = 0; i < 21; i++)
            {
                float a = (i + 0.5f) / 21f * Mathf.PI * 2f + Mathf.PI * 0.5f; var foot = new Vector3(x0 + Mathf.Cos(a) * 17.6f, up, z0 + Mathf.Sin(a) * 17.6f);
                pen.Paint(Pale).Tube(foot, foot + new Vector3(0f, 13f, 0f), 0.95f, 0.78f, 12, false).Paint(Gold).Tube(foot + new Vector3(0f, 13f, 0f), foot + new Vector3(0f, 13.7f, 0f), 1.3f, 1.5f, 12).Tube(foot, foot + new Vector3(0f, 0.5f, 0f), 1.4f, 1.2f, 12);
            }
            pen.Paint(Pen.Shade(Stone, 0.92f)).Tube(new Vector3(x0, up, z0), new Vector3(x0, up + 14f, z0), 12f, 12f, 28, false);
            pen.Paint(Pale).Tube(new Vector3(x0, up + 13.7f, z0), new Vector3(x0, up + 16f, z0), 19.6f, 19.6f, 42).Shine(Gold).Tube(new Vector3(x0, up + 14.5f, z0), new Vector3(x0, up + 14.9f, z0), 19.75f, 19.75f, 42, false);
            pen.Paint(Pale).Dome(new Vector3(x0, up + 16f, z0), new Vector3(15f, 13f, 15f), 0f, 1f, 32, 8);
            for (int i = 0; i < 7; i++)
            {
                float a = i / 7f * Mathf.PI * 2f + Mathf.PI * 0.5f; Vector3 On(float k) => new Vector3(x0 + Mathf.Cos(a) * 15.2f * Mathf.Cos(k), up + 16f + 13.2f * Mathf.Sin(k), z0 + Mathf.Sin(a) * 15.2f * Mathf.Cos(k));
                for (int k = 0; k < 6; k++) pen.Paint(Gold).Tube(On(k * 0.25f), On((k + 1) * 0.25f), 0.34f, 0.34f, 6, false);
                pen.Shine(i % 2 == 0 ? Warm : Teal).Box(new Vector3(x0 + Mathf.Cos(a) * 12.05f, up + 7.5f, z0 + Mathf.Sin(a) * 12.05f), new Vector3(0.6f, 6f, 0.6f));
            }
            // A seven-sided spire, with his light at the end of it: as over the whole station
            pen.Paint(Pale).Tube(new Vector3(x0, up + 28f, z0), new Vector3(x0, up + 60f, z0), 2.6f, 0.5f, 7).Paint(Gold).Tube(new Vector3(x0, up + 34f, z0), new Vector3(x0, up + 35f, z0), 2.9f, 2.9f, 7).Tube(new Vector3(x0, up + 46f, z0), new Vector3(x0, up + 50f, z0), 1.4f, 3.4f, 7, false);
            pen.Shine(His).Dome(new Vector3(x0, up + 61.5f, z0), Vector3.one * 1.7f, -1f, 1f, 16, 9);
            // The door, and fires beside the steps
            pen.Paint(Items.Hex(0x2A2620)).Box(x0, up + 4f, z0 + 11.9f, 5f, 8f, 0.6f).Shine(His).Box(x0, up + 8.3f, z0 + 12.1f, 5.6f, 0.3f, 0.5f);
            foreach (int s in new[] { -1, 1 })
            {
                var foot = new Vector3(s * 6.4f, Level, Steps.z - 1f);
                pen.Shine(His).Box(x0 + s * 2.7f, up + 4f, z0 + 12.1f, 0.3f, 8.4f, 0.5f);
                pen.Paint(Stone).Box(foot + new Vector3(0f, 0.7f, 0f), new Vector3(1.6f, 1.4f, 1.6f), 0.86f).Paint(Gold).Tube(foot + new Vector3(0f, 1.4f, 0f), foot + new Vector3(0f, 2f, 0f), 0.35f, 0.95f, 14, false).Shine(Warm).Dome(foot + new Vector3(0f, 2.1f, 0f), new Vector3(0.7f, 0.9f, 0.7f), -0.2f, 1f, 12, 6);
            }
            foreach (var h in Houses)
            {
                var had = pen.Frame;
                pen.At(new Vector3(h.x, Level, h.z), h.turn);
                float r = h.r, tall = r * 0.95f;
                pen.Paint(Pen.Shade(Stone, pen.Next(0.88f, 1.02f))).Tube(new Vector3(0f, -0.2f, 0f), new Vector3(0f, tall, 0f), r * 0.92f, r * 0.86f, 18, false).Paint(Pale).Tube(new Vector3(0f, tall, 0f), new Vector3(0f, tall + 0.5f, 0f), r * 0.98f, r * 0.98f, 18);
                pen.Paint(h.x < 0f ? Gold : Items.Hex(0x5C93A6)).Dome(new Vector3(0f, tall + 0.4f, 0f), new Vector3(r * 0.8f, r * 0.55f, r * 0.8f), 0f, 1f, 18, 6).Paint(Gold).Tube(new Vector3(0f, tall + r * 0.52f, 0f), new Vector3(0f, tall + r * 0.52f + 2.4f, 0f), 0.2f, 0.03f, 6);
                pen.Paint(Items.Hex(0x4A3826)).Box(0f, 1.5f, r * 0.9f, 1.9f, 3f, 0.4f).Shine(Warm);
                for (int k = 1; k < 7; k++) { float a = k / 7f * 6.283f; pen.Box(new Vector3(Mathf.Sin(a) * r * 0.9f, tall * 0.6f, Mathf.Cos(a) * r * 0.9f), new Vector3(0.7f, 1.5f, 0.7f)); }
                pen.Frame = had;
            }
            Shown.Under(root, pen, "Temple");
        }

        /// <summary>The rest of the ring: it climbs away behind the temple, goes over everybody's head and comes down in front of the dock.</summary>
        static void Overhead(Transform root)
        {
            var pen = new Pen().Seed(96);
            Vector3 heart = new Vector3(0f, Level + Round, Bent);
            const int Pieces = 120, Across = 8;
            Vector3 On(float t, float x, float up) { float a = t * Mathf.PI * 2f; return heart + new Vector3(x, -Mathf.Cos(a) * (Round - up), -Mathf.Sin(a) * (Round - up)); }
            Vector3 In(float t) { float a = t * Mathf.PI * 2f; return new Vector3(0f, Mathf.Cos(a), Mathf.Sin(a)); }
            for (int i = 0; i < Pieces; i++)
            {
                // Over the garden itself and over the hall nothing is drawn twice
                float t0 = i / (float)Pieces + 0.0035f, t1 = (i + 1) / (float)Pieces + 0.0035f, tm = (t0 + t1) * 0.5f;
                if (t1 > 0.875f) break;
                var way = In(tm);
                float lake = -50f + 34f * Mathf.Sin(tm * 40f) * Mathf.Sin(tm * 9f + 1f);
                for (int c = 0; c < Across; c++)
                {
                    float x0 = -Half + c * Half * 2f / Across, x1 = x0 + Half * 2f / Across, m = (x0 + x1) * 0.5f;
                    bool wet = Mathf.Abs(m - lake) < 15f;
                    pen.Paint(wet ? Pen.Shade(Water, pen.Next(0.9f, 1.1f)) : Pen.Shade(Grass, pen.Next(0.62f, 1.05f)));
                    Face(pen, On(t0, x0, 0f), On(t0, x1, 0f), On(t1, x1, 0f), On(t1, x0, 0f), way);
                    if (wet) continue;
                    for (int k = 0; k < 3; k++)
                    {
                        float t = Mathf.Lerp(t0, t1, pen.Next()), x = Mathf.Lerp(x0, x1, pen.Next()), tall = pen.Next(8f, 16f);
                        pen.Paint(Pen.Shade(Items.Hex(0x35703A), pen.Next(0.7f, 1.3f))).Tube(On(t, x, 0f), On(t, x, tall), tall * 0.34f, 0.2f, 5, false);
                    }
                    if (pen.Next() < 0.35f) pen.Shine(Warm).Box(On(tm, m, 4f), Vector3.one * 2.4f);
                }
                foreach (int s in new[] { -1, 1 })
                {
                    Vector3 a = On(t0, s * Half, 0f), b = On(t1, s * Half, 0f), c = On(t1, s * (Half + Wall * 0.24f), Wall), d = On(t0, s * (Half + Wall * 0.24f), Wall);
                    pen.Paint(Pen.Shade(Hull, pen.Next(0.74f, 0.9f)));
                    Face(pen, a, b, c, d, new Vector3(-s, 0f, 0f)); Face(pen, a, b, c, d, new Vector3(s, 0f, 0f));
                    pen.Shine(Warm);
                    for (int k = 0; k < 7; k++) { float t = Mathf.Lerp(t0, t1, pen.Next()), up = pen.Next(6f, Wall - 5f); pen.Box(On(t, s * (Half + up * 0.24f - 0.8f), up), new Vector3(1f, 2.6f, 2.6f)); }
                    pen.Paint(Gold).Tube(d, c, 1.8f, 1.8f, 6, false);
                    if (i % 5 == 0) for (int n = 0; n < 4; n++) { Vector3 Rib(int q) { float a_ = q / 8f * Mathf.PI; return On(t0, -Mathf.Cos(a_) * (Half + Wall * 0.24f), Wall + Mathf.Sin(a_) * 44f); } int m = s < 0 ? n : n + 4; pen.Paint(Pale).Tube(Rib(m), Rib(m + 1), 1.5f, 1.5f, 5, false); }
                }
            }
            // Its middle: the hub, the spokes between the Wards, and the Spire that stands out over the flower
            pen.Paint(Hull).Tube(heart + new Vector3(-55f, 0f, 0f), heart + new Vector3(55f, 0f, 0f), 160f, 200f, 28).Paint(Gold).Tube(heart + new Vector3(52f, 0f, 0f), heart + new Vector3(60f, 0f, 0f), 206f, 206f, 28);
            for (int i = 0; i < Archiostal.Wards; i++)
            {
                float t = (i + 0.5f) / Archiostal.Wards;
                Vector3 far = On(t, 0f, Wall + 46f), near = heart + (far - heart).normalized * 170f;
                pen.Paint(Slate).Tube(near, far, 15f, 13f, 10, false).Shine(Warm);
                for (int k = 1; k < 12; k++) pen.Box(Vector3.Lerp(near, far, k / 12f) + new Vector3(0f, 0f, 0f), new Vector3(30f, 3f, 3f));
            }
            pen.Paint(Pale).Tube(heart + new Vector3(55f, 0f, 0f), heart + new Vector3(1500f, 0f, 0f), 70f, 16f, 14).Shine(His).Dome(heart + new Vector3(1530f, 0f, 0f), Vector3.one * 52f, -1f, 1f, 16, 9);
            for (int k = 0; k < 3; k++) pen.Paint(Gold).Tube(heart + new Vector3(300f + k * 330f, 0f, 0f), heart + new Vector3(316f + k * 330f, 0f, 0f), 72f - k * 13f, 72f - k * 13f, 18);
            Shown.Under(root, pen, "The far side", false);
        }

        static void Lights(Transform root)
        {
            void Lamp(Vector3 at, Color c, float far, float strong)
            {
                var l = new GameObject("Lamp").AddComponent<Light>();
                l.transform.SetParent(root, false);
                l.transform.localPosition = at;
                l.type = LightType.Point; l.range = far; l.intensity = strong; l.color = c; l.shadows = LightShadows.None;
            }
            var warm = new Color(1f, 0.90f, 0.72f);
            Lamp(new Vector3(0f, Level + 13f, -66f), warm, 40f, 260f);
            Lamp(new Vector3(0f, Level + 12f, Steps.z + 6f), warm, 46f, 420f);
            Lamp(new Vector3(Glade.x, Level + 5f, Glade.z), new Color(0.80f, 0.90f, 1f), 16f, 9f);
            Lamp(new Vector3(Platform.x, Level + 4.6f, Platform.z), warm, 20f, 70f);
        }

        /// <summary>The panes turn the light of the star down onto the gardens, so it is late morning in here whichever way the station lies.</summary>
        public class Morning : MonoBehaviour
        {
            public Light key;
            void LateUpdate() { if (key != null) key.transform.rotation = transform.rotation * Quaternion.Euler(47f, 214f, 0f); }
        }

        /// <summary>To the end of the rail and back, with a stop at the platform.</summary>
        class Transit : MonoBehaviour
        {
            public Vector3 rail;
            float time;
            void Update()
            {
                time += Time.deltaTime;
                // Away through the hull, round the ring, and in again on the other side
                const float Far = 300f, Rides = 26f, Waits = 9f;
                float t = Mathf.Repeat(time, Rides * 2f + Waits), z;
                if (t < Rides) { float u = 1f - t / Rides; z = Platform.z + Far * u * u; }
                else if (t < Rides + Waits) z = Platform.z;
                else { float u = (t - Rides - Waits) / Rides; z = Platform.z - Far * u * u; }
                transform.localPosition = new Vector3(rail.x, rail.y, z);
                bool on = z < Begin + 2f && z > End - 8f;
                foreach (Transform c in transform) if (c.gameObject.activeSelf != on) c.gameObject.SetActive(on);
            }
        }
    }
}
