using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Everybody who travels with the player: James once he was found, Orion Mascar from Chapter II on, and whoever was imported on the main menu. Gives them orders,
    /// speaks for them, and decides who says something in a fight. Another companion only needs an entry in CompanionLines.json and
    /// a body; everything here then works for them too.
    /// </summary>
    public class Party
    {
        public const string Later = "More companions from the browser game will be added in a later update.";
        const string IrieLater = "The hype man of The Salt Lantern in Ad-Nostra. Ask him along from Chapter III.";
        /// <summary>The browser game keeps its companions from talking all the time in the same way.</summary>
        const float Between = 6f, Again = 14f, Minute = 60f, Real = 12f;

        static readonly (string label, string about)[] Orders =
        {
            ("Mine", "Breaks open crates, ore, stones and trees around you. All of it goes into your bag."),
            ("Explore", "Looks around the country and brings back what lies about."),
            ("Meet me back at base", "Waits at the station, or at your nearest teleporter when that is closer."),
            ("Wander around", "Stays in this area and stretches their legs."),
            ("Follow me", "Walks beside you, and keeps up when you fly, swim or take a teleporter."),
            ("Build a house near me", "Puts up a room with a doorway and a roof, in wood or stone out of your bag. What is missing they dig up.")
        };

        readonly Planet planet;
        readonly PlanetLife life;
        readonly Explorer player;
        readonly FrontierView ui;
        readonly ExpeditionSave save;
        readonly JamesMeeting story;
        readonly Transform root;
        readonly AudioSource voice;
        readonly List<Companion> imported = new List<Companion>();
        readonly Dictionary<Companion, Light> lamps = new Dictionary<Companion, Light>();
        readonly Dictionary<(Companion, string), float> said = new Dictionary<(Companion, string), float>();
        Settlement town;
        OreField ore;
        Action raised;
        Func<bool> busy;                // the suit or the narrator is speaking
        Action<Companion> spar;
        Action<Vector3> struck;
        /// <summary>A kindness to one of them, a threat, and a look at the alignment chart.</summary>
        public Action<Companion> Shared, Threatened;
        public Action Charted;
        /// <summary>The guild is asked for, or the page about tenants and rent.</summary>
        public Action Guild, Home;
        /// <summary>Opens the list of those whom the player has anointed. Null as long as there is nobody in it.</summary>
        public Func<Action> Risen;
        public const string OfRisen = "Every Pontifex, Sister and Spawn that you have made: who is after you and where they are now, who serves you, and who has settled down.";
        /// <summary>What somebody has to say about where they are now. Null for those who only take orders.</summary>
        public Func<Companion, Func<string>> Chat;
        /// <summary>Where the recording of something they chat about is, or an empty one.</summary>
        public Func<string, string> Recorded = _ => "";

        /// <summary>What happens now is between the player and somebody else.</summary>
        public bool Absent;
        /// <summary>The story keeps this one somewhere. Nobody sees them beside the player, and they take no orders.</summary>
        public Companion Staying;

        public Hut Hut { get; private set; }
        /// <summary>The sheet that is open is this one.</summary>
        public bool Open => open && ui.Sheet.Open;
        bool open;
        /// <summary>It shows the orders, which the number keys also give.</summary>
        public bool Asking => Open && !trading;
        bool trading;
        /// <summary>Whom the number keys talk to. Null for everybody.</summary>
        Companion chosen;
        int tab;

        /// <param name="home">On board their own ship, where Orion Mascar waits when he does not come along.</param>
        public Party(Planet planet, PlanetLife life, Explorer player, FrontierView ui, ExpeditionSave save, JamesMeeting story, SpeciesCatalog catalog, bool home = false)
        {
            this.planet = planet; this.life = life; this.player = player; this.ui = ui; this.save = save; this.story = story;
            root = new GameObject("Companions").transform;
            voice = root.gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            if (story != null) story.Mate = new Companion(CompanionFile.Get("james"), story.James, story.Pack, planet, life, player, this);
            this.catalog = catalog;
            foreach (var comrade in save.party) Add(comrade.id);
            if (save.station.joined && (!save.station.OrionAway || home && !save.station.orionGone)) Add("orion");
            foreach (string id in save.station.company) Add(id);
            // Somebody who was let go gives back what was not theirs.
            foreach (var l in save.belongings.lent.ToList()) if (CompanionFile.Get(l.who)?.imported != false && Mate(l.who) == null && !save.station.Ahead(l.who)) Part(l.who);
            moved = move => { foreach (var c in imported) c.Shift(move); Hut?.Shift(move); };
            planet.Moved += moved;
        }

        readonly SpeciesCatalog catalog;

        /// <summary>Null for somebody without a body, who is here already, or who serves another realm.</summary>
        Companion Add(string id)
        {
            var file = CompanionFile.Get(id);
            var look = file?.Look(catalog);
            if (look == null || imported.Exists(c => c.file == file) || save.space?.state?.Away(id) == true || save.station.Ahead(id)) return null;
            var actor = PrologueActor.Cast(file.name, look, catalog, root);
            if (file.imported) actor.Body.WearCape(false);         // nobody has one in the game they come from
            var who = new Companion(file, new Explorer(actor, planet, life), Jetpack.Wear(actor, look), planet, life, player, this)
            {
                bond = () => save.standing.Known(file.id), side = imported.Count % 2 == 0 ? -1f - imported.Count * 0.5f : 1.5f + imported.Count * 0.5f
            };
            imported.Add(who);
            Levels.Meet(save.growth, id);
            var lamp = new GameObject(file.First + "'s Lamp").AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = new Color(1f, 0.62f, 0.32f);
            lamp.range = 8f;
            lamp.intensity = 1.8f;
            lamp.transform.SetParent(root, false);
            lamps[who] = lamp;
            return who;
        }

        /// <summary>Somebody comes along from here on, from where they stand.</summary>
        public Companion Join(string id, Vector3 at, float heading)
        {
            var who = Add(id);
            if (who == null) return Mate(id);
            // The rest of this wanderer's story remembers it. Orion's part has a word of its own.
            if (!who.file.imported && id != "orion" && !save.station.company.Contains(id)) save.station.company.Add(id);
            who.who.town = town;
            who.who.ore = ore;
            who.who.Put(at, heading);
            return who;
        }

        /// <summary>Somebody goes to serve another realm, at once.</summary>
        public void Leaves(string id) => Goes(id, true);

        /// <summary>Somebody is off for a while, with everything they carry.</summary>
        public void Steps(string id) => Goes(id, false);

        /// <summary>Somebody is dead. What they had been lent goes back into the bag.</summary>
        public void Falls(string id) => Goes(id, true, true);

        void Goes(string id, bool parts, bool dead = false)
        {
            if (!(Mate(id) is Companion who) || !imported.Remove(who)) return;
            if (!dead) Beam.Flash(who.who.at);
            if (Staying == who) Staying = null;
            UnityEngine.Object.Destroy(lamps[who].gameObject);
            lamps.Remove(who);
            if (chosen == who) chosen = null;
            if (parts) Part(id);
            UnityEngine.Object.Destroy(who.who.actor.gameObject);
        }

        /// <summary>Like Join, but the save does not remember it: they are gone the next time. For trying somebody out in the Editor.</summary>
        public Companion Visit(string id, Vector3 at, float heading)
        {
            var who = Add(id);
            if (who == null) return Mate(id);
            who.who.town = town;
            who.who.ore = ore;
            who.who.Put(at, heading);
            return who;
        }

        /// <summary>One of those who are with the player, or null.</summary>
        public Companion Mate(string id) => imported.Find(c => c.file.id == id);

        /// <summary>Once there are walls, floors and ore.</summary>
        public void Settle(Camp camp, Func<bool> busy, Action<Companion> spar, Action<Vector3> struck)
        {
            town = camp.town; ore = camp.ore; raised = camp.Raised; this.busy = busy; this.spar = spar; this.struck = struck;
            foreach (var c in imported)
            {
                c.who.town = town;
                c.who.ore = ore;
            }
            Gather();
        }

        /// <summary>Everybody who follows stands beside the player at once, after a jump.</summary>
        public void Gather()
        {
            foreach (var c in imported)
            {
                if (!c.Follows) continue;
                c.who.Put(player.at + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(1.8f * c.side, 0f, 0.4f), player.heading);
                c.pack.Jumped();
            }
        }

        /// <summary>Everybody goes, with their voices and their lamps: the player leaves this world.</summary>
        public void Close()
        {
            planet.Moved -= moved;
            UnityEngine.Object.Destroy(root.gameObject);
        }
        readonly Action<Func<Vector3, Vector3>> moved;

        /// <summary>James and his part of the story, which only Chapters I and II have.</summary>
        bool Told => story != null;
        bool Held => story != null && story.Holds;

        /// <summary>Those who are with the player now. James only counts once he has come along.</summary>
        public IEnumerable<Companion> All
        {
            get
            {
                if (Told && story.Now == JamesMeeting.Stage.Together) yield return story.Mate;
                foreach (var c in imported) if (c != Staying) yield return c;
            }
        }
        public IEnumerable<Companion> Imported => imported;

        // ------------------------------------------------------------ every frame

        /// <param name="driving">The player sits in the rover. Whoever follows sits beside them.</param>
        /// <param name="storm">Nobody goes off on their own in that, except to dig.</param>
        public void Tick(float dt, bool driving, bool storm)
        {
            foreach (var c in All)
            {
                if (storm && !Braves(c, c.Now))
                {
                    c.Take(Order.Follow);
                    Tell($"{c.file.name} comes back to you before the storm");
                }
                c.aboard = driving && c.Follows;
            }
            // Nobody stands through a scene with a weapon in their hand.
            if (Held || Absent) foreach (var c in All) if (!c.sparring) c.who.actor.Wield(null);
            if (Told && story.Now == JamesMeeting.Stage.Gone && !Absent && Part(story.Mate.file.id) is string left) ui.Gain($"James left your {Items.Called(left)} behind");
            foreach (var c in imported)
            {
                // Scenes are James's. The others step out of the picture.
                bool shown = c.Shown && !Held && !Absent && c != Staying;
                if (c == Staying) c.aboard = false;
                else if (c.aboard || !c.sparring && !Held && !Absent) c.Tick(dt);
                shown &= c.Shown;
                if (c.who.actor.gameObject.activeSelf != shown) c.who.actor.gameObject.SetActive(shown);
                lamps[c].enabled = shown;
                if (!shown) continue;
                c.pack.Tick(dt);
                lamps[c].transform.position = c.who.actor.ground + Quaternion.Euler(0f, c.who.heading, 0f) * new Vector3(-0.45f, 1.05f, 0.5f);
            }
            if (!ui.Sheet.Open) open = false;
            Talk(dt);
        }

        public bool Watching { set { foreach (var c in All) c.watching = value && !c.sparring; } }

        /// <summary>Whoever stands close by where the camera looks.</summary>
        public Companion Facing(float view)
        {
            Companion best = null;
            float nearest = 32f;
            foreach (var c in All)
            {
                if (!c.Close || Told && c == story.Mate && !story.Close) continue;
                var way = c.who.at - player.at;
                float off = Mathf.Abs(Mathf.DeltaAngle(view, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg));
                if (off < nearest) { nearest = off; best = c; }
            }
            return best;
        }

        /// <summary>Whoever was spoken to last if they stand here, or else the closest.</summary>
        public Companion Beside => chosen != null && chosen.Close ? chosen : All.Where(c => c.Close).OrderBy(c => (c.who.at - player.at).sqrMagnitude).FirstOrDefault();

        // ------------------------------------------------------------ levels

        public int LevelOf(Companion who) => Levels.Companion(save.growth, who.file);
        public int Gained(Companion who) => Levels.Gained(save.growth, who.file.id);
        /// <summary>For whoever counts what the wanderer learns from their work.</summary>
        public Action<float> Earned;

        // ------------------------------------------------------------ weapons

        /// <summary>After a trade, for the save.</summary>
        public Action Traded;
        Companion showing;
        float showUntil;

        /// <summary>They are gone: everybody has what was theirs again. Returns what the wanderer got back, or null.</summary>
        string Part(string who) => save.belongings.LentTo(who) == null ? null : save.belongings.Part(who, id => CompanionFile.Get(id)?.arms, save.works.sites.Concat(save.outlands.SelectMany(o => o.works.sites)).SelectMany(s => s.pieces).Select(p => p.holds));

        public string WeaponOf(Companion who)
        {
            string weapon = save.belongings.LentTo(who.file.id) ?? who.file.arms;
            return Arms.IsWeapon(weapon) ? weapon : null;
        }

        /// <summary>They draw when the wanderer does, and for a moment to look at what they were given.</summary>
        public bool Drawn(Companion who) => player.actor.Grip > Grip.Pick || who == showing && Time.time < showUntil;

        /// <summary>Everything in the bag that this one could carry instead.</summary>
        void ShowTrade(Companion who)
        {
            string theirs = WeaponOf(who), first = who.file.First;
            string what = theirs != null ? Items.Called(theirs) : "nothing";
            var page = new CraftPage { title = "TRADE WEAPONS", foot = $"{who.file.name} carries: {what}." };
            page.rows.Add(new CraftRow { heading = true, label = "YOU GET" });
            page.rows.Add(new CraftRow { item = theirs, label = theirs != null ? Items.Name(theirs) : "Nothing", note = first + "\u2019s", about = theirs != null ? Items.Get(theirs).about : $"{first} has empty hands." });
            page.rows.Add(new CraftRow { heading = true, label = "FOR ONE OF YOURS" });
            var mine = save.belongings.bag.Where(s => Arms.IsWeapon(s.id) && s.id != theirs).ToList();
            foreach (var s in mine)
            {
                string id = s.id;
                page.rows.Add(new CraftRow
                {
                    item = id, label = Items.Name(id), note = save.belongings.InHand == id ? "in your hand" : s.count > 1 ? "\u00d7 " + s.count : "",
                    about = $"{Items.Get(id).about}\n\nChoose it to give it to {first}" + (theirs != null ? $" for the {what}." : "."),
                    chosen = () => Swap(who, id)
                });
            }
            if (mine.Count == 0) page.rows.Add(new CraftRow { label = "Nothing to trade", dim = true, about = "You have no other weapon in your bag. A stone sword can be made anywhere, of wood and stone." });
            page.rows.Add(new CraftRow { label = "Back to orders", chosen = () => Show(tab) });
            ui.Sheet.Show(page);
            open = trading = true;
        }

        void Swap(Companion who, string given)
        {
            string theirs = WeaponOf(who);
            ui.CloseSheet();
            // It has claws, and nothing that it could give back
            if (who.file.arms.Length == 0) { ui.Gain($"{who.file.First} fights with its claws", false); return; }
            if (!who.Close || !save.belongings.Trade(who.file.id, who.file.arms, given)) { ui.Gain("Not now", false); return; }
            showing = who;
            showUntil = Time.time + 6f;
            ui.Gain($"{who.file.First} takes the {Items.Called(given)}");
            if (theirs != null) ui.Gain($"+1 {Items.Called(theirs)}");
            Traded?.Invoke();
        }

        // ------------------------------------------------------------ orders

        /// <summary>The button. Opens the sheet, or closes it.</summary>
        public void Toggle(Companion who = null)
        {
            if (Open) { ui.CloseSheet(); return; }
            var here = All.ToList();
            if (here.Count == 0) { ui.Gain(Told ? "Nobody is with you yet. Find James Brown first" : "Nobody travels with you", false); return; }
            tab = who != null ? here.IndexOf(who) : chosen != null && here.Contains(chosen) ? here.IndexOf(chosen) : here.Count > 1 ? here.Count : 0;
            Show(tab);
        }

        void Show(int which)
        {
            var here = All.ToList();
            tab = Mathf.Clamp(which, 0, here.Count > 1 ? here.Count : 0);
            chosen = tab < here.Count ? here[tab] : null;
            var names = here.Select(c => c.file.First).ToList();
            if (here.Count > 1) names.Add("Everyone");
            var page = new CraftPage { title = "GIVE ORDERS", tabs = names.ToArray(), tab = tab, turn = Show };
            page.foot = chosen != null ? $"{chosen.file.name}, level {chosen.Level}, is {chosen.Doing}.   {Moral(chosen)}" : string.Join("   ", here.Select(c => $"{c.file.First}: {c.Doing}."));
            page.rows.Add(new CraftRow { heading = true, label = chosen != null ? chosen.file.name.ToUpperInvariant() : "EVERYONE" });
            for (int i = 0; i < Orders.Length; i++)
            {
                var order = (Order)i;
                bool now = chosen != null ? chosen.Now == order : here.All(c => c.Now == order);
                page.rows.Add(new CraftRow
                {
                    label = Orders[i].label, note = now ? "now" : "", about = Told || order != Order.Base ? Orders[i].about : "Waits by your ship, or at your nearest teleporter when that is closer.",
                    chosen = () => { ui.CloseSheet(); Give(chosen, order); }
                });
            }
            if (chosen != null && chosen.Close)
            {
                var rival = chosen;
                if (Chat != null && Chat(rival) is Func<string> chat) page.rows.Add(new CraftRow { label = "Tell me something", about = "What is on their mind.", chosen = () => { ui.CloseSheet(); var text = chat(); Say(rival, text, Recorded(text)); } });
                string carries = WeaponOf(rival);
                page.rows.Add(new CraftRow { item = carries, label = "Trade weapons", note = carries != null ? Items.Called(carries) : "empty hands", about = "Give them a weapon out of your bag for the one they carry. They fight with whatever you give them, and what they had is yours to hold.", chosen = () => ShowTrade(rival) });
                page.rows.Add(new CraftRow { label = Style.Ask(save.belongings, Style.Of(rival.file.id)), about = "A friendly bout. Nobody is hurt. With empty hands both of you use your fists, and you learn how they fight.", chosen = () => { ui.CloseSheet(); spar(rival); } });
                page.rows.Add(new CraftRow { label = "Share your supplies", about = "Two pieces of cloth or coal, or some wood, to keep warm. A good deed: +4.", chosen = () => { ui.CloseSheet(); Shared(rival); } });
                page.rows.Add(new CraftRow { label = "Intimidate", about = "Remind them who gives the orders. An evil deed: \u22124.", chosen = () => { ui.CloseSheet(); Threatened(rival); } });
            }
            page.rows.Add(new CraftRow { label = "Alignment", about = "Where you stand between hero and villain, and what your companions have become beside you.", chosen = () => Charted() });
            if (Risen?.Invoke() is Action risen) page.rows.Add(new CraftRow { label = "The anointed", about = OfRisen, chosen = () => { ui.CloseSheet(); open = false; risen(); } });
            page.rows.Add(new CraftRow { label = "Guild", about = "Those who go where you go, and live where you want to live.", chosen = () => Guild() });
            page.rows.Add(new CraftRow { label = "Home and rent", about = "Your roommates, your tenants and what they owe you, and the room you rent in a city.", chosen = () => { ui.CloseSheet(); open = false; Home(); } });
            if (Told) page.rows.Add(new CraftRow { heading = true, label = "IN A LATER UPDATE" });
            if (Told && Mate(CompanionFile.Irie) == null) page.rows.Add(new CraftRow { label = "MC Irie", note = "Chapter III", dim = true, about = IrieLater, chosen = () => ui.Gain(IrieLater, false) });
            if (Told) page.rows.Add(new CraftRow { label = "More companions", note = "later", dim = true, about = Later, chosen = () => ui.Gain(Later, false) });
            trading = false;
            ui.Sheet.Show(page);
            open = true;
        }

        string Moral(Companion who)
        {
            var bond = save.standing.Known(who.file.id);
            string rank = who.file.unread ? "unknown" : $"{Morals.Named(who.file, bond.at)} ({Morals.Number(bond.at)})";
            return $"Alignment: {rank}.   Influence: {bond.influence:0}.";
        }

        /// <summary>The number keys: to whoever was spoken to last, or to everybody.</summary>
        public void Quick(Order order)
        {
            var here = All.ToList();
            if (here.Count == 0) return;
            if (Open) ui.CloseSheet();
            Give(chosen != null && here.Contains(chosen) ? chosen : here.Count == 1 ? here[0] : null, order);
        }

        public void Give(Companion one, Order order)
        {
            var told = (one != null ? new List<Companion> { one } : All.ToList()).Where(c => !Storm || Braves(c, order)).ToList();
            if (told.Count == 0) { ui.Gain(order == Order.Mine ? "Not in this storm" : "In this storm they only dig or stay with you", false); return; }
            if (order == Order.Build && !Plan()) return;
            foreach (var c in told) c.Take(order);
            if (one != null)
            {
                var (text, recording) = one.file.Answer(order);
                Say(one, text, recording);
            }
            else Tell($"Everyone: {Orders[(int)order].label.ToLowerInvariant()}");
        }

        /// <summary>An order that came by text. They do the same as if it was spoken, and answer in writing.</summary>
        /// <returns>What they write back.</returns>
        public string Texted(Companion one, Order order)
        {
            if (Storm && !Braves(one, order)) return order == Order.Mine ? "Not in this storm." : "Not in this storm. I can dig, or stay with you.";
            if (order == Order.Build && !Plan()) return "There\u2019s no room for a house where you are. Find me some flat, open ground.";
            one.Take(order);
            return one.file.Answer(order).text;
        }

        public bool Storm { get; set; }
        /// <summary>What somebody does in a storm: they stay with the player, or they dig. James waits it out with them.</summary>
        bool Braves(Companion who, Order order) => order == Order.Follow || order == Order.Mine && !(Told && who == story.Mate);

        /// <summary>The station, or the player's own teleporter when that is nearer. Two never stand on the same spot.</summary>
        public (double latitude, double longitude, float height) BaseFor(Companion who)
        {
            int place = Math.Max(0, All.ToList().IndexOf(who));
            var (latitude, longitude) = planet.HomePlace(8.5f - place * 1.7f, -13.5f + place * 0.5f);
            var d = Terra.Direction(latitude, longitude);
            var self = planet.DirectionAt(who.who.at);
            double nearest = Planet.Between(self, d);
            var best = (latitude, longitude, planet.GroundAt(latitude, longitude));
            foreach (var (site, pad) in town.Works.Teleporters)
            {
                double far = Planet.Between(self, Terra.Direction(site.latitude, site.longitude));
                if (far >= nearest) continue;
                nearest = far;
                var view = town.Sites.Find(v => v.site == site);
                var spot = view != null ? view.PlaceOf(new Placed { x = pad.x + 2.2f + place * 1.2f, y = pad.y, z = pad.z }) : (site.latitude, site.longitude);
                best = (spot.Item1, spot.Item2, site.height + pad.y);
            }
            return best;
        }

        // ------------------------------------------------------------ what they bring and build

        public void Bring(Companion who, List<(string item, int count)> things)
        {
            foreach (var (item, count) in things)
            {
                save.belongings.Add(item, count);
                ui.Gain($"{who.file.First}: +{count} {Items.Called(item)}  \u00b7  {save.belongings.Count(item)}");
            }
            if (things.Count > 0) Earned?.Invoke(things.Max(t => Levels.Broken(t.item, t.count)) * 0.5f);
        }

        public void Struck(Vector3 at) => struck?.Invoke(at);
        public void Tell(string text, bool good = true) => ui.Gain(text, good);

        /// <summary>True when this was not said for a minute.</summary>
        public bool Once(Companion who, string what)
        {
            if (said.TryGetValue((who, what), out float when) && Time.time - when < Minute) return false;
            said[(who, what)] = Time.time;
            return true;
        }

        /// <summary>Somebody else is at this tree, stone or lump of ore already.</summary>
        public bool Busy(Companion who, Vector3 at) => All.Any(c => c != who && c.Target is Vector3 theirs && (theirs - at).sqrMagnitude < 0.5f);

        /// <summary>The house they have not finished, if it is near, or a new one. False when there is no room for one.</summary>
        bool Plan()
        {
            if (planet.Closed is string no) { ui.Gain(no, false); return false; }
            if (player.swimming || player.airborne && player.Above > 8f) { ui.Gain("There is nowhere to build a house here", false); return false; }
            bool known = Hut != null && !Hut.Done && (Hut.At - player.at).magnitude < 120f;
            if (!known)
            {
                var hut = Hut.Near(player.at, player.heading, planet, life, town, ore, save.belongings);
                if (hut == null) { ui.Gain("No flat, open ground for a house near here", false); return false; }
                Hut = hut;
            }
            ui.Gain($"{(known ? "Back to work on the" : "A")} {Hut.matter} house, {(Hut.At - player.at).magnitude:0} m from you");
            return true;
        }

        public void PutUp(Companion who, Placed piece)
        {
            Hut.Put(piece);
            Hut.Release(who);
            raised();
            if (Hut.Done) Finished();
        }

        public void RanOut(Companion who, string of)
        {
            Tell($"{who.file.First} finds no more {of} near the house. Tell them to build again once you have some", false);
            who.Take(Order.Follow);
        }

        public void Finished()
        {
            bool built = Hut != null && !Hut.Gone;
            Hut = null;
            foreach (var c in All) if (c.Now == Order.Build) c.Take(Order.Follow);
            if (built) ui.Notice("YOUR COMPANIONS BUILT YOU A HOUSE", "A ROOF OVER YOUR HEAD", 4.5f);
        }

        // ------------------------------------------------------------ talking

        public bool Speaking => speaker != null;
        Companion speaker;
        string words;
        float spoken, length, rate, sinceLine = 99f;

        /// <summary>For the story: one of them says this, if they are here.</summary>
        public void Tells(string id, string text, string recording) { if (Mate(id) is Companion who) Say(who, text, recording); }

        void Say(Companion who, string text, string recording)
        {
            sinceLine = 0f;
            if (busy() || Held) { ui.Gain($"{who.file.First}: {text}"); return; }
            var clip = who.file.voice.Length > 0 && recording.Length > 0 ? Resources.Load<AudioClip>(recording) : null;
            length = clip != null ? clip.length : text.Length * 0.055f + 1.2f;
            rate = Mathf.Clamp(length * 0.8f / text.Length, 0.012f, 0.055f);
            voice.Stop();
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            speaker = who;
            who.who.actor.Body.Speak(voice, text, length);
            words = text;
            spoken = 0f;
            ui.Speak(who.file.name.ToUpperInvariant(), true);
        }

        void Talk(float dt)
        {
            sinceLine += dt;
            if (speaker == null) return;
            if (busy() || Held || Absent) { voice.Stop(); speaker = null; return; }        // the box is theirs now
            spoken += Time.unscaledDeltaTime;
            ui.Type(words, (int)(spoken / rate));
            if (spoken < length + 0.8f) return;
            speaker = null;
            ui.Hush();
        }

        // ------------------------------------------------------------ in a fight

        bool fighting, over, low, hurt;
        float since;

        /// <summary>
        /// When somebody last said something in a fight, by whose line it was and which. On the next floor, or the next world, there is another
        /// Party with the same people in it, and they still know what they have just said.
        /// </summary>
        static readonly Dictionary<string, float> uttered = new Dictionary<string, float>();
        const string Opened = "opened", Cheered = "cheered", Any = "anybody";
        static float Ago(string what) => uttered.TryGetValue(what, out float when) && when <= Time.time ? Time.time - when : 9999f;
        static void Now(string what) => uttered[what] = Time.time;

        /// <summary>
        /// Watches a bout and lets somebody say the line for each of its moments. Whoever fights the player speaks of themselves; whoever
        /// watches is on the player's side.
        /// </summary>
        public void Listen(Bout bout, float dt)
        {
            if (!bout.On) { fighting = false; return; }
            if (!fighting) { fighting = true; over = low = hurt = false; since = 0f; }
            var rival = All.FirstOrDefault(c => c.sparring);
            since += dt;
            // An opening line at most once a minute, whoever it comes from.
            if (since - dt < 0.4f && since >= 0.4f && Ago(Opened) > Minute && Utter(Moment.Begins, rival ?? Watcher())) Now(Opened);
            if (bout.Over && !over)
            {
                over = true;
                if (rival != null) { if (!bout.Won) Utter(Moment.Fells, rival, true); }
                else if (bout.Won && since > Real && Ago(Cheered) > Minute && Utter(Moment.Won, Watcher(), true)) Now(Cheered);
                return;
            }
            if (!bout.Fighting) return;
            if (rival != null) { if (!hurt && bout.Theirs < 0.6f) hurt = Utter(Moment.Hurt, rival); }
            else if (!low && bout.Mine < 0.3f) low = Utter(Moment.Trouble, Watcher(), true);
        }

        Companion Watcher()
        {
            var near = All.Where(c => c.Near && !c.sparring).ToList();
            return near.Count == 0 ? null : near.OrderByDescending(c => Ago(c.file.id) + Random.value * 0.01f).First();
        }

        /// <param name="pressing">It cannot wait for the pause between two lines, only for the line itself.</param>
        bool Utter(Moment moment, Companion who, bool pressing = false)
        {
            if (who == null || speaker != null || !pressing && (Mathf.Min(sinceLine, Ago(Any)) < Between || Ago(who.file.id) < Again)) return false;
            Now(who.file.id);
            Now(Any);
            var (text, recording) = who.file.Says(moment, who.Nature);
            Say(who, text, recording);
            return true;
        }

        // ------------------------------------------------------------ in a fight that is not for practice

        /// <summary>Seconds of peace before a fight counts as over, how long it has to have been one to be worth a word, and how long somebody waits before they say the same thing about another blow.</summary>
        const float Calm = 1.6f, Worth = 5f, Rare = 40f;
        bool battle, called, sinking;
        int fell;
        float battled, calmed;
        bool Free => speaker == null && !busy() && !Held && !Absent;

        /// <summary>
        /// Those who came along fight for their lives here, and not in a bout: against the creatures of Olympus Mons, against the hermit, in New
        /// London, among the lions. Told every frame whether there is anything left to fight, and how much the player has left, 0 to 1.
        /// </summary>
        /// <param name="opens">Somebody says a word when it begins.</param>
        /// <param name="closes">And when it is over, if they have won.</param>
        public void Battle(bool on, float mine, float dt, bool opens = true, bool closes = true)
        {
            if (!on && !battle) return;
            if (on)
            {
                if (!battle) { battle = true; called = sinking = false; fell = 0; battled = 0f; }
                calmed = 0f;
                battled += dt;
                if (mine > 0.7f) sinking = false;
                if (!Free) return;
                if (!sinking && mine < 0.3f) { sinking = Utter(Moment.Trouble, Watcher(), true); return; }
                // Whoever has not found the moment by then keeps it to themselves.
                if (opens && !called && battled >= 0.4f && battled < 3f && Ago(Opened) > Minute && Utter(Moment.Begins, Watcher())) { called = true; Now(Opened); }
                return;
            }
            if ((calmed += dt) < Calm) return;
            bool won = closes && fell > 0 && battled > Worth && Ago(Cheered) > Minute;
            if (won && Free && Utter(Moment.Won, Watcher(), true)) { Now(Cheered); won = false; }
            // The last word waits a little for whoever is still talking.
            if (!won || calmed > 6f) battle = false;
        }

        /// <summary>Something in such a fight has gone down, by the hand of one of them or, without one, of anybody else.</summary>
        public void Felled(Companion by)
        {
            fell++;
            Cry(Moment.Fells, by);
        }

        /// <summary>One of them was hit in such a fight.</summary>
        public void Wounded(Companion who) => Cry(Moment.Hurt, who);

        void Cry(Moment moment, Companion who)
        {
            string what = who == null ? null : who.file.id + "." + moment;
            if (who == null || !battle || !Free || Ago(what) < Rare) return;
            if (Utter(moment, who)) Now(what);
        }

        /// <summary>Whoever is talking stops, because somebody else has something to say.</summary>
        /// <param name="over">The fight is over as well, and nobody has won it.</param>
        public void Hush(bool over = false)
        {
            if (over) battle = false;
            if (speaker == null) return;
            voice.Stop();
            speaker.who.actor.Body.Hush();
            speaker = null;
            ui.Hush();
        }
    }
}
