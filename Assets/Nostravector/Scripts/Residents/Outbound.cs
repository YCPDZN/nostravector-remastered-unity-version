using System;
using System.Collections.Generic;
using System.Linq;

namespace Nostravector
{
    /// <summary>
    /// Residents in space. Once somebody has lived in this world for a while they set up a base on a station, most of them near the Sun, and
    /// from then on they spend some of their time there. Like everything else about them it is worked out from the clock and who they
    /// are: the station, the menu and the people themselves always agree on it.
    /// </summary>
    public partial class ResidentLives
    {
        /// <summary>Minutes before the first of them has a base up there, and before the last has.</summary>
        const double Soonest = 20, Latest = 90;
        /// <summary>How many of them have a cabin of their own in the hall. The others have a bunk in the wheel.</summary>
        public const int Cabins = 6;

        readonly Dictionary<string, SpaceStation> ports = new Dictionary<string, SpaceStation>();
        static Dictionary<string, SpaceStation> homes;

        static SpaceStation HomePort(Species species)
        {
            if (homes == null)
            {
                homes = new Dictionary<string, SpaceStation>();
                foreach (var y in Galaxy.Systems) foreach (var w in y.worlds) if (w.kind != "station" && !w.minor && !homes.ContainsKey(w.name)) homes[w.name] = SpaceStation.At(y, w);
            }
            return homes.TryGetValue(Residents.Homeworld(species), out var s) ? s : null;
        }

        static bool Roams(Personality m) => m.Loves("flying") || m.Loves("exploring") || m.Loves("trading");

        /// <summary>The station they have chosen, whether or not they are there yet. Null for those who like it better on the ground.</summary>
        SpaceStation Chosen(Resident r)
        {
            if (ports.TryGetValue(r.id, out var known)) return known;
            float H(string key) => Residents.Hash($"{r.id}|{key}");
            var m = Mind(r);
            SpaceStation s = null;
            if (H("base") < (Roams(m) ? 0.95f : m.Is("lazy") || m.Is("shy") ? 0.45f : 0.72f))
            {
                float where = H("port"), which = H("which");
                T One<T>(IReadOnlyList<T> from) => from[Math.Min((int)(which * from.Count), from.Count - 1)];
                if (r.alignment == Alignment.Villain && where < 0.3f) s = SpaceStation.Den(Galaxy.Sol);
                else if (r.look.species != Species.Human && where > 0.72f) s = HomePort(r.look.species);
                if (s == null)
                    s = where < 0.55f ? SpaceStation.Of(Galaxy.Sol) : where < 0.82f ? SpaceStation.At(Galaxy.Sol, One(Galaxy.Sol.worlds.Where(w => w.kind != "station" && !w.minor).ToList())) : SpaceStation.Of(One(Galaxy.Near(Galaxy.Sol, 14).ToList()));
            }
            return ports[r.id] = s;
        }

        /// <summary>Where they have a base in space. Null until they do.</summary>
        public SpaceStation Port(Resident r, DateTime utc) =>
            Residents.Away(r, utc).TotalMinutes >= Soonest + (Latest - Soonest) * Residents.Hash(r.id + "|settles") ? Chosen(r) : null;

        /// <summary>They spend this stretch of time up there, and not on a journey over the Earth.</summary>
        bool Flies(Resident r, long trip)
        {
            if (Follows(r)) return false;
            var m = Mind(r);
            return Residents.Hash($"{r.id}|sky{trip}") < (Roams(m) ? 0.50f : m.Is("lazy") ? 0.22f : 0.36f) && Port(r, new DateTime((long)(trip * Trip * TimeSpan.TicksPerMinute), DateTimeKind.Utc)) != null;
        }

        /// <summary>
        /// Where they are on such a stretch: on the way up, there, or on the way back. They stay a little into the next one, each as long as they
        /// like, so a station is never left by everybody at once. "late" is when they begin with whatever comes after that.
        /// </summary>
        Stop? Above(Resident r, long trip, DateTime start, double minute, ref double late)
        {
            Stop Up(double until, double along) => new Stop { kind = Stop.Kind.Space, landmark = new Landmark(Chosen(r).name, Terra.HomeLatitude, Terra.HomeLongitude), until = start.AddMinutes(until), aboard = along >= 1.0, along = (float)Math.Min(1.0, along) };
            double Over(long t) => 3 + 14 * Residents.Hash($"{r.id}|over{t}");
            bool was = Flies(r, trip - 1);
            if (Flies(r, trip))
            {
                if (!was && minute < late) return null;
                return Up(Flies(r, trip + 1) ? Trip : Trip + Over(trip), was ? 1.0 : (minute - late) / Way);
            }
            if (!was) return null;
            double leaves = Over(trip - 1);
            if (minute < leaves) return Up(leaves, 1.0);
            if (minute < leaves + Way) return Up(leaves + Way, Math.Min(0.999, (leaves + Way - minute) / Way));
            late = leaves + Way;
            return null;
        }

        /// <summary>What somebody says when they are asked about their friends, and where they have been.</summary>
        public string OfFriends(Speech speech, Resident r, Personality mind)
        {
            var known = Friends(r, DateTime.UtcNow);
            return known.Count == 0 ? speech.Say("friendless", r, mind) : speech.Say("friends", r, mind, known[UnityEngine.Random.Range(0, known.Count)].look.callsign);
        }
        public string OfTravels(Speech speech, Resident r, Personality mind)
        {
            var been = Travelled(r, DateTime.UtcNow, 4);
            return been.Count == 0 ? speech.Say("stay", r, mind) : speech.Of("travel", been[UnityEngine.Random.Range(0, been.Count)].name, r, mind);
        }

        /// <summary>Whoever has a base on that station, in the order in which they get the cabins, and whether they are there now.</summary>
        public List<(Resident who, bool there)> Based(SpaceStation station, DateTime utc) =>
            everyone.Where(r => Port(r, utc) == station).OrderBy(r => r.sentAtUtcTicks).ThenBy(r => r.id, StringComparer.Ordinal)
                .Select(r => (r, Afar(r) == null && !Aboard(r) && Revelling(r) == null && Now(r, utc) is { kind: Stop.Kind.Space, aboard: true })).ToList();
    }
}
