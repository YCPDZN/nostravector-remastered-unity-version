using System;
using System.Collections.Generic;
using System.Linq;

namespace Nostravector
{
    /// <summary>Somewhere on Earth that is worth the journey.</summary>
    public class Landmark
    {
        public string name;
        public double latitude, longitude;
        public Landmark(string name, double latitude, double longitude) { this.name = name; this.latitude = latitude; this.longitude = longitude; }
    }

    /// <summary>Where somebody is right now and what they are at.</summary>
    public struct Stop
    {
        public enum Kind { Station, House, Going, There, Returning, Space }
        public Kind kind;
        /// <summary>Where they travel to. At home it is the player's house for a roommate, the base for a member of the guild when it has one, and null for everybody else.</summary>
        public Landmark landmark;
        /// <summary>On the way: 0 when they set off, 1 when they arrive.</summary>
        public float along;
        /// <summary>When it ends.</summary>
        public DateTime until;
        /// <summary>The one they went with, or null.</summary>
        public Resident with;
        public bool Away => kind >= Kind.Going;
        /// <summary>In space: they are at their base, and not on the way up or down.</summary>
        public bool aboard;
    }

    /// <summary>
    /// What residents do with their time: they gather at the lantern, build a house, make friends and travel the Earth with them.
    /// All of it is worked out from the clock, their ids and who they are, so the map, the menu, the sign at their door and the people
    /// themselves always agree, and it goes on while the game is closed.
    /// </summary>
    public partial class ResidentLives
    {
        /// <summary>Minutes: how long a journey takes with the way there and back, how long the way is, and how often they change places by the station.</summary>
        public const double Trip = 40, Way = 5, Slot = 4;
        const double Settling = 15, BuildAfter = 2, SecondsPerPiece = 40;
        const int MostFriends = 5;

        /// <summary>The cities and wonders, and the wild places in between.</summary>
        public static readonly Landmark[] Landmarks = Sights.All.Select(s =>
        {
            var (latitude, longitude) = s.Place(s.meetX, s.meetZ);
            return new Landmark(s.name.StartsWith("The ") ? "the " + s.name.Substring(4) : s.name, latitude, longitude);
        }).Concat(new[]
        {
            new Landmark("the Serengeti", -2.4, 34.8), new Landmark("Kilimanjaro", -3.2, 37.2), new Landmark("Table Mountain", -33.6, 19.0), new Landmark("the Alps", 46.5, 9.0),
            new Landmark("the Sami country", 67.5, 22.0), new Landmark("Mount Fuji", 35.6, 138.5), new Landmark("the Mongolian steppe", 46.5, 103.0), new Landmark("Lake Baikal", 52.5, 106.0),
            new Landmark("the Mekong", 15.0, 104.5), new Landmark("Uluru", -25.3, 131.0), new Landmark("the Blue Mountains", -33.4, 149.8), new Landmark("the Amazon", -4.0, -62.0),
            new Landmark("the Atacama", -23.2, -68.5), new Landmark("Patagonia", -48.0, -71.0), new Landmark("the Grand Canyon", 36.1, -112.1), new Landmark("the Great Plains", 41.0, -100.0),
            new Landmark("Alaska", 64.5, -150.0), new Landmark("the Greenland ice", 70.0, -42.0), new Landmark("the South Pole", -89.6, 0.0)
        }).ToArray();

        readonly IReadOnlyList<Resident> everyone;
        readonly Dictionary<string, Personality> minds = new Dictionary<string, Personality>();
        readonly Dictionary<string, List<Resident>> friends = new Dictionary<string, List<Resident>>();
        readonly Dictionary<string, Landmark> lodges = new Dictionary<string, Landmark>();
        readonly Works works;
        readonly Guild guild;
        Landmark camp;
        long reckoned = -1;

        /// <param name="works">What the player has built, for those who live with them.</param>
        /// <param name="guild">The player's guild, for those who moved with it.</param>
        public ResidentLives(IReadOnlyList<Resident> everyone, Works works, Guild guild) { this.everyone = everyone; this.works = works; this.guild = guild; }

        /// <summary>Where the guild lives. Null while that is by the lantern, where everybody else is.</summary>
        public Landmark Base
        {
            get
            {
                if (guild == null || !guild.Formed || !guild.based) return camp = null;
                string name = $"the base of {guild.name}" + (guild.Abroad ? " on " + guild.place : "");
                if (camp == null || camp.latitude != guild.latitude || camp.longitude != guild.longitude) camp = new Landmark(name, guild.latitude, guild.longitude);
                camp.name = name;
                return camp;
            }
        }

        /// <summary>They have left their plot by the lantern for the guild's base.</summary>
        public bool Moved(Resident r) => guild != null && guild.based && guild.Has(r.id);
        /// <summary>They go where the player goes.</summary>
        public bool Follows(Resident r) => guild != null && guild.Follows(r.id) || Visiting(r);
        /// <summary>Whoever has just been made in the middle of the game, and is with the player for their first minutes.</summary>
        public Func<Resident, bool> Visiting = _ => false;
        /// <summary>Whoever is at the party in the player's house (Revels.cs): where that is, and whether it is on another world. Null for everybody else.</summary>
        public Func<Resident, (Landmark place, bool abroad)?> Revelling = _ => null;

        /// <summary>The player's own house, for a resident who moved in there. Null for everybody else.</summary>
        public Landmark Lodge(Resident r)
        {
            var m = works?.roommates?.Find(o => o.who == r.id);
            var site = m != null ? works.sites.Find(s => s.id == m.site) : null;
            if (site == null) return null;
            if (!lodges.TryGetValue(site.id, out var home)) lodges[site.id] = home = new Landmark("your place", site.latitude, site.longitude);
            return home;
        }

        /// <summary>The player's house on another world, for a resident who moved in there. They are on Earth no more. Null for everybody else.</summary>
        public Landmark Afar(Resident r)
        {
            var m = works?.roommates?.Find(o => o.who == r.id);
            if (m == null || string.IsNullOrEmpty(m.world)) return null;
            if (lodges.TryGetValue(m.world, out var home)) return home;
            return lodges[m.world] = new Landmark("your place on " + WorldName(m.world), Terra.HomeLatitude, Terra.HomeLongitude);
        }

        /// <summary>They were told to stay on the player's ship, and live there until they are told otherwise.</summary>
        public bool Aboard(Resident r) => works?.aboard?.Contains(r.id) == true;
        static readonly Landmark ship = new Landmark("your ship", Terra.HomeLatitude, Terra.HomeLongitude);

        /// <summary>"sol/mars" is Mars, and "sol/#mars" the station there.</summary>
        public static string WorldName(string key)
        {
            int cut = key.IndexOf('/');
            string id = key.Substring(cut + 1);
            var system = cut > 0 ? Galaxy.Get(key.Substring(0, cut)) : null;
            return system?.worlds.FirstOrDefault(w => w.id == id.TrimStart('#'))?.name ?? system?.name ?? "Earth";
        }

        /// <summary>Every house of the player's in which somebody else lives as well.</summary>
        public IEnumerable<Landmark> Lodges => everyone.Select(Lodge).Where(l => l != null).Distinct();

        /// <summary>They have become somebody else, and everybody has to look again.</summary>
        public void Changed(Resident r) { minds.Remove(r.id); reckoned = -1; }
        /// <summary>No house of their own, and no room in the player's.</summary>
        public bool Homeless(Resident r) => Mind(r).Is("homeless") && works?.roommates?.Exists(m => m.who == r.id) != true;
        public Personality Mind(Resident r) => minds.TryGetValue(r.id, out var m) ? m : minds[r.id] = new Personality(r);

        // ------------------------------------------------------------ friends

        /// <summary>How well two of them would get on, about -0.4 to 1.4.</summary>
        public float Liking(Resident a, Resident b)
        {
            bool first = string.CompareOrdinal(a.id, b.id) < 0;
            float luck = Residents.Hash(first ? $"{a.id}+{b.id}" : $"{b.id}+{a.id}");
            Personality m = Mind(a), n = Mind(b);
            float same = m.likes.Any(n.Loves) ? 0.18f : 0f, manner = m.traits.Any(n.Is) ? 0.08f : 0f, shy = m.Is("shy") || n.Is("shy") ? -0.08f : 0f, warm = m.Is("kind") || n.Is("kind") || m.Is("charming") || n.Is("charming") ? 0.07f : 0f;
            float side = a.alignment == b.alignment ? 0.10f : a.alignment != Alignment.Neutral && b.alignment != Alignment.Neutral ? -0.45f : 0f;
            // Somebody who hates everybody else has no friends among them
            float people = a.look.species != b.look.species && (m.Is("xenophobe") || n.Is("xenophobe")) ? -0.7f : a.look.species != b.look.species && (m.Is("xenophile") || n.Is("xenophile")) ? 0.12f : 0f;
            // She is fond of all of them
            float fond = m.Is("hoe") && Nature.Man(b.look) && !Nature.Young(b.personality) || n.Is("hoe") && Nature.Man(a.look) && !Nature.Young(a.personality) ? 0.25f : 0f;
            return luck + same + manner + shy + warm + side + people + fond;
        }

        /// <summary>Friendship takes time: up to two hours of living in the same world.</summary>
        static double Knows(Resident a, Resident b) => 10.0 + 110.0 * Residents.Hash(string.CompareOrdinal(a.id, b.id) < 0 ? $"{a.id}~{b.id}" : $"{b.id}~{a.id}");

        void Reckon(DateTime utc)
        {
            // Who is friends with whom changes slowly, and with hundreds of them it is a lot to weigh.
            long minute = utc.Ticks / TimeSpan.TicksPerMinute;
            if (reckoned == minute) return;
            reckoned = minute;
            friends.Clear();
            var close = new List<(float liking, Resident who)>[everyone.Count];
            for (int i = 0; i < everyone.Count; i++) close[i] = new List<(float, Resident)>();
            for (int i = 0; i < everyone.Count; i++)
                for (int j = i + 1; j < everyone.Count; j++)
                {
                    Resident a = everyone[i], b = everyone[j];
                    float liking = Liking(a, b);
                    if (liking < 0.62f || Math.Min(Residents.Away(a, utc).TotalMinutes, Residents.Away(b, utc).TotalMinutes) < Knows(a, b)) continue;
                    close[i].Add((liking, b));
                    close[j].Add((liking, a));
                }
            // The best few of them. Only counts when both think so, or friendship would be one-sided.
            var best = close.Select(c => c.OrderByDescending(f => f.liking).Take(MostFriends).Select(f => f.who).ToList()).ToArray();
            var index = new Dictionary<string, int>();
            for (int i = 0; i < everyone.Count; i++) index[everyone[i].id] = i;
            for (int i = 0; i < everyone.Count; i++) friends[everyone[i].id] = best[i].Where(f => best[index[f.id]].Contains(everyone[i])).ToList();
        }

        /// <summary>The best friend comes first.</summary>
        public IReadOnlyList<Resident> Friends(Resident r, DateTime utc)
        {
            Reckon(utc);
            return friends.TryGetValue(r.id, out var list) ? list : (IReadOnlyList<Resident>)Array.Empty<Resident>();
        }

        // ------------------------------------------------------------ journeys

        /// <summary>Everybody's journeys begin at times of their own, except that friends set off together: so all of them share one clock.</summary>
        static long TripAt(DateTime utc) => (long)Math.Floor(utc.Ticks / (double)TimeSpan.TicksPerMinute / Trip);

        bool Sets(Resident r, long trip)
        {
            if (Flies(r, trip)) return false;
            var m = Mind(r);
            float often = m.Loves("exploring") || m.Loves("flying") ? 0.42f : m.Is("curious") || m.Is("bold") ? 0.32f : m.Is("lazy") ? 0.12f : 0.22f;
            // They have to have been here for the whole of it.
            var start = new DateTime((long)(trip * Trip * TimeSpan.TicksPerMinute), DateTimeKind.Utc);
            return Residents.Away(r, start).TotalMinutes >= Settling && Residents.Hash($"{r.id}|trip{trip}") < often;
        }

        static Landmark Goal(Resident leader, long trip) => Landmarks[Math.Min((int)(Residents.Hash($"{leader.id}|to{trip}") * Landmarks.Length), Landmarks.Length - 1)];

        /// <summary>Where they are off to in one of the slots, and who leads the way. Null for staying.</summary>
        (Landmark to, Resident with) Journey(Resident r, long trip, DateTime utc)
        {
            if (Flies(r, trip)) return (null, null);
            if (Sets(r, trip)) return (Goal(r, trip), null);
            // Those who would have stayed can be talked into it by a friend.
            foreach (var f in Friends(r, utc))
                if (!Follows(f) && Sets(f, trip) && Residents.Away(r, utc).TotalMinutes > Settling + Trip && Residents.Hash($"{r.id}|with{f.id}{trip}") < 0.35f) return (Goal(f, trip), f);
            return (null, null);
        }

        public Stop Now(Resident r, DateTime utc)
        {
            long trip = TripAt(utc);
            // Whoever follows the player has no plans of their own.
            if (Follows(r)) return new Stop { landmark = Base, kind = Stop.Kind.Station, until = utc.AddMinutes(1) };
            if (Revelling(r) is (Landmark party, bool abroad)) return new Stop { landmark = party, kind = abroad ? Stop.Kind.Space : Stop.Kind.House, aboard = abroad, along = 1f, until = utc.AddMinutes(1) };
            if ((Aboard(r) ? ship : Afar(r)) is Landmark far) return new Stop { landmark = far, kind = Stop.Kind.Space, aboard = true, along = 1f, until = utc.AddMinutes(1) };
            // A resident's own few minutes of delay, so not all of them leave in the same instant.
            double late = 2.5 * Residents.Hash(r.id + "|late"), minute = utc.Ticks / (double)TimeSpan.TicksPerMinute - trip * Trip;
            var start = new DateTime((long)(trip * Trip * TimeSpan.TicksPerMinute), DateTimeKind.Utc);
            if (Above(r, trip, start, minute, ref late) is Stop up) return up;
            var (to, with) = Journey(r, trip, utc);
            if (to != null && minute >= late)
            {
                var stop = new Stop { landmark = to, with = with, until = start.AddMinutes(Trip) };
                if (minute < late + Way) { stop.kind = Stop.Kind.Going; stop.along = (float)((minute - late) / Way); }
                else if (minute > Trip - Way) { stop.kind = Stop.Kind.Returning; stop.along = (float)((Trip - minute) / Way); }
                else stop.kind = Stop.Kind.There;
                return stop;
            }
            long slot = (long)(utc.Ticks / (double)TimeSpan.TicksPerMinute / Slot);
            bool newcomer = Residents.Away(r, utc).TotalMinutes < Settling;
            var lodge = Lodge(r);
            bool house = (!newcomer || lodge != null) && !Homeless(r) && Residents.Hash($"{r.id}|{slot}|home") < (lodge != null ? 0.72f : Mind(r).Is("shy") ? 0.55f : 0.36f);
            return new Stop { landmark = house && lodge != null ? lodge : Moved(r) ? Base : null, kind = house ? Stop.Kind.House : Stop.Kind.Station, until = new DateTime((long)((slot + 1) * Slot * TimeSpan.TicksPerMinute), DateTimeKind.Utc) };
        }

        /// <summary>The last few places they have been to.</summary>
        public List<Landmark> Travelled(Resident r, DateTime utc, int most)
        {
            var been = new List<Landmark>();
            long trip = TripAt(utc);
            for (long t = trip - 1; t > trip - 400 && been.Count < most; t--)
            {
                if (Residents.Away(r, new DateTime((long)(t * Trip * TimeSpan.TicksPerMinute), DateTimeKind.Utc)).TotalMinutes < 0) break;
                var to = Journey(r, t, utc).to;
                if (to != null && !been.Contains(to)) been.Add(to);
            }
            return been;
        }

        /// <summary>Whoever has beamed over to the player to help with their house.</summary>
        public Func<Resident, bool> Helping = _ => false;

        /// <summary>For the menu, the map and the sign: "On the way to the Alps with Vega".</summary>
        public string Words(Resident r, DateTime utc)
        {
            if (Helping(r)) return "Helping you with your house";
            if (Follows(r)) return "Following you";
            if (Revelling(r) is (Landmark party, _)) return "Partying at " + party.name;
            if (Aboard(r)) return "Aboard your ship";
            if (Afar(r) is Landmark far) return "At " + far.name;
            var stop = Now(r, utc);
            string with = stop.with != null ? " with " + Speech.Name(stop.with.look.callsign) : "";
            return stop.kind switch
            {
                Stop.Kind.Station or Stop.Kind.House when stop.landmark != null && stop.landmark == Base => $"{(stop.kind == Stop.Kind.House ? "At their house by" : "At")} {stop.landmark.name}",
                Stop.Kind.Station => "By the lantern in Antarctica",
                Stop.Kind.House when stop.landmark != null => "At your place",
                Stop.Kind.House => HouseOf(r) >= 0 ? "At their house in Antarctica" : "In the station in Antarctica",
                Stop.Kind.Space => stop.aboard ? $"At their base on {stop.landmark.name}, in space" : $"In space, on the way {(stop.until - utc < TimeSpan.FromMinutes(Trip / 2) ? "back from" : "to")} {stop.landmark.name}",
                Stop.Kind.Going => $"On the way to {stop.landmark.name}{with}",
                Stop.Kind.Returning => $"On the way back from {stop.landmark.name}{with}",
                _ => $"At {stop.landmark.name}{with}"
            };
        }

        /// <summary>Where that is on the planet. The way there is a straight flight.</summary>
        public static (double latitude, double longitude) Place(Stop stop, (double latitude, double longitude) home)
        {
            if (!stop.Away || stop.kind == Stop.Kind.Space) return home;
            if (stop.kind == Stop.Kind.There) return (stop.landmark.latitude, stop.landmark.longitude);
            var a = Terra.Direction(home.latitude, home.longitude);
            var b = Terra.Direction(stop.landmark.latitude, stop.landmark.longitude);
            double angle = Math.Acos(Math.Max(-1.0, Math.Min(1.0, a.x * b.x + a.y * b.y + a.z * b.z))), s = Math.Sin(angle);
            if (s < 1e-6) return home;
            return Terra.Place(a * (Math.Sin((1.0 - stop.along) * angle) / s) + b * (Math.Sin(stop.along * angle) / s));
        }

        // ------------------------------------------------------------ houses

        /// <summary>Only so many plots around the lantern. Whoever comes later has a bunk in the station.</summary>
        public const int MostHouses = 80;

        /// <summary>Which plot is theirs, in the order they arrived. -1 for none.</summary>
        public int HouseOf(Resident r)
        {
            if (Homeless(r)) return -1;
            for (int i = 0; i < everyone.Count && i < MostHouses; i++) if (everyone[i].id == r.id) return i;
            return -1;
        }

        /// <summary>How much of the house stands: a piece every forty seconds, more storeys the longer they live here, and what the player helped with.</summary>
        public static List<Placed> House(Resident r, DateTime utc)
        {
            double minutes = Residents.Away(r, utc).TotalMinutes, start = BuildAfter;
            int count = 0;
            foreach (var (size, level) in new[] { (1, 1), (2, 25), (3, 60) })
            {
                // Each part waits for the time it takes to get from the level they were sent with to this one, and for the part before it.
                // How far the player is does not matter here, so nobody's upper floor comes and goes with whoever is played.
                start = Math.Max(start, Math.Max(0, level - Math.Max(1, r.level)) * Residents.LevelMinutes);
                if (minutes <= start) break;
                int whole = Plan(r, size).Count, up = (int)Math.Min(whole - count, (minutes - start) * 60.0 / SecondsPerPiece);
                start += (whole - count) * SecondsPerPiece / 60.0;
                count += up;
            }
            // Whatever the player put up is there on top of that.
            return Plan(r, 3).Take(count + Math.Max(0, r.helped)).ToList();
        }

        public static bool Finished(Resident r, DateTime utc) => House(r, utc).Count >= Plan(r, 1).Count;

        /// <summary>How far the middle of the house lies from its first cell, both ways.</summary>
        public const float Middle = Pieces.Cell * 0.5f;

        /// <summary>
        /// The whole house in the order it goes up. Two cells by two; the second storey stands on the first and is reached by stairs at
        /// the side, the third plan adds a balcony on the roof. The door looks towards the lantern, which is where -z points.
        /// </summary>
        public static List<Placed> Plan(Resident r, int size)
        {
            string low = r.alignment == Alignment.Hero ? "wood" : r.alignment == Alignment.Villain ? "obsidian" : "stone";
            string high = r.alignment == Alignment.Hero ? "solar" : r.alignment == Alignment.Villain ? "bedrock" : "metal";
            bool mirror = Residents.Hash(r.id + "|mirror") < 0.5f;
            int look = (int)(Residents.Hash(r.id + "|front") * 3f);
            var all = new List<Placed>();
            void Put(string kind, string matter, float x, float y, float z, float turn = 0f, string text = "")
            {
                x *= Pieces.Cell; z *= Pieces.Cell;
                if (mirror) { x = Middle * 2f - x; turn = -turn; }
                all.Add(new Placed { kind = kind, matter = matter, x = x, y = y * Pieces.Storey, z = z, turn = turn, text = text });
            }
            foreach (int x in new[] { 0, 1 }) foreach (int z in new[] { 0, 1 }) Put("floor", low, x, 0f, z);
            Put("sign", "", -0.62f, 0f, -0.85f, 0f, " ");
            Put("wall", low, 0f, 0f, 1.5f); Put("window", low, 1f, 0f, 1.5f);
            Put(look == 0 ? "window" : "wall", low, -0.5f, 0f, 1f, 90f); Put("wall", low, -0.5f, 0f, 0f, 90f);
            Put("window", low, 1.5f, 0f, 1f, 90f); Put("wall", low, 1.5f, 0f, 0f, 90f);
            Put("door", low, 0f, 0f, -0.5f); Put(look == 1 ? "wall" : "window", low, 1f, 0f, -0.5f);
            foreach (int z in new[] { 1, 0 }) foreach (int x in new[] { 0, 1 }) Put("roof", low, x, 1f, z);
            Put("lantern", "", 0.45f, 0f, -0.68f);
            Put("bed", "", 1.12f, 0f, 1f, 180f); Put("table", "", -0.12f, 0f, 1.24f); Put("chest", "", 1.2f, 0f, -0.3f, 180f);
            Put("lantern", "", 0.45f, 0f, 1.32f);
            if (size < 2) return all;
            Put("floor", low, 2f, 0f, 0f); Put("floor", low, 2f, 0f, 1f); Put("stairs", low, 2f, 0f, 0f); Put("pillar", low, 2.5f, 0f, 1.5f); Put("roof", low, 2f, 1f, 1f);
            foreach (int x in new[] { 0, 1 }) { Put(x == look ? "wall" : "window", high, x, 1f, 1.5f); Put(x == 0 ? "window" : "wall", high, x, 1f, -0.5f); }
            Put("wall", high, -0.5f, 1f, 1f, 90f); Put("window", high, -0.5f, 1f, 0f, 90f); Put("wall", high, 1.5f, 1f, 0f, 90f); Put("door", high, 1.5f, 1f, 1f, 90f);
            foreach (int z in new[] { 1, 0 }) foreach (int x in new[] { 0, 1 }) Put("roof", high, x, 2f, z);
            Put("railing", low, 2.5f, 1f, 1f, 90f); Put("railing", low, 2f, 1f, 1.5f); Put("lantern", "", 0.5f, 1f, 1.3f); Put("mannequin", "", -0.2f, 1f, 1.2f);
            if (size < 3) return all;
            foreach (int x in new[] { 0, 1 }) { Put("railing", high, x, 2f, -0.5f); Put("railing", high, x, 2f, 1.5f); }
            foreach (int z in new[] { 0, 1 }) { Put("railing", high, -0.5f, 2f, z, 90f); Put("railing", high, 1.5f, 2f, z, 90f); }
            Put("lantern", "", -0.35f, 2f, -0.35f); Put("lantern", "", 1.35f, 2f, 1.35f); Put("lantern", "", 1.35f, 2f, -0.35f); Put("lantern", "", -0.35f, 2f, 1.35f);
            return all;
        }
    }
}
