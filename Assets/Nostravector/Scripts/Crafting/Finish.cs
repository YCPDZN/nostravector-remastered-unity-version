using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>One piece that somebody could put up, and where they stand while they do. Metres from the middle of the site.</summary>
    public class Chore
    {
        public Placed piece;
        public Vector2 stand;
    }

    /// <summary>
    /// What a building of the player's still lacks: walls round a floor, a door, and a roof on top. A terrace is left as it is, and so is
    /// everything behind a railing, because somebody meant that.
    /// </summary>
    public static class Finish
    {
        /// <summary>Cells in a room. Whatever is larger is a square and not a house.</summary>
        const int Largest = 60;
        /// <summary>How far outside a wall somebody stands who works on it.</summary>
        const float Outside = 0.95f;
        const float Half = Pieces.Cell * 0.5f;

        static readonly (int x, int z)[] Ways = { (0, -1), (1, 0), (0, 1), (-1, 0) };

        static int Near(float v, float step) => Mathf.RoundToInt(v / step);
        static int LevelOf(Placed p) => Near(p.y, Pieces.Storey);

        /// <summary>What most of it is built of, or null when nothing stands yet.</summary>
        public static string Matter(Site site) =>
            site.pieces.Where(p => Pieces.Get(p.kind)?.Building == true && p.matter.Length > 0).GroupBy(p => p.matter).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key;

        /// <summary>Whether something of the same sort stands there already.</summary>
        public static bool There(Site site, Placed piece) => site.pieces.Exists(p => Same(p, piece));

        static bool Same(Placed a, Placed b)
        {
            var (one, other) = (Pieces.Get(a.kind), Pieces.Get(b.kind));
            return one != null && other != null && one.snap == other.snap && one.layer == other.layer && a.kind == "stairs" == (b.kind == "stairs")
                && Mathf.Abs(a.x - b.x) < 0.3f && Mathf.Abs(a.y - b.y) < 0.5f && Mathf.Abs(a.z - b.z) < 0.3f;
        }

        /// <summary>Everything that could go up right now, the most useful first. The roof waits for the walls.</summary>
        /// <param name="matter">What to build with.</param>
        /// <param name="front">Where the player stands. A house without a door gets one on this side.</param>
        /// <param name="begun">What others are at work on.</param>
        public static List<Chore> Missing(Site site, string matter, Vector2 front, IReadOnlyCollection<Placed> begun)
        {
            var floors = new HashSet<(int x, int z, int level)>();
            var stairs = new HashSet<(int x, int z, int level)>();
            // A sloping roof covers a room as well as a flat one, but nobody lives on top of it.
            var pitched = new HashSet<(int x, int z, int level)>();
            var edges = new Dictionary<(int x, int z, int level), string>();
            foreach (var p in site.pieces)
            {
                var kind = Pieces.Get(p.kind);
                if (kind == null) continue;
                if (kind.pitched) pitched.Add((Near(p.x, Pieces.Cell), Near(p.z, Pieces.Cell), LevelOf(p)));
                else if (kind.snap == Snap.Cell && kind.layer == 0) (p.kind == "stairs" ? stairs : floors).Add((Near(p.x, Pieces.Cell), Near(p.z, Pieces.Cell), LevelOf(p)));
                else if (kind.snap == Snap.Edge && kind.layer == 0) edges[(Near(p.x, Half), Near(p.z, Half), LevelOf(p))] = p.kind;
            }
            var rooms = Rooms(floors, stairs, edges);
            // A bare floor is the beginning of a house, unless there is a house beside it. Then it is a terrace, until it gets a wall of its own.
            bool housed = rooms.Exists(r => r.level == 0 && r.outer > 0);
            var chores = new List<Chore>();
            foreach (var r in rooms.OrderBy(r => r.level))
            {
                if (r.railed || r.cells.Count > Largest || (r.level == 0 ? r.outer == 0 && housed : r.sides < r.open.Count)) continue;
                if (r.open.Count > 0) Walls(r, matter, front, begun, chores); else Roof(r, matter, floors, stairs, pitched, edges, chores);
            }
            chores.RemoveAll(c => begun.Any(b => Same(b, c.piece)));
            return chores;
        }

        // ------------------------------------------------------------ rooms

        class Room
        {
            /// <summary>Its storey, all walls round it, and those that no other room shares.</summary>
            public int level, sides, outer;
            public bool railed, door;
            public readonly List<(int x, int z)> cells = new List<(int, int)>();
            /// <summary>Edges with nothing on them, and all edges, each with the way out.</summary>
            public readonly List<((int x, int z) at, (int x, int z) way)> open = new List<((int, int), (int, int))>(), all = new List<((int, int), (int, int))>();
        }

        static List<Room> Rooms(HashSet<(int x, int z, int level)> floors, HashSet<(int x, int z, int level)> stairs, Dictionary<(int x, int z, int level), string> edges)
        {
            var rooms = new List<Room>();
            var seen = new HashSet<(int, int, int)>();
            foreach (var start in floors)
            {
                if (!seen.Add(start)) continue;
                var room = new Room { level = start.level };
                var next = new Stack<(int x, int z)>();
                next.Push((start.x, start.z));
                while (next.Count > 0)
                {
                    var c = next.Pop();
                    room.cells.Add(c);
                    foreach (var way in Ways)
                    {
                        var at = (x: c.x * 2 + way.x, z: c.z * 2 + way.z);
                        var beyond = (c.x + way.x, c.z + way.z, start.level);
                        if (edges.TryGetValue((at.x, at.z, start.level), out string on))
                        {
                            if (on == "railing") room.railed = true;
                            else { room.sides++; if (!floors.Contains(beyond)) room.outer++; }
                            room.door |= on == "door" || on == "doorway";
                            room.all.Add((at, way));
                            continue;
                        }
                        if (floors.Contains(beyond)) { if (seen.Add(beyond)) next.Push((beyond.Item1, beyond.Item2)); continue; }
                        // Where the stairs come up nobody wants a wall.
                        if (stairs.Contains((beyond.Item1, beyond.Item2, start.level - 1))) continue;
                        room.open.Add((at, way));
                        room.all.Add((at, way));
                    }
                }
                rooms.Add(room);
            }
            return rooms;
        }

        // ------------------------------------------------------------ pieces

        static Vector2 Spot((int x, int z) edge) => new Vector2(edge.x, edge.z) * Half;
        static Vector2 Outward((int x, int z) way) => new Vector2(way.x, way.z) * Outside;

        static void Walls(Room r, string matter, Vector2 front, IReadOnlyCollection<Placed> begun, List<Chore> chores)
        {
            bool OnIt((int x, int z) at, Placed b) => LevelOf(b) == r.level && (Near(b.x, Half), Near(b.z, Half)) == at && Pieces.Get(b.kind).snap == Snap.Edge;
            // Upstairs the way in is the stairs.
            bool door = r.door || r.level > 0 || begun.Any(b => (b.kind == "door" || b.kind == "doorway") && r.all.Exists(e => OnIt(e.at, b)));
            var free = r.open.Where(e => !begun.Any(b => OnIt(e.at, b))).OrderBy(e => (Spot(e.at) - front).sqrMagnitude).ToList();
            foreach (var (at, way) in free)
            {
                string kind = !door ? "door" : ((at.x * 7 + at.z * 13 + r.level) % 3 + 3) % 3 == 0 ? "window" : "wall";
                door = true;
                var spot = Spot(at);
                chores.Add(new Chore { piece = new Placed { kind = kind, matter = matter, x = spot.x, y = r.level * Pieces.Storey, z = spot.y, turn = way.x != 0 ? 90f : 0f }, stand = spot + Outward(way) });
            }
        }

        static void Roof(Room r, string matter, HashSet<(int x, int z, int level)> floors, HashSet<(int x, int z, int level)> stairs, HashSet<(int x, int z, int level)> pitched, Dictionary<(int x, int z, int level), string> edges, List<Chore> chores)
        {
            // Whoever has begun a sloping roof wants to decide how it goes on.
            if (r.cells.Exists(c => pitched.Contains((c.x, c.z, r.level + 1)))) return;
            foreach (var (x, z) in r.cells)
            {
                if (floors.Contains((x, z, r.level + 1)) || pitched.Contains((x, z, r.level + 1)) || stairs.Contains((x, z, r.level))) continue;
                // A wall under it holds it up, or another roof beside it.
                if (!Ways.Any(w => edges.ContainsKey((x * 2 + w.x, z * 2 + w.z, r.level)) || floors.Contains((x + w.x, z + w.z, r.level + 1)))) continue;
                var spot = new Vector2(x, z) * Pieces.Cell;
                var (at, way) = r.all.OrderBy(e => (Spot(e.at) - spot).sqrMagnitude).First();
                chores.Add(new Chore { piece = new Placed { kind = "roof", matter = matter, x = spot.x, y = (r.level + 1) * Pieces.Storey, z = spot.y }, stand = Spot(at) + Outward(way) });
            }
        }
    }
}
