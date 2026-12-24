using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Living next to each other, and with each other. A neighbour's house goes up faster when the player brings the material, and once it
    /// stands there is always some odd job. Whoever has a bed to spare can ask a resident to move in.
    /// </summary>
    public partial class FrontierDirector
    {
        /// <summary>An odd job at a finished house: what it takes, and what is said when it is done.</summary>
        class Job
        {
            public string name, about, done;
            public (string item, int count)[] needs = Array.Empty<(string, int)>();
        }

        static readonly Job[] Jobs =
        {
            new Job { name = "Sweep the snow off the porch", about = "It takes nothing but a pair of arms. It will be back tomorrow.", done = "The porch is clear" },
            new Job { name = "Knock the ice off the roof", about = "It takes nothing but good aim.", done = "The roof is free of ice" },
            new Job { name = "Mend the roof", about = "There is a drip over the bed. There is always a drip over the bed.", needs = new[] { ("wood", 3) }, done = "The roof is tight again" },
            new Job { name = "Fill the lanterns", about = "They burn all night so that others find their way.", needs = new[] { ("coal", 2) }, done = "The lanterns are full" },
            new Job { name = "Stop the draught at the windows", about = "Cloth in the cracks does it.", needs = new[] { ("cloth", 2) }, done = "No more draught" },
            new Job { name = "Shore up the wall", about = "It leans a little. It would rather not.", needs = new[] { ("stone", 4) }, done = "The wall stands straight" },
            new Job { name = "Stack firewood by the door", about = "Enough for a week, or for one bad night.", needs = new[] { ("wood", 5) }, done = "The firewood is stacked" }
        };
        /// <summary>Minutes until there is something else to do at a house, and metres within which it can be done.</summary>
        const double JobEvery = 20;
        const float AtHouse = 7.5f;

        Lodging lodging;
        float householdIn = 4f, sinceHousehold;

        // ------------------------------------------------------------ helping with a house

        static long JobSlot(DateTime utc) => (long)(utc.Ticks / (double)TimeSpan.TicksPerMinute / JobEvery);

        /// <summary>What there is to do at a finished house right now. Null when the player has done it.</summary>
        static Job JobAt(Resident r, DateTime utc) =>
            !ResidentLives.Finished(r, utc) || r.jobAt == JobSlot(utc) ? null : Jobs[(int)(Residents.Hash($"{JobSlot(utc)}|{r.id}|job") * Jobs.Length) % Jobs.Length];

        /// <summary>The next piece of a house that is not up yet, or null.</summary>
        static Placed NextPiece(Resident r, DateTime utc)
        {
            var plan = ResidentLives.Plan(r, 3);
            int up = ResidentLives.House(r, utc).Count;
            return up < plan.Count ? plan[up] : null;
        }

        /// <summary>What a piece takes: building material, or for furniture the thing itself or whatever it is made of.</summary>
        (string item, int count)[] PriceOf(Placed piece)
        {
            var kind = Pieces.Get(piece.kind);
            if (kind.Building) return new[] { (Items.Wall(piece.matter).item, kind.cost) };
            if (save.belongings.Count(piece.kind) > 0) return new[] { (piece.kind, 1) };
            return Items.Recipes.Find(o => o.makes == piece.kind)?.needs ?? new[] { ("wood", 3) };
        }

        /// <summary>Whose house the player stands at, if there is something to do there.</summary>
        Resident Helpable()
        {
            if (player.airborne || player.swimming) return null;
            // What stands of a house takes some counting, and it changes slowly.
            if (Time.time < helpableAt) return helpable;
            helpableAt = Time.time + 0.25f;
            helpable = (planet.AtHome ? houses.At(player.at, AtHouse) : null) ?? colony.At(player.at, AtHouse);
            var now = DateTime.UtcNow;
            return helpable = helpable != null && (NextPiece(helpable, now) != null || JobAt(helpable, now) != null) ? helpable : null;
        }
        Resident helpable;
        float helpableAt;

        void Help(Resident r)
        {
            var now = DateTime.UtcNow;
            string name = Speech.Name((Heir(r)?.look ?? r.look).callsign);
            int up = ResidentLives.House(r, now).Count, all = ResidentLives.Plan(r, 3).Count;
            var page = new CraftPage
            {
                title = (name + "\u2019s house").ToUpperInvariant(), empty = "There is nothing to do here right now. Come back later.",
                foot = up < all ? $"{up} of {all} pieces stand. {name} builds on alone as well, only slower." : "Every piece stands. There will be something else to do in a while."
            };
            if (NextPiece(r, now) is Placed next)
            {
                var kind = Pieces.Get(next.kind);
                var needs = PriceOf(next);
                bool paid = save.belongings.Has(needs);
                page.rows.Add(new CraftRow { heading = true, label = "THE NEXT PIECE" });
                page.rows.Add(new CraftRow
                {
                    item = needs[0].item, label = $"Put up {Article(kind.name)}", note = Items.List(needs), dim = !paid,
                    about = $"{(paid ? "Choose it to put it up." : "Missing: " + save.belongings.Missing(needs) + ".")}\n\nIt is {name}\u2019s house, so nothing comes back.",
                    chosen = () => Build(r, 1)
                });
                page.rows.Add(new CraftRow { item = needs[0].item, label = "Put up all you can", note = "as long as it lasts", dim = !paid, about = "One piece after another, until something is missing.", chosen = () => Build(r, 100) });
            }
            if (JobAt(r, now) is Job job)
            {
                bool paid = save.belongings.Has(job.needs);
                page.rows.Add(new CraftRow { heading = true, label = "ODD JOBS" });
                page.rows.Add(new CraftRow
                {
                    item = job.needs.Length > 0 ? job.needs[0].item : null, label = job.name, note = job.needs.Length > 0 ? Items.List(job.needs) : "free", dim = !paid,
                    about = job.about + (paid ? "" : $"\n\nMissing: {save.belongings.Missing(job.needs)}."), chosen = () => Do(r, job)
                });
            }
            ui.Sheet.Show(page);
        }

        static string Article(string thing) => $"{("aeiou".IndexOf(char.ToLowerInvariant(thing[0])) >= 0 ? "an" : "a")} {thing.ToLowerInvariant()}".Replace("a stairs", "the stairs");

        void Build(Resident r, int most)
        {
            var now = DateTime.UtcNow;
            string name = Speech.Name(r.look.callsign);
            bool stood = ResidentLives.Finished(r, now);
            int built = 0;
            while (built < most && NextPiece(r, now) is Placed next)
            {
                var needs = PriceOf(next);
                if (!save.belongings.Pay(needs)) { if (built == 0) ui.Gain("Missing: " + save.belongings.Missing(needs), false); break; }
                r.helped++;
                built++;
                Grow(Levels.Piece);
            }
            if (built == 0) return;
            houses.Refresh(r, now);
            colony.Refresh(r, now);
            camp.Raised();
            ui.Gain(built == 1 ? $"One more piece of {name}\u2019s house stands" : $"{built} more pieces of {name}\u2019s house stand");
            bool done = !stood && ResidentLives.Finished(r, now);
            if (done) { tidings.Enqueue(($"{name.ToUpperInvariant()} HAS A HOME", "YOU HELPED TO BUILD IT")); Deed(4, $"Gave {name} a roof over their head"); }
            else if (Settle("house." + r.id, Soon)) Deed(2, $"Helped {name} with their house");
            if (done || Settle("helped." + r.id, Later)) Thank(r);
            Snapshot();
            Help(r);
        }

        void Do(Resident r, Job job)
        {
            if (!save.belongings.Pay(job.needs)) { ui.Gain("Missing: " + save.belongings.Missing(job.needs), false); return; }
            r.jobAt = JobSlot(DateTime.UtcNow);
            r.jobs++;
            camp.Raised();
            ui.Gain(job.done);
            Grow(Levels.Craft);
            var heir = Heir(r);
            Deed(2, $"Did an odd job for {Speech.Name((heir?.look ?? r.look).callsign)}");
            // Whoever mends the landlord's roof has done something for the rent.
            if (heir != null && Rents(heir.Person) && Lease.owed > 0) { Lease.owed--; ui.Gain($"{Speech.Name(heir.look.callsign)} counts it as one rent"); }
            if (heir == null && Settle("helped." + r.id, Later)) Thank(r);
            Help(r);
        }

        /// <summary>They noticed.</summary>
        void Thank(Resident r) => Send(r, "text.helped");

        /// <summary>A text from a resident about something that has happened at home.</summary>
        void Send(Resident r, string kind, string where = "")
        {
            var who = Contacts().Find(c => c.id == r.id);
            if (who == null) return;
            Whereabouts(who);
            string line = texting.Placed(kind, where, who);
            if (line != null) Write(who, line, Random.Range(3f, 9f));
        }

        // ------------------------------------------------------------ roommates

        void OpenHomes()
        {
            lodging = new Lodging(save.works, camp.town);
            save.works.townsfolk ??= new List<Townsperson>();
            // Residents are roommates. Those who paid rent for a while live here for free now, and none of them lets a room.
            foreach (var m in lodging.All) if (!m.town) m.rate = 0;
            if (Lease.Runs && Town(Lease.who) == null) save.works.lease = new Lease();
            save.works.townsfolk.RemoveAll(t => !Matters(t));
        }

        /// <summary>Everything about where somebody lives, in a conversation.</summary>
        void AboutHome(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            if (r is Stranger) { AboutRent(line); return; }
            var choices = new List<(string, Action)>();
            bool ours = lodging.Of(r) != null;
            if (Helps(r)) choices.Add(("That\u2019s enough for today. Thank you!", () => { Release(crew.Find(h => h.who == r)); StopTalking(); }));
            else choices.Add(("Can you help me with my house?", () => AskHand(r, mind)));
            if (lives.HouseOf(r) >= 0 || colony.House(r).HasValue) choices.Add(("Can I help with your house?", () => AboutHome(OfHelp(r, mind))));
            if (Occupant(r) is Townsperson lodger && lodger.under) choices.Add(("How is your tenant?", () => AboutHome(speech.Say("heir.owner", r, mind, lodger.look.callsign))));
            // Whoever is only in the guild lives with the guild.
            if (Ours.IsRecruit(r.id)) { }
            else if (!ours) choices.Add(("Do you want to be my roommate?", () => AskIn(r, mind)));
            else Housemate(choices, r, mind);
            choices.Add(("Let\u2019s talk about something else.", () => Offer(speech.Say("toPlayer", r, mind))));
            choices.Add(("Goodbye.", StopTalking));
            talkingTo.actor.Body.Speak(null, line, line.Length * 0.055f);
            ui.Talk(talkingTo, line, choices.ToArray());
        }

        static readonly string[] Winds = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };

        /// <summary>They say yes, and where it is.</summary>
        string OfHelp(Resident r, Personality mind)
        {
            var now = DateTime.UtcNow;
            string line = speech.Say(NextPiece(r, now) != null || JobAt(r, now) != null ? "help.yes" : "help.no", r, mind);
            if (lives.Moved(r))
            {
                if (!(colony.House(r) is Vector3 house)) return line;
                var way = Flat(house) - Flat(player.at);
                ui.Gain(way.magnitude < 2000f ? $"{Speech.Name(r.look.callsign)}\u2019s house: {way.magnitude:0} m {Winds[(Mathf.RoundToInt((Angle(Vector2.zero, way) - planet.NorthIn(player.at)) / 45f) + 16) % 8]} of here. Press {(Mobile.On ? "USE" : "E")} there to help" : $"{Speech.Name(r.look.callsign)}\u2019s house stands at the base of {Ours.name}. Press {(Mobile.On ? "USE" : "E")} there to help");
                return line;
            }
            if (!(houses.Ground(r) is Vector2 door)) return line;
            int wind = Mathf.RoundToInt(Mathf.Atan2(door.x, door.y) * Mathf.Rad2Deg / 45f);
            ui.Gain($"{Speech.Name(r.look.callsign)}\u2019s house: {door.magnitude:0} m {Winds[(wind + 8) % 8]} of the lantern in Antarctica. Press {(Mobile.On ? "USE" : "E")} there to help");
            return line;
        }

        /// <summary>Most of them are glad of the company. The others want to see first what kind of neighbour they would get.</summary>
        static bool Willing(Resident r) => r.helped + r.jobs > 0 || Residents.Hash(r.id + "|roommate") < (r.alignment == Alignment.Villain ? 0.45f : 0.75f);

        void AskIn(Resident r, Personality mind)
        {
            if (!Willing(r)) { AboutHome(speech.Say("room.no", r, mind)); ui.Gain($"Help {Speech.Name(r.look.callsign)} with their house first", false); return; }
            var house = lodging.Room();
            if (house == null)
            {
                AboutHome(speech.Say("room.where", r, mind));
                ui.Gain(lodging.All.Count >= Lodging.Most ? "Your house is full" : "A roommate needs a closed room in a building of yours, and a bed besides your own", false);
                return;
            }
            lodging.Take(r, house, DateTime.UtcNow);
            contacts = null;
            Snapshot();
            AboutHome(speech.Say("room.yes", r, mind));
            tidings.Enqueue(("YOU HAVE A ROOMMATE", Speech.Name(r.look.callsign)));
            if (lodging.All.Count == 1) Deed(3, $"Took {Speech.Name(r.look.callsign)} in");
        }

        void AskOut(Resident r, Personality mind)
        {
            // Whoever is at home here does not go because of one sentence.
            if (lodging.Of(r) is Roommate m && m.home)
            {
                Chat(speech.Say("home.out", r, mind), new List<(string, Action)>
                {
                    ("Forget it. Of course you stay.", () => AboutHome(speech.Say("home.life", r, mind))),
                    ("I mean it. You have to go.", () => { m.home = false; Deed(-5, $"Put {Speech.Name(r.look.callsign)} out of their home"); AskOut(r, mind); })
                });
                return;
            }
            lodging.Leave(r);
            Forget(r.id);
            contacts = null;
            Snapshot();
            AboutHome(speech.Say("room.out", r, mind));
            ui.Gain($"{Speech.Name(r.look.callsign)} moves out", false);
        }

        /// <summary>Everybody still has a bed, and puts something in the chest now and then.</summary>
        void Household(float dt)
        {
            sinceHousehold += dt;
            homing &= ui.Sheet.Open;
            if ((householdIn -= dt) > 0f || camp.Building || jumping || leaving) return;
            householdIn = 5f;
            Inherit(sinceHousehold);
            Rented(sinceHousehold);
            sinceHousehold = 0f;
            if (lodging.All.Count == 0) return;
            var now = DateTime.UtcNow;
            foreach (var m in lodging.Homeless(save.residents.Concat(save.works.townsfolk.Select(t => (Resident)t.Person)).ToList()))
            {
                var r = Housed(m.who);
                if (r == null) continue;
                ui.Gain($"{Speech.Name(r.look.callsign)} has no bed at your place any more and moves out", false);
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
                        if (Settle("bed." + m.who, Later * 2f)) ui.Gain($"{Speech.Name(Housed(m.who).look.callsign)} has no bed at your place, but stays and waits for a new one", false);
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

        /// <summary>Where a roommate walks about: in the room, metres east and north in the scene.</summary>
        Vector2? Indoors(Resident r) => lodging.Of(r) is Roommate m && lodging.House(m)?.AnyShelter() is Vector3 room ? Flat(room) : (Vector2?)null;
    }
}
