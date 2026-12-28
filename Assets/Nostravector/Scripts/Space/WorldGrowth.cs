using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What stands on the ground of a world: trees, mushrooms, cactus, spires of ice and glass, stones and grass, in the colours of that
    /// world and different on each. They are drawn once, and a tile of ground then sows them where they would grow, always in the same places.
    /// </summary>
    public class WorldGrowth
    {
        public class Crowd
        {
            public readonly List<Vector3> points = new List<Vector3>(), normals = new List<Vector3>();
            public readonly List<Color32> colours = new List<Color32>();
            public readonly List<Vector4> shine = new List<Vector4>();
            public readonly List<int> faces = new List<int>();
        }

        class Prop
        {
            public Vector3[] points, normals;
            public Color32[] colours;
            public float[] shine;
            public int[] faces;
            /// <summary>For every ten thousand square metres. Where: from so high to so high as a part of the peaks, on ground not steeper than this, and how moist.</summary>
            public float often, from, to, steep, moist = -1f;
            public Vector2 size = new Vector2(0.75f, 1.35f);
            public float lean, sunk;
            /// <summary>What it gives when it is broken up, and metres from its middle to where one can stand, for one of size 1. 0 for what nobody walks into.</summary>
            public string gives;
            public float girth;
        }

        /// <summary>A tree or a stone as somebody on foot meets it.</summary>
        public class Rooted { public Vector3 way; public float size, girth, high; public string gives; public bool Tree => gives == "wood"; }

        readonly WorldRelief relief;
        readonly List<Prop> big = new List<Prop>(), small = new List<Prop>();
        readonly List<(string id, float chance)> ores = new List<(string, float)>();
        static readonly Dictionary<string, WorldGrowth> known = new Dictionary<string, WorldGrowth>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => known.Clear();

        public static WorldGrowth Of(WorldRelief relief)
        {
            string key = relief.world.id + relief.world.seed;
            return known.TryGetValue(key, out var g) ? g : known[key] = new WorldGrowth(relief);
        }

        // ------------------------------------------------------------ the shapes

        /// <summary>What a pen has drawn, ready to be sown. The higher a point, the further the wind moves it.</summary>
        static Prop Cut(Pen pen, float often, float sway, float glow)
        {
            var p = new Prop { often = often, from = -1f, to = 2f, steep = 0.30f };
            var points = new List<Vector3>(); var normals = new List<Vector3>(); var colours = new List<Color32>(); var shine = new List<float>(); var faces = new List<int>();
            void Take(Pen.Layer l, float s)
            {
                int first = points.Count;
                points.AddRange(l.points); normals.AddRange(l.normals); colours.AddRange(l.colours);
                for (int i = 0; i < l.points.Count; i++) shine.Add(s);
                foreach (int t in l.triangles) faces.Add(first + t);
            }
            Take(pen.solid, 0f);
            foreach (var pair in pen.glows)
            {
                var c = pair.Key;
                int first = points.Count;
                Take(pair.Value, glow);
                while (colours.Count < points.Count) colours.Add(c);
                for (int i = first; i < colours.Count; i++) colours[i] = c;
            }
            float top = 0.1f;
            foreach (var q in points) top = Mathf.Max(top, q.y);
            for (int i = 0; i < colours.Count; i++) { var c = colours[i]; float k = Mathf.Clamp01(points[i].y / top); c.a = (byte)(255f * Mathf.Clamp01(sway * k * k)); colours[i] = c; }
            p.points = points.ToArray(); p.normals = normals.ToArray(); p.colours = colours.ToArray(); p.shine = shine.ToArray(); p.faces = faces.ToArray();
            return p;
        }

        WorldGrowth(WorldRelief relief)
        {
            this.relief = relief;
            var w = relief.world;
            if (relief.gas) return;
            var luck = new System.Random(w.seed * 31 + 7);
            float Next(float a, float b) => a + (b - a) * (float)luck.NextDouble();
            Color low = Galaxy.Colour(w.low, new Color(0.3f, 0.35f, 0.25f)), leaf = Galaxy.Colour(w.forest, low), rock = Galaxy.Colour(w.rock, new Color(0.35f, 0.33f, 0.32f)), mid = Galaxy.Colour(w.mid, low), snow = Galaxy.Colour(w.snow, Color.white), air = Galaxy.Colour(w.atmosphere, new Color(0.6f, 0.7f, 0.9f));
            Color Turned(Color c, float hue, float full, float light) { Color.RGBToHSV(c, out float h, out float s, out float v); return Color.HSVToRGB(Mathf.Repeat(h + hue, 1f), Mathf.Clamp01(s * full), Mathf.Clamp01(v * light)); }
            // On one world in two the leaves are not green at all
            float odd = luck.Next(2) == 0 ? Next(-0.06f, 0.06f) : Next(0.12f, 0.88f);
            if (w.id == "earth") odd = 0f;
            bool ours = w.id == "earth";
            Color crown = Turned(leaf, odd, ours ? 0.95f : 1.15f, ours ? 1.10f : 1.55f), crown2 = Turned(low, odd + Next(-0.07f, 0.07f), ours ? 0.90f : 1.05f, ours ? 1.0f : 1.35f), bark = Color.Lerp(new Color(0.30f, 0.22f, 0.16f), rock, 0.45f), flower = Turned(crown, Next(0.3f, 0.7f), 1.2f, 1.5f), lamp = Turned(air, Next(-0.15f, 0.15f), 1.5f, 1.6f);
            // Only what stands higher than a knee is in anybody's way
            Prop Felled(Prop p, string gives, float girth) { if (girth > 0.18f) { p.gives = gives; p.girth = girth; } return p; }
            Prop Stone(float wide, float often, int seed, Color c)
            {
                var pen = new Pen().Seed(seed);
                pen.Paint(c).Boulder(new Vector3(0f, wide * 0.22f, 0f), new Vector3(wide, wide * 0.72f, wide * 0.86f), 0.34f);
                if (wide > 2f) pen.Paint(Pen.Shade(c, 0.86f)).Boulder(new Vector3(wide * 0.52f, wide * 0.10f, wide * 0.2f), new Vector3(wide * 0.5f, wide * 0.42f, wide * 0.5f), 0.36f);
                var p = Cut(pen, often, 0f, 0f);
                p.steep = 0.55f; p.size = new Vector2(0.45f, 1.7f); p.lean = 14f; p.sunk = wide * 0.10f;
                if (wide > 1f) { p.gives = "stone"; p.girth = wide * 0.44f; }
                return p;
            }
            Prop Tuft(Color c, float tall, float often, int blades, bool head)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                for (int i = 0; i < blades; i++)
                {
                    float a = i * 2.4f + pen.Next() * 0.8f, r = 0.05f + 0.16f * pen.Next(), h = tall * pen.Next(0.6f, 1.2f), bend = h * pen.Next(0.25f, 0.6f);
                    Vector3 foot = new Vector3(Mathf.Cos(a) * r, -0.05f, Mathf.Sin(a) * r), way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new Vector3(-way.z, 0f, way.x) * (0.022f + 0.02f * tall);
                    Vector3 half = foot + way * (bend * 0.3f) + Vector3.up * (h * 0.6f), tip = foot + way * bend + Vector3.up * h;
                    pen.Paint(Pen.Shade(c, pen.Next(0.6f, 0.8f))).Quad(foot - side, half - side * 0.7f, half + side * 0.7f, foot + side);
                    pen.Paint(Pen.Shade(c, pen.Next(0.95f, 1.2f))).Triangle(half - side * 0.7f, tip, half + side * 0.7f);
                    if (head && i % 3 == 0) pen.Paint(flower).Dome(tip, Vector3.one * (0.05f + 0.03f * pen.Next()), -1f, 1f, 5, 2);
                }
                var p = Cut(pen, often, 0.55f, 0f);
                p.steep = 0.24f; p.from = relief.wet ? 0.012f : -1f; p.to = 0.42f;
                return p;
            }
            Prop Broad(float tall, float often)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                pen.Paint(bark).Tube(new Vector3(0f, -0.6f, 0f), new Vector3(0.2f, tall * 0.42f, 0.1f), tall * 0.042f, tall * 0.026f, 7, false).Tube(new Vector3(0.2f, tall * 0.42f, 0.1f), new Vector3(-0.1f, tall * 0.70f, 0f), tall * 0.026f, tall * 0.012f, 6, false);
                for (int i = 0; i < 4; i++) { float a = i * 1.7f; pen.Tube(new Vector3(0.1f, tall * (0.36f + 0.06f * i), 0f), new Vector3(Mathf.Cos(a) * tall * 0.20f, tall * (0.56f + 0.05f * i), Mathf.Sin(a) * tall * 0.20f), tall * 0.014f, tall * 0.005f, 5, false); }
                for (int i = 0; i < 7; i++)
                {
                    float a = i * 2.4f, r = i == 0 ? 0f : tall * pen.Next(0.12f, 0.24f), s = tall * pen.Next(0.24f, 0.36f);
                    pen.Paint(Color.Lerp(crown, crown2, pen.Next())).Boulder(new Vector3(Mathf.Cos(a) * r, tall * (0.62f + 0.05f * (i % 4)), Mathf.Sin(a) * r), new Vector3(s, s * 0.66f, s), 0.42f, 0.30f);
                }
                return Felled(Cut(pen, often, 0.35f, 0f), "wood", tall * 0.042f + 0.08f);
            }
            Prop Fronds(float tall, float often)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                var from = new Vector3(0f, -0.5f, 0f);
                for (int i = 0; i < 5; i++) { var to = new Vector3(Mathf.Pow((i + 1) / 5f, 2f) * tall * 0.16f, (i + 1) / 5f * tall * 0.86f, 0f); pen.Paint(Pen.Shade(bark, i % 2 == 0 ? 1.1f : 0.85f)).Tube(from, to, tall * (0.034f - i * 0.004f), tall * (0.030f - i * 0.004f), 7, false); from = to; }
                for (int i = 0; i < 9; i++)
                {
                    float a = i / 9f * Mathf.PI * 2f, far = tall * pen.Next(0.30f, 0.42f);
                    var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); var side = new Vector3(-way.z, 0f, way.x) * (tall * 0.045f);
                    Vector3 half = from + way * (far * 0.55f) + Vector3.up * (tall * 0.10f), tip = from + way * far - Vector3.up * (tall * 0.10f);
                    pen.Paint(Color.Lerp(crown, crown2, pen.Next())).Quad(from - side * 0.3f, half - side, half + side, from + side * 0.3f).Triangle(half - side, tip, half + side);
                    pen.Quad(from + side * 0.3f, half + side, half - side, from - side * 0.3f).Triangle(half + side, tip, half - side);
                }
                return Felled(Cut(pen, often, 0.5f, 0f), "wood", tall * 0.034f + 0.08f);
            }
            Prop Mushroom(float tall, float often, bool lit)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                Color cap = Turned(crown, 0.08f, 1.1f, 1.1f), stem = Color.Lerp(snow, crown2, 0.35f);
                pen.Paint(stem).Tube(new Vector3(0f, -0.5f, 0f), new Vector3(0.15f, tall * 0.5f, 0f), tall * 0.05f, tall * 0.032f, 9, false).Tube(new Vector3(0.15f, tall * 0.5f, 0f), new Vector3(0f, tall * 0.86f, 0.1f), tall * 0.032f, tall * 0.045f, 9, false);
                pen.Paint(cap).Dome(new Vector3(0f, tall * 0.80f, 0f), new Vector3(tall * 0.34f, tall * 0.22f, tall * 0.34f), 0f, 1f, 16, 5);
                pen.Paint(Pen.Shade(stem, 0.75f)).Tube(new Vector3(0f, tall * 0.80f, 0f), new Vector3(0f, tall * 0.78f, 0f), tall * 0.34f, tall * 0.06f, 16, false);
                for (int i = 0; i < 9; i++) { float a = i * 2.4f, r = tall * (0.08f + 0.022f * i); if (lit) pen.Shine(lamp); else pen.Paint(flower); pen.Dome(new Vector3(Mathf.Cos(a) * r, tall * (0.80f + 0.22f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(r / (tall * 0.34f), 2f)))), Mathf.Sin(a) * r), Vector3.one * (tall * 0.022f), -0.3f, 1f, 6, 2); }
                if (lit) pen.Shine(lamp).Ring(new Vector3(0f, tall * 0.795f, 0f), tall * 0.30f, tall * 0.33f, 0.03f, 18);
                return Felled(Cut(pen, often, 0.18f, 1.6f), "wood", tall * 0.05f + 0.08f);
            }
            Prop Spires(Color c, float tall, float often, bool lit, int many)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                for (int i = 0; i < many; i++)
                {
                    float a = i * 2.4f, r = i == 0 ? 0f : tall * pen.Next(0.06f, 0.16f), h = tall * (i == 0 ? 1f : pen.Next(0.3f, 0.7f));
                    var way = new Vector3(Mathf.Cos(a) * pen.Next(0.05f, 0.4f), 1f, Mathf.Sin(a) * pen.Next(0.05f, 0.4f)).normalized;
                    var foot = new Vector3(Mathf.Cos(a) * r, -0.3f, Mathf.Sin(a) * r);
                    pen.Paint(Pen.Shade(c, pen.Next(0.8f, 1.15f))).Crystal(foot, way, h * 0.10f + 0.05f, h);
                    if (lit && i % 2 == 0) pen.Shine(lamp).Crystal(foot + way * (h * 0.62f), way, h * 0.055f + 0.02f, h * 0.42f);
                }
                var p = Cut(pen, often, 0f, 1.3f);
                p.steep = 0.5f; p.lean = 9f;
                return Felled(p, "stone", tall * 0.13f + 0.05f);
            }
            Prop Columns(Color c, float tall, float often)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                for (int i = 0; i < 9; i++) { float a = i * 2.4f, r = Mathf.Sqrt(i) * tall * 0.10f, h = tall * pen.Next(0.35f, 1f) * (1f - 0.05f * i); var at = new Vector3(Mathf.Cos(a) * r, -0.8f, Mathf.Sin(a) * r); pen.Paint(Pen.Shade(c, pen.Next(0.75f, 1.2f))).Tube(at, at + Vector3.up * (h + 0.8f), tall * 0.075f, tall * 0.072f, 6); }
                var p = Cut(pen, often, 0f, 0f); p.steep = 0.6f; return Felled(p, "stone", tall * 0.30f);
            }
            Prop Cactus(float tall, float often)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                Color c = Turned(leaf.maxColorComponent > 0.05f && w.forest.Length > 0 ? leaf : new Color(0.32f, 0.44f, 0.26f), odd * 0.3f, 0.9f, 1.3f);
                void Limb(Vector3 a, Vector3 b, float r) { pen.Paint(Pen.Shade(c, pen.Next(0.85f, 1.1f))).Tube(a, b, r, r * 0.94f, 9, false).Dome(b, new Vector3(r * 0.94f, r, r * 0.94f), 0f, 1f, 9, 3); }
                Limb(new Vector3(0f, -0.4f, 0f), new Vector3(0f, tall, 0f), tall * 0.075f);
                for (int i = 0; i < 3; i++) { float a = i * 2.2f, y = tall * (0.32f + 0.14f * i), r = tall * 0.24f; var elbow = new Vector3(Mathf.Cos(a) * r, y + tall * 0.06f, Mathf.Sin(a) * r); Limb(new Vector3(0f, y, 0f), elbow, tall * 0.05f); Limb(elbow, elbow + Vector3.up * (tall * 0.32f), tall * 0.05f); }
                pen.Paint(flower).Dome(new Vector3(0f, tall * 1.04f, 0f), Vector3.one * (tall * 0.05f), 0f, 1f, 7, 3);
                return Felled(Cut(pen, often, 0.04f, 0f), "cloth", tall * 0.09f + 0.05f);
            }
            Prop Arch(Color c, float tall, float often)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                Vector3 On(float u) => new Vector3(Mathf.Cos(u * Mathf.PI) * tall * 0.75f, Mathf.Sin(u * Mathf.PI) * tall - 1f, Mathf.Sin(u * 5f) * tall * 0.07f);
                for (int i = 0; i < 9; i++) { float u = (i + 0.5f) / 9f, s = tall * Mathf.Lerp(0.40f, 0.24f, Mathf.Sin(u * Mathf.PI)) * pen.Next(0.85f, 1.2f); pen.Paint(Pen.Shade(c, pen.Next(0.85f, 1.12f))).Boulder(On(u), new Vector3(s * 1.2f, s, s), 0.30f); }
                var p = Cut(pen, often, 0f, 0f); p.steep = 0.4f; p.size = new Vector2(0.6f, 1.5f); return p;
            }
            Prop Bulb(float tall, float often)
            {
                var pen = new Pen().Seed(luck.Next(9999));
                for (int i = 0; i < 5; i++)
                {
                    float a = i * 2.4f, r = tall * 0.12f * Mathf.Sqrt(i), h = tall * pen.Next(0.45f, 1f);
                    Vector3 foot = new Vector3(Mathf.Cos(a) * r, -0.2f, Mathf.Sin(a) * r), top = foot + new Vector3(Mathf.Cos(a) * h * 0.18f, h, Mathf.Sin(a) * h * 0.18f);
                    pen.Paint(crown2).Tube(foot, top, tall * 0.025f, tall * 0.012f, 5, false);
                    pen.Shine(lamp).Dome(top, Vector3.one * (tall * 0.09f), -1f, 1f, 9, 5);
                }
                return Cut(pen, often, 0.5f, 1.1f);
            }

            Color stone = Pen.Shade(Color.Lerp(rock, mid, 0.25f), 1.15f), ground = Color.Lerp(low, mid, 0.4f);
            big.Add(Stone(4.6f, 2.2f, 11, stone)); big.Add(Stone(2.1f, 5f, 12, stone));
            small.Add(Stone(0.42f, 160f, 13, stone)); small.Add(Stone(0.16f, 420f, 14, Color.Lerp(stone, ground, 0.5f)));
            switch (relief.sort)
            {
                case "lush":
                    bool caps = luck.Next(3) == 0 && relief.world.id != "earth";
                    big.Add(caps ? Mushroom(Next(8f, 14f), 9f, luck.Next(2) == 0) : Broad(Next(9f, 14f), 16f)); big.Add(luck.Next(2) == 0 ? Broad(Next(5f, 8f), 15f) : Fronds(Next(7f, 12f), 12f));
                    big[2].moist = 0.44f; big[3].moist = 0.30f;
                    bool earth = relief.world.id == "earth";
                    small.Add(Tuft(Turned(crown2, 0f, 1f, 0.95f), 0.42f, 2300f, 7, false)); small.Add(Tuft(Turned(crown, 0f, 1f, 0.9f), 0.95f, 260f, 9, true)); small.Add(Bulb(0.8f, luck.Next(3) == 0 && !earth ? 40f : 0f));
                    // There are deserts and ice on this one
                    if (earth) { small[2].moist = 0.24f; small[3].moist = 0.30f; }
                    break;
                case "ocean":
                    big.Add(Fronds(Next(8f, 13f), 26f)); big.Add(Broad(Next(5f, 8f), 8f)); big.Add(Arch(stone, 11f, 0.5f));
                    small.Add(Tuft(crown2, 0.5f, 1700f, 7, true)); small.Add(Bulb(0.7f, 30f));
                    break;
                case "arid":
                    big.Add(Cactus(Next(4f, 7f), 5f)); big.Add(Arch(stone, Next(12f, 20f), 0.55f)); big.Add(Columns(stone, Next(7f, 12f), 0.8f));
                    small.Add(Tuft(Color.Lerp(Pen.Shade(mid, 0.85f), new Color(0.50f, 0.46f, 0.26f), 0.5f), 0.55f, 120f, 9, false)); small.Add(Cactus(0.7f, 24f));
                    break;
                case "lava":
                    big.Add(Spires(Pen.Shade(rock, 0.9f), Next(9f, 16f), 3.5f, true, 7)); big.Add(Columns(Pen.Shade(rock, 1.25f), Next(6f, 11f), 3f)); big.Add(Arch(Pen.Shade(rock, 1.1f), 14f, 0.4f));
                    small.Add(Spires(Pen.Shade(rock, 0.8f), 1.1f, 60f, true, 5));
                    break;
                case "toxic":
                    big.Add(Mushroom(Next(9f, 17f), 9f, true)); big.Add(Bulb(Next(3f, 5f), 9f)); big.Add(Arch(stone, 13f, 0.4f));
                    small.Add(Tuft(crown2, 0.6f, 520f, 8, true)); small.Add(Mushroom(0.8f, 70f, true));
                    break;
                case "frozen":
                    big.Add(Spires(Color.Lerp(snow, air, 0.35f), Next(7f, 13f), 5f, luck.Next(2) == 0, 8)); big.Add(Spires(Color.Lerp(snow, air, 0.2f), 3.4f, 9f, false, 6));
                    small.Add(Spires(Color.Lerp(snow, air, 0.3f), 0.7f, 90f, false, 5));
                    break;
                default:
                    big.Add(Columns(stone, Next(6f, 12f), 0.7f)); big.Add(Spires(Color.Lerp(stone, lamp, 0.3f), Next(4f, 9f), luck.Next(2) == 0 ? 1.2f : 0f, true, 6)); big.Add(Arch(stone, Next(10f, 22f), 0.35f));
                    small.Add(Spires(Color.Lerp(stone, lamp, 0.4f), 0.6f, 9f, true, 4));
                    break;
            }
            if (relief.wet) foreach (var p in big) p.from = Mathf.Max(p.from, p.steep >= 0.5f ? 0.004f : 0.026f);

            void Ore(string id, float chance) => ores.Add((id, chance));
            Ore("iron", 0.26f); Ore("crystal", 0.24f); Ore("coal", 0.12f); Ore("gold", 0.10f); Ore("lapis", 0.08f); Ore("emerald", relief.sort is "lush" or "toxic" ? 0.12f : 0.03f); Ore("ruby", relief.sort is "lava" or "arid" ? 0.12f : 0.03f);
            Ore("sapphire", relief.sort is "ocean" or "frozen" ? 0.12f : 0.03f); Ore("diamond", relief.sort is "frozen" or "barren" ? 0.05f : 0.02f); Ore("obsidian", relief.sort == "lava" ? 0.14f : 0f); Ore("sunstone", relief.sort is "lava" or "arid" ? 0.02f : 0.005f); Ore("lunar", relief.sort == "barren" ? 0.03f : 0.004f);
            // The best there is, and nowhere else
            if (relief.world.id == "carax") Ore("carax", 0.17f);
        }

        // ------------------------------------------------------------ sowing

        /// <summary>Beside the game: everything that stands on one tile, as seen from its middle.</summary>
        /// <param name="cleared">True where nothing may stand any more: in a house, or where somebody felled it. Null for nowhere.</param>
        public (Crowd, List<WorldLand.Deposit>, List<Rooted>) Sow(int seed, float size, Vector3 way, bool trees, bool grass, Func<float, float, Vector3> at, Func<Vector3, float, bool> cleared = null)
        {
            var crowd = new Crowd();
            List<WorldLand.Deposit> deposits = null;
            var rooted = new List<Rooted>();
            var luck = new System.Random(unchecked(seed * 486187739 + relief.world.seed));
            float area = size * size / 10000f, sparing = PhoneGraphics.Sparing ? 0.4f : 1f;
            void All(List<Prop> props, float part)
            {
                foreach (var p in props)
                {
                    float want = p.often * area * part;
                    int many = (int)want + (luck.NextDouble() < want - (int)want ? 1 : 0);
                    for (int i = 0; i < many; i++) One(p, luck, way, at, crowd, rooted, cleared);
                }
            }
            if (trees)
            {
                All(big, 1f);
                if (ores.Count > 0 && luck.NextDouble() < 0.62)
                {
                    float u = (float)luck.NextDouble(), v = (float)luck.NextDouble(), roll = 0f;
                    foreach (var o in ores) roll += o.chance;
                    roll *= (float)luck.NextDouble();
                    string id = ores[0].id;
                    foreach (var o in ores) { id = o.id; if ((roll -= o.chance) <= 0f) break; }
                    var d = at(u, v);
                    if (!relief.Drowned(d) && Vector3.Dot(relief.Normal(d, 4f), d) > 0.72f) deposits = new List<WorldLand.Deposit> { new WorldLand.Deposit { way = d, id = id, many = 2 + luck.Next(4) } };
                }
            }
            if (grass) All(small, sparing);
            return (crowd, deposits, rooted);
        }

        void One(Prop p, System.Random luck, Vector3 way, Func<float, float, Vector3> at, Crowd into, List<Rooted> rooted, Func<Vector3, float, bool> cleared)
        {
            float u = (float)luck.NextDouble(), v = (float)luck.NextDouble(), turn = (float)luck.NextDouble() * 360f, size = Mathf.Lerp(p.size.x, p.size.y, (float)(luck.NextDouble() * luck.NextDouble()) * 1.2f), pick = (float)luck.NextDouble();
            float shade = 0.86f + 0.28f * (float)luck.NextDouble();
            var d = at(u, v);
            float h = relief.Height(d), t = h / relief.high;
            if (t < p.from || t > p.to || (relief.wet && h < 0.35f)) return;
            // They thin out toward the edge of where they grow
            if (p.moist >= 0f && relief.Moist(d) + (pick - 0.5f) * 0.22f < p.moist) return;
            if (p.to < 1f && pick > (p.to - t) * 8f) return;
            var n = relief.Normal(d, 2.5f);
            if (1f - Vector3.Dot(n, d) > p.steep * 0.6f) return;
            if (cleared != null && cleared(d, p.girth * size * 0.6f)) return;
            if (p.gives != null) rooted.Add(new Rooted { way = d, size = size, girth = p.girth * size, high = h, gives = p.gives });
            var up = p.lean > 0f ? Vector3.Slerp(d, n, 0.8f) : Vector3.Slerp(d, n, 0.25f);
            var stands = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(p.lean * (pick - 0.5f) * 2f, turn, p.lean * (u - 0.5f) * 2f);
            var foot = (d - way) * relief.radius + d * (h - p.sunk * size);
            int first = into.points.Count;
            for (int i = 0; i < p.points.Length; i++)
            {
                into.points.Add(foot + stands * (p.points[i] * size));
                into.normals.Add(stands * p.normals[i]);
                var c = p.colours[i];
                into.colours.Add(new Color32((byte)Mathf.Min(255f, c.r * shade), (byte)Mathf.Min(255f, c.g * shade), (byte)Mathf.Min(255f, c.b * shade), c.a));
                into.shine.Add(new Vector4(p.shine[i], 0f, 0f, 0f));
            }
            foreach (int f in p.faces) into.faces.Add(first + f);
        }

        // ------------------------------------------------------------ what can be picked up

        public Transform Show(WorldLand.Deposit d, Transform parent, Vector3 at)
        {
            var o = new GameObject("Deposit").transform;
            o.SetParent(parent, false);
            o.localPosition = at;
            o.localRotation = Quaternion.FromToRotation(Vector3.up, d.way);
            var pen = new Pen().Seed(d.id.Length * 71 + d.many);
            var c = Items.Get(d.id).colour;
            if (d.id == "carax") { OreField.Draw(pen, d.id, d.many % 3); Shown.Under(o, pen, "Deposit", false); return o; }
            pen.Paint(new Color(0.24f, 0.23f, 0.23f)).Boulder(new Vector3(0f, 0.18f, 0f), new Vector3(1.5f, 0.8f, 1.3f), 0.3f);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 2.4f, h = pen.Next(0.5f, 1.25f);
                var way = new Vector3(Mathf.Cos(a) * 0.5f, 1f, Mathf.Sin(a) * 0.5f).normalized;
                pen.Paint(c).Crystal(new Vector3(Mathf.Cos(a) * 0.34f, 0.25f, Mathf.Sin(a) * 0.34f), way, 0.13f, h);
                if (i % 2 == 0) pen.Shine(Color.Lerp(c, Color.white, 0.25f)).Crystal(new Vector3(Mathf.Cos(a) * 0.34f, 0.25f, Mathf.Sin(a) * 0.34f) + way * (h * 0.55f), way, 0.085f, h * 0.55f);
            }
            Shown.Under(o, pen, "Deposit", false);
            return o;
        }
    }
}
