using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>The ore of another world, for pickaxes.</summary>
    public class FarOre : OreField
    {
        public FarWorld world;
        public FarLife life;
        /// <summary>It is broken up, and nobody finds it a second time.</summary>
        public Action<WorldLand.Deposit> dug;

        readonly List<WorldLand.Deposit> lying = new List<WorldLand.Deposit>();
        readonly Dictionary<WorldLand.Deposit, Node> nodes = new Dictionary<WorldLand.Deposit, Node>();
        readonly List<Node> near = new List<Node>();
        float again;

        public override IEnumerable<Node> Near => near;

        public void Watch(Vector3 player)
        {
            again = 0.5f;
            near.Clear();
            var ground = life.land?.Invoke();
            if (ground == null) return;
            ground.Lying((Vector3)(float3)world.DirectionAt(player), Mathf.Min(world.Wide, 100f), lying);
            if (nodes.Count > 200) nodes.Clear();
            foreach (var d in lying)
            {
                var lode = Of(d.id);
                if (lode == null) continue;
                if (!nodes.TryGetValue(d, out var n)) nodes[d] = n = new Node { id = $"{d.way.x:0.00000}|{d.way.y:0.00000}|{d.way.z:0.00000}", lode = lode, left = lode.blows, size = 1f };
                n.shown = d.shown;
                var way = (double3)(float3)d.way;
                n.at = world.SceneOf(way * (double)(world.radius + world.relief.Height(d.way)));
                near.Add(n);
            }
        }

        public override void Tick(Vector3 player, float dt) { if ((again -= dt) <= 0f) Watch(player); }

        public override Vector3 Around(Vector3 p, float room)
        {
            foreach (var n in near)
            {
                if (n.shown == null) continue;
                float dx = p.x - n.at.x, dz = p.z - n.at.z, close = 0.72f + room, d2 = dx * dx + dz * dz;
                if (d2 >= close * close || p.y > n.at.y + 0.9f || p.y < n.at.y - 4f) continue;
                float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                p.x = n.at.x + dx / d * close;
                p.z = n.at.z + dz / d * close;
            }
            return p;
        }

        public override Node Facing(Vector3 at, float heading)
        {
            float a = heading * Mathf.Deg2Rad, best = 1.35f;
            var ahead = at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.9f;
            Node found = null;
            foreach (var n in near)
            {
                if (n.shown == null || Mathf.Abs(n.at.y - at.y) > 2.5f) continue;
                float d = new Vector2(n.at.x - ahead.x, n.at.z - ahead.z).magnitude;
                if (d < best) { best = d; found = n; }
            }
            return found;
        }

        public override Blow Strike(Vector3 at, float heading, int pick, float force = 0f)
        {
            var n = Facing(at, heading);
            var result = new Blow { node = n };
            if (n == null) return result;
            var middle = n.at + new Vector3(0f, 0.55f, 0f);
            if (pick < n.lode.tier) { result.tooHard = true; life.Burst(middle, 0.3f, 3); return result; }
            life.vein = Items.Get(n.lode.item).colour;
            n.left -= 1f + 0.7f * (pick - n.lode.tier) + force;
            life.Burst(middle, 0.7f, n.left > 0f ? 7 : 22);
            life.vein = null;
            if (n.left > 0f) return result;
            result.broke = true;
            foreach (var pair in nodes)
            {
                if (pair.Value != n) continue;
                result.found = new List<(string, int)> { (pair.Key.id, pair.Key.many), ("stone", UnityEngine.Random.Range(1, 3)) };
                dug?.Invoke(pair.Key);
                nodes.Remove(pair.Key);
                break;
            }
            n.shown = null;
            near.Remove(n);
            return result;
        }
    }
}
