using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What the player can build with right now: the bag first, and then every chest of their own that stands within thirty metres.
    /// Nobody has to carry a house's worth of stone from the chest to the wall.
    /// </summary>
    public class Stores
    {
        const float Reach = 30f;

        readonly Belongings bag;
        readonly Settlement town;
        readonly List<Placed> chests = new List<Placed>();

        public Stores(Belongings bag, Settlement town) { this.bag = bag; this.town = town; }

        public void Look(Vector3 player)
        {
            chests.Clear();
            foreach (var v in town.Sites)
            {
                if (v.site.owner.Length > 0 || (v.at - player).magnitude > Reach + v.reach) continue;
                foreach (var p in v.site.pieces) if (p.kind == "chest" && p.holds.Count > 0 && (v.Scene(p) - player).magnitude < Reach) chests.Add(p);
            }
        }

        public int Count(string id)
        {
            int count = bag.Count(id);
            foreach (var c in chests) count += Belongings.Count(c.holds, id);
            return count;
        }

        public bool Has(IEnumerable<(string item, int count)> needs)
        {
            foreach (var (item, count) in needs) if (Count(item) < count) return false;
            return true;
        }

        /// <summary>All of it or nothing.</summary>
        public bool Pay(IEnumerable<(string item, int count)> needs)
        {
            if (!Has(needs)) return false;
            foreach (var (item, count) in needs)
            {
                int left = count, mine = Mathf.Min(bag.Count(item), left);
                if (mine > 0) { bag.Take(item, mine); left -= mine; }
                foreach (var c in chests)
                {
                    int some = Mathf.Min(Belongings.Count(c.holds, item), left);
                    if (some <= 0) continue;
                    Belongings.Take(c.holds, item, some);
                    left -= some;
                }
            }
            return true;
        }

        /// <summary>The first thing there is not enough of, or null.</summary>
        public string Lacks(IEnumerable<(string item, int count)> needs)
        {
            foreach (var (item, count) in needs) if (Count(item) < count) return $"{count - Count(item)} more {Items.Called(item)} needed";
            return null;
        }

        public string Missing(IEnumerable<(string item, int count)> needs)
        {
            var parts = new List<(string, int)>();
            foreach (var (item, count) in needs) if (Count(item) < count) parts.Add((item, count - Count(item)));
            return Items.List(parts);
        }

        /// <summary>What it costs, each with how much of it there is.</summary>
        public string Priced(IEnumerable<(string item, int count)> needs)
        {
            var parts = new List<string>();
            foreach (var (item, count) in needs) parts.Add($"{count} {Items.Called(item)} (of {Count(item)})");
            return string.Join("  \u00b7  ", parts);
        }
    }
}
