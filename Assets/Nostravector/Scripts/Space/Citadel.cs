using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The Citadel el Erisconos on Eris, as the nightmare of the Erisians shows it: a great spire of crystal with six around it, a ring of
    /// blades that lean inwards, a gate, and a road over the ice to a place where a ship can stand. And the hatch over the reactor of Charon.
    /// North is +z.
    /// </summary>
    public static class Citadel
    {
        static readonly Color Lilac = Items.Hex(0xA79BD6), Pale = Items.Hex(0xBDB2E6), Midnight = Items.Hex(0x1C2350), Slab = Items.Hex(0x39457C), Frost = Items.Hex(0x9DB6DC), Argent = Items.Hex(0xC4D2EE);
        static readonly Color Cold = new Color(0.42f, 0.86f, 1f), Plum = new Color(0.72f, 0.40f, 1f), Teal = new Color(0.16f, 1f, 0.62f);
        const int Blades = 40;

        /// <summary>What nobody can walk through: where, and how wide.</summary>
        public static readonly (Vector2 at, float wide)[] Solids = Round();
        /// <summary>Who guards the place: where they stand, and which way they look.</summary>
        public static readonly (Vector2 at, float turn)[] Guards = { (new Vector2(-4.3f, 24f), 0f), (new Vector2(4.3f, 24f), 0f), (new Vector2(-9.5f, -25f), 25f), (new Vector2(9.5f, -25f), -25f), (new Vector2(-6f, 55f), 40f), (new Vector2(6f, 55f), -40f) };

        static (Vector2, float)[] Round()
        {
            var all = new List<(Vector2, float)> { (new Vector2(0f, Erisconos.Spire), 15.5f), (new Vector2(0f, -3f), 3.4f), (new Vector2(-5.6f, Erisconos.Gate), 1.8f), (new Vector2(5.6f, Erisconos.Gate), 1.8f), (new Vector2(-9.2f, Erisconos.Gate - 0.6f), 1.5f), (new Vector2(9.2f, Erisconos.Gate - 0.6f), 1.5f), (new Vector2(-4.4f, -31.5f), 1.3f), (new Vector2(4.4f, -31.5f), 1.3f) };
            for (int i = 0; i < Blades; i++) if (Stands(i, out var at)) all.Add((at, 3.0f));
            return all.ToArray();
        }

        /// <summary>One of the ring, unless the gate is there.</summary>
        static bool Stands(int i, out Vector2 at)
        {
            float a = i / (float)Blades * Mathf.PI * 2f;
            at = new Vector2(Mathf.Sin(a) * Erisconos.Ring, Erisconos.Middle + Mathf.Cos(a) * Erisconos.Ring);
            return Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 0f)) > 13f;
        }

        /// <summary>A crystal that is lit from inside: thin lines of light run up it.</summary>
        static void Lit(Pen pen, Vector3 foot, Vector3 way, float radius, float length, Color skin, float glow, float thick = 0.30f)
        {
            way = way.normalized;
            pen.Paint(Pen.Shade(skin, pen.Next(0.92f, 1.08f))).Crystal(foot, way, radius, length);
            if (glow <= 0f) return;
            var side = Vector3.Cross(way, Vector3.forward).normalized;
            for (int i = 0; i < 3; i++)
            {
                var out_ = Quaternion.AngleAxis(i * 120f + 30f, way) * side * (radius * 1.005f);
                pen.Shine(Pen.Shade(i == 1 ? Plum : Cold, glow)).Tube(foot + out_, foot + out_ + way * (length * 0.71f), Mathf.Min(radius * 0.045f + 0.008f, thick), Mathf.Min(radius * 0.035f + 0.006f, thick), 4, false);
            }
        }

        /// <param name="radius">Of the world: the place is level, but the world is round.</param>
        public static Transform Build(Transform parent, float radius)
        {
            var root = new GameObject("Citadel").transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(79);
            void Stand(float x, float z, float turn = 0f) => pen.At(new Vector3(x, -(x * x + z * z) / (2f * radius), z), turn);
            // It is seen from far off, and from there it has to be in one piece
            float hall = Erisconos.Spire;

            // The place for a ship, with a ring of lights around it, and the road from there
            Stand(0f, Erisconos.Pad);
            for (int i = 0; i < 16; i++) { float a = i / 16f * Mathf.PI * 2f; Stand(Mathf.Sin(a) * 19f, Erisconos.Pad + Mathf.Cos(a) * 19f); pen.Paint(Midnight).Tube(Vector3.zero, new Vector3(0f, 0.35f, 0f), 0.34f, 0.24f, 6).Shine(i % 2 == 0 ? Cold : Plum).Dome(new Vector3(0f, 0.36f, 0f), new Vector3(0.17f, 0.2f, 0.17f), 0f, 1f, 6, 3); }
            for (int i = 0; i < 28; i++)
            {
                float z = Erisconos.Pad - 20f - i * 1.9f;
                if (z < 19f) break;
                Stand(0f, z);
                pen.Paint(Pen.Shade(i % 2 == 0 ? Slab : Midnight, pen.Next(0.9f, 1.1f))).Box(0f, 0f, 0f, 5.2f, 0.09f, 1.84f);
                foreach (float s in new[] { -1f, 1f }) pen.Shine(Pen.Shade(Cold, 0.7f)).Box(s * 2.5f, 0.05f, 0f, 0.06f, 0.02f, 1.9f);
            }
            for (int i = 0; i < 5; i++)
                foreach (float s in new[] { -1f, 1f }) { Stand(s * 4.1f, 27f + i * 6.4f); Lit(pen, new Vector3(0f, -0.1f, 0f), new Vector3(s * -0.05f, 1f, 0f), 0.36f, 3.6f + (i & 1) * 0.8f, Lilac, 0.9f); }

            // The gate, and the ring
            foreach (float s in new[] { -1f, 1f })
            {
                Stand(s * 5.6f, Erisconos.Gate);
                Lit(pen, new Vector3(0f, -0.4f, 0f), new Vector3(s * -0.17f, 1f, 0f), 2.1f, 25f, Lilac, 0.9f, 0.05f);
                Stand(s * 9.2f, Erisconos.Gate - 0.6f);
                Lit(pen, new Vector3(0f, -0.4f, 0f), new Vector3(s * -0.10f, 1f, 0f), 1.6f, 17f, Lilac, 0.6f, 0.04f);
            }
            for (int i = 0; i < Blades; i++)
            {
                if (!Stands(i, out var at)) continue;
                Stand(at.x, at.y);
                var in_ = new Vector3(-at.x, 0f, Erisconos.Middle - at.y).normalized;
                Lit(pen, new Vector3(0f, -0.5f, 0f), in_ * 0.16f + Vector3.up, pen.Next(1.9f, 2.6f), pen.Next(12f, 20f), Pen.Shade(Lilac, 0.8f), i % 2 == 0 ? 0.6f : 0f);
                foreach (float s in new[] { -1f, 1f }) Lit(pen, new Vector3(-in_.z, 0f, in_.x) * (s * 2.6f) + new Vector3(0f, -0.4f, 0f), in_ * 0.1f + Vector3.up + new Vector3(-in_.z, 0f, in_.x) * (s * 0.12f), pen.Next(0.7f, 1.1f), pen.Next(4f, 8f), Pen.Shade(Lilac, 0.7f), 0f);
            }

            // The court: rings of slabs around a basin of cold light
            for (int r = 0; r < 5; r++)
            {
                float far = 5.6f + r * 3.6f;
                int many = Mathf.RoundToInt(far * 2f * Mathf.PI / 3.4f);
                for (int i = 0; i < many; i++)
                {
                    float a = (i + (r & 1) * 0.5f) / many * Mathf.PI * 2f, x = Mathf.Sin(a) * far, z = -3f + Mathf.Cos(a) * far;
                    if (z < -29f) continue;
                    Stand(x, z, a * Mathf.Rad2Deg);
                    // Narrower towards the middle, and a finger's breadth between them
                    float half = Mathf.PI / many, inner = (far - 1.72f) * Mathf.Tan(half) - 0.04f, outer = (far + 1.72f) * Mathf.Tan(half) - 0.04f;
                    Vector3 V(float px, float py, float pz) => new Vector3(px, py, pz);
                    pen.Paint(Pen.Shade((i + r) % 3 == 0 ? Midnight : Slab, pen.Next(0.88f, 1.12f))).Block(V(-inner, -0.05f, -1.72f), V(inner, -0.05f, -1.72f), V(outer, -0.05f, 1.72f), V(-outer, -0.05f, 1.72f), V(-inner, 0.04f, -1.72f), V(inner, 0.04f, -1.72f), V(outer, 0.04f, 1.72f), V(-outer, 0.04f, 1.72f));
                    if (r == 2) pen.Shine(Pen.Shade(Plum, 0.6f)).Box(0f, 0.045f, 1.76f, outer * 2f, 0.02f, 0.06f);
                }
            }
            Stand(0f, -3f);
            pen.Paint(Midnight).Ring(new Vector3(0f, 0.30f, 0f), 2.5f, 3.2f, 0.6f, 28).Paint(Argent).Ring(new Vector3(0f, 0.63f, 0f), 2.45f, 3.25f, 0.07f, 28).Shine(Pen.Shade(Cold, 0.75f)).Tube(new Vector3(0f, 0.36f, 0f), new Vector3(0f, 0.40f, 0f), 2.48f, 2.48f, 28);
            for (int i = 0; i < 7; i++) { float a = i * 0.898f, tall = i == 0 ? 4.6f : pen.Next(1.4f, 3f); Lit(pen, i == 0 ? Vector3.zero : new Vector3(Mathf.Sin(a) * 1.1f, 0f, Mathf.Cos(a) * 1.1f), new Vector3(Mathf.Sin(a) * 0.22f * Mathf.Min(i, 1), 1f, Mathf.Cos(a) * 0.22f * Mathf.Min(i, 1)), i == 0 ? 0.55f : 0.3f, tall, Pale, 0.9f); }

            // The hall: the great spire, six that crown it, and a door of light at the top of three steps
            Stand(0f, hall);
            Lit(pen, new Vector3(0f, -1f, 0f), Vector3.up, 6.4f, 78f, Pale, 1f);
            for (int i = 0; i < 6; i++)
            {
                float a = (i + 0.5f) / 6f * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                Lit(pen, way * 9.5f + new Vector3(0f, -1f, 0f), way * 0.13f + Vector3.up, 3.5f, 44f + (i % 3) * 5f, Lilac, 0.9f);
            }
            for (int i = 0; i < 3; i++) pen.Paint(Pen.Shade(i == 1 ? Slab : Midnight, 1f + i * 0.08f)).Box(0f, 0.16f + i * 0.32f, 14.6f - i * 0.9f, 10f - i * 1.1f, 0.33f, 5f - i * 0.6f);
            pen.Paint(Midnight).Box(0f, 4.4f, 10.4f, 6.6f, 8.2f, 3.4f, 0.8f).Shine(Pen.Shade(Cold, 0.9f)).Box(0f, 3.5f, 12.2f, 2.6f, 5.2f, 0.12f, 0.72f).Shine(Plum).Crystal(new Vector3(0f, 6.6f, 12.1f), Vector3.up, 0.42f, 1.7f);
            foreach (float s in new[] { -1f, 1f }) { pen.Paint(Argent).Box(s * 1.62f, 3.6f, 12.15f, 0.34f, 5.6f, 0.36f, 0.8f); Lit(pen, new Vector3(s * 4.4f, 0f, 14.5f), new Vector3(s * -0.06f, 1f, -0.05f), 1.1f, 13f, Pale, 1f); }

            // The houses at its foot, and what hangs in the air around it
            for (int i = 0; i < 70; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(17f, 43f), x = Mathf.Sin(a) * r, z = Erisconos.Middle + Mathf.Cos(a) * r, tall = pen.Next(5f, 20f) * (1.25f - r / 54f);
                if (z > -36f && Mathf.Abs(x) < 25f || z > -12f) continue;
                if (new Vector2(x, z - hall).magnitude < 15f) continue;
                Stand(x, z);
                Lit(pen, new Vector3(0f, -0.4f, 0f), new Vector3(pen.Next(-0.08f, 0.08f), 1f, pen.Next(-0.08f, 0.08f)), pen.Next(0.9f, 2.1f), tall, Pen.Shade(Lilac, pen.Next(0.6f, 1f)), i % 3 == 0 ? 0.7f : 0f);
            }
            Stand(0f, hall);
            for (int i = 0; i < 26; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(13f, 32f);
                pen.Paint(Pen.Shade(Lilac, 1.1f)).Crystal(new Vector3(Mathf.Sin(a) * r, pen.Next(28f, 60f), Mathf.Cos(a) * r), new Vector3(pen.Next(-0.3f, 0.3f), 1f, pen.Next(-0.3f, 0.3f)).normalized, pen.Next(0.3f, 0.8f), pen.Next(1.6f, 4.5f));
            }
            // Ice that broke through the plain
            for (int i = 0; i < 80; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f), r = pen.Next(40f, 98f), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r;
                if (z > 0f && Mathf.Abs(x) < 24f || new Vector2(x, z - Erisconos.Middle).magnitude < Erisconos.Ring + 6f) continue;
                Stand(x, z);
                pen.Paint(Pen.Shade(Frost, pen.Next(0.6f, 1.15f))).Crystal(new Vector3(0f, -0.3f, 0f), new Vector3(pen.Next(-0.7f, 0.7f), 1f, pen.Next(-0.7f, 0.7f)).normalized, pen.Next(0.25f, 0.9f), pen.Next(0.8f, 3.4f));
            }
            Shown.Under(root, pen, "Citadel");
            return root;
        }

        /// <summary>What hangs over the Citadel, for somebody who stands in front of it.</summary>
        public static void Northern(Transform root) =>
            Aurora.Begin(root, (new Vector3(-190f, 70f, -150f), new Vector3(150f, 92f, -210f), 105f, Teal, 1.15f), (new Vector3(-150f, 96f, -220f), new Vector3(200f, 74f, -170f), 120f, Plum, 1.1f), (new Vector3(170f, 84f, 60f), new Vector3(-170f, 96f, 130f), 100f, Teal, 0.7f));

        // ------------------------------------------------------------ on Charon

        /// <summary>Metres around the hatch that nobody can walk through.</summary>
        public const float Hatch = 1.9f;

        /// <summary>The way down to the reactor that keeps two robots busy.</summary>
        public static Transform Reactor(Transform parent)
        {
            var root = new GameObject("Reactor").transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(271);
            Color steel = Items.Hex(0x5C6674), dark = Items.Hex(0x23282F), amber = new Color(1f, 0.70f, 0.30f);
            pen.Paint(dark).Tube(new Vector3(0f, -0.6f, 0f), new Vector3(0f, 0.34f, 0f), 1.95f, 1.75f, 8).Paint(steel).Ring(new Vector3(0f, 0.42f, 0f), 1.1f, 1.7f, 0.22f, 8);
            pen.Shine(Pen.Shade(Cold, 0.9f)).Tube(new Vector3(0f, 0.36f, 0f), new Vector3(0f, 0.41f, 0f), 1.08f, 1.08f, 20).Paint(steel).Box(0f, 0.46f, 0f, 2.2f, 0.07f, 0.13f).Box(0f, 0.46f, 0f, 0.13f, 0.07f, 2.2f);
            for (int i = 0; i < 4; i++)
            {
                float a = (i + 0.5f) * Mathf.PI * 0.5f;
                var foot = new Vector3(Mathf.Sin(a) * 1.55f, 0.3f, Mathf.Cos(a) * 1.55f);
                pen.Paint(steel).Tube(foot, foot + new Vector3(0f, 1.0f, 0f), 0.10f, 0.08f, 8).Shine(amber).Dome(foot + new Vector3(0f, 1.02f, 0f), new Vector3(0.09f, 0.10f, 0.09f), -0.2f, 1f, 8, 4);
            }
            pen.Paint(steel).Tube(new Vector3(1.75f, 0f, 0f), new Vector3(1.75f, 5.2f, 0f), 0.09f, 0.05f, 8).Box(1.75f, 3.9f, 0f, 0.05f, 0.05f, 1.3f).Shine(amber).Dome(new Vector3(1.75f, 5.25f, 0f), Vector3.one * 0.13f, -1f, 1f, 8, 5);
            pen.Paint(dark).Box(-1.95f, 0.55f, 0f, 0.42f, 1.1f, 0.8f, 0.9f).Shine(Pen.Shade(Cold, 0.7f)).Box(-2.17f, 0.8f, 0f, 0.02f, 0.3f, 0.5f);
            // The mountain that fell on somebody's drill
            pen.Paint(Items.Hex(0xA03A22)).Tube(new Vector3(-6.2f, 0.2f, -3.4f), new Vector3(-4.6f, 2.5f, -3.0f), 0.22f, 0.22f, 8).Paint(dark).Tube(new Vector3(-4.6f, 2.5f, -3.0f), new Vector3(-4.1f, 3.2f, -2.9f), 0.34f, 0.05f, 8);
            for (int i = 0; i < 9; i++) pen.Paint(Pen.Shade(Items.Hex(0x8C8478), pen.Next(0.7f, 1.1f))).Boulder(new Vector3(-6.6f + pen.Next(-1.7f, 1.7f), pen.Next(0f, 0.6f), -3.6f + pen.Next(-1.4f, 1.4f)), new Vector3(pen.Next(0.9f, 2.1f), pen.Next(0.8f, 1.7f), pen.Next(0.9f, 1.9f)), 0.3f);
            Shown.Under(root, pen, "Reactor");
            return root;
        }
    }
}
