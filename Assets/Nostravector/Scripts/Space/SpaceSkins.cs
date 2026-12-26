using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What things in space are made of: hull plates, rock, plumes, shields, fire, and what is mirrored in them.</summary>
    public static class SpaceSkins
    {
        static readonly int Plate_ = Shader.PropertyToID("_Plate"), Grime = Shader.PropertyToID("_Grime"), Metal = Shader.PropertyToID("_Metal"), Smooth = Shader.PropertyToID("_Smooth"), Rock = Shader.PropertyToID("_Rock"), Fine = Shader.PropertyToID("_Fine"),
            Hot = Shader.PropertyToID("_Hot"), Cool = Shader.PropertyToID("_Cool"), Kind = Shader.PropertyToID("_Kind"), Seed = Shader.PropertyToID("_Seed");
        static readonly Dictionary<(float, float, float, float), Material> plates = new Dictionary<(float, float, float, float), Material>();
        static Material stone;
        static Mesh ball, cone, pipe;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() { plates.Clear(); stone = null; ball = cone = pipe = null; }

        /// <summary>Gives everything solid that was drawn under this one seams, wear and dirt, and light from every lamp near it.</summary>
        public static void Plated(Transform root, float plate, float grime, float metal = 0.55f, float smooth = 0.52f)
        {
            var key = (plate, grime, metal, smooth);
            if (!plates.TryGetValue(key, out var m) || m == null)
            {
                m = plates[key] = new Material(Resources.Load<Material>("Space/HullPlate")) { name = "HullPlate" };
                m.SetFloat(Plate_, plate); m.SetFloat(Grime, grime); m.SetFloat(Metal, metal); m.SetFloat(Smooth, smooth);
            }
            var plain = Resources.Load<Material>("Planet/Gear");
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true)) if (r.sharedMaterial == plain) r.sharedMaterial = m;
        }

        public static Material Stone
        {
            get
            {
                if (stone != null) return stone;
                stone = new Material(Resources.Load<Material>("Space/HullPlate")) { name = "Stone" };
                stone.SetFloat(Rock, 1f); stone.SetFloat(Fine, 0.9f);
                return stone;
            }
        }

        /// <summary>Fire of one kind: 0 a plume, 1 a shield, 2 a ball of fire, 3 the way between two stars.</summary>
        public static Material Fire(int kind, Color hot, Color cool, float seed = 0f)
        {
            var m = new Material(Resources.Load<Material>("Space/SpaceFire")) { name = "SpaceFire" };
            Color a = hot.linear, b = cool.linear;
            m.SetVector(Hot, new Vector4(a.r, a.g, a.b, 1f)); m.SetVector(Cool, new Vector4(b.r, b.g, b.b, 1f));
            m.SetFloat(Kind, kind); m.SetFloat(Seed, seed);
            return m;
        }

        // ------------------------------------------------------------ shapes

        /// <summary>A ball of radius 1. As ground it knows that it is far away, so the picture of the world is used and not the ball.</summary>
        public static Mesh Ball
        {
            get
            {
                if (ball != null) return ball;
                const int Rows = 48, Sides = 96;
                var points = new Vector3[(Rows + 1) * (Sides + 1)];
                var more = new Vector4[points.Length];
                var faces = new int[Rows * Sides * 6];
                for (int y = 0, i = 0; y <= Rows; y++)
                    for (int x = 0; x <= Sides; x++, i++)
                    {
                        float up = Mathf.PI * y / Rows, round = Mathf.PI * 2f * (x % Sides) / Sides;
                        points[i] = new Vector3(Mathf.Sin(up) * Mathf.Cos(round), Mathf.Cos(up), Mathf.Sin(up) * Mathf.Sin(round));
                        more[i] = new Vector4(1e6f, 0f, 1e6f, 0f);
                    }
                for (int y = 0, f = 0; y < Rows; y++)
                    for (int x = 0; x < Sides; x++)
                    {
                        int a = y * (Sides + 1) + x, b = a + Sides + 1;
                        faces[f++] = a; faces[f++] = a + 1; faces[f++] = b; faces[f++] = a + 1; faces[f++] = b + 1; faces[f++] = b;
                    }
                ball = new Mesh { name = "Ball" };
                ball.vertices = points; ball.normals = points; ball.SetUVs(0, new Vector4[points.Length]); ball.SetUVs(1, more); ball.triangles = faces;
                ball.RecalculateBounds();
                return ball;
            }
        }

        /// <summary>A plume from 0 to 1 along -z, a little narrower where it begins and pointed where it ends.</summary>
        public static Mesh Cone => cone != null ? cone : cone = Round("Cone", 14, 12, t => 0.86f + 0.22f * Mathf.Sin(Mathf.Min(t * 6f, Mathf.PI)) - 0.80f * t * t, -1f);
        /// <summary>A pipe of radius 1 from 0 to 1 along z, seen from the inside.</summary>
        public static Mesh Pipe => pipe != null ? pipe : pipe = Round("Pipe", 40, 24, _ => 1f, 1f);

        static Mesh Round(string name, int sides, int rows, System.Func<float, float> wide, float way)
        {
            var points = new List<Vector3>(); var normals = new List<Vector3>(); var uv = new List<Vector2>(); var faces = new List<int>();
            for (int y = 0; y <= rows; y++)
                for (int x = 0; x <= sides; x++)
                {
                    float t = y / (float)rows, a = x / (float)sides * Mathf.PI * 2f, r = Mathf.Max(0.02f, wide(t));
                    points.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, way * t)); normals.Add(new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f)); uv.Add(new Vector2(x / (float)sides, t));
                    if (y == rows || x == sides) continue;
                    int k = y * (sides + 1) + x, d = k + sides + 1;
                    faces.AddRange(new[] { k, k + 1, d, k + 1, d + 1, d });
                }
            var m = new Mesh { name = name };
            m.SetVertices(points); m.SetNormals(normals); m.SetUVs(0, uv); m.SetTriangles(faces, 0);
            m.RecalculateBounds();
            return m;
        }

        /// <summary>One of these shapes in the scene. The shape stays when it goes; the material is its own.</summary>
        public static MeshRenderer Put(Transform parent, Mesh mesh, Material skin, string name)
        {
            var o = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(parent, false);
            o.GetComponent<MeshFilter>().sharedMesh = mesh;
            var view = o.GetComponent<MeshRenderer>();
            view.sharedMaterial = skin;
            view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            view.receiveShadows = false;
            view.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            view.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            return view;
        }

        /// <summary>A lump of rock with 1 across, knocked about but not in pieces.</summary>
        public static Mesh Lump(int seed, Color rock, Color ore)
        {
            const int Rows = 22, Sides = 34;
            var luck = new System.Random(seed * 77 + 5);
            var points = new Vector3[(Rows + 1) * (Sides + 1)];
            var colours = new Color32[points.Length];
            var faces = new List<int>();
            var dents = new Vector4[9];
            Vector3 Any() { var v = new Vector3((float)luck.NextDouble() - 0.5f, (float)luck.NextDouble() - 0.5f, (float)luck.NextDouble() - 0.5f); return v.normalized; }
            for (int i = 0; i < dents.Length; i++) { var v = Any(); dents[i] = new Vector4(v.x, v.y, v.z, 0.25f + 0.45f * (float)luck.NextDouble()); }
            Vector3 stretch = new Vector3(0.56f, 0.40f, 0.48f), o = Any() * 40f;
            for (int y = 0, i = 0; y <= Rows; y++)
                for (int x = 0; x <= Sides; x++, i++)
                {
                    float up = Mathf.PI * y / Rows, round = Mathf.PI * 2f * (x % Sides) / Sides;
                    var d = new Vector3(Mathf.Sin(up) * Mathf.Cos(round), Mathf.Cos(up), Mathf.Sin(up) * Mathf.Sin(round));
                    float n = Mathf.PerlinNoise(d.x * 1.6f + o.x, d.y * 1.6f + d.z * 1.1f + o.y) + 0.5f * Mathf.PerlinNoise(d.z * 3.4f + o.z, d.x * 3.1f - d.y * 2.7f + o.x) + 0.25f * Mathf.PerlinNoise(d.y * 7.3f + d.x * 5f + o.y, d.z * 6.9f + o.z), r = 0.55f + 0.52f * n;
                    foreach (var q in dents) { float far = Vector3.Angle(d, q) * Mathf.Deg2Rad / q.w; if (far < 1f) r -= 0.16f * q.w * (1f - far * far); }
                    points[i] = Vector3.Scale(d, stretch) * r;
                    float vein = Mathf.Abs(Mathf.PerlinNoise(d.x * 3f + d.y * 2.6f + o.z, d.z * 3f - d.y * 1.9f + o.x) - 0.5f);
                    colours[i] = Color.Lerp(rock * (0.8f + 0.3f * n), ore, Mathf.Clamp01(1f - vein * 20f) * 0.85f);
                    if (y == Rows || x == Sides) continue;
                    int b = i + Sides + 1;
                    faces.AddRange(new[] { i, i + 1, b, i + 1, b + 1, b });
                }
            var mesh = new Mesh { name = "Rock" };
            mesh.vertices = points; mesh.colors32 = colours; mesh.SetTriangles(faces, 0);
            mesh.RecalculateNormals();
            // The seam where it begins and ends
            var normals = mesh.normals;
            for (int y = 0; y <= Rows; y++) { int a = y * (Sides + 1), b = a + Sides; normals[a] = normals[b] = (normals[a] + normals[b]).normalized; }
            for (int x = 0; x <= Sides; x++) { normals[x] = Vector3.up; normals[Rows * (Sides + 1) + x] = Vector3.down; }
            mesh.normals = normals;
            mesh.RecalculateBounds();
            return mesh;
        }

        // ------------------------------------------------------------ what is mirrored

        static Cubemap mirror;
        static Color seenAbove, seenAround, seenBelow;
        static Vector3 seenStar;

        /// <summary>What metal and glass throw back: what is above, around and below, and the star. Only drawn again when it has changed.</summary>
        public static void Mirror(Color above, Color around, Color below, Vector3 star, Color light, bool now)
        {
            float Off(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
            if (mirror != null && !now && Off(above, seenAbove) + Off(around, seenAround) + Off(below, seenBelow) < 0.05f && Vector3.Dot(star, seenStar) > 0.985f) return;
            seenAbove = above; seenAround = around; seenBelow = below; seenStar = star;
            const int Size = 16;
            if (mirror == null) mirror = new Cubemap(Size, TextureFormat.RGBAHalf, true) { name = "Mirror" };
            var way = new[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            var right = new[] { Vector3.back, Vector3.forward, Vector3.right, Vector3.right, Vector3.right, Vector3.left };
            var down = new[] { Vector3.down, Vector3.down, Vector3.forward, Vector3.back, Vector3.down, Vector3.down };
            var line = new Color[Size * Size];
            for (int f = 0; f < 6; f++)
            {
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        var d = (way[f] + right[f] * ((x + 0.5f) / Size * 2f - 1f) + down[f] * ((y + 0.5f) / Size * 2f - 1f)).normalized;
                        var c = d.y > 0f ? Color.Lerp(around, above, Mathf.Sqrt(d.y)) : Color.Lerp(around, below, Mathf.Sqrt(-d.y));
                        float s = Mathf.Max(0f, Vector3.Dot(d, star)), n = Mathf.PerlinNoise(d.x * 2.3f + 9f, d.y * 2.3f + d.z * 2.9f + 9f);
                        c = c * (0.6f + 0.8f * n) + light * (0.5f * Mathf.Pow(s, 8f) + 5f * Mathf.Pow(s, 90f));
                        c.a = 1f;
                        line[y * Size + x] = c;
                    }
                mirror.SetPixels(line, (CubemapFace)f);
            }
            mirror.Apply(true);
            RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = mirror;
            RenderSettings.reflectionIntensity = 1f;
        }
    }
}
