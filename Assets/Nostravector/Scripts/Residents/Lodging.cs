using System;
using System.Collections.Generic;
using System.Linq;

namespace Nostravector
{
    /// <summary>A resident who moved in with the player.</summary>
    [Serializable]
    public class Roommate
    {
        /// <summary>The resident, and the building they live in.</summary>
        public string who = "", site = "";
        /// <summary>When they moved in, and when they last put something in the chest.</summary>
        public long since, paid;
    }

    /// <summary>
    /// Who lives with the player, and where there is room for more. It takes a closed room, and a bed for everybody: one is the player's
    /// own. Whether a building has a closed room is asked of the settlement; everything else is in the save.
    /// </summary>
    public class Lodging
    {
        public const int Most = 6;
        /// <summary>Minutes between two contributions to the household, and how many of them pile up while the game is closed.</summary>
        const double Rent = 30;
        const int Behind = 8;

        static readonly (string item, int count)[] Brings = { ("wood", 3), ("stone", 4), ("coal", 2), ("cloth", 2), ("wood", 2), ("scrap", 3) };

        readonly Works works;
        readonly Settlement town;

        public Lodging(Works works, Settlement town) { this.works = works; this.town = town; works.roommates ??= new List<Roommate>(); }

        public IReadOnlyList<Roommate> All => works.roommates;
        public Roommate Of(Resident r) => works.roommates.Find(m => m.who == r.id);
        public SiteView House(Roommate m) => town.Sites.Find(v => v.site.id == m.site && v.site.owner.Length == 0);

        static int Beds(Site s) => s.pieces.Count(p => p.kind == "bed");
        int Lodgers(Site s) => works.roommates.Count(m => m.site == s.id);

        /// <summary>A building of the player's with a closed room and a bed to spare, or null.</summary>
        public SiteView Room() => works.roommates.Count >= Most ? null : town.Sites.FirstOrDefault(v => v.site.owner.Length == 0 && Beds(v.site) - 1 > Lodgers(v.site) && v.AnyShelter().HasValue);

        public Roommate Take(Resident r, SiteView house, DateTime utc)
        {
            var m = new Roommate { who = r.id, site = house.site.id, since = utc.Ticks, paid = utc.Ticks };
            works.roommates.Add(m);
            return m;
        }

        public void Leave(Resident r) => works.roommates.RemoveAll(m => m.who == r.id);

        /// <summary>Those whose bed or whose roof is gone. The last to move in is the first without one.</summary>
        public List<Roommate> Homeless(IReadOnlyList<Resident> residents)
        {
            var out_ = new List<Roommate>();
            foreach (var m in works.roommates)
            {
                var v = House(m);
                if (v == null || residents.All(r => r.id != m.who) || works.roommates.TakeWhile(o => o != m).Count(o => o.site == m.site) >= Beds(v.site) - 1) out_.Add(m);
            }
            // A wall that is being moved is no reason to go, but no room at all is.
            foreach (var m in works.roommates) if (!out_.Contains(m) && !House(m).AnyShelter().HasValue) out_.Add(m);
            foreach (var m in out_) works.roommates.Remove(m);
            return out_;
        }

        /// <summary>What a roommate owes by now. It counts as paid.</summary>
        public List<(string item, int count)> Due(Roommate m, DateTime utc)
        {
            var parcel = new List<(string, int)>();
            int times = (int)Math.Min(Behind, (utc.Ticks - m.paid) / (double)TimeSpan.TicksPerMinute / Rent);
            if (times <= 0) return parcel;
            for (int i = 0; i < times; i++)
            {
                var (item, count) = Brings[(int)(Residents.Hash($"{m.who}|{m.paid}|{i}") * Brings.Length) % Brings.Length];
                int at = parcel.FindIndex(p => p.Item1 == item);
                if (at < 0) parcel.Add((item, count)); else parcel[at] = (item, parcel[at].Item2 + count);
            }
            m.paid = utc.Ticks;
            return parcel;
        }

        /// <summary>The chest of their household, or null.</summary>
        public Placed Chest(Roommate m) => House(m)?.site.pieces.Find(p => p.kind == "chest");
    }
}
