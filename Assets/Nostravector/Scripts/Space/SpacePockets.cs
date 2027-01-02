using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// What the wanderer has with them wherever they go: the bag, the alignment chart, the Nostraphone, the guild, their home and their
    /// companions, on the same keys as in Chapters I and II, and the radio of the Nostra and of the Jewel of Archamus.
    /// </summary>
    public partial class SpaceDirector
    {
        PhoneView mobile;
        Tube tube;
        AlignmentView chartOf;
        Radio radio;
        AudioClip buzz;
        /// <summary>Which key opened the sheet, and closes it again.</summary>
        enum Page { None, Bag, Orders, Guild, Home, State }
        Page page;
        int bagTab, stowed = -10;
        bool still, told;
        /// <summary>Whose radio is on: the Nostra's, the Jewel's, or nobody's.</summary>
        enum Dial { None, Nostra, Jewel }
        Dial dial;
        readonly Dictionary<string, Stranger> friends = new Dictionary<string, Stranger>();
        readonly HashSet<string> viral = new HashSet<string>();
        List<Contact> contacts;
        float contactsFor, ringIn, prizeIn = 6f, writeIn = 110f;
        long heard;
        const string Network = "service";

        /// <summary>Something of it is open, and the keys belong to that.</summary>
        bool Pocketed => folk.Sheet.Open || folk.MapOpen || chartOf.Open || mobile.Open;
        bool Calls => mobile.Open;

        void OpenPockets(VisualElement root)
        {
            OpenLodging();
            chartOf = new AlignmentView(root, folk.Refocus);
            var colours = catalog[save.look.species].armour;
            var suit = colours != null && colours.Length > 0 ? colours[Mathf.Clamp(save.look.armour, 0, colours.Length - 1)] : Palette.Ember;
            tube = new Tube(Resources.Load<TextAsset>("TubeLines").text, Resources.Load<TextAsset>("TubeLeaders").text, save.phone.channel, Speech.Name(save.look.callsign), suit, save.residents)
            {
                Travelled = (r, utc) => lives.Travelled(r, utc, 1).FirstOrDefault()?.name
            };
            mobile = new PhoneView(root, save.phone, tube, folk.Refocus)
            {
                People = Contacts, Send = Answer, Cast = () => InSight().ToList(), Spot = Filming, Posted = React, Sounded = Heard, Changed = () => Snapshot(), Whose = save, Claimed = back => { contacts = null; Write(Income.Office(save), back); Snapshot(); }, Beyond = () => Galaxies.All.Where(g => space.visited.Contains(g.id)).Select(g => g.id).ToList(), Chapter = () => save.chapter < 3 ? save.chapter : Galaxy.Now
            };
            mobile.Finder = Viewfinder.Begin(view, () => walker != null ? (walker.Head.position + new Vector3(0f, 0.1f, 0f), facing) : (view.transform.position, 0f));
            FilmStage.Open(catalog, LookOf);
            buzz = Sounds.Buzz();
            heard = DateTime.UtcNow.Ticks;
            foreach (var c in save.phone.channel.clips) if (Tube.Views(c, DateTime.UtcNow) > 200) viral.Add(c.id);
            radio = Radio.Begin(save.works);
        }

        // ------------------------------------------------------------ the keys

        /// <param name="free">Nothing else is open, and nobody is spoken to.</param>
        /// <returns>True when the keys of this frame are used up.</returns>
        bool Pockets(Keys keys, bool free)
        {
            if (!(doing is Doing.Flies or Doing.Walks or Doing.Ashore) || bout.On || attends || talkingTo != null || leaving) { Stow(); Folds(); return false; }
            if (chartOf.Open) { if (keys.align && !chartOf.JustChanged) chartOf.Close(); return true; }
            if (mobile.Open) { if (keys.phone && !mobile.JustChanged && !mobile.Writing) mobile.Close(); return true; }
            if (folk.MapOpen)
            {
                // Once more for the map of the galaxy
                if (keys.map) { Folds(); OpenMap(); }
                else if (keys.back || folk.MapTapped) Folds();
                return true;
            }
            if (folk.Sheet.Open)
            {
                if (folk.Sheet.Writing) return true;
                if (keys.order > 0 && party != null && party.Asking) { party.Quick((Order)(keys.order - 1)); return true; }
                if (keys.craft && page == Page.Bag || keys.orders && page == Page.Orders || keys.guild && page == Page.Guild || keys.home && page == Page.Home || keys.state && page == Page.State) Stow();
                else Opens(keys);
                return true;
            }
            // The press that closed one of them does nothing else
            if (chartOf.JustChanged || mobile.JustChanged || Time.frameCount - stowed < 3) return true;
            if (!free) return false;
            if (dozes) return true;
            if (decks != null && keys.build) { folk.Gain("Nobody drills holes into these walls", false); return true; }
            if (camping != null && keys.build && !camping.Driving) { page = Page.None; camping.ToggleBuilding(); return true; }
            // While they build, the other keys are for that
            if (Building && !keys.craft) return false;
            if (keys.make) { pause.Make(); return true; }
            if (keys.build) { folk.Gain(Driving ? "Get out of the rover first" : "Land on a world first, then build", false); return true; }
            if (keys.order > 0)
            {
                if (party != null && Mates.Any()) party.Quick((Order)(keys.order - 1));
                else folk.Gain(Mates.Any() ? "Your companions are aboard. They take orders wherever you land" : "Nobody travels with you", false);
                return true;
            }
            if (keys.deed != 0)
            {
                var one = party?.Beside?.file ?? (party == null ? Mates.FirstOrDefault() : null);
                if (one == null && Mates.Any()) { folk.Gain("Nobody stands beside you", false); return true; }
                if (one == null) folk.Gain("Nobody travels with you", false); else if (keys.deed > 0) Share(one); else Threaten(one);
                return true;
            }
            return Opens(keys);
        }

        bool Opens(Keys keys)
        {
            if (keys.craft) OpenBag();
            else if (keys.orders) OpenOrders();
            else if (keys.guild) OpenGuild();
            else if (keys.home) OpenHome();
            else if (keys.state) OpenDiplomacy();
            else if (keys.align) OpenChart();
            else if (keys.phone) OpenPhone();
            else return false;
            return true;
        }

        /// <summary>Puts all of it away.</summary>
        void Stow()
        {
            if (folk.Sheet.Open) { folk.CloseSheet(); stowed = Time.frameCount; }
            if (chartOf.Open) chartOf.Close();
            if (mobile.Open) mobile.Close();
            page = Page.None;
        }

        /// <summary>On foot it is the one of Chapters I and II, with everything one can build and set up.</summary>
        void OpenBag()
        {
            if (camping == null) { ShowBag(bagTab); return; }
            if (folk.Sheet.Open) folk.CloseSheet();
            page = Page.Bag;
            camping.Toggle();
        }

        void Sheet(Page which, CraftPage what) { page = which; folk.Sheet.Show(what); }

        bool Busy => !(doing is Doing.Flies or Doing.Walks or Doing.Ashore) || bout.On || attends || talkingTo != null || leaving;

        // ------------------------------------------------------------ every frame

        /// <summary>The phone rings and the radio plays, whatever else happens.</summary>
        void Carried(Keys keys, float dt)
        {
            chartOf.Tick(dt);
            if (walker != null) walker.onPhone = mobile.Open;
            bool peace = !Busy && !pause.Open && !Pocketed && !ui.SheetOpen && !ui.MapOpen;
            mobile.Tick(Time.unscaledDeltaTime, peace);
            Broadcast(keys);
            if (!real || leaving) return;
            Household(dt);
            Diplomats(dt);
            WardsMove(dt);
            if (peace || mobile.Open) Benefits(dt);
            if ((peace || mobile.Open) && (writeIn -= dt) <= 0f) { writeIn = Random.Range(260f, 520f); if (save.phone.begun) Unasked(); }
            if ((ringIn -= dt) > 0f) return;
            ringIn = 0.3f;
            Arrived();
            if ((prizeIn -= 0.3f) <= 0f) { prizeIn = 3f; Fame(); }
        }

        /// <summary>The radio of the ship they fly, if she has one. Only the Nostra and the Jewel do.</summary>
        Dial Fitted => Ship.number == ShipDesign.Nostra ? Dial.Nostra : Ship.number == Decks.Jewel ? Dial.Jewel : Dial.None;

        /// <summary>The Nostra's is heard on her decks and in flight, the Jewel's in flight. In a building, in a station or on foot there is none.</summary>
        Dial Listening()
        {
            // Below the ground, in the mountain or on the Cygnus's lower decks, whichever ship waits outside
            if (cave != null) return Dial.None;
            if (decks != null) return Fitted == Dial.Nostra ? Dial.Nostra : Dial.None;
            if (doing is Doing.Flies or Doing.Docks or Doing.Leaves or Doing.Jumps or Doing.Rises) return Fitted;
            // Coming down, or going through one of her own doors, it plays on. A door of anything else does not switch it on.
            return doing is Doing.Lands or Doing.Delves ? dial : Dial.None;
        }

        void Broadcast(Keys keys)
        {
            // In a rover it is the camp that switches it on and off
            var heard = Listening();
            if (heard != dial)
            {
                dial = heard;
                if (heard == Dial.None) radio.Exit();
                else
                {
                    radio.Enter(heard == Dial.Nostra);
                    if (!told && !Mobile.On) { told = true; folk.Gain(radio.On ? $"On the radio: {radio.Station.name}  \u00b7  Q for another station, N for the next programme" : "The radio is off  \u00b7  Q to switch it on"); }
                }
            }
            if (doing == Doing.Flies && dial != Dial.None && keys.tune) { radio.Next(); Announce(); Snapshot(); }
            else if (doing == Doing.Flies && dial != Dial.None && keys.skip) { radio.Skip(); Announce(); }
            radio.still = pause.Open;
            bool theirs = Theirs_();
            radio.hush = leaving || doing == Doing.Gone || theirs ? 0f : mobile.Loud || party != null && party.Speaking ? 0.3f : 1f;
            // The score makes room for it. Whatever else asked for music in the meantime has to wait.
            Revel(Time.deltaTime);
            if ((radio.On || revels.Loud) && !leaving) { AudioDirector.Instance?.FadeMusic(0f, 1.6f); still = true; }
            else if (still) { still = false; if (!leaving) AudioDirector.Instance?.FadeMusic(0.72f, 1.6f); }
        }

        void Announce()
        {
            if (radio.On) ui.Notice((radio.Station.owner == null ? radio.Now.title : $"{radio.Station.owner}  \u00b7  {radio.Now.title}").ToUpperInvariant(), radio.Station.name.ToUpperInvariant(), 3.5f);
            else ui.Notice("RADIO", "OFF", 1.8f);
        }

        // ------------------------------------------------------------ the bag

        static readonly string[] BagTabs = { "Bag", "Make", "Armour", "Weapons" };

        void ShowBag(int which)
        {
            bagTab = which;
            var bag = save.belongings;
            var p = new CraftPage { title = Speech.Name(save.look.callsign).ToUpperInvariant(), tabs = BagTabs, tab = which, turn = ShowBag };
            if (which == 0) FillBag(p, bag);
            else if (which == 1) FillRecipes(p, bag, 0);
            else if (which == 2) { FillWorn(p, bag); FillRecipes(p, bag, 1); }
            else { FillHeld(p, bag); FillRecipes(p, bag, 2); }
            Sheet(Page.Bag, p);
        }

        static int Listed(string id) { int i = 0; foreach (var item in Items.All) { if (item.id == id) break; i++; } return i; }
        /// <summary>0 for things, 1 for armour and 2 for weapons.</summary>
        static int SortOf(string id) => Items.ArmourOf(id).matter != null ? 1 : Arms.IsWeapon(id) ? 2 : 0;

        void FillBag(CraftPage p, Belongings bag)
        {
            var (level, into, need) = Levels.Of(save.growth.experience);
            p.empty = "Your bag is empty.";
            p.foot = $"Pickaxe: {(bag.Pick == 0 ? "bare hands" : Items.Called(Items.Picks[bag.Pick]))}.   Level {level}" + (need > 0 ? $": {need - into} XP to the next." : ", the highest there is.");
            foreach (var s in bag.bag.OrderBy(s => Listed(s.id)).ToList())
            {
                string id = s.id;
                var row = new CraftRow { item = id, label = Items.Name(id), note = "\u00d7 " + s.count, about = Items.Get(id).about };
                if (Items.ArmourOf(id).matter != null) { row.about += "\n\nChoose it to put it on."; row.chosen = () => { bag.Wear(id); Dressed(); ShowBag(0); }; }
                else if (id == "thermal") { row.about += "\n\nChoose it to use it."; row.chosen = () => { bool did = bag.Recharge(); folk.Gain(did ? $"Suit protection at {bag.heat:0}%" : "Your suit is full", did); if (did) { Sound(ping, 0.4f, 0.8f); Snapshot(); } ShowBag(0); }; }
                else if (Items.Warms(id) > 0f) { row.about += $"\n\nChoose it to eat it. It gives your suit back {Items.Warms(id):0}%."; row.chosen = () => { bool did = bag.Eat(id); folk.Gain(did ? $"That was good. Suit protection at {bag.heat:0}%" : "Your suit is full. Keep it for later", did); if (did) { Sound(ping, 0.3f, 0.7f); Snapshot(); } ShowBag(0); }; }
                else if (Pieces.Get(id) != null) row.about += "\n\nYou can set it up on any world you land on.";
                else if (Arms.Of(id).matter != null)
                {
                    if (bag.InHand == id) row.note = "in your hand";
                    row.about += "\n\nChoose it to hold it.";
                    row.chosen = () => { bag.Hold(id); Held(); ShowBag(0); };
                }
                p.rows.Add(row);
            }
        }

        void Held()
        {
            string has = save.belongings.InHand;
            folk.Gain(has == null ? "Empty hands" : $"In your hand: {Items.Called(has)}");
            Sound(beep, 0.2f);
            Snapshot();
        }

        void Dressed()
        {
            if (walker != null) Armoury.Dress(walker, save.look, catalog, save.belongings);
            Sound(beep, 0.2f);
            Snapshot();
        }

        void FillHeld(CraftPage p, Belongings bag)
        {
            p.foot = "Q or the wheel changes what you hold.";
            p.rows.Add(new CraftRow { heading = true, label = "TO HOLD" });
            void Row(string id, string label, string about) => p.rows.Add(new CraftRow { item = id, label = label, note = bag.InHand == id ? "in your hand" : "", about = about + "\n\nChoose it to hold it.", chosen = () => { bag.Hold(id); Held(); ShowBag(3); } });
            if (bag.BestPick != null) Row(bag.BestPick, Items.Name(bag.BestPick), Items.Get(bag.BestPick).about);
            foreach (var s in bag.bag.OrderBy(s => Listed(s.id)).ToList()) if (Arms.IsWeapon(s.id)) Row(s.id, Items.Name(s.id), Items.Get(s.id).about);
            Row(null, "Empty hands", $"Fists strike for {Arms.Bite(Grip.None, null)} in a bout.");
        }

        void FillWorn(CraftPage p, Belongings bag)
        {
            p.rows.Add(new CraftRow { heading = true, label = "WEARING" });
            for (int i = 0; i < Items.Slots; i++)
            {
                int slot = i;
                string on_ = bag.Worn(slot);
                p.rows.Add(new CraftRow
                {
                    item = on_, label = on_ != null ? Items.Name(on_) : $"No {Items.SlotNames[slot]}", dim = on_ == null, note = on_ != null ? "take off" : "", about = on_ != null ? Items.Get(on_).about : "Make one below. Choosing it in the bag puts it on.",
                    chosen = () => { if (on_ == null) return; bag.Undress(slot); Dressed(); ShowBag(2); }
                });
            }
            p.foot = $"Your armour keeps out {bag.Warmth * 100f:0}% of a storm and takes {bag.Guard}% of a blow.";
        }

        /// <summary>What can be made with bare hands can be made here. Tables and furnaces stand on the ground.</summary>
        void FillRecipes(CraftPage p, Belongings bag, int sort)
        {
            if (sort == 0) p.foot = "Crafting tables and furnaces stand on the ground. In the ship you make what your hands can.";
            string group = null;
            foreach (var r in Items.Recipes)
            {
                if (SortOf(r.makes) != sort) continue;
                var recipe = r;
                if (group != r.group) p.rows.Add(new CraftRow { heading = true, label = (group = r.group).ToUpperInvariant() });
                bool hands = r.bench == Bench.Hands, paid = bag.Has(r.needs);
                var item = Items.Get(r.makes);
                p.rows.Add(new CraftRow
                {
                    item = r.makes, label = r.count > 1 ? $"{item.name} \u00d7 {r.count}" : item.name, note = Items.List(r.needs), dim = !paid || !hands,
                    about = $"{item.about}\n\n{(!paid ? "Missing: " + bag.Missing(r.needs) + "." : !hands ? $"This takes {Items.Place(r.bench)}, on the ground." : "Choose it to make it.")}\n\nIn your bag: {bag.Count(r.makes)}",
                    chosen = () => Make(recipe)
                });
            }
        }

        void Make(Recipe r)
        {
            var bag = save.belongings;
            if (r.bench != Bench.Hands) { folk.Gain($"You need {Items.Place(r.bench)} beside you", false); return; }
            if (!bag.Pay(r.needs)) { folk.Gain("Missing: " + bag.Missing(r.needs), false); return; }
            bag.Add(r.makes, r.count);
            if (Arms.IsWeapon(r.makes)) bag.Hold(r.makes);
            folk.Gain($"+{r.count} {Items.Called(r.makes)}");
            Sound(thud, 0.4f, 1.3f);
            Snapshot();
            ShowBag(bagTab);
        }

        // ------------------------------------------------------------ companions

        /// <summary>Those who travel with the player, on Earth and everywhere else. James went his own way at the pier.</summary>
        IEnumerable<CompanionFile> Mates
        {
            get
            {
                var ids = new List<string>();
                if (save.party != null) ids.AddRange(save.party.Select(c => c.id));
                if (save.station.joined && !save.station.orionGone) ids.Add("orion");
                ids.AddRange(save.station.company);
                return ids.Distinct().Where(id => space?.state?.Away(id) != true && !save.station.Ahead(id)).Select(CompanionFile.Get).Where(f => f != null);
            }
        }

        void OpenOrders()
        {
            if (Busy) return;
            if (party != null)
            {
                if (!Mates.Any()) { if (Reborn.Any(save)) OpenRisen(); else folk.Gain("Nobody travels with you", false); return; }
                if (folk.Sheet.Open) folk.CloseSheet();
                page = Page.Orders;
                party.Toggle();
                return;
            }
            var p = new CraftPage { title = "YOUR COMPANIONS", foot = "They follow you wherever you land, and take your orders there.", empty = "Nobody travels with you." };
            foreach (var f in Mates.ToList())
            {
                var one = f;
                var bond = save.standing.Known(f.id);
                p.rows.Add(new CraftRow
                {
                    label = f.name, note = "aboard", chosen = () => ShowMate(one),
                    about = $"{f.title}\n\nLevel {Levels.Companion(save.growth, f)}\n\nAlignment: {(f.unread ? "unknown" : $"{Morals.Named(f, bond.at)} ({Morals.Number(bond.at)})")}.\nInfluence: {bond.influence:0}."
                });
            }
            p.rows.Add(new CraftRow { label = "Alignment", about = "Where you stand between hero and villain, and what your companions have become beside you.", chosen = OpenChart });
            if (Reborn.Any(save)) p.rows.Add(new CraftRow { label = "The anointed", note = Reborn.Crew(save.station).Count() < save.station.risen.Count ? "after you" : "", about = Party.OfRisen, chosen = OpenRisen });
            p.rows.Add(new CraftRow { label = "Guild", about = "Those who go where you go, and live where you want to live.", chosen = OpenGuild });
            p.rows.Add(new CraftRow { label = "Home and rent", about = "Your roommates, your tenants and what they owe you, and the room you rent in a city.", chosen = OpenHome });
            if (Diplomatic) p.rows.Add(new CraftRow { label = "Diplomacy", about = "The realms of the galaxy, your wars and your colonies, and whom your companions serve.", chosen = OpenDiplomacy });
            Sheet(Page.Orders, p);
        }

        void ShowMate(CompanionFile f)
        {
            var bag = save.belongings;
            string carries = bag.LentTo(f.id) ?? f.arms;
            if (!Arms.IsWeapon(carries)) carries = null;
            var p = new CraftPage { title = f.name.ToUpperInvariant(), foot = $"{f.First} carries: {(carries != null ? Items.Called(carries) : "nothing")}." };
            p.rows.Add(new CraftRow { label = "Share your supplies", about = "Two pieces of cloth or coal, or some wood, to keep warm. A good deed: +4.", chosen = () => { Stow(); Share(f); } });
            p.rows.Add(new CraftRow { label = "Intimidate", about = "Remind them who gives the orders. An evil deed: \u22124.", chosen = () => { Stow(); Threaten(f); } });
            p.rows.Add(new CraftRow { heading = true, label = "TRADE WEAPONS" });
            var mine = bag.bag.Where(s => Arms.IsWeapon(s.id) && s.id != carries).ToList();
            foreach (var s in mine)
            {
                string id = s.id;
                p.rows.Add(new CraftRow
                {
                    item = id, label = Items.Name(id), note = bag.InHand == id ? "in your hand" : "", about = $"{Items.Get(id).about}\n\nChoose it to give it to {f.First}" + (carries != null ? $" for the {Items.Called(carries)}." : "."),
                    chosen = () => { if (bag.Trade(f.id, f.arms, id)) { folk.Gain($"{f.First} takes the {Items.Called(id)}"); Snapshot(); } ShowMate(f); }
                });
            }
            if (mine.Count == 0) p.rows.Add(new CraftRow { label = "Nothing to trade", dim = true, about = "You have no other weapon in your bag." });
            p.rows.Add(new CraftRow { label = "Back", chosen = OpenOrders });
            Sheet(Page.Orders, p);
        }

        void Share(CompanionFile who)
        {
            if (Settled("share." + who.id)) { folk.Gain($"{who.First} has all {who.He.ToLowerInvariant()} needs for now"); return; }
            foreach (var (item, count) in Kindness.Gifts)
            {
                if (!save.belongings.Take(item, count)) continue;
                settled["share." + who.id] = Time.time + 90f;
                Deed(4, $"Shared your {Items.Called(item)} with {who.First}");
                return;
            }
            folk.Gain("Nothing to share. Cloth, coal or wood would do", false);
        }

        void Threaten(CompanionFile who)
        {
            if (Settled("threat." + who.id)) { folk.Gain($"{who.First} is already wary of you"); return; }
            settled["threat." + who.id] = Time.time + 90f;
            Deed(-4, $"Intimidated {who.First}");
        }

        void OpenChart()
        {
            if (Busy || chartOf.Open || chartOf.JustChanged) return;
            if (folk.Sheet.Open) folk.CloseSheet();
            var people = new List<Charted>
            {
                new Charted
                {
                    id = "you", you = true, name = save.look.callsign, title = "You", at = save.standing.at,
                    dress = parent => { var a = PrologueActor.Cast("You", save.look, catalog, parent); Armoury.Dress(a, save.look, catalog, save.belongings); return a; }
                }
            };
            foreach (var f in Mates.ToList())
            {
                var file = f;
                var look_ = file.Look(catalog);
                if (look_ == null) continue;
                var bond = save.standing.Known(file.id);
                people.Add(new Charted
                {
                    id = file.id, file = file, name = file.name.ToUpperInvariant(), title = file.title, at = bond.at, influence = bond.influence, unread = file.unread,
                    dress = parent => { var a = PrologueActor.Cast(file.name, look_, catalog, parent); if (file.imported) a.Body.WearCape(false); return a; }
                });
            }
            chartOf.Show(people);
        }

        // ------------------------------------------------------------ the phone. Who answers, and what: the same as in Frontier/Calls.cs

        void OpenPhone()
        {
            if (Busy || mobile.Open || mobile.JustChanged) return;
            if (folk.Sheet.Open) folk.CloseSheet();
            contacts = null;
            mobile.Show();
        }

        List<Contact> Contacts()
        {
            if (contacts != null && Time.unscaledTime < contactsFor) return contacts;
            contactsFor = Time.unscaledTime + 1f;
            contacts = new List<Contact>();
            var now = DateTime.UtcNow;
            foreach (var f in Mates) contacts.Add(new Contact { kind = Contact.Kind.Companion, id = f.id, name = f.name, about = walker == null ? "Aboard your ship" : "With you", colour = Palette.Ember });
            if (!contacts.Exists(c => c.id == "james") && save.phone.threads.Exists(t => t.id == "james" && t.texts.Count > 0))
                contacts.Add(new Contact { kind = Contact.Kind.Companion, id = "james", name = CompanionFile.Get("james").name, about = "No signal", colour = Palette.Slate, gone = true });
            foreach (var f in save.phone.friends)
            {
                if (!friends.TryGetValue(f.id, out var who)) friends[f.id] = who = f.Person;
                if (Town_(f.id) is Townsperson known) who = known.Person;
                contacts.Add(new Contact { kind = Contact.Kind.Friend, id = f.id, name = Speech.Name(f.callsign), about = $"{who.Role}  \u00b7  you met in {f.met}", colour = Residents.Colour(f.alignment), who = who, mind = lives.Mind(who) });
            }
            foreach (var t in save.works.townsfolk)
                if (!save.phone.Knows(t.id) && (save.works.lease.Runs && save.works.lease.who == t.id || lodging.Of(t.Person) != null))
                    contacts.Add(new Contact { kind = Contact.Kind.Friend, id = t.id, name = Speech.Name(t.look.callsign), about = $"{t.Person.Role}  \u00b7  {(save.works.lease.who == t.id ? "your landlord in " + Where(t) : "lives at your place")}", colour = Residents.Colour(t.alignment), who = t.Person, mind = lives.Mind(t.Person) });
            foreach (var r in save.residents.Concat(save.guild.recruits.Where(r => !save.phone.Knows(r.id))))
                contacts.Add(new Contact { kind = Contact.Kind.Resident, id = r.id, name = Speech.Name(r.look.callsign), about = lives.Words(r, now), colour = Residents.Colour(r.alignment), who = r, mind = lives.Mind(r) });
            contacts.Add(new Contact { kind = Contact.Kind.Service, id = Network, name = "Nostracom", about = "Your network. You can\u2019t leave.", colour = Palette.Signal });
            if (Income.Known(save)) contacts.Add(Income.Office(save));
            return contacts;
        }

        WandererLook LookOf(string who)
        {
            if (who == "you") return save.look;
            bool Is(WandererLook l) => Speech.Name(l.callsign) == who;
            var mate = Mates.FirstOrDefault(f => f.name == who);
            if (mate != null) return mate.Look(catalog);
            return (save.residents.Find(r => r.id == who) ?? save.residents.Find(r => Is(r.look)) ?? save.guild.recruits.Find(r => r.id == who || Is(r.look)) ?? crowd.Around.FirstOrDefault(a => Is(a.who.look))?.who)?.look;
        }

        /// <summary>Those who stand near enough to be in a video. In the ship that is the crew.</summary>
        IEnumerable<string> InSight() => walker == null ? Mates.Select(f => f.name)
            : (party != null ? party.Imported.Where(c => c.Shown && (c.who.at - feet).sqrMagnitude < 14f * 14f).Select(c => c.file.name) : Enumerable.Empty<string>()).Concat(crowd.Around.Where(a => (a.actor.ground - feet).sqrMagnitude < 14f * 14f).OrderBy(a => (a.actor.ground - feet).sqrMagnitude).Select(a => Speech.Name(a.who.look.callsign))).Distinct();

        (string place, string spot) Filming()
        {
            string name = cave != null ? cave.nest ? Outpost.Name : cave.camp ? cave.bastion.name : cave.aboard ? "The " + Cygnus.Name : cave.deep ? Crypt.Name : cave.house ? Commons.Name : cave.hold ? Gaol.Name : Tower ? CaraxTower.Name : cave.pinnacle ? Pinnacle.Name : Olympus.Name : decks != null ? "The " + Ship.name : inside != null ? heavens.station.name : on != null ? on.world.name : heavens.system.name;
            return (name.StartsWith("The ") ? "the " + name.Substring(4) : name, name);
        }

        void Heard(string sound)
        {
            var (clip, loud) = sound switch { "swing" => (swing, 0.5f), "smash" => (smash, 0.5f), "clash" => (smash, 0.3f), "warp" => (warp, 0.4f), "splash" => (smash, 0.3f), _ => (step, 0.4f) };
            Sound(clip, loud * 0.45f, 1.25f);
        }

        /// <summary>Somebody takes a moment to read, thinks, and types.</summary>
        void Write(Contact who, string said, float after = 0f)
        {
            var thread = save.phone.With(who.id);
            long from = Math.Max(DateTime.UtcNow.Ticks, after > 0f ? 0 : thread.Last);
            thread.Add(false, said, from + (long)((after + Texting.Seconds(said)) * TimeSpan.TicksPerSecond));
        }

        void Answer(Contact who, string said)
        {
            string about = Texting.Subject(said);
            if (who.id == Income.Id) Write(who, Income.Reply(save, said));
            else if (who.kind == Contact.Kind.Service) Write(who, texting.Line(Network, said.Trim().Equals("stop", StringComparison.OrdinalIgnoreCase) ? "stop" : about == "help" ? "help" : "other"));
            else if (who.kind == Contact.Kind.Companion) Write(who, Texting.OrderIn(said) is Order order && party?.Mate(who.id) is Companion mate ? party.Texted(mate, order) : texting.Line(who.id, about));
            else if (who.kind == Contact.Kind.Resident && Ours.Has(who.id) && Texting.OrderIn(said) is Order told_ && (told_ == Order.Follow || told_ == Order.Base))
            {
                Muster(who.who, told_ == Order.Follow);
                Write(who, texting.Say(told_ == Order.Follow ? "guild.follow" : "guild.stay", who.who, who.mind));
            }
            // "Help me with my house" brings them here, and "Can I help with your house?" is an offer.
            else if (who.kind == Contact.Kind.Resident && about == "build" && said.IndexOf("your ", StringComparison.OrdinalIgnoreCase) < 0) Text(who);
            else if (who.kind == Contact.Kind.Resident && about == "build") Write(who, texting.Say(Housekeeping.NextPiece(who.who, DateTime.UtcNow) != null || Housekeeping.JobAt(who.who, DateTime.UtcNow) != null ? "help.yes" : "help.no", who.who, who.mind));
            else if (who.kind == Contact.Kind.Friend && about == "lease" && OfRent(who) is string rent) Write(who, rent);
            else if (who.kind == Contact.Kind.Resident && about == "friends") Write(who, lives.OfFriends(own, who.who, who.mind));
            else { var (where, trip) = Whereabouts(who); Write(who, texting.From(who, about, where, trip)); }
            Snapshot();
        }

        (string where, bool trip) Whereabouts(Contact who)
        {
            if (who.kind == Contact.Kind.Friend)
            {
                if (Town_(who.id) is Townsperson t) { texting.place = t.city; return (lodging.Of(t.Person) != null ? "At your place" : "In " + Where(t), false); }
                string met = save.phone.friends.Find(f => f.id == who.id)?.met ?? Residents.Antarctica;
                texting.place = met;
                return ("Still in " + met, false);
            }
            var now = DateTime.UtcNow;
            if (Helps(who.who) || walker != null && lives.Follows(who.who)) { texting.place = words.place; return ("Right beside you", false); }
            var stop = lives.Now(who.who, now);
            texting.place = stop.landmark != null ? WorldPlaces.Continent(stop.landmark.latitude, stop.landmark.longitude) : Residents.Antarctica;
            return (lives.Words(who.who, now), stop.Away);
        }

        /// <summary>A new video is out, and those who know the player have seen it.</summary>
        void React(Clip clip)
        {
            var people = Contacts().Where(c => c.kind != Contact.Kind.Service && !c.gone).ToList();
            var star = clip.with.Length > 0 ? people.Find(c => c.name == clip.with) : null;
            if (star != null) { About(star, "starred", clip, Random.Range(6f, 14f)); people.Remove(star); }
            for (int i = 0; i < 2 && people.Count > 0 && Random.value < 0.8f; i++)
            {
                var who = people[Random.Range(0, people.Count)];
                people.Remove(who);
                About(who, "posted", clip, Random.Range(20f, 60f));
            }
        }

        void About(Contact who, string what, Clip clip, float after)
        {
            if (who.kind != Contact.Kind.Companion) Whereabouts(who);
            string line = who.kind == Contact.Kind.Companion ? texting.Line(who.id, texting.Has(who.id, what) ? what : "posted") : texting.Placed("text." + what, "", who);
            if (line != null) Write(who, Texting.Fill(line, "title", clip.title), after);
        }

        /// <summary>Somebody writes without being asked. Whoever gets no answer stops trying.</summary>
        void Unasked()
        {
            long now = DateTime.UtcNow.Ticks;
            var people = Contacts().Where(c => !c.gone && save.phone.With(c.id).Unread(now) < 2 && c.id != Income.Id).ToList();
            if (people.Count == 0) return;
            var from = people[Random.Range(0, people.Count)];
            string line;
            if (from.who == null) line = texting.Line(from.id, "out");
            else { Whereabouts(from); line = texting.Say("text.out", from.who, from.mind); }
            if (line != null && !save.phone.With(from.id).texts.Exists(t => t.words == line)) Write(from, line);
        }

        /// <summary>Messages whose time has come.</summary>
        void Arrived()
        {
            long now = DateTime.UtcNow.Ticks;
            bool rang = false;
            foreach (var t in save.phone.threads)
                foreach (var m in t.texts)
                {
                    if (m.mine || m.at <= heard || m.at > now) continue;
                    var who = Contacts().Find(c => c.id == t.id);
                    if (who == null || who.gone) { t.readAt = Math.Max(t.readAt, m.at); continue; }
                    rang = true;
                    if (mobile.Reading == t.id) continue;
                    if (mobile.Open) mobile.Drop(who.name, m.words, who.colour, who.kind == Contact.Kind.Service ? PhoneView.Sign(who.id) : null, t.id);
                    else folk.Gain($"{who.name}: {(m.words.Length > 70 ? m.words.Substring(0, 68).TrimEnd() + "\u2026" : m.words).Replace("<", "")}");
                }
            heard = now;
            if (rang) Sound(buzz, mobile.Open ? 0.16f : 0.34f);
        }

        /// <summary>The universal basic income (Phone/Income.cs).</summary>
        void Benefits(float dt)
        {
            int came = Income.Tick(save, dt, out string letter, out string ancin);
            if (letter != null) { contacts = null; Write(Income.Office(save), letter); }
            if (came > 0) folk.Gain($"Basic income  \u00b7  +{came:N0} credits");
            if (ancin != null && Contacts().Find(c => c.id == "darius" && !c.gone) is Contact him) Write(him, ancin);
            if (came > 0 || letter != null) Snapshot();
        }

        /// <summary>What comes of the player's videos.</summary>
        void Fame()
        {
            var now = DateTime.UtcNow;
            foreach (var c in save.phone.channel.clips)
                if (c.viral && Tube.Views(c, now) > 200 && viral.Add(c.id)) ui.Notice("YOUR VIDEO IS GOING VIRAL", c.title, 5f);
            if (!(tube.Award(now) is (int subscribers, string name, (string item, int count)[] parcel) prize)) return;
            ui.Notice($"{prize.subscribers:N0} SUBSCRIBERS ON NOSTRATUBE", prize.name, 5f);
            foreach (var (item, count) in prize.parcel) save.belongings.Add(item, count);
            folk.Gain($"NostraTube sent you {Items.List(prize.parcel)}");
            Snapshot();
        }
    }
}
