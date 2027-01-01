using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Teleporters among the stars. One stands in the hall of every station and on the square of every town, and the player can build their
    /// own on any world. Each reaches all of the player's own and every one they have come across. The ship comes after them.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>The one they are about to step out of, in a scene that is only beginning.</summary>
        static Gate Through;
        /// <summary>In the hall: between the ship and the stairs.</summary>
        static readonly Vector3 HallPad = new Vector3(0f, 0f, -25.6f);
        const string OfTown = "town:";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Closed() => Through = null;

        static float Across(StarWorld w) => Mathf.Max(w.radius, 45f) * Heavens.Grand;

        /// <summary>The ones that belong to nobody: in this hall, or in the towns that stand around.</summary>
        void Pads()
        {
            if (haunt.on == null)
            {
                if (haunt.town.Sites.Count > 0) return;
                var (a, b) = haunt.world.PlaceOf(HallPad);
                Adopt("hall", heavens.station.name, a, b, 0f, 0f);
                return;
            }
            var sites = haunt.town.Sites;
            for (int i = sites.Count - 1; i >= 0; i--)
            {
                string id = sites[i].site.id;
                if (id.StartsWith(OfTown) && !towns.Exists(t => OfTown + t.plan.id == id)) haunt.town.Abandon(sites[i]);
            }
            CityPad();
            foreach (var t in towns)
            {
                string id = OfTown + t.plan.id;
                if (sites.Exists(v => v.site.id == id)) continue;
                var g = At(t);
                Adopt(id, g.name, g.latitude, g.longitude, g.height, t.plan.yaw);
            }
        }

        void Adopt(string id, string name, double latitude, double longitude, float height, float turn)
        {
            var site = new Site { id = id, owner = Camp.Station, latitude = latitude, longitude = longitude, height = height, turn = turn };
            site.pieces.Add(new Placed { kind = "teleporter", text = name });
            haunt.town.Adopt(site);
        }

        /// <summary>The one of a town: at the edge of its square, where the gap between two houses is widest.</summary>
        Gate At(Town t)
        {
            var h = t.plan;
            float best = -1f;
            var spot = new Vector2(0f, 11f);
            for (int i = 0; i < 24; i++)
            {
                float a = i * Mathf.PI / 12f, room = float.PositiveInfinity;
                var at = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 10.5f;
                foreach (var p in h.plots) room = Mathf.Min(room, (p.at - at).magnitude);
                if (room > best) { best = room; spot = at; }
            }
            var way = (h.way + t.turn * new Vector3(spot.x, 0f, spot.y) / t.on.radius).normalized;
            // It lies on the highest ground under it
            float high = t.on.relief.Height(way);
            for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3f; high = Mathf.Max(high, t.on.relief.Height((way + t.turn * new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (1.05f / t.on.radius)).normalized)); }
            var (latitude, longitude) = Terra.Place((double3)(float3)way);
            return new Gate { system = heavens.system.id, world = t.on.world.id, name = h.name, latitude = latitude, longitude = longitude, height = high + 0.03f };
        }

        /// <summary>From now on the others lead there too.</summary>
        void Finds(Gate g)
        {
            if (space.gates.Exists(o => o.Same(g))) return;
            space.gates.Add(g);
            if (space.gates.Count > 120) space.gates.RemoveAt(0);
            folk.Gain($"The teleporter of {g.name} is open to you now");
            Snapshot();
        }

        Gate Hall_ => new Gate { system = heavens.system.id, port = heavens.station.id, name = heavens.station.name, hall = true };

        /// <summary>All of the player's own, wherever they are.</summary>
        IEnumerable<Gate> Own_
        {
            get
            {
                foreach (var o in save.outlands)
                {
                    var w = Galaxy.Get(o.system)?.worlds.FirstOrDefault(q => q.id == o.world);
                    if (w == null) continue;
                    foreach (var (site, pad) in o.works.Teleporters)
                    {
                        var (latitude, longitude) = SiteView.PlaceOf(site, pad, Across(w));
                        yield return new Gate { system = o.system, world = o.world, name = pad.text.Length > 0 ? pad.text : "Teleporter", latitude = latitude, longitude = longitude, height = site.height + pad.y };
                    }
                }
            }
        }

        // ------------------------------------------------------------ where to

        void OpenGates(SiteView at, Placed pad)
        {
            Keep();
            Gate self;
            if (haunt.on == null) self = Hall_;
            else
            {
                var (latitude, longitude) = at.PlaceOf(pad);
                self = new Gate { system = heavens.system.id, world = haunt.on.world.id, latitude = latitude, longitude = longitude };
            }
            var p = new CraftPage { title = "TELEPORTER", foot = "Every teleporter reaches your own, and all that you have come across. Your ship follows you.", empty = "It leads nowhere yet. Build another one, or find the one in a station or a town." };
            void Group(string heading, IEnumerable<Gate> gates)
            {
                bool any = false;
                foreach (var g in gates.Where(g => !g.Same(self) && Galaxies.Of(g.system)?.id == Galaxies.Of(heavens.system.id)?.id).OrderBy(g => g.system != heavens.system.id).ThenBy(g => Galaxy.Get(g.system) is StarSystem s ? Galaxy.Distance(heavens.system, s) : int.MaxValue).ThenBy(g => g.world != self.world).ToList())
                {
                    if (!(Galaxy.Get(g.system) is StarSystem system)) continue;
                    if (!any) p.rows.Add(new CraftRow { heading = true, label = heading });
                    any = true;
                    var w = g.hall ? null : system.worlds.FirstOrDefault(q => q.id == g.world);
                    bool same = !g.hall && haunt.on != null && g.system == self.system && g.world == self.world;
                    double metres = same ? Planet.Between(Terra.Direction(self.latitude, self.longitude), Terra.Direction(g.latitude, g.longitude)) / Terra.Radius * haunt.on.radius : 0.0;
                    p.rows.Add(new CraftRow
                    {
                        item = "teleporter", label = g.name, note = same ? metres < 1000.0 ? $"{metres:0} m" : $"{metres / 1000.0:0.0} km" : w != null ? w.name : system.name,
                        about = $"{(w != null ? $"On {w.name}, {w.type.ToLowerInvariant()}" : "In the hall of the station")}\n{system.name}" + (system != heavens.system ? $"  \u00b7  {Galaxy.Distance(heavens.system, system):N0} light years" : "") + (same ? "" : "\n\nYour ship will wait for you there."),
                        chosen = () => { folk.CloseSheet(); Steps(g); }
                    });
                }
            }
            Group("YOUR OWN", Own_);
            Group("STATIONS YOU HAVE BEEN TO", space.gates.Where(g => g.hall));
            Group("GREAT CITIES", space.gates.Where(OfACity));
            Group("TOWNS YOU HAVE BEEN TO", space.gates.Where(g => !g.hall && !OfACity(g)));
            if (at.site.owner.Length == 0) p.rows.Add(new CraftRow { label = "Rename this one", note = pad.text, about = "What the others call this place.", chosen = () => camping.Rename(at, pad) });
            page = Page.None;
            folk.Sheet.Show(p);
        }

        /// <summary>Into it, and out of the other one.</summary>
        void Steps(Gate g)
        {
            if (leaving || dozes || bout.On || !(doing is Doing.Walks or Doing.Ashore)) return;
            bool here_ = !g.hall && on != null && g.system == heavens.system.id && g.world == on.world.id;
            if (!here_ && ToCarax && !save.station.caraxReached) { Sound(thud, 0.4f); folk.Gain("There is no way back. Carax is next", false); return; }
            if (!here_ && !real) { folk.Gain("In the preview they only lead around this world", false); return; }
            Beam.Flash(walker.ground);
            Sound(warp, 0.45f);
            if (here_) { StartCoroutine(Beamed(g, on)); return; }
            StartCoroutine(Away_(g));
        }

        /// <summary>To another place on the same world.</summary>
        IEnumerator Beamed(Gate g, Heavens.Body b)
        {
            doing = Doing.Lands;
            ui.Prompt(null);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            Unmeet();
            Destroy(walker.gameObject);
            walker = null;
            pack = null;
            transform.rotation = Quaternion.identity;
            yield return WakeAshore(b, g);
        }

        /// <summary>To a station or to another world. The scene begins again there, as it does when a save is loaded.</summary>
        IEnumerator Away_(Gate g)
        {
            Keep();
            leaving = true;
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.unscaledDeltaTime / 0.8f)) { ui.Black = black; yield return null; }
            space.system = g.system;
            space.docked = g.hall;
            space.port = g.hall ? g.port : "";
            var way = g.hall ? Vector3.up : (Vector3)(float3)Terra.Direction(g.latitude, g.longitude);
            space.ground = g.hall ? new Grounded() : new Grounded { world = g.world, x = way.x, y = way.y, z = way.z };
            Through = g;
            yield return To(Here);
        }

        /// <summary>Somewhere near that teleporter where the ship can stand: level, dry, and not on anybody's roof.</summary>
        Vector3 Berth(Heavens.Body b, Gate g)
        {
            if (PortOf(g) is Vector3 port) return port;
            var middle = (Vector3)(float3)Terra.Direction(g.latitude, g.longitude);
            var side = Vector3.Cross(middle, Mathf.Abs(middle.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            var other = Vector3.Cross(side, middle);
            var built = Built_(b);
            bool Free(Vector3 way)
            {
                if (built != null)
                    foreach (var s in built.works.sites)
                        foreach (var p in s.pieces)
                        {
                            var (latitude, longitude) = SiteView.PlaceOf(s, p, b.radius);
                            if (((Vector3)(float3)Terra.Direction(latitude, longitude) - way).magnitude * b.radius < 21f) return false;
                        }
                return true;
            }
            for (float far = 26f; far < 190f; far += 12f)
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6f + far;
                    var way = (middle + (side * Mathf.Cos(a) + other * Mathf.Sin(a)) * (far / b.radius)).normalized;
                    if (Level(b, way) && Clear(b, way) && Free(way)) return way;
                }
            return (middle + side * (34f / b.radius)).normalized;
        }
    }
}
