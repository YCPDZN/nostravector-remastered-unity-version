using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// How the pieces of Cozy.cs look. Like everything else in the world they are drawn with a Pen: nothing is modelled, and what stands
    /// in a room has its front towards -z. Flowers and leaves are single triangles, because there are a great many of them.
    /// </summary>
    public static class CozyShapes
    {
        static Color H(int rgb) => Items.Hex(rgb);
        static Color S(Color c, float by) => Pen.Shade(c, by);
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static readonly Color Oak = H(0x7A5636), Honey = H(0xA9794A), Dark = H(0x4A3322), Iron = H(0x3A404A), Black = H(0x1C2027), Linen = H(0xE2DACA), Brass = H(0xC9A24A), Stone = H(0x8A8F97), Pale = H(0xC9C4B8),
            Leaf = H(0x4F7A3A), Hedge_ = H(0x3C6632), Tile = H(0x8C5240), Teal = H(0x2F6F73), Rust = H(0xA9684C), Mustard = H(0xD2A03C), Soil = H(0x3A2A1F), Water = H(0x256078), Bulb = H(0xFFC46B);

        // ------------------------------------------------------------ small things that come back everywhere

        /// <summary>Shines while it is lit. A lamp that is out is only dull glass.</summary>
        static Pen Lit(Pen pen, Placed p, Color c) => p.off ? pen.Paint(S(Color.Lerp(c, Stone, 0.45f), 0.42f)) : pen.Shine(c);
        static Pen Ball(Pen pen, Vector3 at, float r, int sides = 10, int rows = 5) => pen.Dome(at, V(r, r, r), -0.999f, 0.999f, sides, rows);
        static void Inside(Pen pen, Vector3 at, float turn, Action what) { var f = pen.Frame; pen.Within(at, turn); what(); pen.Frame = f; }

        /// <summary>A stone that somebody has cut roughly: a box that leans a little.</summary>
        static void Rock(Pen pen, Vector3 at, Vector3 size)
        {
            float a = pen.Next(-0.35f, 0.35f);
            var f = pen.Frame;
            pen.Within(at, a * Mathf.Rad2Deg).Box(Vector3.zero, size, pen.Next(0.66f, 0.86f));
            pen.Frame = f;
        }

        /// <summary>One flat stone of a path.</summary>
        static void Flag(Pen pen, float x, float z, float r, float high)
        {
            const int n = 7;
            var rim = new Vector3[n];
            float start = pen.Next(0f, 1f);
            for (int i = 0; i < n; i++) { float a = (i + start) * Mathf.PI * 2f / n, q = r * pen.Next(0.86f, 1.08f); rim[i] = V(x + Mathf.Cos(a) * q, high, z + Mathf.Sin(a) * q); }
            for (int i = 0; i < n; i++)
            {
                Vector3 a = rim[i], b = rim[(i + 1) % n], down = V(0f, high + 0.16f, 0f);
                pen.Triangle(V(x, high + 0.008f, z), b, a);
                pen.Quad(a - down, a, b, b - down);
            }
        }

        /// <summary>A tuft of leaves that stands up, as pointed triangles.</summary>
        static void Tuft(Pen pen, Vector3 foot, float wide, float tall, int blades)
        {
            float turn = pen.Next(0f, 6f);
            for (int i = 0; i < blades; i++)
            {
                float a = turn + i * 2.4f;
                Vector3 way = V(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = V(-way.z, 0f, way.x) * (wide * 0.22f);
                pen.Triangle(foot - side, foot + way * (wide * pen.Next(0.7f, 1.1f)) + V(0f, tall * pen.Next(0.6f, 1f), 0f), foot + side);
            }
        }

        /// <summary>Flowers all over a patch.</summary>
        static void Flowers(Pen pen, float w, float d, int many, float tall, int[] colours)
        {
            for (int i = 0; i < many; i++)
            {
                float x = pen.Next(-w, w), z = pen.Next(-d, d), h = tall * pen.Next(0.65f, 1.15f), lean = pen.Next(-0.05f, 0.05f);
                Vector3 foot = V(x, 0f, z), tip = V(x + lean, h, z - lean);
                pen.Paint(S(Leaf, pen.Next(0.8f, 1.2f))).Triangle(foot - V(0.012f, 0f, 0f), tip, foot + V(0.012f, 0f, 0f)).Triangle(foot - V(0f, 0f, 0.012f), tip, foot + V(0f, 0f, 0.012f));
                Tuft(pen, foot, 0.10f, h * 0.62f, 3);
                Bloom(pen, tip, 0.058f * pen.Next(0.85f, 1.2f), H(colours[(int)(pen.Next() * colours.Length) % colours.Length]));
            }
        }

        /// <summary>Five petals and what is in the middle of them.</summary>
        static void Bloom(Pen pen, Vector3 at, float r, Color c)
        {
            float turn = pen.Next(0f, 1.2f);
            pen.Paint(c);
            for (int p = 0; p < 5; p++)
            {
                float a = turn + p * 1.2566f;
                Vector3 way = V(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = V(-way.z, 0f, way.x) * (r * 0.62f), edge = at + way * r + V(0f, r * 0.35f, 0f);
                pen.Triangle(at, edge - side, edge + side);
            }
            pen.Paint(c.g > 0.72f && c.b < 0.5f ? Rust : Mustard).Triangle(at + V(-r * 0.3f, r * 0.2f, -r * 0.2f), at + V(0f, r * 0.3f, r * 0.34f), at + V(r * 0.3f, r * 0.2f, -r * 0.2f));
        }

        static void Flame(Pen pen, Vector3 at, float s)
        {
            for (int i = 0; i < 9; i++)
            {
                float a = i * 2.4f, r = 0.16f * s * Mathf.Sqrt(i / 9f), h = s * (0.46f - r * 1.3f) * pen.Next(0.75f, 1.2f), x = Mathf.Cos(a), z = Mathf.Sin(a);
                Vector3 foot = at + V(x * r, -0.05f, z * r), belly = at + V(x * r * 0.6f, h * 0.45f, z * r * 0.6f), tip = at + V(x * r * 0.9f, h, z * r * 0.5f);
                pen.Shine(H(i < 3 ? 0xFFD27A : i < 6 ? 0xFF9A3C : 0xFF5A1E)).Tube(foot, belly, 0.055f * s, 0.07f * s, 6, false).Tube(belly, tip, 0.07f * s, 0.002f, 6, false);
            }
        }

        static void Soft(Pen pen, float x, float y, float z, float w, float h, float d, Color c) =>
            pen.Paint(c).Box(x, y, z, w, h * 0.7f, d).Box(x, y + h * 0.42f, z, w, h * 0.16f, d, 0.93f).Box(x, y, z, w - 0.05f, h * 0.9f, d - 0.05f);

        static void Cushion(Pen pen, float x, float y, float z, float lean, Color c)
        {
            var f = pen.Frame;
            pen.Within(V(x, y, z), lean);
            pen.Within(Vector3.zero, V(0.97f, 0.24f, 0f), V(-0.24f, 0.97f, 0f), V(0f, 0f, 1f));
            pen.Paint(c).Dome(Vector3.zero, V(0.23f, 0.23f, 0.09f), -0.99f, 0.99f, 10, 5);
            pen.Frame = f;
        }

        /// <summary>Bulbs on a cable that hangs through from one point to another.</summary>
        static void Cable(Pen pen, Placed p, Vector3 a, Vector3 b, float sag, int bulbs)
        {
            Vector3 P(float t) => Vector3.Lerp(a, b, t) - V(0f, sag * 4f * t * (1f - t), 0f);
            pen.Paint(Black);
            for (int i = 0; i < bulbs; i++) pen.Tube(P(i / (float)bulbs), P((i + 1f) / bulbs), 0.009f, 0.009f, 4, false);
            for (int i = 0; i < bulbs; i++)
            {
                var q = P((i + 0.5f) / bulbs);
                pen.Paint(Black).Tube(q, q - V(0f, 0.06f, 0f), 0.02f, 0.024f, 5, false);
                Lit(pen, p, Bulb).Dome(q - V(0f, 0.105f, 0f), V(0.045f, 0.055f, 0.045f), -0.99f, 0.99f, 7, 3);
            }
        }

        // ------------------------------------------------------------ roofs

        static Color Tiles(Matter m) => m.id switch { "wood" => Tile, "stone" => H(0x59616E), _ => m.body };

        static void Roof(Pen pen, Matter m, Pitch t, bool glass)
        {
            float left = -1.5f - (t.openLeft ? Pitch.Verge : 0f), right = 1.5f + (t.openRight ? Pitch.Verge : 0f);
            var frame = pen.Frame;
            var tiles = Tiles(m);
            t.Slopes((low, high) =>
            {
                float way = Mathf.Sign(high - low), start = (way > 0f ? t.openLow : t.openHigh) && t.High(t.Along(low)) < Pitch.Foot + 0.01f ? low - way * Pitch.Eaves : low;
                Vector3 a = V(0f, t.High(t.Along(low)) - Mathf.Abs(low - start) * Pitch.Rise, start), b = V(0f, t.High(t.Along(high)), high), up = (b - a).normalized;
                var across = V(way, 0f, 0f);
                var n = Vector3.Cross(up, across);
                float length = (b - a).magnitude, x0 = way > 0f ? left : -right, x1 = way > 0f ? right : -left, wide = x1 - x0;
                pen.Within((a + b) * 0.5f, across, n, up);
                if (glass)
                {
                    pen.Glass().Quad(V(x0, 0f, -length / 2f), V(x0, 0f, length / 2f), V(x1, 0f, length / 2f), V(x1, 0f, -length / 2f));
                    pen.Paint(S(m.edge, 1.15f));
                    foreach (float x in new[] { -1.47f, 0f, 1.47f }) pen.Box(x, -0.02f, 0f, 0.07f, 0.09f, length);
                    pen.Box((x0 + x1) / 2f, -0.02f, -length / 2f + 0.03f, wide, 0.09f, 0.07f).Box((x0 + x1) / 2f, -0.02f, 0f, wide, 0.07f, 0.05f);
                    pen.Frame = frame;
                    return;
                }
                pen.Paint(S(m.edge, 1.05f)).Box((x0 + x1) / 2f, -0.08f, 0f, wide, 0.1f, length);
                pen.Paint(m.edge);
                foreach (float x in new[] { -0.75f, 0.75f }) pen.Box(x, -0.17f, way * (low - start) / 2f, 0.12f, 0.1f, length - Mathf.Abs(low - start) * 1.25f);
                // The rows of tiles, each a little over the one below. Nobody sees their undersides.
                int rows = Mathf.Max(1, Mathf.RoundToInt(length / 0.40f)), many = Mathf.Max(1, Mathf.RoundToInt(wide / 0.46f));
                float step = length / rows, w = wide / many;
                for (int r = 0; r < rows; r++)
                {
                    float z0 = -length / 2f + r * step, z1 = z0 + step * 1.16f, shift = (r & 1) == 1 ? w * 0.5f : 0f;
                    if (r == rows - 1) z1 = length / 2f;
                    for (int c = 0; c <= many; c++)
                    {
                        float u0 = Mathf.Max(x0 + c * w - shift, x0), u1 = Mathf.Min(x0 + (c + 1) * w - shift, x1);
                        if (u1 - u0 < 0.05f) continue;
                        u0 += 0.008f; u1 -= 0.008f;
                        const float thick = 0.075f, tail = -0.012f;
                        pen.Paint(S(tiles, pen.Next(0.78f, 1.18f)));
                        pen.Quad(V(u0, thick, z0), V(u0, tail + 0.03f, z1), V(u1, tail + 0.03f, z1), V(u1, thick, z0));
                        pen.Quad(V(u0, -0.03f, z0), V(u0, thick, z0), V(u1, thick, z0), V(u1, -0.03f, z0));
                    }
                }
                // Boards along the slope, where it ends in the open
                pen.Paint(S(m.edge, 0.95f));
                if (way > 0f ? t.openLeft : t.openRight) pen.Box(x0 - 0.01f, -0.05f, 0f, 0.05f, 0.24f, length);
                if (way > 0f ? t.openRight : t.openLeft) pen.Box(x1 + 0.01f, -0.05f, 0f, 0.05f, 0.24f, length);
                if (start != low) pen.Box((x0 + x1) / 2f, -0.06f, -length / 2f - 0.01f, wide, 0.16f, 0.05f);
                pen.Frame = frame;
            });
            float ridge = t.Length * 0.5f - t.at * Pieces.Cell - 1.5f;
            if (ridge > -1.49f && ridge < 1.51f)
            {
                var (a, b) = (V(left - 0.04f, t.Ridge + 0.05f, ridge), V(right + 0.04f, t.Ridge + 0.05f, ridge));
                pen.Paint(glass ? S(m.edge, 1.15f) : S(tiles, 0.7f)).Tube(a, b, glass ? 0.07f : 0.12f, glass ? 0.07f : 0.12f, 7);
                if (m.glow.maxColorComponent > 0f) pen.Shine(m.glow).Box((left + right) / 2f, t.Ridge + (glass ? 0.12f : 0.17f), ridge, right - left, 0.02f, 0.05f);
            }
            if (t.gableLeft) Gable(pen, m, t, t.openLeft || !t.gableLeft ? -1.5f : -1.4f, glass, -1f);
            if (t.gableRight) Gable(pen, m, t, t.openRight || !t.gableRight ? 1.5f : 1.4f, glass, 1f);
        }

        /// <summary>The wall under the end of a roof. A wide one has a round window.</summary>
        static void Gable(Pen pen, Matter m, Pitch t, float x, bool glass, float side)
        {
            float Top(float z) => t.High(t.Along(z)) - (glass ? 0.03f : 0.13f);
            const float low = -0.2f, thick = 0.18f;
            float middle = t.Length * 0.5f - t.at * Pieces.Cell - 1.5f, hole = t.of >= 2 ? 0.6f : 0f, eye = Mathf.Min(0.42f * t.Ridge, 1.35f);
            if (glass)
            {
                t.Slopes((a, b) =>
                {
                    pen.Glass().Quad(V(x, low, a), V(x, Top(a), a), V(x, Top(b), b), V(x, low, b));
                    pen.Paint(S(m.edge, 1.15f)).Tube(V(x, Top(a), a), V(x, Top(b), b), 0.05f, 0.05f, 4);
                });
                pen.Paint(S(m.edge, 1.15f)).Box(x, low + 0.04f, 0f, 0.08f, 0.08f, 3f);
                foreach (float z in new[] { -0.75f, 0.75f }) pen.Box(x, (low + Top(z)) / 2f, z, 0.06f, Top(z) - low, 0.06f);
                return;
            }
            int many = m.id == "wood" ? 11 : 6;
            float w = 3f / many;
            void Plank(float z0, float z1, float a0, float a1, float b0, float b1)
            {
                // From a to b, with both ends cut to fit
                if (Mathf.Max(b0 - a0, b1 - a1) < 0.04f) return;
                b0 = Mathf.Max(b0, a0 + 0.005f); b1 = Mathf.Max(b1, a1 + 0.005f);
                float u0 = x - thick / 2f, u1 = x + thick / 2f;
                pen.Block(V(u0, a0, z0), V(u0, a1, z1), V(u1, a1, z1), V(u1, a0, z0), V(u0, b0, z0), V(u0, b1, z1), V(u1, b1, z1), V(u1, b0, z0));
            }
            float Edge(float z) => Mathf.Abs(z - middle) < hole ? Mathf.Sqrt(hole * hole - (z - middle) * (z - middle)) : 0f;
            for (int i = 0; i < many; i++)
            {
                float z0 = -1.5f + i * w + 0.004f, z1 = -1.5f + (i + 1) * w - 0.004f;
                pen.Paint(S(m.body, pen.Next(0.84f, 1.14f)));
                // The plank under the ridge has a point, so it is two
                var cuts = middle > z0 && middle < z1 ? new[] { z0, middle, z1 } : new[] { z0, z1 };
                for (int k = 0; k + 1 < cuts.Length; k++)
                {
                    float a = cuts[k], b = cuts[k + 1];
                    if (Edge((a + b) / 2f) <= 0f) { Plank(a, b, low, low, Top(a), Top(b)); continue; }
                    Plank(a, b, low, low, eye - Edge(a), eye - Edge(b));
                    Plank(a, b, eye + Edge(a), eye + Edge(b), Top(a), Top(b));
                }
            }
            if (hole <= 0f || middle <= -1.49f || middle > 1.51f) return;
            pen.Paint(S(m.edge, 1.1f));
            for (int i = 0; i < 16; i++) { float a = i * Mathf.PI / 8f, b = (i + 1) * Mathf.PI / 8f; pen.Tube(V(x, eye + Mathf.Sin(a) * 0.62f, middle + Mathf.Cos(a) * 0.62f), V(x, eye + Mathf.Sin(b) * 0.62f, middle + Mathf.Cos(b) * 0.62f), 0.065f, 0.065f, 5, false); }
            pen.Box(x, eye, middle, 0.06f, 1.2f, 0.05f).Box(x, eye, middle, 0.06f, 0.05f, 1.2f);
            pen.Glass();
            for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6f, b = (i + 1) * Mathf.PI / 6f; pen.Triangle(V(x, eye, middle), V(x, eye + Mathf.Sin(a) * 0.6f, middle + Mathf.Cos(a) * 0.6f), V(x, eye + Mathf.Sin(b) * 0.6f, middle + Mathf.Cos(b) * 0.6f)); }
        }

        static void Chimney(Pen pen, float top)
        {
            int rows = Mathf.Max(2, Mathf.RoundToInt((top + 0.2f) / 0.26f));
            float h = (top + 0.2f) / rows;
            for (int r = 0; r < rows; r++)
                for (int s = 0; s < 4; s++)
                    for (int i = 0; i < 3; i++)
                    {
                        float u = -0.36f + i * 0.36f + (r & 1) * 0.1f - 0.05f, y = -0.2f + (r + 0.5f) * h;
                        pen.Paint(S(Stone, pen.Next(0.72f, 1.1f)));
                        if (s < 2) pen.Box(u, y, s == 0 ? -0.42f : 0.42f, 0.345f, h - 0.02f, 0.16f); else pen.Box(s == 2 ? -0.47f : 0.47f, y, u, 0.16f, h - 0.02f, 0.345f);
                    }
            pen.Paint(H(0x4B5059)).Box(0f, top + 0.07f, 0f, 1.24f, 0.14f, 1.14f).Paint(Tile).Tube(V(0f, top + 0.14f, 0f), V(0f, top + 0.5f, 0f), 0.22f, 0.18f, 10);
        }

        static void GlassWall(Pen pen, Matter m)
        {
            pen.Glass().Quad(V(-1.46f, 0.06f, 0f), V(-1.46f, 2.74f, 0f), V(1.46f, 2.74f, 0f), V(1.46f, 0.06f, 0f));
            pen.Paint(S(m.edge, 1.15f));
            foreach (float x in new[] { -1.45f, 0f, 1.45f }) pen.Box(x, 1.4f, 0f, 0.1f, 2.8f, 0.12f);
            foreach (float y in new[] { 0.06f, 0.95f, 2.74f }) pen.Box(0f, y, 0f, 3f, y > 0.9f && y < 1f ? 0.06f : 0.12f, 0.11f);
            if (m.glow.maxColorComponent > 0f) pen.Shine(m.glow).Box(0f, 2.74f, -0.06f, 2.8f, 0.02f, 0.012f).Box(0f, 2.74f, 0.06f, 2.8f, 0.02f, 0.012f);
        }

        // ------------------------------------------------------------ in the house

        static void Sofa(Pen pen, float wide, Color c)
        {
            int n = Mathf.RoundToInt(wide / 0.75f);
            pen.Paint(Dark);
            foreach (float x in new[] { -wide / 2f + 0.12f, wide / 2f - 0.12f }) foreach (float z in new[] { -0.36f, 0.36f }) pen.Box(x, 0.06f, z, 0.07f, 0.12f, 0.07f);
            Soft(pen, 0f, 0.24f, 0f, wide, 0.24f, 0.92f, S(c, 0.85f));
            Soft(pen, 0f, 0.6f, 0.36f, wide, 0.62f, 0.24f, c);
            foreach (float s in new[] { -1f, 1f }) Soft(pen, s * (wide / 2f - 0.09f), 0.45f, 0f, 0.2f, 0.44f, 0.92f, c);
            float w = (wide - 0.4f) / n;
            for (int i = 0; i < n; i++)
            {
                float x = -wide / 2f + 0.2f + (i + 0.5f) * w;
                Soft(pen, x, 0.43f, -0.06f, w - 0.02f, 0.17f, 0.72f, S(c, 1.12f));
                var f = pen.Frame;
                pen.Within(V(x, 0.68f, 0.19f), V(1f, 0f, 0f), V(0f, 0.97f, 0.22f), V(0f, -0.22f, 0.97f));
                Soft(pen, 0f, 0f, 0f, w - 0.05f, 0.4f, 0.15f, S(c, 1.07f));
                pen.Frame = f;
            }
            var other = Mathf.Abs(c.r - Mustard.r) + Mathf.Abs(c.b - Mustard.b) < 0.2f ? Teal : Mustard;
            if (n > 1) { Cushion(pen, -wide / 2f + 0.4f, 0.72f, 0.06f, 15f, other); Cushion(pen, wide / 2f - 0.4f, 0.72f, 0.06f, -15f, Linen); pen.Paint(Linen).Box(0.35f, 0.935f, 0.36f, 0.5f, 0.02f, 0.28f).Box(0.35f, 0.72f, 0.502f, 0.5f, 0.42f, 0.02f); }
            else Cushion(pen, 0f, 0.7f, 0.06f, 4f, other);
        }

        static void Hearth(Pen pen, Placed p)
        {
            for (int r = 0; r < 11; r++)
                for (int i = 0; i < 6; i++)
                {
                    float y = 0.127f + r * 0.254f, u = -0.94f + i * 0.38f + (r & 1) * 0.09f - 0.05f;
                    if (r < 5 && i > 1 && i < 4) continue;
                    pen.Paint(S(Stone, pen.Next(0.7f, 1.12f))).Box(u, y, 0.13f + pen.Next(-0.025f, 0.025f), 0.365f, 0.24f, 0.5f);
                }
            pen.Paint(Black).Box(0f, 0.7f, 0.33f, 1.0f, 1.2f, 0.1f).Box(0f, 0.2f, 0.1f, 0.84f, 0.05f, 0.5f).Paint(H(0x54585F)).Box(0f, 0.05f, -0.24f, 2.3f, 0.1f, 0.34f).Box(0f, 0.06f, 0.1f, 0.9f, 0.12f, 0.5f);
            pen.Paint(Oak).Box(0f, 1.42f, -0.08f, 2.3f, 0.14f, 0.46f).Paint(Dark).Box(0f, 1.31f, -0.04f, 2.2f, 0.08f, 0.38f);
            pen.Paint(p.off ? Dark : S(Dark, 0.6f)).Tube(V(-0.34f, 0.3f, 0.03f), V(0.3f, 0.32f, 0.11f), 0.075f, 0.07f, 7).Tube(V(-0.3f, 0.3f, 0.17f), V(0.34f, 0.31f, -0.01f), 0.07f, 0.075f, 7).Tube(V(-0.24f, 0.42f, 0.07f), V(0.26f, 0.44f, 0.11f), 0.06f, 0.06f, 7);
            if (!p.off) Flame(pen, V(0f, 0.4f, 0.07f), 1f);
            pen.Paint(Brass).Tube(V(-0.9f, 1.49f, -0.16f), V(-0.9f, 1.53f, -0.16f), 0.07f, 0.05f, 9).Paint(Linen).Tube(V(-0.9f, 1.53f, -0.16f), V(-0.9f, 1.74f, -0.16f), 0.025f, 0.025f, 7);
            Lit(pen, p, Bulb).Dome(V(-0.9f, 1.78f, -0.16f), V(0.014f, 0.035f, 0.014f), -0.99f, 0.99f, 6, 3);
            pen.Paint(Teal).Tube(V(0.9f, 1.49f, -0.16f), V(0.9f, 1.72f, -0.16f), 0.05f, 0.08f, 9);
            Inside(pen, V(0.9f, 1.68f, -0.16f), 0f, () => Flowers(pen, 0.06f, 0.05f, 6, 0.3f, new[] { 0xF4E3EC, 0xE68A2E }));
        }

        static void Rug(Pen pen, float w, float d, Color a)
        {
            Color b = a.r + a.g + a.b > 1.9f ? Rust : H(0xD9C39A), c = S(a, 0.62f);
            pen.Paint(a).Box(0f, 0.012f, 0f, w, 0.024f, d).Paint(b).Box(0f, 0.016f, 0f, w - 0.24f, 0.024f, d - 0.24f).Paint(a).Box(0f, 0.02f, 0f, w - 0.4f, 0.024f, d - 0.4f);
            int row = 0;
            for (float x = -w / 2f + 0.5f; x < w / 2f - 0.3f; x += 0.5f, row++)
                for (float z = -d / 2f + 0.55f; z < d / 2f - 0.3f; z += 0.5f, row++)
                    Inside(pen, V(x, 0.024f, z), 45f, () => pen.Paint((row & 1) == 0 ? b : c).Box(0f, 0f, 0f, 0.22f, 0.022f, 0.22f));
            pen.Paint(Linen);
            for (float x = -w / 2f + 0.06f; x < w / 2f; x += 0.12f) foreach (float s in new[] { -1f, 1f }) pen.Quad(V(x - 0.02f, 0.012f, s * d / 2f), V(x - 0.014f, 0.006f, s * (d / 2f + 0.11f)), V(x + 0.014f, 0.006f, s * (d / 2f + 0.11f)), V(x + 0.02f, 0.012f, s * d / 2f));
        }

        static readonly int[] Spines = { 0x7B2D2B, 0x2F4F6F, 0x3C6B4A, 0xC79A3E, 0x59406B, 0xD8CDB6, 0x8A4B2A, 0x2A6E78 };

        static void Books(Pen pen, Color wood)
        {
            const float w = 1.5f, h = 2.3f;
            pen.Paint(S(wood, 0.95f)).Box(-w / 2f, h / 2f, 0f, 0.05f, h, 0.34f).Box(w / 2f, h / 2f, 0f, 0.05f, h, 0.34f).Box(0f, h / 2f, 0.16f, w, h, 0.03f).Box(0f, h, 0f, w + 0.1f, 0.06f, 0.38f);
            const int rows = 5;
            for (int r = 0; r < rows; r++)
            {
                float y = 0.05f + r * (h - 0.05f) / rows;
                pen.Paint(S(wood, 1.05f)).Box(0f, y, 0f, w, 0.035f, 0.33f);
                float x = -w / 2f + 0.06f;
                while (x < w / 2f - 0.1f)
                {
                    var c = H(Spines[(int)(pen.Next() * 8f) & 7]);
                    if (pen.Next() < 0.09f)
                    {
                        float gap = pen.Next(0.16f, 0.3f);
                        if (x + gap < w / 2f - 0.06f) pen.Paint(c).Tube(V(x + gap / 2f, y + 0.02f, -0.02f), V(x + gap / 2f, y + 0.17f, -0.02f), 0.05f, 0.035f, 8).Dome(V(x + gap / 2f, y + 0.19f, -0.02f), V(0.055f, 0.04f, 0.055f), -0.99f, 0.99f, 7, 3);
                        x += gap;
                        continue;
                    }
                    float t = pen.Next(0.03f, 0.066f), q = pen.Next(0.24f, 0.34f);
                    pen.Paint(S(c, pen.Next(0.8f, 1.2f))).Box(x + t / 2f, y + 0.018f + q / 2f, -0.02f + pen.Next(-0.015f, 0.015f), t - 0.004f, q, 0.22f);
                    x += t;
                }
            }
        }

        static void CoffeeTable(Pen pen, Color wood)
        {
            pen.Paint(wood).Tube(V(0f, 0.36f, 0f), V(0f, 0.42f, 0f), 0.52f, 0.52f, 22).Paint(S(wood, 0.72f));
            for (int i = 0; i < 3; i++) { float a = i * 2.094f; pen.Tube(V(Mathf.Cos(a) * 0.4f, 0f, Mathf.Sin(a) * 0.4f), V(Mathf.Cos(a) * 0.25f, 0.36f, Mathf.Sin(a) * 0.25f), 0.03f, 0.035f, 6); }
            pen.Paint(H(0x2F4F6F)).Box(-0.18f, 0.44f, 0.06f, 0.26f, 0.035f, 0.19f).Paint(H(0xC79A3E)).Box(-0.17f, 0.475f, 0.05f, 0.24f, 0.03f, 0.17f);
            pen.Paint(Linen).Tube(V(0.2f, 0.42f, -0.1f), V(0.2f, 0.52f, -0.1f), 0.04f, 0.05f, 9).Tube(V(0.1f, 0.42f, 0.24f), V(0.1f, 0.52f, 0.24f), 0.04f, 0.05f, 9);
        }

        static void Dining(Pen pen, Color wood)
        {
            for (int i = 0; i < 5; i++) pen.Paint(S(wood, pen.Next(0.88f, 1.1f))).Box(0f, 0.75f, -0.4f + i * 0.2f, 2f, 0.06f, 0.192f);
            pen.Paint(S(wood, 0.72f));
            foreach (float x in new[] { -0.85f, 0.85f }) foreach (float z in new[] { -0.38f, 0.38f }) pen.Box(x, 0.36f, z, 0.09f, 0.72f, 0.09f);
            pen.Paint(Linen).Box(0f, 0.784f, 0f, 2.04f, 0.01f, 0.34f);
            foreach (float x in new[] { -0.55f, 0.55f })
                foreach (float s in new[] { -1f, 1f })
                    pen.Paint(H(0xEFEAE0)).Tube(V(x, 0.785f, s * 0.3f), V(x, 0.8f, s * 0.3f), 0.09f, 0.13f, 14).Paint(Teal).Tube(V(x + 0.24f, 0.785f, s * 0.26f), V(x + 0.24f, 0.88f, s * 0.26f), 0.035f, 0.045f, 8);
            pen.Paint(Rust).Tube(V(0f, 0.785f, 0f), V(0f, 0.86f, 0f), 0.1f, 0.19f, 12);
            Ball(pen.Paint(H(0xC93B32)), V(0.06f, 0.9f, 0.03f), 0.06f, 8, 4); Ball(pen.Paint(H(0xE0A32E)), V(-0.06f, 0.9f, 0.05f), 0.06f, 8, 4); Ball(pen.Paint(H(0x7FA63A)), V(0f, 0.9f, -0.07f), 0.06f, 8, 4);
        }

        static void Chair(Pen pen, Color cushion)
        {
            pen.Paint(Honey);
            foreach (float x in new[] { -0.2f, 0.2f }) pen.Box(x, 0.22f, -0.2f, 0.05f, 0.44f, 0.05f).Box(x, 0.48f, 0.2f, 0.05f, 0.96f, 0.05f);
            for (int i = 0; i < 3; i++) pen.Box(0f, 0.6f + i * 0.14f, 0.2f, 0.4f, 0.07f, 0.03f);
            pen.Box(0f, 0.45f, 0f, 0.48f, 0.05f, 0.48f).Paint(cushion).Box(0f, 0.49f, 0f, 0.42f, 0.05f, 0.42f, 0.9f);
        }

        static void Kitchen(Pen pen, Color c)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = -0.9f + i * 0.9f;
                pen.Paint(S(c, 1.1f)).Box(x, 0.44f, 0.02f, 0.88f, 0.84f, 0.56f).Paint(S(c, 1.3f)).Box(x, 0.44f, -0.27f, 0.76f, 0.7f, 0.02f).Paint(Brass).Box(x + 0.28f, 0.6f, -0.3f, 0.025f, 0.14f, 0.03f);
            }
            pen.Paint(Honey).Box(0f, 0.89f, 0f, 2.76f, 0.06f, 0.66f).Paint(Black).Box(0.9f, 0.93f, 0f, 0.7f, 0.02f, 0.5f).Paint(H(0xB5483A)).Tube(V(0.75f, 0.94f, 0.02f), V(0.75f, 1.12f, 0.02f), 0.14f, 0.14f, 12).Paint(Black).Tube(V(0.75f, 1.12f, 0.02f), V(0.75f, 1.16f, 0.02f), 0.03f, 0.03f, 6);
            pen.Paint(Stone).Box(-0.1f, 0.925f, 0f, 0.6f, 0.012f, 0.4f).Paint(Brass).Tube(V(-0.1f, 0.92f, 0.24f), V(-0.1f, 1.22f, 0.24f), 0.018f, 0.018f, 7).Tube(V(-0.1f, 1.22f, 0.24f), V(-0.1f, 1.2f, 0.02f), 0.018f, 0.014f, 7);
            pen.Paint(Honey).Box(-0.95f, 0.935f, 0.02f, 0.5f, 0.03f, 0.3f).Paint(H(0xC98F4E)).Dome(V(-0.95f, 1.0f, 0.02f), V(0.19f, 0.09f, 0.1f), -0.9f, 0.99f, 10, 4);
        }

        static void Picture(Pen pen, string what)
        {
            const float w = 0.92f, h = 0.66f;
            pen.Paint(Brass).Box(0f, 0f, 0f, w + 0.12f, h + 0.12f, 0.05f).Paint(H(what == "carax" ? 0x16213F : what == "valley" ? 0xE2B27A : what == "night" ? 0x101B33 : 0x9FC3D0)).Box(0f, 0f, -0.02f, w, h, 0.03f);
            void Stars(int many) { pen.Paint(H(0xE8D3A2)); for (int i = 0; i < many; i++) pen.Box(pen.Next(-w, w) * 0.48f, pen.Next(what == "night" ? 0f : -h, h) * 0.48f, -0.037f, 0.012f, 0.012f, 0.006f); }
            if (what == "carax")
            {
                pen.Paint(H(0xC9803E)).Dome(V(w * 0.12f, 0f, -0.03f), V(h * 0.26f, h * 0.26f, 0.02f), -0.99f, 0.99f, 16, 6).Paint(H(0xE8D3A2));
                Vector3 R(float a) => V(w * 0.12f + Mathf.Cos(a) * h * 0.42f, Mathf.Sin(a) * h * 0.1f + Mathf.Cos(a) * 0.05f, -0.05f);
                for (int i = 0; i < 18; i++) pen.Tube(R(i * Mathf.PI / 9f), R((i + 1) * Mathf.PI / 9f), 0.011f, 0.011f, 4, false);
                Stars(30);
                return;
            }
            if (what == "night")
            {
                // The southern lights over the ice
                for (int i = 0; i < 16; i++) { float x = -w / 2f + 0.03f + i * (w - 0.06f) / 15f, y = 0.02f + 0.07f * Mathf.Sin(i * 0.7f), tall = 0.16f + 0.05f * Mathf.Sin(i * 1.7f); pen.Paint(Color.Lerp(H(0x3FD6A0), H(0x6A7BE0), i / 15f)).Triangle(V(x - 0.035f, y, -0.038f), V(x + 0.01f, y + tall, -0.038f), V(x + 0.035f, y, -0.038f)); }
                Stars(20);
                pen.Paint(H(0xC9D8E8)).Box(0f, -h * 0.4f, -0.03f, w, h * 0.2f, 0.02f);
            }
            pen.Paint(H(what == "valley" ? 0xA9563A : what == "night" ? 0x7F97B5 : 0x4D6E5A));
            for (int i = 0; i < 4; i++) { float x = -w / 2f + i * w / 4f, z = -0.038f - i * 0.001f, low = what == "night" ? -h * 0.32f : -h / 2f; pen.Triangle(V(x, low, z), V(x + w / 8f, h * (what == "night" ? -0.16f : 0f) + h * 0.13f * ((i * 3) % 4) * (what == "night" ? 0.4f : 1f) - h * 0.05f, z), V(x + w / 4f, low, z)); }
            if (what != "night") pen.Paint(H(0xF6E6B8)).Dome(V(w * 0.25f, h * 0.27f, -0.034f), V(0.07f, 0.07f, 0.008f), -0.99f, 0.99f, 12, 4);
        }

        static void PotPlant(Pen pen, Color pot)
        {
            float tall = pen.Next(0.95f, 1.45f);
            pen.Paint(pot).Tube(V(0f, 0f, 0f), V(0f, 0.34f, 0f), 0.16f, 0.22f, 12).Tube(V(0f, 0.34f, 0f), V(0f, 0.4f, 0f), 0.25f, 0.25f, 12).Paint(Soil).Tube(V(0f, 0.4f, 0f), V(0f, 0.405f, 0f), 0.21f, 0.21f, 12);
            for (int i = 0; i < 15; i++)
            {
                float a = i * 2.4f, r = 0.16f + 0.3f * pen.Next(), h = tall * (0.5f + 0.5f * (1f - i / 15f));
                Vector3 f = V(0f, 0.38f, 0f), k = V(Mathf.Cos(a) * r * 0.5f, h, Mathf.Sin(a) * r * 0.5f), t = V(Mathf.Cos(a) * r * 1.9f, h * 0.9f, Mathf.Sin(a) * r * 1.9f), side = V(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.1f;
                pen.Paint(S(H(0x3F7A3E), pen.Next(0.75f, 1.25f))).Tube(f, k, 0.012f, 0.01f, 4, false).Triangle(k, k + side + (t - k) * 0.4f, t).Triangle(k, t, k - side + (t - k) * 0.4f);
            }
        }

        // ------------------------------------------------------------ outside

        static void Fence(Pen pen, Color c)
        {
            pen.Paint(c);
            for (int i = 0; i <= 2; i++) pen.Box(-1.5f + i * 1.5f, 0.3f, 0f, 0.11f, 1.6f, 0.11f).Box(-1.5f + i * 1.5f, 1.13f, 0f, 0.16f, 0.07f, 0.16f, 0.4f);
            for (int i = 0; i < 14; i++) { float x = -1.3f + i * 0.2f; pen.Paint(S(c, pen.Next(0.9f, 1.03f))).Box(x, 0.48f, -0.03f, 0.1f, 0.8f, 0.03f).Box(x, 0.92f, -0.03f, 0.1f, 0.09f, 0.03f, 0.1f); }
            pen.Paint(S(c, 0.85f)).Box(0f, 0.3f, 0.02f, 3f, 0.07f, 0.05f).Box(0f, 0.72f, 0.02f, 3f, 0.07f, 0.05f);
        }

        static void Gate(Pen pen, Color c)
        {
            pen.Paint(c);
            foreach (float x in new[] { -0.68f, 0.68f }) pen.Box(x, 0.85f, 0f, 0.13f, 2.7f, 0.13f);
            const int n = 8;
            Vector3 A(int i) { float a = Mathf.PI * i / n; return V(-Mathf.Cos(a) * 0.68f, 2.12f + Mathf.Sin(a) * 0.42f, 0f); }
            for (int i = 0; i < n; i++) pen.Tube(A(i), A(i + 1), 0.055f, 0.055f, 5);
            for (int i = 1; i < n; i++)
            {
                // Something climbs over it
                pen.Paint(S(Hedge_, pen.Next(0.8f, 1.25f)));
                for (int k = 0; k < 3; k++) Tuft(pen, A(i) + V(pen.Next(-0.07f, 0.07f), pen.Next(-0.07f, 0.02f), pen.Next(-0.07f, 0.07f)), 0.17f, pen.Next(-0.02f, 0.14f), 5);
                if ((i & 1) == 0) Bloom(pen, A(i) + V(0f, 0.09f, -0.09f), 0.075f, H(0xF0A9B8));
            }
        }

        static void Hedge(Pen pen)
        {
            for (int i = 0; i < 6; i++)
                for (int r = 0; r < 2; r++)
                    pen.Paint(S(Hedge_, pen.Next(0.8f, 1.15f))).Boulder(V(-1.25f + i * 0.5f, 0.27f + r * 0.42f, pen.Next(-0.05f, 0.05f)), V(0.78f, 0.7f, 0.68f), 0.16f, 0.22f);
        }

        static void Stones_(Pen pen, float w, float d)
        {
            int nx = Mathf.RoundToInt(w * 2f / 0.36f), nz = Mathf.Max(1, Mathf.RoundToInt(d * 2f / 0.36f));
            foreach (float s in new[] { -1f, 1f })
            {
                for (int i = 0; i < nx; i++) { pen.Paint(S(Stone, pen.Next(0.72f, 1.1f))); Rock(pen, V(-w + (i + 0.5f) * 2f * w / nx, 0.02f, s * d), V(0.34f, 0.34f, 0.24f)); }
                for (int i = 0; i < nz; i++) { pen.Paint(S(Stone, pen.Next(0.72f, 1.1f))); Rock(pen, V(s * w, 0.02f, -d + (i + 0.5f) * 2f * d / nz), V(0.24f, 0.34f, 0.34f)); }
            }
        }

        static void FlowerBed(Pen pen, int[] colours)
        {
            Stones_(pen, 1.1f, 0.42f);
            pen.Paint(Soil).Box(0f, -0.1f, 0f, 2.2f, 0.4f, 0.84f);
            Inside(pen, V(0f, 0.09f, 0f), 0f, () => Flowers(pen, 1.0f, 0.34f, 34, 0.46f, colours));
        }

        static void FlowerBox(Pen pen, int[] colours)
        {
            pen.Paint(Dark).Box(0f, 0.12f, 0f, 1.7f, 0.24f, 0.28f).Paint(Soil).Box(0f, 0.235f, 0f, 1.62f, 0.03f, 0.22f);
            Inside(pen, V(0f, 0.22f, 0f), 0f, () => Flowers(pen, 0.76f, 0.09f, 20, 0.3f, colours));
            // Some hang over the edge
            for (int i = 0; i < 9; i++) { pen.Paint(S(Leaf, pen.Next(0.8f, 1.2f))); Tuft(pen, V(-0.75f + i * 0.19f, 0.23f, -0.13f), 0.1f, -0.17f, 2); }
        }

        static void VegetableBed(Pen pen)
        {
            pen.Paint(Oak);
            foreach (float s in new[] { -1f, 1f }) pen.Box(s * 0.85f, 0.02f, 0f, 0.07f, 0.64f, 2.4f).Box(0f, 0.02f, s * 1.2f, 1.76f, 0.64f, 0.07f);
            pen.Paint(Soil).Box(0f, 0.0f, 0f, 1.66f, 0.5f, 2.36f).Paint(S(Soil, 1.25f));
            for (int i = 0; i < 3; i++) pen.Box(-0.52f + i * 0.52f, 0.26f, 0f, 0.26f, 0.05f, 2.3f, 0.6f);
        }

        /// <summary>What grows in a vegetable bed, from just planted (0) to ready to pick (3).</summary>
        public static void Crop(Pen pen, string what, int stage)
        {
            pen.Seed(what.Length * 31 + 7);
            const float soil = 0.27f;
            for (int i = 0; i < 3; i++)
                for (int k = 0; k < 5; k++)
                {
                    float x = -0.52f + i * 0.52f, z = -0.94f + k * 0.47f, grow = stage switch { 0 => 0.22f, 1 => 0.5f, 2 => 0.82f, _ => 1f } * pen.Next(0.88f, 1.1f);
                    var at = V(x, soil, z);
                    var green = S(what == "lettuce" ? H(0x6FA03C) : Leaf, pen.Next(0.85f, 1.25f));
                    if (stage == 0) { pen.Paint(S(H(0x86B552), pen.Next(0.9f, 1.15f))); Tuft(pen, at, 0.07f, 0.09f, 2); continue; }
                    switch (what)
                    {
                        case "tomato":
                            pen.Paint(Oak).Box(x, soil + 0.48f, z + 0.04f, 0.02f, 0.96f, 0.02f);
                            pen.Paint(green).Tube(at, at + V(0f, 0.85f * grow, 0f), 0.014f, 0.009f, 4, false);
                            for (int t = 0; t < 4; t++) Tuft(pen, at + V(0f, (0.12f + t * 0.2f) * grow, 0f), 0.2f * grow, 0.14f * grow, 4);
                            if (stage < 2) break;
                            for (int t = 0; t < 4; t++) Ball(pen.Paint(stage == 2 ? H(0x9DB04A) : H(0xD23A2C)), at + V(pen.Next(-0.12f, 0.12f), pen.Next(0.25f, 0.7f), -0.1f + pen.Next(-0.05f, 0.05f)), stage == 2 ? 0.032f : 0.047f, 7, 4);
                            break;
                        case "pumpkin":
                            if ((k & 1) == 1) { pen.Paint(green); Tuft(pen, at, 0.24f * grow, 0.1f, 5); break; }
                            pen.Paint(green); Tuft(pen, at, 0.34f * grow, 0.2f * grow, 7);
                            if (stage < 2) break;
                            float r = stage == 2 ? 0.09f : 0.17f;
                            pen.Paint(S(stage == 2 ? H(0xB7A23A) : H(0xDE7A22), pen.Next(0.9f, 1.1f))).Dome(at + V(0f, r * 0.62f, -0.06f), V(r, r * 0.78f, r), -0.95f, 0.95f, 9, 5);
                            pen.Paint(Leaf).Tube(at + V(0f, r * 1.3f, -0.06f), at + V(0.02f, r * 1.3f + 0.07f, -0.06f), 0.018f, 0.012f, 5);
                            break;
                        default:
                            pen.Paint(green); Tuft(pen, at, 0.22f * grow, 0.13f * grow, 7);
                            pen.Paint(S(green, 1.12f)); Tuft(pen, at + V(0f, 0.02f, 0f), 0.15f * grow, 0.2f * grow, 6);
                            if (stage == 3) pen.Paint(H(0xA9CF6B)).Dome(at + V(0f, 0.08f, 0f), V(0.1f, 0.1f, 0.1f), -0.3f, 0.99f, 8, 3);
                            break;
                    }
                }
        }

        static void Path(Pen pen, Color c)
        {
            for (int i = 0; i < 3; i++)
                for (int k = 0; k < 2; k++)
                {
                    pen.Paint(S(c, pen.Next(0.78f, 1.08f)));
                    Flag(pen, -0.5f + i * 0.5f + pen.Next(-0.03f, 0.03f), (k == 0 ? -0.34f : 0.34f) + (i & 1) * 0.08f - 0.04f, 0.3f, 0.02f + pen.Next(0f, 0.012f));
                }
        }

        static void Pond(Pen pen)
        {
            pen.Paint(S(Stone, 0.6f)).Tube(V(0f, -0.9f, 0f), V(0f, 0.01f, 0f), 3.02f, 2.96f, 32, false).Paint(Water).Tube(V(0f, -0.3f, 0f), V(0f, 0.03f, 0f), 2.9f, 2.9f, 36);
            for (int i = 0; i < 32; i++)
            {
                float a = i * Mathf.PI / 16f, r = pen.Next(2.86f, 3.0f);
                pen.Paint(S(Stone, pen.Next(0.65f, 1.05f)));
                Inside(pen, V(Mathf.Cos(a) * r, 0.03f, Mathf.Sin(a) * r), -a * Mathf.Rad2Deg, () => pen.Box(0f, 0f, 0f, 0.5f, pen.Next(0.28f, 0.46f), 0.55f, pen.Next(0.66f, 0.84f)));
            }
            foreach (var (x, z) in new[] { (-1f, -1.5f), (0.6f, -1.9f), (1.5f, -1.2f), (-0.4f, 1.6f), (1.1f, 1.9f), (-1.6f, 1.3f) })
            {
                pen.Paint(H(0x4E8A45)).Tube(V(x, 0.03f, z), V(x, 0.05f, z), 0.26f, 0.26f, 10).Tube(V(x + 0.38f, 0.03f, z + 0.2f), V(x + 0.38f, 0.045f, z + 0.2f), 0.18f, 0.18f, 9);
                pen.Paint(H(0xF1C7DA)); Tuft(pen, V(x, 0.05f, z), 0.13f, 0.13f, 8);
            }
            for (int i = 0; i < 4; i++) { float a = 2.2f + i * 0.13f; pen.Paint(S(Leaf, pen.Next(0.8f, 1.2f))); Tuft(pen, V(Mathf.Cos(a) * 2.6f, 0f, Mathf.Sin(a) * 2.6f), 0.16f, 0.95f, 7); }
        }

        /// <summary>The planks of a garden bridge, so many metres from its middle.</summary>
        public static float Arch(float x) => 0.12f + 0.85f * Mathf.Max(0f, 1f - x * x / 12.25f);

        static void Bridge(Pen pen, Color rail)
        {
            for (int i = 0; i < 15; i++)
            {
                float x = -3.5f + i * 0.5f;
                pen.Paint(S(Honey, pen.Next(0.85f, 1.1f))).Box(x, Arch(x) - 0.035f, 0f, 0.46f, 0.07f, 1.2f);
                if (i == 14) break;
                pen.Paint(rail);
                foreach (float s in new[] { -0.58f, 0.58f })
                {
                    pen.Tube(V(x, Arch(x) + 0.75f, s), V(x + 0.5f, Arch(x + 0.5f) + 0.75f, s), 0.045f, 0.045f, 6);
                    pen.Tube(V(x, Arch(x) - 0.12f, s * 0.9f), V(x + 0.5f, Arch(x + 0.5f) - 0.12f, s * 0.9f), 0.06f, 0.06f, 5);
                }
            }
            pen.Paint(rail);
            foreach (float s in new[] { -0.58f, 0.58f }) for (int i = 0; i < 8; i++) { float x = -3.5f + i; pen.Tube(V(x, i == 0 || i == 7 ? -0.5f : Arch(x) - 0.1f, s), V(x, Arch(x) + 0.8f, s), 0.045f, 0.045f, 6); }
        }

        static void Campfire(Pen pen, Placed p)
        {
            for (int i = 0; i < 11; i++) { float a = i * Mathf.PI / 5.5f; pen.Paint(S(Stone, pen.Next(0.6f, 1f))); Inside(pen, V(Mathf.Cos(a) * 0.72f, 0.07f, Mathf.Sin(a) * 0.72f), -a * Mathf.Rad2Deg, () => pen.Boulder(Vector3.zero, V(0.36f, 0.4f, 0.42f), 0.16f)); }
            pen.Paint(H(0x2B2523)).Tube(V(0f, -0.1f, 0f), V(0f, 0.05f, 0f), 0.62f, 0.5f, 12).Paint(Dark);
            for (int i = 0; i < 5; i++) { float a = i * 1.257f; pen.Tube(V(Mathf.Cos(a) * 0.45f, 0.08f, Mathf.Sin(a) * 0.45f), V(-Mathf.Cos(a) * 0.05f, 0.5f, -Mathf.Sin(a) * 0.05f), 0.06f, 0.05f, 6); }
            if (!p.off) Flame(pen, V(0f, 0.3f, 0f), 1.7f);
        }

        static void GardenChair(Pen pen, Color c)
        {
            pen.Paint(Honey);
            for (int i = 0; i < 5; i++) pen.Box(-0.28f + i * 0.14f, 0.34f, 0f, 0.125f, 0.04f, 0.6f).Box(-0.28f + i * 0.14f, 0.72f, 0.34f, 0.125f, 0.72f, 0.04f);
            foreach (float s in new[] { -0.38f, 0.38f }) pen.Box(s, 0.27f, -0.25f, 0.06f, 0.54f, 0.08f).Box(s, 0.27f, 0.3f, 0.06f, 0.54f, 0.08f).Box(s, 0.55f, 0.02f, 0.13f, 0.04f, 0.72f);
            Soft(pen, 0f, 0.4f, -0.02f, 0.6f, 0.1f, 0.54f, c);
        }

        static void Bench(Pen pen, Color wood)
        {
            pen.Paint(wood);
            for (int i = 0; i < 4; i++) pen.Box(0f, 0.45f, -0.2f + i * 0.13f, 1.7f, 0.05f, 0.11f).Box(0f, 0.58f + i * 0.12f, 0.3f, 1.7f, 0.09f, 0.04f);
            foreach (float s in new[] { -0.75f, 0.75f }) pen.Box(s, 0.22f, 0f, 0.08f, 0.44f, 0.5f).Box(s, 0.72f, 0.28f, 0.07f, 0.6f, 0.05f);
            Cushion(pen, -0.55f, 0.7f, 0.16f, 10f, Mustard); Cushion(pen, 0.57f, 0.7f, 0.16f, -12f, Teal);
        }

        static void StreetLamp(Pen pen, Placed p)
        {
            pen.Paint(Black).Tube(V(0f, -0.3f, 0f), V(0f, 0.18f, 0f), 0.17f, 0.12f, 10).Tube(V(0f, 0.18f, 0f), V(0f, 2.5f, 0f), 0.05f, 0.036f, 8).Tube(V(0f, 2.5f, 0f), V(0f, 2.56f, 0f), 0.1f, 0.17f, 9).Tube(V(0f, 2.94f, 0f), V(0f, 3.14f, 0f), 0.22f, 0.03f, 9);
            for (int i = 0; i < 6; i++) { float a = i * 1.0472f; pen.Tube(V(Mathf.Cos(a) * 0.16f, 2.56f, Mathf.Sin(a) * 0.16f), V(Mathf.Cos(a) * 0.19f, 2.95f, Mathf.Sin(a) * 0.19f), 0.012f, 0.012f, 4, false); }
            Lit(pen, p, Pieces.Warm).Dome(V(0f, 2.74f, 0f), V(0.1f, 0.13f, 0.1f), -0.99f, 0.99f, 10, 5);
        }

        static void Hanging(Pen pen, Placed p, Color shade)
        {
            pen.Paint(Black).Tube(V(0f, p.pitch.top, 0f), V(0f, -0.48f, 0f), 0.01f, 0.01f, 5).Paint(shade).Tube(V(0f, -0.72f, 0f), V(0f, -0.48f, 0f), 0.25f, 0.06f, 16, false);
            Lit(pen, p, Bulb).Dome(V(0f, -0.68f, 0f), V(0.07f, 0.07f, 0.07f), -0.99f, 0.99f, 10, 5);
        }

        static void Festoon(Pen pen, Placed p)
        {
            pen.Paint(Oak);
            foreach (float x in new[] { -2f, 2f }) pen.Tube(V(x, -0.5f, 0f), V(x, 2.62f, 0f), 0.05f, 0.04f, 7).Tube(V(x, 2.62f, 0f), V(x, 2.72f, 0f), 0.06f, 0.01f, 7);
            Cable(pen, p, V(-2f, 2.55f, 0f), V(2f, 2.55f, 0f), 0.3f, 9);
        }

        // ------------------------------------------------------------ the big ones

        static void Spheres(Pen pen, Placed p, bool still)
        {
            pen.Paint(S(Pale, 0.8f)).Tube(V(0f, -0.6f, 0f), V(0f, 0.22f, 0f), 2.5f, 2.42f, 40).Paint(Pale).Ring(V(0f, 0.36f, 0f), 2.1f, 2.44f, 0.3f, 40).Paint(p.stage >= 1 ? Water : S(Pale, 0.62f)).Tube(V(0f, 0.2f, 0f), V(0f, p.stage >= 1 ? 0.36f : 0.24f, 0f), 2.1f, 2.1f, 40);
            if (p.stage < 1) return;
            pen.Paint(Pale).Tube(V(0f, 0.2f, 0f), V(0f, 0.8f, 0f), 1.0f, 0.82f, 8).Paint(S(Pale, 0.9f)).Tube(V(0f, 0.8f, 0f), V(0f, 0.92f, 0f), 0.95f, 0.95f, 8).Paint(Pale).Tube(V(0f, 0.92f, 0f), V(0f, 1.7f, 0f), 0.5f, 0.36f, 8).Paint(Brass).Tube(V(0f, 1.7f, 0f), V(0f, 1.8f, 0f), 0.46f, 0.5f, 14);
            for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f + 0.39f; Inside(pen, V(Mathf.Cos(a) * 0.86f, 0.5f, Mathf.Sin(a) * 0.86f), -a * Mathf.Rad2Deg, () => pen.Shine(Pieces.Cyan).Box(0f, 0f, 0f, 0.04f, 0.3f, 0.05f)); }
            // Four thin jets of water
            pen.Paint(H(0xBFE4F2));
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI / 2f + 0.785f;
                Vector3 J(float t) => V(Mathf.Cos(a) * (1.95f - t * 0.75f), 0.36f + 2.48f * t * (1f - t), Mathf.Sin(a) * (1.95f - t * 0.75f));
                for (int k = 0; k < 7; k++) pen.Tube(J(k / 7f), J((k + 1) / 7f), 0.022f, 0.022f, 5, false);
            }
            if (p.stage >= 2) pen.Paint(Brass).Tube(V(0f, 1.8f, 0f), V(0f, 1.92f, 0f), 0.14f, 0.1f, 10);
            if (p.stage >= 3) Ball(pen.Shine(Bulb), V(0f, 3.35f, 0f), 0.36f, 20, 11);
            if (!still) return;
            var f = pen.Frame;
            foreach (var part in Turning(p)) { pen.Within(part.at, 0f); part.draw(pen); pen.Frame = f; }
        }

        /// <summary>A part of something that never stands still: how it looks round its own middle, and how it turns.</summary>
        public struct Turns { public Vector3 at, axis; public float speed; public Action<Pen> draw; }

        /// <summary>The rings and the planets of the fountain. Nothing else has any.</summary>
        public static List<Turns> Turning(Placed p)
        {
            var parts = new List<Turns>();
            if (p.kind != "spheres" || p.stage < 2) return parts;
            var middle = V(0f, 3.35f, 0f);
            void Hoop(float r, float thick, Vector3 up, Color c, float speed, Vector3 axis)
            {
                up = up.normalized;
                var s = Vector3.Cross(up, Mathf.Abs(up.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
                parts.Add(new Turns
                {
                    at = middle, axis = axis.normalized, speed = speed, draw = pen =>
                    {
                        pen.Within(Vector3.zero, s, up, Vector3.Cross(s, up));
                        pen.Paint(c).Ring(Vector3.zero, r - thick, r, thick * 1.6f, 48).Paint(S(c, 0.7f));
                        for (int i = 0; i < 24; i++) { float a = i * Mathf.PI / 12f; pen.Box(Mathf.Cos(a) * (r + 0.01f), 0f, Mathf.Sin(a) * (r + 0.01f), 0.05f, thick * 2f, 0.05f); }
                    }
                });
            }
            var bronze = H(0xB07A3E);
            Hoop(1.5f, 0.09f, V(1f, 0f, 0.15f), Brass, 4f, Vector3.up); Hoop(1.36f, 0.075f, V(0.45f, 1f, 0.2f), bronze, -9f, V(0.2f, 1f, 0f)); Hoop(1.22f, 0.07f, V(-0.6f, 0.8f, 0.35f), Brass, 13f, V(0f, 1f, 0.3f)); Hoop(1.08f, 0.06f, V(0.2f, 0.5f, 1f), bronze, -18f, V(-0.3f, 1f, 0.2f));
            if (p.stage < 3) return parts;
            foreach (var (r, a, y, size, c, speed) in new[] { (0.56f, 0.6f, 0.1f, 0.07f, 0xC97B4A, 46f), (0.7f, 2.6f, -0.14f, 0.09f, 0x4A86C9, 31f), (0.82f, 4.4f, 0.16f, 0.08f, 0xB84A36, 22f), (0.92f, 5.6f, -0.2f, 0.11f, 0xD9B77A, 14f) })
                parts.Add(new Turns { at = middle, axis = Vector3.up, speed = speed, draw = pen => Ball(pen.Paint(H(c)), V(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), size, 12, 7) });
            return parts;
        }

        static void MoonGate(Pen pen, Placed p)
        {
            const float r = 1.75f, up = 1.5f;
            var here = pen.Frame;
            int courses = p.stage == 0 ? 2 : 9;
            foreach (float s in new[] { -1f, 1f })
                for (int k = -1; k < courses; k++)
                    for (int c = 0; c < 4; c++)
                    {
                        float y = 0.17f + k * 0.34f, x0 = 2.05f + c * 0.42f + (k & 1) * 0.1f, inside = Mathf.Sqrt(Mathf.Max(0f, 2.15f * 2.15f - (y - up) * (y - up)));
                        if (x0 - 0.21f < inside - 0.12f || (c + Mathf.Max(k, 0)) * 0.34f > 3.5f) continue;
                        pen.Paint(S(Stone, pen.Next(0.74f, 1.08f))).Box(s * x0, y, 0f, 0.41f, 0.33f, 0.46f);
                    }
            const int ring = 26;
            for (int i = 0; i < ring; i++)
            {
                float a = -0.95f + i * (Mathf.PI + 1.9f) / (ring - 1);
                var w = V(Mathf.Cos(a), Mathf.Sin(a), 0f);
                // The foundations are the lowest stones of the ring
                if (p.stage == 0 && w.y > -0.45f) continue;
                pen.Within(V(0f, up, 0f) + w * (r + 0.24f), V(w.y, -w.x, 0f), w, V(0f, 0f, 1f));
                pen.Paint(S(Pale, pen.Next(0.82f, 1.05f))).Box(0f, 0f, 0f, 0.385f, 0.48f, 0.62f, 1.12f);
                pen.Frame = here;
            }
            if (p.stage < 2) return;
            foreach (float s in new[] { -1f, 1f })
                for (int i = 0; i < 12; i++)
                {
                    float a = 0.42f + i * 0.125f;
                    var at = V(s * Mathf.Cos(a) * 2.26f, up + Mathf.Sin(a) * 2.26f, 0f);
                    pen.Paint(S(Hedge_, pen.Next(0.75f, 1.2f))).Boulder(at, V(0.46f, 0.26f, 0.66f), 0.3f);
                    for (int k = 0; k < 3; k++) { pen.Paint(S(Hedge_, pen.Next(0.9f, 1.4f))); Tuft(pen, at + V(pen.Next(-0.18f, 0.18f), 0f, pen.Next(-0.36f, 0.3f)), 0.2f, pen.Next(-0.22f, 0.1f), 4); }
                    foreach (float z in new[] { -0.36f, 0.34f }) if (pen.Next() < 0.75f) Bloom(pen, at + V(pen.Next(-0.15f, 0.15f), pen.Next(0f, 0.14f), z), 0.085f, H(pen.Next() < 0.5f ? 0xF4E3EC : 0xE8506A));
                }
        }

        // ------------------------------------------------------------

        /// <summary>Draws one piece where the pen stands.</summary>
        /// <param name="whole">With what moves and what grows, for a plan. In the world those are drawn by themselves.</param>
        public static bool Draw(Pen pen, Placed p, bool whole)
        {
            var kind = Pieces.Get(p.kind);
            if (kind == null) return false;
            var m = Items.Wall(p.matter);
            var tint = Cozy.TintOf(kind, p.matter);
            var c = tint?.colour ?? Color.white;
            switch (p.kind)
            {
                case "gable": case "glassroof": Roof(pen, m, p.pitch.of > 0 ? p.pitch : Pitch.Alone, kind.glass); return true;
                case "pane": GlassWall(pen, m); return true;
                case "chimney": Chimney(pen, p.pitch.top > 0f ? p.pitch.top : 1.4f); return true;
                case "flowerbox": FlowerBox(pen, tint.mixed); return true;
                case "sofa": Sofa(pen, 2.3f, c); return true;
                case "armchair": Sofa(pen, 1.05f, c); return true;
                case "hearth": Hearth(pen, p); return true;
                case "rug": Rug(pen, 3f, 2.1f, c); return true;
                case "bookshelf": Books(pen, c); return true;
                case "coffeetable": CoffeeTable(pen, c); return true;
                case "diningtable": Dining(pen, c); return true;
                case "chair": Chair(pen, c); return true;
                case "kitchen": Kitchen(pen, c); return true;
                case "picture": Picture(pen, tint.id); return true;
                case "plant": PotPlant(pen, c); return true;
                case "hanging": Hanging(pen, p, c); return true;
                case "streetlamp": StreetLamp(pen, p); return true;
                case "strings": Cable(pen, p, V(-1.5f, 2.74f, -0.17f), V(1.5f, 2.74f, -0.17f), 0.16f, 7); return true;
                case "festoon": Festoon(pen, p); return true;
                case "fence": Fence(pen, c); return true;
                case "gate": Gate(pen, c); return true;
                case "hedge": Hedge(pen); return true;
                case "flowerbed": FlowerBed(pen, tint.mixed); return true;
                case "vegetables": VegetableBed(pen); if (whole) Crop(pen, tint.id, Cozy.Ripe); return true;
                case "path": Path(pen, c); return true;
                case "pond": Pond(pen); return true;
                case "bridge": Bridge(pen, c); return true;
                case "campfire": Campfire(pen, p); return true;
                case "gardenchair": GardenChair(pen, c); return true;
                case "bench": Bench(pen, c); return true;
                case "spheres": Spheres(pen, p, whole); return true;
                case "moongate": MoonGate(pen, p); return true;
            }
            return false;
        }
    }
}
