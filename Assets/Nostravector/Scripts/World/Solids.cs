using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Something solid in a city: a box turned any way, a round thing, or a ramp that rises along its own z.</summary>
    public struct Solid
    {
        public float x, z, cos, sin, wide, deep, low, high;
        public bool round, ramp;

        /// <summary>Into its own frame.</summary>
        public Vector2 Local(float px, float pz) { px -= x; pz -= z; return new Vector2(px * cos - pz * sin, px * sin + pz * cos); }
        public Vector2 Back(Vector2 p) => new Vector2(x + p.x * cos + p.y * sin, z - p.x * sin + p.y * cos);
        public bool Under(Vector2 p, float room) => round ? p.sqrMagnitude < (wide + room) * (wide + room) : Mathf.Abs(p.x) < wide + room && Mathf.Abs(p.y) < deep + room;
        public float TopAt(Vector2 p) => ramp ? Mathf.Lerp(low, high, (p.y + deep) / (deep * 2f)) : high;
        public float Reach => round ? wide : Mathf.Sqrt(wide * wide + deep * deep);
    }

    /// <summary>Everything solid in one place, sorted into squares so that only a few have to be looked at. Metres from its middle.</summary>
    public class Solids
    {
        const float Square = 12f;
        readonly List<Solid> all = new List<Solid>();
        readonly Dictionary<(int, int), List<int>> squares = new Dictionary<(int, int), List<int>>();
        public IReadOnlyList<Solid> All => all;

        public void Add(Solid s)
        {
            float r = s.Reach + 1f;
            for (int i = Mathf.FloorToInt((s.x - r) / Square); i <= Mathf.FloorToInt((s.x + r) / Square); i++)
                for (int j = Mathf.FloorToInt((s.z - r) / Square); j <= Mathf.FloorToInt((s.z + r) / Square); j++)
                {
                    if (!squares.TryGetValue((i, j), out var list)) squares[(i, j)] = list = new List<int>();
                    list.Add(all.Count);
                }
            all.Add(s);
        }

        List<int> At(float x, float z) => squares.TryGetValue((Mathf.FloorToInt(x / Square), Mathf.FloorToInt(z / Square)), out var list) ? list : null;

        /// <summary>The highest thing to stand on that is not above the limit. Minus infinity for none.</summary>
        public float Top(float x, float z, float limit)
        {
            float best = float.NegativeInfinity;
            var near = At(x, z);
            if (near == null) return best;
            foreach (int i in near)
            {
                var s = all[i];
                var p = s.Local(x, z);
                if (!s.Under(p, 0f)) continue;
                float top = s.TopAt(p);
                if (top <= limit && top > best) best = top;
            }
            return best;
        }

        /// <summary>Moves somebody out of the walls. Whatever reaches no higher than their step does not stop them.</summary>
        public Vector3 Around(Vector3 p, float room, float step, float tall)
        {
            var near = At(p.x, p.z);
            if (near == null) return p;
            for (int pass = 0; pass < 2; pass++)
                foreach (int i in near)
                {
                    var s = all[i];
                    if (s.low > p.y + tall && !s.ramp || s.high <= p.y + step) continue;
                    var q = s.Local(p.x, p.z);
                    if (!s.Under(q, room) || s.TopAt(q) <= p.y + step) continue;
                    if (s.round)
                    {
                        float d = q.magnitude;
                        q = d > 1e-4f ? q / d * (s.wide + room) : new Vector2(s.wide + room, 0f);
                    }
                    else
                    {
                        float x = s.wide + room - Mathf.Abs(q.x), y = s.deep + room - Mathf.Abs(q.y);
                        if (x < y) q.x = q.x < 0f ? -s.wide - room : s.wide + room; else q.y = q.y < 0f ? -s.deep - room : s.deep + room;
                    }
                    var out_ = s.Back(q);
                    p.x = out_.x; p.z = out_.y;
                }
            return p;
        }

        /// <summary>The lowest thing over somebody's head.</summary>
        public float Ceiling(Vector3 p)
        {
            float best = float.PositiveInfinity;
            var near = At(p.x, p.z);
            if (near == null) return best;
            foreach (int i in near)
            {
                var s = all[i];
                if (!s.ramp && s.low > p.y + 0.9f && s.low < best && s.Under(s.Local(p.x, p.z), 0.15f)) best = s.low;
            }
            return best;
        }

        public bool Holds(Vector3 p, float room)
        {
            var near = At(p.x, p.z);
            if (near == null) return false;
            foreach (int i in near)
            {
                var s = all[i];
                if (p.y < s.low - room || p.y > s.high + room) continue;
                var q = s.Local(p.x, p.z);
                if (s.Under(q, room) && p.y < s.TopAt(q) + room) return true;
            }
            return false;
        }
    }
}
