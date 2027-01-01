using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// One floor inside Olympus Mons: which way it goes, where its walls are, and what stands in it. The same floor is always the same. The
    /// last one is no maze but a short hall and the round chamber with the throne. How it is drawn is in CavernView.cs.
    /// </summary>
    public partial class Cavern
    {
        /// <summary>Cells to a side, metres to a cell, and rooms to a side.</summary>
        public const int Side = 16, Across = 4;
        public const float Cell = 6f;

        public class Room
        {
            public int x, z;
            /// <summary>How many rooms it lies behind the stairs, or behind the way for those beside it.</summary>
            public int far;
            public bool aside;
            public Vector3 Middle => new Vector3((x * 4 + 1.5f) * Cell, 0f, (z * 4 + 1.5f) * Cell);
        }

        /// <summary>Something that gives light: where, how bright, how far, and whether it flickers.</summary>
        public struct Glow { public Vector3 at; public Color colour; public float bright, reach; public bool fire; }
        /// <summary>Something to walk around.</summary>
        public struct Thing { public Vector3 at; public float wide; public int kind; }
        public const int Pool = 0, Pillar = 1, Glass = 2, Basin = 3, Crates = 4, Bunk = 5, Rack = 6, Reactor = 7, Desk = 8;

        public readonly int floor;
        public readonly Olympus.Storey look;
        public readonly bool throne;
        /// <summary>Not the mountain at all, but what was melted into the ice below the research station.</summary>
        public readonly bool deep;
        /// <summary>One of the decks of the Cygnus Terra Imperius, or her bridge (Cygnus.cs).</summary>
        public readonly bool aboard;
        /// <summary>One of the bases under the open sky (Bastion.cs), and which.</summary>
        public readonly bool camp;
        public readonly Bastion bastion;
        public readonly List<Room> rooms = new List<Room>(), path = new List<Room>();
        public readonly List<Glow> glows = new List<Glow>();
        public readonly List<Thing> things = new List<Thing>();
        /// <summary>Torches on the walls, and the way they stick out.</summary>
        public readonly List<(Vector3 at, Vector3 way)> torches = new List<(Vector3, Vector3)>();
        /// <summary>The arch they came in by, the one that leads on, and the way each of them looks.</summary>
        public Vector3 down, downWay, up, upWay;
        public Vector3? spring, cache;
        readonly bool[,] open = new bool[Side, Side];

        // The chamber: the hall runs north along x 0 and opens into it
        public const float HallWide = 7.5f, HallLong = 32f, Arena = 28f, Walk = 23.6f;
        public static readonly Vector3 Centre = new Vector3(0f, 0f, 58f), Gate = new Vector3(0f, 0f, 29f), Seat = new Vector3(0f, 0f, 77.5f);
        /// <summary>The curtain of fire is closed: nobody goes in, and nobody comes out.</summary>
        public bool shut;

        public Cavern(int floor)
        {
            this.floor = floor;
            deep = floor == Crypt.Floor;
            bastion = Bastion.Of(floor);
            camp = bastion != null;
            house = floor == Commons.Floor;
            hold = floor == Gaol.Floor;
            tower = CaraxTower.Of(floor);
            nest = floor >= Outpost.Dock && tower < 0;
            pinnacle = floor == Pinnacle.Floor || tower >= 0;
            dock = floor == Outpost.Dock;
            aboard = floor > Crypt.Floor && !camp && !house && !hold && !nest && !pinnacle;
            look = tower >= 0 ? CaraxTower.Look(floor) : nest ? Outpost.Of(floor) : camp ? bastion.look : house ? Commons.Look : hold ? Gaol.Look : pinnacle ? Pinnacle.Look : aboard ? Cygnus.Of(floor) : deep ? Crypt.Look : Olympus.Of(floor);
            throne = camp || house || hold || dock || pinnacle || floor == Outpost.Heart || floor is Olympus.Floors or Crypt.Floor or Cygnus.Bridge;
            var luck = new System.Random(9100 + floor * 7919);
            if (house) Sits(); else if (hold) Hides(); else if (dock) Moors(); else if (throne) Chamber(); else if (aboard) Berths(luck); else Maze(luck);
        }

        /// <summary>Anything on Xonexi Station, and the deck of it on which nobody fights (Outpost.cs).</summary>
        public readonly bool nest, dock;
        /// <summary>The hall at the top of the needle of Ulmira (Pinnacle.cs).</summary>
        public readonly bool pinnacle;
        /// <summary>On Carax: 0 for the avenue, 1 to 5 for the floors of the Bastion (CaraxTower.cs), and -1 for everywhere else. They count as the hall of the needle as well.</summary>
        public readonly int tower;
        /// <summary>Not cut out of rock, but drawn by whoever knows the place.</summary>
        public bool Bare => house || hold || dock || tower == 0;
        void Moors()
        {
            down = Outpost.Pallet; downWay = Vector3.back;
            up = Outpost.Membrane; upWay = Vector3.back;
            Outpost.Lights(glows);
        }

        /// <summary>The hold under Ulmira.</summary>
        public readonly bool hold;
        void Hides()
        {
            down = up = Gaol.Gate;
            downWay = upWay = Vector3.forward;
            var violet = new Color(0.62f, 0.34f, 1f);
            foreach (float z in new[] { 9f, 22f, 38f, 52f }) foreach (float s in new[] { -1f, 1f }) glows.Add(new Glow { at = new Vector3(s * 14.6f, 4.2f, z), colour = look.vein, bright = 3.2f, reach = 17f });
            glows.Add(new Glow { at = new Vector3(0f, 6.8f, 16f), colour = violet, bright = 3.0f, reach = 22f });
            glows.Add(new Glow { at = new Vector3(0f, 6.8f, 42f), colour = violet, bright = 3.0f, reach = 22f });
            // On what they came for
            glows.Add(new Glow { at = Gaol.Stand + new Vector3(0f, 4.0f, -0.6f), colour = look.lamp, bright = 4.6f, reach = 11f });
            glows.Add(new Glow { at = new Vector3(-15f, 3.6f, 55.6f), colour = new Color(1f, 0.82f, 0.62f), bright = 2.4f, reach = 10f });
        }

        // ------------------------------------------------------------ which way it goes

        void Maze(System.Random luck)
        {
            int long_ = nest ? 5 + Outpost.Depth(floor) / 2 : Mathf.Min(10, 5 + (floor + 1) / 2);
            bool Go(int x, int z, HashSet<(int, int)> been)
            {
                path.Add(new Room { x = x, z = z, far = path.Count });
                been.Add((x, z));
                if (path.Count == long_) return true;
                // Mostly on towards the heart of the mountain
                var ways = new List<(int x, int z, double wish)>();
                foreach (var (dx, dz, much) in new[] { (0, 1, 1.0), (1, 0, 1.25), (-1, 0, 1.25), (0, -1, 0.35) })
                    if (x + dx >= 0 && x + dx < Across && z + dz >= 0 && z + dz < Across && !been.Contains((x + dx, z + dz))) ways.Add((x + dx, z + dz, luck.NextDouble() * much));
                ways.Sort((a, b) => b.wish.CompareTo(a.wish));
                foreach (var w in ways) if (Go(w.x, w.z, been)) return true;
                path.RemoveAt(path.Count - 1);
                been.Remove((x, z));
                return false;
            }
            Go(luck.Next(Across), 0, new HashSet<(int, int)>());
            rooms.AddRange(path);
            for (int i = 0; i < path.Count; i++) { Dig(path[i]); if (i > 0) Join(path[i - 1], path[i]); }
            Room beside = null;
            for (int i = 0; i < path.Count - 1; i++)
            {
                if (luck.NextDouble() > 0.55 && !(i == path.Count - 2 && beside == null)) continue;
                foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int x = path[i].x + dx, z = path[i].z + dz;
                    if (x < 0 || z < 0 || x >= Across || z >= Across || rooms.Exists(r => r.x == x && r.z == z)) continue;
                    beside = new Room { x = x, z = z, far = i, aside = true };
                    rooms.Add(beside);
                    Dig(beside);
                    Join(path[i], beside);
                    break;
                }
            }
            (down, downWay) = Arch(path[0]);
            (up, upWay) = Arch(path[path.Count - 1]);

            // The spring lies half way; what somebody left behind lies off it
            var half = path[path.Count / 2];
            spring = half.Middle;
            Put(spring.Value, 1.5f, Basin);
            glows.Add(new Glow { at = spring.Value + new Vector3(0f, 1.1f, 0f), colour = new Color(0.36f, 0.86f, 1f), bright = 3.2f, reach = 13f });
            var off = rooms.FindAll(r => r.aside);
            if (off.Count > 0) cache = off[off.Count - 1].Middle;

            foreach (var r in rooms)
            {
                var m = r.Middle;
                bool plain = r == path[0] || r == path[path.Count - 1] || r == half;
                // A pool in the middle, or pillars in the corners
                if (!plain && !(cache is Vector3 c && (c - m).sqrMagnitude < 1f) && luck.NextDouble() < look.pools)
                {
                    float wide = 1.7f + 1.1f * (float)luck.NextDouble();
                    Put(m, wide, Pool);
                    glows.Add(new Glow { at = m + new Vector3(0f, 0.8f, 0f), colour = look.vein, bright = 3.4f * look.light, reach = 14f });
                }
                if (r != path[0] && luck.NextDouble() < look.pillars)
                    foreach (var (dx, dz) in new[] { (-1, -1), (-1, 1), (1, 1), (1, -1) })
                        if (luck.NextDouble() < 0.8) Put(m + new Vector3(dx * 4.6f, 0f, dz * 4.6f), 0.62f + 0.3f * (float)luck.NextDouble(), Pillar);
                int plants = Mathf.RoundToInt(look.glass * 4f * (float)luck.NextDouble() + look.glass);
                for (int i = 0; i < plants; i++)
                {
                    // Against a wall, and never before a corridor
                    int side = luck.Next(4);
                    float along = (luck.NextDouble() < 0.5 ? -1f : 1f) * Mathf.Lerp(4.4f, 7f, (float)luck.NextDouble());
                    var at = m + (side switch { 0 => new Vector3(along, 0f, 7.6f), 1 => new Vector3(along, 0f, -7.6f), 2 => new Vector3(7.6f, 0f, along), _ => new Vector3(-7.6f, 0f, along) });
                    if (things.Exists(t => (t.at - at).magnitude < 2f) || (at - down).magnitude < 4f || (at - up).magnitude < 4f) continue;
                    Put(at, 0.7f, Glass);
                    glows.Add(new Glow { at = at + new Vector3(0f, 1.2f, 0f), colour = Color.Lerp(look.vein, look.growth, 0.4f), bright = 0.9f * look.light, reach = 7f });
                }
                Torches(r, luck);
            }
            glows.Add(new Glow { at = up + upWay * 1.6f + new Vector3(0f, 2.4f, 0f), colour = new Color(1f, 0.55f, 0.22f), bright = 2.4f, reach = 11f });
            glows.Add(new Glow { at = down + downWay * 1.4f + new Vector3(0f, 2.4f, 0f), colour = new Color(0.86f, 0.74f, 0.62f), bright = 1.6f, reach = 10f });
        }

        void Put(Vector3 at, float wide, int kind) => things.Add(new Thing { at = at, wide = wide, kind = kind });

        void Dig(Room r) { for (int i = 0; i < 3; i++) for (int k = 0; k < 3; k++) open[r.x * 4 + i, r.z * 4 + k] = true; }
        void Join(Room a, Room b) => open[Mathf.Min(a.x, b.x) * 4 + (a.x == b.x ? 1 : 3), Mathf.Min(a.z, b.z) * 4 + (a.z == b.z ? 1 : 3)] = true;

        bool Leads(Room r, int dx, int dz) => Open(r.x * 4 + 1 + dx * 2, r.z * 4 + 1 + dz * 2);

        /// <summary>In a wall of that room without a corridor: the far one if it can be.</summary>
        (Vector3 at, Vector3 way) Arch(Room r)
        {
            foreach (var (dx, dz) in r == path[0] ? new[] { (0, -1), (-1, 0), (1, 0), (0, 1) } : new[] { (0, 1), (1, 0), (-1, 0), (0, -1) })
                if (!Leads(r, dx, dz)) return (r.Middle + new Vector3(dx, 0f, dz) * 8.7f, new Vector3(-dx, 0f, -dz));
            return (r.Middle, Vector3.back);
        }

        void Torches(Room r, System.Random luck)
        {
            foreach (var (dx, dz) in new[] { (0, 1), (1, 0), (0, -1), (-1, 0) })
            {
                var way = new Vector3(-dx, 0f, -dz);
                var wall = r.Middle - way * 8.45f;
                var along = new Vector3(dz, 0f, dx);
                bool leads = Leads(r, dx, dz), arch = (wall - up).magnitude < 3f || (wall - down).magnitude < 3f;
                // On both sides of a corridor or an arch there is one now and then; on a bare wall one in the middle
                if (leads || arch) { if (luck.NextDouble() < 0.45) Torch(wall + along * ((luck.NextDouble() < 0.5 ? -1f : 1f) * 4.6f), way); }
                else if (luck.NextDouble() < 0.7) Torch(wall, way);
            }
        }

        void Torch(Vector3 at, Vector3 way)
        {
            torches.Add((at + new Vector3(0f, 2.35f, 0f), way));
            glows.Add(new Glow { at = at + way * (camp ? -0.1f : 0.75f) + new Vector3(0f, 2.9f, 0f), colour = look.lamp, bright = 2.6f * look.light, reach = 14f, fire = !aboard && !nest });
        }

        // ------------------------------------------------------------ a deck of the Cygnus

        /// <summary>One wide corridor from the lift they came by to the lift that leads on, with bays on both sides. What stands in those is up to the deck.</summary>
        void Berths(System.Random luck)
        {
            int deck = Cygnus.Deck(floor);
            for (int z = 0; z < Across; z++) path.Add(new Room { x = 1, z = z, far = z });
            foreach (var r in path) Dig(r);
            for (int z = 3; z < 15; z += 4) for (int x = 4; x < 7; x++) open[x, z] = true;
            rooms.AddRange(path);
            // Every deck leaves out others of the eight bays
            for (int i = 0; i < 8; i++)
            {
                int z = i / 2;
                if (i == (deck * 3 + 1) % 8 || i == (deck * 5 + 2) % 8) continue;
                var bay = new Room { x = i % 2 * 2, z = z, far = z, aside = true };
                rooms.Add(bay);
                Dig(bay);
                Join(path[z], bay);
            }
            (down, downWay) = Arch(path[0]);
            (up, upWay) = Arch(path[path.Count - 1]);

            // Somewhere to be patched up, and somewhere with something worth taking, never in the same bay
            var bays = rooms.FindAll(r => r.aside);
            var sick = bays[bays.Count / 2];
            spring = sick.Middle;
            Put(spring.Value, 1.0f, Basin);
            glows.Add(new Glow { at = spring.Value + new Vector3(0f, 1.6f, 0f), colour = new Color(0.36f, 1f, 0.86f), bright = 3.2f, reach = 13f });
            cache = bays[bays.Count - 1].Middle;

            foreach (var r in rooms)
            {
                Lamp(r.Middle + new Vector3(0f, 0f, -3.4f), r.aside ? 2.3f : 2.9f);
                Lamp(r.Middle + new Vector3(0f, 0f, 3.4f), r.aside ? 2.3f : 2.9f);
                if (!r.aside) continue;
                float out_ = r.x == 0 ? -1f : 1f;
                int kind = deck switch { 1 => Crates, 2 => Bunk, 3 => Rack, 4 => Reactor, _ => Desk };
                if (r == sick) kind = Bunk;
                if (kind == Reactor)
                {
                    // One of her hearts to a bay, with room to walk round it
                    if (r.Middle != cache) { Put(r.Middle, 2.3f, Reactor); glows.Add(new Glow { at = r.Middle + new Vector3(0f, 2.2f, 0f), colour = look.vein, bright = 5f, reach = 15f }); }
                    foreach (float z in new[] { -6.4f, 6.4f }) Put(r.Middle + new Vector3(out_ * 6.4f, 0f, z), 1.0f, Crates);
                }
                else
                {
                    // Along the wall across from the door
                    foreach (float z in new[] { -6.2f, -2.1f, 2.1f, 6.2f }) if (luck.NextDouble() < 0.86) Put(r.Middle + new Vector3(out_ * 6.9f, 0f, z), 1.05f, kind);
                    foreach (float z in new[] { -6.9f, 6.9f }) if (luck.NextDouble() < 0.6) Put(r.Middle + new Vector3(out_ * -1.5f, 0f, z), 0.95f, kind == Bunk ? Crates : kind);
                }
            }
            // Something to stand behind in the corridor, off the middle of it
            for (int z = 0; z < Across; z++) if (luck.NextDouble() < 0.8) Put(path[z].Middle + new Vector3((luck.Next(2) * 2 - 1) * 6.6f, 0f, luck.Next(2) == 0 ? -6.6f : 6.6f), 0.95f, deck == 5 ? Desk : Crates);
            things.RemoveAll(t => (t.at - down).magnitude < 4f || (t.at - up).magnitude < 4f);
            glows.Add(new Glow { at = up + upWay * 1.6f + new Vector3(0f, 2.4f, 0f), colour = look.vein, bright = 2.4f, reach = 11f });
            glows.Add(new Glow { at = down + downWay * 1.4f + new Vector3(0f, 2.4f, 0f), colour = look.lamp, bright = 1.6f, reach = 10f });
        }

        /// <summary>Strips of light under the ceiling of a deck.</summary>
        public readonly List<Vector3> strips = new List<Vector3>();
        void Lamp(Vector3 at, float bright)
        {
            strips.Add(at);
            glows.Add(new Glow { at = at + new Vector3(0f, 4.6f, 0f), colour = look.lamp, bright = bright * look.light, reach = 15f });
        }

        // ------------------------------------------------------------ the chamber

        void Chamber()
        {
            down = new Vector3(0f, 0f, 0.4f); downWay = Vector3.forward;
            up = Seat + new Vector3(-13.5f, 0f, -9.5f); upWay = (Centre - up).normalized;
            // There is only one way in, and it is the way out
            if (deep || aboard || camp || nest || pinnacle && tower < 0 || tower == CaraxTower.Floors) { up = down; upWay = downWay; }
            else if (tower == 0) { up = CaraxTower.Door; upWay = Vector3.back; }
            else if (tower > 0) { upWay = Quaternion.Euler(0f, -37.5f, 0f) * Vector3.back; up = Centre - upWay * 25f; }
            for (int i = 0; i < 3; i++)
                foreach (float s in new[] { -1f, 1f }) Torch(new Vector3(s * (tower == 0 ? HallWide + 0.6f : HallWide - 0.35f), 0f, 5f + i * 9f), new Vector3(-s, 0f, 0f));
            // Braziers around the ring, with the throne between two of them
            for (int i = 0; i < 10; i++)
            {
                // In the base nothing stands in the way of those who come in by the gate
                if (camp && i is 0 or 9) continue;
                float a = (i + 0.5f) * Mathf.PI * 0.2f + Mathf.PI;
                var at = Centre + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 21.4f;
                Put(at, 0.75f, Pillar);
                glows.Add(new Glow { at = at + new Vector3(0f, 3.5f, 0f), colour = look.lamp, bright = 4.4f, reach = 21f, fire = !aboard && !nest });
            }
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6f;
                if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 180f)) < 20f) continue;
                glows.Add(new Glow { at = Centre + new Vector3(Mathf.Sin(a) * 26f, 0.6f, Mathf.Cos(a) * 26f), colour = look.vein, bright = 3.6f, reach = 17f });
            }
            if (tower != 0) Put(Seat + new Vector3(0f, 0f, 1.6f), 2.6f, Pillar);
        }

        // ------------------------------------------------------------ where one can go

        public bool Open(int x, int z) => x >= 0 && z >= 0 && x < Side && z < Side && open[x, z];
        static int Of(float v) => Mathf.FloorToInt(v / Cell);
        public bool Open(Vector3 p) => throne ? Free(p, 0f) : Open(Of(p.x), Of(p.z));

        /// <summary>True when somebody that wide has room there.</summary>
        public bool Free(Vector3 p, float wide)
        {
            var q = Inside(p, wide);
            return (q.x - p.x) * (q.x - p.x) + (q.z - p.z) * (q.z - p.z) < 1e-4f;
        }

        /// <summary>Between the rock itself and where somebody stops.</summary>
        const float Skirt = 0.55f;

        /// <summary>Out of the rock and off whatever stands there.</summary>
        public Vector3 Inside(Vector3 p, float wide)
        {
            foreach (var t in things)
            {
                float dx = p.x - t.at.x, dz = p.z - t.at.z, close = t.wide + wide, d2 = dx * dx + dz * dz;
                if (d2 >= close * close) continue;
                float d = Mathf.Sqrt(d2);
                if (d < 0.001f) { dx = 0f; dz = -1f; d = 1f; }
                p.x = t.at.x + dx / d * close; p.z = t.at.z + dz / d * close;
            }
            p.y = 0f;
            return house ? Commons.Inside(p, wide, lobby) : hold ? Gaol.Inside(p, wide, true) : dock ? Outpost.Inside(p, wide) : throne ? InChamber(p, wide) : InCells(p, wide + Skirt);
        }

        Vector3 InChamber(Vector3 p, float wide)
        {
            float half = HallWide - Skirt - wide, r = Walk + 0.4f - wide;
            var off = new Vector2(p.x - Centre.x, p.z - Centre.z);
            bool ring = off.magnitude <= r;
            float last = shut ? Gate.z - 0.9f : HallLong + 6f;
            if (shut && p.z > Gate.z) { if (!ring) { off = off.normalized * r; p.x = Centre.x + off.x; p.z = Centre.z + off.y; } p.z = Mathf.Max(p.z, HallLong + 3.2f); return p; }
            if (ring && !shut) return p;
            bool hall = p.z <= last && Mathf.Abs(p.x) <= half && p.z >= 1.2f;
            if (hall) return p;
            var a = new Vector3(Mathf.Clamp(p.x, -half, half), 0f, Mathf.Clamp(p.z, 1.2f, last));
            if (shut) return a;
            off = off.sqrMagnitude > 1e-6f ? off.normalized * r : Vector2.down * r;
            var b = new Vector3(Centre.x + off.x, 0f, Centre.z + off.y);
            return (a - p).sqrMagnitude < (b - p).sqrMagnitude ? a : b;
        }

        Vector3 InCells(Vector3 p, float wide)
        {
            int x = Of(p.x), z = Of(p.z);
            if (!Open(x, z))
            {
                // Into the nearest cell that is open
                float least = float.MaxValue;
                var best = p;
                for (int i = -2; i <= 2; i++)
                    for (int k = -2; k <= 2; k++)
                    {
                        if (!Open(x + i, z + k)) continue;
                        var q = new Vector3(Mathf.Clamp(p.x, (x + i) * Cell + 0.01f, (x + i + 1) * Cell - 0.01f), 0f, Mathf.Clamp(p.z, (z + k) * Cell + 0.01f, (z + k + 1) * Cell - 0.01f));
                        float far = (q - p).sqrMagnitude;
                        if (far < least) { least = far; best = q; }
                    }
                if (least == float.MaxValue) { best = path[0].Middle; foreach (var r in rooms) if ((r.Middle - p).sqrMagnitude < (best - p).sqrMagnitude) best = r.Middle; }
                p = best;
                x = Of(p.x); z = Of(p.z);
            }
            float left = x * Cell, near = z * Cell;
            if (!Open(x - 1, z)) p.x = Mathf.Max(p.x, left + wide);
            if (!Open(x + 1, z)) p.x = Mathf.Min(p.x, left + Cell - wide);
            if (!Open(x, z - 1)) p.z = Mathf.Max(p.z, near + wide);
            if (!Open(x, z + 1)) p.z = Mathf.Min(p.z, near + Cell - wide);
            // Round the corners of the rock
            for (int i = 0; i < 4; i++)
            {
                int sx = i % 2, sz = i / 2;
                if (Open(x + sx * 2 - 1, z + sz * 2 - 1)) continue;
                float dx = p.x - (left + sx * Cell), dz = p.z - (near + sz * Cell), d2 = dx * dx + dz * dz;
                if (d2 >= wide * wide || d2 < 1e-6f) continue;
                float d = Mathf.Sqrt(d2);
                p.x += dx / d * (wide - d); p.z += dz / d * (wide - d);
            }
            return p;
        }

        /// <summary>Metres to the nearest wall, and the height of the roof there: low at the walls and high in the middle of a room.</summary>
        public float ToWall(float px, float pz)
        {
            int x = Of(px), z = Of(pz);
            float best = 9f;
            for (int i = -2; i <= 2; i++)
                for (int k = -2; k <= 2; k++)
                {
                    if (Open(x + i, z + k)) continue;
                    float dx = Mathf.Max(0f, Mathf.Max((x + i) * Cell - px, px - (x + i + 1) * Cell)), dz = Mathf.Max(0f, Mathf.Max((z + k) * Cell - pz, pz - (z + k + 1) * Cell));
                    best = Mathf.Min(best, Mathf.Sqrt(dx * dx + dz * dz));
                }
            return best;
        }
        public const float Brow = 4.6f;
        public float Roof(float x, float z)
        {
            if (camp || tower == 0) return 60f;
            if (house) return Commons.High;
            if (hold) return Gaol.High;
            if (dock) return Outpost.Roof(x, z);
            if (aboard && !throne) return Brow + 1.5f * Mathf.Clamp01(ToWall(x, z) / 2.4f);
            if (!throne) { float u = Mathf.Clamp01(ToWall(x, z) / 8f); return Brow + 4.2f * u * (2f - u); }
            float r = new Vector2(x - Centre.x, z - Centre.z).magnitude;
            return r < Arena ? 13f + 11f * Mathf.Sqrt(Mathf.Max(0f, 1f - r * r / (Arena * Arena))) : 7.2f - 2.4f * Mathf.Abs(x) / HallWide;
        }

        /// <summary>Nothing but air between two places.</summary>
        public bool Sees(Vector3 a, Vector3 b)
        {
            if (house) return true;
            if (hold) return Gaol.Sees(a, b);
            if (dock) return Outpost.Sees(a, b);
            if (throne) return !shut || a.z > Gate.z == b.z > Gate.z;
            float far = (b - a).magnitude;
            int n = Mathf.CeilToInt(far / 0.8f);
            for (int i = 1; i < n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); if (!Open(Of(p.x), Of(p.z))) return false; }
            return true;
        }

        // ------------------------------------------------------------ the way there

        readonly Dictionary<int, int[]> ways = new Dictionary<int, int[]>();

        /// <summary>From every cell the next one on the way to that one.</summary>
        int[] Ways(int to)
        {
            if (ways.TryGetValue(to, out var known)) return known;
            if (ways.Count > 60) ways.Clear();
            var next = new int[Side * Side];
            for (int i = 0; i < next.Length; i++) next[i] = -1;
            var queue = new Queue<int>();
            next[to] = to;
            queue.Enqueue(to);
            while (queue.Count > 0)
            {
                int c = queue.Dequeue(), x = c % Side, z = c / Side;
                foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int n = (z + dz) * Side + x + dx;
                    if (!Open(x + dx, z + dz) || next[n] >= 0) continue;
                    next[n] = c;
                    queue.Enqueue(n);
                }
            }
            return ways[to] = next;
        }

        /// <summary>Where to walk now, to come to that place in the end.</summary>
        public Vector3 Toward(Vector3 from, Vector3 to) => Past(from, Onward(from, to));

        /// <summary>Round a pillar or a pool, if one stands right in the way.</summary>
        Vector3 Past(Vector3 from, Vector3 to)
        {
            var way = to - from;
            way.y = 0f;
            float far = way.magnitude, least = Mathf.Min(far, 7f);
            if (far < 0.3f) return to;
            way /= far;
            var best = to;
            foreach (var t in things)
            {
                var off = t.at - from;
                float along = off.x * way.x + off.z * way.z, aside = off.x * way.z - off.z * way.x, room = t.wide + 0.85f;
                if (along < 0f || along - t.wide > least || Mathf.Abs(aside) > room || (t.at - to).sqrMagnitude < t.wide * t.wide) continue;
                least = along;
                var side = new Vector3(-way.z, 0f, way.x) * (aside > 0f ? 1f : -1f) * (room + 0.35f);
                var q = t.at + side;
                if (!Open(q) || Open(q) && ToWall(q.x, q.z) < 0.9f) q = t.at - side;
                best = q;
            }
            return best;
        }

        Vector3 Onward(Vector3 from, Vector3 to)
        {
            if (dock) return Outpost.Toward(from, to);
            if (throne)
            {
                bool a = from.z < HallLong, b = to.z < HallLong;
                return a == b ? to : new Vector3(Mathf.Clamp(from.x, -4.5f, 4.5f), 0f, HallLong + (a ? 2.5f : -2.5f));
            }
            if (Clear(from, to)) return to;
            int x = Of(from.x), z = Of(from.z), tx = Of(to.x), tz = Of(to.z);
            if (!Open(x, z) || !Open(tx, tz)) return to;
            var next = Ways(tz * Side + tx);
            // As far along the way as one can go straight
            int c = z * Side + x;
            var best = to;
            for (int i = 0; i < 7; i++)
            {
                int n = next[c];
                if (n < 0 || n == c) break;
                var p = new Vector3((n % Side + 0.5f) * Cell, 0f, (n / Side + 0.5f) * Cell);
                if (i > 0 && !Clear(from, p)) break;
                best = p;
                c = n;
            }
            return best;
        }

        /// <summary>Metres to walk from one place to the other, more or less.</summary>
        public float Walked(Vector3 from, Vector3 to)
        {
            if (throne || Sees(from, to)) return (to - from).magnitude;
            int c = Of(from.z) * Side + Of(from.x), tx = Of(to.x), tz = Of(to.z), steps = 0;
            if (!Open(from) || !Open(tx, tz)) return (to - from).magnitude;
            var next = Ways(tz * Side + tx);
            while (steps < 99 && next[c] >= 0 && next[c] != c) { c = next[c]; steps++; }
            return steps * Cell;
        }

        /// <summary>Like Sees, for somebody with shoulders.</summary>
        bool Clear(Vector3 a, Vector3 b)
        {
            float far = (b - a).magnitude;
            if (far < 0.1f) return true;
            var side = Vector3.Cross(Vector3.up, (b - a) / far) * 1.1f;
            return Sees(a, b) && Sees(a + side, b + side) && Sees(a - side, b - side);
        }

        // ------------------------------------------------------------ light

        /// <summary>All the light of the lamps and pools that falls on a surface. Without a direction, what hangs in the air there.</summary>
        public Vector3 Lit(Vector3 p, Vector3? n)
        {
            var sum = Vector3.zero;
            var from = n is Vector3 off ? p + off * 0.7f : p;
            foreach (var g in glows)
            {
                var to = g.at - p;
                float d2 = to.sqrMagnitude;
                if (d2 > g.reach * g.reach) continue;
                float d = Mathf.Sqrt(d2), fade = 1f - d2 / (g.reach * g.reach);
                float face = n is Vector3 q ? Mathf.Clamp01((Vector3.Dot(q, to) / Mathf.Max(d, 0.01f) + 0.35f) / 1.35f) : 0.6f;
                if (face <= 0f) continue;
                if (!throne && d > 2.5f && !Sees(from, g.at)) { if (d > 9f) continue; face *= 0.12f; }
                float much = g.bright * face * fade * fade / (1f + 0.10f * d2);
                var c = Color.Lerp(g.colour, Color.white, 0.44f).linear;
                sum += new Vector3(c.r, c.g, c.b) * (much * 2.1f);
            }
            return sum;
        }
    }
}
