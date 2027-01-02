using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Everything the player makes and uses out in the world: ore and its pickaxes, the bag and the crafting table, building, chests,
    /// mannequins, beds, signs, teleporters and rovers. FrontierDirector tells it what the player presses; what it needs of the
    /// director it asks for with events.
    /// </summary>
    public class Camp
    {
        static readonly string[] Tabs = { "Bag", "Make", "Armour", "Weapons", "Build" };
        /// <summary>The teleporter that has always stood by the station, metres east and north of the lantern.</summary>
        static readonly Vector2 StationPad = new Vector2(-9.5f, -19.5f);
        public const string Station = "station";

        public readonly Settlement town;
        public readonly OreField ore;
        public readonly Builder builder;
        public readonly Radio radio;
        public Rover Rover { get; private set; }

        /// <summary>To a place on the planet, with the height above the ground for one on an upper floor.</summary>
        public event Action<double, double, float> Travel;
        /// <summary>They lie down in this bed.</summary>
        public event Action<SiteView, Placed> Sleep;
        /// <summary>Something was made, built or put away that belongs in the save.</summary>
        public event Action Changed;
        /// <summary>True for a piece that was put up.</summary>
        public event Action<string> Made;
        public event Action<AudioClip, float> Sounded;
        /// <summary>Something was broken up or made that teaches the wanderer something.</summary>
        public event Action<float> Earned;

        readonly Planet planet;
        readonly PlanetLife life;
        readonly Explorer player;
        readonly FrontierView ui;
        readonly ExpeditionSave save;
        readonly AudioClip built = Sounds.Build(), beep = Sounds.Beep();
        readonly List<(string item, int count)> found = new List<(string, int)>();
        (SiteView site, Placed piece) near;
        Rover beside;
        int tab, chestTab;
        /// <summary>A crafting table waits in the bag and none stands anywhere yet.</summary>
        bool unset;
        /// <summary>Building was opened for one thing only.</summary>
        bool once;
        /// <summary>Seconds that the pickaxe stays out after it hit ore.</summary>
        float mining;
        /// <summary>When something may be put down. The press that opened building is not the one that places.</summary>
        float placeable;

        /// <summary>Where the player sits: which seat of which piece, and where they stood before, in the frame of its site.</summary>
        (SiteView site, Placed piece, int which, Vector3 from)? sits;

        Belongings Bag => save.belongings;
        public bool SheetOpen => ui.Sheet.Open;
        public bool Building => builder.On;
        public bool Driving => Rover != null;

        /// <summary>The same on another world, for whoever has landed there. What stands there is kept with that world.</summary>
        public Camp(Planet planet, PlanetLife life, Explorer player, FrontierView ui, ExpeditionSave save, Settlement town, OreField ore, Radio radio)
        {
            this.planet = planet; this.life = life; this.player = player; this.ui = ui; this.save = save; this.town = town; this.ore = ore; this.radio = radio;
            builder = new Builder(planet, life, town, ore, save.belongings);
            player.town = town;
            player.ore = ore;
            Ready_();
        }

        void Ready_()
        {
            builder.Built += Built;
            player.seat = () => Seat;
            player.rises = Rise;
        }

        public Camp(Planet planet, PlanetLife life, Explorer player, FrontierView ui, ExpeditionSave save)
        {
            this.planet = planet; this.life = life; this.player = player; this.ui = ui; this.save = save;
            town = Settlement.Begin(planet, life, save.works);
            ore = OreField.Begin(planet, life, save.works);
            builder = new Builder(planet, life, town, ore, save.belongings);
            radio = Radio.Begin(save.works);
            player.town = town;
            player.ore = ore;
            var (latitude, longitude) = planet.HomePlace(StationPad.x, StationPad.y);
            var station = new Site { id = Station, owner = Station, latitude = latitude, longitude = longitude, height = planet.Terra.At(Terra.Direction(latitude, longitude), 1f).height };
            station.pieces.Add(new Placed { kind = "teleporter", text = "Research station" });
            town.Adopt(station);
            foreach (var s in Sights.All.Concat(Sights.Story))
            {
                (latitude, longitude) = s.Place(s.padX, s.padZ);
                var public_ = new Site { id = s.id, owner = Station, latitude = latitude, longitude = longitude, height = planet.Terra.At(Terra.Direction(latitude, longitude), 1f).height + (s.kind == SightKind.City ? 0.06f : 0f) };
                public_.pieces.Add(new Placed { kind = "teleporter", text = s.name });
                town.Adopt(public_);
            }
            Ready_();
        }

        // ------------------------------------------------------------ sitting down

        /// <summary>The middle of the seat the player sits on, and which way they look. Null while they stand.</summary>
        public (Vector3 at, float yaw)? Seat
        {
            get
            {
                if (!(sits is (SiteView v, Placed p, int which, _))) return null;
                if (!town.Sites.Contains(v) || !v.site.pieces.Contains(p)) { sits = null; return null; }
                int i = 0;
                foreach (var seat in Settlement.Seats(v, p)) if (i++ == which) return seat;
                return null;
            }
        }

        /// <summary>Where they have just got up to, for whoever moves the player. In the scene.</summary>
        public Vector3? Stood;

        /// <summary>Gets up. Where the player stands after that, in the scene.</summary>
        public Vector3 Rise()
        {
            var back = sits is (SiteView v, _, _, Vector3 from) ? v.Scene(from) : player.at;
            sits = null;
            Stood = back;
            return back;
        }

        void SitDown(SiteView v, Placed p)
        {
            if (!(town.FreeSeat(v, p, player.at) is (Vector3 at, _))) { ui.Gain("Somebody sits there already", false); return; }
            int i = 0;
            foreach (var seat in Settlement.Seats(v, p)) { if ((seat.at - at).sqrMagnitude < 1e-4f) { sits = (v, p, i, v.Local(player.at)); return; } i++; }
        }

        void Built(Placed piece, SiteView site, bool up)
        {
            Sounded?.Invoke(built, up ? 0.7f : 0.45f);
            if (up && once) builder.Close();
            if (up)
            {
                Made?.Invoke(piece.kind);
                if (piece.kind == "sign" || piece.kind == "teleporter") Name(site, piece);
            }
            Changed?.Invoke();
        }

        /// <summary>Companions put up a piece of a house.</summary>
        public void Raised()
        {
            Sounded?.Invoke(built, 0.6f);
            Changed?.Invoke();
        }

        void Name(SiteView site, Placed piece)
        {
            builder.Close();
            bool sign = piece.kind == "sign";
            if (!sign && piece.text.Length == 0) piece.text = "Camp " + (1 + town.Works.Teleporters.Count(t => t.pad != piece));
            town.Redraw(site);
            ui.Sheet.Write(sign ? "SIGN" : "TELEPORTER", sign ? "What should it say?" : "What is this place called?", piece.text, sign ? 60 : 24, text =>
            {
                piece.text = text.Length > 0 || sign ? text : piece.text;
                town.Redraw(site);
                ui.CloseSheet();
                Changed?.Invoke();
            });
        }

        // ------------------------------------------------------------ every frame

        /// <summary>What E would do. Null for nothing.</summary>
        public string Offer
        {
            get
            {
                if (Driving) return Mathf.Abs(Rover.speed) < 1.2f ? "Leave the rover" : null;
                if (Seat != null) return "Get up";
                if (near.piece is Placed p && Pieces.Get(p.kind) is PieceKind kind)
                {
                    if (kind.seats != null) return "Sit down";
                    if (Cozy.Next(p) is BuildStage next) return $"Build {next.name}: {Items.List(next.needs)}";
                    if (p.kind == "vegetables")
                    {
                        bool glass = near.site.UnderGlass(p);
                        string crop = Cozy.TintOf(p).name;
                        return Cozy.Grown(p, DateTime.UtcNow, glass) >= 1f ? $"Pick the {crop}" : $"{char.ToUpperInvariant(crop[0])}{crop.Substring(1)}: ready in {Cozy.MinutesLeft(p, DateTime.UtcNow, glass)} min";
                    }
                    if (p.kind == "kitchen" || p.kind == "campfire" && !p.off) return "Cook";
                    if (p.kind != "furnace" && Cozy.Switches(kind)) return kind.burns ? p.off ? "Light the fire" : "Put out the fire" : p.off ? "Switch on the light" : "Switch off the light";
                }
                if (near.piece != null)
                    return near.piece.kind switch
                    {
                        "table" => "Craft", "furnace" => "Use the furnace", "bed" => "Sleep", "chest" => "Open the chest", "mannequin" => "Mannequin",
                        "sign" => "Write on the sign", _ => "Teleport"
                    };
                return beside != null ? "Drive the rover" : unset ? "Set up the crafting table" : null;
            }
        }

        public void Use()
        {
            if (Driving) { Leave(); return; }
            if (Seat != null) { player.Put(Rise(), player.heading); return; }
            if (near.piece == null) { if (beside != null) Enter(beside); else if (unset) SetUp(Pieces.Get("table")); return; }
            var (site, piece) = near;
            var kind = Pieces.Get(piece.kind);
            if (kind.seats != null) { SitDown(site, piece); return; }
            if (Cozy.Next(piece) != null) { Further(site, piece); return; }
            switch (piece.kind)
            {
                case "vegetables": Pick(site, piece); break;
                case "kitchen": Cook(site, piece); break;
                case "campfire" when !piece.off: Cook(site, piece); break;
                case "campfire": case "hearth": case "lantern": case "streetlamp": case "strings": case "festoon": case "hanging": Switch(site, piece); break;
                case "table": case "furnace": tab = 1; ShowTab(tab); break;
                case "bed": Sleep?.Invoke(site, piece); break;
                case "chest": Chest(piece); break;
                case "mannequin": Mannequin(site, piece); break;
                case "sign": Name(site, piece); break;
                case "teleporter": Pads(piece); break;
            }
        }

        /// <summary>A lamp or a fire. A whole row of string lights goes on and off together.</summary>
        void Switch(SiteView site, Placed piece)
        {
            piece.off = !piece.off;
            if (piece.kind == "strings" || piece.kind == "festoon")
                foreach (var p in site.site.pieces) if (p.kind == piece.kind && Mathf.Abs(p.y - piece.y) < 1f && new Vector2(p.x - piece.x, p.z - piece.z).magnitude < 16f) p.off = piece.off;
            town.Refresh(site);
            Sounded?.Invoke(built, 0.2f);
            Changed?.Invoke();
        }

        /// <summary>Takes what has grown, and plants the same again.</summary>
        void Pick(SiteView site, Placed bed)
        {
            var now = DateTime.UtcNow;
            bool glass = site.UnderGlass(bed);
            if (Cozy.Grown(bed, now, glass) < 1f) { ui.Gain($"Not ready yet: {Cozy.MinutesLeft(bed, now, glass)} more minutes{(glass ? "" : ". Under a glass roof it takes half as long")}", false); return; }
            // All beds of the garden that are ready, so that nobody walks from one to the next
            int beds = 0;
            foreach (var p in site.site.pieces)
            {
                if (p.kind != "vegetables" || new Vector2(p.x - bed.x, p.z - bed.z).magnitude > 9f || Mathf.Abs(p.y - bed.y) > 1.5f || Cozy.Grown(p, now, site.UnderGlass(p)) < 1f) continue;
                var (item, count) = Cozy.Crop(p);
                Bag.Add(item, count);
                ui.Gain($"+{count} {Items.Called(item)}  \u00b7  {Bag.Count(item)}");
                p.since = now.Ticks;
                beds++;
            }
            site.Ripen();
            Earned?.Invoke(Levels.Craft * beds);
            Sounded?.Invoke(built, 0.35f);
            Changed?.Invoke();
        }

        /// <summary>The next stage of something large.</summary>
        void Further(SiteView site, Placed piece)
        {
            var next = Cozy.Next(piece);
            builder.Stores.Look(player.at);
            if (!builder.Stores.Pay(next.needs)) { ui.Gain(builder.Stores.Lacks(next.needs), false); return; }
            piece.stage++;
            town.Redraw(site);
            Sounded?.Invoke(built, 0.9f);
            Earned?.Invoke(Levels.Gear);
            bool whole = Cozy.Next(piece) == null;
            string name = Pieces.Get(piece.kind).name;
            if (whole) ui.Notice("IT IS FINISHED", name.ToUpperInvariant(), 5f);
            else ui.Gain($"{name}: {next.name} is done. Next comes {Cozy.Next(piece).name}".Replace("s is done", "s are done"));
            Made?.Invoke(piece.kind);
            Changed?.Invoke();
        }

        void Cook(SiteView site, Placed piece)
        {
            builder.Stores.Look(player.at);
            var page = new CraftPage { title = piece.kind == "kitchen" ? "KITCHEN" : "CAMPFIRE", foot = "Vegetables come out of the beds you plant. Eating warms your suit: choose it in the bag." };
            if (piece.kind == "campfire") page.rows.Add(new CraftRow { label = "Put out the fire", note = "", about = "You can light it again at any time.", chosen = () => { ui.CloseSheet(); Switch(site, piece); } });
            page.rows.Add(new CraftRow { heading = true, label = Items.Kitchen.ToUpperInvariant() });
            foreach (var r in Items.Recipes)
            {
                if (r.bench != Bench.Kitchen) continue;
                bool paid = builder.Stores.Has(r.needs);
                page.rows.Add(new CraftRow
                {
                    item = r.makes, label = Items.Name(r.makes), note = Items.List(r.needs), dim = !paid,
                    about = $"{Items.Get(r.makes).about}\n\nGives your suit back {Items.Warms(r.makes):0}%.\n\n{(paid ? "Choose it to cook it." : "Missing: " + builder.Stores.Missing(r.needs) + ".")}\n\nIn your bag: {Bag.Count(r.makes)}",
                    chosen = () => { Make(r); Cook(site, piece); }
                });
            }
            ui.Sheet.Show(page);
        }

        public void Tick(float dt, bool free, IEnumerable<Vector3> people)
        {
            town.People.Clear();
            town.People.Add(player.at);
            town.People.AddRange(people);
            town.Tick(player.at, dt);
            ore.Tick(player.at, dt);
            foreach (var r in town.Rovers) if (r != Rover && r.gameObject.activeSelf && Mathf.Abs(r.speed) > 0.01f) r.Tick(Vector2.zero, false, dt);
            // A fire warms whoever is near, and holds its own against most storms.
            if (!Driving && Bag.heat < Belongings.FullHeat && town.Hearth(player.at, 3.6f) != null) Bag.heat = Mathf.Min(Belongings.FullHeat, Bag.heat + 2.5f * dt);
            bool can = free && !Driving && !Building && !player.airborne && !player.swimming && Seat == null;
            near = can ? town.Usable(player.at, player.heading) : default;
            beside = can && near.piece == null ? town.NearestRover(player.at, 3.1f) : null;
            unset = can && Waiting;
            mining -= dt;
        }

        // ------------------------------------------------------------ in the hand

        /// <summary>What the player's right hand holds just now. The pickaxe comes out by itself for ore.</summary>
        public string InHand => mining > 0f && Bag.BestPick != null ? Bag.BestPick : Bag.InHand;
        /// <summary>How much further than a fist that reaches.</summary>
        public float ArmReach => player.actor.Grip == Grip.Rifle ? player.actor.Shoots ? 0.3f : player.actor.Reaches : Arms.Reach(player.actor.Grip);

        /// <summary>Right before a blow: picks up what it takes for whatever they stand in front of.</summary>
        public void Ready()
        {
            if (Bag.BestPick != null && ore.Facing(player.at, player.heading) != null) mining = 2.6f;
            else mining = 0f;
        }

        public void Swap(int by)
        {
            string before = Bag.InHand;
            mining = 0f;
            Bag.HoldNext(by);
            if (Bag.InHand == before) { ui.Gain(before == null ? "There is nothing in your bag to hold" : $"Only the {Items.Called(before)} to hold", false); return; }
            Taken();
        }

        /// <summary>The next way to fight with bare hands.</summary>
        public void Learn()
        {
            if (Bag.InHand != null) { ui.Gain("Empty your hands first, then choose how to fight", false); return; }
            Bag.NextStyle();
            if (Bag.style.Length == 0 && Bag.lessons.Count == 0) { ui.Gain("You only know how to throw a punch. Spar with empty hands against somebody who knows more", false); return; }
            Fight(Style.Get(Bag.style));
        }

        void Fight(Style how)
        {
            Bag.style = how.id;
            ui.Gain(how.name);
            Sounded?.Invoke(built, 0.3f);
            Changed?.Invoke();
        }

        void Taken()
        {
            ui.Gain(Bag.InHand == null ? $"Empty hands  \u00b7  {Style.Get(Bag.style).name}" : $"In your hand: {Items.Called(Bag.InHand)}");
            Sounded?.Invoke(built, 0.3f);
            Changed?.Invoke();
        }

        /// <summary>A blow with whatever is in their hands. True when it hit something.</summary>
        public bool Struck()
        {
            var ahead = player.at + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(0f, 0.55f, 0.95f);
            int skill = Levels.Mining(save.growth.Level);
            var blow = ore.Strike(player.at, player.heading, Bag.Pick, 0.5f * skill);
            if (blow.node != null)
            {
                if (blow.tooHard) ui.Gain($"{blow.node.lode.name}: it takes a {Items.Called(Items.Picks[blow.node.lode.tier])}", false);
                if (blow.broke) { Pocket(blow.found); Earned?.Invoke(blow.node.lode.item == OreField.Crate ? Levels.Crate : Levels.Broken(blow.node.lode.item, 1)); Changed?.Invoke(); }
                return true;
            }
            found.Clear();
            var (grip, matter) = Arms.Of(InHand);
            if (!life.Smash(ahead, 0.75f + ArmReach * 0.6f, found, Mathf.Max(1, (matter != null ? Arms.Fells(grip, matter) : 3) - skill))) return false;
            Pocket(found);
            foreach (var (item, count) in found) Earned?.Invoke(Levels.Broken(item, count));
            return true;
        }

        void Pocket(List<(string item, int count)> things)
        {
            foreach (var (item, count) in things)
            {
                Bag.Add(item, count);
                ui.Gain($"+{count} {Items.Called(item)}  \u00b7  {Bag.Count(item)}");
            }
        }

        // ------------------------------------------------------------ rover

        void Enter(Rover rover)
        {
            Rover = rover;
            beside = null;
            rover.Enter();
            player.actor.gameObject.SetActive(false);
            radio.Enter();
            string turn = Mobile.On ? "tap RADIO" : "Q", skip = Mobile.On ? "SKIP" : "R";
            ui.Gain(radio.On ? $"On the radio: {radio.Station.name}  \u00b7  {turn} for another station, {skip} for the next programme" : $"The radio is off  \u00b7  {turn} to switch it on");
        }

        /// <summary>The next station on the radio, or silence.</summary>
        public void Tune()
        {
            radio.Next();
            Announce();
            Changed?.Invoke();
        }

        /// <summary>The next episode or song on the same station.</summary>
        public void Skip()
        {
            radio.Skip();
            Announce();
        }

        void Announce()
        {
            if (radio.On) ui.Notice((radio.Station.owner == null ? radio.Now.title : $"{radio.Station.owner}  \u00b7  {radio.Now.title}").ToUpperInvariant(), radio.Station.name.ToUpperInvariant(), 3.5f);
            else ui.Notice("RADIO", "OFF", 1.8f);
        }

        public void Leave()
        {
            var rover = Rover;
            Rover = null;
            rover.Exit();
            radio.Exit();
            Vector3 left = rover.Beside(-1f), right = rover.Beside(1f), clear = town.Around(life.Around(left));
            player.actor.gameObject.SetActive(true);
            player.Put((clear - left).sqrMagnitude < 0.2f ? left : right, rover.heading);
            Changed?.Invoke();
        }

        /// <summary>Drives instead of walking. The player's own place is the driver's seat.</summary>
        public void Drive(Vector2 way, bool fast, bool dark, float dt)
        {
            Rover.Tick(way, fast, dt);
            Rover.Light(dark);
            player.at = Rover.at;
            player.heading = Rover.heading;
            player.speed = new Vector2(Mathf.Sin(Rover.heading * Mathf.Deg2Rad), Mathf.Cos(Rover.heading * Mathf.Deg2Rad)) * Rover.speed;
            player.climb = 0f;
            player.airborne = player.swimming = false;
            player.actor.ground = Rover.at;
        }

        // ------------------------------------------------------------ building

        public void ToggleBuilding(PieceKind kind = null)
        {
            once = false;
            if (Building && kind == null) { builder.Close(); return; }
            if (Driving) return;
            if (planet.Closed is string no) { ui.Gain(no, false); return; }
            if (Seat != null) player.Put(Rise(), player.heading);
            ui.CloseSheet();
            placeable = Time.unscaledTime + 0.3f;
            builder.Open(kind ?? (Waiting ? Pieces.Get("table") : null));
        }

        /// <summary>Puts one thing from the bag into the world and is done.</summary>
        void SetUp(PieceKind kind)
        {
            if (Driving) { ui.Gain("Get out of the rover first", false); return; }
            ToggleBuilding(kind);
            if (!Building) return;
            once = true;
            ui.Gain($"Look where it should go, then {(Mobile.On ? "tap PLACE" : "click")}");
        }

        bool Waiting => Bag.Count("table") > 0 && !town.Works.sites.Exists(s => s.pieces.Exists(p => p.kind == "table"));

        public void Place() { if (Time.unscaledTime >= placeable && !builder.Place()) ui.PlanSays(builder.Why); }
        public void Undo() { string why = builder.Undo(); if (why != null) ui.PlanSays(why); else Sounded?.Invoke(built, 0.3f); }
        public void Copy() { string why = builder.Copy(); if (why != null) ui.PlanSays(why); }
        public void Dismantle() { string why = builder.Dismantle(); if (why != null) ui.PlanSays(why); }

        // ------------------------------------------------------------ the sheet

        public void Toggle()
        {
            if (SheetOpen) { ui.CloseSheet(); return; }
            if (Building) builder.Close();
            ShowTab(tab);
        }

        /// <summary>Esc closes one thing at a time. True when there was one.</summary>
        public bool Cancel()
        {
            if (SheetOpen) { ui.CloseSheet(); return true; }
            if (!Building) return false;
            builder.Close();
            return true;
        }

        void ShowTab(int which)
        {
            tab = which;
            var page = new CraftPage { title = Speech.Name(save.look.callsign).ToUpperInvariant(), tabs = Tabs, tab = which, turn = ShowTab };
            if (which == 0) FillBag(page);
            else if (which == 1) FillRecipes(page, Sort.Things);
            else if (which == 2) { FillWorn(page); FillRecipes(page, Sort.Armour); }
            else if (which == 3) { FillHeld(page); FillRecipes(page, Sort.Weapons); }
            else FillPieces(page);
            ui.Sheet.Show(page);
        }

        /// <summary>A bench that is not one of the pieces somebody built, like the one in the workshop of a ship.</summary>
        public Func<bool> Beside;
        /// <summary>The bag, open at one of its pages.</summary>
        public void Opens(int which) { tab = which; ShowTab(which); }

        bool At(Bench bench) => bench == Bench.Hands || bench == Bench.Kitchen && (Reach("kitchen") || town.Hearth(player.at, 4.5f)?.piece.kind == "campfire") || Beside?.Invoke() == true || bench != Bench.Kitchen && Worked(bench);
        bool Worked(Bench bench) => town.Usable(player.at, player.heading).piece?.kind == (bench == Bench.Table ? "table" : "furnace") || Reach(bench == Bench.Table ? "table" : "furnace");

        /// <summary>One stands within a few steps, whichever way they face.</summary>
        bool Reach(string kind)
        {
            foreach (var v in town.Sites)
                if (v.site.owner.Length == 0)
                    foreach (var p in v.site.pieces)
                        if (p.kind == kind && (v.Scene(p) - player.at).sqrMagnitude < 4.5f * 4.5f) return true;
            return false;
        }

        void FillBag(CraftPage page)
        {
            page.empty = "Your bag is empty. Hit rocks for stone and bushes for cloth, fell trees for wood, and break open the supply crates around the station.";
            page.foot = $"Pickaxe: {(Bag.Pick == 0 ? "bare hands" : Items.Called(Items.Picks[Bag.Pick]))}. The best one in the bag is always used.   {Progress}";
            foreach (var s in Bag.bag.OrderBy(s => Order(s.id)).ToList())
            {
                var row = new CraftRow { item = s.id, label = Items.Name(s.id), note = "\u00d7 " + s.count, about = Items.Get(s.id).about };
                var kind = Pieces.Get(s.id);
                if (Items.ArmourOf(s.id).matter != null)
                {
                    row.about += "\n\nChoose it to put it on.";
                    row.chosen = () => { Bag.Wear(s.id); Worn(); ShowTab(0); };
                }
                else if (s.id == "thermal")
                {
                    row.about += "\n\nChoose it to use it.";
                    row.chosen = () => { bool did = Bag.Recharge(); ui.Gain(did ? $"Suit protection at {Bag.heat:0}%" : "Your suit is full", did); if (did) { Sounded?.Invoke(built, 0.35f); Changed?.Invoke(); } ShowTab(0); };
                }
                else if (Items.Warms(s.id) > 0f)
                {
                    row.about += $"\n\nChoose it to eat it. It gives your suit back {Items.Warms(s.id):0}%.";
                    row.chosen = () => { bool did = Bag.Eat(s.id); ui.Gain(did ? $"That was good. Suit protection at {Bag.heat:0}%" : "Your suit is full. Keep it for later", did); if (did) { Sounded?.Invoke(built, 0.25f); Changed?.Invoke(); } ShowTab(0); };
                }
                else if (kind != null)
                {
                    row.about += "\n\nChoose it to set it up.";
                    row.chosen = () => SetUp(kind);
                }
                else if (Arms.Of(s.id).matter != null)
                {
                    if (Bag.InHand == s.id) row.note = "in your hand";
                    row.about += "\n\nChoose it to hold it.";
                    row.chosen = () => { Bag.Hold(s.id); mining = 0f; Taken(); ShowTab(0); };
                }
                page.rows.Add(row);
            }
        }

        /// <summary>The level, and what is left until the next.</summary>
        string Progress
        {
            get
            {
                var (level, into, need) = Levels.Of(save.growth.experience);
                return $"Level {level}" + (need > 0 ? $": {need - into} XP to the next." : ", the highest there is.");
            }
        }

        static int Order(string id)
        {
            int i = 0;
            foreach (var item in Items.All) { if (item.id == id) return i; i++; }
            return i;
        }

        enum Sort { Things, Armour, Weapons }
        static Sort SortOf(string id) => Items.ArmourOf(id).matter != null ? Sort.Armour : Arms.IsWeapon(id) ? Sort.Weapons : Sort.Things;

        /// <summary>What can be held, with the thing they hold now marked.</summary>
        void FillHeld(CraftPage page)
        {
            page.foot = $"{(Mobile.On ? "Choose" : "Q or the wheel changes")} what you hold. For ore the pickaxe comes out by itself.";
            page.rows.Add(new CraftRow { heading = true, label = "TO HOLD" });
            void Row(string id, string label, string about) => page.rows.Add(new CraftRow
            {
                item = id, label = label, note = Bag.InHand == id ? "in your hand" : "", about = about + "\n\nChoose it to hold it.",
                chosen = () => { Bag.Hold(id); mining = 0f; Taken(); ShowTab(3); }
            });
            if (Bag.BestPick != null) Row(Bag.BestPick, Items.Name(Bag.BestPick), Items.Get(Bag.BestPick).about);
            foreach (var s in Bag.bag.OrderBy(s => Order(s.id))) if (Arms.IsWeapon(s.id)) Row(s.id, Items.Name(s.id), Items.Get(s.id).about);
            Row(null, "Empty hands", $"Fists do for bushes, trees and loose stones, and strike for {Arms.Bite(Grip.None, null)} in a bout. Whoever spars with you puts their weapon away as well.");
            page.rows.Add(new CraftRow { heading = true, label = "TO FIGHT WITH BARE HANDS" });
            string throws = Mobile.On ? "Guard and attack: a throw. Guard and use: a kick." : "Right mouse button and a click: a throw. Z or K: a kick. Y: the next style.";
            page.rows.Add(new CraftRow { label = Style.Plain.name, note = Bag.style.Length == 0 ? "your style" : "", about = Style.Plain.about + "\n\nChoose it to fight like that.", chosen = () => { Fight(Style.Plain); ShowTab(3); } });
            foreach (var s in Style.All)
            {
                if (!Bag.Knows(s.id))
                {
                    int had = Bag.Lessons(s.id);
                    page.rows.Add(new CraftRow
                    {
                        label = s.name, note = had > 0 ? $"{had} of {Style.Lessons}" : "not learned", dim = true,
                        about = $"{s.about}\n\nTo learn it, spar with empty hands against somebody who knows it. Whoever you ask with empty hands says what they know, companions as well. Beat them and it is yours. Lose, and you still learn a third of it."
                    });
                    continue;
                }
                page.rows.Add(new CraftRow
                {
                    label = s.name, note = Style.Get(Bag.style) == s ? "your style" : "",
                    about = $"{s.about}\n\n{string.Join(", ", s.combination.Select(t => t.name.ToLowerInvariant()))}.\nHeld back: {s.heavy.name.ToLowerInvariant()}. To throw: {s.takes.name.ToLowerInvariant()}.\n\n{throws}\n\nChoose it to fight like that.",
                    chosen = () => { Fight(s); if (Bag.InHand != null) { Bag.Hold(null); mining = 0f; Taken(); } ShowTab(3); }
                });
            }
        }

        void FillRecipes(CraftPage page, Sort sort)
        {
            bool table = At(Bench.Table), furnace = At(Bench.Furnace);
            builder.Stores.Look(player.at);
            if (sort == Sort.Things) page.foot = table ? "The crafting table is in reach." : "Most things need a crafting table within a few steps. The table itself can be made anywhere.";
            string group = null;
            foreach (var r in Items.Recipes)
            {
                if (SortOf(r.makes) != sort) continue;
                if (group != r.group) page.rows.Add(new CraftRow { heading = true, label = (group = r.group).ToUpperInvariant() });
                bool bench = r.bench == Bench.Hands || (r.bench == Bench.Table ? table : r.bench == Bench.Furnace ? furnace : At(Bench.Kitchen)), paid = builder.Stores.Has(r.needs);
                var item = Items.Get(r.makes);
                string missing = r.elsewhere && !paid ? "Carax ore is only found on Carax." : !paid ? "Missing: " + builder.Stores.Missing(r.needs) + "." : !bench ? $"Stand by {Items.Place(r.bench)}." : "Choose it to make it.";
                page.rows.Add(new CraftRow
                {
                    item = r.makes, label = r.count > 1 ? $"{item.name} \u00d7 {r.count}" : item.name, note = Items.List(r.needs), dim = !paid || !bench,
                    about = $"{item.about}\n\n{missing}\n\nIn your bag: {Bag.Count(r.makes)}",
                    chosen = () => Make(r)
                });
            }
        }

        void Make(Recipe r)
        {
            if (!At(r.bench)) { ui.Gain($"You need {Items.Place(r.bench)} beside you", false); return; }
            if (!builder.Stores.Pay(r.needs)) { ui.Gain(r.elsewhere ? "Carax ore is only found on Carax" : "Missing: " + builder.Stores.Missing(r.needs), false); return; }
            Bag.Add(r.makes, r.count);
            Sounded?.Invoke(built, 0.55f);
            ui.Gain($"+{r.count} {Items.Called(r.makes)}");
            Earned?.Invoke(SortOf(r.makes) != Sort.Things || Arms.Of(r.makes).matter != null ? Levels.Gear : Levels.Craft);
            // A new weapon goes into the hand, and furniture straight to where it should stand.
            if (Arms.IsWeapon(r.makes)) Bag.Hold(r.makes);
            Changed?.Invoke();
            if (!Driving && Pieces.Get(r.makes) is PieceKind kind) SetUp(kind); else ShowTab(tab);
        }

        void FillWorn(CraftPage page)
        {
            page.rows.Add(new CraftRow { heading = true, label = "WEARING" });
            for (int s = 0; s < Items.Slots; s++)
            {
                int slot = s;
                string on = Bag.Worn(s);
                page.rows.Add(new CraftRow
                {
                    item = on, label = on != null ? Items.Name(on) : $"No {Items.SlotNames[s]}", dim = on == null, note = on != null ? "take off" : "",
                    about = on != null ? Items.Get(on).about : "Make one below. Choosing it in the bag puts it on.",
                    chosen = () => { if (on == null) return; Bag.Undress(slot); Worn(); ShowTab(2); }
                });
            }
            var set = Bag.WholeSet;
            page.foot = $"Your armour keeps out {Bag.Warmth * 100f:0}% of a storm and takes {Bag.Guard}% of a blow{(set != null ? $": a whole {set.name.ToLowerInvariant()} set" : "")}.";
        }

        void Worn()
        {
            Armoury.Dress(player.actor, save.look, Catalog, Bag);
            Sounded?.Invoke(built, 0.35f);
            Changed?.Invoke();
        }

        public SpeciesCatalog Catalog;

        /// <summary>Adds whoever would help to the list of pieces.</summary>
        public Action<CraftPage> Hands;

        void FillPieces(CraftPage page)
        {
            page.foot = "Taking a piece down gives all of it back. What lies in your chests within thirty metres counts as well.";
            var stores = builder.Stores;
            stores.Look(player.at);
            string group = null;
            foreach (var k in Pieces.All)
            {
                if (k.Bagged && Bag.Count(k.id) == 0) continue;
                if (group != k.group) page.rows.Add(new CraftRow { heading = true, label = (group = k.group).ToUpperInvariant() });
                if (k.Bagged) { page.rows.Add(new CraftRow { item = k.id, label = k.name, note = "\u00d7 " + Bag.Count(k.id), about = Items.Get(k.id).about, chosen = () => ToggleBuilding(k) }); continue; }
                if (k.Building)
                {
                    page.rows.Add(new CraftRow { label = k.name, note = $"{k.cost} of any wall material", about = k.about + "\n\nMaterials: " + string.Join(", ", Items.Walls.Select(m => $"{m.name.ToLowerInvariant()} ({stores.Count(m.item)} {Items.Called(m.item)})")) + ".", chosen = () => ToggleBuilding(k) });
                    continue;
                }
                var first = k.stages != null ? k.stages[0].needs : k.needs;
                string about = k.about;
                if (k.stages != null) about += "\n\n" + string.Join("\n", k.stages.Select((s, i) => $"{i + 1}. {char.ToUpperInvariant(s.name[0])}{s.name.Substring(1)}: {Items.List(s.needs)}"));
                if (k.tints != null) about += $"\n\nComes in {string.Join(", ", k.tints.Select(t => t.name))}.";
                about += stores.Has(first) ? "\n\nYou have: " + string.Join(", ", first.Select(n => $"{stores.Count(n.item)} {Items.Called(n.item)}")) + "." : $"\n\n{stores.Lacks(first)}.";
                page.rows.Add(new CraftRow { label = k.name, note = Items.List(first), dim = !stores.Has(first), about = about, chosen = () => ToggleBuilding(k) });
            }
            page.rows.Add(new CraftRow { heading = true, label = "CHANGED YOUR MIND?" });
            page.rows.Add(new CraftRow { label = "Take back the last piece", note = "", about = "Takes down whatever you put up last, and then the one before it. Everything goes back into your bag.", chosen = () => { string why = builder.Undo(); ui.Gain(why ?? "Taken back", why == null); ShowTab(tab); } });
            Hands?.Invoke(page);
        }

        // ------------------------------------------------------------ furniture

        void Chest(Placed chest)
        {
            var page = new CraftPage { title = "CHEST", tabs = new[] { "Take out", "Put in" }, tab = chestTab, turn = t => { chestTab = t; Chest(chest); }, foot = "All of a kind moves at once." };
            var (from, to) = chestTab == 0 ? (chest.holds, Bag.bag) : (Bag.bag, chest.holds);
            page.empty = chestTab == 0 ? "The chest is empty." : "Your bag is empty.";
            foreach (var s in from.OrderBy(s => Order(s.id)).ToList())
                page.rows.Add(new CraftRow
                {
                    item = s.id, label = Items.Name(s.id), note = "\u00d7 " + s.count, about = Items.Get(s.id).about,
                    chosen = () => { int n = s.count; if (Belongings.Take(from, s.id, n)) Belongings.Add(to, s.id, n); Changed?.Invoke(); Chest(chest); }
                });
            ui.Sheet.Show(page);
        }

        void Mannequin(SiteView site, Placed figure)
        {
            var page = new CraftPage { title = "MANNEQUIN", foot = "It keeps a set of armour ready for you." };
            void Done() { town.Redraw(site); Worn(); Mannequin(site, figure); }
            page.rows.Add(new CraftRow { item = "mannequin", label = "Change clothes with it", about = "It puts on everything you wear, and you put on everything it wears.", chosen = () => { Bag.Swap(figure.worn); Done(); } });
            page.rows.Add(new CraftRow { heading = true, label = "IT WEARS" });
            for (int i = 0; i < Items.Slots; i++)
            {
                int slot = i;
                string on = i < figure.worn.Count && !string.IsNullOrEmpty(figure.worn[i]) ? figure.worn[i] : null;
                page.rows.Add(new CraftRow
                {
                    item = on, label = on != null ? Items.Name(on) : $"No {Items.SlotNames[i]}", dim = on == null, note = on != null ? "into the bag" : "", about = on != null ? Items.Get(on).about : "",
                    chosen = () => { if (on == null) return; figure.worn[slot] = ""; Bag.Add(on, 1); Done(); }
                });
            }
            bool any = false;
            foreach (var s in Bag.bag.ToList())
            {
                var (slot, matter) = Items.ArmourOf(s.id);
                if (matter == null) continue;
                if (!any) page.rows.Add(new CraftRow { heading = true, label = "DRESS IT FROM YOUR BAG" });
                any = true;
                page.rows.Add(new CraftRow
                {
                    item = s.id, label = Items.Name(s.id), note = "\u00d7 " + s.count, about = Items.Get(s.id).about,
                    chosen = () =>
                    {
                        if (!Bag.Take(s.id, 1)) return;
                        while (figure.worn.Count < Items.Slots) figure.worn.Add("");
                        if (figure.worn[slot].Length > 0) Bag.Add(figure.worn[slot], 1);
                        figure.worn[slot] = s.id;
                        Done();
                    }
                });
            }
            ui.Sheet.Show(page);
        }

        static readonly string[] PadGroups = { "THE STATION AND YOUR OWN", "CITIES", "WONDERS OF THE WORLD", "OUT IN THE WILD" };

        /// <summary>Where a teleporter leads, for another world. Null on Earth.</summary>
        public Action<SiteView, Placed> Gates;
        /// <summary>Lets the player call one of their teleporters something else.</summary>
        public void Rename(SiteView site, Placed pad) => Name(site, pad);

        void Pads(Placed here)
        {
            if (Gates != null) { Gates(near.site, here); return; }
            bool open = save.station.WorldOpen;
            var page = new CraftPage { title = "TELEPORTER", foot = open ? "Every teleporter reaches every other one. The cities and the wonders have their own." : "Your own teleporters and the station's reach each other.", empty = "There is no other teleporter yet. Build one and it links up by itself." };
            var self = planet.DirectionAt(player.at);
            int Group(Site s) => s.owner.Length == 0 || s.id == Station ? 0 : 1 + (int)Sights.Get(s.id).kind;
            int group = -1;
            foreach (var v in town.Sites.Where(v => v.site.owner.Length == 0 || v.site.owner == Station).OrderBy(v => Group(v.site)))
                foreach (var p in v.site.pieces)
                {
                    if (p.kind != "teleporter" || p == here || !open && Group(v.site) > 0 || v.site.id == "farm" && !save.station.called || v.site.id == Churchyard.Id && !save.station.KnowsChurchyard) continue;
                    if (group != Group(v.site)) page.rows.Add(new CraftRow { heading = true, label = PadGroups[group = Group(v.site)] });
                    var sight = group > 0 ? Sights.Get(v.site.id) : null;
                    var place = p;
                    var site = v;
                    var (latitude, longitude) = v.PlaceOf(p);
                    double metres = Planet.Between(self, Terra.Direction(latitude, longitude));
                    page.rows.Add(new CraftRow
                    {
                        item = "teleporter", label = p.text.Length > 0 ? p.text : "Teleporter", note = metres < 1000 ? $"{metres:0} m" : $"{metres / 1000:0.0} km",
                        about = sight != null ? $"{sight.country}\n\n{sight.note}\n\n{(save.station.seen.Contains(FrontierDirector.Been + sight.id) ? "You have been there." : "You have not been there yet.")}" : $"{WorldPlaces.Continent(latitude, longitude)}\n{WorldPlaces.Degrees(latitude, longitude)}",
                        chosen = () => { ui.CloseSheet(); Sounded?.Invoke(beep, 0.5f); Travel?.Invoke(latitude, longitude, site.site.height + place.y); }
                    });
                }
            if (!open)
            {
                page.rows.Add(new CraftRow { heading = true, label = "THE REST OF THE WORLD" });
                page.rows.Add(new CraftRow
                {
                    item = "teleporter", label = "Cities and wonders", note = "locked", dim = true, about = "None of them answers yet. Finish what has begun in Antarctica first.",
                    chosen = () => ui.Gain("Locked until the chapter in Antarctica is finished", false)
                });
            }
            // The name of this one can be changed here, except the station's.
            var own = near.site;
            if (own != null && own.site.owner.Length == 0) page.rows.Add(new CraftRow { label = "Rename this one", note = here.text, about = "What the others call this place.", chosen = () => Name(own, here) });
            ui.Sheet.Show(page);
        }
    }
}
