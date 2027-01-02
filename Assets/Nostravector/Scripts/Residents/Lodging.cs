using System;
using System.Collections.Generic;
using System.Linq;

namespace Nostravector
{
    /// <summary>
    /// Somebody from a city who rents a room from the player, or lets one to them. Townspeople are thought up anew every day, so whoever
    /// matters for longer than that is written down here.
    /// </summary>
    [Serializable]
    public class Townsperson
    {
        public string id = "", trade = "";
        public WandererLook look = new WandererLook();
        public Alignment alignment = Alignment.Neutral;
        /// <summary>What has become of them. Empty for whoever is still as they were.</summary>
        public string personality = "";
        /// <summary>The city they are from, and the corner of it where they are found.</summary>
        public string city = "";
        /// <summary>The star system and the world or station that is on, as in "sol/mars" and "sol/#mars". Empty for Earth.</summary>
        public string world = "";
        public double latitude, longitude;
        public float roam = 4f;
        /// <summary>The resident whose house they live in, since that one moved in with the player. Empty while they live in their city.</summary>
        public string house = "";
        /// <summary>The resident has come back. The house is theirs again, and this one is no landlord any more but their tenant.</summary>
        public bool under;

        [NonSerialized] Stranger person;
        /// <summary>The same one every time, because a crowd tells people apart by that.</summary>
        public Stranger Person => person ??= new Stranger { id = id, trade = trade, alignment = alignment, look = look, personality = personality, sentAtUtcTicks = DateTime.UtcNow.Ticks };

        public static Townsperson Of(Stranger s, string city, (double latitude, double longitude) at, float roam) =>
            new Townsperson { id = s.id, trade = s.trade, look = s.look.Clone(), alignment = s.alignment, personality = s.personality ?? "", city = city, latitude = at.latitude, longitude = at.longitude, roam = roam, person = s };
    }

    /// <summary>Somebody who lives with the player: a resident as a roommate, or somebody from a city as a tenant.</summary>
    [Serializable]
    public class Roommate
    {
        /// <summary>The resident, and the building they live in.</summary>
        public string who = "", site = "";
        /// <summary>The world that building stands on, as in "sol/mars". Empty for Earth.</summary>
        public string world = "";
        /// <summary>When they moved in, and when they last put something in the chest.</summary>
        public long since, paid;
        /// <summary>They are from a city, and in Works.townsfolk. Everybody else is one of the player's residents.</summary>
        public bool town;
        /// <summary>What a tenant pays, 1 to 3. 0 for whoever lives here for free. They give what they like and are not asked for it.</summary>
        public int rate;
        /// <summary>They were told that the rent can wait. The next time they have it.</summary>
        public bool patient;
        public bool Tenant => town && rate > 0;

        /// <summary>How good the player has been to them. At Lodging.AtHome this is their home, and it stays that, whatever comes.</summary>
        public int kind;
        public bool home;
        /// <summary>Roommates stay for good, and so does whoever lives here for free. Tenants do once this is their home.</summary>
        public bool Stays => home || !Tenant;
        /// <summary>Seconds of play for which a roommate's own house has stood empty.</summary>
        public float empty;
        /// <summary>When they last gave the player something, just so.</summary>
        public long gave;
        /// <summary>They have really gone to live there. In older saves somebody could be a roommate and never leave the ship.</summary>
        public bool moved;
    }

    /// <summary>A room the player rents from somebody in a city.</summary>
    [Serializable]
    public class Lease
    {
        /// <summary>The landlord, who is in Works.townsfolk. Empty for none.</summary>
        public string who = "";
        /// <summary>What one rent is.</summary>
        public string item = "";
        public int count;
        /// <summary>Rents that have not been paid, and the seconds of play towards the next one.</summary>
        public int owed;
        public float ran;
        /// <summary>The price has been talked about, which can be done once.</summary>
        public bool haggled;

        public bool Runs => !string.IsNullOrEmpty(who);
        public (string item, int count)[] One => new[] { (item, count) };
        public (string item, int count)[] All => new[] { (item, count * Math.Max(1, owed)) };
    }

    /// <summary>What a tenant does when they are asked for the rent.</summary>
    public enum RentDay { NotYet, Pays, Short }

    /// <summary>
    /// Who lives with the player, and where there is room for more. It takes a closed room, and a bed for everybody: one is the player's
    /// own. Whether a building has a closed room is asked of the settlement; everything else is in the save.
    /// </summary>
    public class Lodging
    {
        public const int Most = 6;
        /// <summary>The kindness after which somebody never leaves.</summary>
        public const int AtHome = 6;
        /// <summary>Minutes between two contributions to the household, and how many of them pile up while the game is closed.</summary>
        const double Rent = 30;
        const int Behind = 8;

        static readonly (string item, int count)[] Brings = { ("wood", 3), ("stone", 4), ("coal", 2), ("cloth", 2), ("wood", 2), ("scrap", 3) };

        readonly Works works;
        readonly Func<IEnumerable<(string world, SiteView view)>> buildings;
        /// <summary>The world the player is on. Nobody can tell from here what has become of a bed on another.</summary>
        readonly Func<string> here;

        public Lodging(Works works, Settlement town) : this(works, () => town.Sites.Select(v => ("", v)), () => "") { }
        /// <param name="buildings">All there are, those of the player and those of others, the nearest first.</param>
        public Lodging(Works works, Func<IEnumerable<(string world, SiteView view)>> buildings, Func<string> here)
        {
            this.works = works; this.buildings = buildings; this.here = here;
            works.roommates ??= new List<Roommate>(); works.lease ??= new Lease();
            foreach (var m in works.roommates) if (!m.moved) { m.moved = true; works.aboard?.Remove(m.who); }
        }

        static bool Same(string a, string b) => (a ?? "") == (b ?? "");
        IEnumerable<(string world, SiteView view)> Own => buildings().Where(b => b.view.site.owner.Length == 0);
        /// <summary>They live on the world the player is on.</summary>
        public bool Near(Roommate m) => Same(m.world, here());

        public IReadOnlyList<Roommate> All => works.roommates;
        public Roommate Of(Resident r) => works.roommates.Find(m => m.who == r.id);
        public SiteView House(Roommate m) => Own.FirstOrDefault(b => b.view.site.id == m.site && Same(b.world, m.world)).view;

        static int Beds(Site s) => s.pieces.Count(p => p.kind == "bed");
        int Lodgers(Site s) => works.roommates.Count(m => m.site == s.id);

        /// <summary>A building of the player's with a closed room and a bed to spare, or null.</summary>
        public SiteView Room() => works.roommates.Count >= Most ? null : Own.FirstOrDefault(b => Beds(b.view.site) - 1 > Lodgers(b.view.site) && b.view.AnyShelter().HasValue).view;

        public Roommate Take(Resident r, SiteView house, DateTime utc)
        {
            var m = new Roommate { who = r.id, site = house.site.id, world = Own.FirstOrDefault(b => b.view == house).world ?? "", since = utc.Ticks, paid = utc.Ticks, moved = true };
            works.roommates.Add(m);
            // Whoever was told to stay on the ship has somewhere better to be now.
            works.aboard?.Remove(r.id);
            return m;
        }

        public void Leave(Resident r) => works.roommates.RemoveAll(m => m.who == r.id);

        /// <summary>Counts a kindness, or the opposite. True when it has made this their home, which happens once.</summary>
        public static bool Warm(Roommate m, int by)
        {
            m.kind = Math.Max(-AtHome, Math.Min(AtHome, m.kind + by));
            if (m.home || m.kind < AtHome) return false;
            return m.home = true;
        }

        /// <summary>Whoever stays for good waits for a new bed when theirs is gone.</summary>
        public bool Waits(Roommate m) => Near(m) && (!(House(m) is SiteView v) || Beds(v.site) < 2 || !v.AnyShelter().HasValue);

        /// <summary>
        /// Those whose bed or whose roof is gone. The last to move in is the first without one. Whoever stays for good comes before all
        /// others, takes a bed in another building of the player's if there is one, and stays in any case.
        /// </summary>
        public List<Roommate> Homeless(IReadOnlyList<Resident> residents)
        {
            var out_ = new List<Roommate>();
            var order = works.roommates.OrderBy(m => m.Stays ? 0 : 1).ToList();
            foreach (var m in order)
            {
                bool known = residents.Any(r => r.id == m.who);
                if (known && !Near(m)) continue;
                var v = House(m);
                // A wall that is being moved is no reason to go, but no room at all is.
                if (known && v != null && order.TakeWhile(o => o != m).Count(o => o.site == m.site) < Beds(v.site) - 1 && v.AnyShelter().HasValue) continue;
                if (!known || !m.Stays) { out_.Add(m); continue; }
                var other = Own.FirstOrDefault(o => o.view.site.id != m.site && Same(o.world, m.world) && Beds(o.view.site) - 1 > Lodgers(o.view.site) && o.view.AnyShelter().HasValue).view;
                if (other != null) m.site = other.site.id;
            }
            foreach (var m in out_) works.roommates.Remove(m);
            return out_;
        }

        /// <summary>Beds in the player's buildings that nobody sleeps in yet.</summary>
        public int Free => Math.Max(0, Math.Min(Most - works.roommates.Count, Own.Where(b => b.view.AnyShelter().HasValue).Sum(b => Math.Max(0, Beds(b.view.site) - 1 - Lodgers(b.view.site)))));

        /// <summary>How many rents have come together since the last one.</summary>
        public static int Owes(Roommate m, DateTime utc) => (int)Math.Max(0.0, Math.Min(Behind, (utc.Ticks - m.paid) / (double)TimeSpan.TicksPerMinute / Rent));

        /// <summary>What a tenant would say if they were asked now. The dearer the room, the more often they are short, but never those who are at home. It stays the same until they have paid.</summary>
        public static RentDay Asked(Roommate m, bool villain, DateTime utc) =>
            Owes(m, utc) == 0 ? RentDay.NotYet
            : !m.patient && !m.home && Residents.Hash($"{m.who}|{m.paid}|short") < (m.rate == 1 ? 0.10f : m.rate == 2 ? 0.22f : 0.38f) + (villain ? 0.10f : 0f) ? RentDay.Short : RentDay.Pays;

        /// <summary>What a roommate owes by now. It counts as paid.</summary>
        /// <param name="half">Only half of it, because there is no more.</param>
        public List<(string item, int count)> Due(Roommate m, DateTime utc, bool half = false)
        {
            var parcel = new List<(string, int)>();
            int times = Owes(m, utc);
            if (times <= 0) return parcel;
            for (int i = 0; i < times; i++)
            {
                var (item, count) = Brings[(int)(Residents.Hash($"{m.who}|{m.paid}|{i}") * Brings.Length) % Brings.Length];
                count *= Math.Max(1, m.rate);
                if (half) count = Math.Max(1, count / 2);
                int at = parcel.FindIndex(p => p.Item1 == item);
                if (at < 0) parcel.Add((item, count)); else parcel[at] = (item, parcel[at].Item2 + count);
            }
            m.paid = utc.Ticks;
            m.patient = false;
            return parcel;
        }

        /// <summary>The chest of their household, or null.</summary>
        public Placed Chest(Roommate m) => House(m)?.site.pieces.Find(p => p.kind == "chest");
    }
}
