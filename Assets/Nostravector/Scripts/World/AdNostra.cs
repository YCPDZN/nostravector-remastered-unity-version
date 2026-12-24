using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Ad-Nostra, the harbour town at Cape Town: the town of the browser game, street for street. One main street runs from the east
    /// gate down to the quay, past a market square with an old signal tower and a baobab; there are back rows of houses, warehouses,
    /// cranes, and two piers out into the Atlantic. Orion Mascar's house stands on the road outside the gate.
    /// <para>Everything here is written down as it is there: x along the main street, from the sea in the west (-204) to the gate (-32), z to
    /// the south. <see cref="Spot"/> and <see cref="Scene"/> turn that into the frame of the place and into the scene. The dice are the
    /// browser's too, so every house is as wide, as high and as brightly painted as it is over there.</para>
    /// </summary>
    public static class AdNostra
    {
        public const string Id = "adnostra";
        /// <summary>How far the browser's middle lies from the middle of the place.</summary>
        const float East = 121f;
        /// <summary>The edges of the town, the planks of the piers above the street, and the sea below it.</summary>
        public const float West = -204f, Gate = -33f, Side = 64f, Deck = 0.08f, Sea = -2.2f;
        /// <summary>The main pier: from where to where, and how far to each side. The ferry lies north of it with her bow out to sea.</summary>
        public const float PierEnd = -246f, PierSide = 3f;
        public static readonly Vector3 Berth = new Vector3(-229f, Sea - 0.27f, -11.7f);
        /// <summary>Orion's house, the spot in front of it where he sits of an evening, and the road past it.</summary>
        public static readonly Vector2 Home = new Vector2(24f, 11.1f), Porch = new Vector2(24.6f, 5.6f);
        const float RoadEnd = 76f;

        /// <summary>The room of The Salt Lantern that can be walked into, its door, and the middle of the floor.</summary>
        public const float RoomWest = -97.7f, RoomEast = -86.3f, RoomFront = 8.3f, RoomBack = 18.7f, RoomDoor = -92f, RoomFloor = 0.16f, RoomHigh = 3.1f;
        public static readonly Vector2 Ring = new Vector2(-91f, 14f);
        /// <summary>Where people keep to their posts.</summary>
        public static readonly Vector2 Office = new Vector2(-172.7f, 5.6f), Cantina = new Vector2(-89.5f, 5f), GateSouth = new Vector2(-36.5f, 4.4f), GateNorth = new Vector2(-36.5f, -4.4f), Stall = new Vector2(-122f, -17.1f), Store = new Vector2(-93.1f, -5f);

        // ------------------------------------------------------------ where things are

        /// <summary>From the browser's town into the frame of the place, x east and z north.</summary>
        public static Vector3 Spot(float x, float y, float z) => new Vector3(x + East, y, -z);
        public static Vector3 Scene(SightView v, float x, float y, float z) => v.Scene(Spot(x, y, z));
        public static Vector3 Local(SightView v, Vector3 scene) { var q = v.Local(scene); return new Vector3(q.x - East, q.y, -q.z); }
        /// <summary>The heading in the scene of somebody who looks along this way.</summary>
        public static float Heading(SightView v, float x, float z) => Mathf.Atan2(x, -z) * Mathf.Rad2Deg + v.turn;
        /// <summary>Whether a spot is inside the cantina, with so many metres to spare.</summary>
        public static bool Inside(Vector3 q, float room = 0f) => q.x > RoomWest + room && q.x < RoomEast - room && q.z > RoomFront + room && q.z < RoomBack - room && q.y > -0.5f && q.y < RoomHigh;

        // ------------------------------------------------------------ the browser's tools

        /// <summary>Its random numbers.</summary>
        class Dice
        {
            uint seed = 20125;
            public float Next()
            {
                unchecked
                {
                    seed += 0x6D2B79F5;
                    uint t = (seed ^ (seed >> 15)) * (1 | seed);
                    t = (t + (t ^ (t >> 7)) * (61 | t)) ^ t;
                    return (float)((t ^ (t >> 14)) / 4294967296.0);
                }
            }
            public float Next(float a, float b) => a + Next() * (b - a);
            public T Pick<T>(T[] some) => some[Mathf.Min((int)(Next() * some.Length), some.Length - 1)];
        }

        static Color Hex(int rgb) => Mason.Hex(rgb);

        static readonly Color[] Walls = { Hex(0xD9C4A0), Hex(0xE8DCC6), Hex(0xC98B5E), Hex(0xB9A27C), Hex(0xA9BCC0), Hex(0xD6A35C), Hex(0xE2CFB0), Hex(0xBF7A52) };
        static readonly Color[] Shutters = { Hex(0x2F6F8F), Hex(0x5B7A4B), Hex(0x8F3A2A), Hex(0x3D4F7A), Hex(0x6A4428) };
        static readonly Color[] Cloth = { Hex(0xA8402E), Hex(0x2F5F8F), Hex(0xC9A24A), Hex(0x5B7A4B), Hex(0xE8DCC6), Hex(0x8A3C6A) };
        static readonly Color[] Boxes = { Hex(0xB3202A), Hex(0x2F5F8F), Hex(0x9A8A3A), Hex(0x3F6F4A), Hex(0xD0D4D8), Hex(0xC7652A) };
        static readonly Color Trim = Hex(0x6A4428), Dark = Hex(0x1C1814), Glass = Hex(0x2B3A48), Metal = Hex(0x8A8F94), Rust = Hex(0x7D5A44), Solar = Hex(0x1D2A3A), Stone = Hex(0x9A8F80),
            Wood = Hex(0x6B4E33), Crane = Hex(0xD9A020), Leaf = Hex(0x5F7A34), PalmBark = Hex(0x7A6248), Bark = Hex(0x8A7A66), Crate = Hex(0x8A6A45);

        /// <summary>Draws with the browser's numbers. y counts from the street, whatever the ground does.</summary>
        class Site
        {
            public readonly Mason m;
            public readonly Dice dice = new Dice();
            public Site(Mason m) { this.m = m; }

            /// <summary>Back to the middle of the place, level with the street.</summary>
            public Mason Flat() => m.Go(0f, 0f, 0f, -m.Ground(0f, 0f));

            static Vector3 Turned(Vector3 v, float rx, float ry, float rz)
            {
                float c = Mathf.Cos(rz), s = Mathf.Sin(rz);
                v = new Vector3(v.x * c - v.y * s, v.x * s + v.y * c, v.z);
                c = Mathf.Cos(ry); s = Mathf.Sin(ry);
                v = new Vector3(v.x * c + v.z * s, v.y, -v.x * s + v.z * c);
                c = Mathf.Cos(rx); s = Mathf.Sin(rx);
                v = new Vector3(v.x, v.y * c - v.z * s, v.y * s + v.z * c);
                return new Vector3(v.x, v.y, -v.z);
            }

            /// <summary>The pen at this spot, turned as the browser turns things: in radians, about z, then y, then x. Its own z points north, against the browser's.</summary>
            public Pen At(float x, float y, float z, float ry = 0f, float rx = 0f, float rz = 0f) =>
                m.pen.On(AdNostra.Spot(x, y, z), Turned(Vector3.right, rx, ry, rz), Turned(Vector3.up, rx, ry, rz), Turned(Vector3.back, rx, ry, rz));

            /// <summary>A box around its middle.</summary>
            public void Box(float w, float h, float d, Color c, float x, float y, float z, float ry = 0f, float rx = 0f, float rz = 0f) => At(x, y, z, ry, rx, rz).Paint(c).Box(0f, 0f, 0f, w, h, d);

            /// <summary>A pane that shines once it is dark.</summary>
            public void Lit(float w, float h, float x, float y, float z, float nz)
            {
                m.pen.At(AdNostra.Spot(x, y, z), nz < 0f ? 180f : 0f).Shine(Mason.WarmWindow);
                m.pen.Quad(new Vector3(-w * 0.5f, -h * 0.5f, 0f), new Vector3(-w * 0.5f, h * 0.5f, 0f), new Vector3(w * 0.5f, h * 0.5f, 0f), new Vector3(w * 0.5f, -h * 0.5f, 0f));
            }

            public void Cylinder(float top, float bottom, float h, Color c, float x, float y, float z, int sides = 8, float rx = 0f, float rz = 0f) =>
                At(x, y, z, 0f, rx, rz).Paint(c).Tube(new Vector3(0f, -h * 0.5f, 0f), new Vector3(0f, h * 0.5f, 0f), bottom, top, sides);

            /// <summary>Solid between these lines, from the street up.</summary>
            public void Wall(float x0, float x1, float z0, float z1, float high, float low = 0f)
            {
                var a = AdNostra.Spot((x0 + x1) * 0.5f, 0f, (z0 + z1) * 0.5f);
                Flat().Block(a.x, low, a.z, Mathf.Abs(x1 - x0), high - low, Mathf.Abs(z1 - z0));
            }

            public void Ground(float w, float d, Color c, float x, float z, float up)
            {
                var a = AdNostra.Spot(x, 0f, z);
                m.Go(0f, 0f).Paint(c).Sheet(a.x, a.z, w, d, up);
            }

            /// <summary>A painted board. The way it faces is in degrees from north.</summary>
            public void Board(string text, float w, float h, float x, float y, float z, float faces, int board = 0x2A1D12, int letters = 0xF1D9A8)
            {
                var a = AdNostra.Spot(x, y - h * 0.5f, z);
                m.Go(a.x, a.z, faces + 180f, a.y - m.Ground(a.x, a.z));
                m.Paint(Pen.Shade(Hex(letters), 0.55f)).Trim(0f, 0f, 0f, w, h, 0.08f);
                m.Sign(0f, 0.05f, -0.02f, w - 0.1f, h - 0.1f, text, Hex(board), Hex(letters), Mathf.Min(h * 0.52f, w * 0.86f * 7f / (text.Length * 6f - 1f)));
            }

            /// <summary>A lamp on a post, or only its light.</summary>
            public void Light(float x, float y, float z)
            {
                At(x, y, z).Shine(Hex(0xFFD9A0)).Box(0f, 0f, 0f, 0.24f, 0.22f, 0.24f);
                m.lamps.Add((AdNostra.Spot(x, y - 0.1f, z), new Color(1f, 0.78f, 0.5f)));
            }
        }

        class Plan
        {
            public float w, d, awning;
            public int floors;
            public Color? wall;
            public string sign;
            public float? door;
            public bool hollow;
            /// <summary>The door, and the house from west to east.</summary>
            public Action<float, float, float> built;
        }

        // ------------------------------------------------------------ the town

        public static void Build(Mason m)
        {
            var s = new Site(m);
            var dice = s.dice;
            bool plain = m.plain;

            // ---- the ground: dust, the main street, the market square, the lane and the stone quay
            float middle = (West - 32f) * 0.5f;
            s.Ground(-32f - West, Side * 2f, Hex(0xB08F62), middle, 0f, 0.05f);
            s.Ground(-32f - West + 20f, 10f, Hex(0x9A7650), middle + 10f, 0f, 0.09f);
            s.Ground(38f, 46f, Hex(0xB8976A), -118f, 0f, 0.11f);
            s.Ground(10f, 128f, Hex(0x9A7650), -59f, 0f, 0.08f);
            s.Ground(24f, 128f, Hex(0x8D8578), -192f, 0f, 0.12f);
            foreach (float z in new[] { -1.25f, 1.25f }) s.Ground(-32f - West - 24f, 0.55f, Hex(0x86653F), middle + 12f, z, 0.115f);
            // The road goes on past Orion's house and out into the country.
            s.Ground(RoadEnd + 24f, 8.6f, Hex(0xA98A5C), (RoadEnd - 24f) * 0.5f, 0f, 0.05f);
            s.Ground(RoadEnd + 24f, 5.4f, Hex(0x9A7650), (RoadEnd - 24f) * 0.5f, 0f, 0.075f);
            foreach (float z in new[] { -1.15f, 1.15f }) s.Ground(RoadEnd + 24f, 0.55f, Hex(0x86653F), (RoadEnd - 24f) * 0.5f, z, 0.095f);
            // Nothing else is put down in here.
            s.Flat(); m.Keep(-32f - West + 10f, Side * 2f + 8f, middle + East, 0f); m.Keep(RoadEnd + 32f, 9f, (RoadEnd - 32f) * 0.5f + East, 0f);

            // ---- the quay wall, bollards, piers and their piles
            s.Box(8f, 6.12f, Side * 2f + 20f, Stone, West + 3.9f, -3f, 0f);
            s.Wall(West - 0.1f, West + 7.9f, -Side - 10f, Side + 10f, 0.06f, -6f);
            for (float z = -Side + 3f; z < Side; z += 8f) if (Mathf.Abs(z) > 3.4f) s.Cylinder(0.18f, 0.22f, 0.6f, Dark, West + 0.7f, 0.3f, z, 8);
            foreach (var (x0, z0, z1) in new[] { (PierEnd, -PierSide, PierSide), (-232f, -31f, -25f) })
            {
                float x1 = West - 0.05f;
                s.Wall(x0, x1 + 1f, z0, z1, Deck, -0.9f);
                for (float x = x0; x < x1 - 0.1f; x += 0.5f) s.Box(0.46f, 0.12f, z1 - z0, Pen.Shade(Wood, m.Luck(0.84f, 1.14f)), x + 0.25f, Deck - 0.06f, (z0 + z1) * 0.5f);
                foreach (float z in new[] { z0 + 0.3f, z1 - 0.3f }) s.Box(x1 - x0, 0.34f, 0.28f, Pen.Shade(Wood, 0.7f), (x0 + x1) * 0.5f, Deck - 0.29f, z);
                for (float x = x0 + 1f; x < x1; x += 4f) foreach (float z in new[] { z0 + 0.3f, z1 - 0.3f }) s.Cylinder(0.2f, 0.2f, 7f, Pen.Shade(Wood, 0.8f), x, -3.4f, z, 6);
                for (float x = x0 + 2f; x < x1; x += 8f) foreach (float z in new[] { z0 + 0.25f, z1 - 0.25f }) s.Cylinder(0.14f, 0.16f, 0.5f, Dark, x, 0.33f, z, 6);
            }

            // ---- the houses
            void Facade(float x0, float x1, float zF, float nz, int floors, float door)
            {
                float wide = x1 - x0;
                int n = Mathf.Max(1, Mathf.FloorToInt(wide / 3.2f));
                var sh = dice.Pick(Shutters);
                for (int f = 0; f < floors; f++)
                    for (int i = 0; i < n; i++)
                    {
                        float x = x0 + (i + 0.5f) * wide / n, y = 1.7f + f * 3.1f;
                        if (f == 0 && Mathf.Abs(x - door) < 1.6f) continue;
                        bool lit = dice.Next() < 0.38f;
                        s.Box(1f, 1.25f, 0.08f, Glass, x, y, zF + nz * 0.03f);
                        if (lit) s.Lit(0.94f, 1.18f, x, y, zF + nz * 0.085f, nz);
                        if (!plain) { s.Box(0.08f, 1.45f, 0.1f, Trim, x - 0.55f, y, zF + nz * 0.05f); s.Box(0.08f, 1.45f, 0.1f, Trim, x + 0.55f, y, zF + nz * 0.05f); s.Box(0.05f, 1.25f, 0.06f, Trim, x, y, zF + nz * 0.09f); }
                        s.Box(1.25f, 0.1f, 0.2f, Trim, x, y - 0.72f, zF + nz * 0.1f);
                        if (dice.Next() < 0.6f) { s.Box(0.5f, 1.3f, 0.06f, sh, x - 0.82f, y, zF + nz * 0.08f, nz * 0.35f); s.Box(0.5f, 1.3f, 0.06f, sh, x + 0.82f, y, zF + nz * 0.08f, -nz * 0.35f); }
                    }
            }

            void OnTheRoof(float cx, float cz, float w, float d, float top)
            {
                if (dice.Next() < 0.55f)
                {
                    var c = dice.Pick(new[] { Metal, Hex(0x2B2F36), Hex(0x3F6F8F) });
                    float x = cx + dice.Next(-w / 4f, w / 4f), z = cz + dice.Next(-d / 4f, d / 4f);
                    s.Cylinder(0.7f, 0.7f, 1.4f, c, x, top + 0.7f, z, 12);
                    s.Wall(x - 0.6f, x + 0.6f, z - 0.6f, z + 0.6f, top + 1.4f, top);
                }
                if (dice.Next() < 0.5f)
                {
                    float x = cx + dice.Next(-w / 5f, w / 5f), z = cz + dice.Next(-d / 5f, d / 5f);
                    s.Box(Mathf.Min(3f, w * 0.4f), 0.08f, 1.6f, Solar, x, top + 0.55f, z, 0f, -0.45f);
                    s.Box(0.08f, 0.5f, 0.08f, Metal, x, top + 0.25f, z);
                }
                if (dice.Next() < 0.3f)
                {
                    float x = cx + dice.Next(-w / 3f, w / 3f), z = cz + dice.Next(-d / 3f, d / 3f);
                    s.At(x, top + 0.55f, z, 0f, -0.9f).Paint(Metal).Tube(new Vector3(0f, 0f, 0f), new Vector3(0f, 0.16f, 0f), 0.10f, 0.42f, 12);
                    s.Box(0.06f, 0.6f, 0.06f, Metal, x, top + 0.3f, z);
                }
                if (dice.Next() < 0.35f)
                {
                    var c = dice.Pick(Walls);
                    float x = cx + dice.Next(-w / 4f, w / 4f), z = cz + dice.Next(-d / 4f, d / 4f);
                    s.Box(2f, 2.2f, 2f, c, x, top + 1.1f, z);
                    s.Wall(x - 1f, x + 1f, z - 1f, z + 1f, top + 2.2f, top);
                }
            }

            (float door, float zF) House(float x0, float x1, float z0, float z1, float nz, Plan p)
            {
                float w = x1 - x0, d = z1 - z0, cx = (x0 + x1) * 0.5f, cz = (z0 + z1) * 0.5f;
                int floors = p.floors > 0 ? p.floors : dice.Next() < 0.45f ? 1 : dice.Next() < 0.8f ? 2 : 3;
                float h = floors * 3.1f, zF = nz < 0f ? z0 : z1;
                var wall = p.wall ?? dice.Pick(Walls);
                if (p.hollow)
                {
                    // A room to walk into: four walls with a doorway on the street, a timber floor, and the upper floor sealed above it.
                    const float T = 0.3f, Way = 1.8f;
                    float dx = p.door.Value, zB = nz < 0f ? z1 : z0, fi = zF - nz * T * 0.5f, bi = zB + nz * T * 0.5f;
                    s.Box(w, h - 3.1f, d, wall, cx, 3.1f + (h - 3.1f) * 0.5f, cz); s.Wall(x0, x1, z0, z1, h, 3.1f);
                    s.Box(w, 3.1f, T, wall, cx, 1.55f, bi); s.Wall(x0, x1, zB, zB + nz * T, 3.1f);
                    s.Box(T, 3.1f, d, wall, x0 + T * 0.5f, 1.55f, cz); s.Wall(x0, x0 + T, z0, z1, 3.1f);
                    s.Box(T, 3.1f, d, wall, x1 - T * 0.5f, 1.55f, cz); s.Wall(x1 - T, x1, z0, z1, 3.1f);
                    float l = dx - Way * 0.5f - x0, r = x1 - (dx + Way * 0.5f);
                    s.Box(l, 3.1f, T, wall, x0 + l * 0.5f, 1.55f, fi); s.Wall(x0, dx - Way * 0.5f, zF, zF - nz * T, 3.1f);
                    s.Box(r, 3.1f, T, wall, x1 - r * 0.5f, 1.55f, fi); s.Wall(dx + Way * 0.5f, x1, zF, zF - nz * T, 3.1f);
                    s.Box(Way, 0.8f, T, wall, dx, 2.7f, fi); s.Wall(dx - Way * 0.5f, dx + Way * 0.5f, zF, zF - nz * T, 3.1f, 2.3f);
                    s.Wall(x0, x1, z0, z1, RoomFloor, -0.4f);
                    for (float x = x0 + T; x < x1 - T - 0.05f; x += 0.4f) s.Box(0.385f, 0.36f, d - 0.1f, Pen.Shade(Hex(0x5A3D26), m.Luck(0.84f, 1.14f)), Mathf.Min(x + 0.2f, x1 - T - 0.19f), RoomFloor - 0.18f, cz);
                }
                else { s.Box(w, h + 0.4f, d, wall, cx, h * 0.5f - 0.2f, cz); s.Wall(x0, x1, z0, z1, h, -0.4f); }

                // A parapet with a darker cap, and a plinth.
                var cap = Pen.Shade(wall, 0.82f);
                foreach (float z in new[] { z0 + 0.13f, z1 - 0.13f }) { s.Box(w + 0.1f, 0.6f, 0.26f, wall, cx, h + 0.3f, z); s.Box(w + 0.2f, 0.1f, 0.34f, cap, cx, h + 0.63f, z); s.Wall(x0, x1, z - 0.13f, z + 0.13f, h + 0.66f, h); }
                foreach (float x in new[] { x0 + 0.13f, x1 - 0.13f }) { s.Box(0.26f, 0.6f, d, wall, x, h + 0.3f, cz); s.Wall(x - 0.13f, x + 0.13f, z0, z1, h + 0.66f, h); }
                if (!p.hollow) s.Box(w + 0.06f, 0.35f, d + 0.06f, cap, cx, 0.17f, cz);
                if (floors > 1) s.Box(w + 0.04f, 0.12f, d + 0.04f, cap, cx, 3.1f, cz);

                float door = p.door ?? cx + dice.Next(-w / 4f, w / 4f);
                if (!p.hollow)
                {
                    s.Box(1.3f, 2.2f, 0.1f, Dark, door, 1.1f, zF + nz * 0.02f);
                    var leaf = new Color[6];
                    leaf[0] = Trim; Shutters.CopyTo(leaf, 1);
                    s.Box(1.2f, 2.1f, 0.08f, dice.Pick(leaf), door + nz * 0.25f, 1.05f, zF + nz * 0.2f, nz * 0.5f);
                }
                s.Box(1.6f, 0.14f, 0.3f, Trim, door, 2.28f, zF + nz * 0.12f);
                Facade(x0, x1, zF, nz, floors, door);
                for (int f = 0; f < floors; f++)
                    if (dice.Next() < 0.6f)
                    {
                        bool lit = dice.Next() < 0.3f;
                        float x = cx + dice.Next(-w / 3f, w / 3f), z = (nz < 0f ? z1 : z0) - nz * 0.03f;
                        s.Box(0.9f, 1.1f, 0.08f, Glass, x, 1.8f + f * 3.1f, z);
                        if (lit && !p.hollow) s.Lit(0.84f, 1.04f, x, 1.8f + f * 3.1f, z - nz * 0.055f, -nz);
                    }
                // An awning over the door.
                if (p.awning > 0f || dice.Next() < 0.35f)
                {
                    float aw = Mathf.Min(w - 0.6f, p.awning > 0f ? p.awning : dice.Next(3.4f, 6f)), az = zF + nz * 1.2f;
                    var cloth = dice.Pick(Cloth);
                    const int Bands = 6;
                    for (int i = 0; i < Bands; i++) s.Box(aw / Bands, 0.06f, 2.5f, (i & 1) == 0 ? cloth : Pen.Shade(cloth, 0.86f), door + aw * ((i + 0.5f) / Bands - 0.5f), 2.75f, az, 0f, nz * -0.32f);
                    foreach (float sx in new[] { -1f, 1f }) { s.Box(0.07f, 2.6f, 0.07f, Trim, door + sx * (aw * 0.5f - 0.1f), 1.3f, zF + nz * 2.3f); s.Wall(door + sx * (aw * 0.5f - 0.1f) - 0.1f, door + sx * (aw * 0.5f - 0.1f) + 0.1f, zF + nz * 2.2f, zF + nz * 2.4f, 2.5f); }
                }
                OnTheRoof(cx, cz, w, d, h);
                return (door, zF);
            }

            // Houses side by side whose fronts stand on one line, with alleys between them.
            void Row(float from, float to, float zF, float nz, float d0, float d1, Dictionary<int, Plan> special = null)
            {
                float x = from;
                for (int i = 0; x < to - 6f; i++)
                {
                    Plan p = special != null && special.TryGetValue(i, out var known) ? known : new Plan();
                    float w = Mathf.Min(to - x, p.w > 0f ? p.w : dice.Next(7f, 12f)), d = p.d > 0f ? p.d : dice.Next(d0, d1);
                    var (door, front) = House(x, x + w, nz < 0f ? zF : zF - d, nz < 0f ? zF + d : zF, nz, p);
                    if (p.sign != null) s.Board(p.sign, Mathf.Min(w - 1.5f, 6f), 0.9f, door, 3.25f + (p.floors > 1 ? 0f : -0.1f), front + nz * 0.16f, nz < 0f ? 0f : 180f);
                    p.built?.Invoke(door, x, x + w);
                    x += w + dice.Next(1.4f, 3.2f);
                }
            }

            Row(-178f, -138f, 8f, -1f, 8f, 12f, new Dictionary<int, Plan> { [0] = new Plan { w = 10f, d = 10f, floors = 2, wall = Walls[1], sign = "HARBOUR OFFICE" } });
            Row(-98f, -64f, 8f, -1f, 8f, 12f, new Dictionary<int, Plan> { [0] = new Plan { w = 12f, d = 11f, floors = 2, wall = Walls[2], sign = "THE SALT LANTERN", awning = 7f, hollow = true, door = RoomDoor, built = (_, __, ___) => SaltLantern(s) } });
            Row(-54f, -36f, 8f, -1f, 8f, 11f);
            Row(-178f, -138f, -8f, 1f, 8f, 12f, new Dictionary<int, Plan> { [1] = new Plan { w = 9f, d = 9f, floors = 1, wall = Walls[1], sign = "CLINIC" } });
            Row(-98f, -64f, -8f, 1f, 8f, 12f, new Dictionary<int, Plan>
            {
                [0] = new Plan
                {
                    w = 11f, d = 10f, floors = 1, wall = Walls[5], sign = "GENERAL SUPPLIES", awning = 7f,
                    built = (_, xa, __) =>
                    {
                        for (int k = 0; k < 4; k++) { s.Box(0.9f, 0.7f, 0.8f, Pen.Shade(Crate, 0.9f + 0.07f * (k & 1)), xa + 1f + k * 1.1f, 0.35f, -4.4f); s.Box(0.94f, 0.06f, 0.84f, Trim, xa + 1f + k * 1.1f, 0.68f, -4.4f); }
                        s.Wall(xa + 0.5f, xa + 5.2f, -4.9f, -3.9f, 0.7f);
                    }
                }
            });
            Row(-54f, -36f, -8f, 1f, 8f, 11f);
            foreach (float nz in new[] { -1f, 1f }) { float zF = nz < 0f ? 34f : -34f; Row(-178f, -100f, zF, nz, 9f, 14f); Row(-98f, -36f, zF, nz, 9f, 14f); }

            // ---- the east gate: two pillars, a lintel and the town's name, with a low wall to either side
            var gate = Walls[0];
            foreach (float k in new[] { -1f, 1f })
            {
                s.Box(1.6f, 6.2f, 1.6f, gate, Gate, 2.7f, k * 6.2f); s.Box(1.9f, 0.3f, 1.9f, Trim, Gate, 5.9f, k * 6.2f); s.Wall(Gate - 0.8f, Gate + 0.8f, k * 6.2f - 0.8f, k * 6.2f + 0.8f, 6f);
                s.Box(0.8f, 2.6f, 15f, gate, Gate, 0.9f, k * 14.5f); s.Box(0.95f, 0.14f, 15f, Hex(0xB5A080), Gate, 2.25f, k * 14.5f); s.Wall(Gate - 0.4f, Gate + 0.4f, k * 7f, k * 22f, 2.3f);
            }
            s.Box(1.2f, 1f, 14f, gate, Gate, 5.6f, 0f); s.Box(1.4f, 0.16f, 14.2f, Trim, Gate, 6.15f, 0f);
            foreach (float k in new[] { 1f, -1f }) s.Board("AD-NOSTRA", 9f, 1.25f, Gate + k * 0.66f, 4.55f, 0f, k * 90f);

            // ---- the market square: stalls, the old signal tower and a baobab
            for (int k = 0; k < 4; k++)
            {
                float x = -130f + k * 8f;
                const float Z = -16.5f;
                var cloth = Cloth[(k * 2 + 1) % Cloth.Length];
                for (int i = 0; i < 6; i++) s.Box(0.7f, 0.08f, 3.6f, (i & 1) == 0 ? cloth : Pen.Shade(cloth, 0.84f), x - 1.75f + i * 0.7f, 2.65f, Z, 0f, 0.12f);
                foreach (float sx in new[] { -2f, 2f }) foreach (float sz in new[] { -1.6f, 1.6f }) { s.Box(0.08f, 2.6f, 0.08f, Trim, x + sx, 1.3f, Z + sz); s.Wall(x + sx - 0.08f, x + sx + 0.08f, Z + sz - 0.08f, Z + sz + 0.08f, 2.5f); }
                s.Box(3.6f, 0.1f, 1.4f, Wood, x, 0.9f, Z + 0.9f); s.Box(3.4f, 0.85f, 0.1f, Wood, x, 0.45f, Z + 1.55f);
                for (int j = 0; j < 4; j++)
                {
                    var goods = dice.Pick(new[] { Hex(0xC9A24A), Hex(0xA8402E), Hex(0x5B7A4B), Hex(0xD98A3A) });
                    float bx = x - 1.3f + j * 0.85f;
                    s.Cylinder(0.3f, 0.24f, 0.24f, Pen.Shade(Crate, 1.1f), bx, 1.07f, Z + 0.9f, 10);
                    for (int g = 0; g < (plain ? 2 : 6); g++) { float a = g * 1.05f, r = g == 5 ? 0f : 0.15f; s.At(bx + Mathf.Cos(a) * r, 1.22f + (g == 5 ? 0.08f : 0f), Z + 0.9f + Mathf.Sin(a) * r).Paint(Pen.Shade(goods, 0.88f + 0.05f * g)).Dome(Vector3.zero, Vector3.one * 0.095f, -0.9f, 1f, 7, 3); }
                }
                s.Wall(x - 1.9f, x + 1.9f, Z + 0.2f, Z + 1.65f, 1f);
            }
            // The tower, older than anything else here.
            Color tower = Walls[3], ledge = Hex(0x8F7D60);
            s.Box(4.4f, 1.4f, 4.4f, ledge, -118f, 0.3f, 15f); s.Box(4f, 12f, 4f, tower, -118f, 6f, 15f); s.Wall(-120.2f, -115.8f, 12.8f, 17.2f, 12.2f);
            foreach (float sx in new[] { -1.7f, 1.7f }) foreach (float sz in new[] { -1.7f, 1.7f }) { s.Box(0.5f, 3f, 0.5f, tower, -118f + sx, 13.5f, 15f + sz); s.Wall(-118f + sx - 0.25f, -118f + sx + 0.25f, 15f + sz - 0.25f, 15f + sz + 0.25f, 15f, 12f); }
            s.Box(4.8f, 0.4f, 4.8f, ledge, -118f, 15.2f, 15f); s.Wall(-120.4f, -115.6f, 12.6f, 17.4f, 15.4f, 15f); s.Box(4.8f, 0.4f, 4.8f, ledge, -118f, 12f, 15f);
            s.Cylinder(0.06f, 0.06f, 4f, Metal, -118f, 17.4f, 15f, 6);
            for (int k = 0; k < 4; k++) { float a = k * Mathf.PI * 0.5f; s.Box(1.1f, 1.6f, 0.08f, Dark, -118f + Mathf.Sin(a) * 2.02f, 9.5f, 15f + Mathf.Cos(a) * 2.02f, a); }
            s.At(-118f, 19.5f, 15f).Shine(Hex(0xFF6B5E)).Dome(Vector3.zero, Vector3.one * 0.28f, -1f, 1f, 10, 6);
            // The baobab.
            s.Cylinder(1.5f, 2.1f, 7.2f, Bark, -131f, 3.4f, 15f, 12); s.Flat(); { var p = Spot(-131f, 0f, 15f); m.Drum(p.x, 0f, p.z, 2f, 7f); }
            for (int k = 0; k < 7; k++)
            {
                float a = k / 7f * Mathf.PI * 2f;
                s.Cylinder(0.25f, 0.45f, 3.4f, Bark, -131f + Mathf.Cos(a) * 1.3f, 8f, 15f + Mathf.Sin(a) * 1.3f, 6, Mathf.Sin(a) * 0.7f, -Mathf.Cos(a) * 0.7f);
                s.At(-131f + Mathf.Cos(a) * 3f, 9.6f, 15f + Mathf.Sin(a) * 3f).Paint(Pen.Shade(Leaf, 0.9f + 0.05f * (k % 4)));
                m.pen.Seed(k + 5).Boulder(Vector3.zero, new Vector3(3.3f, 1.5f, 3.3f), 0.14f, 0.12f);
            }

            // ---- the harbour: warehouses, containers and cranes
            foreach (float k in new[] { 1f, -1f })
            {
                float z0 = k * 26f, z1 = k * 46f, cz = (z0 + z1) * 0.5f;
                s.Box(18f, 6.4f, 20f, Hex(0xB8AD9A), -191f, 2.8f, cz); s.Wall(-200f, -182f, z0, z1, 6.6f);
                foreach (float r in new[] { 1f, -1f }) s.Box(18.8f, 0.14f, 10.8f, Metal, -191f, 6.9f, cz + r * 5f, 0f, r * 0.19f);
                foreach (float x in new[] { -199.9f, -182.1f }) { s.At(x, 6f, cz).Paint(Hex(0xB8AD9A)); m.pen.Block(new Vector3(-0.08f, 0f, -9.9f), new Vector3(-0.08f, 0f, 9.9f), new Vector3(0.08f, 0f, 9.9f), new Vector3(0.08f, 0f, -9.9f), new Vector3(-0.08f, 1.85f, -0.1f), new Vector3(-0.08f, 1.85f, 0.1f), new Vector3(0.08f, 1.85f, 0.1f), new Vector3(0.08f, 1.85f, -0.1f)); }
                s.Box(18.6f, 0.3f, 0.3f, Rust, -191f, 7.85f, cz);
                s.Box(0.1f, 4.4f, 6f, Rust, -181.98f, 2.2f, cz); s.Box(0.12f, 0.25f, 7f, Metal, -181.9f, 4.5f, cz);
                for (int i = 0; i < 6; i++) s.Box(0.06f, 4.3f, 0.08f, Pen.Shade(Rust, 0.75f), -181.91f, 2.2f, cz - 2.5f + i);
                for (int i = 0; i < 3; i++) s.Box(18.1f, 0.08f, 0.08f, Rust, -191f, 1.5f + i * 1.6f, k > 0f ? z0 - 0.02f : z0 + 0.02f);
                // Containers by the water.
                for (int i = 0; i < 10; i++)
                {
                    float x = -199f + i % 5 * 2.7f, z = k * (51f + i / 5 * 6.6f);
                    Container(s, dice.Pick(Boxes), x, 1.3f, z);
                    bool two = dice.Next() < 0.5f;
                    if (two) Container(s, dice.Pick(Boxes), x, 3.9f, z);
                    s.Wall(x - 1.3f, x + 1.3f, z - 3.1f, z + 3.1f, two ? 5.2f : 2.6f);
                }
                // A crane on the quay with its jib out over the water.
                float c2 = k * 22.5f;
                foreach (float dz in new[] { -1.4f, 1.4f }) { s.Box(0.7f, 20f, 0.7f, Crane, -201.5f, 10f, c2 + dz); s.Box(0.7f, 20f, 0.7f, Crane, -198.7f, 10f, c2 + dz); foreach (float x in new[] { -201.5f, -198.7f }) s.Wall(x - 0.35f, x + 0.35f, c2 + dz - 0.35f, c2 + dz + 0.35f, 20f); }
                for (float y = 3f; y < 20f; y += 4f) { s.Box(3.5f, 0.2f, 0.2f, Crane, -200.1f, y, c2 - 1.4f); s.Box(3.5f, 0.2f, 0.2f, Crane, -200.1f, y, c2 + 1.4f); }
                s.Box(4f, 2.4f, 4f, Crane, -200.1f, 21.2f, c2); s.Wall(-202.1f, -198.1f, c2 - 2f, c2 + 2f, 22.4f, 20f); s.Box(2.2f, 1.8f, 2f, Glass, -198.5f, 21.3f, c2);
                s.Box(26f, 0.9f, 1f, Crane, -212f, 22.8f, c2); s.Box(7f, 0.9f, 1f, Crane, -195f, 22.8f, c2); s.Box(2.4f, 2f, 2.4f, Hex(0x4A4E55), -192.6f, 22f, c2);
                s.Cylinder(0.04f, 0.04f, 14f, Dark, -220f, 15.6f, c2, 4); s.Box(1.2f, 0.5f, 0.8f, Crane, -220f, 8.4f, c2);
            }

            // ---- palms along the quay and around the square
            void Palm(float x, float z, float high, float lean)
            {
                const int N = 7;
                float px = x, py = 0f, pz = z;
                for (int k = 0; k < N; k++)
                {
                    float a = lean * k / N;
                    s.Cylinder(0.2f - k * 0.012f, 0.24f - k * 0.012f, high / N + 0.05f, PalmBark, px, py + high / N * 0.5f, pz, 7, 0f, a);
                    px -= Mathf.Sin(a) * high / N; py += Mathf.Cos(a) * high / N;
                }
                for (int k = 0; k < 9; k++)
                {
                    float a = k / 9f * Mathf.PI * 2f + dice.Next(0f, 0.3f);
                    Vector3 way = new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a)), side = new Vector3(way.z, 0f, -way.x) * 0.27f, top = Spot(px, py - 0.05f, pz), mid = top + way * 1.4f + Vector3.up * 0.16f, tip = top + way * 2.9f + Vector3.down * 0.95f;
                    s.Flat().Paint(Pen.Shade(Leaf, 0.9f + 0.06f * (k % 3)));
                    m.pen.Quad(top + side * 0.5f, mid + side, mid - side, top - side * 0.5f); m.pen.Triangle(mid + side, tip, mid - side);
                    m.pen.Quad(top - side * 0.5f, mid - side, mid + side, top + side * 0.5f); m.pen.Triangle(mid - side, tip, mid + side);
                }
                s.Wall(x - 0.3f, x + 0.3f, z - 0.3f, z + 0.3f, high * 0.8f);
            }
            foreach (float z in new[] { -20f, -11f, 11f, 20f }) Palm(-181.5f, z, dice.Next(6.5f, 8.5f), dice.Next(-0.25f, 0.25f));
            foreach (var (x, z) in new[] { (-135f, -8f), (-101f, -8f), (-101f, 9f), (-135f, 9f) }) Palm(x, z, dice.Next(6f, 8f), dice.Next(-0.2f, 0.2f));

            // ---- street lamps
            for (float x = -40f; x > -180f; x -= 12f)
            {
                if (x < -97f && x > -139f) continue;
                // Rounded the way the browser rounds.
                float z = Mathf.FloorToInt(x / 12f + 0.5f) % 2 != 0 ? 5.6f : -5.6f, to = Mathf.Sign(z);
                s.Cylinder(0.07f, 0.1f, 4.4f, Dark, x, 2.2f, z, 6); s.Box(0.06f, 0.06f, 0.9f, Dark, x, 4.35f, z - to * 0.4f); s.Box(0.32f, 0.12f, 0.32f, Dark, x, 4.3f, z - to * 0.8f);
                s.Light(x, 4.13f, z - to * 0.8f); s.Wall(x - 0.12f, x + 0.12f, z - 0.12f, z + 0.12f, 4.3f);
            }
            foreach (var (x, z) in new[] { (-136.5f, 21f), (-99.5f, 21f), (-136.5f, -21f), (-99.5f, -21f), (-184f, 22f), (-184f, -22f), (-207f, -3.9f), (-226f, 3.2f), (-243f, -2.7f), (-18f, 5.2f), (6f, -5.2f) })
            {
                s.Cylinder(0.07f, 0.1f, 4.4f, Dark, x, 2.2f, z, 6); s.Box(0.36f, 0.1f, 0.36f, Dark, x, 4.72f, z); s.Light(x, 4.55f, z); s.Wall(x - 0.12f, x + 0.12f, z - 0.12f, z + 0.12f, 4.4f);
            }

            // ---- fishing boats at the piers and a freighter out at anchor
            Boat(s, -216f, 8.2f, 9f, 0.05f, true, 0xE8DCC6); Boat(s, -233f, 7.6f, 7f, -0.08f, true, 0x2F5F8F); Boat(s, -222f, -35.4f, 10f, 0.1f, true, 0x8F3A2A); Boat(s, -214f, 20f, 6f, 3.1f, false, 0xD9C4A0); Boat(s, -242.5f, 7.9f, 6.5f, 0.12f, false, 0x2F5F8F);
            Freighter(s);
            foreach (float dz in new[] { -1.3f, 1.3f }) s.Cylinder(0.08f, 0.08f, 3f, Dark, -205.4f, 1.5f, -5.4f + dz, 6);
            s.Board("FERRY . ANTARCTICA", 3.4f, 0.7f, -205.3f, 2.6f, -5.4f, 90f, 0xB3202A, 0xFFFFFF); s.Wall(-205.6f, -205.2f, -7.1f, -3.7f, 2.9f);

            Homestead(s);

            // ---- people without a name
            s.Flat();
            foreach (var (x, z, roam) in new[] { (-118f, -4f, 9f), (-150f, 0f, 3.2f), (-75f, 0f, 3.2f), (-192f, 4f, 8f), (-59f, 24f, 4f), (-59f, -24f, 4f), (-140f, 27f, 3f) }) m.Haunt(x + East, -z, roam);
        }

        static void Container(Site s, Color c, float x, float y, float z)
        {
            s.Box(2.5f, 2.6f, 6.2f, c, x, y, z);
            if (s.m.plain) return;
            var rib = Pen.Shade(c, 0.74f);
            for (float k = -2.6f; k <= 2.7f; k += 0.65f) foreach (float e in new[] { -1.26f, 1.26f }) s.Box(0.05f, 2.3f, 0.18f, rib, x + e, y, z + k);
        }

        // ------------------------------------------------------------ boats

        static void Boat(Site s, float x, float z, float length, float turn, bool sail, int paint)
        {
            float c = Mathf.Cos(turn), n = Mathf.Sin(turn);
            Vector3 At(float px, float py, float pz) => new Vector3(x + px * c + pz * n, Sea + py, z - px * n + pz * c);
            void Box(float w, float h, float d, Color colour, float px, float py, float pz, float rx = 0f) { var p = At(px, py, pz); s.Box(w, h, d, colour, p.x, p.y, p.z, turn, rx); }
            var hull = Hex(paint);
            float half = length * 0.15f;
            Box(half * 2f, 1f, length * 0.7f, hull, 0f, 0.3f, -length * 0.05f);
            // The bow comes to a point.
            var tip = At(0f, 0.3f, length * 0.30f);
            s.At(tip.x, tip.y, tip.z, turn).Paint(hull).Block(new Vector3(-half, -0.5f, 0f), new Vector3(-0.02f, -0.5f, -length * 0.24f), new Vector3(0.02f, -0.5f, -length * 0.24f), new Vector3(half, -0.5f, 0f), new Vector3(-half, 0.5f, 0f), new Vector3(-0.02f, 0.62f, -length * 0.27f), new Vector3(0.02f, 0.62f, -length * 0.27f), new Vector3(half, 0.5f, 0f));
            Box(half * 2f + 0.08f, 0.12f, length * 0.7f + 0.05f, Wood, 0f, 0.82f, -length * 0.05f);
            Box(length * 0.22f, 0.7f, length * 0.2f, Hex(0xE2CFB0), 0f, 1.2f, -length * 0.28f);
            Box(length * 0.225f, 0.3f, length * 0.12f, Glass, 0f, 1.28f, -length * 0.28f);
            if (sail)
            {
                var foot = At(0f, 0.8f, length * 0.08f);
                s.Cylinder(0.07f, 0.09f, length * 0.8f, Wood, foot.x, foot.y + length * 0.4f, foot.z, 6);
                Box(0.25f, 0.25f, length * 0.55f, Hex(0xE8E2D0), 0f, length * 0.55f, length * 0.1f, -0.35f);
                Box(0.06f, 0.06f, length * 0.5f, Wood, 0f, length * 0.52f, length * 0.1f, -0.35f);
            }
            s.Wall(x - half, x + half, z - length * 0.4f, z + length * 0.4f, Sea + 0.88f, Sea - 0.2f);
        }

        static void Freighter(Site s)
        {
            const float X = -318f, Z = 55f, Turn = 0.35f;
            float c = Mathf.Cos(Turn), n = Mathf.Sin(Turn);
            void Box(float w, float h, float d, Color colour, float px, float py, float pz) => s.Box(w, h, d, colour, X + px * c + pz * n, Sea - 1f + py, Z - px * n + pz * c, Turn);
            var hull = Hex(0x3B4450);
            Box(16f, 7f, 90f, hull, 0f, 1.5f, 0f); Box(8.8f, 7f, 12f, hull, 0f, 1.5f, 49f); Box(16.1f, 0.8f, 90.1f, Hex(0x8F3A2A), 0f, -0.4f, 0f); Box(13f, 9f, 8f, Hex(0xD8D6D0), 0f, 9.5f, -36f); Box(13.1f, 1.2f, 8.1f, Glass, 0f, 12f, -36f); Box(2.6f, 5f, 2.6f, Hex(0xB3202A), 0f, 16f, -37.5f);
            for (int k = 0; k < 18; k++) Box(2.5f, 2.6f, 6f, Boxes[k * 5 % Boxes.Length], -5f + k % 5 * 2.6f, 6.3f + k / 9 * 2.6f, -20f + k / 5 % 6 * 7f);
        }

        // ------------------------------------------------------------ The Salt Lantern

        /// <summary>The bar along the back wall, three tables, hanging lamps, and Daniel's cart outside by the door.</summary>
        static void SaltLantern(Site s)
        {
            Color wood = Hex(0x6B4527), dark = Hex(0x2A1D12), brass = Hex(0xB8893A);
            const float Bar = RoomBack - 1.9f;
            s.Box(6.2f, 1.1f, 0.8f, wood, -94.2f, 0.55f, Bar); s.Box(6.4f, 0.08f, 1f, dark, -94.2f, 1.14f, Bar); s.Wall(-97.4f, -91f, Bar - 0.5f, Bar + 0.5f, 1.18f);
            for (float x = -96.9f; x < -91.4f; x += 0.9f) s.Box(0.7f, 0.7f, 0.04f, Pen.Shade(wood, 1.2f), x + 0.2f, 0.58f, Bar - 0.41f);
            s.Cylinder(0.03f, 0.03f, 6f, brass, -94.2f, 0.18f, Bar - 0.56f, 6, 0f, Mathf.PI * 0.5f);
            foreach (float y in new[] { 1.35f, 1.95f }) s.Box(6f, 0.06f, 0.32f, wood, -94.2f, y, RoomBack - 0.2f);
            var bottles = new[] { Hex(0x3A6B3A), Hex(0x7A2A1A), Hex(0xC9A24A), Hex(0x2B4A6B), Hex(0xE8DCC6) };
            foreach (float y in new[] { 1.38f, 1.98f })
                for (float x = -97f; x < -91.4f; x += s.m.plain ? 0.64f : 0.32f)
                {
                    float tall = 0.3f * (0.8f + Mathf.Abs(Mathf.Sin(x * 9f)) * 0.5f);
                    var c = bottles[(int)Mathf.Abs(x * 7f + y * 3f) % bottles.Length];
                    s.Cylinder(0.05f, 0.05f, tall * 0.7f, c, x, y + tall * 0.35f, RoomBack - 0.2f, 6); s.Cylinder(0.018f, 0.025f, tall * 0.35f, c, x, y + tall * 0.87f, RoomBack - 0.2f, 5);
                }
            for (float x = -96.8f; x < -91.4f; x += 1.2f) { s.Cylinder(0.18f, 0.18f, 0.06f, dark, x, 0.76f, Bar - 0.95f, 10); s.Cylinder(0.04f, 0.04f, 0.72f, brass, x, 0.38f, Bar - 0.95f, 6); }
            foreach (var table in Tables)
            {
                float x = table.x, z = table.y;
                s.Cylinder(0.6f, 0.6f, 0.06f, wood, x, 0.76f, z, 14); s.Cylinder(0.07f, 0.1f, 0.74f, dark, x, 0.37f, z, 8); s.Wall(x - 0.5f, x + 0.5f, z - 0.5f, z + 0.5f, 0.79f);
                foreach (float a in new[] { 0.7f, 2.6f, 4.4f }) { s.Cylinder(0.05f, 0.045f, 0.13f, brass, x + Mathf.Cos(a) * 0.32f, 0.855f, z + Mathf.Sin(a) * 0.32f, 8); }
                for (int k = 0; k < 3; k++)
                {
                    float a = k * 2.1f + 0.4f, px = x + Mathf.Cos(a) * 0.95f, pz = z + Mathf.Sin(a) * 0.95f;
                    s.Box(0.42f, 0.06f, 0.42f, wood, px, 0.46f, pz, -a); s.Box(0.05f, 0.5f, 0.42f, wood, x + Mathf.Cos(a) * 1.15f, 0.74f, z + Mathf.Sin(a) * 1.15f, -a);
                    foreach (float e in new[] { -0.17f, 0.17f }) foreach (float f in new[] { -0.17f, 0.17f }) s.Box(0.04f, 0.44f, 0.04f, dark, px + e * Mathf.Cos(a) - f * Mathf.Sin(a), 0.24f, pz + e * Mathf.Sin(a) + f * Mathf.Cos(a), -a);
                }
            }
            foreach (var (x, z) in new[] { (-95f, 12.5f), (-89.5f, 12f), (-94f, RoomBack - 2f) }) Hanging(s, x, z);
            // Beams, and what somebody has nailed to the walls.
            for (float z = RoomFront + 1f; z < RoomBack; z += 2.1f) s.Box(RoomEast - RoomWest, 0.18f, 0.16f, dark, (RoomWest + RoomEast) * 0.5f, 3.0f, z);
            foreach (float y in new[] { 0.9f }) { s.Box(0.05f, 0.1f, RoomBack - RoomFront, dark, RoomWest + 0.03f, y, 13.5f); s.Box(0.05f, 0.1f, RoomBack - RoomFront, dark, RoomEast - 0.03f, y, 13.5f); }
            s.Box(0.06f, 0.9f, 1.5f, Hex(0x2F4F6F), RoomEast - 0.04f, 1.8f, 13.6f); s.Box(0.08f, 1.02f, 0.06f, brass, RoomEast - 0.04f, 1.8f, 12.83f); s.Box(0.08f, 1.02f, 0.06f, brass, RoomEast - 0.04f, 1.8f, 14.37f);
            s.At(RoomWest + 0.07f, 1.9f, 12.4f, 0f, 0f, Mathf.PI * 0.5f).Paint(Hex(0xE8DCC6)).Ring(Vector3.zero, 0.24f, 0.38f, 0.09f, 18);

            // Daniel's cart, where he left it: seed, and a tin of formula.
            Color plank = Hex(0x7A5A3A);
            const float X = -96.9f, Z = 6.5f, Turn = 0.15f;
            float c0 = Mathf.Cos(Turn), n0 = Mathf.Sin(Turn);
            (float x, float z) Cart(float px, float pz) => (X + px * c0 + pz * n0, Z - px * n0 + pz * c0);
            void Part(float w, float h, float d, Color c, float px, float py, float pz, float rz = 0f) { var (x, z) = Cart(px, pz); s.Box(w, h, d, c, x, py, z, Turn, 0f, rz); }
            Part(2.2f, 0.12f, 1.2f, plank, 0f, 0.72f, 0f);
            foreach (float e in new[] { -0.6f, 0.6f }) Part(2.2f, 0.35f, 0.06f, Pen.Shade(plank, 1.1f), 0f, 0.95f, e);
            foreach (float e in new[] { -0.68f, 0.68f }) { var (x, z) = Cart(0.2f, e); s.At(x, 0.45f, z, Turn, 0f, 0f).Paint(dark).Tube(new Vector3(0f, 0f, -0.04f), new Vector3(0f, 0f, 0.04f), 0.45f, 0.45f, 14); s.At(x, 0.45f, z, Turn).Paint(brass).Tube(new Vector3(0f, 0f, -0.06f), new Vector3(0f, 0f, 0.06f), 0.08f, 0.08f, 8); }
            foreach (float e in new[] { -0.4f, 0.4f }) Part(1.3f, 0.06f, 0.06f, plank, 1.65f, 0.78f, e, -0.15f);
            for (int k = 0; k < 3; k++) { var (x, z) = Cart(-0.6f + k * 0.55f, (k % 2 - 0.5f) * 0.4f); s.At(x, 1f, z).Paint(Pen.Shade(Hex(0xC9B48A), 0.92f + 0.06f * k)).Dome(Vector3.zero, new Vector3(0.28f, 0.2f, 0.28f), -0.95f, 1f, 10, 5); }
            { var (x, z) = Cart(0.75f, 0.2f); s.Cylinder(0.1f, 0.1f, 0.2f, Hex(0xD8D8D8), x, 0.88f, z, 10); s.Cylinder(0.102f, 0.102f, 0.09f, Hex(0x8FB6D8), x, 0.88f, z, 10); }
            s.Wall(X - 1.15f, X + 1.15f, Z - 0.7f, Z + 0.7f, 1.1f);
        }

        static void Hanging(Site s, float x, float z)
        {
            s.Cylinder(0.01f, 0.01f, 0.5f, Dark, x, 2.85f, z, 4); s.Cylinder(0.06f, 0.24f, 0.16f, Hex(0x3A2A1C), x, 2.62f, z, 12);
            s.At(x, 2.52f, z).Shine(Hex(0xFFC27A)).Dome(Vector3.zero, Vector3.one * 0.085f, -1f, 1f, 10, 6);
        }

        public static readonly Vector2[] Tables = { new Vector2(-95.6f, 11.2f), new Vector2(-95.2f, 13.9f), new Vector2(-88.2f, 10.2f) };

        /// <summary>Where the lamps of the cantina hang, for the real lights that are only there while somebody is near.</summary>
        public static readonly Vector3[] Hung = { new Vector3(-95f, 2.35f, 12.5f), new Vector3(-89.5f, 2.35f, 12f), new Vector3(-94f, 2.35f, 16f), new Vector3(-88.6f, 2.35f, 16.6f) };

        // ------------------------------------------------------------ Orion's house

        /// <summary>The long low house of the browser game, with its porch turned to the road, a tank for the rain, and a bench.</summary>
        static void Homestead(Site s)
        {
            Color wall = Hex(0xB98A5A), trim = Hex(0x7A4F30), roof = Hex(0x8C6A44);
            float x = Home.x, z = Home.y, front = z - 3.1f;
            s.Flat(); { var p = Spot(x, 0f, z); s.m.Keep(20f, 14f, p.x, p.z); }
            s.Ground(20f, 9f, Hex(0xA98A5C), x, z - 2f, 0.045f);
            s.Box(14f, 3.6f, 6.2f, wall, x, 1.4f, z); s.Wall(x - 7f, x + 7f, z - 3.1f, z + 3.1f, 3.3f);
            s.Box(14.1f, 0.35f, 6.3f, Pen.Shade(wall, 0.8f), x, 0.17f, z);
            s.Box(15f, 0.25f, 7.4f, roof, x, 3.45f, z, 0f, 0.04f); for (float k = -7.2f; k < 7.4f; k += 0.9f) s.Box(0.07f, 0.05f, 7.4f, Pen.Shade(roof, 0.8f), x + k, 3.6f, z, 0f, 0.04f);
            s.Box(1.3f, 2.2f, 0.14f, trim, x + 2.4f, 1.1f, front); s.Box(1.5f, 0.1f, 0.2f, Pen.Shade(trim, 0.8f), x + 2.4f, 2.26f, front);
            foreach (float k in new[] { -4.6f, -1.2f, 5.6f }) { s.Box(1.4f, 1f, 0.1f, Glass, x + k, 1.75f, front); s.Lit(1.3f, 0.9f, x + k, 1.75f, front - 0.065f, -1f); s.Box(1.6f, 0.1f, 0.2f, trim, x + k, 1.2f, front - 0.04f); s.Box(0.06f, 1f, 0.05f, trim, x + k, 1.75f, front - 0.09f); }
            foreach (float k in new[] { -4f, 0f, 4f }) s.Box(1.4f, 1f, 0.1f, Glass, x + k, 1.9f, z + 3.12f);
            // The porch.
            s.Box(9f, 0.12f, 3.0f, roof, x + 0.6f, 2.72f, front - 1.5f, 0f, -0.05f);
            foreach (float k in new[] { -4.2f, 4.9f }) { s.Cylinder(0.08f, 0.08f, 2.7f, trim, x + k, 1.35f, front - 2.85f, 6); s.Wall(x + k - 0.1f, x + k + 0.1f, front - 2.95f, front - 2.75f, 2.7f); }
            { var p = Spot(x - 2.4f, 0f, front - 0.7f); s.Flat(); s.m.Bench(p.x, p.z, 180f); }
            s.Box(0.55f, 0.5f, 0.55f, trim, x - 0.9f, 0.25f, front - 0.7f); s.Cylinder(0.05f, 0.045f, 0.12f, Hex(0xE8DCC6), x - 0.9f, 0.56f, front - 0.7f, 8);
            // A tank for the rain, firewood, and a lamp by the door.
            s.Cylinder(1f, 1f, 2f, Hex(0x6F7A80), x - 8.4f, 1f, z - 0.6f, 14); s.Flat(); { var p = Spot(x - 8.4f, 0f, z - 0.6f); s.m.Drum(p.x, 0f, p.z, 1f, 2f); }
            for (int row = 0; row < 3; row++) for (int i = 0; i < 6 - row; i++) s.Cylinder(0.125f, 0.125f, 1f, Pen.Shade(trim, 0.8f + 0.09f * ((i + row) % 4)), x + 7.6f, 0.13f + row * 0.23f, z - 1.6f + i * 0.27f + row * 0.13f, 7, 0f, Mathf.PI * 0.5f);
            s.Wall(x + 7.1f, x + 8.1f, z - 1.8f, z, 0.65f);
            s.Light(x + 3.5f, 2.2f, front - 0.25f);
            // Trees that keep the wind off, and the ones along the road.
            s.Flat();
            foreach (var (tx, tz, size) in new[] { (x - 11f, z + 5f, 1.3f), (x + 12f, z + 2f, 1.15f), (-12f, -10f, 1.1f), (4f, -13f, 1.3f), (38f, -9f, 0.95f), (52f, 8f, 1.2f), (66f, -11f, 1.05f), (-20f, 12f, 1f) })
            {
                var p = Spot(tx, 0f, tz);
                s.m.Go(p.x, p.z);
                Harbours.Acacia(s.m, 0f, 0f, size);
            }
        }
    }
}
