using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>The trees and stones of another world, as somebody on foot meets them, and the houses of its towns.</summary>
    public class FarLife : PlanetLife
    {
        public FarWorld world;
        /// <summary>The ground there. Null while there is none, and in a hall.</summary>
        public Func<WorldLand> land;
        /// <summary>Out of the houses, or off the desks of a hall.</summary>
        public Func<Vector3, float, Vector3> walls;
        /// <summary>Something breaks there.</summary>
        public Action<Vector3, float, int> dust;
        /// <summary>What colour some of the chips have, while ore is struck.</summary>
        [NonSerialized] public Color? vein;
        /// <summary>One of them was felled, and will not be back for a while.</summary>
        public Action<WorldGrowth.Rooted> felled;
        /// <summary>Something was built, and nothing grows in it any more.</summary>
        public Action mown;

        readonly List<WorldGrowth.Rooted> around = new List<WorldGrowth.Rooted>();
        readonly List<Vector3> feet = new List<Vector3>();
        float again;
        int blows;
        Vector3 chopping;

        /// <summary>Looks around the player again: after the scene was laid out anew, and now and then.</summary>
        public void Watch(Vector3 player)
        {
            again = 0.5f;
            around.Clear();
            feet.Clear();
            var ground = land?.Invoke();
            if (ground == null) return;
            ground.Rooted((Vector3)(float3)world.DirectionAt(player), Mathf.Min(world.Wide, 100f), around);
            foreach (var r in around) feet.Add(world.SceneOf((double3)(float3)r.way * (double)(world.radius + r.high)));
        }

        public void Look(Vector3 player, float dt) { if ((again -= dt) <= 0f) Watch(player); }

        public override void Mow() => mown?.Invoke();
        public override void Burst(Vector3 at, float size, int count) => dust?.Invoke(at, size, count);

        public override bool Blocked(Vector3 p, float room)
        {
            for (int i = 0; i < feet.Count; i++)
            {
                var gap = feet[i] - p;
                float close = around[i].girth + room;
                if (gap.x * gap.x + gap.z * gap.z < close * close && Mathf.Abs(gap.y) < 5f) return true;
            }
            return false;
        }

        public override Vector3 Around(Vector3 p, float room = 0.24f)
        {
            for (int i = 0; i < feet.Count; i++)
            {
                var foot = feet[i];
                var r = around[i];
                float dx = p.x - foot.x, dz = p.z - foot.z, close = r.girth + room, d2 = dx * dx + dz * dz;
                if (d2 >= close * close || p.y > foot.y + (r.gives == "stone" ? r.girth * 1.1f : 6f) || p.y < foot.y - 6f) continue;
                float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                p.x = foot.x + dx / d * close;
                p.z = foot.z + dz / d * close;
            }
            return walls != null ? walls(p, room) : p;
        }

        public override (Vector3 foot, float girth, bool tree)? Nearest(Vector3 p, float within, bool trees, bool stones, Func<Vector3, bool> wanted)
        {
            (Vector3, float, bool)? best = null;
            for (int i = 0; i < feet.Count; i++)
            {
                var r = around[i];
                if (!(r.Tree ? trees : r.gives == "stone" && stones)) continue;
                float far = new Vector2(feet[i].x - p.x, feet[i].z - p.z).magnitude;
                if (far >= within || !wanted(feet[i])) continue;
                within = far;
                best = (feet[i], r.girth, r.Tree);
            }
            return best;
        }

        public override bool Smash(Vector3 at, float reach, List<(string item, int count)> found, int fells = 3)
        {
            int hit = -1;
            float best = float.PositiveInfinity;
            for (int i = 0; i < feet.Count; i++)
            {
                float far = new Vector2(feet[i].x - at.x, feet[i].z - at.z).magnitude - around[i].girth;
                if (far > reach * 0.75f || Mathf.Abs(feet[i].y - at.y) > 2.4f || far >= best) continue;
                best = far;
                hit = i;
            }
            if (hit < 0) return false;
            var r = around[hit];
            var foot = feet[hit];
            if (r.gives == "wood")
            {
                blows = (foot - chopping).sqrMagnitude < 0.5f ? blows + 1 : 1;
                chopping = foot;
                Burst(at, 0.35f, 5);
                if (blows < fells) return true;
                blows = 0;
            }
            Burst(foot + new Vector3(0f, 0.8f, 0f), Mathf.Clamp(r.girth * 1.6f, 0.8f, 3f), 20);
            found.Add((r.gives, r.gives == "wood" ? Mathf.Clamp(Mathf.RoundToInt(4f + r.size * 4f), 5, 12) : r.gives == "stone" ? Mathf.Clamp(Mathf.RoundToInt(r.girth * 3f), 2, 7) : 2));
            around.RemoveAt(hit);
            feet.RemoveAt(hit);
            felled?.Invoke(r);
            return true;
        }
    }
}
