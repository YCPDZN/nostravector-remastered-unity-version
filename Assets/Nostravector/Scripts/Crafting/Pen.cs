using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Draws solid shapes into a mesh: boxes, tubes, crystals and boulders, coloured by their corners. What shines goes into a mesh
    /// of its own for each colour. Everything that is built out in the world is drawn with it, so nothing has to be modelled first.
    /// </summary>
    public class Pen
    {
        public class Layer
        {
            public readonly List<Vector3> points = new List<Vector3>(), normals = new List<Vector3>();
            public readonly List<Color32> colours = new List<Color32>();
            public readonly List<int> triangles = new List<int>();
            public bool Empty => triangles.Count == 0;

            public Mesh Make(string name)
            {
                var mesh = new Mesh { name = name, indexFormat = points.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
                mesh.SetVertices(points);
                mesh.SetNormals(normals);
                mesh.SetColors(colours);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        public readonly Layer solid = new Layer();
        /// <summary>By the colour they shine in.</summary>
        public readonly Dictionary<Color32, Layer> glows = new Dictionary<Color32, Layer>();
        /// <summary>Panes that can be seen through, from both sides.</summary>
        public readonly Layer glass = new Layer();

        /// <summary>Lets go of everything drawn so far.</summary>
        public void Clear()
        {
            foreach (var l in new List<Layer>(glows.Values) { solid, glass }) { l.points.Clear(); l.points.TrimExcess(); l.normals.Clear(); l.normals.TrimExcess(); l.colours.Clear(); l.colours.TrimExcess(); l.triangles.Clear(); l.triangles.TrimExcess(); }
            glows.Clear();
        }

        Layer into;
        Color32 colour = new Color32(255, 255, 255, 0);
        Vector3 origin, right = Vector3.right, up = Vector3.up, forward = Vector3.forward;
        uint seed = 7;

        public Pen() => into = solid;

        // ------------------------------------------------------------ where, and in what colour

        /// <summary>Draws from here on around this spot, turned by so many degrees about the vertical.</summary>
        public Pen At(Vector3 where, float turn = 0f)
        {
            float a = turn * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            origin = where;
            right = new Vector3(c, 0f, -s);
            up = Vector3.up;
            forward = new Vector3(s, 0f, c);
            return this;
        }

        /// <summary>The same with axes of any direction, for things that lie on a limb.</summary>
        public Pen On(Vector3 where, Vector3 x, Vector3 y, Vector3 z)
        {
            origin = where; right = x; up = y; forward = z;
            return this;
        }

        public (Vector3 origin, Vector3 right, Vector3 up, Vector3 forward) Frame
        {
            get => (origin, right, up, forward);
            set => (origin, right, up, forward) = value;
        }

        /// <summary>A frame inside the present one. Keep the old Frame to go back to it.</summary>
        public Pen Within(Vector3 where, Vector3 x, Vector3 y, Vector3 z) => On(Place(where), Way(x), Way(y), Way(z));
        public Pen Within(Vector3 where, float turn)
        {
            float a = turn * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            return Within(where, new Vector3(c, 0f, -s), Vector3.up, new Vector3(s, 0f, c));
        }

        public Pen Paint(Color c)
        {
            into = solid;
            // Alpha is how far the wind moves it, and nothing here gives way.
            colour = new Color32((byte)(Mathf.Clamp01(c.r) * 255f), (byte)(Mathf.Clamp01(c.g) * 255f), (byte)(Mathf.Clamp01(c.b) * 255f), 0);
            return this;
        }

        public Pen Shine(Color c)
        {
            var key = new Color32((byte)(Mathf.Clamp01(c.r) * 255f), (byte)(Mathf.Clamp01(c.g) * 255f), (byte)(Mathf.Clamp01(c.b) * 255f), 255);
            if (!glows.TryGetValue(key, out into)) glows[key] = into = new Layer();
            colour = key;
            return this;
        }

        public Pen Glass()
        {
            into = glass;
            colour = new Color32(255, 255, 255, 255);
            return this;
        }

        /// <summary>The same thing always gets the same grain.</summary>
        public Pen Seed(int value) { seed = unchecked((uint)value * 2654435761u) | 1u; return this; }
        public float Next()
        {
            seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
            return (seed & 0xFFFFFF) / 16777216f;
        }
        public float Next(float from, float to) => from + (to - from) * Next();
        public static Color Shade(Color c, float by) => new Color(c.r * by, c.g * by, c.b * by, 1f);

        Vector3 Place(Vector3 p) => origin + right * p.x + up * p.y + forward * p.z;
        Vector3 Way(Vector3 v) => right * v.x + up * v.y + forward * v.z;

        // ------------------------------------------------------------ shapes

        public Pen Triangle(Vector3 a, Vector3 b, Vector3 c)
        {
            a = Place(a); b = Place(b); c = Place(c);
            var n = Vector3.Cross(b - a, c - a).normalized;
            int k = into.points.Count;
            into.points.Add(a); into.points.Add(b); into.points.Add(c);
            for (int i = 0; i < 3; i++) { into.normals.Add(n); into.colours.Add(colour); into.triangles.Add(k + i); }
            return this;
        }

        /// <summary>Corners clockwise as seen from outside.</summary>
        public Pen Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            a = Place(a); b = Place(b); c = Place(c); d = Place(d);
            var n = Vector3.Cross(c - a, d - b).normalized;
            int k = into.points.Count;
            into.points.Add(a); into.points.Add(b); into.points.Add(c); into.points.Add(d);
            for (int i = 0; i < 4; i++) { into.normals.Add(n); into.colours.Add(colour); }
            into.triangles.Add(k); into.triangles.Add(k + 1); into.triangles.Add(k + 2);
            into.triangles.Add(k); into.triangles.Add(k + 2); into.triangles.Add(k + 3);
            return this;
        }

        /// <summary>Eight corners: four below and the four above them, each clockwise from above, starting at the left and near one.</summary>
        public Pen Block(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 e, Vector3 f, Vector3 g, Vector3 h)
        {
            // Mirrored ones would be inside out.
            if (Vector3.Dot(b - a, Vector3.Cross(e - a, d - a)) > 0f) (a, b, c, d, e, f, g, h) = (b, a, d, c, f, e, h, g);
            Quad(e, f, g, h);           // top
            Quad(d, c, b, a);           // bottom
            Quad(a, b, f, e);
            Quad(b, c, g, f);
            Quad(c, d, h, g);
            Quad(d, a, e, h);
            return this;
        }

        /// <param name="taper">How much narrower the top is, 1 for not at all.</param>
        public Pen Box(Vector3 middle, Vector3 size, float taper = 1f)
        {
            Vector3 s = size * 0.5f, t = new Vector3(s.x * taper, s.y, s.z * taper);
            return Block(
                middle + new Vector3(-s.x, -s.y, -s.z), middle + new Vector3(-s.x, -s.y, s.z), middle + new Vector3(s.x, -s.y, s.z), middle + new Vector3(s.x, -s.y, -s.z),
                middle + new Vector3(-t.x, t.y, -t.z), middle + new Vector3(-t.x, t.y, t.z), middle + new Vector3(t.x, t.y, t.z), middle + new Vector3(t.x, t.y, -t.z));
        }

        public Pen Box(float x, float y, float z, float w, float h, float d, float taper = 1f) => Box(new Vector3(x, y, z), new Vector3(w, h, d), taper);

        /// <summary>A round bar, cone or disc between two points.</summary>
        public Pen Tube(Vector3 from, Vector3 to, float r0, float r1, int sides = 12, bool closed = true)
        {
            var along = (to - from).normalized;
            var side = Vector3.Cross(along, Mathf.Abs(along.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var other = Vector3.Cross(side, along);
            Vector3 Rim(int i) { float a = i * Mathf.PI * 2f / sides; return side * Mathf.Cos(a) + other * Mathf.Sin(a); }
            float lean = (r0 - r1) / Mathf.Max((to - from).magnitude, 1e-4f);
            for (int i = 0; i < sides; i++)
            {
                Vector3 a = Rim(i), b = Rim(i + 1);
                int k = into.points.Count;
                into.points.Add(Place(from + a * r0)); into.points.Add(Place(to + a * r1)); into.points.Add(Place(to + b * r1)); into.points.Add(Place(from + b * r0));
                Vector3 na = Way((a + along * lean).normalized), nb = Way((b + along * lean).normalized);
                into.normals.Add(na); into.normals.Add(na); into.normals.Add(nb); into.normals.Add(nb);
                for (int c = 0; c < 4; c++) into.colours.Add(colour);
                into.triangles.Add(k); into.triangles.Add(k + 1); into.triangles.Add(k + 2);
                into.triangles.Add(k); into.triangles.Add(k + 2); into.triangles.Add(k + 3);
                if (!closed) continue;
                if (r1 > 0.0005f) Triangle(to, to + b * r1, to + a * r1);
                if (r0 > 0.0005f) Triangle(from, from + a * r0, from + b * r0);
            }
            return this;
        }

        /// <summary>A flat ring lying on the ground.</summary>
        public Pen Ring(Vector3 middle, float inner, float outer, float thick, int sides = 32)
        {
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides, b = (i + 1) * Mathf.PI * 2f / sides;
                Vector3 p = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), q = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)), h = new Vector3(0f, thick * 0.5f, 0f);
                Quad(middle + p * inner + h, middle + q * inner + h, middle + q * outer + h, middle + p * outer + h);
                Quad(middle + p * outer - h, middle + p * outer + h, middle + q * outer + h, middle + q * outer - h);
                Quad(middle + q * inner - h, middle + q * inner + h, middle + p * inner + h, middle + p * inner - h);
            }
            return this;
        }

        /// <summary>Part of a ball, from one height to another, each from -1 at the bottom to 1 at the top.</summary>
        public Pen Dome(Vector3 middle, Vector3 radius, float low, float high, int sides = 18, int rows = 5)
        {
            Vector3 Point(int r, int s)
            {
                float t = Mathf.Lerp(Mathf.Asin(low), Mathf.Asin(high), r / (float)rows), a = s * Mathf.PI * 2f / sides, c = Mathf.Cos(t);
                return new Vector3(Mathf.Cos(a) * c, Mathf.Sin(t), Mathf.Sin(a) * c);
            }
            for (int r = 0; r < rows; r++)
                for (int s = 0; s < sides; s++)
                {
                    int k = into.points.Count;
                    foreach (var d in new[] { Point(r, s), Point(r + 1, s), Point(r + 1, s + 1), Point(r, s + 1) })
                    {
                        into.points.Add(Place(middle + Vector3.Scale(d, radius)));
                        into.normals.Add(Way(new Vector3(d.x / radius.x, d.y / radius.y, d.z / radius.z).normalized));
                        into.colours.Add(colour);
                    }
                    into.triangles.Add(k); into.triangles.Add(k + 1); into.triangles.Add(k + 2);
                    into.triangles.Add(k); into.triangles.Add(k + 2); into.triangles.Add(k + 3);
                }
            return this;
        }

        /// <summary>A six sided crystal with a point.</summary>
        public Pen Crystal(Vector3 foot, Vector3 way, float radius, float length)
        {
            way = way.normalized;
            var side = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var other = Vector3.Cross(side, way);
            Vector3 shoulder = foot + way * (length * 0.72f), tip = foot + way * length;
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f, b = (i + 1) * Mathf.PI / 3f;
                Vector3 p = side * Mathf.Cos(a) + other * Mathf.Sin(a), q = side * Mathf.Cos(b) + other * Mathf.Sin(b);
                Quad(foot + p * radius * 0.82f, shoulder + p * radius, shoulder + q * radius, foot + q * radius * 0.82f);
                Triangle(shoulder + p * radius, tip, shoulder + q * radius);
            }
            return this;
        }

        /// <summary>A rough boulder: a ball with twenty faces, each split in four, knocked out of shape.</summary>
        public Pen Boulder(Vector3 middle, Vector3 size, float rough, float shade = 0.18f)
        {
            var keep = colour;
            uint salt = seed;
            Vector3 Push(Vector3 d)
            {
                d = d.normalized;
                uint h = unchecked((uint)Mathf.RoundToInt(d.x * 512f) * 374761393u + (uint)Mathf.RoundToInt(d.y * 512f) * 668265263u + (uint)Mathf.RoundToInt(d.z * 512f) * 2147483647u + salt);
                h = unchecked((h ^ (h >> 13)) * 1274126177u); h ^= h >> 16;
                float r = 1f - rough + (h & 0xFFFF) / 65535f * rough * 2f;
                return middle + Vector3.Scale(d * r, size * 0.5f);
            }
            for (int i = 0; i < Faces.Length; i += 3)
            {
                Vector3 a = Corners[Faces[i]], b = Corners[Faces[i + 1]], c = Corners[Faces[i + 2]], ab = a + b, bc = b + c, ca = c + a;
                void One(Vector3 x, Vector3 y, Vector3 z)
                {
                    float s = 1f + Next(-shade, shade);
                    colour = new Color32((byte)Mathf.Min(keep.r * s, 255f), (byte)Mathf.Min(keep.g * s, 255f), (byte)Mathf.Min(keep.b * s, 255f), keep.a);
                    Triangle(Push(x), Push(z), Push(y));
                }
                One(a, ab, ca); One(ab, b, bc); One(ca, bc, c); One(ab, bc, ca);
            }
            colour = keep;
            return this;
        }

        const float G = 1.618034f;
        static readonly Vector3[] Corners =
        {
            new Vector3(-1f, G, 0f), new Vector3(1f, G, 0f), new Vector3(-1f, -G, 0f), new Vector3(1f, -G, 0f), new Vector3(0f, -1f, G), new Vector3(0f, 1f, G),
            new Vector3(0f, -1f, -G), new Vector3(0f, 1f, -G), new Vector3(G, 0f, -1f), new Vector3(G, 0f, 1f), new Vector3(-G, 0f, -1f), new Vector3(-G, 0f, 1f)
        };
        static readonly int[] Faces =
        {
            0, 5, 11, 0, 1, 5, 0, 7, 1, 0, 10, 7, 0, 11, 10, 1, 9, 5, 5, 4, 11, 11, 2, 10, 10, 6, 7, 7, 8, 1,
            3, 4, 9, 3, 2, 4, 3, 6, 2, 3, 8, 6, 3, 9, 8, 4, 5, 9, 2, 11, 4, 6, 10, 2, 8, 7, 6, 9, 1, 8
        };

        // ------------------------------------------------------------ letters

        /// <summary>Writes in small square dots on an upright board that faces -z. The middle of the first line is at the given spot.</summary>
        public Pen Write(string text, Vector3 middle, float letter)
        {
            float dot = letter / 7f, x = middle.x - (text.Length * 6 - 1) * dot * 0.5f, top = middle.y + letter * 0.5f;
            foreach (char raw in text.ToUpperInvariant())
            {
                int[] rows = Glyph(raw);
                for (int r = 0; r < 7; r++)
                    for (int c = 0; c < 5; c++)
                    {
                        if ((rows[r] >> (4 - c) & 1) == 0) continue;
                        int run = 1;
                        while (c + run < 5 && (rows[r] >> (4 - c - run) & 1) == 1) run++;
                        float x0 = x + c * dot, x1 = x + (c + run) * dot, y1 = top - r * dot, y0 = y1 - dot;
                        Quad(new Vector3(x0, y0, middle.z), new Vector3(x0, y1, middle.z), new Vector3(x1, y1, middle.z), new Vector3(x1, y0, middle.z));
                        c += run;
                    }
                x += dot * 6f;
            }
            return this;
        }

        static readonly string Known = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,:!?'-+/&()";
        static readonly int[] Dots =
        {
            14,17,17,31,17,17,17, 30,17,17,30,17,17,30, 14,17,16,16,16,17,14, 30,17,17,17,17,17,30, 31,16,16,30,16,16,31, 31,16,16,30,16,16,16, 14,17,16,23,17,17,15,
            17,17,17,31,17,17,17, 14,4,4,4,4,4,14, 7,2,2,2,2,18,12, 17,18,20,24,20,18,17, 16,16,16,16,16,16,31, 17,27,21,21,17,17,17, 17,25,21,19,17,17,17,
            14,17,17,17,17,17,14, 30,17,17,30,16,16,16, 14,17,17,17,21,18,13, 30,17,17,30,20,18,17, 15,16,16,14,1,1,30, 31,4,4,4,4,4,4, 17,17,17,17,17,17,14,
            17,17,17,17,17,10,4, 17,17,17,21,21,27,17, 17,17,10,4,10,17,17, 17,17,10,4,4,4,4, 31,1,2,4,8,16,31,
            14,17,19,21,25,17,14, 4,12,4,4,4,4,14, 14,17,1,6,8,16,31, 31,2,4,2,1,17,14, 2,6,10,18,31,2,2, 31,16,30,1,1,17,14, 6,8,16,30,17,17,14, 31,1,2,4,8,8,8, 14,17,17,14,17,17,14, 14,17,17,15,1,2,12,
            0,0,0,0,0,12,12, 0,0,0,0,12,4,8, 0,12,12,0,12,12,0, 4,4,4,4,4,0,4, 14,17,1,2,4,0,4, 4,4,8,0,0,0,0, 0,0,0,31,0,0,0, 0,4,4,31,4,4,0, 1,1,2,4,8,16,16, 12,18,20,8,21,18,13, 2,4,8,8,8,4,2, 8,4,2,2,2,4,8
        };
        static readonly int[] Gap = new int[7];

        static int[] Glyph(char c)
        {
            if (c == '\u2019') c = '\'';
            int k = Known.IndexOf(c);
            if (k < 0)
            {
                // A letter with an accent is drawn without it.
                string plain = c.ToString().Normalize(System.Text.NormalizationForm.FormD);
                k = plain.Length > 0 ? Known.IndexOf(plain[0]) : -1;
            }
            if (k < 0) return Gap;
            var rows = new int[7];
            System.Array.Copy(Dots, k * 7, rows, 0, 7);
            return rows;
        }

        /// <summary>Breaks a text into lines that fit a board. What does not fit is left off.</summary>
        public static List<string> Wrap(string text, int wide, int most)
        {
            var lines = new List<string>();
            foreach (string paragraph in text.Split('\n'))
            {
                string line = "";
                foreach (string word in paragraph.Split(' '))
                {
                    string w = word.Length > wide ? word.Substring(0, wide) : word;
                    if (line.Length > 0 && line.Length + 1 + w.Length > wide) { lines.Add(line); line = w; }
                    else line = line.Length > 0 ? line + " " + w : w;
                }
                if (line.Length > 0) lines.Add(line);
            }
            if (lines.Count > most) lines.RemoveRange(most, lines.Count - most);
            return lines;
        }
    }
}
