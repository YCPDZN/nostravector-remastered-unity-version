using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The skin of an animal: smooth tubes laid around its bones, coloured point by point. Every point hangs on one or two bones, so
    /// a whole animal is one mesh that bends where it should.
    /// </summary>
    public class Flesh
    {
        public struct Ring
        {
            public Vector3 at;
            /// <summary>Half the width across, and half the height.</summary>
            public float wide, high;
            /// <summary>The two bones it hangs on, and how much on the second.</summary>
            public int a, b;
            public float much;
            public Ring(Vector3 at, float wide, float high, int bone) { this.at = at; this.wide = wide; this.high = high; a = b = bone; much = 0f; }
            public Ring(Vector3 at, float wide, float high, int a, int b, float much) { this.at = at; this.wide = wide; this.high = high; this.a = a; this.b = b; this.much = much; }
        }

        public class Bone { public string name; public int parent; public Vector3 at; }

        /// <summary>The colour of the skin at a spot, seen from the given side.</summary>
        public delegate Color Coat(Vector3 at, Vector3 out_);

        public readonly List<Vector3> points = new List<Vector3>(), normals = new List<Vector3>();
        public readonly List<Color32> colours = new List<Color32>();
        public readonly List<BoneWeight> weights = new List<BoneWeight>();
        public readonly List<int> triangles = new List<int>();
        public readonly List<Bone> bones = new List<Bone>();

        public int Add(string name, int parent, Vector3 at) { bones.Add(new Bone { name = name, parent = parent, at = at }); return bones.Count - 1; }
        public int Find(string name) => bones.FindIndex(b => b.name == name);

        int Point(Vector3 at, Vector3 out_, Color c, in Ring r)
        {
            points.Add(at);
            normals.Add(out_.normalized);
            // Alpha is how far the wind moves it.
            colours.Add(new Color32((byte)(Mathf.Clamp01(c.r) * 255f), (byte)(Mathf.Clamp01(c.g) * 255f), (byte)(Mathf.Clamp01(c.b) * 255f), 0));
            weights.Add(new BoneWeight { boneIndex0 = r.a, weight0 = 1f - r.much, boneIndex1 = r.b, weight1 = r.much });
            return points.Count - 1;
        }

        void Triangle(int a, int b, int c)
        {
            var face = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
            triangles.Add(a);
            if (Vector3.Dot(face, normals[a] + normals[b] + normals[c]) >= 0f) { triangles.Add(b); triangles.Add(c); } else { triangles.Add(c); triangles.Add(b); }
        }

        /// <summary>A closed tube through all the rings. The sides of its rings point along x unless another way is given.</summary>
        public void Loft(IReadOnlyList<Ring> rings, int sides, Coat coat, Vector3? across = null)
        {
            var side = across ?? Vector3.right;
            int first = points.Count, n = rings.Count;
            for (int i = 0; i < n; i++)
            {
                var r = rings[i];
                Vector3 before = rings[Mathf.Max(i - 1, 0)].at, after = rings[Mathf.Min(i + 1, n - 1)].at, along = (after - before).normalized;
                var x = (side - along * Vector3.Dot(side, along)).normalized;
                var y = Vector3.Cross(along, x);
                float run = Mathf.Max((after - before).magnitude, 1e-4f), growsX = (rings[Mathf.Min(i + 1, n - 1)].wide - rings[Mathf.Max(i - 1, 0)].wide) / run, growsY = (rings[Mathf.Min(i + 1, n - 1)].high - rings[Mathf.Max(i - 1, 0)].high) / run;
                for (int k = 0; k < sides; k++)
                {
                    float a = k * Mathf.PI * 2f / sides, c = Mathf.Cos(a), s = Mathf.Sin(a);
                    var at = r.at + x * (c * r.wide) + y * (s * r.high);
                    var out_ = (x * (c * r.high) + y * (s * r.wide)).normalized;
                    out_ -= along * Mathf.Clamp(growsX * c * c + growsY * s * s, -2f, 2f);
                    Point(at, out_, coat(at, out_.normalized), r);
                }
            }
            for (int i = 0; i + 1 < n; i++)
                for (int k = 0; k < sides; k++)
                {
                    int a = first + i * sides + k, b = first + i * sides + (k + 1) % sides, c = a + sides, d = b + sides;
                    Triangle(a, c, d);
                    Triangle(a, d, b);
                }
            Cap(first, rings[0], rings[0].at - rings[1].at, sides, coat);
            Cap(first + (n - 1) * sides, rings[n - 1], rings[n - 1].at - rings[n - 2].at, sides, coat);
        }

        void Cap(int first, in Ring r, Vector3 out_, int sides, Coat coat)
        {
            out_ = out_.normalized;
            var at = r.at + out_ * (Mathf.Min(r.wide, r.high) * 0.35f);
            int tip = Point(at, out_, coat(at, out_), r);
            for (int k = 0; k < sides; k++) Triangle(tip, first + k, first + (k + 1) % sides);
        }

        /// <summary>An egg.</summary>
        public void Egg(Vector3 middle, Vector3 size, int bone, Coat coat, int sides = 10, int rows = 6)
        {
            var rings = new Ring[rows];
            for (int i = 0; i < rows; i++)
            {
                float a = Mathf.PI * (i + 0.35f) / (rows - 0.3f), s = Mathf.Sin(a);
                rings[i] = new Ring(middle + new Vector3(0f, 0f, -Mathf.Cos(a) * size.z), Mathf.Max(s, 0.05f) * size.x, Mathf.Max(s, 0.05f) * size.y, bone);
            }
            Loft(rings, sides, coat);
        }

        /// <summary>A thin tube through these points, for horns, legs of birds and whiskers of palm.</summary>
        public void Tube(int bone, Color colour, float from, float to, int sides, params Vector3[] way)
        {
            var rings = new Ring[way.Length];
            for (int i = 0; i < way.Length; i++) { float r = Mathf.Lerp(from, to, i / (way.Length - 1f)); rings[i] = new Ring(way[i], r, r, bone); }
            var along = (way[way.Length - 1] - way[0]).normalized;
            Loft(rings, sides, (_, _) => colour, Mathf.Abs(along.x) > 0.8f ? Vector3.up : Vector3.right);
        }

        /// <summary>A thin leaf from its foot to its tip, for ears, fins and feathers. It bulges in the middle and is flat along the given way.</summary>
        public void Leaf(int bone, Vector3 foot, Vector3 tip, float wide, float thick, Vector3 across, Color front, Color? back = null, float round = 0.5f, int second = -1)
        {
            const int Rows = 5;
            var rings = new Ring[Rows];
            for (int i = 0; i < Rows; i++)
            {
                float t = i / (Rows - 1f), w = Mathf.Lerp(Mathf.Lerp(0.55f, 1f, Mathf.Sin(t * Mathf.PI)), Mathf.Pow(1f - t, 0.6f), round) * wide;
                rings[i] = second < 0 ? new Ring(Vector3.Lerp(foot, tip, t), Mathf.Max(w, 0.004f), thick, bone) : new Ring(Vector3.Lerp(foot, tip, t), Mathf.Max(w, 0.004f), thick, bone, second, Mathf.Clamp01(t * 2f - 0.6f));
            }
            var flat = Vector3.Cross((tip - foot).normalized, across).normalized;
            Loft(rings, 8, (_, n) => back.HasValue && Vector3.Dot(n, flat) < 0f ? back.Value : front, across);
        }

        /// <summary>Everything as one mesh, with the bones where they are when the animal stands still.</summary>
        public Mesh Make(string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetColors(colours);
            mesh.boneWeights = weights.ToArray();
            mesh.bindposes = bones.ConvertAll(b => Matrix4x4.Translate(-b.at)).ToArray();
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
