using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>Meshes that only exist to feed the prologue's shaders. Built when the scene starts, so they never bloat the project.</summary>
    public static class PrologueMeshes
    {
        static readonly Vector2[] Corners = { new Vector2(-1f, -1f), new Vector2(-1f, 1f), new Vector2(1f, 1f), new Vector2(1f, -1f) };

        static float Bell(System.Random r) => Mathf.Sqrt(-2f * Mathf.Log(1f - (float)r.NextDouble())) * Mathf.Cos(2f * Mathf.PI * (float)r.NextDouble());

        /// <summary>Stars that share the galaxy map's spiral, in the galaxy's space (radius 1).</summary>
        public static Mesh Stars(int count)
        {
            var random = new System.Random(2125);
            float R() => (float)random.NextDouble();
            float pitch = 1f / Mathf.Tan(15.5f * Mathf.Deg2Rad);
            Color warm = new Color(1f, 0.72f, 0.46f), white = new Color(1f, 0.94f, 0.88f), blue = new Color(0.52f, 0.70f, 1f), pink = new Color(1f, 0.38f, 0.55f);
            var points = new List<Vector3>(count * 4);
            var colours = new List<Color>(count * 4);
            var corners = new List<Vector4>(count * 4);
            for (int i = 0; i < count; i++)
            {
                Vector3 p;
                Color c;
                float size = 0.00042f + 0.00055f * R(), kind = R(), light = 0.35f + 0.65f * R();
                if (kind < 0.14f)
                {
                    float r = Mathf.Abs(Bell(random)) * 0.075f, a = R() * 6.2832f, u = R() * 2f - 1f, q = Mathf.Sqrt(1f - u * u);
                    p = new Vector3(Mathf.Cos(a) * q * r, u * r * 0.6f, Mathf.Sin(a) * q * r);
                    c = Color.Lerp(warm, white, R() * 0.5f);
                }
                else if (kind < 0.42f)
                {
                    float r = Mathf.Sqrt(R()) * 0.96f, a = R() * 6.2832f;
                    p = new Vector3(Mathf.Cos(a) * r, Bell(random) * 0.009f, Mathf.Sin(a) * r);
                    c = Color.Lerp(white, blue, r);
                    light *= 0.5f;
                }
                else
                {
                    float r = 0.15f + Mathf.Pow(R(), 0.85f) * 0.78f;
                    float arm = R() < 0.76f ? (R() < 0.5f ? 0f : 2f) : (R() < 0.5f ? 1f : 3f);
                    float a = arm * Mathf.PI * 0.5f + pitch * Mathf.Log(r / 0.16f) + Bell(random) * 0.15f;
                    r += Bell(random) * 0.018f;
                    p = new Vector3(Mathf.Cos(a) * r, Bell(random) * 0.007f, Mathf.Sin(a) * r);
                    c = Color.Lerp(Color.Lerp(warm, white, 0.6f), blue, Mathf.Clamp01(r * 2.2f - 0.3f));
                    if (R() < 0.03f) { c = pink; size *= 1.6f; }
                    if (R() < 0.012f) { size *= 2.6f; light = 1.4f; }
                }
                foreach (var corner in Corners)
                {
                    points.Add(p);
                    colours.Add(c * light);
                    corners.Add(new Vector4(corner.x, corner.y, size, 0f));
                }
            }
            return Finish("Stars", points, colours, corners, 2.2f);
        }

        /// <summary>Blowing snow. Position is each flake's seed; the shader does the rest.</summary>
        public static Mesh Flakes(int count)
        {
            var random = new System.Random(58);
            var points = new List<Vector3>(count * 4);
            var corners = new List<Vector4>(count * 4);
            for (int i = 0; i < count; i++)
            {
                var seed = new Vector3((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
                float own = (float)random.NextDouble();
                foreach (var corner in Corners)
                {
                    points.Add(seed);
                    corners.Add(new Vector4(corner.x, corner.y, own, 0f));
                }
            }
            return Finish("Flakes", points, null, corners, 20000f);
        }

        /// <summary>Full-screen sheets, far to near. Position z is the distance from the camera.</summary>
        public static Mesh Veils(params float[] distances)
        {
            var points = new List<Vector3>();
            var corners = new List<Vector4>();
            foreach (float distance in distances)
                foreach (var corner in Corners)
                {
                    points.Add(new Vector3(corner.x, corner.y, distance));
                    corners.Add(corner);
                }
            return Finish("Veils", points, null, corners, 20000f);
        }

        static Mesh Finish(string name, List<Vector3> points, List<Color> colours, List<Vector4> corners, float extent)
        {
            int quads = points.Count / 4;
            var triangles = new int[quads * 6];
            for (int i = 0; i < quads; i++)
            {
                int v = i * 4, t = i * 6;
                triangles[t] = v; triangles[t + 1] = v + 1; triangles[t + 2] = v + 2;
                triangles[t + 3] = v; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
            }
            var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(points);
            if (colours != null) mesh.SetColors(colours);
            mesh.SetUVs(0, corners);
            mesh.triangles = triangles;
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * extent);
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
