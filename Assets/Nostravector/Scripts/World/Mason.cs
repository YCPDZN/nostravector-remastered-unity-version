using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Builds a place: what it draws with the pen it also makes solid, and it keeps note of streets, squares and corners where people
    /// stand about. x is east, z is north, y counts from the level of the place. It runs beside the game, so it must not touch the scene.
    /// </summary>
    public class Mason
    {
        public readonly Pen pen = new Pen();
        public readonly Solids solids = new Solids();
        /// <summary>Where people spend their time, and how far they stray from it.</summary>
        public readonly List<(Vector2 at, float roam)> haunts = new List<(Vector2, float)>();
        /// <summary>Round trips for the traffic in the air, with the height above the street.</summary>
        public readonly List<(Vector3[] way, float pace)> loops = new List<(Vector3[], float)>();
        /// <summary>Street lamps and fires, for the few real lights near the player.</summary>
        public readonly List<(Vector3 at, Color colour)> lamps = new List<(Vector3, Color)>();
        /// <summary>Things that turn: ferris wheels and beacons.</summary>
        public readonly List<(Vector3 middle, float turn, float pace, Pen pen)> wheels = new List<(Vector3, float, float, Pen)>();

        readonly List<(float x, float z, float cos, float sin, float wide, float deep)> kept = new List<(float, float, float, float, float, float)>();
        readonly Func<float, float, float> ground;
        /// <summary>Phones get plainer walls.</summary>
        public readonly bool plain;
        readonly System.Random luck;
        float ox, oy, oz, turn, cos = 1f, sin;

        /// <summary>Lit windows. They only shine at night, which is why no lamp may have the same colours.</summary>
        public static readonly Color32 WarmWindow = new Color32(255, 196, 118, 255), CoolWindow = new Color32(170, 214, 255, 255);

        /// <param name="ground">The height of the land against the level of the place. Null where the ground is level.</param>
        public Mason(int seed, bool plain, Func<float, float, float> ground = null)
        {
            luck = new System.Random(seed);
            this.plain = plain;
            this.ground = ground;
            pen.Seed(seed + 3);
        }

        /// <summary>Reads the ground from heights that were measured on a square grid around the middle.</summary>
        public static Func<float, float, float> Land(float[] heights, int side, float step) => (x, z) =>
        {
            float u = Mathf.Clamp(x / step + (side - 1) * 0.5f, 0f, side - 1.001f), v = Mathf.Clamp(z / step + (side - 1) * 0.5f, 0f, side - 1.001f);
            int i = (int)u, j = (int)v, k = j * side + i;
            return Mathf.Lerp(Mathf.Lerp(heights[k], heights[k + 1], u - i), Mathf.Lerp(heights[k + side], heights[k + side + 1], u - i), v - j);
        };

        // ------------------------------------------------------------ one of the sights

        /// <summary>How many heights along one side of the grid that is measured before a place is built.</summary>
        public const int Side = 121;
        static bool Even(Sight s) => !s.wild && s.kind != SightKind.Camp;
        /// <summary>Metres between them.</summary>
        public static float Step(Sight s) => Even(s) ? 6f : 4f;

        /// <summary>Builds a place on the land that was measured around it. Can take a quarter of a second.</summary>
        public static Mason For(Sight s, bool plain, float[] heights)
        {
            var land = Land(heights, Side, Step(s));
            var m = new Mason(Array.IndexOf(Sights.All, s) * 31 + 7, plain, Even(s) ? null : land) { land = land };
            s.build(m);
            m.haunts.RemoveAll(h => !m.Roomy(h.at, h.roam));
            for (int i = 0; i < m.loops.Count; i++) m.loops[i] = (m.Clear(m.loops[i].way), m.loops[i].pace);
            return m;
        }

        /// <summary>Whether people can stand at a haunt and in most of what lies round it.</summary>
        bool Roomy(Vector2 at, float roam)
        {
            bool Stands(float x, float z) => !solids.Holds(new Vector3(x, Ground(x, z) + 0.7f, z), 0.4f);
            int free = 0;
            for (int i = 0; i < 12; i++) if (Stands(at.x + Mathf.Cos(i * 2.4f) * roam * Mathf.Sqrt(i / 11f), at.y + Mathf.Sin(i * 2.4f) * roam * Mathf.Sqrt(i / 11f))) free++;
            return Stands(at.x, at.y) && free >= 5;
        }

        /// <summary>Moves a round trip a little aside or higher until no tower stands in its way.</summary>
        Vector3[] Clear(Vector3[] way)
        {
            float round = SightShow.Round(way);
            foreach (float up in new[] { 0f, 5f, 10f, 16f, 24f, 34f, 46f, 60f, 80f, 110f, 150f })
                foreach (var (x, z) in new[] { (0f, 0f), (7f, 0f), (-7f, 0f), (0f, 7f), (0f, -7f), (14f, 0f), (-14f, 0f), (0f, 14f), (0f, -14f) })
                {
                    var moved = Array.ConvertAll(way, p => p + new Vector3(x, up, z));
                    bool clear = true;
                    for (float t = 0f; t < round && clear; t += 2f) clear = !solids.Holds(SightShow.Along(moved, t), 2.8f);
                    if (clear) return moved;
                }
            return way;
        }

        Func<float, float, float> land;
        /// <summary>How far the land outside a town rises above its streets.</summary>
        public float Rise(float x, float z) => land != null ? land(x, z) - Ground(x, z) : 0f;

        /// <summary>Once it hangs in the scene, the shapes themselves are no longer needed.</summary>
        public void Forget() { pen.Clear(); wheels.Clear(); }

        public float Luck() => (float)luck.NextDouble();
        public float Luck(float from, float to) => from + (to - from) * Luck();
        public T Pick<T>(params T[] some) => some[luck.Next(some.Length)];
        public static Color Hex(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);

        /// <summary>Level ground still follows the ball.</summary>
        public float Ground(float x, float z) => ground != null ? ground(x, z) : -(x * x + z * z) / (2f * (float)Terra.Radius);

        // ------------------------------------------------------------ where

        /// <summary>From here on everything counts from this spot, turned by so many degrees.</summary>
        public Mason Go(float x, float z, float degrees = 0f, float up = 0f)
        {
            ox = x; oz = z; turn = degrees; oy = Ground(x, z) + up;
            float a = degrees * Mathf.Deg2Rad;
            cos = Mathf.Cos(a); sin = Mathf.Sin(a);
            pen.At(new Vector3(ox, oy, oz), degrees);
            return this;
        }

        public Vector2 Spot(float x, float z) => new Vector2(ox + x * cos + z * sin, oz - x * sin + z * cos);
        public Mason Paint(Color c) { pen.Paint(c); return this; }
        public Mason Shine(Color c) { pen.Shine(c); return this; }

        /// <summary>Nothing else is built within this rectangle.</summary>
        public Mason Keep(float wide, float deep, float x = 0f, float z = 0f)
        {
            var p = Spot(x, z);
            kept.Add((p.x, p.y, cos, sin, wide * 0.5f, deep * 0.5f));
            return this;
        }

        public bool Free(Vector2 p, float room)
        {
            foreach (var k in kept)
            {
                float dx = p.x - k.x, dz = p.y - k.z;
                if (Mathf.Abs(dx * k.cos - dz * k.sin) < k.wide + room && Mathf.Abs(dx * k.sin + dz * k.cos) < k.deep + room) return false;
            }
            return true;
        }

        public void Haunt(float x, float z, float roam) => haunts.Add((Spot(x, z), roam));

        // ------------------------------------------------------------ solid shapes

        void Solid(float x, float y0, float y1, float z, float wide, float deep, bool round = false, bool ramp = false, float more = 0f)
        {
            var p = Spot(x, z);
            float a = (turn + more) * Mathf.Deg2Rad;
            solids.Add(new Solid { x = p.x, z = p.y, cos = Mathf.Cos(a), sin = Mathf.Sin(a), wide = wide * 0.5f, deep = deep * 0.5f, low = oy + y0, high = oy + y1, round = round, ramp = ramp });
        }

        /// <summary>A solid box. y is its foot.</summary>
        public Mason Box(float x, float y, float z, float w, float h, float d, float taper = 1f)
        {
            pen.Box(x, y + h * 0.5f, z, w, h, d, taper);
            Solid(x, y, y + h, z, w * Mathf.Lerp(1f, taper, 0.35f), d * Mathf.Lerp(1f, taper, 0.35f));
            return this;
        }

        /// <summary>A box that is only there to be looked at.</summary>
        public Mason Trim(float x, float y, float z, float w, float h, float d, float taper = 1f) { pen.Box(x, y + h * 0.5f, z, w, h, d, taper); return this; }

        public Mason Column(float x, float y, float z, float r, float h, float top = -1f, int sides = 10, bool solid = true)
        {
            pen.Tube(new Vector3(x, y, z), new Vector3(x, y + h, z), r, top < 0f ? r : top, sides);
            if (solid) Solid(x, y, y + h, z, r * 2f, r * 2f, true);
            return this;
        }

        /// <summary>Only the solid part, for shapes that are drawn by hand.</summary>
        public Mason Block(float x, float y, float z, float w, float h, float d) { Solid(x, y, y + h, z, w, d); return this; }
        public Mason Drum(float x, float y, float z, float r, float h) { Solid(x, y, y + h, z, r * 2f, r * 2f, true); return this; }

        /// <summary>Steps that rise towards the given side: 0 to +z, 90 to +x. Walked on as a slope.</summary>
        public Mason Steps(float x, float y, float z, float w, float h, float d, float way, int count)
        {
            var keep = pen.Frame;
            pen.Within(new Vector3(x, y, z), way);
            for (int i = 0; i < count; i++) pen.Box(0f, h * (i + 1) / count * 0.5f, -d * 0.5f + d * (i + 0.5f) / count, w, h * (i + 1) / count, d / count);
            pen.Frame = keep;
            Solid(x, y, y + h, z, w, d, false, true, way);
            return this;
        }

        /// <summary>A wall, path or causeway from one point to the other that can be walked along the top. Counts from the middle of the place.</summary>
        public Mason Way(Vector3 a, Vector3 b, float wide, float deep)
        {
            Go(0f, 0f);
            float dx = b.x - a.x, dz = b.z - a.z, length = Mathf.Sqrt(dx * dx + dz * dz);
            Vector3 side = new Vector3(dz, 0f, -dx) / length * (wide * 0.5f), down = Vector3.up * -deep;
            Vector3 al = a - side, ar = a + side, bl = b - side, br = b + side;
            pen.Quad(al, bl, br, ar);
            pen.Quad(al + down, bl + down, bl, al); pen.Quad(br + down, ar + down, ar, br);
            pen.Quad(ar + down, al + down, al, ar); pen.Quad(bl + down, br + down, br, bl);
            bool rises = b.y >= a.y;
            var m = (a + b) * 0.5f;
            Solid(m.x, Mathf.Min(a.y, b.y), Mathf.Max(a.y, b.y), m.z, wide, length + 0.1f, false, true, Mathf.Atan2(dx, dz) * Mathf.Rad2Deg + (rises ? 0f : 180f));
            return this;
        }

        /// <summary>A roof of four sides. With a ridge of the full width it is a gable.</summary>
        public Mason Roof(float x, float y, float z, float w, float d, float h, float ridge = 0.5f)
        {
            float a = w * 0.5f, b = d * 0.5f, r = a * ridge;
            Vector3 P(float px, float py, float pz) => new Vector3(x + px, y + py, z + pz);
            Vector3 n0 = P(-a, 0, -b), n1 = P(a, 0, -b), f1 = P(a, 0, b), f0 = P(-a, 0, b), l = P(-r, h, 0), k = P(r, h, 0);
            pen.Quad(n0, l, k, n1);
            pen.Quad(f1, k, l, f0);
            pen.Triangle(f0, l, n0);
            pen.Triangle(n1, k, f1);
            Solid(x, y, y + h * 0.55f, z, w * 0.8f, d * 0.5f);
            return this;
        }

        /// <summary>Two walls and a round arch over them, seen from -z.</summary>
        public Mason Arch(float x, float y, float z, float w, float h, float d, float gate, float rise, bool solid = true)
        {
            float side = (w - gate) * 0.5f, r = gate * 0.5f, spring = Mathf.Max(rise - r, 0f), n = z - d * 0.5f, f = z + d * 0.5f;
            void Leg(float at)
            {
                pen.Box(at, y + h * 0.5f, z, side, h, d);
                if (solid) Solid(at, y, y + h, z, side, d);
            }
            Leg(x - (gate + side) * 0.5f); Leg(x + (gate + side) * 0.5f);
            const int Parts = 8;
            for (int i = 0; i < Parts; i++)
            {
                float a0 = Mathf.PI * (1f - i / (float)Parts), a1 = Mathf.PI * (1f - (i + 1) / (float)Parts);
                Vector3 A(float a, float zz) => new Vector3(x + Mathf.Cos(a) * r, y + spring + Mathf.Sin(a) * Mathf.Min(r, rise), zz);
                Vector3 T(float a, float zz) => new Vector3(x + Mathf.Cos(a) * r, y + h, zz);
                pen.Quad(A(a0, n), T(a0, n), T(a1, n), A(a1, n));
                pen.Quad(A(a1, f), T(a1, f), T(a0, f), A(a0, f));
                pen.Quad(A(a0, f), A(a0, n), A(a1, n), A(a1, f));
            }
            pen.Quad(new Vector3(x - r, y + h, n), new Vector3(x - r, y + h, f), new Vector3(x + r, y + h, f), new Vector3(x + r, y + h, n));
            if (solid) Solid(x, y + rise * 0.96f, y + h, z, gate, d);
            return this;
        }

        /// <summary>A bar between two points that nobody can bump into.</summary>
        public Mason Bar(Vector3 a, Vector3 b, float r, int sides = 5) { pen.Tube(a, b, r, r, sides, false); return this; }

        // ------------------------------------------------------------ lying on the ground

        /// <summary>A flat sheet on the ground, cut small enough to follow it. Counts from the present spot.</summary>
        public Mason Sheet(float x, float z, float w, float d, float up)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt(w / 36f)), m = Mathf.Max(1, Mathf.CeilToInt(d / 36f));
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    float x0 = x - w * 0.5f + w * i / n, x1 = x - w * 0.5f + w * (i + 1) / n, z0 = z - d * 0.5f + d * j / m, z1 = z - d * 0.5f + d * (j + 1) / m;
                    Vector3 P(float px, float pz) { var s = Spot(px, pz); return new Vector3(px, Ground(s.x, s.y) - oy + up, pz); }
                    pen.Quad(P(x0, z0), P(x0, z1), P(x1, z1), P(x1, z0));
                }
            return this;
        }

        /// <summary>A round one.</summary>
        public Mason Disc(float x, float z, float r, float up, int sides = 28, float inner = 0f)
        {
            Vector3 P(float a, float rr) { float px = x + Mathf.Cos(a) * rr, pz = z + Mathf.Sin(a) * rr; var s = Spot(px, pz); return new Vector3(px, Ground(s.x, s.y) - oy + up, pz); }
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides, b = (i + 1) * Mathf.PI * 2f / sides;
                if (inner <= 0f) pen.Triangle(P(0f, 0f), P(b, r), P(a, r)); else pen.Quad(P(a, inner), P(b, inner), P(b, r), P(a, r));
            }
            return this;
        }

        /// <summary>The floor of a town: slabs everywhere on level ground, except where the river runs.</summary>
        public Mason Pave(float reach, Color colour, Func<Vector2, bool> wet)
        {
            const float Slab = 9f;
            Go(0f, 0f);
            int n = Mathf.CeilToInt(reach / Slab);
            for (int i = -n; i < n; i++)
                for (int j = -n; j < n; j++)
                {
                    var middle = new Vector2((i + 0.5f) * Slab, (j + 0.5f) * Slab);
                    if (middle.magnitude > reach || wet != null && wet(middle)) continue;
                    Paint(Pen.Shade(colour, 0.94f + 0.12f * Residents.Hash($"{i},{j}")));
                    Sheet(middle.x, middle.y, Slab, Slab, 0.05f);
                }
            return this;
        }

        /// <summary>A street with a pavement on both sides, a broken line in the middle and lamps. Nothing is built on it.</summary>
        public Mason Road(float x0, float z0, float x1, float z1, float wide = 9f, bool lit = true)
        {
            float dx = x1 - x0, dz = z1 - z0, length = Mathf.Sqrt(dx * dx + dz * dz);
            Go((x0 + x1) * 0.5f, (z0 + z1) * 0.5f, Mathf.Atan2(dx, dz) * Mathf.Rad2Deg);
            Keep(wide + 3f, length + 2f);
            Paint(Hex(0x9A9A96)).Sheet(0f, 0f, wide + 3f, length, 0.075f);
            Paint(Hex(0x33363C)).Sheet(0f, 0f, wide, length, 0.10f);
            Paint(Hex(0xD8D4C4));
            for (float z = -length * 0.5f + 3f; z < length * 0.5f - 3f; z += 7f) Sheet(0f, z, 0.22f, 2.6f, 0.125f);
            if (lit) for (float z = -length * 0.5f + 9f; z < length * 0.5f - 4f; z += 27f) { Lamp(wide * 0.5f + 0.8f, z); Lamp(-wide * 0.5f - 0.8f, z + 13f < length * 0.5f ? z + 13f : z); }
            for (float z = -length * 0.5f + 16f; z < length * 0.5f - 8f; z += 46f) Haunt(wide * 0.5f + 0.4f, z, 7f);
            return this;
        }

        public Mason Zebra(float x, float z, float wide, float deep)
        {
            Paint(Hex(0xE9E7DF));
            for (float a = -wide * 0.5f + 0.4f; a < wide * 0.5f; a += 1.1f) Sheet(x + a, z, 0.55f, deep, 0.135f);
            return this;
        }

        /// <summary>Water that is not the sea's: moats, fountains and pools, with a rim.</summary>
        public Mason Pool(float x, float z, float w, float d, Color rim, float up = 0.32f)
        {
            Paint(rim);
            Box(x - w * 0.5f, -0.2f, z, 0.5f, up + 0.2f, d + 0.5f); Box(x + w * 0.5f, -0.2f, z, 0.5f, up + 0.2f, d + 0.5f);
            Box(x, -0.2f, z - d * 0.5f, w, up + 0.2f, 0.5f); Box(x, -0.2f, z + d * 0.5f, w, up + 0.2f, 0.5f);
            Paint(Hex(0x2B6C86)).Sheet(x, z, w, d, up * 0.55f);
            Keep(w + 1f, d + 1f, x, z);
            return this;
        }

        // ------------------------------------------------------------ what stands in every town

        public Mason Lamp(float x, float z)
        {
            var spot = Spot(x, z);
            if (haunts == null) return this;
            Paint(Hex(0x24282F)).Column(x, 0f, z, 0.07f, 3.4f, 0.05f, 5);
            Shine(Hex(0xFFD9A0)); pen.Box(x, 3.55f, z, 0.32f, 0.3f, 0.32f, 0.7f);
            lamps.Add((new Vector3(spot.x, Ground(spot.x, spot.y) + 3.3f, spot.y), new Color(1f, 0.78f, 0.5f)));
            return this;
        }

        public Mason Bench(float x, float z, float way)
        {
            var keep = pen.Frame;
            pen.Within(new Vector3(x, 0f, z), way);
            pen.Paint(Hex(0x7A5636)); pen.Box(0f, 0.45f, 0f, 1.7f, 0.07f, 0.45f); pen.Box(0f, 0.75f, 0.22f, 1.7f, 0.35f, 0.06f);
            pen.Paint(Hex(0x2B2F36)); pen.Box(-0.7f, 0.22f, 0f, 0.08f, 0.44f, 0.4f); pen.Box(0.7f, 0.22f, 0f, 0.08f, 0.44f, 0.4f);
            pen.Frame = keep;
            Solid(x, 0f, 0.48f, z, 1.7f, 0.5f, false, false, way);
            return this;
        }

        /// <summary>A broad tree. Blossom, autumn and olive trees only differ in colour.</summary>
        public Mason Tree(float x, float z, float size, Color leaves)
        {
            size *= 1.45f;
            Paint(Hex(0x5B4330)).Column(x, -0.2f, z, 0.17f * size, 2.4f * size, 0.10f * size, 6);
            pen.Seed(unchecked((int)(x * 31f + z * 57f)) + 11);
            for (int i = 0; i < (plain ? 2 : 4); i++)
            {
                float a = i * 1.7f + x, r = i == 0 ? 0f : 0.75f * size;
                Paint(Pen.Shade(leaves, 0.86f + 0.09f * i));
                pen.Boulder(new Vector3(x + Mathf.Cos(a) * r, (3.1f + 0.35f * (i & 1)) * size, z + Mathf.Sin(a) * r), Vector3.one * ((i == 0 ? 2.7f : 1.9f) * size), 0.13f, 0.13f);
            }
            return this;
        }

        public Mason Palm(float x, float z, float size)
        {
            size *= 1.2f;
            float lean = Mathf.Sin(x * 3f + z) * 0.5f;
            var top = new Vector3(x + lean * size, 6.2f * size, z + lean * 0.4f * size);
            Paint(Hex(0x8A7354));
            pen.Tube(new Vector3(x, -0.2f, z), Vector3.Lerp(new Vector3(x, 0f, z), top, 0.55f) + new Vector3(-lean * 0.12f, 0f, 0f), 0.19f * size, 0.14f * size, 6, false);
            pen.Tube(Vector3.Lerp(new Vector3(x, 0f, z), top, 0.55f) + new Vector3(-lean * 0.12f, 0f, 0f), top, 0.14f * size, 0.11f * size, 6, false);
            Solid(x, 0f, 5f, z, 0.4f * size, 0.4f * size, true);
            for (int i = 0; i < 9; i++)
            {
                float a = i * Mathf.PI * 2f / 9f + x;
                Paint(Hex((i & 1) == 0 ? 0x4C7A34 : 0x3D6A2C));
                Vector3 way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new Vector3(-way.z, 0f, way.x) * (0.30f * size);
                Vector3 mid = top + (way * 1.25f + Vector3.up * 0.42f) * size, tip = top + (way * 2.5f - Vector3.up * (0.6f + 0.35f * (i % 3))) * size;
                pen.Quad(top + side * 0.4f, mid + side, mid - side, top - side * 0.4f);
                pen.Triangle(mid + side, tip, mid - side);
            }
            return this;
        }

        public Mason Pine(float x, float z, float size)
        {
            Paint(Hex(0x54402F)).Column(x, -0.2f, z, 0.16f * size, 1.4f * size, 0.13f * size, 6);
            for (int i = 0; i < 3; i++) { Paint(Hex(i == 1 ? 0x2F5638 : 0x294C33)); pen.Tube(new Vector3(x, (1f + i * 1.35f) * size, z), new Vector3(x, (3.2f + i * 1.4f) * size, z), (1.6f - i * 0.42f) * size, 0.02f, 8, false); }
            return this;
        }

        public Mason Statue(float x, float y, float z, float size, Color bronze, float way = 0f)
        {
            var keep = pen.Frame;
            pen.Within(new Vector3(x, y, z), way);
            pen.Paint(bronze);
            pen.Tube(new Vector3(-0.14f, 0f, 0f) * size, new Vector3(-0.11f, 0.9f, 0f) * size, 0.10f * size, 0.13f * size, 6);
            pen.Tube(new Vector3(0.14f, 0f, 0f) * size, new Vector3(0.11f, 0.9f, 0f) * size, 0.10f * size, 0.13f * size, 6);
            pen.Tube(new Vector3(0f, 0.85f, 0f) * size, new Vector3(0f, 1.48f, 0f) * size, 0.21f * size, 0.27f * size, 8);
            pen.Dome(new Vector3(0f, 1.70f, 0f) * size, new Vector3(0.13f, 0.17f, 0.14f) * size, -1f, 1f, 8, 5);
            pen.Tube(new Vector3(-0.29f, 1.42f, 0f) * size, new Vector3(-0.36f, 0.85f, -0.12f) * size, 0.08f * size, 0.06f * size, 6);
            pen.Tube(new Vector3(0.29f, 1.42f, 0f) * size, new Vector3(0.42f, 1.02f, -0.32f) * size, 0.08f * size, 0.06f * size, 6);
            pen.Frame = keep;
            return this;
        }

        /// <summary>A flag on a pole, in up to three bands from the top.</summary>
        public Mason Flag(float x, float z, float h, params Color[] bands)
        {
            Paint(Hex(0xC9CDD4)).Column(x, 0f, z, 0.06f, h, 0.04f, 5);
            for (int i = 0; i < bands.Length; i++)
            {
                Paint(bands[i]);
                float t = 1.3f / bands.Length;
                pen.Box(x + 1.05f, h - 0.1f - t * (i + 0.5f), z, 2f, t, 0.03f);
            }
            return this;
        }

        public Mason Sign(float x, float y, float z, float w, float h, string text, Color board, Color letters, float letter, bool shines = false)
        {
            Paint(board).Trim(x, y, z, w, h, 0.14f);
            if (shines) pen.Shine(letters); else pen.Paint(letters);
            pen.Write(text, new Vector3(x, y + h * 0.5f, z - 0.09f), letter);
            return this;
        }

        // ------------------------------------------------------------ houses

        /// <summary>Rows of windows on all four sides of a box that stands at y. Some of them are lit at night.</summary>
        public Mason Windows(float x, float y, float z, float w, float h, float d, float storey, float apart, Color glass, float lit = 0.4f, float wide = 0.46f, float high = 0.55f)
        {
            if (plain) { apart *= 1.7f; storey *= 1.5f; wide *= 1.1f; }
            int rows = Mathf.Max(1, Mathf.FloorToInt(h / storey));
            float step = h / rows;
            for (int side = 0; side < 4; side++)
            {
                float across = (side & 1) == 0 ? w : d, off = ((side & 1) == 0 ? d : w) * 0.5f + 0.035f;
                int columns = Mathf.Max(1, Mathf.FloorToInt(across / apart));
                float each = across / columns, hw = each * wide * 0.5f, hh = step * high * 0.5f;
                Vector3 P(float u, float v) => side switch { 0 => new Vector3(x + u, v, z - off), 1 => new Vector3(x + off, v, z + u), 2 => new Vector3(x - u, v, z + off), _ => new Vector3(x - off, v, z - u) };
                for (int r = 0; r < rows; r++)
                    for (int c = 0; c < columns; c++)
                    {
                        float u = -across * 0.5f + each * (c + 0.5f), v = y + step * (r + 0.52f);
                        pen.Paint(glass);
                        pen.Quad(P(u - hw, v - hh), P(u - hw, v + hh), P(u + hw, v + hh), P(u + hw, v - hh));
                        if (Luck() > lit) continue;
                        pen.Shine(Luck() < 0.72f ? WarmWindow : CoolWindow);
                        off += 0.03f;
                        pen.Quad(P(u - hw, v - hh), P(u - hw, v + hh), P(u + hw, v + hh), P(u + hw, v - hh));
                        off -= 0.03f;
                    }
            }
            return this;
        }

        public Mason Door(float x, float z, Color c) { Paint(c).Trim(x, 0f, z, 1.2f, 2.3f, 0.1f); return this; }

        /// <summary>A tower of glass and light, as every rebuilt city has them.</summary>
        public Mason Tower(float w, float d, float h, Color glass, Color frame, Color? glow = null)
        {
            Paint(Pen.Shade(frame, 0.8f)).Box(0f, -0.5f, 0f, w + 1.6f, 5f, d + 1.6f);
            Windows(0f, 0.4f, 0f, w + 1.6f, 3.6f, d + 1.6f, 3.6f, 2.4f, Pen.Shade(glass, 0.7f), 0.8f, 0.8f, 0.7f);
            int parts = h > 60f ? 3 : h > 34f ? 2 : 1;
            float y = 4.5f;
            for (int i = 0; i < parts; i++)
            {
                float k = 1f - i * 0.17f, part = (h - 4.5f) * (parts == 1 ? 1f : parts == 2 ? (i == 0 ? 0.62f : 0.38f) : i == 0 ? 0.48f : i == 1 ? 0.32f : 0.20f);
                Paint(glass).Box(0f, y, 0f, w * k, part, d * k);
                Windows(0f, y, 0f, w * k, part, d * k, 3.7f, 2.7f, Pen.Shade(glass, 1.5f), 0.34f, 0.84f, 0.62f);
                Paint(frame);
                foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) Trim(sx * w * k * 0.5f, y, sz * d * k * 0.5f, 0.5f, part + 0.4f, 0.5f);
                Trim(0f, y + part, 0f, w * k + 0.5f, 0.5f, d * k + 0.5f);
                y += part;
                if (glow.HasValue) { Shine(glow.Value); Trim(0f, y - 0.25f, 0f, w * k + 0.7f, 0.16f, d * k + 0.7f); }
            }
            if (Luck() < 0.6f)
            {
                Paint(frame); pen.Tube(new Vector3(0f, y, 0f), new Vector3(0f, y + h * 0.14f, 0f), 0.22f, 0.05f, 5);
                Shine(Hex(0xFF3A2E)); pen.Box(0f, y + h * 0.14f, 0f, 0.4f, 0.4f, 0.4f);
            }
            else Paint(Pen.Shade(frame, 0.7f)).Box(w * 0.12f, y + 0.4f, 0f, w * 0.3f, 1.6f, d * 0.3f);
            return this;
        }

        /// <summary>A town house of stone or brick with storeys of windows, a cornice, and a roof that slopes back (or is flat).</summary>
        public Mason House(float w, float d, float h, Color wall, Color trim, Color roof, float slope = 0f, float storey = 3.3f)
        {
            Paint(wall).Box(0f, -0.5f, 0f, w, h + 0.5f, d);
            Windows(0f, 0.6f, 0f, w, h - 0.8f, d, storey, 2.7f, Hex(0x2C3947), 0.45f, 0.42f, 0.58f);
            Paint(trim).Trim(0f, h - 0.25f, 0f, w + 0.6f, 0.4f, d + 0.6f);
            if (!plain) Trim(0f, storey + 0.3f, 0f, w + 0.25f, 0.22f, d + 0.25f);
            Door(Luck(-0.25f, 0.25f) * w, -d * 0.5f - 0.04f, Pen.Shade(roof, 0.8f));
            if (slope > 0f)
            {
                Paint(roof).Box(0f, h + 0.1f, 0f, w, slope, d, 0.72f);
                Paint(Pen.Shade(wall, 0.8f)).Trim(w * 0.3f, h + slope * 0.4f, 0f, 0.8f, slope * 0.9f, 0.8f);
            }
            else
            {
                Paint(roof).Trim(0f, h + 0.1f, 0f, w - 0.5f, 0.15f, d - 0.5f);
                Paint(Pen.Shade(trim, 0.85f)).Box(w * 0.2f, h + 0.15f, d * 0.15f, 2.2f, 1.7f, 2.2f);
            }
            return this;
        }

        /// <summary>A small house with a proper roof.</summary>
        public Mason Cottage(float w, float d, float h, Color wall, Color roof, float ridge = 0.55f)
        {
            Paint(wall).Box(0f, -0.4f, 0f, w, h + 0.4f, d);
            Windows(0f, 0.7f, 0f, w, h - 0.9f, d, 2.9f, 2.6f, Hex(0x2E3B46), 0.5f, 0.36f, 0.5f);
            Door(0f, -d * 0.5f - 0.04f, Pen.Shade(roof, 0.7f));
            Paint(roof).Roof(0f, h, 0f, w + 1.1f, d + 1.1f, Mathf.Min(w, d) * 0.36f, ridge);
            return this;
        }

        /// <summary>A hall under a Chinese or Japanese roof: a terrace with steps, red columns, and one eave over the other.</summary>
        public Mason Hall(float w, float d, float h, int roofs, Color wall, Color tile, float terrace = 1.2f, bool open = false)
        {
            if (terrace > 0f)
            {
                Paint(Hex(0xD9D5CA)).Box(0f, -0.4f, 0f, w + 6f, terrace + 0.4f, d + 6f);
                Steps(0f, 0f, -d * 0.5f - 3f - terrace, Mathf.Min(w * 0.4f, 9f), terrace, terrace * 2f, 0f, 5);
            }
            Paint(wall);
            if (open) Box(0f, terrace, d * 0.5f - 0.6f, w - 0.6f, h, 0.5f); else Box(0f, terrace, 0f, w - 1.6f, h, d - 1.6f);
            Paint(Hex(0x9C2B22));
            int n = Mathf.Max(2, Mathf.RoundToInt(w / 3.4f));
            for (int i = 0; i <= n; i++) foreach (int s in new[] { -1, 1 }) Column(-w * 0.5f + w * i / n, terrace, s * d * 0.5f, 0.24f, h, -1f, 7);
            if (!open)
            {
                Paint(Hex(0x6B1D17)).Trim(0f, terrace, -d * 0.5f + 0.72f, 2.6f, h * 0.72f, 0.12f);
                Shine(WarmWindow);
                for (int i = 0; i < n; i++) if (i != n / 2 || (n & 1) == 0) Trim(-w * 0.5f + w * (i + 0.5f) / n, terrace + h * 0.35f, -d * 0.5f + 0.74f, 1.3f, h * 0.35f, 0.08f);
            }
            float y = terrace + h, rw = w, rd = d;
            for (int r = 0; r < roofs; r++)
            {
                bool last = r == roofs - 1;
                Eaves(0f, y, 0f, rw + 3.6f, rd + 3.6f, last ? rd * 0.42f + 1f : 1.7f, last, tile);
                if (last) break;
                rw *= 0.80f; rd *= 0.74f;
                Paint(wall).Trim(0f, y + 1.1f, 0f, rw - 0.6f, 2f, rd - 0.6f);
                y += 2.6f;
            }
            return this;
        }

        /// <summary>A roof with a sweep to it: shallow at the eaves, steep at the ridge, its corners turned up.</summary>
        public Mason Eaves(float x, float y, float z, float w, float d, float h, bool ridge, Color tile)
        {
            float a = w * 0.5f, b = d * 0.5f, t = ridge ? 0.10f : 0.70f, mx = a * (ridge ? 0.62f : 0.82f), mz = b * (ridge ? 0.45f : 0.82f), tx = ridge ? a * 0.52f : a * 0.72f, tz = ridge ? 0.12f : b * t;
            const float Lift = 0.55f;
            Vector3 P(float px, float py, float pz) => new Vector3(x + px, y + py, z + pz);
            foreach (int s in new[] { -1, 1 })
            {
                // The long side, in three parts so that the corners can rise.
                void Slope(Vector3 l, Vector3 r, Vector3 tr, Vector3 tl) { if (s < 0) pen.Quad(l, tl, tr, r); else pen.Quad(r, tr, tl, l); }
                Paint(tile);
                Slope(P(-a, Lift, s * b), P(-a * 0.55f, 0f, s * b), P(-mx * 0.6f, h * 0.38f, s * mz), P(-mx, h * 0.38f, s * mz));
                Slope(P(-a * 0.55f, 0f, s * b), P(a * 0.55f, 0f, s * b), P(mx * 0.6f, h * 0.38f, s * mz), P(-mx * 0.6f, h * 0.38f, s * mz));
                Slope(P(a * 0.55f, 0f, s * b), P(a, Lift, s * b), P(mx, h * 0.38f, s * mz), P(mx * 0.6f, h * 0.38f, s * mz));
                Paint(Pen.Shade(tile, 0.9f));
                Slope(P(-mx, h * 0.38f, s * mz), P(mx, h * 0.38f, s * mz), P(tx, h, s * tz), P(-tx, h, s * tz));
                void Side(Vector3 l, Vector3 r, Vector3 tr, Vector3 tl) { if (s > 0) pen.Quad(l, tl, tr, r); else pen.Quad(r, tr, tl, l); }
                Paint(Pen.Shade(tile, 0.82f));
                Side(P(s * a, Lift, -b), P(s * a, Lift, b), P(s * mx, h * 0.38f, mz), P(s * mx, h * 0.38f, -mz));
                Side(P(s * mx, h * 0.38f, -mz), P(s * mx, h * 0.38f, mz), P(s * tx, h, tz), P(s * tx, h, -tz));
            }
            Paint(Pen.Shade(tile, 0.62f));
            pen.Quad(P(-a, -0.03f, -b), P(a, -0.03f, -b), P(a, -0.03f, b), P(-a, -0.03f, b));      // seen from below
            if (ridge) Trim(x, y + h - 0.1f, z, tx * 2f + 0.8f, 0.45f, 0.5f); else pen.Quad(P(-tx, h, -tz), P(-tx, h, tz), P(tx, h, tz), P(tx, h, -tz));
            Solid(x, y + 0.2f, y + h * 0.5f, z, w * 0.8f, d * 0.7f);
            return this;
        }

        // ------------------------------------------------------------ whole quarters

        /// <summary>
        /// Fills what is left between the streets with houses: one per cell of a grid, where there is room and no water. The builder is
        /// called with the frame set to the plot and gets its width and depth.
        /// </summary>
        public Mason Quarter(float x0, float z0, float x1, float z1, float cell, float gap, Func<Vector2, bool> wet, Action<float, float> put, float chance = 1f)
        {
            for (float x = x0 + cell * 0.5f; x < x1; x += cell)
                for (float z = z0 + cell * 0.5f; z < z1; z += cell)
                {
                    float w = cell - gap - Luck(0f, cell * 0.12f), d = cell - gap - Luck(0f, cell * 0.12f), roll = Luck();
                    if (roll > chance) continue;
                    // A plot that touches a street moves aside, and gets a little smaller, before it is given up.
                    var p = new Vector2(x, z);
                    bool room = false;
                    for (int t = 0; t < 17 && !room; t++)
                    {
                        if (t == 9) { w *= 0.78f; d *= 0.78f; }
                        float a = t * Mathf.PI / 4f, off = t == 0 ? 0f : cell * (t < 9 ? 0.24f : 0.34f);
                        p = new Vector2(x + Mathf.Sin(a) * off, z + Mathf.Cos(a) * off);
                        room = Free(p, Mathf.Max(w, d) * 0.5f + 0.5f) && (wet == null || !wet(p));
                    }
                    if (!room) continue;
                    // The front looks at the nearest side of the plot; quarter turns keep the rows straight.
                    int way = luck.Next(4);
                    Go(p.x, p.y, way * 90f);
                    put((way & 1) == 0 ? w : d, (way & 1) == 0 ? d : w);
                    Go(p.x, p.y).Keep(w, d);
                }
            return this;
        }

        /// <summary>Trees over a park or along an avenue, where there is room.</summary>
        public Mason Grove(float x, float z, float w, float d, float apart, Action<float, float, float> plant)
        {
            for (float a = -w * 0.5f; a <= w * 0.5f; a += apart)
                for (float b = -d * 0.5f; b <= d * 0.5f; b += apart)
                {
                    float px = x + a + Luck(-0.25f, 0.25f) * apart, pz = z + b + Luck(-0.25f, 0.25f) * apart, size = Luck(0.8f, 1.3f);
                    if (!Free(new Vector2(px, pz), 1.2f)) continue;
                    Go(px, pz);
                    plant(0f, 0f, size);
                }
            return this;
        }

        /// <summary>Whether a spot lies in, or within so many metres of, a river through these bends.</summary>
        public static Func<Vector2, bool> Along(float[] bends, float reach) => p =>
        {
            for (int i = 0; i + 3 < bends.Length; i += 2)
            {
                Vector2 a = new Vector2(bends[i], bends[i + 1]), b = new Vector2(bends[i + 2], bends[i + 3]), way = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, way) / way.sqrMagnitude);
                if ((p - a - way * t).sqrMagnitude < reach * reach) return true;
            }
            return false;
        };

        /// <summary>A stone edge along both banks.</summary>
        public Mason Quay(float[] bends, float reach, Color stone)
        {
            for (int i = 0; i + 3 < bends.Length; i += 2)
            {
                float dx = bends[i + 2] - bends[i], dz = bends[i + 3] - bends[i + 1], length = Mathf.Sqrt(dx * dx + dz * dz);
                for (int k = 0; k < Mathf.CeilToInt(length / 30f); k++)
                {
                    float t = (k + 0.5f) / Mathf.CeilToInt(length / 30f), part = length / Mathf.CeilToInt(length / 30f);
                    Vector2 p = new Vector2(bends[i] + dx * t, bends[i + 1] + dz * t);
                    if (p.magnitude > 212f) continue;
                    Go(p.x, p.y, Mathf.Atan2(dx, dz) * Mathf.Rad2Deg);
                    foreach (int s in new[] { -1, 1 })
                    {
                        if (Along(bends, reach - 1.5f)(Spot(s * reach, 0f))) continue;
                        Paint(stone).Box(s * reach, -6f, 0f, 1.2f, 6.45f, part + 1.6f);
                    }
                }
            }
            return this;
        }

        /// <summary>A flat bridge with parapets, from one bank to the other.</summary>
        public Mason Bridge(float x0, float z0, float x1, float z1, float wide, Color deck, Color rail, float rise = 0.9f)
        {
            float dx = x1 - x0, dz = z1 - z0, length = Mathf.Sqrt(dx * dx + dz * dz);
            Go((x0 + x1) * 0.5f, (z0 + z1) * 0.5f, Mathf.Atan2(dx, dz) * Mathf.Rad2Deg);
            Keep(wide + 2f, length + 4f);
            Paint(deck);
            Box(0f, rise - 0.7f, 0f, wide, 0.7f, length - 12f);
            Steps(0f, 0f, -length * 0.5f + 3f, wide, rise, 6.1f, 0f, 8);
            Steps(0f, 0f, length * 0.5f - 3f, wide, rise, 6.1f, 180f, 8);
            Paint(rail);
            foreach (int s in new[] { -1, 1 }) Box(s * (wide * 0.5f - 0.2f), rise, 0f, 0.35f, 1f, length - 12f);
            for (float z = -length * 0.5f + 14f; z < length * 0.5f - 12f; z += 15f) Trim(0f, -8f, z, wide * 0.8f, 7.6f + rise, 1.8f);
            return this;
        }

        /// <summary>A loop for the traffic, high enough to pass over whatever stands there.</summary>
        public Mason Loop(float height, float pace, params float[] corners)
        {
            var way = new Vector3[corners.Length / 2];
            for (int i = 0; i < way.Length; i++) way[i] = new Vector3(corners[i * 2], height, corners[i * 2 + 1]);
            loops.Add((way, pace));
            return this;
        }

        /// <summary>A wheel with gondolas that turns about its axis; it faces -z.</summary>
        public Mason Wheel(float x, float z, float way, float r, Color steel, Color light)
        {
            Go(x, z, way);
            Keep(r * 2f, 8f);
            float up = r + 3f;
            Paint(steel);
            foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) { pen.Tube(new Vector3(s * r * 0.45f, 0f, t * 2.4f), new Vector3(0f, up, t * 0.9f), 0.35f, 0.25f, 6); Drum(s * r * 0.45f, 0f, t * 2.4f, 0.4f, 3f); }
            pen.Tube(new Vector3(0f, up, -1.4f), new Vector3(0f, up, 1.4f), 0.6f, 0.6f, 8);
            var wheel = new Pen();
            const int Parts = 24;
            for (int i = 0; i < Parts; i++)
            {
                float a = i * Mathf.PI * 2f / Parts, b = (i + 1) * Mathf.PI * 2f / Parts;
                Vector3 p = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f), q = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f), f = new Vector3(0f, 0f, 0.5f);
                wheel.Paint(steel);
                foreach (int s in new[] { -1, 1 }) { wheel.Tube(p * r + f * s, q * r + f * s, 0.13f, 0.13f, 4, false); if ((i & 1) == 0) wheel.Tube(f * s, p * r + f * s, 0.06f, 0.06f, 4, false); }
                wheel.Shine(light); wheel.Box(p * (r + 0.05f), Vector3.one * 0.24f);
                if ((i & 1) != 0) continue;
                wheel.Paint(Hex(0xE6EDF4)); wheel.Dome(p * (r + 0.9f), Vector3.one * 0.85f, -1f, 1f, 8, 4);
            }
            var middle = Spot(0f, 0f);
            wheels.Add((new Vector3(middle.x, Ground(middle.x, middle.y) + up, middle.y), way, 5f, wheel));
            return this;
        }
    }
}
