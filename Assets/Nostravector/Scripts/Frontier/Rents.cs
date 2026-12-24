using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Rent, in both directions, with people from the cities. A tenant moves to the player's house and pays when they are asked; now and
    /// then they are short. The player can also rent a room from somebody in a city, sleeps there, and pays, or is put out in the end. Rent
    /// is paid in goods, like everything else out here. The player's own residents have nothing to do with it: they are roommates, see
    /// Homes.cs. Who lives where is kept in Residents/Lodging.cs.
    /// </summary>
    public partial class FrontierDirector
    {
        static readonly string[] Rates = { "", "Low", "Fair", "High" };
        /// <summary>What a landlord wants, one of these.</summary>
        static readonly (string item, int count)[] Prices = { ("wood", 6), ("stone", 8), ("coal", 4), ("cloth", 3), ("scrap", 5) };
        /// <summary>Seconds of play from one rent to the next, rents that can stay open, and seconds in which nobody asks a tenant twice.</summary>
        const float RentEvery = 1800f, Patience = 600f;
        const int MostOwed = 3;

        Lease Lease => save.works.lease;
        bool homing;

        /// <summary>Whether the player rents their room from this one.</summary>
        bool Rents(Resident r) => Lease.Runs && Lease.who == r.id;
        Resident Landlord => Lease.Runs ? Town(Lease.who)?.Person : null;

        // ------------------------------------------------------------ people from the cities

        /// <summary>A tenant or a landlord. Null for everybody else.</summary>
        Townsperson Town(string id) => save.works.townsfolk.Find(t => t.id == id);
        /// <summary>Whoever lives with the player, a resident or not.</summary>
        Resident Housed(string id) => save.residents.Find(r => r.id == id) ?? Town(id)?.Person;

        /// <summary>Rooms are looked for and let in the cities, and not on the road or at a wonder.</summary>
        bool InCity => camp.town.Sights.At(player.at, 40f)?.sight is Sight s && (s.kind == SightKind.City || s.id == AdNostra.Id);

        /// <summary>From now on the save knows them. They are found again where they stand now.</summary>
        void Remember(Stranger s)
        {
            if (Town(s.id) != null) return;
            var at = talkingTo?.who == s ? talkingTo.centre + folk.crowd.Origin : Flat(player.at);
            save.works.townsfolk.Add(Townsperson.Of(s, camp.town.Sights.At(player.at, 40f)?.sight.name ?? Here, planet.PlaceOf(new Vector3(at.x, 0f, at.y)), Mathf.Clamp(talkingTo?.roam ?? 4f, 2.5f, 5f)));
        }

        /// <summary>Neither tenant nor landlord any more.</summary>
        void Forget(string id)
        {
            save.works.townsfolk.RemoveAll(t => t.id == id && !Matters(t));
        }

        /// <summary>A landlord, a tenant, or somebody in a resident's old house.</summary>
        bool Matters(Townsperson t) => t.id == Lease.who || !string.IsNullOrEmpty(t.house) || save.works.roommates.Exists(m => m.who == t.id);

        // ------------------------------------------------------------ the old houses of roommates

        /// <summary>Seconds of play until somebody takes over a house that stands empty.</summary>
        const float Vacant = 300f;

        /// <summary>Somebody from a city who lives in this resident's house, as its landlord or as the resident's tenant. Null for nobody.</summary>
        Townsperson Occupant(Resident r) => save.works.townsfolk.Find(t => t.house == r.id);
        /// <summary>Whoever took over this resident's old house, as long as the resident lives with the player. Null for nobody.</summary>
        Townsperson Heir(Resident r) => Occupant(r) is Townsperson t && !t.under ? t : null;
        /// <summary>A resident lives with the player, and their own house stands finished with nobody in it.</summary>
        bool Empty(Resident r) => lodging.Of(r) != null && Occupant(r) == null && ResidentLives.Finished(r, DateTime.UtcNow) && (colony.Place(r) ?? houses.Place(r)).HasValue;
        Resident EmptyHouse => save.residents.Find(Empty);

        /// <summary>The name of the resident in whose house they live.</summary>
        string OwnerOf(Resident r) => save.residents.Find(o => o.id == Town(r.id)?.house)?.look.callsign;

        /// <summary>In the middle of a sentence: "London", or "Vega's old house".</summary>
        string Where(Townsperson t) => save.residents.Find(r => r.id == t.house) is Resident r ? Speech.Name(r.look.callsign) + "\u2019s old house" : t.city;
        (double latitude, double longitude) PlaceOf(Townsperson t) =>
            save.residents.Find(r => r.id == t.house) is Resident r && (colony.Place(r) ?? houses.Place(r)) is (double, double) at ? at : (t.latitude, t.longitude);

        /// <summary>In front of a resident's own door, in the scene.</summary>
        Vector2? Doorstep(Resident r)
        {
            if (colony.Porch(r) is Vector3 step) return Flat(step);
            if (!(houses.Porch(r) is Vector2 porch)) return null;
            var (latitude, longitude) = planet.HomePlace(porch.x, porch.y);
            return Flat(planet.Stand(latitude, longitude));
        }

        /// <summary>
        /// Somebody moves into an empty house and is its landlord. When the resident comes back the house is theirs again, and whoever came
        /// from the city stays as their tenant, until the resident moves in with the player once more.
        /// </summary>
        void Inherit(float seconds)
        {
            foreach (var t in save.works.townsfolk.ToList())
            {
                if (string.IsNullOrEmpty(t.house)) continue;
                var owner = save.residents.Find(r => r.id == t.house);
                string name = Speech.Name(t.look.callsign);
                if (owner == null)
                {
                    t.house = "";
                    t.under = false;
                    ui.Gain($"{name} goes back to {t.city}", false);
                    Forget(t.id);
                }
                else
                {
                    bool back = lodging.Of(owner) == null;
                    if (back == t.under) continue;
                    t.under = back;
                    string whose = Speech.Name(owner.look.callsign);
                    tidings.Enqueue(back ? ($"{whose} is back home".ToUpperInvariant(), $"{name} IS ONLY A TENANT NOW") : ($"{whose}\u2019s old house".ToUpperInvariant(), $"{name} IS THE LANDLORD AGAIN"));
                    if (back)
                    {
                        // A tenant has no room to let. What was still owed is forgotten.
                        if (Rents(t.Person)) { EndLease(); ui.Gain($"{whose} needs the bed, so your room there is gone. You owe nothing", false); }
                        Send(owner, "text.heir.back", name);
                    }
                    houses.Refresh(owner, DateTime.UtcNow);
                    colony.Refresh(owner, DateTime.UtcNow);
                }
                contacts = null;
                Snapshot();
            }
            camp.town.rented = Lease.Runs ? Town(Lease.who)?.house ?? "" : "";
            foreach (var m in lodging.All)
            {
                if (m.town || !(save.residents.Find(r => r.id == m.who) is Resident r) || !Empty(r)) continue;
                if ((m.empty += seconds) < Vacant) continue;
                m.empty = 0f;
                // Somebody from one of the cities has heard of it.
                float H(string what) => Residents.Hash($"{r.id}|{m.since}|{DateTime.UtcNow.Ticks}|{what}");
                var cities = Sights.All.Where(s => s.kind == SightKind.City).ToList();
                var city = cities[Math.Min((int)(H("city") * cities.Count), cities.Count - 1)];
                var who = Stranger.Made($"heir.{r.id}.{DateTime.UtcNow.Ticks}", Stranger.Peoples[Math.Min((int)(H("people") * Stranger.Peoples.Length), Stranger.Peoples.Length - 1)], false, folk.speech.Words, catalog);
                var t = Townsperson.Of(who, city.name, (city.latitude, city.longitude), 5f);
                save.works.townsfolk.Add(t);
                MoveInto(t, r);
                ui.Gain($"{Speech.Name(t.look.callsign)} from {t.city} lets rooms there now");
                Send(r, "text.heir");
                return;
            }
        }

        void MoveInto(Townsperson t, Resident r)
        {
            t.house = r.id;
            if (lodging.Of(r) is Roommate m) m.empty = 0f;
            if (Lease.who == t.id) camp.town.rented = r.id;
            contacts = null;
            houses.Refresh(r, DateTime.UtcNow);
            colony.Refresh(r, DateTime.UtcNow);
            tidings.Enqueue(($"{Speech.Name(r.look.callsign)}\u2019s old house".ToUpperInvariant(), $"{Speech.Name(t.look.callsign)} MOVES IN"));
            Snapshot();
        }

        /// <summary>The player offers somebody in a city the house. Whoever lets rooms wants it, and so does the player's own landlord.</summary>
        void OfferHouse(Resident r, Personality mind, Resident owner)
        {
            if (!Empty(owner) || !Rents(r) && !Lets(r)) { AboutHome(speech.Say("heir.no", r, mind)); return; }
            Remember((Stranger)r);
            MoveInto(Town(r.id), owner);
            AboutHome(speech.Say("heir.yes", r, mind));
            ui.Gain($"{Speech.Name(r.look.callsign)} is on the way there" + (Rents(r) ? ", and your room is there from now on" : ". Go and ask for a room"));
        }

        /// <summary>About every second one has a room to spare. It is the same answer however often they are asked.</summary>
        bool Lets(Resident r) => Town(r.id) is Townsperson t && !string.IsNullOrEmpty(t.house) ? !t.under : Residents.Hash(r.id + "|lets") <= 0.55f;

        void OfferHouse(List<(string, Action)> choices, Resident r, Personality mind)
        {
            if (string.IsNullOrEmpty(Town(r.id)?.house) && EmptyHouse is Resident owner)
                choices.Add(($"{Speech.Name(owner.look.callsign)}\u2019s old house stands empty. Do you want it?", () => OfferHouse(r, mind, owner)));
        }

        /// <summary>Where they are: tenants in their room, a landlord at their corner, and whoever took over a house at the door of it.</summary>
        IEnumerable<(Stranger, Vector2, float)> Settled()
        {
            foreach (var t in save.works.townsfolk)
            {
                if (save.residents.Find(r => r.id == t.house) is Resident owner) { if (Doorstep(owner) is Vector2 step) yield return (t.Person, step, 3.2f); }
                else if (t.id == Lease.who) yield return (t.Person, Flat(planet.Stand(t.latitude, t.longitude)), t.roam);
                else if (Indoors(t.Person) is Vector2 room) yield return (t.Person, room, 2.6f);
            }
        }

        /// <summary>Everything about rooms and rent, in a conversation with somebody from a city.</summary>
        void AboutRent(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var choices = new List<(string, Action)>();
            if (Rents(r)) AsTenant(choices, r, mind);
            else if (lodging.Of(r) != null) AsLandlord(choices, r, mind);
            else if (Town(r.id)?.under == true)
            {
                choices.Add(("So you\u2019re a tenant again?", () => AboutHome(speech.Say("heir.under", r, mind, OwnerOf(r)))));
                choices.Add(("Do you want to rent a room from me instead?", () => OfferRoom(r, mind)));
            }
            else if (!string.IsNullOrEmpty(Town(r.id)?.house))
            {
                if (!Lease.Runs) choices.Add(("Do you have a room to rent?", () => AskRoom(r, mind)));
                choices.Add(("How do you like the house?", () => AboutHome(speech.Say("heir.life", r, mind))));
            }
            else if (InCity)
            {
                OfferHouse(choices, r, mind);
                choices.Add(("Do you want to rent a room from me?", () => OfferRoom(r, mind)));
                if (!Lease.Runs) choices.Add(("Do you have a room to rent?", () => AskRoom(r, mind)));
            }
            choices.Add(("Let\u2019s talk about something else.", () => Offer(folk.speech.Say("toPlayer", r, mind))));
            choices.Add(("Goodbye.", StopTalking));
            Chat(line, choices);
        }

        // ------------------------------------------------------------ the player is the landlord

        /// <summary>What they put into the chest of the house, or into the bag where there is none.</summary>
        void Receive(Roommate m, Resident r, List<(string item, int count)> parcel)
        {
            var chest = lodging.Chest(m);
            foreach (var (item, count) in parcel) if (chest != null) Belongings.Add(chest.holds, item, count); else save.belongings.Add(item, count);
            ui.Gain($"{Speech.Name(r.look.callsign)} put {Items.List(parcel)} in your {(chest != null ? "chest" : "bag")}");
        }

        /// <summary>The cheaper the room, the more of them take it. Whoever gave the player their number trusts them more.</summary>
        bool Agrees(Resident r, int rate) =>
            Residents.Hash($"{r.id}|rate") < (rate == 1 ? 0.95f : rate == 2 ? 0.72f : 0.36f) + (save.phone.Knows(r.id) ? 0.15f : 0f) - (r.alignment == Alignment.Villain ? 0.12f : 0f);

        static string RateOf(int rate) => $"{Rates[rate]} rent, about {rate * 3} goods every half hour";

        void OfferRoom(Resident r, Personality mind)
        {
            if (lodging.Room() == null)
            {
                AboutHome(speech.Say("room.where", r, mind));
                ui.Gain(lodging.All.Count >= Lodging.Most ? "Your house is full" : "A tenant needs a closed room in a building of yours, and a bed besides your own", false);
                return;
            }
            AskRate(speech.Say("tenant.terms", r, mind), rate => LetTo(r, mind, rate));
        }

        /// <summary>The three rents to choose from, in a conversation.</summary>
        /// <param name="free">What to do when it shall cost nothing, where that can be said.</param>
        void AskRate(string line, Action<int> chosen, Action free = null)
        {
            var choices = new List<(string, Action)>();
            if (free != null) choices.Add(("No more rent. You live here for free.", free));
            for (int i = 1; i < Rates.Length; i++) { int rate = i; choices.Add((RateOf(rate) + ".", () => chosen(rate))); }
            choices.Add(("Never mind.", () => AboutHome(speech.Say("rent.talk", talkingTo.who, talkingTo.mind))));
            Chat(line, choices);
        }

        void Chat(string line, List<(string, Action)> choices)
        {
            talkingTo.actor.Body.Speak(null, line, line.Length * 0.055f);
            ui.Talk(talkingTo, line, choices.ToArray());
        }

        void LetTo(Resident r, Personality mind, int rate)
        {
            if (!Agrees(r, rate)) { AskRate(speech.Say("tenant.no", r, mind), other => LetTo(r, mind, other)); return; }
            var house = lodging.Room();
            if (house == null) { OfferRoom(r, mind); return; }
            Remember((Stranger)r);
            var m = lodging.Take(r, house, DateTime.UtcNow);
            m.town = true;
            m.rate = rate;
            // A resident's tenant changes landlords.
            var t = Town(r.id);
            t.house = "";
            t.under = false;
            contacts = null;
            Snapshot();
            AboutHome(speech.Say("tenant.yes", r, mind));
            tidings.Enqueue(("YOU HAVE A TENANT", Speech.Name(r.look.callsign)));
            ui.Gain($"{Speech.Name(r.look.callsign)} is on the way to your house. Rent comes together every half hour. Ask for it there, by text, or on your home page" + (Mobile.On ? "" : " (H)"));
        }

        /// <summary>What can be said to anybody who lives in the player's house.</summary>
        void Housemate(List<(string, Action)> choices, Resident r, Personality mind)
        {
            var m = lodging.Of(r);
            choices.Add(("How do you like living with me?", () => { AboutHome(speech.Say(m.home ? "home.life" : "room.life", r, mind)); ui.Gain(Feels(m), m.kind >= 0); }));
            choices.Add(("I need the room back.", () => AskOut(r, mind)));
        }

        /// <summary>The same for a tenant.</summary>
        void AsLandlord(List<(string, Action)> choices, Resident r, Personality mind)
        {
            var m = lodging.Of(r);
            if (!m.Stays) choices.Add(("I want you to stay for good.", () => Keep(m, r, mind)));
            Housemate(choices, r, mind);
            if (!m.Tenant) { choices.Add(("I\u2019d like you to pay rent.", () => AskRate(speech.Say("tenant.terms", r, mind), rate => Change(r, mind, rate)))); return; }
            int owes = Lodging.Owes(m, DateTime.UtcNow);
            choices.Add((owes > 1 ? $"You owe me {owes} rents." : "The rent is due.", () => Demand(r, mind)));
            if (owes > 0) choices.Add(("Keep the rent this time. It\u2019s on me.", () => AboutHome(Waive(m, r, mind))));
            choices.Add(("Let\u2019s talk about your rent.", () => AskRate(speech.Say("tenant.terms", r, mind), rate => Change(r, mind, rate), () => Free(r, mind))));
        }

        // ------------------------------------------------------------ a home

        /// <summary>Counts a kindness. Enough of them, and they never leave.</summary>
        void Warm(Roommate m, Resident r, int by)
        {
            if (!Lodging.Warm(m, by)) return;
            string name = Speech.Name(r.look.callsign);
            tidings.Enqueue(("THIS IS HOME NOW", $"{name} IS HERE TO STAY"));
            ui.Gain($"{name} will never leave");
            Send(r, "text.home");
            Snapshot();
        }

        /// <summary>A tenant is asked to stay for good. They do, unless they were treated badly and that has not been made up for.</summary>
        void Keep(Roommate m, Resident r, Personality mind)
        {
            if (m.kind < 0) { AboutHome(speech.Say("home.not", r, mind)); ui.Gain("Be kind to them first: more time, a lower rent, or a rent on you", false); return; }
            string line = speech.Say("home.promise", r, mind);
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
            return speech.Say("home.waive", r, mind);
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
            AboutHome(speech.Say("home.free", r, mind));
        }

        static readonly (string item, int count)[] Presents = { ("crystal", 2), ("iron", 3), ("cloth", 4), ("coal", 5), ("plate", 1), ("gold", 1), ("wood", 8) };

        /// <summary>Whoever is at home here gives something back every two hours or so.</summary>
        void Appreciate(Roommate m, DateTime now)
        {
            if (m.gave > 0 && now.Ticks - m.gave < TimeSpan.TicksPerHour * 2) return;
            m.gave = now.Ticks;
            var r = Housed(m.who);
            var present = new List<(string item, int count)> { Presents[Random.Range(0, Presents.Length)] };
            tidings.Enqueue(("A PRESENT", $"FROM {Speech.Name(r.look.callsign)}"));
            Receive(m, r, present);
            Send(r, "text.home.gift", Items.List(present));
            Snapshot();
        }

        /// <summary>How close somebody is to staying for good.</summary>
        static string Feels(Roommate m) =>
            m.home ? "This is their home. They will never leave, they are never short, and now and then there is a present."
            : !m.Tenant ? (m.town ? "Whoever lives here for free stays for good." : "Roommates stay for good.") + (m.kind < 0 ? "" : $" Kindness: {m.kind} of {Lodging.AtHome}. At {Lodging.AtHome} they bring you presents.")
            : m.kind < 0 ? "They have not forgotten how you spoke to them."
            : $"Kindness: {m.kind} of {Lodging.AtHome}. At {Lodging.AtHome} they never leave. Or just ask them to stay for good.";

        void Change(Resident r, Personality mind, int rate)
        {
            var m = lodging.Of(r);
            if (m == null) return;
            // Nobody minds paying less.
            if (rate > m.rate && !Agrees(r, rate)) { AboutHome(speech.Say("tenant.change.no", r, mind)); return; }
            if (!m.Tenant) m.paid = DateTime.UtcNow.Ticks;
            if (m.rate > rate && Settle("cheaper." + r.id, 3600f)) { Deed(2, $"Lowered {Speech.Name(r.look.callsign)}\u2019s rent"); Warm(m, r, 1); }
            if (m.rate < rate) Warm(m, r, -1);
            m.rate = rate;
            Snapshot();
            AboutHome(speech.Say("tenant.change.yes", r, mind));
            ui.Gain($"{Speech.Name(r.look.callsign)}: {RateOf(rate).ToLowerInvariant()}");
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
            if (Settled("wait." + r.id)) return speech.Say("tenant.soon", r, mind);
            switch (Lodging.Asked(m, r.alignment == Alignment.Villain, now))
            {
                case RentDay.NotYet: return speech.Say("tenant.early", r, mind);
                case RentDay.Short: shortOfIt = true; return speech.Say("tenant.short", r, mind);
            }
            Receive(m, r, lodging.Due(m, now));
            // A low rent is a kindness too.
            if (m.rate == 1) Warm(m, r, 1);
            Snapshot();
            return speech.Say("tenant.paid", r, mind);
        }

        string Wait(Roommate m, Resident r, Personality mind)
        {
            m.patient = true;
            Settle("wait." + r.id, Patience);
            Deed(3, $"Gave {Speech.Name(r.look.callsign)} more time");
            Warm(m, r, 2);
            Snapshot();
            return speech.Say("tenant.thanks", r, mind);
        }

        string Half(Roommate m, Resident r, Personality mind)
        {
            Receive(m, r, lodging.Due(m, DateTime.UtcNow, true));
            Warm(m, r, 1);
            Snapshot();
            return speech.Say("tenant.half", r, mind);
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
                return speech.Say(m.home ? "home.hurt" : "tenant.scared", r, mind);
            }
            lodging.Leave(r);
            Forget(r.id);
            contacts = null;
            Snapshot();
            ui.Gain($"{Speech.Name(r.look.callsign)} moves out", false);
            return speech.Say("tenant.leave", r, mind);
        }

        /// <summary>A tenant has something for the player, and says so once in a while.</summary>
        void Remind(Roommate m, DateTime now)
        {
            if (Lodging.Owes(m, now) == 0 || !Settle("rent." + m.who, Later * 2f)) return;
            var r = Housed(m.who);
            ui.Gain($"{Speech.Name(r.look.callsign)}\u2019s rent is due. Ask for it");
            if (Random.value < 0.5f) Send(r, "text.tenant");
        }

        // ------------------------------------------------------------ the player is the tenant

        /// <summary>What this one asks for a room. Always the same.</summary>
        static (string item, int count) PriceFor(Resident r)
        {
            var (item, count) = Prices[(int)(Residents.Hash(r.id + "|price") * Prices.Length) % Prices.Length];
            return (item, r.alignment == Alignment.Villain ? Mathf.CeilToInt(count * 1.5f) : count);
        }

        void AskRoom(Resident r, Personality mind)
        {
            if (!Lets(r)) { AboutHome(speech.Say("landlord.no", r, mind)); return; }
            var price = PriceFor(r);
            string words = Items.List(new[] { price });
            Chat(speech.Of("landlord.terms", words, r, mind), new List<(string, Action)>
            {
                ($"It\u2019s a deal: {words} now, and every half hour.", () => Sign(r, mind, price)),
                ("Not today.", () => AboutHome(speech.Say("rent.talk", r, mind)))
            });
        }

        void Sign(Resident r, Personality mind, (string item, int count) price)
        {
            var first = new[] { price };
            if (!save.belongings.Pay(first)) { AboutHome(speech.Say("landlord.poor", r, mind)); ui.Gain("Missing: " + save.belongings.Missing(first), false); return; }
            Remember((Stranger)r);
            save.works.lease = new Lease { who = r.id, item = price.item, count = price.count };
            camp.town.rented = Town(r.id).house ?? "";
            contacts = null;
            Snapshot();
            AboutHome(speech.Say("landlord.yes", r, mind));
            tidings.Enqueue(("YOU RENT A ROOM", $"IN {Where(Town(r.id))}".ToUpperInvariant()));
            ui.Gain($"{Speech.Name(r.look.callsign)} is always found here, and the room is on your map. The next rent is due in half an hour");
        }

        /// <summary>What can be said to one's landlord.</summary>
        void AsTenant(List<(string, Action)> choices, Resident r, Personality mind)
        {
            choices.Add(("I\u2019m going up to my room to sleep.", () => { StopTalking(); Sleep(null, null); }));
            if (Lease.owed > 0) choices.Add(($"Here is the rent. ({Items.List(Lease.All)})", () => { bool paid = PayRent(); AboutHome(speech.Say(paid ? "landlord.paid" : "landlord.poor", r, mind)); }));
            else choices.Add(("Do I owe you anything?", () => AboutHome(speech.Say("landlord.none", r, mind))));
            if (Lease.owed > 0 && !Settled("work." + r.id))
            {
                var job = Jobs[(int)(Residents.Hash($"{JobSlot(DateTime.UtcNow)}|{r.id}|job") * Jobs.Length) % Jobs.Length];
                choices.Add(($"Can I work it off? ({job.name}{(job.needs.Length > 0 ? ": " + Items.List(job.needs) : "")})", () => WorkOff(r, mind, job)));
            }
            OfferHouse(choices, r, mind);
            if (!Lease.haggled) choices.Add(("Could the rent be a little less?", () => Haggle(r, mind)));
            choices.Add(("I\u2019m moving out.", () => { string line = speech.Say(Lease.owed > 0 ? "landlord.debt" : "landlord.bye", r, mind); MoveOut(); AboutHome(line); }));
        }

        /// <summary>An odd job at the landlord's house counts as one rent.</summary>
        void WorkOff(Resident r, Personality mind, Job job)
        {
            if (!save.belongings.Pay(job.needs)) { AboutHome(speech.Say("landlord.poor", r, mind)); ui.Gain("Missing: " + save.belongings.Missing(job.needs), false); return; }
            Settle("work." + r.id, (float)JobEvery * 60f);
            Lease.owed = Math.Max(0, Lease.owed - 1);
            camp.Raised();
            ui.Gain($"{job.done}. {Speech.Name(r.look.callsign)} counts it as one rent");
            Grow(Levels.Craft);
            Snapshot();
            AboutHome(speech.Say("landlord.paid", r, mind));
        }

        /// <summary>Pays all that is open, or as many rents as there are goods for. False when it was not even one.</summary>
        bool PayRent()
        {
            var r = Landlord;
            int paid = 0;
            while (Lease.owed > 0 && save.belongings.Pay(Lease.One)) { Lease.owed--; paid++; }
            if (paid == 0) { ui.Gain(Lease.owed > 0 ? "Missing: " + save.belongings.Missing(Lease.One) : "You owe nothing", Lease.owed == 0); return false; }
            ui.Gain($"You paid {Speech.Name(r.look.callsign)} {Items.List(new[] { (Lease.item, Lease.count * paid) })}" + (Lease.owed > 0 ? $". {Lease.owed} still open" : ""));
            Snapshot();
            return true;
        }

        void Haggle(Resident r, Personality mind)
        {
            Lease.haggled = true;
            bool less = Lease.count > 1 && Residents.Hash(r.id + "|haggle") < (save.phone.Knows(r.id) ? 0.8f : r.alignment == Alignment.Hero ? 0.7f : r.alignment == Alignment.Villain ? 0.15f : 0.45f);
            if (less) { Lease.count = Mathf.Max(1, Mathf.FloorToInt(Lease.count * 0.7f)); ui.Gain($"The rent is {Items.List(Lease.One)} now"); }
            Snapshot();
            AboutHome(speech.Say(less ? "landlord.less.yes" : "landlord.less.no", r, mind));
        }

        void EndLease()
        {
            string id = Lease.who;
            save.works.lease = new Lease();
            camp.town.rented = "";
            Forget(id);
            contacts = null;
        }

        void MoveOut()
        {
            var r = Landlord;
            int owed = Lease.owed;
            EndLease();
            if (owed > 0 && r != null) Deed(-3, $"Left without paying {Speech.Name(r.look.callsign)}");
            ui.Gain("You gave up your room");
            Snapshot();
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
                tidings.Enqueue(("YOU LOST YOUR ROOM", $"{name} HAS WAITED LONG ENOUGH"));
                Send(r, "text.landlord.out");
                EndLease();
                Deed(-2, $"Never paid {name}");
                return;
            }
            ui.Gain(Lease.owed == MostOwed ? $"You owe {name} {all}. This is the last warning" : $"You owe {name} {all} for your room", Lease.owed == 1);
            Send(r, Lease.owed == 1 ? "text.landlord.due" : Lease.owed == MostOwed ? "text.landlord.last" : "text.landlord.late", all);
            Snapshot();
        }

        // ------------------------------------------------------------ by text

        /// <summary>A message about rent to somebody it concerns. Null for everybody else.</summary>
        string OfRent(Contact who)
        {
            var (r, mind) = (who.who, who.mind);
            if (Rents(r)) return speech.Say(Lease.owed == 0 ? "landlord.none" : PayRent() ? "landlord.paid" : "landlord.poor", r, mind);
            if (!(lodging.Of(r) is Roommate m) || !m.Tenant) return null;
            return Collect(m, r, mind, out _);
        }

        // ------------------------------------------------------------ the page

        void ToggleHome()
        {
            if (homing && ui.Sheet.Open) { ui.CloseSheet(); return; }
            if (camp.Building) camp.ToggleBuilding();
            ShowHome();
        }

        void HomePage(CraftPage page) { ui.Sheet.Show(page); homing = true; guilding = false; }

        CraftRow RentRow(Action then) => new CraftRow
        {
            item = Lease.item, label = Lease.owed > 0 ? "Pay your rent" : "Your rent is paid", note = Lease.owed > 0 ? Items.List(Lease.All) : "", dim = Lease.owed == 0 || !save.belongings.Has(Lease.One),
            about = $"{Items.List(Lease.One)} every half hour that you play." + (Lease.owed > 1 ? $" {Lease.owed} rents are open. After {MostOwed} you are out." : "") + "\n\nYou can also pay by text, or ask your landlord to work it off.",
            chosen = () => { PayRent(); then(); }
        };

        void ShowHome()
        {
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
                    label = one.home ? name + ", at home" : name, note = lodging.Waits(one) ? "needs a bed" : !one.Tenant ? one.town ? "for free" : "roommate" : owes > 0 ? owes > 1 ? $"owes {owes} rents" : "rent is due" : "paid",
                    about = (one.Tenant ? $"{RateOf(one.rate)}.\n\n{(owes > 0 ? "Choose them to ask for the rent." : "Nothing is due yet.")}" : $"{name} puts something in the chest when they like. " + (one.town ? "They live here for free." : "Roommates pay no rent.") + OldHouse(r)) + "\n\n" + Feels(one),
                    chosen = () => { if (one.Tenant) AskFor(one, r); }
                });
            }
            if (lodging.All.Count == 0)
                page.rows.Add(new CraftRow
                {
                    label = "Nobody lives with you", dim = true,
                    about = "Build a closed room with a bed for yourself and one for everybody else. Your residents can be your roommates: ask them where they live. Tenants, who pay rent, are found in the cities: talk to somebody there about a room."
                });
            page.rows.Add(new CraftRow { heading = true, label = landlord != null ? $"YOUR ROOM IN {Where(Town(landlord.id)).ToUpperInvariant()}, AT {Speech.Name(landlord.look.callsign).ToUpperInvariant()}\u2019S" : "A ROOM FOR YOU" });
            if (landlord != null)
            {
                page.rows.Add(RentRow(ShowHome));
                page.rows.Add(new CraftRow { label = "Move out", about = Lease.owed > 0 ? "You leave without paying. That is not forgotten." : "You give the key back.", chosen = () => { MoveOut(); ShowHome(); } });
            }
            else
                page.rows.Add(new CraftRow
                {
                    label = "You rent from nobody", dim = true,
                    about = "Talk to somebody in a city about a room. About every second one has one to rent, and you can sleep there as long as you pay."
                });
            HomePage(page);
        }

        /// <summary>What has become of a roommate's own house.</summary>
        string OldHouse(Resident r) =>
            Heir(r) is Townsperson t ? $"\n\n{Speech.Name(t.look.callsign)} from {t.city} lives in their old house and lets rooms there."
            : Empty(r) ? "\n\nTheir old house stands empty. Somebody will take it over soon, or offer it to somebody in a city." : "";

        void AskEverybody()
        {
            var now = DateTime.UtcNow;
            foreach (var m in lodging.All.Where(m => m.Tenant && Lodging.Owes(m, now) > 0).ToList())
            {
                var r = Housed(m.who);
                if (r == null) continue;
                Collect(m, r, lives.Mind(r), out bool shortOfIt);
                if (shortOfIt) ui.Gain($"{Speech.Name(r.look.callsign)} is short this time", false);
            }
            ShowHome();
        }

        /// <summary>Asks one of them from wherever the player is.</summary>
        void AskFor(Roommate m, Resident r)
        {
            var mind = lives.Mind(r);
            string name = Speech.Name(r.look.callsign);
            string line = Collect(m, r, mind, out bool shortOfIt);
            if (!shortOfIt) { ui.Gain($"{name}: {line}"); ShowHome(); return; }
            var page = new CraftPage { title = name.ToUpperInvariant(), foot = $"\u201c{line}\u201d" };
            void Then(Func<Roommate, Resident, Personality, string> what) { ui.Gain($"{name}: {what(m, r, mind)}"); ShowHome(); }
            page.rows.Add(new CraftRow { label = "Take your time", about = "They pay all of it the next time. A good deed: +3, and they remember it.", chosen = () => Then(Wait) });
            page.rows.Add(new CraftRow { label = "Then give me half", about = "Half of it now, and the rest is forgotten. They remember that too.", chosen = () => Then(Half) });
            page.rows.Add(new CraftRow { label = "Pay up, or you\u2019re out", about = "They find it after all, or they leave. An evil deed: \u22124.", chosen = () => Then(Press) });
            HomePage(page);
        }
    }
}
