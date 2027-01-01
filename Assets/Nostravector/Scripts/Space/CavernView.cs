using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>A floor of the mountain in the scene: its rock, what stands in it, its torches and pools, and the light on everybody in it.</summary>
    public partial class CavernView
    {
        public readonly Cavern cave;
        public readonly Transform root;
        readonly Material skin;
        readonly List<Cavern.Glow> fires = new List<Cavern.Glow>();
        readonly Streak[] flames, embers;
        readonly Vector3[] motes;
        readonly float[] lives;
        readonly Light[] lamps = new Light[4];
        Transform closed, opened;
        /// <summary>How angry the mountain is, 0 to 1, and a flash that dies away by itself.</summary>
        public float anger, flash;
        /// <summary>The lamps are out, all but a little.</summary>
        public float hush;
        float beat;

        static readonly int Vein = Shader.PropertyToID("_Vein"), Dark = Shader.PropertyToID("_Dark"), Gloss = Shader.PropertyToID("_Gloss"), Beat = Shader.PropertyToID("_Beat"),
            LampId = Shader.PropertyToID("_NVLamp"), LampColour = Shader.PropertyToID("_NVLampColor"), FogId = Shader.PropertyToID("_NVFogParams");

        public CavernView(Cavern cave, Transform parent)
        {
            this.cave = cave;
            root = new GameObject(cave.look.name).transform;
            root.SetParent(parent, false);
            skin = new Material(Resources.Load<Material>("Space/Cave")) { name = cave.look.name };
            skin.SetColor(Vein, cave.look.vein); skin.SetColor(Dark, cave.look.dark); skin.SetFloat(Gloss, cave.look.gloss); skin.SetFloat(Beat, 0f);
            // One sees from one end of the hangar to the other
            if (cave.dock) { skin.SetFloat("_Murk", 0.007f); skin.SetFloat("_Plate", 0.8f); }
            var rock = new Rock(cave);
            if (cave.aboard) rock.rough = 0f;
            if (cave.Bare) { } else if (cave.camp) Field(rock); else if (cave.throne) Chamber(rock); else Halls(rock);
            if (!cave.Bare) Hang(rock.Make(cave.look.name), "Rock");
            Stand();

            foreach (var g in cave.glows) if (g.fire) fires.Add(g);
            flames = new Streak[fires.Count * 2];
            for (int i = 0; i < flames.Length; i++) flames[i] = Streak.Begin(root, i % 2 == 0 ? cave.look.lamp : Color.Lerp(cave.look.lamp, Color.white, 0.55f), Streak.Kind.Ball, "Flame");
            embers = new Streak[cave.aboard || cave.Bare && cave.tower < 0 ? 0 : PhoneGraphics.Sparing ? 14 : 34];
            motes = new Vector3[embers.Length]; lives = new float[embers.Length];
            bool ash = cave.floor == 2;
            for (int i = 0; i < embers.Length; i++) embers[i] = Streak.Begin(root, ash && i % 3 > 0 ? new Color(0.42f, 0.38f, 0.35f) : cave.look.vein, Streak.Kind.Ball, "Ember");
            for (int i = 0; i < lamps.Length; i++)
            {
                lamps[i] = new GameObject("Lamp").AddComponent<Light>();
                lamps[i].transform.SetParent(root, false);
                lamps[i].type = LightType.Point; lamps[i].shadows = LightShadows.None;
            }
            Shader.SetGlobalVector(FogId, Vector4.zero);
        }

        public void Remove()
        {
            Shader.SetGlobalVector(LampColour, Vector4.zero);
            if (skin != null) Object.Destroy(skin);
            if (root != null) Object.Destroy(root.gameObject);
        }

        void Hang(Mesh mesh, string name)
        {
            var o = Shown.Mesh(root, mesh, skin, name, false);
            o.GetComponent<MeshRenderer>().receiveShadows = true;
        }

        // ------------------------------------------------------------ the rock

        /// <summary>One skin over the whole floor: corners that lie on top of each other are one, everything is pushed a little out of shape, and lit.</summary>
        class Rock
        {
            readonly Cavern cave;
            readonly List<Vector3> flat = new List<Vector3>(), normals = new List<Vector3>();
            readonly List<Color32> colours = new List<Color32>();
            readonly List<float> heat = new List<float>();
            readonly List<int> triangles = new List<int>();
            readonly Dictionary<(int, int, int, int), int> known = new Dictionary<(int, int, int, int), int>();
            public float rough = 0.62f;

            public Rock(Cavern cave) { this.cave = cave; }

            int Corner(Vector3 p, Color c, float hot, int part)
            {
                var key = (Mathf.RoundToInt(p.x * 50f), Mathf.RoundToInt(p.y * 50f), Mathf.RoundToInt(p.z * 50f), part);
                if (known.TryGetValue(key, out int k)) return k;
                known[key] = k = flat.Count;
                flat.Add(p); normals.Add(Vector3.zero); colours.Add(c); heat.Add(hot);
                return k;
            }

            /// <param name="part">Parts that meet in an edge, and not in a curve, have different numbers.</param>
            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 facing, System.Func<Vector3, (Color c, float hot)> look, int part = 0)
            {
                int[] k = new int[4];
                var p = new[] { a, b, c, d };
                for (int i = 0; i < 4; i++) { var (q, hot) = look(p[i]); k[i] = Corner(p[i], q, hot, part); }
                var n = Vector3.Cross(c - a, d - b);
                if (Vector3.Dot(n, facing) < 0f) { (k[1], k[3]) = (k[3], k[1]); }
                foreach (int i in new[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(k[i]);
            }

            static float Bumps(Vector3 p, float salt) =>
                (Mathf.PerlinNoise(p.x * 0.31f + salt + p.y * 0.17f, p.z * 0.31f + salt * 1.7f - p.y * 0.23f) - 0.5f) * 1.25f + (Mathf.PerlinNoise(p.x * 0.83f - salt + p.y * 0.61f, p.z * 0.83f + salt + p.y * 0.47f) - 0.5f) * 0.6f;

            Vector3 Pushed(Vector3 p)
            {
                // The floor stays where the feet are
                float free = Mathf.Clamp01(p.y / 1.6f);
                return p + new Vector3(Bumps(p, 11f) * free, p.y < 0.01f ? 0.05f * Bumps(p, 5f) : Bumps(p, 29f) * free * 0.8f, Bumps(p, 47f) * free) * rough;
            }

            public Mesh Make(string name)
            {
                var points = new List<Vector3>(flat.Count);
                foreach (var p in flat) points.Add(Pushed(p));
                for (int i = 0; i < triangles.Count; i += 3)
                {
                    int a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                    var n = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
                    normals[a] += n; normals[b] += n; normals[c] += n;
                }
                var lit = new List<Vector4>(points.Count);
                for (int i = 0; i < points.Count; i++)
                {
                    normals[i] = normals[i].normalized;
                    var l = cave.Lit(points[i], normals[i]) + Rest(cave);
                    lit.Add(new Vector4(l.x, l.y, l.z, heat[i]));
                }
                var mesh = new Mesh { name = name, indexFormat = points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetColors(colours); mesh.SetUVs(0, lit); mesh.SetTriangles(triangles, 0);
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        /// <summary>What light is left where no lamp reaches.</summary>
        static Vector3 Rest(Cavern cave)
        {
            // Out in the open there is always the evening sky
            if (cave.camp) return cave.bastion.rest;
            if (cave.tower == 0) return CaraxTower.Rest;
            if (cave.house) return Commons.Rest;
            if (cave.hold) return Gaol.Rest;
            if (cave.dock) return new Vector3(0.62f, 0.54f, 0.60f);
            // Down in the ice only the lamps light it, and what is in the cracks stays there
            var c = (Color.Lerp(Color.Lerp(cave.look.lamp, cave.look.vein, cave.deep || cave.aboard ? 0.04f : 0.25f), Color.white, 0.42f) * 0.74f).linear;
            return new Vector3(c.r, c.g, c.b) * cave.look.light;
        }

        void Halls(Rock rock)
        {
            var l = cave.look;
            const int N = 4, Up = 4;
            const float C = Cavern.Cell, S = C / N;
            (Color, float) Ground(Vector3 p)
            {
                float worn = Mathf.PerlinNoise(p.x * 0.21f + 3f, p.z * 0.21f + 8f), hot = l.heat * Mathf.SmoothStep(0f, 1f, (worn - 0.42f) * 4f);
                return (Color.Lerp(l.floor, l.rock, worn * 0.5f), hot);
            }
            (Color, float) Wall(Vector3 p) => (Pen.Shade(l.rock, 0.82f + 0.36f * Mathf.PerlinNoise(p.x * 0.4f + p.y * 0.5f, p.z * 0.4f - p.y * 0.3f)), l.heat * Mathf.Clamp01(1.1f - p.y * 0.22f) * Mathf.SmoothStep(0f, 1f, (Mathf.PerlinNoise(p.x * 0.18f + 40f, p.z * 0.18f) - 0.4f) * 4f));
            (Color, float) Roof(Vector3 p) => (Pen.Shade(l.rock, 0.72f), 0f);
            System.Func<Vector3, (Color, float)> floor = Ground, wall = Wall, roof = Roof;
            if (cave.aboard) (floor, wall, roof) = (Plate, Hull, Ceiling);
            for (int x = 0; x < Cavern.Side; x++)
                for (int z = 0; z < Cavern.Side; z++)
                {
                    if (!cave.Open(x, z)) continue;
                    var o = new Vector3(x * C, 0f, z * C);
                    for (int i = 0; i < N; i++)
                        for (int k = 0; k < N; k++)
                        {
                            Vector3 a = o + new Vector3(i * S, 0f, k * S), b = a + new Vector3(0f, 0f, S), c = a + new Vector3(S, 0f, S), d = a + new Vector3(S, 0f, 0f);
                            rock.Quad(a, b, c, d, Vector3.up, floor, 1);
                            Vector3 High(Vector3 p) => new Vector3(p.x, cave.Roof(p.x, p.z), p.z);
                            rock.Quad(High(a), High(b), High(c), High(d), Vector3.down, roof, cave.aboard ? 2 : 0);
                        }
                    foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    {
                        if (cave.Open(x + dx, z + dz)) continue;
                        var from = o + new Vector3(dx > 0 ? C : 0f, 0f, dz > 0 ? C : 0f);
                        var along = dx != 0 ? new Vector3(0f, 0f, S) : new Vector3(S, 0f, 0f);
                        for (int i = 0; i < N; i++)
                            for (int k = 0; k < Up; k++)
                            {
                                Vector3 a = from + along * i + Vector3.up * (Cavern.Brow * k / Up), b = a + along, u = Vector3.up * (Cavern.Brow / Up);
                                rock.Quad(a, a + u, b + u, b, new Vector3(-dx, 0f, -dz), wall);
                            }
                    }
                }
        }

        void Chamber(Rock rock)
        {
            var l = cave.look;
            if (!cave.aboard) rock.rough = 0.8f;
            (Color, float) Ground(Vector3 p)
            {
                if (cave.aboard) return Plate(p);
                float r = new Vector2(p.x - Cavern.Centre.x, p.z - Cavern.Centre.z).magnitude;
                // Outside the ring they fight in, the rock is molten
                if (r > 24.2f && r < Cavern.Arena + 1f && Mathf.Abs(p.x) + Mathf.Max(0f, p.z - Cavern.Centre.z + 20f) > 9f) return (l.floor, 2f);
                float ring = Mathf.Abs(Mathf.Repeat(r, 6f) - 3f);
                return (Pen.Shade(l.floor, ring < 0.6f ? 0.7f : 1f), r > 21f && r < 24.3f ? 1f : 0.55f * Mathf.PerlinNoise(p.x * 0.2f, p.z * 0.2f + 7f));
            }
            (Color, float) Wall(Vector3 p) => cave.aboard ? Hull(p) : (Pen.Shade(l.rock, 0.8f + 0.4f * Mathf.PerlinNoise(p.x * 0.3f + p.y * 0.4f, p.z * 0.3f)), 0.8f * Mathf.Clamp01(1f - p.y * 0.12f));
            // The hall
            const float W = Cavern.HallWide, S = 1.5f;
            for (float z = 0f; z < Cavern.HallLong - 0.1f; z += S)
            {
                for (float x = -W; x < W - 0.1f; x += S)
                {
                    Vector3 a = new Vector3(x, 0f, z), b = new Vector3(x, 0f, z + S), c = new Vector3(x + S, 0f, z + S), d = new Vector3(x + S, 0f, z);
                    rock.Quad(a, b, c, d, Vector3.up, Ground, 1);
                    Vector3 High(Vector3 p) => new Vector3(p.x, 7.2f - 2.4f * p.x * p.x / (W * W), p.z);
                    rock.Quad(High(a), High(b), High(c), High(d), Vector3.down, Wall);
                }
                foreach (float s in new[] { -W, W })
                    for (int k = 0; k < 4; k++) rock.Quad(new Vector3(s, k * 1.2f, z), new Vector3(s, k * 1.2f + 1.2f, z), new Vector3(s, k * 1.2f + 1.2f, z + S), new Vector3(s, k * 1.2f, z + S), new Vector3(-s, 0f, 0f), Wall);
            }
            for (float x = -W; x < W - 0.1f; x += S)
                for (int k = 0; k < 5; k++)
                {
                    float Top(float q) => 7.2f - 2.4f * q * q / (W * W);
                    rock.Quad(new Vector3(x, Top(x) * k / 5f, 0f), new Vector3(x, Top(x) * (k + 1) / 5f, 0f), new Vector3(x + S, Top(x + S) * (k + 1) / 5f, 0f), new Vector3(x + S, Top(x + S) * k / 5f, 0f), Vector3.forward, Wall);
                }
            // The round floor, ring by ring
            const int Round = 84;
            Vector3 On(float r, int i, float y) { float a = i * Mathf.PI * 2f / Round; return Cavern.Centre + new Vector3(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r); }
            var rings = new[] { 0f, 1.5f, 3f, 5f, 7f, 9f, 11f, 13f, 15f, 17f, 19f, 20.8f, 22.4f, 23.9f, 24.6f, 26.2f, Cavern.Arena + 0.8f };
            float Sunk(float r) => r > 24f ? -0.45f : 0f;
            for (int k = 1; k < rings.Length; k++)
                for (int i = 0; i < Round; i++)
                    rock.Quad(On(rings[k - 1], i, Sunk(rings[k - 1])), On(rings[k], i, Sunk(rings[k])), On(rings[k], i + 1, Sunk(rings[k])), On(rings[k - 1], i + 1, Sunk(rings[k - 1])), Vector3.up, Ground, 2);
            // A bridge over the molten ring, from the hall
            for (float z = Cavern.HallLong - 3f; z < 36.4f; z += 1.2f) rock.Quad(new Vector3(-5f, 0.02f, z), new Vector3(-5f, 0.02f, z + 1.2f), new Vector3(5f, 0.02f, z + 1.2f), new Vector3(5f, 0.02f, z), Vector3.up, p => (Pen.Shade(l.floor, 0.85f), cave.aboard ? 0f : 0.5f), 3);
            // The walls, and the roof that closes over them up to a hole through which the sky of Mars looks in
            var profile = new List<(float r, float y)>();
            for (int k = 0; k <= 8; k++) profile.Add((Cavern.Arena + 0.8f * Mathf.Sin(k * 0.9f), -0.6f + k * 1.7f));
            for (int k = 1; k <= 7; k++) { float a = k / 7f * Mathf.PI * 0.40f; profile.Add((Mathf.Cos(a) * Cavern.Arena, 13f + Mathf.Sin(a) * 11f)); }
            for (int k = 1; k < profile.Count; k++)
                for (int i = 0; i < Round; i++)
                {
                    Vector3 a = On(profile[k - 1].r, i, profile[k - 1].y), b = On(profile[k].r, i, profile[k].y), c = On(profile[k].r, i + 1, profile[k].y), d = On(profile[k - 1].r, i + 1, profile[k - 1].y);
                    var m = (a + c) * 0.5f;
                    if (m.z < Cavern.Centre.z && Mathf.Abs(m.x) < W + 0.6f && m.y < 6.6f) continue;
                    rock.Quad(a, b, c, d, Cavern.Centre + Vector3.up * 5f - m, Wall, 4);
                }
        }

        // ------------------------------------------------------------ what stands in it

        /// <summary>Drawn with a pen, and lit like the rock.</summary>
        void Baked(Transform under, Pen pen, string name, float hot = 0f, bool made = false)
        {
            if (!pen.solid.Empty)
            {
                var s = pen.solid;
                var lit = new List<Vector4>(s.points.Count);
                for (int i = 0; i < s.points.Count; i++)
                {
                    var l = cave.Lit(s.points[i], s.normals[i]) + Rest(cave);
                    lit.Add(new Vector4(l.x, l.y, l.z, hot));
                    if (made) { var c = s.colours[i]; c.a = 255; s.colours[i] = c; }
                }
                var mesh = s.Make(name);
                mesh.SetUVs(0, lit);
                Shown.Mesh(under, mesh, skin, name, false);
            }
            foreach (var g in pen.glows) if (!g.Value.Empty) Shown.Mesh(under, g.Value.Make(name + " light"), Shown.Lamp(g.Key), name + " light", false);
        }

        void Stand()
        {
            var l = cave.look;
            var pen = new Pen().Seed(cave.floor * 31 + 5);
            var made = new Pen().Seed(cave.floor * 17 + 9);
            Pen hot = new Pen();
            Color iron = new Color(0.20f, 0.18f, 0.18f), stone = Color.Lerp(l.rock, l.floor, 0.5f);
            if (cave.house) House(made);
            if (cave.hold) Gaol.Draw(made);
            else if (cave.dock) Outpost.Draw(made);
            else if (cave.camp) Pitch(made);
            else if (cave.aboard) { if (cave.throne) Command(made); else { Fits(made); Lift(made, cave.down, cave.downWay, l.lamp, null); } }
            else foreach (var t in cave.things)
            {
                if (t.kind == Cavern.Pool)
                {
                    for (int i = 0; i < 13; i++)
                    {
                        float a = i * Mathf.PI * 2f / 13f;
                        pen.Paint(Pen.Shade(l.rock, 0.7f)).Boulder(t.at + new Vector3(Mathf.Sin(a), 0.02f, Mathf.Cos(a)) * (t.wide - 0.25f), new Vector3(1.15f, 0.7f, 1.0f) * pen.Next(0.8f, 1.25f), 0.22f);
                    }
                    Vector3 Rim(int i) => t.at + new Vector3(Mathf.Sin(i * 0.3927f) * (t.wide - 0.2f), 0.16f, Mathf.Cos(i * 0.3927f) * (t.wide - 0.2f));
                    hot.Paint(l.floor);
                    for (int i = 0; i < 16; i++) hot.Triangle(t.at + new Vector3(0f, 0.16f, 0f), Rim(i), Rim(i + 1));
                }
                else if (t.kind == Cavern.Pillar && !cave.throne)
                {
                    float roof = cave.Roof(t.at.x, t.at.z) + 0.6f;
                    pen.Paint(Pen.Shade(l.rock, 0.9f));
                    if (l.gloss > 0.6f)
                    {
                        // Black glass and basalt grow in six sided columns
                        for (int i = 0; i < 5; i++) { var off = new Vector3(pen.Next(-0.5f, 0.5f), 0f, pen.Next(-0.5f, 0.5f)) * t.wide; pen.Tube(t.at + off, t.at + off + Vector3.up * (i < 2 ? roof : pen.Next(1.2f, 4.5f)), t.wide * 0.5f, t.wide * 0.46f, 6); }
                    }
                    else
                    {
                        pen.Tube(t.at - Vector3.up * 0.1f, t.at + Vector3.up * (roof * 0.32f), t.wide * 1.1f, t.wide * 0.66f, 9, false).Tube(t.at + Vector3.up * (roof * 0.32f), t.at + Vector3.up * (roof * 0.68f), t.wide * 0.66f, t.wide * 0.62f, 9, false).Tube(t.at + Vector3.up * (roof * 0.68f), t.at + Vector3.up * roof, t.wide * 0.62f, t.wide * 1.35f, 9, false);
                        for (int i = 0; i < 3; i++) pen.Boulder(t.at + new Vector3(pen.Next(-1f, 1f), 0.1f, pen.Next(-1f, 1f)) * t.wide, Vector3.one * pen.Next(0.4f, 0.9f), 0.25f);
                    }
                }
                else if (t.kind == Cavern.Glass)
                {
                    int many = 4 + (int)(pen.Next() * 4f);
                    bool shines = l.glass > 0.9f;
                    for (int i = 0; i < many; i++)
                    {
                        var way = new Vector3(pen.Next(-0.55f, 0.55f), 1f, pen.Next(-0.55f, 0.55f));
                        float tall = pen.Next(0.7f, 2.6f);
                        var foot = t.at + new Vector3(pen.Next(-0.5f, 0.5f), -0.05f, pen.Next(-0.5f, 0.5f));
                        (i % 2 == 0 && shines ? pen.Shine(Pen.Shade(l.growth, 0.55f)) : pen.Paint(l.growth)).Crystal(foot, way, tall * 0.11f, tall);
                        if (shines && i % 3 == 0) pen.Shine(l.vein).Dome(foot + way.normalized * (tall + 0.05f), Vector3.one * 0.09f, -1f, 1f, 8, 4);
                    }
                }
                else if (t.kind == Cavern.Basin)
                {
                    made.Paint(Pen.Shade(stone, 1.15f)).Ring(t.at + new Vector3(0f, 0.27f, 0f), t.wide - 0.55f, t.wide - 0.1f, 0.55f, 20).Tube(t.at, t.at + new Vector3(0f, 0.12f, 0f), t.wide - 0.1f, t.wide - 0.1f, 20);
                    made.Shine(new Color(0.16f, 0.62f, 0.78f)).Tube(t.at + new Vector3(0f, 0.12f, 0f), t.at + new Vector3(0f, 0.40f, 0f), t.wide - 0.56f, t.wide - 0.56f, 20);
                    made.Paint(stone).Tube(t.at, t.at + new Vector3(0f, 0.95f, 0f), 0.16f, 0.12f, 8).Dome(t.at + new Vector3(0f, 0.95f, 0f), new Vector3(0.36f, 0.12f, 0.36f), -1f, 0.2f, 12, 3);
                    made.Shine(new Color(0.42f, 0.90f, 1f)).Dome(t.at + new Vector3(0f, 1.0f, 0f), new Vector3(0.28f, 0.10f, 0.28f), 0f, 1f, 12, 3);
                }
                else if (cave.throne && (t.at - Cavern.Centre).magnitude < 23f)
                {
                    if (cave.nest)
                    {
                        // A pod on a stalk, and whatever is in it gives light
                        made.Paint(Pen.Shade(l.growth, 0.7f)).Tube(t.at + new Vector3(0f, -0.1f, 0f), t.at + new Vector3(0f, 2.0f, 0f), 0.70f, 0.26f, 8).Dome(t.at + new Vector3(0f, 2.3f, 0f), new Vector3(0.80f, 0.50f, 0.80f), -1f, 0.1f, 12, 4);
                        made.Shine(Pen.Shade(Color.Lerp(l.vein, l.lamp, 0.12f), 0.42f)).Dome(t.at + new Vector3(0f, 2.75f, 0f), new Vector3(0.62f, 0.86f, 0.62f), -0.6f, 1f, 12, 6);
                        continue;
                    }
                    // A brazier on a stone foot
                    made.Paint(Pen.Shade(stone, 0.9f)).Tube(t.at, t.at + new Vector3(0f, 0.4f, 0f), 0.75f, 0.62f, 8).Tube(t.at + new Vector3(0f, 0.4f, 0f), t.at + new Vector3(0f, 2.1f, 0f), 0.34f, 0.26f, 8);
                    made.Paint(iron).Dome(t.at + new Vector3(0f, 2.75f, 0f), new Vector3(0.75f, 0.65f, 0.75f), -1f, 0f, 12, 4).Ring(t.at + new Vector3(0f, 2.75f, 0f), 0.66f, 0.80f, 0.1f, 16);
                    made.Shine(l.lamp).Tube(t.at + new Vector3(0f, 2.62f, 0f), t.at + new Vector3(0f, 2.72f, 0f), 0.64f, 0.58f, 12);
                }
            }
            foreach (var (at, way) in cave.torches)
            {
                var end = at + way * 0.72f + new Vector3(0f, 0.38f, 0f);
                if (cave.camp) continue;
                if (cave.aboard) { made.Paint(Black).Box(at, new Vector3(0.3f, 0.9f, 0.3f)).Shine(l.lamp).Box(at + way * 0.17f, new Vector3(0.16f, 0.7f, 0.16f)); continue; }
                if (cave.nest)
                {
                    made.Paint(l.growth).Boulder(at - way * 0.10f, new Vector3(0.62f, 0.86f, 0.62f), 0.2f).Shine(Pen.Shade(Color.Lerp(l.vein, l.lamp, 0.15f), 0.50f)).Dome(at + way * 0.24f, new Vector3(0.20f, 0.30f, 0.20f), -1f, 1f, 9, 6);
                    continue;
                }
                made.Paint(iron).Tube(at - way * 0.5f, end, 0.045f, 0.04f, 6).Dome(end + new Vector3(0f, 0.10f, 0f), new Vector3(0.20f, 0.18f, 0.20f), -1f, 0f, 10, 3);
                made.Shine(l.lamp).Tube(end + new Vector3(0f, 0.04f, 0f), end + new Vector3(0f, 0.09f, 0f), 0.16f, 0.14f, 8);
            }
            // Stones that have come down, away from where anybody has to walk
            if (!cave.aboard) foreach (var r in cave.rooms)
                for (int i = 0; i < 7; i++)
                {
                    float a = pen.Next() * 6.283f;
                    var p = r.Middle + new Vector3(Mathf.Clamp(Mathf.Sin(a) * 12f, -8.5f, 8.5f), -0.05f, Mathf.Clamp(Mathf.Cos(a) * 12f, -8.5f, 8.5f));
                    if ((p - cave.down).magnitude < 3.4f || (p - cave.up).magnitude < 3.4f || Mathf.Abs(p.x - r.Middle.x) < 3.2f || Mathf.Abs(p.z - r.Middle.z) < 3.2f) continue;
                    pen.Paint(Pen.Shade(l.rock, pen.Next(0.7f, 1f))).Boulder(p, new Vector3(1f, 0.7f, 0.9f) * pen.Next(0.35f, 1.3f), 0.25f);
                }
            if (cave.deep) Forge(made); else if (cave.tower >= 0) { CaraxTower.Draw(made, cave.tower); if (cave.tower == 0) CaraxTower.Sky(root); } else if (cave.pinnacle) Pinnacle.Draw(made); else if (cave.nest && !cave.dock && cave.throne) Hearts(); else if (cave.throne && !cave.aboard && !cave.camp && !cave.Bare) Throne(made, pen);
            if (!cave.deep && !cave.aboard && !cave.camp && !cave.Bare) Arch(made, cave.down, cave.downWay, new Color(0.80f, 0.62f, 0.46f), null);
            Baked(root, pen, "Stones", l.heat * 0.35f);
            Baked(root, made, "Works", 0f, true);
            Baked(root, hot, "Pools", 2f);
            // The way on is red until the warden has fallen
            foreach (bool free in new[] { false, true })
            {
                var arch = new Pen();
                if (cave.tower == 0) { arch.At(CaraxTower.Door, 180f); CaraxTower.Gate(arch, free); }
                else if (cave.camp || cave.Bare || cave.pinnacle && cave.tower is < 1 or CaraxTower.Floors || cave.nest && cave.throne) { } else if (!cave.aboard) Arch(arch, cave.up, cave.upWay, free ? new Color(1f, 0.74f, 0.28f) : new Color(1f, 0.10f, 0.06f), free);
                else if (!cave.throne) Lift(arch, cave.up, cave.upWay, free ? new Color(0.36f, 1f, 0.62f) : new Color(1f, 0.10f, 0.06f), free);
                var t = new GameObject(free ? "Way on" : "Closed").transform;
                t.SetParent(root, false);
                Baked(t, arch, "Arch", 0f, true);
                if (free) opened = t; else closed = t;
            }
            Opens(false);
        }

        /// <summary>The way on is free, or not.</summary>
        public void Opens(bool free) { opened.gameObject.SetActive(free); closed.gameObject.SetActive(!free); }

        /// <summary>The heart of the outpost, on its own, so that it can beat and be torn out. Null everywhere else.</summary>
        public Transform heart;
        void Hearts()
        {
            var pen = new Pen().Seed(41);
            Outpost.Beats(pen, cave.look.vein);
            heart = new GameObject("Heart").transform;
            heart.SetParent(root, false);
            Baked(heart, pen, "Heart", 0f, true);
        }
        /// <param name="big">1 for how it hangs there.</param>
        public void Swells(float big) { if (heart == null) return; heart.localScale = Vector3.one * big; heart.localPosition = (Cavern.Seat + new Vector3(0f, 4.3f, 1.6f)) * (1f - big); }

        /// <summary>In the outpost it is not a door that somebody has built. While it is closed a skin lies over it.</summary>
        void Grown(Pen pen, Color light, bool? free)
        {
            Color flesh = Color.Lerp(cave.look.growth, new Color(0.35f, 0.10f, 0.12f), 0.5f), bone = Color.Lerp(cave.look.rock, new Color(0.52f, 0.36f, 0.34f), 0.6f);
            pen.Paint(new Color(0.02f, 0.012f, 0.015f)).Box(0f, 1.7f, -0.35f, 3.5f, 3.8f, 0.1f);
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(Pen.Shade(bone, 0.9f)).Tube(new Vector3(s * 1.95f, -0.2f, 0.05f), new Vector3(s * 1.62f, 2.4f, 0.12f), 0.42f, 0.28f, 8).Tube(new Vector3(s * 1.62f, 2.4f, 0.12f), new Vector3(s * 0.05f, 3.75f, 0.12f), 0.28f, 0.18f, 8);
                for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(flesh, pen.Next(0.7f, 1.2f))).Boulder(new Vector3(s * pen.Next(1.7f, 2.4f), pen.Next(0f, 2.8f), pen.Next(-0.3f, 0.1f)), Vector3.one * pen.Next(0.5f, 1.0f), 0.2f);
                pen.Shine(light).Dome(new Vector3(s * 2.15f, 1.5f, 0.35f), new Vector3(0.17f, 0.24f, 0.17f), -1f, 1f, 10, 6);
            }
            if (free == false)
            {
                pen.Shine(Pen.Shade(light, 0.30f)).Box(0f, 1.6f, -0.15f, 2.9f, 3.4f, 0.03f, 0.8f);
                for (int i = 0; i < 8; i++) { float a = i / 8f * Mathf.PI * 2f; pen.Shine(Pen.Shade(light, 0.8f)).Tube(new Vector3(Mathf.Sin(a) * 0.22f, 1.7f + Mathf.Cos(a) * 0.22f, -0.1f), new Vector3(Mathf.Sin(a) * 1.4f, 1.7f + Mathf.Cos(a) * 1.55f, -0.1f), 0.05f, 0.015f, 5); }
                return;
            }
            // Torn, and what is left of it hangs down
            for (int i = 0; i < 7; i++) { float x = -1.2f + i * 0.4f, y = 3.5f - Mathf.Abs(x) * 0.75f; pen.Paint(Pen.Shade(flesh, pen.Next(0.6f, 1.1f))).Tube(new Vector3(x, y, 0f), new Vector3(x + pen.Next(-0.1f, 0.1f), y - pen.Next(0.4f, 1.1f), 0.05f), 0.10f, 0.02f, 5); }
        }

        /// <param name="free">Null for the one they came by.</param>
        void Arch(Pen pen, Vector3 at, Vector3 way, Color light, bool? free)
        {
            var side = Vector3.Cross(Vector3.up, way);
            pen.On(at, side, Vector3.up, way);
            if (cave.nest) { Grown(pen, light, free); return; }
            Color stone = Color.Lerp(cave.look.rock, new Color(0.62f, 0.5f, 0.42f), 0.45f), dark = new Color(0.02f, 0.015f, 0.015f);
            const float Half = 1.35f, Tall = 2.7f;
            pen.Paint(dark).Box(0f, Tall * 0.62f, -0.35f, Half * 2f + 0.3f, Tall * 1.45f, 0.1f);
            foreach (float s in new[] { -1f, 1f })
            {
                for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(stone, 0.88f + 0.08f * (i % 2))).Box(s * (Half + 0.30f), 0.36f + i * 0.72f, 0f, 0.66f, 0.70f, 0.95f - 0.03f * (i % 2));
                pen.Shine(Pen.Shade(light, 0.8f)).Box(s * (Half - 0.02f), Tall * 0.5f, 0.38f, 0.05f, Tall, 0.05f);
            }
            for (int i = 0; i < 7; i++)
            {
                float a = (i + 0.5f) / 7f * Mathf.PI, r = Half + 0.30f;
                Vector3 m = new Vector3(Mathf.Cos(a) * r, Tall + Mathf.Sin(a) * r, 0f), u = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f), v = new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0f);
                var had = pen.Frame;
                pen.Within(m, v, u, Vector3.forward).Paint(Pen.Shade(stone, i == 3 ? 1.15f : 0.9f)).Box(0f, 0f, 0f, 0.72f, 0.66f, i == 3 ? 1.1f : 0.95f);
                pen.Frame = had;
            }
            // Steps, up or down
            for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(stone, 1f - i * 0.18f)).Box(0f, free == null ? 0.03f - i * 0.01f : 0.10f + i * 0.2f, 0.25f - i * 0.16f, Half * 2f, free == null ? 0.06f : 0.2f + i * 0.4f, 0.17f);
            if (free is bool f)
            {
                if (f) for (int i = 0; i < 9; i++) { float u = i / 8f; pen.Shine(Pen.Shade(light, 0.05f + 0.42f * u * u)).Box(0f, 0.95f + i * 0.30f, -0.28f - i * 0.003f, Half * 2.0f, 0.31f, 0.02f); }
                else
                    for (int i = 0; i < 6; i++) pen.Shine(light).Box(-Half + 0.22f + i * 0.46f, 1.75f, 0.12f, 0.055f, 3.5f, 0.055f);
            }
            pen.At(Vector3.zero);
        }

        /// <summary>The slab he was made on, the machine over it, and whose place this is.</summary>
        void Forge(Pen made)
        {
            var s = Cavern.Seat;
            Color steel = new Color(0.26f, 0.29f, 0.33f), dark = new Color(0.10f, 0.105f, 0.12f), red = new Color(1f, 0.14f, 0.13f);
            made.Paint(dark).Tube(s + new Vector3(0f, -0.3f, 1.4f), s + new Vector3(0f, 0.02f, 1.4f), 5.2f, 5.0f, 9);
            made.Shine(red).Ring(s + new Vector3(0f, 0.03f, 1.4f), 4.4f, 4.52f, 0.02f, 36);
            made.Paint(steel).Box(s + new Vector3(0f, 0.95f, 1.5f), new Vector3(3.0f, 0.28f, 1.6f)).Paint(dark).Box(s + new Vector3(0f, 0.45f, 1.5f), new Vector3(2.2f, 0.9f, 1.0f), 0.9f);
            foreach (float x in new[] { -0.9f, 0f, 0.9f }) made.Paint(dark).Box(s + new Vector3(x, 1.12f, 1.5f), new Vector3(0.14f, 0.05f, 1.66f));
            foreach (float side in new[] { -1f, 1f })
            {
                made.Paint(dark).Box(s + new Vector3(side * 2.2f, 2.6f, 2.6f), new Vector3(0.5f, 5.6f, 0.5f), 0.9f).Shine(red).Box(s + new Vector3(side * 2.2f, 2.9f, 2.33f), new Vector3(0.07f, 1.8f, 0.03f));
                made.Paint(steel).Tube(s + new Vector3(side * 1.2f, 5.2f, 2.0f), s + new Vector3(side * 0.7f, 2.3f, 1.5f), 0.09f, 0.05f, 8).Paint(dark).Tube(s + new Vector3(side * 0.7f, 2.3f, 1.5f), s + new Vector3(side * 0.62f, 1.75f, 1.5f), 0.10f, 0.01f, 6);
                // Tanks of what they burn the ice out of people with
                made.Paint(steel).Tube(s + new Vector3(side * 4.0f, 0f, 1.2f), s + new Vector3(side * 4.0f, 2.3f, 1.2f), 0.62f, 0.62f, 12).Dome(s + new Vector3(side * 4.0f, 2.3f, 1.2f), new Vector3(0.62f, 0.4f, 0.62f), 0f, 1f, 12, 4).Shine(red).Box(s + new Vector3(side * 4.0f, 1.2f, 0.565f), new Vector3(0.12f, 1.4f, 0.04f));
            }
            made.Paint(dark).Box(s + new Vector3(0f, 5.4f, 2.4f), new Vector3(5.2f, 0.5f, 0.9f)).Paint(steel).Tube(s + new Vector3(0f, 5.2f, 2.0f), s + new Vector3(0f, 2.9f, 1.5f), 0.11f, 0.07f, 8).Shine(red).Dome(s + new Vector3(0f, 2.75f, 1.5f), Vector3.one * 0.20f, -1f, 1f, 10, 6);
            // Their banners: one over the slab, and on both sides of the hall
            void Hangs(Vector3 at, Vector3 way, float size)
            {
                var had = made.Frame;
                made.On(at, Vector3.Cross(Vector3.up, way) * size, Vector3.up * size, way * size);
                NightmareSets.DrawImperial(made);
                made.Frame = had;
            }
            Hangs(s + new Vector3(0f, 12.4f, 3.4f), Vector3.back, 0.95f);
            foreach (float side in new[] { -1f, 1f }) { Hangs(s + new Vector3(side * 7.4f, 10.4f, 0.6f), new Vector3(-side * 0.35f, 0f, -1f).normalized, 0.8f); foreach (float z in new[] { 9.5f, 18.5f }) Hangs(new Vector3(side * (Cavern.HallWide - 0.9f), 4.75f, z), new Vector3(-side, 0f, 0f), 0.42f); }
            // Ice that has been here longer than any of them
            var luck = new Pen().Seed(77);
            for (int i = 0; i < 54; i++)
            {
                float a = luck.Next(0f, 6.283f), r = luck.Next(24.8f, 27.2f);
                var at = Cavern.Centre + new Vector3(Mathf.Sin(a) * r, -0.4f, Mathf.Cos(a) * r);
                if (at.z < Cavern.HallLong + 5f && Mathf.Abs(at.x) < 9f) continue;
                made.Paint(Pen.Shade(cave.look.growth, luck.Next(0.55f, 1f))).Crystal(at, new Vector3(luck.Next(-0.35f, 0.35f) - Mathf.Sin(a) * 0.25f, 1f, luck.Next(-0.35f, 0.35f) - Mathf.Cos(a) * 0.25f), luck.Next(0.25f, 0.75f), luck.Next(1.2f, 5.2f));
            }
        }

        void Throne(Pen made, Pen pen)
        {
            var s = Cavern.Seat;
            Color black = new Color(0.16f, 0.13f, 0.15f), gold = new Color(0.72f, 0.46f, 0.20f);
            made.Paint(new Color(0.34f, 0.26f, 0.23f)).Tube(s + new Vector3(0f, -0.3f, 1.4f), s + new Vector3(0f, 0.02f, 1.4f), 5.2f, 5.0f, 9);
            made.Paint(black).Box(s + new Vector3(0f, 0.36f, 1.5f), new Vector3(2.6f, 0.72f, 1.7f), 0.96f).Box(s + new Vector3(0f, 2.7f, 2.45f), new Vector3(2.7f, 5.2f, 0.55f), 0.55f);
            foreach (float side in new[] { -1f, 1f }) { made.Box(s + new Vector3(side * 1.2f, 1.0f, 1.45f), new Vector3(0.42f, 0.72f, 1.7f), 0.9f); made.Paint(gold).Box(s + new Vector3(side * 1.2f, 1.39f, 1.45f), new Vector3(0.46f, 0.07f, 1.74f)).Paint(black); }
            for (int i = 0; i < 9; i++)
            {
                float a = (i - 4) * 0.27f;
                made.Paint(i % 2 == 0 ? black : new Color(0.24f, 0.17f, 0.19f)).Crystal(s + new Vector3(Mathf.Sin(a) * 1.6f, 0.4f, 3.0f - Mathf.Cos(a) * 0.3f), new Vector3(Mathf.Sin(a) * 1.15f, 1f, 0.16f), 0.34f, 8.6f - Mathf.Abs(i - 4) * 1.15f);
            }
            made.Shine(cave.look.vein);
            for (int i = 0; i < 4; i++) made.Box(s + new Vector3(0f, 1.5f + i * 0.72f, 2.12f - i * 0.03f), new Vector3(0.9f - i * 0.18f, 0.05f, 0.05f));
        }

        // ------------------------------------------------------------ every frame

        /// <summary>The flames, the embers and the light on whoever stands there.</summary>
        /// <param name="around">Where the player is.</param>
        public void Tick(Vector3 around, Light key, float dt)
        {
            float t = Time.time, calm = GameSettings.ReducedMotion ? 0.3f : 1f;
            flash = Mathf.MoveTowards(flash, 0f, dt * 1.7f);
            beat = Mathf.Lerp(beat, anger, 1f - Mathf.Exp(-dt * 1.5f));
            float up = 1f - 0.82f * hush;
            skin.SetFloat(Beat, Mathf.Clamp(beat * (0.6f + 0.4f * Mathf.Sin(t * 2.6f)) + flash, 0f, 2f) - 0.6f * hush);
            for (int i = 0; i < fires.Count; i++)
            {
                var g = fires[i];
                float flick = 1f + calm * (0.14f * Mathf.Sin(t * 11f + i * 5f) + 0.10f * Mathf.Sin(t * 23f + i * 3f)), size = cave.throne && g.bright > 3f ? 1.9f : 0.85f;
                var at = root.TransformPoint(g.at + new Vector3(0.03f * Mathf.Sin(t * 7f + i), -0.05f + 0.05f * flick, 0f) * size);
                bool near = (at - root.TransformPoint(around)).sqrMagnitude < 60f * 60f;
                flames[i * 2].Around(at, 1.5f * size * flick, near ? 0.75f * up : 0f);
                flames[i * 2 + 1].Around(at - new Vector3(0f, 0.08f * size, 0f), 0.42f * size * flick, near ? 2.2f * up : 0f);
            }
            for (int i = 0; i < embers.Length; i++)
            {
                lives[i] -= dt;
                if (lives[i] <= 0f || (motes[i] - around).sqrMagnitude > 26f * 26f)
                {
                    var p = around + new Vector3(Random.Range(-16f, 16f), 0f, Random.Range(-16f, 16f));
                    motes[i] = cave.Inside(p, 0f) + new Vector3(0f, Random.Range(0.1f, 3.5f), 0f);
                    lives[i] = Random.Range(2.5f, 6f);
                }
                motes[i] += new Vector3(Mathf.Sin(t * 0.9f + i) * 0.35f, 0.35f + 0.5f * Mathf.Repeat(i * 0.37f, 1f) + beat, Mathf.Cos(t * 0.7f + i * 2f) * 0.35f) * dt;
                embers[i].Around(root.TransformPoint(motes[i]), 0.05f + 0.05f * Mathf.Repeat(i * 0.61f, 1f), 2.4f * Mathf.Clamp01(lives[i]) * up);
            }

            // The nearest lamps shine on people as well, and all of it together is the light around them
            var near4 = Nearest(around);
            for (int i = 0; i < lamps.Length; i++)
            {
                lamps[i].enabled = i < near4.Count;
                if (!lamps[i].enabled) continue;
                var g = near4[i];
                lamps[i].transform.localPosition = g.at;
                lamps[i].color = g.colour;
                lamps[i].range = g.reach;
                lamps[i].intensity = 5.5f * g.bright * up * (g.fire ? 1f + calm * 0.12f * Mathf.Sin(t * 13f + g.at.x) : 1f);
            }
            var l = cave.Lit(around + new Vector3(0f, 1.2f, 0f), null) + Rest(cave);
            var air = new Color(l.x, l.y, l.z) * (up * (1f + 0.8f * flash));
            var soft = air.gamma;
            soft.a = 1f;
            RenderSettings.ambientSkyColor = Color.Lerp(RenderSettings.ambientSkyColor, soft * 0.80f + new Color(0.12f, 0.11f, 0.12f), 1f - Mathf.Exp(-dt * 6f));
            RenderSettings.ambientEquatorColor = Color.Lerp(RenderSettings.ambientEquatorColor, soft * 0.88f + new Color(0.10f, 0.09f, 0.09f), 1f - Mathf.Exp(-dt * 6f));
            RenderSettings.ambientGroundColor = Color.Lerp(RenderSettings.ambientGroundColor, soft * 0.55f + cave.look.vein * (0.10f * cave.look.heat), 1f - Mathf.Exp(-dt * 6f));
            if (key != null && near4.Count > 0)
            {
                // One light with shadows, from where the brightest of them stands
                var from = near4[0].at + new Vector3(0f, 2.2f, 0f) - around;
                var way = Vector3.Slerp(-key.transform.forward, from.normalized, 1f - Mathf.Exp(-dt * 2.4f));
                if (keyed) way = Vector3.Slerp(keyWay, from.normalized, 1f - Mathf.Exp(-dt * 2.4f));
                keyWay = way; keyed = true;
                key.transform.rotation = Quaternion.LookRotation(-way);
                key.color = near4[0].colour;
                key.intensity = (0.9f + 1.4f * flash) * up;
                // Out in the open the last of the sun is on everybody, from over the wall
                if (cave.tower == 0) { key.transform.rotation = Quaternion.Euler(CaraxTower.From); key.color = CaraxTower.Light; key.intensity = 1.1f; }
                else if (cave.camp)
                {
                    key.transform.rotation = Quaternion.Euler(cave.bastion.from);
                    key.color = cave.bastion.light;
                    key.intensity = (cave.bastion.strong + 1.4f * flash) * up;
                }
                // By day, through the windows on one side
                else if (cave.house)
                {
                    key.transform.rotation = Quaternion.Euler(Commons.From);
                    key.color = Commons.Light;
                    key.intensity = 1.15f * up;
                }
            }
            var hand = root.TransformPoint(around + new Vector3(0f, 2.1f, 0f));
            Shader.SetGlobalVector(LampId, new Vector4(hand.x, hand.y, hand.z, 12f));
            float strong = 1.9f * (1f - 0.5f * hush) + 5f * flash;
            Shader.SetGlobalVector(LampColour, new Vector4(strong, strong * 0.80f, strong * 0.62f, 0f));
        }
        bool keyed;
        Vector3 keyWay;

        readonly List<Cavern.Glow> next = new List<Cavern.Glow>();
        List<Cavern.Glow> Nearest(Vector3 p)
        {
            next.Clear();
            float Counts(Cavern.Glow g) { float d2 = (g.at - p).sqrMagnitude; return d2 > g.reach * g.reach ? 0f : g.bright / (1f + 0.1f * d2) * (cave.throne || cave.Sees(p, g.at) ? 1f : 0.1f); }
            foreach (var g in cave.glows)
            {
                float c = Counts(g);
                if (c <= 0.001f) continue;
                int at = next.Count;
                while (at > 0 && Counts(next[at - 1]) < c) at--;
                next.Insert(at, g);
                if (next.Count > lamps.Length) next.RemoveAt(lamps.Length);
            }
            return next;
        }
    }
}
