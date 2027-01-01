using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The ways through and round a building on one of its storeys, for those who walk by themselves: a quarter of a metre a square, measured once
    /// after something was built. Everything here is in the metres of the building.
    /// </summary>
    public class Paths
    {
        const float Step = 0.25f, Room = 0.27f, Margin = 2f;
        const int Widest = 400;

        readonly int x0, z0, wide, deep;
        readonly bool[] bar;
        readonly int[] next;
        readonly Queue<int> open = new Queue<int>();
        readonly List<int> way = new List<int>();

        /// <param name="floor">How high the storey lies.</param>
        /// <param name="stands">Whether there is anything to stand on, for the upper storeys. Null where the ground is.</param>
        public Paths(IReadOnlyList<Block> blocks, float floor, float stepUp, float tall, System.Func<float, float, bool> stands)
        {
            bool Counts(Block b) => b.y0 < floor + tall && b.y1 > floor + stepUp;
            float west = float.PositiveInfinity, east = float.NegativeInfinity, south = float.PositiveInfinity, north = float.NegativeInfinity;
            foreach (var b in blocks) if (Counts(b)) { west = Mathf.Min(west, b.x0); east = Mathf.Max(east, b.x1); south = Mathf.Min(south, b.z0); north = Mathf.Max(north, b.z1); }
            if (east < west) return;
            x0 = Mathf.FloorToInt((west - Margin) / Step); z0 = Mathf.FloorToInt((south - Margin) / Step);
            int w = Mathf.CeilToInt((east + Margin) / Step) - x0 + 1, d = Mathf.CeilToInt((north + Margin) / Step) - z0 + 1;
            if (w > Widest || d > Widest) return;
            wide = w; deep = d;
            bar = new bool[w * d]; next = new int[w * d];
            foreach (var b in blocks)
            {
                if (!Counts(b)) continue;
                for (int x = Mathf.CeilToInt((b.x0 - Room) / Step); x <= Mathf.FloorToInt((b.x1 + Room) / Step); x++)
                    for (int z = Mathf.CeilToInt((b.z0 - Room) / Step); z <= Mathf.FloorToInt((b.z1 + Room) / Step); z++)
                        if (b.TopAt(Mathf.Clamp(x * Step, b.x0, b.x1), Mathf.Clamp(z * Step, b.z0, b.z1)) > floor + stepUp) bar[(z - z0) * w + x - x0] = true;
            }
            if (stands != null) for (int i = 0; i < bar.Length; i++) bar[i] |= !stands((i % w + x0) * Step, (i / w + z0) * Step);
        }

        /// <summary>Something stands there, or so close that nobody fits in.</summary>
        public bool Barred(float x, float z)
        {
            int i = Mathf.RoundToInt(x / Step) - x0, k = Mathf.RoundToInt(z / Step) - z0;
            return i >= 0 && k >= 0 && i < wide && k < deep && bar[k * wide + i];
        }

        /// <summary>Nothing is in the way. Whoever leans on something gets away from it, and what the goal itself is up against does not count either.</summary>
        public bool Sees(Vector2 from, Vector2 to)
        {
            float far = (to - from).magnitude;
            float first = Barred(from.x, from.y) ? 0.3f : 0f, last = Barred(to.x, to.y) ? far - 0.4f : far;
            for (float at = first; at < last; at += 0.12f)
            {
                var p = Vector2.Lerp(from, to, at / far);
                if (Barred(p.x, p.y)) return false;
            }
            return true;
        }

        /// <summary>The nearest free square. Minus one for none.</summary>
        int Free(Vector2 p)
        {
            int x = Mathf.Clamp(Mathf.RoundToInt(p.x / Step) - x0, 0, wide - 1), z = Mathf.Clamp(Mathf.RoundToInt(p.y / Step) - z0, 0, deep - 1), best = -1;
            float nearest = float.PositiveInfinity;
            for (int i = Mathf.Max(0, x - 6); i <= Mathf.Min(wide - 1, x + 6); i++)
                for (int k = Mathf.Max(0, z - 6); k <= Mathf.Min(deep - 1, z + 6); k++)
                {
                    if (bar[k * wide + i]) continue;
                    float d = (Spot(k * wide + i) - p).sqrMagnitude;
                    if (d < nearest) { nearest = d; best = k * wide + i; }
                }
            return best;
        }

        Vector2 Spot(int i) => new Vector2((i % wide + x0) * Step, (i / wide + z0) * Step);

        /// <summary>Where to walk first. The goal itself when nothing is in the way, and null when there is no way.</summary>
        public Vector2? Toward(Vector2 from, Vector2 to)
        {
            if (wide == 0 || Sees(from, to)) return to;
            int start = Free(from), goal = Free(to);
            if (start < 0 || goal < 0) return null;
            for (int i = 0; i < next.Length; i++) next[i] = -1;
            open.Clear();
            open.Enqueue(goal);
            next[goal] = goal;
            while (open.Count > 0 && next[start] < 0)
            {
                int i = open.Dequeue(), x = i % wide, z = i / wide;
                for (int turn = 0; turn < 8; turn++)
                {
                    // Straight on first, then across, but not round the corner of a wall
                    int dx = turn < 4 ? (turn == 0 ? 1 : turn == 1 ? -1 : 0) : (turn & 1) == 0 ? 1 : -1, dz = turn < 4 ? (turn == 2 ? 1 : turn == 3 ? -1 : 0) : turn < 6 ? 1 : -1;
                    int a = x + dx, b = z + dz;
                    if (a < 0 || b < 0 || a >= wide || b >= deep || bar[b * wide + a] || next[b * wide + a] >= 0) continue;
                    if (turn >= 4 && (bar[z * wide + a] || bar[b * wide + x])) continue;
                    next[b * wide + a] = i;
                    open.Enqueue(b * wide + a);
                }
            }
            if (next[start] < 0) return null;
            way.Clear();
            for (int i = start; ; i = next[i]) { way.Add(i); if (i == goal) break; }
            // As far ahead as they can walk in one go
            for (int i = way.Count - 1; i >= 0; i--)
            {
                var p = Spot(way[i]);
                if ((p - from).sqrMagnitude < 0.02f) return i == way.Count - 1 ? to : Spot(way[i + 1]);
                if (Sees(from, p)) return p;
            }
            return Spot(start);
        }
    }
}
