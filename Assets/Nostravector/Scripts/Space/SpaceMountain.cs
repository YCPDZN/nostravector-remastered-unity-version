using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter III, after the nightmare: Khazglar on Mars. The way to his hut on Olympus Mons, which is empty, the door behind it, and the
    /// eight floors inside the mountain. He waits on the last of them; that is in SpaceKhazglar.cs. A floor is another kind of hall: the
    /// scene stays the one of space, and Mars is there again as soon as they step out.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>Tools > Nostravector > Olympus Mons: where it begins. "hut", "throne" or the number of a floor, and for what comes after it "charon" or "citadel". Nothing of it is saved.</summary>
        public const string MountainAt = "Nostravector.MountainAt";
        static readonly Color Gold = new Color(1f, 0.78f, 0.34f);

        /// <summary>They have had the nightmare, and he is the one who may know what it means.</summary>
        bool Seeks => save.station.nightmare && !save.station.khazglar;
        Heavens.Body Mars => heavens.system.id == "sol" ? heavens.bodies.Find(b => b.world.id == "mars") : null;

        /// <summary>What to do about him next, or null.</summary>
        string Errand
        {
            get
            {
                if (cave != null && cave.nest) return Xonexi_;
                if (cave != null && cave.pinnacle) return Ulmira_goal;
                if (cave != null && cave.camp) return Raiding;
                if (cave != null && cave.house) return Sitting;
                if (cave != null && cave.hold) return Holding;
                if (cave != null && cave.aboard) return Storming;
                if (cave != null && cave.deep) return pont == null ? "Climb back up to the station" : Fights ? "Beat James Brown" : "James Brown is waiting";
                if (cave != null)
                {
                    if (cave.throne) return khaz == null ? "Go back down to Mars" : Fights ? "Beat Khazglar" : "Go in to Khazglar, with Orion and Nico beside you";
                    return beasts?.Warden != null && save.station.climbed < cave.floor ? $"Find the stairs up, and beat the {cave.look.warden}" : "Climb on";
                }
                if (!Seeks) return Afar;
                if (Mars == null) return "Go back to Sol: Khazglar lives on Olympus Mons, Mars";
                return HutNear < 70f ? save.station.mountain ? "Enter the mountain through the door behind the hut" : "Khazglar is not at home. Look behind his hut" : "Find Khazglar on Olympus Mons, Mars";
            }
        }

        /// <summary>The nightmare is over, and somebody has to know what it meant.</summary>
        IEnumerator Tells()
        {
            yield return new WaitForSeconds(4f);
            if (doing is Doing.Flies or Doing.Walks or Doing.Ashore && cave == null) ui.Notice("CHAPTER III", "FIND KHAZGLAR ON MARS", 6f, "A hermit on Olympus Mons. If anybody knows whose voice that was, he does");
        }

#if UNITY_EDITOR
        /// <summary>For the menu of the Editor: straight to a floor, with everybody who belongs there.</summary>
        void Rehearses(string at)
        {
            save.station.joined = true; save.station.fled = true;
            if (!save.station.company.Contains("nico")) save.station.company.Add("nico");
            save.station.khazglar = false;
            save.station.company.Remove("khazglar");
            space.system = "sol";
            if (at.StartsWith("city"))
            {
                var m = Array.Find(Metropolis.All, q => q.id == at.Substring(4));
                var stands = m.own ? m.At(m.Pad) : m.id == "karribassa" ? Karribassa.At(Karribassa.Pad) : Erisconos.At(Erisconos.Pad);
                foreach (var q in Metropolis.All) if (Galaxy.Get(q.system)?.worlds.FirstOrDefault(w => w.id == q.world) is StarWorld w_) { var way_ = q.At(q.gate.y, q.gate.x); var (la, lo) = Terra.Place((double3)(float3)way_); space.gates.Add(new Gate { system = q.system, world = q.world, name = q.name, latitude = la, longitude = lo, height = new WorldRelief(w_, Across(w_)).Height(way_) + 0.07f }); }
                space.system = m.system; space.docked = false;
                space.ground = new Grounded { world = m.world, x = stands.x, y = stands.y, z = stands.z, yaw = 180f };
                Arrive(false);
                return;
            }
            if (at.StartsWith("earth")) { save.station.khazglar = save.station.imperarch = save.station.charon = save.station.charonMet = true; Rehearses_home(at.Substring(5)); return; }
            if (at.StartsWith("war")) { Rehearses_war(at.Substring(3)); return; }
            if (at == "mascar") { Rehearses_revenge(); return; }
            if (at.StartsWith("empires")) { Rehearses_empires(at.Substring(7)); return; }
            if (at.StartsWith("horizon")) { Rehearses_horizon(at.Substring(7)); return; }
            if (at.StartsWith("plan")) { Rehearses_plan(at.Substring(4)); return; }
            if (at.StartsWith("loss")) { Rehearses_loss(at.Substring(4)); return; }
            if (at is "charon" or "citadel" or "james" or "return" or "hak" || at.StartsWith("cygnus") || at.StartsWith("siege"))
            {
                save.station.khazglar = save.station.imperarch = true;
                save.station.climbed = Olympus.Floors;
                save.station.company.Add("khazglar");
                if (at is "james" or "return" or "hak" || at.StartsWith("cygnus")) save.station.charon = save.station.charonMet = save.station.jamesRisen = true;
                if (at.StartsWith("siege"))
                {
                    var story = save.station;
                    story.charon = story.charonMet = story.jamesRisen = story.jamesBeaten = story.jamesSpared = story.charonBack = story.hakCalled = story.hakMet = story.erisFallen = story.erisTold = story.cygnusFake = story.cygnusTaken = true;
                    story.cygnusDecks = Cygnus.Decks;
                    if (!save.party.Exists(c => c.id == "orion-thomas")) save.party.Add(new Comrade { id = "orion-thomas" });
                    if (save.belongings.InHand == null) { save.belongings.Add("weapon.sword.obsidian", 1); save.belongings.HoldNext(1); }
                    string part = at.Substring(5);
                    story.hakBack = story.karrVision = part != "";
                    story.hakPrayed = part is not ("" or "rage");
                    story.orionStepped = story.siegeOn = story.siegeWave = story.thomasAsked = part is "base" or "generals";
                    space.system = "janira"; space.docked = false;
                    var stand = Karribassa.At(Karribassa.Pad);
                    space.ground = new Grounded { world = Karribassa.World, x = stand.x, y = stand.y, z = stand.z, yaw = 180f };
                    Arrive(false);
                    if (part == "rage") StartCoroutine(Awakes());
                    else if (part == "land") StartCoroutine(Before_siege(3f));
                    else if (part is "base" or "generals")
                    {
                        StopAllCoroutines();
                        vigour = MostVigour;
                        ui.Flying(false);
                        Delves(Siege.Floor, false);
                        if (part == "generals") { foreach (var one in beasts.all.ToArray()) beasts.Vanish(one); feet = new Vector3(0f, 0f, 41f); }
                        doing = Doing.Walks;
                        black = 0f;
                    }
                    return;
                }
                if (at == "james")
                {
                    if (save.belongings.InHand == null) { save.belongings.Add("weapon.sword.obsidian", 1); save.belongings.HoldNext(1); }
                    ComesDown();
                    return;
                }
                if (at.StartsWith("cygnus"))
                {
                    var story = save.station;
                    story.jamesBeaten = story.jamesSpared = story.charonBack = story.hakCalled = story.hakMet = story.erisFallen = story.erisTold = true;
                    if (save.belongings.InHand == null) { save.belongings.Add("weapon.sword.obsidian", 1); save.belongings.HoldNext(1); }
                    string where_ = at.Substring(6);
                    int floor_ = where_ == "" ? 0 : where_ is "bridge" or "tigris" ? Cygnus.Bridge : where_ == "helm" ? -1 : Crypt.Floor + int.Parse(where_);
                    story.cygnusDecks = floor_ > 0 ? floor_ - Cygnus.First : 0;
                    story.cygnusFake = where_ is "tigris" or "helm"; story.cygnusTaken = where_ == "helm";
                    space.docked = false; space.ground = new Grounded();
                    if (floor_ < 0) { hangar.Grants(Decks.Cygnus); hangar.Fly(hangar.Count - 1); }
                    Arrive(false);
                    if (floor_ >= 0 && InSol(Cygnus.World) is Heavens.Body near_) { here = CygnusPlace(near_) - (double3)(float3)(CygnusTurn(near_) * new Vector3(-420f, -60f, 260f)); heading = Quaternion.LookRotation((Vector3)(float3)math.normalize(CygnusPlace(near_) - here)); Settle(); }
                    if (floor_ > 0) StartCoroutine(Storms(floor_));
                    return;
                }
                if (at is "return" or "hak") save.station.jamesBeaten = save.station.jamesSpared = save.station.erisFallen = save.station.erisTold = true;
                if (at == "hak") { save.station.charonBack = save.station.hakCalled = true; space.system = "janira"; }
                bool moon = at is "charon" or "return";
                var to = moon ? Erisconos.Landing : at == "hak" ? Karribassa.At(Karribassa.Pad) : Erisconos.At(Erisconos.Pad);
                space.ground = new Grounded { world = moon ? "charon" : at == "hak" ? Karribassa.World : "eris", x = to.x, y = to.y, z = to.z, yaw = 180f };
                space.docked = false;
                Arrive(false);
                return;
            }
            bool hut = !int.TryParse(at, out int floor);
            if (at == "throne") { hut = false; floor = Olympus.Floors; }
            save.station.climbed = hut ? 0 : floor - 1;
            var pad = Olympus.At(Olympus.Pad);
            space.ground = new Grounded { world = "mars", x = pad.x, y = pad.y, z = pad.z, yaw = 180f };
            space.docked = false;
            if (save.belongings.InHand == null) { save.belongings.Add("weapon.sword.obsidian", 1); save.belongings.HoldNext(1); }
            Arrive(false);
            if (hut) return;
            StopAllCoroutines();
            vigour = MostVigour;
            ui.Flying(false);
            Delves(floor, false);
            doing = Doing.Walks;
            ui.Notice(floor == Olympus.Floors ? "THE LAST FLOOR" : $"FLOOR {floor} OF {Olympus.Floors}", cave.look.name.ToUpperInvariant(), 5f, "");
        }
#endif

        // ------------------------------------------------------------ his hut

        Transform hermit;
        Streak beacon;
        /// <summary>Where they step out onto Mars, if that is not beside the ship.</summary>
        Vector3? doorstep;

        double3 HutAt(Heavens.Body b) => b.at + (double3)(float3)Olympus.Shelf * (double)(b.radius + Olympus.Level);
        /// <summary>Metres from the player to the middle of the shelf, on foot.</summary>
        float HutNear => hermit != null && walker != null ? (hermit.position - feet).magnitude : 99999f;

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Hermits()
        {
            var b = inside == null ? Mars : null;
            float far = b == null ? 1e9f : (float)math.length(HutAt(b) - here);
            if (hermit != null && far > 2400f) { Destroy(hermit.gameObject); hermit = null; beacon = null; }
            if (far > 1900f) return;
            if (hermit == null)
            {
                hermit = Hermitage.Build(transform, b.radius);
                hermit.localRotation = Facing(Olympus.Shelf, 0f);
                beacon = Streak.Begin(hermit, Gold, Streak.Kind.Stripe, "Beacon");
            }
            hermit.localPosition = (Vector3)(float3)(HutAt(b) - here);
            if (Seeks) beacon.Between(hermit.TransformPoint(new Vector3(0f, 0f, Olympus.Hut)), hermit.TransformPoint(new Vector3(0f, 420f, Olympus.Hut)), Mathf.Max(1.6f, far * 0.012f), 0.55f + 0.12f * Mathf.Sin(Time.time * 1.6f));
            else beacon.Hide();
        }

        /// <summary>Round the hut and whatever else he has standing about.</summary>
        Vector3 AroundHermit(Vector3 p, float wide)
        {
            if (hermit == null) return p;
            var local = hermit.InverseTransformPoint(p);
            if (local.x * local.x + local.z * local.z > 62f * 62f || local.y > 9f || local.y < -12f) return p;
            bool moved = false;
            foreach (var (at, reach) in Hermitage.Solids)
            {
                float dx = local.x - at.x, dz = local.z - at.y, close = reach + wide * 0.5f, d2 = dx * dx + dz * dz;
                if (d2 >= close * close) continue;
                float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                local.x = at.x + dx / d * close; local.z = at.y + dz / d * close;
                moved = true;
            }
            if (!moved) return p;
            var q = hermit.TransformPoint(local);
            p.x = q.x; p.z = q.z;
            return p;
        }

        /// <summary>On the glass, for somebody on the ground of Mars.</summary>
        void HermitMark(Vector3 from)
        {
            CourtMark(from);
            if (on == null || on != Mars || !Seeks && !save.station.khazglar) return;
            var at = transform.rotation * (Vector3)(float3)(HutAt(on) - here);
            float far = (at - from).magnitude;
            if (far > 70f && (Seeks || far < 900f)) ui.Mark(view, at + transform.rotation * Olympus.Shelf * 9f, "OLYMPUS MONS", (Seeks ? "Khazglar" : "The hermitage") + (far < 1000f ? $"  \u00b7  {far:N0} m" : $"  \u00b7  {far / 1000f:0.0} km"), Gold);
            else if (far <= 70f && hermit != null) { var door = hermit.TransformPoint(new Vector3(0f, 3.2f, Olympus.Door + 1f)); float to = (door - from).magnitude; if (to > 7f) ui.Mark(view, door, "THE DOOR", $"{to:N0} m", Gold); }
        }

        /// <summary>In flight: the mountain once it is on this side of the world, and the world until then.</summary>
        void HermitMark(Action<double3, float, string, Color> mark)
        {
            CourtMark(mark);
            if (ToCygnus && InSol(Cygnus.World) is Heavens.Body under) mark(CygnusPlace(under), 80f, Cygnus.Name, Gold);
            if (Claimed && Mars is Heavens.Body his) mark(his.at, his.radius, "Mars", Gold);
            if (!Seeks || !(Mars is Heavens.Body m)) return;
            Leads(mark, m, Olympus.Shelf, HutAt(m), "Olympus Mons  \u00b7  Khazglar", Gold);
        }

        /// <summary>Low over the mountain, she can come down on the shelf by herself.</summary>
        bool OverHermit(Heavens.Body near) => near != null && near == Mars && (Seeks || save.station.khazglar) && math.length(HutAt(near) - here) < 850.0;

        /// <summary>At the door, on foot.</summary>
        bool AtDoor => hermit != null && Mathf.Abs(height) < 1f && (hermit.TransformPoint(new Vector3(0f, 0f, Olympus.Door + 2.2f)) - feet).magnitude < 3.4f;

        void Hermit_(ref string offer, ref Action does, float toShip)
        {
            if (on == null || on != Mars) return;
            if (AtDoor)
            {
                offer = "Enter Olympus Mons";
                does = () => { if (save.station.climbed == 0) StartCoroutine(Mounts(1, false)); else DoorSheet(); };
            }
            else if (Seeks && toShip < 13f && math.length(HutAt(on) - shipAt) > 260.0)
            {
                offer = "Board your ship";
                does = Helm;
            }
            if (!save.station.mountain && HutNear < 40f && !ui.Films)
            {
                save.station.mountain = true;
                ui.Notice("OLYMPUS MONS", "THE HERMIT IS NOT AT HOME", 6f, "His fire is still warm, and there is light behind the hut");
                Snapshot();
            }
        }

        /// <summary>Somewhere else on Mars: straight to him, or up.</summary>
        void Helm()
        {
            var p = new SheetPage { title = Ship.name.ToUpperInvariant(), sub = "Where to?", foot = "Esc to stay here" };
            p.rows.Add(new SheetRow { label = "Fly to Olympus Mons", side = "Khazglar", title = "OLYMPUS MONS", about = "The tallest mountain in Sol. Khazglar\u2019s hermitage lies on a shelf below the crater, and there is room for a ship.", chosen = () => { ui.CloseSheet(); StartCoroutine(Hop(Olympus.At(Olympus.Pad), "OLYMPUS MONS", "The shelf below the crater")); } });
            p.rows.Add(new SheetRow { label = "Take off", title = "INTO SPACE", about = "Up, and away from Mars.", chosen = () => { ui.CloseSheet(); StartCoroutine(Rise()); } });
            ui.Open(p);
        }

        IEnumerator Hop(Vector3 pad, string big, string below)
        {
            var b = on;
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(motor, 0.5f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.6f)) { ui.Black = black; yield return null; }
            Unmeet();
            Destroy(walker.gameObject);
            walker = null; pack = null;
            transform.rotation = Quaternion.identity;
            space.ground = new Grounded { world = b.world.id, x = pad.x, y = pad.y, z = pad.z, yaw = 180f };
            yield return WakeAshore(b);
            ui.Notice("YOU ARE STANDING ON", big, 5f, below);
            Snapshot();
        }

        // ------------------------------------------------------------ the floors

        Cavern cave;
        CavernView cavern;
        MarsBeasts beasts;
        Impacts impacts;
        AudioSource rumble;
        /// <summary>What the player can still take, and seconds since something struck them.</summary>
        float vigour, unhurt, calm, prowls, drunk = -99f, clawed;
        MarsBeasts.One facingOff;
        float MostVigour => Levels.Health(save.growth.Level);
        bool scripted;

        /// <summary>Something is after them in the mountain, and the jump key dodges, as in every other fight.</summary>
        bool Battles => cave != null && !scripted && (Fights || beasts != null && beasts.Nearest(feet, 9f) != null);

        void DoorSheet()
        {
            int most = Mathf.Min(save.station.climbed + 1, Olympus.Floors);
            var p = new SheetPage { title = "OLYMPUS MONS", sub = "Which floor?", foot = "Esc to stay outside" };
            for (int f = most; f >= 1; f--)
            {
                int to = f;
                p.rows.Add(new SheetRow
                {
                    label = f == most && f > 1 ? $"Climb on to floor {f}" : f == 1 ? "Start on the first floor" : $"Floor {f}", side = Olympus.Of(f).name, title = Olympus.Of(f).name.ToUpperInvariant(),
                    about = f == Olympus.Floors ? save.station.khazglar ? "The throne is empty. The hermit has come down from his mountain." : "Khazglar is waiting. He will only face all three of you." : save.station.climbed >= f ? "You have beaten its warden. Whatever else lives there has come back." : $"Creatures around level {Olympus.LevelOf(f)}, and a warden before the stairs.",
                    chosen = () => { ui.CloseSheet(); StartCoroutine(Mounts(to, false)); }
                });
            }
            ui.Open(p);
        }

        /// <param name="above">They come down by the stairs, and stand at the upper end of that floor.</param>
        IEnumerator Mounts(int floor, bool above)
        {
            bool fresh = cave == null;
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(thud, 0.4f, 0.6f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            if (!fresh) Crumble(); else { Unmeet(); Destroy(walker.gameObject); walker = null; pack = null; vigour = MostVigour; }
            yield return null;
            Delves(floor, above);
            Snapshot();
            ui.Notice(floor == Olympus.Floors ? "THE LAST FLOOR" : $"FLOOR {floor} OF {Olympus.Floors}", cave.look.name.ToUpperInvariant(), 5f, floor == 1 && save.station.climbed == 0 ? "Something lives in here" : "");
            yield return null;
            doing = Doing.Walks;
        }

        /// <summary>Puts a floor up and them into it. The picture is black meanwhile.</summary>
        void Delves(int floor, bool above)
        {
            on = null;
            if (ship != null) ship.gameObject.SetActive(false);
            transform.rotation = Quaternion.identity;
            // Far from any world, so that nothing of them is left around
            here = heavens.stationAt;
            heavens.Strips();
            engine.volume = 0f;
            inside = new GameObject(Bastion.Of(floor) is Bastion post_ ? post_.name : floor == Commons.Floor ? Commons.Name : floor == Gaol.Floor ? Gaol.Name : CaraxTower.Of(floor) >= 0 ? CaraxTower.Name : floor == Pinnacle.Floor ? Pinnacle.Name : floor > Crypt.Floor ? Cygnus.Name : "Olympus Mons").transform;
            inside.SetParent(transform, false);
            cave = new Cavern(floor);
            cavern = new CavernView(cave, inside);
            if (impacts == null) impacts = Impacts.Begin();
            beasts = new MarsBeasts(cave, inside, impacts, (clip, loud, pitch) => Sound(clip, loud, pitch)) { Bites = Bitten, Fallen = Felled, Prey = Preyed, Enlists = Enlists, Speaks = (one, text) => { party?.Hush(); ui.Speak(one.name.ToUpperInvariant(), text); } };
            bool stands = !cave.throne && Cleared < floor;
            // Once the Cygnus is theirs nobody is left on her decks who would fight them
            if (!cave.throne && !cave.dock && !(cave.aboard && save.station.cygnusTaken)) beasts.Fill(stands);
            cavern.Opens(!stands);
            if (cave.cache.HasValue && !space.dug.Contains(CacheKey)) Pack(cave.cache.Value);
            if (rumble == null) { rumble = gameObject.AddComponent<AudioSource>(); rumble.loop = true; }
            rumble.clip = cave.aboard || cave.dock ? Sounds.Engine() : Sounds.Gale();
            rumble.pitch = 0.42f;
            rumble.volume = (cave.house ? 0.02f : cave.hold || cave.nest ? 0.05f : 0.10f) * GameSettings.Master * GameSettings.Effects;
            rumble.Play();

            walker = PrologueActor.Cast("Wanderer", save.look, catalog, inside);
            Armoury.Dress(walker, save.look, catalog, save.belongings);
            pack = Jetpack.Wear(walker, save.look);
            walker.pace = 0f;
            Lands();
            feet = cave.Inside((above ? cave.up + cave.upWay * 2.4f : cave.down + cave.downWay * 2.4f), 0.4f);
            var way = above ? cave.upWay : cave.downWay;
            facing = orbit = Direction(new Vector2(way.x, way.z));
            tilt = 8f;
            placed = false;
            height = 0f;
            prowls = 50f; calm = unhurt = 9f; clawed = 0f; scripted = false;
            facingOff = null;
            Meet();
            Allies();
            if (cave.nest) Nests(); else if (cave.pinnacle) Mounts_needle(); else if (cave.camp) Encamps(); else if (cave.house) Sits_(); else if (cave.hold) Keeps(); else if (cave.deep) Forge(); else if (cave.aboard) Mans(); else if (cave.throne) Throne();
            cavern.Tick(feet, key, 0.01f);
        }

        string CacheKey => cave.nest ? $"xonexi/{Outpost.Depth(cave.floor)}" : cave.aboard ? $"cygnus/{Cygnus.Deck(cave.floor)}" : $"olympus/{cave.floor}";
        /// <summary>The highest floor that they have cleared, of the mountain or of the Cygnus.</summary>
        int Cleared
        {
            get => cave.nest ? Outpost.Dock + save.station.xoFloors : cave.aboard ? Crypt.Floor + save.station.cygnusDecks : save.station.climbed;
            set { if (cave.nest) save.station.xoFloors = Mathf.Clamp(value - Outpost.Dock, save.station.xoFloors, Outpost.Floors); else if (cave.aboard) save.station.cygnusDecks = Mathf.Min(value - Crypt.Floor, Cygnus.Decks); else save.station.climbed = value; }
        }
        Transform bundle;

        /// <summary>Somebody has been here before, and did not take everything along.</summary>
        void Pack(Vector3 at)
        {
            bundle = new GameObject("Pack").transform;
            bundle.SetParent(inside, false);
            bundle.localPosition = at;
            var pen = new Pen().Seed(cave.floor);
            if (cave.aboard)
            {
                pen.Paint(Items.Hex(0x4A2A2E)).Box(0f, 0.34f, 0f, 1.1f, 0.62f, 0.7f, 0.96f).Paint(Items.Hex(0x1A1C22)).Box(-0.36f, 0.34f, 0f, 0.09f, 0.66f, 0.74f).Box(0.36f, 0.34f, 0f, 0.09f, 0.66f, 0.74f).Shine(Gold).Box(0f, 0.5f, -0.36f, 0.24f, 0.10f, 0.03f);
                Shown.Under(bundle, pen, "Pack", false);
                return;
            }
            pen.Paint(Items.Hex(0x6A5238)).Boulder(new Vector3(0f, 0.30f, 0f), new Vector3(0.75f, 0.72f, 0.55f), 0.08f).Paint(Items.Hex(0x3A2A1C)).Box(0f, 0.46f, 0.26f, 0.5f, 0.26f, 0.12f).Box(-0.2f, 0.34f, 0.02f, 0.06f, 0.70f, 0.60f).Box(0.2f, 0.34f, 0.02f, 0.06f, 0.70f, 0.60f);
            pen.Paint(Items.Hex(0xA08868)).Tube(new Vector3(-0.42f, 0.68f, 0f), new Vector3(0.42f, 0.68f, 0f), 0.13f, 0.13f, 10);
            pen.Shine(cave.look.vein).Crystal(new Vector3(0.62f, 0f, 0.2f), new Vector3(0.3f, 1f, 0.1f), 0.07f, 0.5f);
            Shown.Under(bundle, pen, "Pack", false);
        }

        void Opens_()
        {
            space.dug.Add(CacheKey);
            if (space.dug.Count > 300) space.dug.RemoveAt(0);
            var held = new[] { ("iron", 6), ("crystal", 4), ("obsidian", 3), ("ruby", 1), ("crystal", 8), ("obsidian", 6), ("diamond", 1) }[(cave.floor - 1) % 7];
            save.belongings.Add(held.Item1, held.Item2);
            ui.Gain($"+{held.Item2}  {Items.Called(held.Item1)}");
            Sound(ping, 0.4f, 1.2f);
            if (bundle != null) Destroy(bundle.gameObject);
            bundle = null;
            Teach(20f);
        }

        /// <summary>That floor is gone, and everybody on it.</summary>
        void Crumble()
        {
            if (cave != null && cave.camp) Decamps();
            if (cave != null && cave.hold) Leaves_hold();
            if (cave != null && cave.nest) Leaves_far();
            if (cave != null && cave.pinnacle) Leaves_needle();
            if (cave != null && cave.aboard) Quietens();
            Unthrone();
            folk.EndDuel();
            Unmeet();
            allies.Clear();
            guests.Clear();
            if (walker != null) Destroy(walker.gameObject);
            walker = null; pack = null;
            beasts?.Remove(); beasts = null;
            cavern?.Remove(); cavern = null;
            cave = null;
            bundle = null;
            if (inside != null) Destroy(inside.gameObject);
            inside = null;
            rumble?.Stop();
        }

        /// <summary>Out of the door again, or down from the summit.</summary>
        IEnumerator Leave(string small, string big)
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            Crumble();
            if (impacts != null) Destroy(impacts.gameObject);
            impacts = null;
            key.intensity = Sunlight;
            key.color = heavens.light;
            heavens.Lit();
            ship.gameObject.SetActive(true);
            var b = Mars;
            if (!space.ground.Any) { var pad = Olympus.At(Olympus.Pad); space.ground = new Grounded { world = b.world.id, x = pad.x, y = pad.y, z = pad.z, yaw = 180f }; }
            doorstep = Olympus.At(Olympus.Door + 3.4f);
            yield return WakeAshore(b);
            Snapshot();
            if (big != null) ui.Notice(small, big, 5f, "");
        }

        // ------------------------------------------------------------ and somebody else comes down on Mars

        /// <summary>They have the hermit with them, and nobody has told Mars yet whose it is.</summary>
        bool Claimed => real && save.station.khazglar && !save.station.imperarch && Application.CanStreamedLevelBeLoaded(NightmareDirector.Here) && NightmareFile.Named(NightmareDirector.Sol) != null;
        /// <summary>They have just seen it.</summary>
        static bool witnessed;

        /// <summary>The first time that they stand on Mars with Khazglar the ground shakes, and it is told what comes down on the plain below. Afterwards they are where they were.</summary>
        void Omens(Heavens.Body b)
        {
            if (b != Mars) return;
            if (Claimed) StartCoroutine(Shakes());
            else if (witnessed && save.station.imperarch) StartCoroutine(Wonders());
        }

        IEnumerator Shakes()
        {
            // They have to see where they are first
            for (float t = 0f; t < 2.2f; t += Time.deltaTime) yield return null;
            while (doing == Doing.Ashore && (pause.Open || Pocketed || ui.SheetOpen || ui.MapOpen || talkingTo != null || bout.On || dozes)) yield return null;
            if (doing != Doing.Ashore || on != Mars || leaving || !Claimed) yield break;
            Snapshot();
            leaving = true;
            party?.Hush(true);
            ui.Prompt(null);
            ui.Notice("THE GROUND SHAKES", "SOMETHING IS COMING DOWN", 3f, "On the plain below Olympus Mons");
            Sound(Sounds.Thunder(), 0.9f, 0.7f);
            jolted = Mathf.Max(jolted, 0.9f);
            AudioDirector.Instance?.FadeMusic(0f, 1.6f);
            for (float t = 0f; t < 2.2f; t += Time.deltaTime) { jolted = Mathf.Max(jolted, 0.35f); yield return null; }
            witnessed = true;
            NightmareDirector.Showing = NightmareDirector.Sol;
            yield return To(NightmareDirector.Here);
        }

        IEnumerator Wonders()
        {
            witnessed = false;
            for (float t = 0f; t < 2f; t += Time.deltaTime) yield return null;
            if (doing != Doing.Ashore || leaving) yield break;
            ui.Notice("THE CYGNUS TERRA IMPERIUS", "HAWTHORNE IS ON MARS", 6f, "Terra Imperia is coming for every xeno in Sol");
            StartCoroutine(Bids(13f));
            for (float t = 0f; t < 6.5f; t += Time.deltaTime) yield return null;
            if (doing == Doing.Ashore && !leaving && !bout.On && talkingTo == null && party?.Mate("khazglar") != null && !party.Speaking)
                party.Tells("khazglar", Olympus.Landed.text, Olympus.Recording(Olympus.Landed.voice));
        }

        // ------------------------------------------------------------ on foot in there

        void Delve(Keys keys, float dt)
        {
            if (scripted) keys = default;
            Works_(ref keys);
            Turns(keys, dt);
            Leaps(keys, Mathf.Max(0.8f, cave.Roof(feet.x, feet.z) - 2.7f), dt);
            var step = Moves(keys, null, 0f, dt);
            feet = cave.Inside(feet + new Vector3(step.x, 0f, step.y), 0.38f);
            Poses(height, dt);
            if (walker.Stepped && !airborne) Sound(thud, 0.05f, 1.6f);
            unhurt += dt;
            clawed -= dt;
            // Out of danger they get their breath back
            if (vigour > 0f && unhurt > (Fights ? 2.5f : 6f)) vigour = Mathf.MoveTowards(vigour, MostVigour, dt * MostVigour * (Fights ? 0.015f : 0.03f));
            Counts_();
            // Only the guard has business in the lobby
            cave.lobby = cave.ajar;
            beasts.Tick(dt);
            cave.lobby = false;
            Fight(dt);
            Around_(dt);
            People(dt);
            impacts.Tick(dt);
            Peeks(dt);
            Bars_(dt);
            // What those with them have to say about it, unless the hermit is talking
            if (!scripted && voice_?.isPlaying != true) party?.Battle(Fights || beasts.Nearest(feet, 16f) != null, vigour / MostVigour, dt, true, !cave.throne);
            if (scripted) { ui.Prompt(null); return; }
            if (cave.aboard && !cave.throne) Chased(dt);
            if (!cave.throne && Cleared < cave.floor && (prowls -= dt) <= 0f) { prowls = 55f; if (beasts.Left < 5) beasts.Prowl(feet, 1 + Mathf.Min(2, cave.floor / 3 + 1)); }

            if (airborne || Pocketed) { ui.Prompt(null); return; }
            string offer = null;
            Action does = null;
            float Off(Vector3 at) => new Vector2(at.x - feet.x, at.z - feet.z).magnitude;
            bool awake = beasts.Nearest(feet, 14f) != null || Fights;
            if (Tower) Tower_(ref offer, ref does, Off, awake);
            else if (cave.pinnacle) { if (homeward_ && Off(cave.down) < 3.2f) { offer = "Return to your ship"; does = () => StartCoroutine(Falls_needle()); } else if (!Fights && !duels_ && (brood == null || brood.Left == 0)) Offers(ref offer, ref does, true); }
            else if (cave.nest) Nest_(ref offer, ref does, Off, awake);
            else if (cave.camp)
            {
                if (Off(cave.down + cave.downWay) < 2.6f && !Fights && !awake) { offer = cave.bastion == Bastion.Janira && save.station.siegeWon ? "Back to Karribassa" : "Leave the base"; does = () => StartCoroutine(Retreats()); }
                else { Offers_post(ref offer, ref does); if (offer == null && !awake) Offers(ref offer, ref does, true); }
            }
            else if (cave.house) { Offers_house(ref offer, ref does); if (offer == null && !awake) Offers(ref offer, ref does, true); }
            else if (cave.hold) Offers_hold(ref offer, ref does);
            else if (cave.aboard) Aboards_(ref offer, ref does, Off, awake);
            else if (cave.deep) { if (Off(cave.up + cave.upWay) < 2.4f && !Fights) { offer = "Climb back up to the station"; does = () => StartCoroutine(Climbs()); } else if (!Fights) Offers(ref offer, ref does, true); }
            else if (Off(cave.up + cave.upWay) < 2.4f && !(cave.throne && khaz != null))
            {
                if (cave.throne) { offer = "Walk down the mountain"; does = () => StartCoroutine(Leave(null, null)); }
                else if (save.station.climbed >= cave.floor) { int to = cave.floor + 1; offer = $"Climb on  \u00b7  {Olympus.Of(to).name}"; does = () => StartCoroutine(Mounts(to, false)); }
                else { offer = "The stairs are barred"; does = () => ui.Notice("THE STAIRS ARE BARRED", cave.look.warden.ToUpperInvariant(), 3f, "It has to fall before anybody goes up"); }
            }
            else if (Off(cave.down + cave.downWay) < 2.4f && !Fights)
            {
                if (cave.floor == 1) { offer = "Back out to the hut"; does = () => StartCoroutine(Leave(null, null)); }
                else { int to = cave.floor - 1; offer = $"Down to {Olympus.Of(to).name.Replace("The ", "the ")}"; does = () => StartCoroutine(Mounts(to, true)); }
            }
            else if (cave.spring is Vector3 well && Off(well) < 2.9f)
            {
                if (Time.time - drunk < 15f) ui.Prompt(null);
                else if (vigour < MostVigour - 0.5f) { offer = "Drink from the spring"; does = Drinks; }
            }
            else if (bundle != null && Off(bundle.localPosition) < 2f) { offer = "Open the old pack"; does = Opens_; }
            else if (!awake) Offers(ref offer, ref does, true);
            ui.Prompt(offer);
            if (keys.use && does != null) { ui.Prompt(null); does(); }
        }

        void Drinks()
        {
            drunk = Time.time;
            vigour = MostVigour;
            Sound(ping, 0.45f, 0.7f);
            impacts.Parry(feet + new Vector3(0f, 1.1f, 0f));
            ui.Gain("The water is cold and clear. You feel whole again");
        }

        /// <summary>The camera, in front of the rock and not in it.</summary>
        void Peeks(float dt)
        {
            var (focus, wanted, blend, angle) = Shot(dt);
            float free = 1f;
            for (float t = 0.1f; t <= 1.001f; t += 0.075f)
            {
                var p = Vector3.Lerp(focus, wanted, t);
                bool rock = cave.dock ? Outpost.Full(p) : cave.hold ? Gaol.Full(p) : !cave.Free(new Vector3(p.x, 0f, p.z), cave.throne ? 0.1f : -0.15f) && !Low(p) || p.y > cave.Roof(p.x, p.z) - 0.5f;
                if (rock) { free = Mathf.Max(0.14f, t - 0.09f); break; }
            }
            wanted = Vector3.Lerp(focus, wanted, free);
            wanted.y = Mathf.Max(wanted.y, 0.3f);
            Films(focus, wanted, blend, angle, dt);
        }

        /// <summary>Over a pool or a basin the camera has a free view.</summary>
        bool Low(Vector3 p)
        {
            foreach (var t in cave.things) if (t.kind != Cavern.Pillar && p.y > 1.1f && (t.at.x - p.x) * (t.at.x - p.x) + (t.at.z - p.z) * (t.at.z - p.z) < (t.wide + 0.2f) * (t.wide + 0.2f)) return true;
            return false;
        }

        // ------------------------------------------------------------ blows, theirs and ours

        /// <summary>The player first, and then those with them.</summary>
        List<(Vector3 at, bool free)> Preyed()
        {
            prey.Clear();
            prey.Add((feet + new Vector3(0f, height, 0f), vigour > 0f && !scripted && !leaving));
            for (int i = 0; i < Friends; i++) prey.Add((Friend(i).At, Friend(i).Shown && Friend(i).down <= 0f));
            return prey;
        }
        readonly List<(Vector3 at, bool free)> prey = new List<(Vector3, bool)>();

        void Bitten(MarsBeasts.One by, float raw, Vector3 from, int whom)
        {
            facingOff = by;
            if (whom > 0) { Knocks(whom - 1, from, false); return; }
            Wounds(raw, from, "DODGED");
        }

        /// <summary>Something struck at the player.</summary>
        /// <returns>False when it did not get through.</returns>
        bool Wounds(float raw, Vector3 from, string missed)
        {
            if (vigour <= 0f || scripted || clawed > 0f) return false;
            if (walker.Untouchable) { folk.Word(missed, 0.7f, null); return false; }
            clawed = 0.35f;
            unhurt = 0f;
            bool held = walker.Guarded;
            float armour = Mathf.Clamp01(save.belongings.Guard / 100f), taken = Difficulties.DamageTaken(raw * (1f - 0.45f * armour)) * (held ? 0.35f : 1f);
            vigour -= taken;
            jolted = Mathf.Max(jolted, held ? 0.4f : 0.9f);
            var chest = walker.ground + new Vector3(0f, 1.15f, 0f);
            var away = chest - from; away.y = 0f;
            if (held) { Sound(Sounds.Clash(), 0.8f); walker.Jar(1f); impacts.Block(chest, away.normalized, 0.4f); }
            else { Sound(thud, 0.9f); walker.Flinch(0f, Mathf.Clamp01(raw / 40f)); folk.Pain(taken / MostVigour); impacts.Hit(chest, away.normalized, Impacts.Red, Mathf.Clamp01(raw / 40f)); }
            if (vigour > 0f) return true;
            vigour = 0f;
            StartCoroutine(Fallen_());
            return true;
        }

        /// <summary>The player has struck. Called when the blow would land.</summary>
        void Strikes()
        {
            if (cave.hold || (cave.nest || cave.pinnacle) && Shell_first()) { Strikes_brood(); return; }
            var (grip, matter) = Arms.Of(camping.InHand);
            if (walker.Shoots && aims.HasValue) facing = aims.Value;
            float hurt = walker.Drill != Drill.None ? Wounding(grip, matter, walker.Force) : Difficulties.DamageDealt((8f + Arms.Bite(grip, matter) * (walker.Technique != null ? walker.Force : 1f + 1.15f * walker.Charged)) * (walker.Technique == null && walker.Combo == 2 ? 1.35f : 1f) * Levels.Might(save.growth.Level - 1));
            var from = feet + new Vector3(0f, height, 0f);
            Vector3? at = StruckHim(from, facing, walker.Reaches, walker.Sweeps, hurt);
            at ??= beasts.Struck(from, facing, walker.Reaches, walker.Sweeps, hurt, true, walker.Drill == Drill.Leap ? 8 : 3);
            if (!(at is Vector3 where)) return;
            Sound(walker.Burning ? sear ??= Sounds.Sear() : smash, 0.6f, 1.15f);
            folk.Hurt(where, Mathf.RoundToInt(hurt), walker.Hardness > 0.4f ? Blow.Heavy : Blow.Plain);
            jolted = Mathf.Max(jolted, 0.35f);
            if (beasts.Nearest(feet, 4f) is MarsBeasts.One one) facingOff = one;
        }
        AudioClip sear;

        /// <summary>Which of the companions is striking just now. Nobody for the player and the residents.</summary>
        Companion striker;

        /// <summary>One of them has fallen apart.</summary>
        void Felled(MarsBeasts.One one)
        {
            var at = one.body.at + new Vector3(0f, one.sort.chest, 0f);
            haunt?.life.Burst(at, one.warden ? 0.8f : 0.35f, one.warden ? 14 : 6);
            if (one == consort) { Bends("malia"); return; }
            Teach(one.sort.worth * (one.warden ? 4f : 1f) * (1f + 0.12f * (Mathf.Min(cave.floor, Olympus.Floors) - 1)));
            if (facingOff == one) facingOff = null;
            if (voice_?.isPlaying != true) party?.Felled(striker);
            if (!one.warden) return;
            Cleared = Mathf.Max(Cleared, cave.floor);
            cavern.Opens(true);
            cavern.flash = cave.aboard ? 0f : 1f;
            Sound(warp, 0.4f, 0.6f);
            if (cave.nest) { ui.Notice("THE WAY ON IS OPEN", cave.look.warden.Replace("The ", "").ToUpperInvariant() + " HAS FALLEN", 5f, cave.floor == Outpost.Heart - 1 ? "Only the heart of the outpost is left" : ""); Snapshot(); return; }
            if (cave.aboard) { ui.Notice("THE LIFT IS OPEN", one.name.ToUpperInvariant() + " IS BEATEN", 5f, cave.floor == Cygnus.Bridge - 1 ? "It goes up to the bridge" : "Whoever kneels is waiting for you to decide"); Snapshot(); return; }
            ui.Notice("THE WAY UP IS OPEN", cave.look.warden.ToUpperInvariant() + " HAS FALLEN", 5f, cave.floor == Olympus.Floors - 1 ? "Only the hermit is left above you" : "");
            Snapshot();
        }

        /// <summary>The bars of a fight: the nearest that is after them, and their own.</summary>
        void Bars_(float dt)
        {
            if (Bars_Khazglar()) return;
            int many = beasts.all.Count(MarsBeasts.Awake);
            if (facingOff != null && !MarsBeasts.Awake(facingOff)) facingOff = null;
            var foe = facingOff ?? beasts.Nearest(feet, 26f);
            if (foe == null || scripted) { if ((calm += dt) > 1.6f && calm - dt <= 1.6f) folk.EndDuel(); if (calm < 1.6f) Held(null); return; }
            calm = 0f;
            Held(foe);
            folk.Rest(many - 1);
        }
        void Held(MarsBeasts.One foe)
        {
            if (foe == null) return;
            folk.Duel(foe.Name(cave), foe.health / foe.most, 1f, vigour / MostVigour, 1f, foe.body.at + new Vector3(0f, foe.sort.chest * foe.scale, 0f), false, foe.does is MarsBeasts.Does.Gathers, foe.does is MarsBeasts.Does.Recovers, view, foe.level > 0 ? foe.level : (cave.nest ? Outpost.LevelOf(cave.floor) : cave.camp ? Siege.Level : cave.aboard ? Cygnus.LevelOf(cave.floor) : Olympus.LevelOf(cave.floor)) + (foe.warden ? 2 : foe.elite ? 1 : 0), save.growth.Level);
            folk.Hold(Weapon_, Mathf.CeilToInt(vigour), Mathf.RoundToInt(MostVigour));
        }
        string Weapon_ => camping?.InHand is string id && id.Length > 0 ? Items.Name(id) : "Bare hands";

        /// <summary>They go down, and wake at the foot of the stairs. What they have beaten stays beaten.</summary>
        IEnumerator Fallen_()
        {
            scripted = true;
            party?.Hush(true);
            folk.EndDuel();
            walker.Calm();
            for (float t = 0f; t < 1.9f; t += Time.deltaTime)
            {
                walker.collapse = Mathf.Clamp01(t / 1.1f);
                black = Mathf.Clamp01((t - 0.9f) / 0.9f);
                ui.Black = black;
                yield return null;
                if (cave == null) yield break;
            }
            black = 1f;
            walker.collapse = 0f;
            if (pair?.Find(h => h.p.who == Priest)?.down == false) Preaches(Outpost.PriestMocks, true);
            bool orion = allies.Exists(a => a.who.file.id == "orion"), at = cave.throne && (khaz != null || pont != null || cave.camp && faced);
            Overcome();
            if (cave.hold) Drops_back();
            else if (at && cave.camp) Regroups();
            else if (at && cave.house) Sits_again();
            else if (at && pair != null) Regroups_pair();
            else if (at && pont != null) RetriesJames();
            else if (at) Retries();
            else
            {
                beasts.Calm();
                brood?.Forget(0);
                if (Tower) Again_tower();
                feet = cave.Inside(cave.down + cave.downWay * 2.4f, 0.4f);
                facing = orbit = Direction(new Vector2(cave.downWay.x, cave.downWay.z));
            }
            Lands();
            going = Vector2.zero;
            placed = false;
            vigour = MostVigour * (at || cave.hold ? 1f : 0.6f);
            foreach (var a in allies) { a.down = 0f; a.who.who.Put(cave.Inside(feet + new Vector3(a.who.side, 0f, -0.6f), 0.4f), facing); a.who.pack.Jumped(); }
            foreach (var g in guests) g.down = 0f;
            for (float t = 0f; t < 0.7f; t += Time.deltaTime) { black = 1f; ui.Black = 1f; yield return null; }
            scripted = false;
            ui.Notice(orion ? "ORION DRAGGED YOU" : cave.camp && With("hak") ? "HAK CARRIED YOU" : cave.camp && With("silas") ? "SILAS CARRIED YOU" : cave.nest && With("javek") ? "JAVEK DRAGGED YOU OUT" : "YOU CAME ROUND", cave.camp ? "BACK TO THE ROAD" : cave.nest ? "BACK TO THE DOOR" : cave.aboard ? "BACK TO THE LIFT" : cave.hold ? "BACK TO THE GATE" : cave.pinnacle ? "BACK TO THE DOOR" : cave.house ? "BACK TO THE DOORS" : at ? "BACK TO THE GATE" : "BACK TO THE STAIRS", 4f, at ? pont != null || cave.camp ? (pair != null && Tower ? Scorned_.waits : pont?.who.waits) ?? Reaper.waits : "Khazglar is waiting for you to get up" : "");
        }

        // ------------------------------------------------------------ those who came along

        /// <summary>A companion, or a resident who walks with the player.</summary>
        class Comrade_
        {
            public Companion who; public ResidentAgent guest;
            public string arm;
            public bool armed;
            public int cuts; public float next, down, lost; public Vector3 been;
            public PrologueActor Body => guest != null ? guest.actor : who.who.actor;
            public Vector3 At => guest != null ? guest.actor.ground : who.who.at;
            public float Heading => guest != null ? guest.yaw : who.who.heading;
            public bool Shown => guest != null || who.Shown;
            public string Weapon => guest != null ? arm : who.Weapon;
            public float Might => Levels.Might(guest != null ? guest.level - 1 : who.Gained);
        }
        readonly List<Comrade_> allies = new List<Comrade_>();
        /// <summary>The residents among them. The creatures and Khazglar count them after the companions.</summary>
        readonly List<Comrade_> guests = new List<Comrade_>();
        int Friends => allies.Count + guests.Count;
        Comrade_ Friend(int i) => i < allies.Count ? allies[i] : guests[i - allies.Count];
        bool With(string id) => allies.Exists(a => a.who.file.id == id);

        /// <summary>In here they keep close, find their way round the corners, and go for whatever comes.</summary>
        void Allies()
        {
            allies.Clear();
            if (party == null) return;
            foreach (var c in party.Imported)
            {
                var a = new Comrade_ { who = c, next = Random.Range(0.2f, 1f) };
                allies.Add(a);
                c.led = () => cave == null ? (Wish?)null : Leads(a);
                c.who.Put(cave.Inside(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(c.side * 0.9f, 0f, -0.7f), 0.4f), facing);
                c.pack.Jumped();
            }
        }

        /// <summary>One of them was hit. Nobody is lost in here; they need a moment.</summary>
        void Knocks(int which, Vector3 from, bool hard)
        {
            if (which < 0 || which >= Friends) return;
            var a = Friend(which);
            var body = a.Body;
            if (hard) { a.down = 3f; body.Reel(1.6f); } else body.Flinch(0f, 0.3f);
            Sound(thud, 0.5f, 1.1f);
            if (!scripted && voice_?.isPlaying != true) party?.Wounded(a.who);
            impacts.Hit(a.At + new Vector3(0f, 1.1f, 0f), (a.At - from).normalized, Impacts.Red, hard ? 0.8f : 0.2f);
        }

        Wish? Leads(Comrade_ a)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            var c = a.who.who;
            var body = c.actor;
            a.next -= dt;
            float look = Direction(Flat(feet) - Flat(c.at));
            if (a.down > 0f) { a.down -= dt; body.hunch = 24f * Mathf.Clamp01(a.down); return new Wish(); }
            body.hunch = 0f;
            if (staged) return new Wish { face = Stares(c.at) };
            if (Charges(a) is Wish blow) return blow;
            // Beside the player, round the corners and not through them
            body.Wield(walker.Grip > Grip.Pick ? a.who.Weapon : null);
            var beside = cave.Inside(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(Mathf.Clamp(a.who.side * 0.8f, -2.4f, 2.4f), 0f, -0.9f), 0.4f);
            float walk = cave.Walked(c.at, beside), pace = going.magnitude;
            a.lost = walk > 5f && (c.at - a.been).magnitude < 0.6f * dt ? a.lost + dt : 0f;
            a.been = c.at;
            if (walk > 34f || a.lost > 2.5f) { a.lost = 0f; c.Put(cave.Inside(feet - Quaternion.Euler(0f, facing, 0f) * new Vector3(-a.who.side, 0f, 3f), 0.4f), facing); a.who.pack.Jumped(); return new Wish(); }
            body.headYaw = c.Pace < 0.3f ? Mathf.Clamp(Mathf.DeltaAngle(c.heading, look), -55f, 55f) : 0f;
            if (walk < (c.Pace > 0.5f ? 0.5f : pace > 0.5f ? 0.9f : 2f)) return new Wish();
            var on_ = Flat(cave.Toward(c.at, beside)) - Flat(c.at);
            var line = on_.magnitude > 0.05f ? on_.normalized : Vector2.zero;
            foreach (var o in allies) if (o != a) line += Apart(c.at, o.who.who.at, 0.9f);
            return new Wish { way = Vector2.ClampMagnitude(line, 1f), stroll = walk < 3f && pace < 2.2f, sprint = walk > 7f || pace > 6f && walk > 2f };
        }

        /// <summary>They go for whatever is after them, all in the same way: companions and residents. Null when nothing is.</summary>
        Wish? Charges(Comrade_ a)
        {
            var body = a.Body;
            var at = a.At;
            Vector3? aim = null;
            bool him = false, shell = false;
            if (vigour > 0f && !scripted)
            {
                var one = beasts.Nearest(at, 13f);
                if (one != null && cave.Walked(one.body.at, feet) < 17f) aim = one.body.at;
                else if (Shell_near(at, 14f) is Brood.One shelled) { aim = shelled.at; shell = true; }
                else if (Fights) { aim = pair != null ? Left_over()?.p.at ?? feet : pont != null ? pont.at : khaz.at; him = true; }
            }
            if (!(aim is Vector3 foe)) return null;
            body.Wield(a.Weapon);
            var (grip, matter) = Arms.Of(a.Weapon);
            float reach = Arms.Reach(grip), close = 1.75f + reach + (him ? 0.2f : 0f);
            if (body.Struck)
            {
                // The Spawn has claws, and needs nothing else
                float hurt = (6f + 0.48f * (grip == Grip.None && Reborn.Kind(a.who?.file.id) == Hatchery.Id ? 46f : Arms.Bite(grip, matter))) * (body.Combo == 2 ? 1.35f : 1f) * a.Might;
                striker = a.who;
                var hit = shell ? Chips_(at, a.Heading, reach) : him ? StruckHim(at, a.Heading, reach, 60f, hurt * (a.guest != null ? 1f : 1.6f)) : beasts.Struck(at, a.Heading, reach, 45f, hurt, false);
                striker = null;
                if (hit.HasValue) Sound(smash, 0.35f, 1.3f);
            }
            var gap = Flat(foe) - Flat(at);
            float far = gap.magnitude, face = Direction(gap);
            var way = far > 0.05f ? gap / far : Vector2.up;
            if (body.Attacking)
            {
                if (a.cuts > 0 && far < close + 0.9f && body.Attack()) { a.cuts--; Sound(swing, 0.3f); }
                float rush = body.Rush;
                return new Wish { face = face, dashing = rush > 0f && far > 1.6f, dash = way * rush };
            }
            var aside = Apart(at, feet, 1.4f);
            for (int i = 0; i < Friends; i++) if (Friend(i) != a) aside += Apart(at, Friend(i).At, 1.2f);
            // Nobody stays where the hammer comes down
            if (him && (pair != null ? Warns_(at) : pont != null ? pont.Threatens(at) : khaz.Threatens(at)) is Vector2 out_) return new Wish { way = out_, sprint = true };
            if (a.next > 0f)
            {
                float keep = Mathf.Abs(far - 3.8f) < 0.4f ? 0f : Mathf.Clamp(far - 3.8f, -0.6f, 0.6f);
                return new Wish { way = Vector2.ClampMagnitude(way * keep + aside, 1f), face = face };
            }
            if (far > close)
            {
                var to = Flat(cave.Toward(at, foe)) - Flat(at);
                return new Wish { way = Vector2.ClampMagnitude(to.normalized + aside, 1f), sprint = far > 6f, face = far < 4f ? face : (float?)null };
            }
            if (Mathf.Abs(Mathf.DeltaAngle(a.Heading, face)) < 25f && body.Attack()) { a.cuts = Random.Range(0, 3); a.next = Random.Range(1.5f, 2.6f); Sound(swing, 0.3f); }
            return new Wish { face = face };
        }

        /// <summary>Whoever has gone home is not counted on any more.</summary>
        void Counts_() => guests.RemoveAll(g => !band.Around.Contains(g.guest));

        /// <summary>One of the guild, or a new resident, who walks with the player. In a fight they are moved here, and otherwise by their crowd.</summary>
        bool Guards(ResidentAgent r, float dt)
        {
            if (cave == null) return false;
            var a = guests.Find(g => g.guest == r);
            if (a == null) guests.Add(a = new Comrade_ { guest = r, arm = Nostravector.Foe.Lent(Arms.For(r.who, r.mind, r.level), Residents.Hash(r.who.id + "|lent")), next = Random.Range(0.2f, 1f) });
            a.next -= dt;
            // In a scene they stay where they were put
            if (staged) { a.down = 0f; band.Step(r, Vector2.zero, false, r.yaw, dt); return true; }
            // The fire has closed between them
            if (cave.throne && cave.shut && a.At.z < Cavern.Gate.z != feet.z < Cavern.Gate.z) { band.Rejoin(r); return false; }
            Wish? wish;
            if (a.down > 0f) { a.down -= dt; r.actor.hunch = 24f * Mathf.Clamp01(a.down); wish = new Wish(); }
            else { if (a.armed) r.actor.hunch = 0f; wish = Charges(a); }
            if (wish is Wish w)
            {
                a.armed = true;
                a.lost = 0f;
                var speed = w.dashing ? w.dash : w.way * (w.sprint ? Explorer.Sprint : Explorer.Run);
                band.Step(r, speed, w.dashing, w.face ?? (speed.sqrMagnitude > 0.01f ? Direction(speed) : r.yaw), dt);
                return true;
            }
            if (a.armed) { a.armed = false; r.actor.Calm(); r.actor.Wield(Arms.For(r.who, r.mind, r.level)); }
            // They have lost their way
            float walk = cave.Walked(a.At, feet);
            a.lost = walk > 9f && (a.At - a.been).magnitude < 0.6f * dt ? a.lost + dt : 0f;
            a.been = a.At;
            if (walk > 34f || a.lost > 2.5f) { a.lost = 0f; band.Rejoin(r); }
            return false;
        }

        /// <summary>A step away from somebody who is too close.</summary>
        static Vector2 Apart(Vector3 me, Vector3 other, float room)
        {
            var off = Flat(me) - Flat(other);
            float far = off.magnitude;
            return far >= room ? Vector2.zero : (far > 0.1f ? off / far : Vector2.right) * (room - far) * 1.6f;
        }
    }
}
