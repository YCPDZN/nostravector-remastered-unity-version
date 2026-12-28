using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The hold under the needle of Ulmira, where the Catharsis keep what they are afraid of: the rifle that goes through their shell, and the true Darius Ancin.
    /// After the base of the browser game (csb, "Tallax IV"): crates to hide behind, one of them on its round, and nothing that hurts it until the rifle is
    /// taken. Here there are two yards, one behind the other, and a cell. For the game it is a floor like those of Cavern.cs. The gate is at -z.
    /// What happens in it is in SpaceHold.cs, and the creatures are in Brood.cs.
    /// </summary>
    public static class Gaol
    {
        public const int Floor = Commons.Floor + 1;
        public const string Name = "The hold", Place = "Under Ulmira, Ulmira I", City = "ulmira", System_ = "g28", World = "g28-1";

        /// <summary>Half its width, from the gate to the back wall, and how high it is.</summary>
        public const float Half = 18f, Near = 2f, Far = 62f, High = 8.6f;
        /// <summary>The wall between the two yards, with a way through on either side.</summary>
        const float Wall = 30.5f, Gap0 = 8.8f, Gap1 = 13.2f;
        /// <summary>The bars of his cell, and the door in them.</summary>
        const float Bars = -12.9f, CellNear = 49.6f, CellFar = 60.4f;
        public static readonly Vector3 Gate = new Vector3(0f, 0f, Near), In = new Vector3(0f, 0f, 4.6f), Stand = new Vector3(0f, 0f, 56f), His = new Vector3(-15.2f, 0f, 55f), Before = new Vector3(-11.6f, 0f, 55f);

        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        public static readonly Olympus.Storey Look = new Olympus.Storey
        {
            name = Name, warden = "The Catharsis", rock = C(0x1C1418), floor = C(0x241C22), vein = C(0xC42A2C), lamp = C(0xFF8A6A), dark = C(0x080507), growth = C(0x5A1016), gloss = 0.45f, light = 0.62f, lives = System.Array.Empty<string>()
        };
        public static readonly Vector3 Rest = new Vector3(0.74f, 0.56f, 0.66f);

        // ------------------------------------------------------------ what stands in there

        /// <summary>The middle on the floor, how wide and how deep, and how high.</summary>
        public struct Box
        {
            public float x, z, wide, deep, high;
            public Box(float x, float z, float wide, float deep, float high) { this.x = x; this.z = z; this.wide = wide; this.deep = deep; this.high = high; }
            public float X0 => x - wide * 0.5f; public float X1 => x + wide * 0.5f; public float Z0 => z - deep * 0.5f; public float Z1 => z + deep * 0.5f;
        }
        /// <summary>The crates, those of the browser game in the first yard, and as many in the second. Nobody sees over any of them.</summary>
        public static readonly Box[] Crates =
        {
            new Box(-10f, 11f, 3.4f, 1.6f, 1.7f), new Box(8.5f, 9.5f, 2.4f, 2.4f, 2.4f), new Box(-2.5f, 16f, 4.2f, 1.3f, 1.6f), new Box(6.5f, 18.5f, 1.6f, 3.6f, 2.6f), new Box(-9.2f, 21.5f, 2.2f, 2.2f, 2.6f), new Box(2.5f, 23.4f, 3.2f, 1.2f, 1.6f), new Box(-5.5f, 8.2f, 1.4f, 1.4f, 2.8f), new Box(12.2f, 22f, 1.4f, 1.4f, 2.8f),
            new Box(-4f, 37f, 3.6f, 1.6f, 1.7f), new Box(6f, 39.5f, 1.6f, 4f, 2.6f), new Box(-11f, 40.5f, 2.2f, 2.2f, 2.6f), new Box(12.6f, 46f, 2.4f, 2.4f, 2.4f), new Box(0.5f, 46f, 4.4f, 1.4f, 1.6f), new Box(-7.5f, 48f, 1.6f, 3.4f, 2.6f), new Box(7.5f, 52f, 3f, 1.4f, 1.7f), new Box(12.4f, 35.6f, 1.4f, 1.4f, 2.8f)
        };
        static readonly Box Plinth = new Box(Stand.x, Stand.z, 1.3f, 1.3f, 1.1f);
        /// <summary>Everything that is solid. The last is the door of the cell, which opens.</summary>
        static readonly Box[] Solid = Lays();
        static Box[] Lays()
        {
            var all = new List<Box>(Crates) { Plinth };
            void Along(float x0, float x1, float z) => all.Add(new Box((x0 + x1) * 0.5f, z, x1 - x0, 1.1f, High));
            Along(-Half - 1f, -Gap1, Wall); Along(-Gap0, Gap0, Wall); Along(Gap1, Half + 1f, Wall);
            foreach (float z in new[] { CellNear, CellFar }) all.Add(new Box((Bars - Half - 1f) * 0.5f, z, Bars + Half + 1f, 0.5f, High));
            all.Add(new Box(Bars, (CellNear + 53.6f) * 0.5f, 0.24f, 53.6f - CellNear, High));
            all.Add(new Box(Bars, (CellFar + 56.4f) * 0.5f, 0.24f, CellFar - 56.4f, High));
            all.Add(new Box(Bars, 55f, 0.24f, 2.8f, High));
            return all.ToArray();
        }

        /// <summary>The nearest place where somebody that wide has room.</summary>
        /// <param name="open">The door of the cell is.</param>
        public static Vector3 Inside(Vector3 p, float wide, bool open)
        {
            for (int turn = 0; turn < 2; turn++)
                for (int i = 0; i < Solid.Length - (open ? 1 : 0); i++)
                {
                    var b = Solid[i];
                    float x0 = b.X0 - wide, x1 = b.X1 + wide, z0 = b.Z0 - wide, z1 = b.Z1 + wide;
                    if (p.x <= x0 || p.x >= x1 || p.z <= z0 || p.z >= z1) continue;
                    // Out by the nearest side
                    float l = p.x - x0, r = x1 - p.x, n = p.z - z0, f = z1 - p.z, least = Mathf.Min(Mathf.Min(l, r), Mathf.Min(n, f));
                    if (least == l) p.x = x0; else if (least == r) p.x = x1; else if (least == n) p.z = z0; else p.z = z1;
                }
            return new Vector3(Mathf.Clamp(p.x, wide - Half, Half - wide), 0f, Mathf.Clamp(p.z, Near + wide, Far - wide));
        }

        /// <summary>How far one can see from one place towards another before something is in the way: 1 for all of it. One can see through bars.</summary>
        public static float Ray(Vector3 a, Vector3 b)
        {
            float best = 1f, dx = b.x - a.x, dz = b.z - a.z;
            for (int i = 0; i < Solid.Length; i++)
            {
                var s = Solid[i];
                if (s.wide < 0.3f || i == Crates.Length) continue;
                float t0 = 0f, t1 = best;
                if (!Cut(a.x, dx, s.X0, s.X1, ref t0, ref t1) || !Cut(a.z, dz, s.Z0, s.Z1, ref t0, ref t1)) continue;
                best = Mathf.Min(best, t0);
            }
            return best;
        }
        static bool Cut(float p, float d, float lo, float hi, ref float t0, ref float t1)
        {
            if (Mathf.Abs(d) < 1e-6f) return p >= lo && p <= hi;
            float a = (lo - p) / d, b = (hi - p) / d;
            if (a > b) (a, b) = (b, a);
            t0 = Mathf.Max(t0, a); t1 = Mathf.Min(t1, b);
            return t0 <= t1;
        }
        public static bool Sees(Vector3 a, Vector3 b) => Ray(a, b) >= 0.999f;

        /// <summary>Whether something is there that a camera cannot be in.</summary>
        public static bool Full(Vector3 p)
        {
            if (Mathf.Abs(p.x) > Half - 0.25f || p.z < Near + 0.1f || p.z > Far - 0.25f || p.y > High - 0.3f) return true;
            foreach (var b in Solid) if (b.wide > 0.3f && p.y < b.high + 0.15f && p.x > b.X0 - 0.15f && p.x < b.X1 + 0.15f && p.z > b.Z0 - 0.15f && p.z < b.Z1 + 0.15f) return true;
            return false;
        }

        // ------------------------------------------------------------ the way there

        const int Wide = 36, Deep = 60;
        static readonly Dictionary<int, short[]> ways = new Dictionary<int, short[]>();
        static bool[] free;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { ways.Clear(); free = null; }
        static int Cell(Vector3 p) => Mathf.Clamp((int)(p.x + Half), 0, Wide - 1) + Mathf.Clamp((int)(p.z - Near), 0, Deep - 1) * Wide;
        static Vector3 Middle(int c) => new Vector3(c % Wide - Half + 0.5f, 0f, c / Wide + Near + 0.5f);

        /// <summary>Where to walk next to get there, round whatever stands between.</summary>
        public static Vector3 Toward(Vector3 from, Vector3 to)
        {
            if (Straight(from, to)) return to;
            int goal = Nearest(Cell(to)), at = Nearest(Cell(from));
            if (!ways.TryGetValue(goal, out var next))
            {
                if (ways.Count > 80) ways.Clear();
                ways[goal] = next = Spread(goal);
            }
            // As far along the way as one can see
            var best = Middle(at);
            for (int i = 0; i < 14 && at != goal; i++)
            {
                int on = next[at];
                if (on < 0) break;
                var p = Middle(on);
                if (i > 0 && !Straight(from, p)) break;
                best = p; at = on;
            }
            return best;
        }
        static bool Straight(Vector3 a, Vector3 b)
        {
            var way = b - a; way.y = 0f;
            if (way.sqrMagnitude < 0.01f) return true;
            var side = Vector3.Cross(Vector3.up, way.normalized) * 0.55f;
            foreach (float s in new[] { -1f, 1f }) if (!Sees(a + side * s, b + side * s)) return false;
            // Bars and the stand do not hide anybody, but nobody walks through them
            int n = Mathf.CeilToInt(way.magnitude / 0.6f);
            for (int i = 1; i <= n; i++) { var p = a + way * (i / (float)n); if ((Inside(p, 0.4f, true) - new Vector3(p.x, 0f, p.z)).sqrMagnitude > 0.02f && i < n) return false; }
            return true;
        }
        static bool Free(int c)
        {
            if (free == null)
            {
                free = new bool[Wide * Deep];
                for (int i = 0; i < free.Length; i++) { var m = Middle(i); free[i] = (Inside(m, 0.5f, true) - m).sqrMagnitude < 0.03f; }
            }
            return free[c];
        }
        static int Nearest(int c)
        {
            if (Free(c)) return c;
            int best = c, x = c % Wide, z = c / Wide;
            float least = float.MaxValue;
            for (int i = -3; i <= 3; i++)
                for (int k = -3; k <= 3; k++)
                {
                    int a = x + i, b = z + k;
                    if (a < 0 || b < 0 || a >= Wide || b >= Deep || !Free(a + b * Wide) || i * i + k * k >= least) continue;
                    least = i * i + k * k; best = a + b * Wide;
                }
            return best;
        }
        static short[] Spread(int goal)
        {
            var next = new short[Wide * Deep];
            for (int i = 0; i < next.Length; i++) next[i] = -1;
            var queue = new Queue<int>();
            next[goal] = (short)goal;
            queue.Enqueue(goal);
            while (queue.Count > 0)
            {
                int c = queue.Dequeue(), x = c % Wide, z = c / Wide;
                for (int d = 0; d < 8; d++)
                {
                    int i = d < 4 ? (d == 0 ? 1 : d == 1 ? -1 : 0) : d % 2 == 0 ? 1 : -1, k = d < 4 ? (d == 2 ? 1 : d == 3 ? -1 : 0) : d < 6 ? 1 : -1, a = x + i, b = z + k;
                    if (a < 0 || b < 0 || a >= Wide || b >= Deep) continue;
                    int to = a + b * Wide;
                    if (next[to] >= 0 || !Free(to) || d >= 4 && (!Free(x + b * Wide) || !Free(a + z * Wide))) continue;
                    next[to] = (short)c;
                    queue.Enqueue(to);
                }
            }
            return next;
        }

        /// <summary>The rounds of the two of them. Where it says 1 they stop and look across the yard.</summary>
        public static readonly Vector3[][] Rounds =
        {
            new[] { new Vector3(-15.4f, 0f, 5f), new Vector3(0f, 1f, 5f), new Vector3(15.4f, 0f, 5f), new Vector3(15.4f, 1f, 16f), new Vector3(15.4f, 0f, 27.4f), new Vector3(0f, 1f, 27.4f), new Vector3(-15.4f, 0f, 27.4f), new Vector3(-15.4f, 1f, 16f) },
            new[] { new Vector3(15.6f, 0f, 34f), new Vector3(15.8f, 1f, 44f), new Vector3(15.4f, 0f, 58.6f), new Vector3(4.2f, 1f, 57.6f), new Vector3(-4.4f, 0f, 53f), new Vector3(-11f, 1f, 45f), new Vector3(-15.4f, 0f, 34f), new Vector3(0f, 1f, 33.8f) }
        };

        // ------------------------------------------------------------ what it looks like

        public static void Draw(Pen pen)
        {
            Color wall = C(0x5A4650), dark = C(0x2A2026), shell = C(0x7A2028), rib = C(0x43333C), floor = C(0x54444E), crate = C(0x5E4E60), lid = C(0x8A2A30), red = C(0xD8302C);
            pen.At(Vector3.zero);
            float mid = (Near + Far) * 0.5f, deep = Far - Near;
            pen.Paint(floor).Box(0f, -0.15f, mid, Half * 2f + 2f, 0.3f, deep + 6f);
            // Slabs, and what runs between them
            for (int i = 0; i < 9; i++) for (int k = 0; k < 15; k++) if ((i * 7 + k * 5) % 3 > 0) pen.Paint(Pen.Shade(floor, 0.82f + 0.10f * ((i + k) % 4))).Box(-16f + i * 4f, 0.004f, 4f + k * 4f, 3.9f, 0.012f, 3.9f);
            foreach (float x in new[] { -6f, 6f }) pen.Shine(Pen.Shade(red, 0.42f)).Box(x, 0.012f, mid, 0.06f, 0.008f, deep - 1f);
            // The roof with ribs, like the inside of something
            pen.Paint(dark).Box(0f, High + 0.2f, mid, Half * 2f + 2f, 0.4f, deep + 2f);
            foreach (float s in new[] { -1f, 1f }) pen.Paint(wall).Box(s * (Half + 0.4f), High * 0.5f, mid, 0.8f, High, deep + 2f);
            pen.Paint(wall).Box(0f, High * 0.5f, Far + 0.4f, Half * 2f + 2f, High, 0.8f);
            foreach (float s in new[] { -1f, 1f }) pen.Paint(wall).Box(s * (Half * 0.5f + 1.3f), High * 0.5f, Near - 0.4f, Half - 1.6f, High, 0.8f);
            pen.Paint(wall).Box(0f, (High + 4.4f) * 0.5f, Near - 0.4f, 6f, High - 4.4f, 0.8f).Paint(dark).Box(0f, 2.2f, Near - 3.2f, 5.4f, 4.6f, 0.4f);
            for (int i = 0; i <= 10; i++)
            {
                float z = Near + 1f + i * (deep - 2f) / 10f;
                foreach (float s in new[] { -1f, 1f })
                {
                    pen.Paint(i % 2 == 0 ? shell : rib);
                    Vector3 a = new Vector3(s * (Half - 0.05f), 0f, z), b = new Vector3(s * (Half - 0.7f), 4.6f, z), c = new Vector3(s * (Half - 4.4f), High - 1.2f, z), d = new Vector3(0f, High - 0.25f, z);
                    pen.Tube(a, b, 0.42f, 0.34f, 7).Tube(b, c, 0.34f, 0.27f, 7).Tube(c, d, 0.27f, 0.18f, 7);
                    if (i % 2 == 0) pen.Shine(red).Dome(new Vector3(s * (Half - 0.95f), 3.2f, z), new Vector3(0.10f, 0.34f, 0.12f), -1f, 1f, 8, 6);
                }
            }
            // The wall between the yards
            foreach (var b in Solid)
            {
                if (b.high < High || b.wide < 0.3f || b.deep < 0.6f) continue;
                pen.Paint(wall).Box(b.x, High * 0.5f, b.z, b.wide, High, b.deep).Paint(shell).Box(b.x, 0.35f, b.z, b.wide + 0.1f, 0.7f, b.deep + 0.24f);
            }
            foreach (float s in new[] { -1f, 1f }) foreach (float x in new[] { Gap0, Gap1 }) pen.Paint(shell).Crystal(new Vector3(s * x, 0f, Wall - 0.75f), new Vector3(0f, 1f, 0.02f), 0.36f, 6.6f).Crystal(new Vector3(s * x, 0f, Wall + 0.75f), new Vector3(0f, 1f, -0.02f), 0.36f, 6.6f);
            // The crates
            int n = 0;
            foreach (var b in Crates)
            {
                n++;
                pen.Paint(Pen.Shade(crate, 0.85f + 0.12f * (n % 3))).Box(b.x, b.high * 0.5f, b.z, b.wide, b.high, b.deep);
                pen.Paint(lid).Box(b.x, b.high - 0.05f, b.z, b.wide + 0.09f, 0.11f, b.deep + 0.09f).Box(b.x, 0.07f, b.z, b.wide + 0.09f, 0.14f, b.deep + 0.09f);
                foreach (float s in new[] { -1f, 1f }) foreach (float q in new[] { -1f, 1f }) pen.Paint(rib).Box(b.x + s * b.wide * 0.5f, b.high * 0.5f, b.z + q * b.deep * 0.5f, 0.13f, b.high, 0.13f);
                if (n % 2 == 0) pen.Shine(Pen.Shade(red, 0.6f)).Box(b.x, b.high * 0.55f, b.z - b.deep * 0.5f - 0.012f, Mathf.Min(0.9f, b.wide * 0.5f), 0.05f, 0.02f);
            }
            // The stand of the rifle: claws that hold up nothing else
            pen.Paint(rib).Tube(new Vector3(Stand.x, 0f, Stand.z), new Vector3(Stand.x, 0.95f, Stand.z), 0.62f, 0.40f, 9);
            for (int i = 0; i < 5; i++) { float a = i / 5f * 6.2832f; pen.Paint(shell).Crystal(new Vector3(Stand.x + Mathf.Cos(a) * 0.62f, 0f, Stand.z + Mathf.Sin(a) * 0.62f), new Vector3(-Mathf.Cos(a) * 0.22f, 1f, -Mathf.Sin(a) * 0.22f), 0.13f, 1.25f); }
            pen.Shine(red).Tube(new Vector3(Stand.x, 0.95f, Stand.z), new Vector3(Stand.x, 0.97f, Stand.z), 0.30f, 0.30f, 14);
            // The bars, except for the door, and the little that there is behind them
            Grate(pen, CellNear + 0.25f, 53.6f); Grate(pen, 56.4f, CellFar - 0.25f);
            pen.Paint(rib).Box(Bars, 3.05f, 55f, 0.22f, 0.24f, CellFar - CellNear);
            pen.Paint(C(0x3A3034)).Box(-16.9f, 0.42f, 58.4f, 1.5f, 0.14f, 2.8f).Paint(C(0x5C5450)).Box(-16.9f, 0.54f, 58.4f, 1.4f, 0.10f, 2.6f).Paint(C(0x2A2226)).Box(-16.9f, 0.20f, 57.2f, 1.3f, 0.40f, 0.12f).Box(-16.9f, 0.20f, 59.6f, 1.3f, 0.40f, 0.12f);
            // A line on the wall for every day
            pen.Paint(C(0x8A7E78));
            for (int i = 0; i < 90; i++) pen.Box(-Half + 0.02f, 2.15f - 0.30f * (i / 30), 51.2f + (i % 30) * 0.13f + (i % 30) / 5 * 0.10f, 0.02f, 0.20f, 0.022f);
        }
        static void Grate(Pen pen, float z0, float z1)
        {
            pen.Paint(C(0x4E1A1E));
            for (float z = z0; z <= z1; z += 0.34f) pen.Tube(new Vector3(Bars, 0f, z), new Vector3(Bars, 3.0f, z), 0.045f, 0.045f, 6);
        }
        /// <summary>The door in them, about its own middle.</summary>
        public static void Door(Pen pen)
        {
            pen.Paint(C(0x4E1A1E));
            for (float z = -1.36f; z <= 1.37f; z += 0.34f) pen.Tube(new Vector3(0f, 0f, z), new Vector3(0f, 3.0f, z), 0.045f, 0.045f, 6);
            pen.Paint(C(0x6A1A20)).Box(0f, 1.25f, 1.05f, 0.30f, 0.52f, 0.46f, 0.8f).Shine(C(0xD8302C)).Box(0.16f, 1.25f, 1.05f, 0.02f, 0.16f, 0.12f);
        }
        public static readonly Vector3 DoorAt = new Vector3(Bars, 0f, 55f);

        /// <summary>What closes behind them: teeth from above, about the middle of the gate on the floor.</summary>
        public static void Shutter(Pen pen)
        {
            pen.Paint(C(0x2A1518)).Box(0f, 2.9f, 0f, 5.6f, 3.4f, 0.5f);
            for (int i = 0; i < 9; i++) pen.Paint(i % 2 == 0 ? C(0x5A161C) : C(0x3A1014)).Crystal(new Vector3(-2.4f + i * 0.6f, 1.6f, 0f), Vector3.down, 0.30f, 1.6f);
        }
        /// <summary>What stands before the needle in the city: an arch of the same shell, with the dark in it. It opens to +z.</summary>
        public static void Mouth(Pen pen)
        {
            Color shell = C(0x431217), rib = C(0x1C1418), red = C(0xD8302C);
            pen.Paint(C(0x030203)).Box(0f, 2.1f, -0.55f, 3.6f, 4.3f, 0.3f).Paint(rib).Box(0f, 0.06f, 1.4f, 5.4f, 0.14f, 4.6f);
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 a = new Vector3(s * 2.3f, 0f, 0f), b = new Vector3(s * 2.5f, 3.2f, 0f), c = new Vector3(s * 1.4f, 4.9f, 0f), d = new Vector3(0f, 5.5f, 0f);
                pen.Paint(shell).Tube(a, b, 0.52f, 0.44f, 8).Tube(b, c, 0.44f, 0.36f, 8).Tube(c, d, 0.36f, 0.26f, 8);
                for (int i = 0; i < 4; i++) pen.Paint(rib).Crystal(new Vector3(s * (2.7f + 0.1f * i), 0.4f + 1.1f * i, -0.1f), new Vector3(s * 0.8f, 0.6f, 0.1f), 0.17f, 1.3f);
                pen.Shine(red).Dome(new Vector3(s * 2.18f, 2.3f, 0.42f), new Vector3(0.10f, 0.36f, 0.10f), -1f, 1f, 8, 6).Box(s * 1.75f, 0.14f, 1.9f, 0.05f, 0.02f, 3.4f);
            }
            pen.Paint(shell).Crystal(new Vector3(0f, 5.3f, 0f), Vector3.up, 0.34f, 2.2f);
        }

        // ------------------------------------------------------------ what is said

        /// <summary>The Catharsis, in the moment in which the rifle is lifted: in their own tongue, with ours under it. Words and recordings of the browser game.</summary>
        public static readonly (string theirs, string ours)[] Says =
        {
            ("Vekh tal\u2019khar. Naal orun vesh.", "You lift the shell-breaker. We are watching."), ("Saal va neth. Naal esh\u2019kar.", "Your flesh is loud. Our silence is patient."),
            ("Vekhra keth ran\u2019esh. Naal vorr keth.", "You opened a door. We opened another."), ("Vekhra tha. Vekhra neth\u2019aar. Naal ul vesha.", "Your ship. Your companions. We know their scent."),
            ("Orun saal, vekh. Esh\u2019thar naal.", "Keep watching the silence, wanderer. It belongs to us."), ("Khar vel keth. Neth vel shaar.", "Shells may break. Flesh always yields."),
            ("Vekhra tha saal\u2019esh. Keth va\u2019orr.", "Your ship has fallen quiet. Its doors are open."), ("Naal urr varak. Naal urr neth.", "We are inside the walls. We are among the living."),
            ("Vekh ra\u2019tha. Naal sha\u2019rek.", "Run back to your ship. We shall hear you coming."), ("Tha naal\u2019esh. Neth naal\u2019esh. Catharsis.", "The ship is ours. The flesh is ours. Catharsis.")
        };
        /// <summary>And when the ship is the wanderer's again, in our tongue, because they chose to. Words and recordings of the browser game.</summary>
        public static readonly string[] Wins =
        {
            "You are celebrating already. We can hear it in your breathing, in the sudden confidence of the creatures standing beside you. A few bodies fall across a metal floor, and you mistake survival for victory.",
            "You understand us now because we have chosen to use your language. There will be no refuge in mistranslation. Every word that follows is meant for you, Wanderer, and we intend for you to remember it.",
            "Those bodies were an advance brood. They entered your corridors to learn how you move, where you retreat, and which of your companions will step into danger for you. You fought for your lives. We watched and learned.",
            "You saw claws and carapaces and decided that you understood our limits. You have seen neither our oldest forms nor the things that carry them between the stars. The dark outside your windows holds more than you have the courage to imagine.",
            "Keep your companions close. Give them medals. Tell them how bravely they defended this little ship. We know which hands shook, which weapons faltered, and which voice you listened for when the fighting came too close.",
            "Hawthorne believed the galaxy could be made to kneel beneath a flag. Your allies believe another fleet and another treaty will keep the darkness at a distance. Such small ambitions. You argue over the ownership of worlds we can leave silent.",
            "And that rifle you treasure? Yes, it can break a shell. You have proved it. Now ask yourself how long its ammunition, its barrel, and the hands holding it would endure if the corridors never stopped filling.",
            "Do you think we are speaking because we need your surrender? We want you awake. We want you to travel, to gather your armies, to build every defense you believe will save you. We want to see what you become when hope is made to work for its survival.",
            "Enjoy the quiet you have bought. Walk your decks. Count the people who survived. When the next shadow crosses your hull, you will remember this battle, and you will understand how mercifully small it was.",
            "Listen carefully, Wanderer. What you just fought IS A FRACTION OF OUR TRUE POWER! You have survived our first intrusion. You have not stopped the Catharsis. When we return in force, let us see whether you can still call this a victory."
        };

        /// <summary>The true Darius Ancin. Text until there is a recording: Resources/Catharsis/Ancin_1 and so on. New words, on the user's plot.</summary>
        static Crypt.Line R(int n, string text) => new Crypt.Line { text = text, at = "Catharsis/Ancin_" + n };
        public static readonly Crypt.Line[] Finds =
        {
            R(1, "Wanderer? No. No, you are dead. I heard them celebrate it."),
            R(2, "They took me the night after we won. One of them put on my face, right in front of me, and asked me how I would like to be remembered."),
            R(3, "Two years. What has it done out there, with my name? \u2026No. Do not tell me. Not in here."),
            R(4, "This lock is grown from their shell, and nothing cuts it. But that rifle on the stand does. It was made to go through them. It is the one thing in this place that they are afraid of."),
            R(5, "Take it, and every one of them will know. So be quick, wanderer. And be a better shot than I ever was.")
        };
        public static readonly Crypt.Line
            Waits = R(6, "The rifle. On the stand. I am not going anywhere."),
            Freed = R(7, "You came back for me. After everything that wore my face did to you, you came back."),
            Home = R(8, "Then let us go home. I have a great deal to say sorry for, and I did none of it.");
        /// <summary>Aboard, when it is over.</summary>
        public static readonly Crypt.Line[] Pledges =
        {
            R(9, "The Federation will never trust this face again, and it should not. So I will lead it, and it will answer to you."),
            R(10, "When you go to war, the Human Federation of Sol goes with you. You have my word. Mine, this time.")
        };
        public static readonly Crypt.Line Silas = new Crypt.Line { text = "And Nox Imperia with it. I have knelt to worse, wanderer. Call, and we come.", at = "Catharsis/Silas_1" };
    }
}
