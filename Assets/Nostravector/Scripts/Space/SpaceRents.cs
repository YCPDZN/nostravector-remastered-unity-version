using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Nostravector.Housekeeping;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Living together and paying rent, on every world of space as on Earth (Frontier/Homes.cs, Frontier/Rents.cs). A resident can move into any
    /// building of the player's with a bed to spare, wherever that stands, and so can somebody from a town or a station, who pays for it.
    /// The player can rent a room from them as well. The rules are in Residents/Housekeeping.cs, and who lives where in Residents/Lodging.cs.
    /// </summary>
    public partial class SpaceDirector
    {
        Lodging lodging;
        float householdIn = 4f, sinceHousehold;
        /// <summary>The player's buildings on other worlds, measured but not drawn.</summary>
        readonly Dictionary<Site, SiteView> plans = new Dictionary<Site, SiteView>();
        Transform drawer;

        Lease Lease => save.works.lease;
        /// <summary>Whether the player rents their room from this one.</summary>
        bool Rents(Resident r) => Lease.Runs && Lease.who == r.id;
        Resident Landlord => Lease.Runs ? Town_(Lease.who)?.Person : null;
        /// <summary>A tenant or a landlord. Null for everybody else.</summary>
        Townsperson Town_(string id) => save.works.townsfolk.Find(t => t.id == id);
        /// <summary>Whoever lives with the player, a resident or not.</summary>
        Resident Housed(string id) => save.residents.Find(r => r.id == id) ?? Town_(id)?.Person;

        /// <summary>Where they are, as the save calls it: "sol/mars", or "sol/#mars" for the station there. Null in flight.</summary>
        string Whereat => cave != null || decks != null ? null : inside != null ? $"{heavens.system.id}/#{heavens.station.id}" : haunt?.on != null ? $"{heavens.system.id}/{haunt.on.world.id}" : null;
        /// <summary>The town around the player.</summary>
        Town Here_ => towns.Find(t => Away(t) < Hamlet.Wide + 12f);
        /// <summary>Rooms are looked for and let in the towns and in the stations, but not among pirates.</summary>
        bool InCity => cave != null || decks != null ? false : inside != null ? heavens.station.kind != SpaceStation.Kind.Den : Here_ != null;

        void OpenLodging()
        {
            save.works.townsfolk ??= new List<Townsperson>();
            lodging = new Lodging(save.works, Buildings, () => haunt?.on != null ? Whereat : "?");
        }

        /// <summary>All there are, those that stand here first and those on Earth last.</summary>
        IEnumerable<(string world, SiteView view)> Buildings()
        {
            if (haunt?.on != null && haunt.town != null) foreach (var v in haunt.town.Sites) yield return (Whereat, v);
            foreach (var o in save.outlands)
                if (haunt == null || o != haunt.land) foreach (var s in o.works.sites) yield return ($"{o.system}/{o.world}", Plan_(s));
            foreach (var s in save.works.sites) yield return ("", Plan_(s));
        }

        SiteView Plan_(Site s)
        {
            if (plans.TryGetValue(s, out var v)) return v;
            if (drawer == null) { drawer = new GameObject("Plans").transform; drawer.SetParent(transform, false); drawer.gameObject.SetActive(false); }
            plans[s] = v = new SiteView(s, drawer);
            v.Face(0f);
            return v;
        }

        /// <summary>Something was built there since, so it is measured again.</summary>
        void Remeasure()
        {
            foreach (var v in plans.Values) if (v.root != null) Destroy(v.root.gameObject);
            plans.Clear();
        }

        // ------------------------------------------------------------ people of towns and stations

        /// <summary>From now on the save knows them. They are found again where they stand now.</summary>
        void Remember(Stranger s)
        {
            if (Town_(s.id) != null) return;
            var at = talkingTo?.who == s ? talkingTo.centre : Flat(feet);
            var t = Townsperson.Of(s, inside != null ? heavens.station.name : Here_?.plan.name ?? on.world.name, haunt.world.PlaceOf(new Vector3(at.x, feet.y, at.y)), Mathf.Clamp(talkingTo?.roam ?? 4f, 2.5f, 5f));
            t.world = Whereat;
            save.works.townsfolk.Add(t);
        }

        /// <summary>Neither tenant nor landlord any more.</summary>
        void Forget(string id) => save.works.townsfolk.RemoveAll(t => t.id == id && t.id != Lease.who && string.IsNullOrEmpty(t.house) && !save.works.roommates.Exists(m => m.who == t.id));

        /// <summary>In the middle of a sentence: "Port Hope", or "Vega's old house".</summary>
        string Where(Townsperson t) => save.residents.Find(r => r.id == t.house) is Resident r ? Speech.Name(r.look.callsign) + "\u2019s old house" : t.city;

        /// <summary>Those who live with the player here, in their rooms, and the landlord where the player met them.</summary>
        IEnumerable<(Resident, Vector2, float)> Boarders()
        {
            string at = Whereat;
            if (at == null || haunt?.town == null) yield break;
            foreach (var m in lodging.All)
            {
                if (m.world != at || !(Housed(m.who) is Resident r) || Helps(r) || lives.Follows(r) || lives.Aboard(r) || ambush.Has(r)) continue;
                if (lodging.House(m)?.AnyShelter() is Vector3 room) yield return (r, Flat(room), 2.6f);
            }
            if (Lease.Runs && Town_(Lease.who) is Townsperson t && t.world == at && string.IsNullOrEmpty(t.house) && !ambush.Has(t.Person)) yield return (t.Person, Flat(haunt.world.Stand(t.latitude, t.longitude)), t.roam);
        }

        // ------------------------------------------------------------ in a conversation

        /// <summary>What a resident says about where they live.</summary>
        string OfHouse(Resident r, Personality mind) => own.Say(lives.Aboard(r) ? "aboard.home" : lodging.Of(r) != null ? "room.home" : lives.Moved(r) ? "guild.home" : lives.HouseOf(r) < 0 ? "bunk" : ResidentLives.Finished(r, DateTime.UtcNow) ? "house" : "housing", r, mind);

        /// <summary>Everything about where somebody lives.</summary>
        void AboutHome(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            if (r is Stranger) { AboutRent(line); return; }
            var choices = new List<(string, Action)>();
            if (Helps(r)) choices.Add(("That\u2019s enough for today. Thank you!", () => { Release(crew.Find(h => h.who == r)); StopTalking(); }));
            else choices.Add(("Can you help me with my house?", () => AskHand(r, mind)));
            if (lives.HouseOf(r) >= 0 || colony?.House(r) != null) choices.Add(("Can I help with your house?", () => { if (AtTheirs(r)) Starts_(r); else AboutHome(OfHelp(r, mind)); }));
            // Whoever is only in the guild lives with the guild.
            if (Ours.IsRecruit(r.id)) { }
            else if (lodging.Of(r) == null) choices.Add(("Do you want to be my roommate?", () => AskIn(r, mind)));
            else Housemate(choices, r, mind);
            choices.Add(("Let\u2019s talk about something else.", () => Offer(own.Say("toPlayer", r, mind))));
            choices.Add(("Goodbye.", StopTalking));
            Chat(line, choices);
        }

        /// <summary>They say yes, and where it is.</summary>
        string OfHelp(Resident r, Personality mind)
        {
            Promise(r);
            var now = DateTime.UtcNow;
            string line = own.Say(NextPiece(r, now) != null || JobAt(r, now) != null ? "help.yes" : "help.no", r, mind), name = Speech.Name(r.look.callsign), key = Mobile.On ? "USE" : "E";
            if (colony?.House(r) is Vector3 house)
            {
                var way = Flat(house) - Flat(feet);
                float round = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg - haunt.world.NorthIn(feet);
                folk.Gain($"{name}\u2019s house: {way.magnitude:0} m {Winds[(Mathf.RoundToInt(round / 45f) + 16) % 8]} of here. Press {key} there to help");
            }
            else folk.Gain($"{name}\u2019s house stands {(lives.Moved(r) ? $"at the base of {Ours.name}" : "in Antarctica")}. Press {key} there to help");
            return line;
        }

        /// <summary>Everything about rooms and rent, with somebody from a town or a station.</summary>
        void AboutRent(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var choices = new List<(string, Action)>();
            if (Rents(r)) AsTenant(choices, r, mind);
            else if (lodging.Of(r) != null) AsLandlord(choices, r, mind);
            else if (InCity)
            {
                choices.Add(("Do you want to rent a room from me?", () => OfferRoom(r, mind)));
                if (!Lease.Runs) choices.Add(("Do you have a room to rent?", () => AskRoom(r, mind)));
            }
            choices.Add(("Let\u2019s talk about something else.", () => Offer(words.Say("toPlayer", r, mind))));
            choices.Add(("Goodbye.", StopTalking));
            Chat(line, choices);
        }

        /// <summary>The line about it among all the others. Null for those who have no home to talk about here.</summary>
        (string, Action)? HomeChoice(Dweller known)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            if (!(r is Stranger)) return ("Where do you live?", () => AboutHome(OfHouse(r, mind)));
            if (Town_(r.id) == null && (!InCity || known?.post != null || known?.lines != null || Ours.Has(r.id))) return null;
            return (Rents(r) ? "About my room\u2026" : lodging.Of(r) != null ? "About your room\u2026" : "About a room\u2026", () => AboutHome(own.Say("rent.talk", r, mind)));
        }

        // ------------------------------------------------------------ the player is the landlord

        /// <summary>What they put into the chest of the house, or into the bag where there is none.</summary>
        void Receive(Roommate m, Resident r, List<(string item, int count)> parcel)
        {
            var chest = lodging.Chest(m);
            foreach (var (item, count) in parcel) if (chest != null) Belongings.Add(chest.holds, item, count); else save.belongings.Add(item, count);
            folk.Gain($"{Speech.Name(r.look.callsign)} put {Items.List(parcel)} in your {(chest != null ? "chest" : "bag")}");
        }

        /// <summary>The cheaper the room, the more of them take it. Whoever gave the player their number trusts them more.</summary>
        bool Agrees(Resident r, int rate) =>
            Housekeeping.Agrees(r, rate, save.phone.Knows(r.id));

        void OfferRoom(Resident r, Personality mind)
        {
            if (lodging.Room() == null)
            {
                AboutHome(own.Say("room.where", r, mind));
                folk.Gain(lodging.All.Count >= Lodging.Most ? "Your house is full" : "A tenant needs a closed room in a building of yours, and a bed besides your own", false);
                return;
            }
            AskRate(own.Say("tenant.terms", r, mind), rate => LetTo(r, mind, rate));
        }

        /// <summary>The three rents to choose from, in a conversation.</summary>
        /// <param name="free">What to do when it shall cost nothing, where that can be said.</param>
        void AskRate(string line, Action<int> chosen, Action free = null)
        {
            var choices = new List<(string, Action)>();
            if (free != null) choices.Add(("No more rent. You live here for free.", free));
            for (int i = 1; i < Rates.Length; i++) { int rate = i; choices.Add((RateOf(rate) + ".", () => chosen(rate))); }
            choices.Add(("Never mind.", () => AboutHome(own.Say("rent.talk", talkingTo.who, talkingTo.mind))));
            Chat(line, choices);
        }

        void Chat(string line, List<(string, Action)> choices)
        {
            talkingTo.actor.Body.Speak(null, line, line.Length * 0.055f);
            folk.Talk(talkingTo, line, choices.ToArray());
        }

        void LetTo(Resident r, Personality mind, int rate)
        {
            if (!Agrees(r, rate)) { AskRate(own.Say("tenant.no", r, mind), other => LetTo(r, mind, other)); return; }
            var house = lodging.Room();
            if (house == null) { OfferRoom(r, mind); return; }
            Remember((Stranger)r);
            var m = lodging.Take(r, house, DateTime.UtcNow);
            m.town = true;
            m.rate = rate;
            Housed_(r);
            contacts = null;
            Snapshot();
            AboutHome(own.Say("tenant.yes", r, mind));
            ui.Notice("YOU HAVE A TENANT", Speech.Name(r.look.callsign), 5f);
            folk.Gain($"{Speech.Name(r.look.callsign)} is on the way to your house{(m.world == Whereat ? "" : " on " + ResidentLives.WorldName(m.world ?? ""))}. Rent comes together every half hour. Ask for it there, by text, or on your home page" + (Mobile.On ? "" : " (H)"));
        }

        /// <summary>What can be said to anybody who lives in the player's house.</summary>
        void Housemate(List<(string, Action)> choices, Resident r, Personality mind)
        {
            var m = lodging.Of(r);
            choices.Add(("How do you like living with me?", () => { AboutHome(own.Say(m.home ? "home.life" : "room.life", r, mind)); folk.Gain(Feels(m), m.kind >= 0); }));
            choices.Add(("I\u2019ve changed my mind. I need the room back.", () => AskOut(r, mind)));
        }

        /// <summary>The same for a tenant.</summary>
        void AsLandlord(List<(string, Action)> choices, Resident r, Personality mind)
        {
            var m = lodging.Of(r);
            if (!m.Stays) choices.Add(("I want you to stay for good.", () => Keep(m, r, mind)));
            Housemate(choices, r, mind);
            if (!m.Tenant) { choices.Add(("I\u2019d like you to pay rent.", () => AskRate(own.Say("tenant.terms", r, mind), rate => Change(r, mind, rate)))); return; }
            int owes = Lodging.Owes(m, DateTime.UtcNow);
            choices.Add((owes > 1 ? $"You owe me {owes} rents." : "The rent is due.", () => Demand(r, mind)));
            if (owes > 0) choices.Add(("Keep the rent this time. It\u2019s on me.", () => AboutHome(Waive(m, r, mind))));
            choices.Add(("Let\u2019s talk about your rent.", () => AskRate(own.Say("tenant.terms", r, mind), rate => Change(r, mind, rate), () => Free(r, mind))));
        }

        // ------------------------------------------------------------ a home

        /// <summary>Counts a kindness. Enough of them, and they never leave.</summary>
        void Warm(Roommate m, Resident r, int by)
        {
            if (!Lodging.Warm(m, by)) return;
            string name = Speech.Name(r.look.callsign);
            ui.Notice("THIS IS HOME NOW", $"{name} IS HERE TO STAY", 5f);
            folk.Gain($"{name} will never leave");
            Send(r, "text.home");
            Snapshot();
        }

        /// <summary>A tenant is asked to stay for good. They do, unless they were treated badly and that has not been made up for.</summary>
        void Keep(Roommate m, Resident r, Personality mind)
        {
            if (m.kind < 0) { AboutHome(own.Say("home.not", r, mind)); folk.Gain("Be kind to them first: more time, a lower rent, or a rent on you", false); return; }
            string line = own.Say("home.promise", r, mind);
            Warm(m, r, Lodging.AtHome);
            AboutHome(line);
        }

        /// <summary>Nothing to pay this time.</summary>
        string Waive(Roommate m, Resident r, Personality mind)
        {
            m.paid = DateTime.UtcNow.Ticks;
            m.patient = false;
            Deed(3, $"Let {Speech.Name(r.look.callsign)} keep the rent");
            Warm(m, r, 2);
            Snapshot();
            return own.Say("home.waive", r, mind);
        }

        /// <summary>No more rent. They give what they like, as a roommate does, and stay.</summary>
        void Free(Resident r, Personality mind)
        {
            var m = lodging.Of(r);
            if (m == null) return;
            m.rate = 0;
            m.paid = DateTime.UtcNow.Ticks;
            m.patient = false;
            if (Settle("cheaper." + r.id, 3600f)) { Deed(4, $"{Speech.Name(r.look.callsign)} lives with you for free"); Warm(m, r, 3); }
            Snapshot();
            AboutHome(own.Say("home.free", r, mind));
        }

        /// <summary>Whoever is at home here gives something back every two hours or so.</summary>
        void Appreciate(Roommate m, DateTime now)
        {
            if (m.gave > 0 && now.Ticks - m.gave < TimeSpan.TicksPerHour * 2) return;
            m.gave = now.Ticks;
            var r = Housed(m.who);
            var present = new List<(string item, int count)> { Presents[Random.Range(0, Presents.Length)] };
            ui.Notice("A PRESENT", $"FROM {Speech.Name(r.look.callsign)}", 5f);
            Receive(m, r, present);
            Send(r, "text.home.gift", Items.List(present));
            Snapshot();
        }

        void Change(Resident r, Personality mind, int rate)
        {
            var m = lodging.Of(r);
            if (m == null) return;
            // Nobody minds paying less.
            if (rate > m.rate && !Agrees(r, rate)) { AboutHome(own.Say("tenant.change.no", r, mind)); return; }
            if (!m.Tenant) m.paid = DateTime.UtcNow.Ticks;
            if (m.rate > rate && Settle("cheaper." + r.id, 3600f)) { Deed(2, $"Lowered {Speech.Name(r.look.callsign)}\u2019s rent"); Warm(m, r, 1); }
            if (m.rate < rate) Warm(m, r, -1);
            m.rate = rate;
            Snapshot();
            AboutHome(own.Say("tenant.change.yes", r, mind));
            folk.Gain($"{Speech.Name(r.look.callsign)}: {RateOf(rate).ToLowerInvariant()}");
        }

        /// <summary>Asks for the rent, face to face.</summary>
        void Demand(Resident r, Personality mind)
        {
            var m = lodging.Of(r);
            string line = Collect(m, r, mind, out bool shortOfIt);
            if (!shortOfIt) { AboutHome(line); return; }
            Chat(line, new List<(string, Action)>
            {
                ("Take your time.", () => AboutHome(Wait(m, r, mind))),
                ("Then give me half.", () => AboutHome(Half(m, r, mind))),
                ("Pay up, or you\u2019re out.", () => AboutHome(Press(m, r, mind)))
            });
        }

        /// <summary>They pay, or say why not.</summary>
        string Collect(Roommate m, Resident r, Personality mind, out bool shortOfIt)
        {
            var now = DateTime.UtcNow;
            shortOfIt = false;
            if (Settled("wait." + r.id)) return own.Say("tenant.soon", r, mind);
            switch (Lodging.Asked(m, r.alignment == Alignment.Villain, now))
            {
                case RentDay.NotYet: return own.Say("tenant.early", r, mind);
                case RentDay.Short: shortOfIt = true; return own.Say("tenant.short", r, mind);
            }
            Receive(m, r, lodging.Due(m, now));
            // A low rent is a kindness too.
            if (m.rate == 1) Warm(m, r, 1);
            Snapshot();
            return own.Say("tenant.paid", r, mind);
        }

        string Wait(Roommate m, Resident r, Personality mind)
        {
            m.patient = true;
            Settle("wait." + r.id, Patience);
            Deed(3, $"Gave {Speech.Name(r.look.callsign)} more time");
            Warm(m, r, 2);
            Snapshot();
            return own.Say("tenant.thanks", r, mind);
        }

        string Half(Roommate m, Resident r, Personality mind)
        {
            Receive(m, r, lodging.Due(m, DateTime.UtcNow, true));
            Warm(m, r, 1);
            Snapshot();
            return own.Say("tenant.half", r, mind);
        }

        /// <summary>Some of them find it after all. The others would rather go, unless this is their home.</summary>
        string Press(Roommate m, Resident r, Personality mind)
        {
            Deed(-4, $"Threatened {Speech.Name(r.look.callsign)} over the rent");
            Warm(m, r, -4);
            if (m.home || Residents.Hash($"{m.who}|{m.paid}|press") < 0.6f)
            {
                Receive(m, r, lodging.Due(m, DateTime.UtcNow));
                Snapshot();
                return own.Say(m.home ? "home.hurt" : "tenant.scared", r, mind);
            }
            lodging.Leave(r);
            Forget(r.id);
            contacts = null;
            Snapshot();
            folk.Gain($"{Speech.Name(r.look.callsign)} moves out", false);
            return own.Say("tenant.leave", r, mind);
        }

        /// <summary>A tenant has something for the player, and says so once in a while.</summary>
        void Remind(Roommate m, DateTime now)
        {
            if (Lodging.Owes(m, now) == 0 || !Settle("rent." + m.who, Later * 2f)) return;
            var r = Housed(m.who);
            folk.Gain($"{Speech.Name(r.look.callsign)}\u2019s rent is due. Ask for it");
            if (Random.value < 0.5f) Send(r, "text.tenant");
        }

        // ------------------------------------------------------------ the player is the tenant

        void AskRoom(Resident r, Personality mind)
        {
            if (!HasRoom(r)) { AboutHome(own.Say("landlord.no", r, mind)); return; }
            var price = PriceFor(r);
            string words = Items.List(new[] { price });
            Chat(own.Of("landlord.terms", words, r, mind), new List<(string, Action)>
            {
                ($"It\u2019s a deal: {words} now, and every half hour.", () => Sign(r, mind, price)),
                ("Not today.", () => AboutHome(own.Say("rent.talk", r, mind)))
            });
        }

        void Sign(Resident r, Personality mind, (string item, int count) price)
        {
            var first = new[] { price };
            if (!save.belongings.Pay(first)) { AboutHome(own.Say("landlord.poor", r, mind)); folk.Gain("Missing: " + save.belongings.Missing(first), false); return; }
            Remember((Stranger)r);
            save.works.lease = new Lease { who = r.id, item = price.item, count = price.count };
            contacts = null;
            Snapshot();
            AboutHome(own.Say("landlord.yes", r, mind));
            ui.Notice("YOU RENT A ROOM", $"IN {Where(Town_(r.id))}".ToUpperInvariant(), 5f);
            folk.Gain($"{Speech.Name(r.look.callsign)} is always found here, and the room is on the map. The next rent is due in half an hour");
        }

        /// <summary>What can be said to one's landlord.</summary>
        void AsTenant(List<(string, Action)> choices, Resident r, Personality mind)
        {
            choices.Add(("I\u2019m going up to my room to sleep.", () => { StopTalking(); StartCoroutine(Nap(true)); }));
            if (Lease.owed > 0) choices.Add(($"Here is the rent. ({Items.List(Lease.All)})", () => { bool paid = PayRent(); AboutHome(own.Say(paid ? "landlord.paid" : "landlord.poor", r, mind)); }));
            else choices.Add(("Do I owe you anything?", () => AboutHome(own.Say("landlord.none", r, mind))));
            if (Lease.owed > 0 && !Settled("work." + r.id))
            {
                var job = Jobs[(int)(Residents.Hash($"{JobSlot(DateTime.UtcNow)}|{r.id}|job") * Jobs.Length) % Jobs.Length];
                choices.Add(($"Can I work it off? ({job.name}{(job.needs.Length > 0 ? ": " + Items.List(job.needs) : "")})", () => WorkOff(r, mind, job)));
            }
            if (!Lease.haggled) choices.Add(("Could the rent be a little less?", () => Haggle(r, mind)));
            choices.Add(("I\u2019m moving out.", () => { string line = own.Say(Lease.owed > 0 ? "landlord.debt" : "landlord.bye", r, mind); MoveOut(); AboutHome(line); }));
        }

        /// <summary>An odd job at the landlord's house counts as one rent.</summary>
        void WorkOff(Resident r, Personality mind, Job job)
        {
            if (!save.belongings.Pay(job.needs)) { AboutHome(own.Say("landlord.poor", r, mind)); folk.Gain("Missing: " + save.belongings.Missing(job.needs), false); return; }
            Settle("work." + r.id, (float)JobEvery * 60f);
            Lease.owed = Math.Max(0, Lease.owed - 1);
            camping?.Raised();
            folk.Gain($"{job.done}. {Speech.Name(r.look.callsign)} counts it as one rent");
            Teach(Levels.Craft);
            Snapshot();
            AboutHome(own.Say("landlord.paid", r, mind));
        }

        /// <summary>Pays all that is open, or as many rents as there are goods for. False when it was not even one.</summary>
        bool PayRent()
        {
            var r = Landlord;
            int paid = 0;
            while (Lease.owed > 0 && save.belongings.Pay(Lease.One)) { Lease.owed--; paid++; }
            if (paid == 0) { folk.Gain(Lease.owed > 0 ? "Missing: " + save.belongings.Missing(Lease.One) : "You owe nothing", Lease.owed == 0); return false; }
            folk.Gain($"You paid {Speech.Name(r.look.callsign)} {Items.List(new[] { (Lease.item, Lease.count * paid) })}" + (Lease.owed > 0 ? $". {Lease.owed} still open" : ""));
            Snapshot();
            return true;
        }

        void Haggle(Resident r, Personality mind)
        {
            Lease.haggled = true;
            bool less = Housekeeping.Haggle(Lease, r, save.phone.Knows(r.id));
            if (less) { folk.Gain($"The rent is {Items.List(Lease.One)} now"); }
            Snapshot();
            AboutHome(own.Say(less ? "landlord.less.yes" : "landlord.less.no", r, mind));
        }

        void EndLease()
        {
            string id = Lease.who;
            save.works.lease = new Lease();
            Forget(id);
            contacts = null;
        }

        void MoveOut()
        {
            var r = Landlord;
            int owed = Lease.owed;
            EndLease();
            if (owed > 0 && r != null) Deed(-3, $"Left without paying {Speech.Name(r.look.callsign)}");
            folk.Gain("You gave up your room");
            Snapshot();
        }

        /// <summary>The player has said that they will help. Somebody who wanted to see that first moves in on the strength of it.</summary>
        void Promise(Resident r)
        {
            if (r.promised) return;
            r.promised = true;
            Snapshot();
        }

        /// <summary>The two of them stand before the house, and there is something to do. Talking comes before helping there, so it can be begun from the conversation.</summary>
        bool AtTheirs(Resident r) => colony?.At(feet, Before) == r && (NextPiece(r, DateTime.UtcNow) != null || JobAt(r, DateTime.UtcNow) != null);
        void Starts_(Resident r)
        {
            Promise(r);
            StopTalking();
            Help(r);
        }

        void AskIn(Resident r, Personality mind)
        {
            if (!Willing(r))
            {
                Chat(own.Say("room.no", r, mind), new List<(string, Action)>
                {
                    ("I\u2019ll help you with your house. Promise.", () => { Promise(r); AskIn(r, mind); }),
                    ("Never mind. I\u2019ve changed my mind.", () => AboutHome(own.Say("room.never", r, mind)))
                });
                return;
            }
            var house = lodging.Room();
            if (house == null)
            {
                AboutHome(own.Say("room.where", r, mind));
                folk.Gain(lodging.All.Count >= Lodging.Most ? "Your house is full" : "A roommate needs a closed room in a building of yours, and a bed besides your own", false);
                return;
            }
            lodging.Take(r, house, DateTime.UtcNow);
            Housed_(r);
            contacts = null;
            tenantsAt = -99f;
            Snapshot();
            AboutHome(own.Say(Won(r) ? "room.changed" : "room.yes", r, mind));
            ui.Notice("YOU HAVE A ROOMMATE", Speech.Name(r.look.callsign), 5f);
            Bedded(r);
            if (lodging.All.Count == 1) Deed(3, $"Took {Speech.Name(r.look.callsign)} in");
        }

        /// <summary>Says where, when that is not here.</summary>
        void Bedded(Resident r)
        {
            string on_ = lodging.Of(r).world ?? "";
            if (on_ != Whereat) folk.Gain($"{Speech.Name(r.look.callsign)} moves into your house on {ResidentLives.WorldName(on_)}");
        }

        void AskOut(Resident r, Personality mind)
        {
            // Whoever is at home here does not go because of one sentence.
            if (lodging.Of(r) is Roommate m && m.home)
            {
                Chat(own.Say("home.out", r, mind), new List<(string, Action)>
                {
                    ("Forget it. Of course you stay.", () => AboutHome(own.Say("home.life", r, mind))),
                    ("I mean it. You have to go.", () => { m.home = false; Deed(-5, $"Put {Speech.Name(r.look.callsign)} out of their home"); AskOut(r, mind); })
                });
                return;
            }
            lodging.Leave(r);
            Forget(r.id);
            contacts = null;
            Snapshot();
            AboutHome(own.Say("room.out", r, mind));
            folk.Gain($"{Speech.Name(r.look.callsign)} moves out", false);
        }

        /// <summary>Everybody still has a bed, and puts something in the chest now and then.</summary>
        void Household(float dt)
        {
            sinceHousehold += dt;
            if ((householdIn -= dt) > 0f || Building || dozes || leaving) return;
            householdIn = 5f;
            Rented(sinceHousehold);
            sinceHousehold = 0f;
            if (lodging.All.Count == 0) return;
            var now = DateTime.UtcNow;
            foreach (var m in haunt?.on == null ? new List<Roommate>() : lodging.Homeless(save.residents.Concat(save.works.townsfolk.Select(t => (Resident)t.Person)).ToList()))
            {
                var r = Housed(m.who);
                if (r == null) continue;
                folk.Gain($"{Speech.Name(r.look.callsign)} has no bed at your place any more and moves out", false);
                Send(r, "text.roomless");
                Forget(r.id);
                contacts = null;
            }
            foreach (var m in lodging.All)
            {
                if (m.Stays)
                {
                    if (lodging.Waits(m))
                    {
                        if (Settle("bed." + m.who, Later * 2f)) folk.Gain($"{Speech.Name(Housed(m.who).look.callsign)} has no bed at your place, but stays and waits for a new one", false);
                        continue;
                    }
                    if (m.home) Appreciate(m, now);
                }
                // Tenants wait until somebody asks.
                if (m.Tenant) { Remind(m, now); continue; }
                var parcel = lodging.Due(m, now);
                if (parcel.Count == 0) continue;
                var r = Housed(m.who);
                Receive(m, r, parcel);
                Warm(m, r, 1);
                if (Settle("rent." + r.id, Later)) Send(r, "text.rent");
                Snapshot();
            }
        }

        /// <summary>Time goes on towards the next rent, but only while somebody plays.</summary>
        void Rented(float seconds)
        {
            if (!Lease.Runs) return;
            var r = Landlord;
            if (r == null) { EndLease(); return; }
            if ((Lease.ran += seconds) < RentEvery) return;
            Lease.ran = 0f;
            Lease.owed++;
            string name = Speech.Name(r.look.callsign), all = Items.List(Lease.All);
            if (Lease.owed > MostOwed)
            {
                ui.Notice("YOU LOST YOUR ROOM", $"{name} HAS WAITED LONG ENOUGH", 5f);
                Send(r, "text.landlord.out");
                EndLease();
                Deed(-2, $"Never paid {name}");
                return;
            }
            folk.Gain(Lease.owed == MostOwed ? $"You owe {name} {all}. This is the last warning" : $"You owe {name} {all} for your room", Lease.owed == 1);
            Send(r, Lease.owed == 1 ? "text.landlord.due" : Lease.owed == MostOwed ? "text.landlord.last" : "text.landlord.late", all);
            Snapshot();
        }

        /// <summary>A message about rent to somebody it concerns. Null for everybody else.</summary>
        string OfRent(Contact who)
        {
            var (r, mind) = (who.who, who.mind);
            if (Rents(r)) return own.Say(Lease.owed == 0 ? "landlord.none" : PayRent() ? "landlord.paid" : "landlord.poor", r, mind);
            if (!(lodging.Of(r) is Roommate m) || !m.Tenant) return null;
            return Collect(m, r, mind, out _);
        }

        CraftRow RentRow(Action then) => new CraftRow
        {
            item = Lease.item, label = Lease.owed > 0 ? "Pay your rent" : "Your rent is paid", note = Lease.owed > 0 ? Items.List(Lease.All) : "", dim = Lease.owed == 0 || !save.belongings.Has(Lease.One),
            about = $"{Items.List(Lease.One)} every half hour that you play." + (Lease.owed > 1 ? $" {Lease.owed} rents are open. After {MostOwed} you are out." : "") + "\n\nYou can also pay by text, or ask your landlord to work it off.",
            chosen = () => { PayRent(); then(); }
        };

        void OpenHome()
        {
            if (Busy) return;
            if (Building) camping.ToggleBuilding();
            var now = DateTime.UtcNow;
            var landlord = Landlord;
            var page = new CraftPage { title = "HOME AND RENT", foot = $"{lodging.All.Count} of {Lodging.Most} live with you.   Free beds: {lodging.Free}." };
            page.rows.Add(new CraftRow { heading = true, label = "IN YOUR HOUSE" });
            var due = lodging.All.Where(m => m.Tenant && Lodging.Owes(m, now) > 0).ToList();
            if (due.Count > 1) page.rows.Add(new CraftRow { label = "Ask everybody for the rent", note = $"{due.Count} owe you", about = "Whoever is short is left alone. Ask them one by one.", chosen = AskEverybody });
            foreach (var m in lodging.All)
            {
                var one = m;
                var r = Housed(one.who);
                if (r == null) continue;
                int owes = Lodging.Owes(one, now);
                string name = Speech.Name(r.look.callsign);
                page.rows.Add(new CraftRow
                {
                    label = one.home ? name + ", at home" : name, note = lodging.Waits(one) ? "needs a bed" : !one.Tenant ? one.town ? "for free" : lives.Follows(r) ? "with you now" : lives.Aboard(r) ? "on your ship now" : "roommate" : owes > 0 ? owes > 1 ? $"owes {owes} rents" : "rent is due" : "paid",
                    about = (one.Tenant ? $"{RateOf(one.rate)}.\n\n{(owes > 0 ? "Choose them to ask for the rent." : "Nothing is due yet.")}" : $"{name} puts something in the chest when they like. " + (one.town ? "They live here for free." : "Roommates pay no rent.")) + (one.world == Whereat ? "" : $"\n\nTheir bed is on {ResidentLives.WorldName(one.world ?? "")}.") + "\n\n" + Feels(one),
                    chosen = () => { if (one.Tenant) AskFor(one, r); }
                });
            }
            if (lodging.All.Count == 0)
                page.rows.Add(new CraftRow
                {
                    label = "Nobody lives with you", dim = true,
                    about = "Build a closed room with a bed for yourself and one for everybody else. Your residents can be your roommates: ask them where they live. Tenants, who pay rent, are found in towns, stations and cities: talk to somebody there about a room."
                });
            page.rows.Add(new CraftRow { heading = true, label = landlord != null ? $"YOUR ROOM IN {Where(Town_(landlord.id)).ToUpperInvariant()}, AT {Speech.Name(landlord.look.callsign).ToUpperInvariant()}\u2019S" : "A ROOM FOR YOU" });
            if (landlord != null)
            {
                page.rows.Add(RentRow(OpenHome));
                page.rows.Add(new CraftRow { label = "Move out", about = Lease.owed > 0 ? "You leave without paying. That is not forgotten." : "You give the key back.", chosen = () => { MoveOut(); OpenHome(); } });
            }
            else
                page.rows.Add(new CraftRow
                {
                    label = "You rent from nobody", dim = true,
                    about = "Talk to somebody in a town, a station or a city about a room. About every second one has one to rent, and you can sleep there as long as you pay."
                });
            Sheet(Page.Home, page);
        }

        void AskEverybody()
        {
            var now = DateTime.UtcNow;
            foreach (var m in lodging.All.Where(m => m.Tenant && Lodging.Owes(m, now) > 0).ToList())
            {
                var r = Housed(m.who);
                if (r == null) continue;
                Collect(m, r, lives.Mind(r), out bool shortOfIt);
                if (shortOfIt) folk.Gain($"{Speech.Name(r.look.callsign)} is short this time", false);
            }
            OpenHome();
        }

        /// <summary>Asks one of them from wherever the player is.</summary>
        void AskFor(Roommate m, Resident r)
        {
            var mind = lives.Mind(r);
            string name = Speech.Name(r.look.callsign);
            string line = Collect(m, r, mind, out bool shortOfIt);
            if (!shortOfIt) { folk.Gain($"{name}: {line}"); OpenHome(); return; }
            var page = new CraftPage { title = name.ToUpperInvariant(), foot = $"\u201c{line}\u201d" };
            void Then(Func<Roommate, Resident, Personality, string> what) { folk.Gain($"{name}: {what(m, r, mind)}"); OpenHome(); }
            page.rows.Add(new CraftRow { label = "Take your time", about = "They pay all of it the next time. A good deed: +3, and they remember it.", chosen = () => Then(Wait) });
            page.rows.Add(new CraftRow { label = "Then give me half", about = "Half of it now, and the rest is forgotten. They remember that too.", chosen = () => Then(Half) });
            page.rows.Add(new CraftRow { label = "Pay up, or you\u2019re out", about = "They find it after all, or they leave. An evil deed: \u22124.", chosen = () => Then(Press) });
            Sheet(Page.Home, page);
        }
    }
}
