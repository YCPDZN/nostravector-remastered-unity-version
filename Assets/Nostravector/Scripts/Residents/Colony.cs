using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The base of the guild: a lantern and a sign where the player said so, and the members' houses around it with their doors towards
    /// the middle. They bring their houses along from Antarctica and put them up again within a few minutes. Like the houses by the
    /// station all of it follows from the save, and nothing of it is kept there but the plots.
    /// </summary>
    public class Colony
    {
        const float Nearest = 24f, Apart = 18f, Dry = 1f;
        const int Rings = 7;
        /// <summary>Metres between the lowest and the highest ground under a house, and what is put up with where there is nothing better.</summary>
        static readonly float[] Steepest = { 1.9f, 3.4f };
        /// <summary>Seconds for a piece they have brought along.</summary>
        const double Quick = 2.5;
        const string Heart = "guild";

        readonly Planet planet;
        readonly Settlement town;
        readonly Guild guild;
        readonly Func<string, Resident> person;
        readonly Func<Resident, DateTime, string> says;
        readonly Func<double3, bool> taken;
        readonly string system, world;
        readonly float dry;
        readonly Dictionary<string, SiteView> houses = new Dictionary<string, SiteView>();
        SiteView heart;
        int turn;

        /// <param name="says">What is on the sign beside somebody's door.</param>
        public Colony(Planet planet, Settlement town, Guild guild, Func<string, Resident> person, Func<Resident, DateTime, string> says) : this(planet, town, guild, person, says, "", "", Sights.Covers, Dry) { }

        /// <summary>On another world.</summary>
        /// <param name="taken">Somebody lives there already.</param>
        /// <param name="dry">Metres above the sea from which on somebody can live there.</param>
        public Colony(Planet planet, Settlement town, Guild guild, Func<string, Resident> person, Func<Resident, DateTime, string> says, string system, string world, Func<double3, bool> taken, float dry)
        {
            this.planet = planet; this.town = town; this.guild = guild; this.person = person; this.says = says; this.system = system; this.world = world; this.taken = taken; this.dry = dry;
        }

        // ------------------------------------------------------------ where there is room

        /// <summary>The spot so many metres east and north of another one.</summary>
        (double latitude, double longitude) Beside(double latitude, double longitude, float east, float north)
        {
            var d = Terra.Direction(latitude, longitude);
            var up = Planet.North(d);
            return Terra.Place(math.normalize(d * planet.Size + math.cross(d, up) * east + up * north));
        }

        float Height(double latitude, double longitude) => planet.GroundAt(latitude, longitude);

        /// <summary>A plot for every member there could ever be, or null when the ground is no good.</summary>
        public List<Vector2> Survey(double latitude, double longitude)
        {
            var built = town.Works.sites.Select(s => Terra.Direction(s.latitude, s.longitude)).ToList();
            float Ground(float x, float z) { var (la, lo) = Beside(latitude, longitude, x, z); return Height(la, lo); }
            bool Free(Vector2 p)
            {
                var (la, lo) = Beside(latitude, longitude, p.x, p.y);
                var d = Terra.Direction(la, lo);
                return !taken(d) && !built.Exists(b => Planet.Between(b, d) * (planet.Size / Terra.Radius) < 11.0);
            }
            return Ground(0f, 0f) < dry ? null : Plots(Ground, Free, Guild.Most, dry);
        }

        /// <summary>The plots lie in rings around the middle, the nearest first, on ground that is dry and as level as there is.</summary>
        /// <param name="ground">Metres above the sea, so many metres east and north of the middle.</param>
        public static List<Vector2> Plots(Func<float, float, float> ground, Func<Vector2, bool> free, int count, float dry = Dry)
        {
            foreach (float steepest in Steepest)
            {
                var plots = new List<Vector2>();
                for (int ring = 0; ring < Rings; ring++)
                {
                    float far = Nearest + ring * Apart;
                    int around = Mathf.FloorToInt(Mathf.PI * 2f * far / Apart);
                    for (int step = 0; step < around; step++)
                    {
                        // Alternate sides, so the first few are not all in a row.
                        float a = ((step % 2 == 0 ? step / 2 : -(step + 1) / 2) + (ring % 2) * 0.5f) * Mathf.PI * 2f / around;
                        var p = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * far;
                        if (!free(p)) continue;
                        var (low, high) = Under(ground, p);
                        if (low < dry || high - low > steepest) continue;
                        plots.Add(p);
                        if (plots.Count == count) return plots;
                    }
                }
            }
            return null;
        }

        /// <summary>The lowest and highest ground under a house and the path to its door.</summary>
        static (float low, float high) Under(Func<float, float, float> ground, Vector2 p)
        {
            Vector2 ahead = p.normalized, side = new Vector2(ahead.y, -ahead.x);
            float low = float.PositiveInfinity, high = float.NegativeInfinity;
            for (int x = -3; x <= 3; x++)
                for (int z = -2; z <= 2; z++)
                {
                    var q = p + side * (x * 2.4f) + ahead * (z * 1.9f);
                    float h = ground(q.x, q.y);
                    low = Mathf.Min(low, h); high = Mathf.Max(high, h);
                }
            return (low, high);
        }

        // ------------------------------------------------------------ building it

        /// <summary>Puts everything where it belongs now: after the game was loaded, when they have moved, and when somebody joins or leaves.</summary>
        public void Raise(DateTime utc)
        {
            Clear();
            if (!guild.At(system, world)) return;
            float ground = Height(guild.latitude, guild.longitude);
            var (la, lo) = Beside(guild.latitude, guild.longitude, 1.7f, 0f);
            var middle = new Site { id = Heart, owner = Heart, latitude = guild.latitude, longitude = guild.longitude, height = ground + 0.02f };
            middle.pieces.Add(new Placed { kind = "lantern" });
            middle.pieces.Add(new Placed { kind = "sign", x = 1.7f, y = Height(la, lo) - ground, text = guild.name + "\nOur base" });
            heart = town.Adopt(middle);
            foreach (var m in guild.members)
            {
                var r = person(m.id);
                if (r == null || m.plot < 0 || m.plot >= guild.plots.Count) continue;
                Vector2 at = guild.plots[m.plot], ahead = at.normalized, side = new Vector2(ahead.y, -ahead.x), corner = at - (ahead + side) * ResidentLives.Middle;
                (la, lo) = Beside(guild.latitude, guild.longitude, corner.x, corner.y);
                float high = Under((x, z) => { var (a, b) = Beside(guild.latitude, guild.longitude, x, z); return Height(a, b); }, at).high;
                var site = new Site { id = "guild." + r.id, owner = r.id, latitude = la, longitude = lo, turn = Mathf.Atan2(at.x, at.y) * Mathf.Rad2Deg, height = high + 0.10f };
                Fill(site, r, utc);
                houses[r.id] = town.Adopt(site);
            }
        }

        public void Clear()
        {
            if (heart != null) town.Abandon(heart);
            foreach (var v in houses.Values) town.Abandon(v);
            heart = null;
            houses.Clear();
        }

        /// <summary>True when something about the house has changed.</summary>
        bool Fill(Site site, Resident r, DateTime utc)
        {
            var pieces = ResidentLives.House(r, utc);
            int unpacked = 1 + (int)Math.Min(10000.0, Math.Max(0.0, (utc.Ticks - guild.movedAt) / (double)TimeSpan.TicksPerSecond / Quick));
            if (pieces.Count > unpacked) pieces.RemoveRange(unpacked, pieces.Count - unpacked);
            var sign = pieces.Find(p => p.kind == "sign");
            if (sign != null) sign.text = says(r, utc);
            if (site.pieces.Count == pieces.Count && site.pieces.Find(p => p.kind == "sign")?.text == sign?.text) return false;
            site.pieces = pieces;
            return true;
        }

        /// <summary>Looks after one house at a time. Call it a few times a second.</summary>
        public void Tick(DateTime utc)
        {
            if (houses.Count == 0) return;
            string id = guild.members[turn++ % guild.members.Count].id;
            if (person(id) is Resident r) Refresh(r, utc);
        }

        public void Refresh(Resident r, DateTime utc)
        {
            if (!houses.TryGetValue(r.id, out var v) || !Fill(v.site, r, utc)) return;
            if (v.Drawn) town.Redraw(v); else v.Changed();
        }

        // ------------------------------------------------------------ for whoever asks

        /// <summary>The lantern in the middle, in the scene. Null while they live somewhere else.</summary>
        public Vector3? Hearth => heart != null ? heart.at : (Vector3?)null;

        static Vector3 Middle(SiteView v) => v.Scene(new Vector3(ResidentLives.Middle, 0f, ResidentLives.Middle));

        /// <summary>Whose house stands within so many metres, counted from its middle. Null for nobody's.</summary>
        public Resident At(Vector3 p, float within)
        {
            string best = null;
            foreach (var h in houses)
            {
                var gap = Middle(h.Value) - p;
                float far = new Vector2(gap.x, gap.z).magnitude;
                if (far < within && Mathf.Abs(gap.y) < 9f) { within = far; best = h.Key; }
            }
            return best != null ? person(best) : null;
        }

        /// <summary>The middle of their house in the scene. Null for nobody's.</summary>
        public Vector3? House(Resident r) => houses.TryGetValue(r.id, out var v) ? Middle(v) : (Vector3?)null;

        /// <summary>In front of their door, in the scene. Null for nobody's.</summary>
        public Vector3? Porch(Resident r) => houses.TryGetValue(r.id, out var v) && v.site.pieces.Count > 0 ? v.Scene(new Vector3(ResidentLives.Middle, 0f, ResidentLives.Middle - 6.2f)) : (Vector3?)null;

        public (double latitude, double longitude)? Place(Resident r) => houses.TryGetValue(r.id, out var v) && v.site.pieces.Count > 0 ? (v.site.latitude, v.site.longitude) : ((double, double)?)null;
    }
}
