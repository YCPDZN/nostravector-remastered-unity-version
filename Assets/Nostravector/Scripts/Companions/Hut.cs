using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The one-room house that companions put up near the player: a floor, three walls, a doorway that looks at the player, and a roof.
    /// It is an ordinary building of the player's own, piece by piece, and is paid for out of their bag.
    /// </summary>
    public class Hut
    {
        public readonly string matter;
        /// <summary>The middle of its floor.</summary>
        public Vector3 At => site != null ? site.at : at;

        readonly Settlement town;
        readonly Belongings bag;
        readonly List<Placed> left = new List<Placed>();
        readonly Dictionary<Companion, Placed> taken = new Dictionary<Companion, Placed>();
        readonly float turn;
        Vector3 at;
        SiteView site;

        /// <summary>The player took down everything that stood of it.</summary>
        public bool Gone => site != null && !town.Sites.Contains(site);
        public bool Done => Gone || left.Count == 0;

        Hut(Settlement town, Belongings bag, Vector3 at, float turn, string matter)
        {
            this.town = town; this.bag = bag; this.at = at; this.turn = turn; this.matter = matter;
            const float half = Pieces.Cell * 0.5f;
            void Put(string kind, float x, float y, float z, float way = 0f) => left.Add(new Placed { kind = kind, matter = matter, x = x, y = y, z = z, turn = way });
            Put("floor", 0f, 0f, 0f);
            Put("wall", 0f, 0f, half);
            Put("wall", -half, 0f, 0f, 90f);
            Put("wall", half, 0f, 0f, 90f);
            Put("doorway", 0f, 0f, -half);
            Put("roof", 0f, Pieces.Storey, 0f);
        }

        // ------------------------------------------------------------ where

        /// <summary>Looks for flat, open ground near the player, first in the way they look. Null when there is none.</summary>
        public static Hut Near(Vector3 player, float heading, Planet planet, PlanetLife life, Settlement town, OreField ore, Belongings bag) =>
            // Whichever of the two they have more of. Where they have neither: stone, which lies about everywhere.
            Spot(player, heading, planet, life, town, ore, out var at, out float turn) ? new Hut(town, bag, at, turn, bag.Count("wood") > bag.Count("stone") ? "wood" : "stone") : null;

        /// <summary>The same without the house: where its middle would be, and which way it would face.</summary>
        public static bool Spot(Vector3 player, float heading, Planet planet, PlanetLife life, Settlement town, OreField ore, out Vector3 at, out float turn)
        {
            for (float r = 7f; r < 27f; r += 2.5f)
                for (int i = 0; i < 16; i++)
                {
                    float a = (heading + (i % 2 == 0 ? i / 2 : -(i + 1) / 2) * 22.5f) * Mathf.Deg2Rad;
                    var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                    var p = player + way * r;
                    if (!Fits(ref p, planet, life, town, ore)) continue;
                    (at, turn) = (p, a * Mathf.Rad2Deg);
                    return true;
                }
            (at, turn) = (default, 0f);
            return false;
        }

        /// <summary>Whether there is flat, open ground for one room. Lifts the spot to where the floor would lie.</summary>
        public static bool Fits(ref Vector3 p, Planet planet, PlanetLife life, Settlement town, OreField ore)
        {
            float low = float.PositiveInfinity, high = float.NegativeInfinity;
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    float h = planet.Height(p.x + x * 2f, p.z + z * 2f);
                    low = Mathf.Min(low, h); high = Mathf.Max(high, h);
                }
            if (high - low > 1.1f || low < planet.Sea(p.x, p.z) + 0.3f) return false;
            p.y = high + 0.08f;
            // The same rules as for the player: not where everybody meets, not at the station and not into somebody's house.
            if (planet.AtHome && (new Vector2(p.x, p.z).magnitude < 22f || new Vector2(p.x - 5f, p.z + 20f).magnitude < 14f)) return false;
            if (town.Joining(p, 6f) != null || town.Neighbour(p, 9f) != null || town.Sights != null && town.Sights.Built(p, 4f) || planet.Taken(p) != null || life.Blocked(p, 2.3f)) return false;
            foreach (var n in ore.Near) if (new Vector2(n.at.x - p.x, n.at.z - p.z).magnitude < 3.4f) return false;
            return true;
        }

        public void Shift(System.Func<Vector3, Vector3> move) => at = move(at);

        // ------------------------------------------------------------ who does what

        /// <summary>The floor comes first and the roof last. Everybody has a piece of their own as long as there are enough.</summary>
        public Placed For(Companion who)
        {
            if (taken.TryGetValue(who, out var mine) && left.Contains(mine)) return mine;
            foreach (var p in left)
            {
                if (p.kind != "floor" && left[0].kind == "floor" || p.kind == "roof" && left.Count > 1) break;
                if (taken.Any(t => t.Key != who && t.Value == p && t.Key.Now == Order.Build)) continue;
                return taken[who] = p;
            }
            return null;
        }

        public void Release(Companion who) => taken.Remove(who);

        static int Cost(Placed p) => Pieces.Get(p.kind).cost;
        public bool Paid(Placed p) => bag.Count(matter) >= Cost(p);

        Vector3 Scene(Vector3 local) => site != null ? site.Scene(local) : at + Quaternion.Euler(0f, turn, 0f) * local;
        public Vector3 Spot(Placed p) => Scene(new Vector3(p.x, 0f, p.z));

        /// <summary>Where somebody stands to work on a piece: outside, in front of it.</summary>
        public Vector3 Stand(Placed p)
        {
            var from = new Vector3(p.x, 0f, p.z);
            return Scene(from.sqrMagnitude > 0.1f ? from.normalized * (from.magnitude + 0.95f) : new Vector3(0f, 0f, -2.6f));
        }

        /// <summary>The next point on the way from one side of the house to another, which leads past its corners.</summary>
        public Vector3 Round(Vector3 from, Vector3 to)
        {
            Vector2 a = Local(from), b = Local(to);
            if (!Crosses(a, b)) return to;
            const float corner = 2.75f;
            var best = b;
            float least = float.PositiveInfinity;
            foreach (var c in new[] { new Vector2(corner, corner), new Vector2(-corner, corner), new Vector2(-corner, -corner), new Vector2(corner, -corner) })
            {
                // Standing at this one already, they look for the next.
                if ((c - a).magnitude < 0.6f || Crosses(a, c)) continue;
                float way = (c - a).magnitude + (b - c).magnitude + (Crosses(c, b) ? 6f : 0f);
                if (way < least) { least = way; best = c; }
            }
            return float.IsPositiveInfinity(least) ? to : Scene(new Vector3(best.x, 0f, best.y));
        }

        Vector2 Local(Vector3 scene)
        {
            var p = Quaternion.Euler(0f, -(site != null ? site.turn : turn), 0f) * (scene - At);
            return new Vector2(p.x, p.z);
        }

        /// <summary>Whether a straight line leads through the house. Both ends are outside.</summary>
        static bool Crosses(Vector2 a, Vector2 b)
        {
            const float wall = 1.85f;
            float t0 = 0f, t1 = 1f;
            for (int i = 0; i < 2; i++)
            {
                float d = b[i] - a[i];
                if (Mathf.Abs(d) < 1e-4f) { if (Mathf.Abs(a[i]) >= wall) return false; continue; }
                float u = (-wall - a[i]) / d, v = (wall - a[i]) / d;
                t0 = Mathf.Max(t0, Mathf.Min(u, v));
                t1 = Mathf.Min(t1, Mathf.Max(u, v));
            }
            return t0 < t1;
        }

        /// <summary>The player is not standing where the piece should go.</summary>
        public bool Clear(Placed p, Vector3 player)
        {
            var gap = player - Spot(p);
            return p.kind == "roof" || p.kind == "floor" || new Vector2(gap.x, gap.z).magnitude > 1.9f;
        }

        public void Put(Placed p)
        {
            if (!left.Contains(p) || !bag.Take(matter, Cost(p))) return;
            site ??= town.Found(at, at.y, turn);
            left.Remove(p);
            site.site.pieces.Add(p);
            town.Redraw(site);
        }
    }
}
