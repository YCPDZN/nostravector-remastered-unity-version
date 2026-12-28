using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>The sheets of a station: ships, goods, warp cells, work, and the ten slots of the wanderer's own hangar.</summary>
    public partial class SpaceDirector
    {
        void Desk(int which)
        {
            if (which != 3 && Closed(heavens.station)) return;
            Sound(beep, 0.25f);
            if (which == 0) Dealership();
            else if (which == 1) Market();
            else if (which == 2) Work();
            else Berths();
        }

        /// <summary>A last line on what lies on a counter: there is somebody behind it.</summary>
        void Word(SheetPage page, int which)
        {
            if (locals.Count <= which) return;
            string name = Speech.Name(locals[which].who.look.callsign);
            page.rows.Add(new SheetRow { label = $"Talk to {name}", title = name.ToUpperInvariant(), about = "They have more to say than what lies on the counter. And some of them know how to fight.", chosen = () => { ui.CloseSheet(); if (!bout.On && crowd.Around.Find(a => a.who == locals[which].who) is ResidentAgent who) StartTalking(who); } });
        }

        static (string, float, string)[] Stats(ShipDesign d) => new[]
        {
            ("SPEED", d.speed / 520f, $"{d.speed:0} m/s"), ("PULSE", d.pulse / 48000f, $"{d.pulse / 1000f:0.0} km/s"), ("HANDLING", d.turn / 118f, $"{d.turn:0}\u00b0/s"), ("HULL", d.armour / 320f, $"{d.armour:0}"), ("JUMP", d.range / 12500f, $"{d.range:N0} ly")
        };
        static string Words(ShipDesign d) => d.number == ShipDesign.Nostra
            ? "The ship that was standing in the square. She has carried heads of state and she has carried you out of New London, and she is not for sale to anybody."
            : d.number == Decks.Cygnus ? "Thomas Hawthorne\u2019s flagship. You took her over Mercury, deck by deck, and she is not for sale. She waits in orbit while her lander takes you down."
            : $"{d.kind.Substring(0, 1)}{d.kind.Substring(1).ToLowerInvariant()}, class {d.Grade}. A sister of the Nostra, and the only {d.name} there is.";

        SheetRow Line(ShipDesign d, string side) => new SheetRow { label = d.name, side = side, title = d.name.ToUpperInvariant(), about = Words(d), stats = Stats(d) };
        string Purse => $"{hangar.Credits:N0} credits  \u00b7  {hangar.Count} of {Hangar.Slots} ship slots taken";

        // ------------------------------------------------------------ ships

        void Dealership()
        {
            var page = new SheetPage { title = "SHIPS", sub = $"{heavens.station.name}  \u00b7  {Purse}", foot = "Enter to look at one closely  \u00b7  Esc to go back" };
            if (heavens.station.Sold.Length == 0) page.rows.Add(new SheetRow { label = "Nothing on the pads", dim = true, about = "Nobody here sells a ship that is theirs to sell." });
            foreach (int number in heavens.station.Sold)
            {
                var d = ShipDesign.Of(number);
                var row = Line(d, hangar.Has(number) ? "yours" : $"{d.kind.ToLowerInvariant()}  {d.Grade}   {d.price:N0}");
                row.dim = hangar.Has(number);
                row.chosen = () => ShipSheet(d, Dealership);
                page.rows.Add(row);
            }
            Word(page, 0);
            ui.Open(page);
        }

        /// <summary>One ship of theirs: buy her, or give one of one's own for her.</summary>
        void ShipSheet(ShipDesign d, System.Action back)
        {
            var page = new SheetPage { title = d.name.ToUpperInvariant(), sub = $"{d.kind}  \u00b7  CLASS {d.Grade}  \u00b7  {d.price:N0} credits", foot = Purse, back = back };
            string no = hangar.Refuses(d);
            var buy = Line(d, no ?? $"{d.price:N0} credits");
            buy.label = "Buy her";
            buy.dim = no != null;
            buy.chosen = () => { if (hangar.Buy(d)) Bought(d); };
            page.rows.Add(buy);
            if (!hangar.Has(d.number))
            {
                page.rows.Add(new SheetRow { heading = true, label = "OR TRADE ONE IN" });
                bool any = false;
                for (int i = 0; i < hangar.Count; i++)
                {
                    if (!hangar.CanSell(i)) continue;
                    any = true;
                    int slot = i, more = hangar.Difference(slot, d);
                    var mine = hangar.At(slot);
                    var row = Line(mine, more > 0 ? $"and {more:N0} credits" : $"and {-more:N0} credits back");
                    row.label = "The " + mine.name;
                    row.dim = more > hangar.Credits;
                    row.chosen = () => { if (hangar.Trade(slot, d)) Bought(d); };
                    page.rows.Add(row);
                }
                if (!any) page.rows.Add(new SheetRow { label = "You have no ship to give for her", dim = true, about = "The Nostra stays. Everything else you own can be traded in." });
            }
            page.rows.Add(new SheetRow { label = "Not today", chosen = () => ui.Back() });
            ui.Open(page);
        }

        void Bought(ShipDesign d)
        {
            ui.CloseSheet();
            Sound(warp, 0.4f, 1.3f);
            Park();
            ui.Notice("SHE IS YOURS", d.name.ToUpperInvariant(), 5f, $"She stands on your pad. {hangar.Count} of {Hangar.Slots} slots taken");
            Snapshot();
        }

        /// <summary>The ship they fly on their pad, and the pads of the dealer as they are now.</summary>
        void Park()
        {
            Bring();
            Rest();
            Fill();
        }

        void Berths()
        {
            var page = new SheetPage { title = "HANGAR", sub = $"{hangar.Count} of {Hangar.Slots} slots taken  \u00b7  {hangar.Credits:N0} credits", foot = "Every station can bring you any ship you own" };
            for (int i = 0; i < Mathf.Max(Hangar.Slots, hangar.Count); i++)
            {
                int slot = i;
                var d = hangar.At(i);
                if (d == null) { page.rows.Add(new SheetRow { label = $"{i + 1}   Empty", dim = true, about = "Room for one more ship." }); continue; }
                var row = Line(d, i == space.flying ? "on your pad" : $"{d.kind.ToLowerInvariant()}  {d.Grade}");
                row.label = $"{i + 1}   {d.name}";
                row.chosen = () => Berth(slot);
                page.rows.Add(row);
            }
            // On Archiostal one hears of a ship that is in no dealer’s book
            if (heavens.station.Flower && !hangar.Has(Decks.Jewel)) page.rows.Add(new SheetRow { label = "Jewel of Archamus", side = "not yours yet", dim = true, title = "JEWEL OF ARCHAMUS", about = "White stone, gold and candles. She lies in a dock without a number, and only he gives her away.", stats = Stats(ShipDesign.Of(Decks.Jewel)) });
            page.rows.Add(new SheetRow { heading = true, label = "WORKSHOP" });
            void Better(string name, int now, string about, System.Action done)
            {
                bool best = now >= Hangar.Best;
                int cost = Hangar.Upgrade(now);
                page.rows.Add(new SheetRow
                {
                    label = $"{name}  {now} of {Hangar.Best}", side = best ? "as good as they get" : $"{cost:N0} credits", dim = best || cost > hangar.Credits, title = name.ToUpperInvariant(), about = about + " It goes with you into every ship you fly.",
                    chosen = () => { if (best || !hangar.Pay(cost)) return; done(); Sound(warp, 0.3f, 1.4f); Snapshot(); Berths(); }
                });
            }
            Better("Better guns", space.guns, "Every bolt does a third more.", () => space.guns++);
            Better("Better shields", space.shields, "The shield holds a third more, and comes back as quickly.", () => space.shields++);
            Word(page, 3);
            ui.Open(page, space.flying);
        }

        void Berth(int slot)
        {
            var d = hangar.At(slot);
            var page = new SheetPage { title = d.name.ToUpperInvariant(), sub = $"{d.kind}  \u00b7  CLASS {d.Grade}", foot = Purse, back = Berths };
            var fly = Line(d, slot == space.flying ? "she is already there" : "");
            fly.label = "Bring her to my pad";
            fly.dim = slot == space.flying;
            fly.chosen = () => { hangar.Fly(slot); Park(); ui.CloseSheet(); Sound(motor, 0.4f); ui.Notice("ON YOUR PAD", d.name.ToUpperInvariant(), 3.5f); Snapshot(); };
            page.rows.Add(fly);
            var sell = Line(d, hangar.CanSell(slot) ? $"{Hangar.Worth(d):N0} credits" : "not for sale");
            sell.label = "Sell her";
            sell.dim = !hangar.CanSell(slot);
            sell.chosen = () => Sure(slot);
            page.rows.Add(sell);
            page.rows.Add(new SheetRow { label = "Leave her where she is", chosen = Berths });
            ui.Open(page);
        }

        void Sure(int slot)
        {
            var d = hangar.At(slot);
            var page = new SheetPage { title = $"SELL THE {d.name.ToUpperInvariant()}?", sub = $"For {Hangar.Worth(d):N0} credits. She goes back to the station she came from.", back = () => Berth(slot) };
            page.rows.Add(new SheetRow { label = "No, keep her", chosen = () => Berth(slot) });
            var yes = Line(d, $"{Hangar.Worth(d):N0} credits");
            yes.label = "Yes, sell her";
            yes.chosen = () =>
            {
                bool flown = slot == space.flying;
                if (!hangar.Sell(slot)) return;
                if (flown) Park(); else Fill();
                Sound(beep, 0.4f, 1.3f);
                ui.Gain($"The {d.name} is sold");
                Snapshot();
                Berths();
            };
            page.rows.Add(yes);
            ui.Open(page);
        }

        // ------------------------------------------------------------ goods and cells

        void Market() => Market(0);
        void Market(int at)
        {
            var s = heavens.station;
            var page = new SheetPage { title = "TRADE", sub = $"Pays {Percent(s.gives)} for goods  \u00b7  {hangar.Credits:N0} credits", foot = "Rocks out there are full of this. Shoot them" };
            page.rows.Add(new SheetRow { heading = true, label = "BUY" });
            foreach (int many in new[] { 1, 5 })
            {
                int cost = s.Cell * many;
                page.rows.Add(new SheetRow
                {
                    label = many == 1 ? "A warp cell" : $"{many} warp cells", side = $"{cost:N0}", dim = cost > hangar.Credits, title = "WARP CELLS", about = $"One takes the {hangar.Flown.name} {hangar.Flown.perCell:N0} light years. You have {space.cells}.",
                    chosen = () => { if (!hangar.Pay(cost)) return; space.cells += many; Sound(beep, 0.3f, 1.2f); Market(ui.Row); }
                });
            }
            page.rows.Add(new SheetRow
            {
                label = "A rocket", side = space.rockets >= Hangar.Rockets ? "full" : $"{s.Rocket:N0}", dim = space.rockets >= Hangar.Rockets || s.Rocket > hangar.Credits, title = "ROCKETS", about = $"It finds its own way to whatever you are aiming at. You have {space.rockets} of {Hangar.Rockets}.",
                chosen = () => { if (space.rockets >= Hangar.Rockets || !hangar.Pay(s.Rocket)) return; space.rockets++; Sound(beep, 0.3f, 1.2f); Market(ui.Row); }
            });
            page.rows.Add(new SheetRow { heading = true, label = "SELL" });
            bool any = false;
            int all = 0;
            foreach (var (id, _) in SpaceStation.Goods)
            {
                int have = save.belongings.Count(id), each = s.Pays(id);
                if (have == 0) continue;
                any = true;
                all += have * each;
                string name = Items.Called(id);
                page.rows.Add(new SheetRow
                {
                    label = $"{have} \u00d7 {name}", side = $"{have * each:N0}", title = name.ToUpperInvariant(), about = $"{each:N0} credits each here.",
                    chosen = () => { if (!save.belongings.Take(id, have)) return; hangar.Earn(have * each); Sound(beep, 0.3f, 1.4f); Market(ui.Row); }
                });
            }
            if (any)
                page.rows.Add(new SheetRow
                {
                    label = "All of it", side = $"{all:N0}", about = "Everything on this list. What is not on it stays in your bag.",
                    chosen = () => { foreach (var (id, _) in SpaceStation.Goods) { int have = save.belongings.Count(id); if (have > 0 && save.belongings.Take(id, have)) hangar.Earn(have * s.Pays(id)); } Sound(beep, 0.4f, 1.4f); Market(); }
                });
            else page.rows.Add(new SheetRow { label = "Nothing in your bag that they want", dim = true, about = "They buy ore, crystal and precious stones. The rocks around a station have some of everything." });
            page.rows.Add(new SheetRow { label = "Done", chosen = () => { ui.CloseSheet(); Snapshot(); } });
            Word(page, 1);
            ui.Open(page, at);
        }

        // ------------------------------------------------------------ work

        void Work()
        {
            if (heavens.station.kind == SpaceStation.Kind.Den) { var no = new SheetPage { title = "WORK", sub = heavens.station.name }; no.rows.Add(new SheetRow { label = "They have nothing for you", dim = true, about = "The kind of work they have, they do themselves." }); no.rows.Add(new SheetRow { label = "Leave", chosen = () => ui.CloseSheet() }); ui.Open(no); return; }
            var page = new SheetPage { title = "COURIER", sub = heavens.station.name, foot = "One parcel at a time" };
            var p = space.parcel;
            if (p.Any && p.to == space.system)
            {
                page.rows.Add(new SheetRow
                {
                    label = "Hand in the parcel", side = $"{p.pay:N0} credits", title = "IT IS FOR US", about = $"From {(Galaxy.Get(p.from) is StarSystem f ? SpaceStation.Of(f).name : "far away")}. Nobody will say what is in it.",
                    chosen = () => { hangar.Earn(p.pay); ui.CloseSheet(); ui.Notice("DELIVERED", $"{p.pay:N0} CREDITS", 4f); Sound(beep, 0.5f, 1.4f); space.parcel = new Parcel(); Snapshot(); }
                });
            }
            else if (p.Any)
            {
                var to = Galaxy.Get(p.to);
                page.rows.Add(new SheetRow { label = $"You are carrying one to {to?.name}", side = $"{p.pay:N0} credits", dim = true, about = "It shows on the map of the galaxy." });
                page.rows.Add(new SheetRow { label = "Give it back", about = "They will find somebody else. Nobody is angry. A little, perhaps.", chosen = () => { space.parcel = new Parcel(); Work(); } });
            }
            else
            {
                // The two nearest, and two that are as far as this ship jumps, or a little further than that
                var near = Galaxy.Near(heavens.system, 60).ToArray();
                var inReach = near.Where(o => Galaxy.Distance(heavens.system, o) <= Ship.range).ToArray();
                var jobs = new List<StarSystem>();
                foreach (var o in near.Take(2).Concat(inReach.Reverse().Take(1)).Concat(near.Skip(inReach.Length + 1).Take(1))) if (!jobs.Contains(o)) jobs.Add(o);
                foreach (var to in jobs)
                {
                    int far = Galaxy.Distance(heavens.system, to), pay = Mathf.RoundToInt((3200f + far * 2.4f) * (0.9f + 0.1f * heavens.station.wealth) / 50f) * 50;
                    var s = SpaceStation.Of(to);
                    page.rows.Add(new SheetRow
                    {
                        label = $"To {s.name}", side = $"{pay:N0} credits", title = to.name.ToUpperInvariant(), about = $"{far:N0} light years, {hangar.Cells(far)} warp cells.\n{s.realm}  \u00b7  {s.mood}" + (far > Ship.range ? $"\n\nFurther than the {Ship.name} jumps at once. You would have to stop on the way." : ""),
                        chosen = () => { space.parcel = new Parcel { to = to.id, from = space.system, pay = pay }; ui.CloseSheet(); Sound(beep, 0.4f); ui.Notice("THE PARCEL IS ABOARD", to.name.ToUpperInvariant(), 4f); Snapshot(); }
                    });
                }
            }
            page.rows.Add(new SheetRow { label = "Not today", chosen = () => ui.CloseSheet() });
            Word(page, 2);
            ui.Open(page);
        }
    }
}
