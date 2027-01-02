using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The open world. It begins on the ice by the research station, where the residents of this world gather around a lantern,
    /// and goes on for a thousand kilometres in every direction: the whole Earth can be crossed on foot, by jetpack and swimming.
    /// Moves the player, the camera and the weather, runs conversations, and hands over to the story when James is found.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public partial class FrontierDirector : MonoBehaviour
    {
        const float TalkDistance = 2.9f, MouseTurn = 0.11f;
        const string Here = "Antarctica";
        static readonly Vector3 Hut = new Vector3(5f, 0f, -22f);

        [SerializeField] Camera view;
        [SerializeField] Atmosphere air;
        [SerializeField] Light moon, lanternLight, suitLight;
        [SerializeField] SpeciesCatalog catalog;
        [SerializeField] IceField field;
        [SerializeField] MeshFilter flakes, veils;
        [SerializeField] Transform lantern;
        [SerializeField] AudioClip wind, step;
        [SerializeField] string menuScene = "MainMenu";

        static readonly int LampId = Shader.PropertyToID("_NVLamp"), LampColourId = Shader.PropertyToID("_NVLampColor"),
            WindId = Shader.PropertyToID("_NVWindOffset"), StormId = Shader.PropertyToID("_NVStorm"),
            TrailId = Shader.PropertyToID("_NVTrail"), MoonId = Shader.PropertyToID("_NVMoon"), DayId = Shader.PropertyToID("_NVDay");

        FrontierView ui;
        PauseMenu pause;
        TouchPad touch;                 // null without a touch screen
        TouchPad.Button jump, attack, chart, bag, build, swap, shield, command, ringer;
        TouchPad.Button[] planning = Array.Empty<TouchPad.Button>();
        ResidentCrowd crowd;
        Folk folk;
        Planet planet;
        PlanetSky sky;
        PlanetLife life;
        Explorer player;
        Jetpack pack;
        Footprints prints;
        JamesMeeting story;
        Party party;
        Camp camp;
        CampStory tale;
        Escape escape;
        Soil soil;
        AudioSource effects, windSource;
        AudioClip swing, smash, splash;
        ExpeditionSave save;
        Speech speech;
        ResidentAgent talkingTo;
        Transform hut, beacon;
        Vector3 windOffset, eye, focusAt;
        float orbit = -14f, tilt = 9f, fade = 1f, reach = 4.6f, signAt, autosaved, shake;
        bool leaving, jumping, placed, real, left, locked;
        /// <summary>How loud the music is now: behind a scene, a voice or the pause menu it steps back.</summary>
        const float Open = 0.7f, Behind = 0.42f;
        float score = Open;
        string continent;

        /// <summary>The game of somebody who only looks at it, on its way back down from space. SpaceDirector.Visiting is the way up.</summary>
        public static ExpeditionSave Visiting;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void NobodyVisits() => Visiting = null;
        bool visiting;

        void Start()
        {
            bool trial = false;
            Trying(ref trial);
            save = trial ? Visiting : SaveSystem.Load();
            visiting = trial && save != null;
            Visiting = null;
            real = save != null && !trial;
            save ??= new ExpeditionSave();
            save.station ??= new StationProgress();
            save.belongings ??= new Belongings();
            save.growth ??= new Growth();
            if (trial) Borrow();
            save.works ??= new Works();
            save.guild ??= new Guild();
            var from = new Vector3(1.6f, 0f, -6.5f);
            float heading = 0f;
            var kept = save.place.scene == Here ? save.place : null;
            PlanetSky.Seconds = PlanetSky.Begun(save.works, kept != null);
            if (save.works.rested <= 0.0) save.works.rested = PlanetSky.Seconds;
            if (kept != null) { from = new Vector3(kept.x, 0f, kept.z); heading = kept.heading; orbit = kept.orbit; }
            Resettle(kept);
            bool far = kept != null && kept.roaming;

            planet = new GameObject("Earth").AddComponent<Planet>();
            planet.Begin(far ? kept.latitude : Terra.HomeLatitude, far ? kept.longitude : Terra.HomeLongitude);
            if (far) from = planet.Stand(kept.latitude, kept.longitude);
            from.y = planet.Height(from.x, from.z) + (kept?.high ?? 0f);
            life = PlanetLife.Begin(planet);
            sky = PlanetSky.Begin(planet, moon, air);
            planet.Moved += Shift;
            view.farClipPlane = 60000f;

            // The little stage this scene was built with gives way to the planet.
            field.gameObject.SetActive(false);
            var range = field.transform.parent.Find("Mountains");
            if (range != null) range.gameObject.SetActive(false);

            speech = new Speech(Resources.Load<TextAsset>("ResidentLines").text, save.look.callsign, Residents.Antarctica);
            bool rich = QualitySettings.GetQualityLevel() > 0;
            flakes.sharedMesh = PrologueMeshes.Flakes(PhoneGraphics.Sparing ? 5000 : rich ? 26000 : 11000);
            veils.sharedMesh = PhoneGraphics.Sparing ? PrologueMeshes.Veils(12f) : PrologueMeshes.Veils(30f, 17f, 9f, 4.5f);
            veils.transform.position = new Vector3(0f, Terra.HomeLevel, 0f);

            var body = PrologueActor.Cast("Wanderer", save.look, catalog, transform);
            player = new Explorer(body, planet, life);
            Armoury.Dress(body, save.look, catalog, save.belongings);
            player.Put(from, heading);
            pack = Jetpack.Wear(body, save.look.species);
            prints = Footprints.Begin(planet, 260, false);
            crowd = new GameObject("Residents").AddComponent<ResidentCrowd>();

            Mobile.Fit(GetComponent<UIDocument>(), true);
            var root = GetComponent<UIDocument>().rootVisualElement;
            Era.Dress(root, save);
            ui = new FrontierView(root, save.residents.Count);
            pause = new PauseMenu(root, Snapshot, ui.Refocus, () => { if (!leaving) StartCoroutine(Leave()); }, () => OpenChart(), () => OpenPhone(), () => ToggleGuild(), () => ToggleHome(), Mobile.On ? null : () => OpenOrders(),
                new ResidentDesk { catalog = catalog, save = () => save, where = r => lives.Words(r, DateTime.UtcNow), sent = SendsIn, changed = Altered }, raised: Raised);
            ui.Cancelled += Cancel;
            if (Mobile.On)
            {
                touch = new TouchPad(root, "Left thumb walks, past the ring sprints.  Right thumb looks around.  Hold JUMP to fly.");
                jump = touch.Add("JUMP", "pad__jump", true);
                attack = touch.Add("ATTACK", "pad__attack", true);
                chart = touch.Add("MAP", "pad__map");
                bag = touch.Add("BAG", "pad__bag");
                build = touch.Add("BUILD", "pad__build");
                swap = touch.Add("SWAP", "pad__swap");
                shield = touch.Add("GUARD", "pad__guard");
                command = touch.Add("ORDERS", "pad__orders");
                ringer = touch.Add("PHONE", "pad__phone");
                planning = new[] { touch.Add("PIECE", "pad__plan"), touch.Add("MATERIAL", "pad__plan"), touch.Add("TURN", "pad__plan"), touch.Add("REMOVE", "pad__plan"), touch.Add("GROUP", "pad__plan") };
                foreach (var (button, style) in planning.Zip(new[] { "piece", "matter", "turn", "away", "group" }, (b, n) => (b, n))) button.element.AddToClassList("pad__plan--" + style);
            }
            crowd.Said += (agent, text) => ui.Log(agent, text);
            story = JamesMeeting.Begin(planet, life, catalog, ui, save.station, player);
            story.Changed += () => Snapshot();
            CatchUp();
            party = new Party(planet, life, player, ui, save, story, catalog);
            Settle(from, heading, rich);
            BeginConscience(root);
            BeginCalls(root);
            Aim();

            hut = new GameObject("Research Station").transform;
            hut.position = new Vector3(Hut.x, planet.HomeHeight(Hut.x, Hut.z) - 0.1f, Hut.z);
            Jetpack.Gear("Hut", hut, "Snowcapped");
            Jetpack.Gear("Hut_Light", hut, "Windows");
            beacon = Jetpack.Gear("Beacon", hut, "Beacon");
            beacon.localPosition = new Vector3(3.4f, 8f, 0f);

            effects = Source(false);
            kindle = Sounds.Kindle(true); quench = Sounds.Kindle(false); sweep = Sounds.Hum();
            swing = Sounds.Swing(); smash = Sounds.Smash(); splash = Sounds.Splash();
            windSource = Source(true);
            windSource.clip = wind;
            windSource.Play();
            lantern.position = Stand(Vector2.zero) + new Vector3(0f, 0.12f, 0f);
            AudioDirector.Instance?.FadeMusic(score, 3f);
            if (story.Now == JamesMeeting.Stage.Meeting && kept == null) ui.Notice("JAMES BROWN IS GONE", "FIND JAMES BROWN", 6f);
        }

        /// <summary>
        /// Chapter II used to begin on the coast of Tanzania, and now begins at Cape Town. Whoever was saved near the old harbour or the old
        /// farmhouse goes on from the same spot at the new one, and whoever had seen the one has seen the other.
        /// </summary>
        void Resettle(Place kept)
        {
            int old = save.station.seen.IndexOf(Been + "harbour");
            if (old >= 0) { if (save.station.seen.Contains(Been + AdNostra.Id)) save.station.seen.RemoveAt(old); else save.station.seen[old] = Been + AdNostra.Id; }
            if (kept == null || !kept.roaming || !save.station.landed || Math.Abs(kept.latitude + 6.87) > 0.4 || Math.Abs(kept.longitude - 39.38) > 0.4) return;
            bool farm = Math.Abs(kept.latitude + 6.940388) < 0.05 && Math.Abs(kept.longitude - 39.43955) < 0.05;
            (kept.latitude, kept.longitude) = farm ? (-33.9416, 18.4948 - 0.0091) : (-33.92072, 18.317 + 0.0626);
            kept.high = 0f;
        }

        /// <summary>For the save slots: the game with the wanderer standing where they stand now.</summary>
        ExpeditionSave Snapshot()
        {
            if (!real || pause?.Loading == true) return null;
            var (latitude, longitude) = planet.PlaceOf(player.at);
            if (camp.Driving) camp.Rover.Note();
            save.place = new Place { scene = Here, x = player.at.x, z = player.at.z, heading = player.heading, orbit = orbit, roaming = !planet.AtHome, latitude = latitude, longitude = longitude, high = Mathf.Max(0f, player.at.y - planet.Height(player.at.x, player.at.z)) };
            if (continent != null) save.location = continent;
            save.works.clock = PlanetSky.Seconds;
            SaveSystem.Write(save);
            return save;
        }

        /// <summary>A phone may close the game for good any time after it leaves the screen.</summary>
        void OnApplicationPause(bool away) { if (away && player != null && !leaving) Snapshot(); }
        /// <summary>The window is closed, or Play is stopped: up to the last moment, and not to the last time it was written by itself.</summary>
        void OnApplicationQuit() => OnApplicationPause(GameSettings.Autosaves);

        void OnDisable()
        {
            Time.timeScale = 1f;
            Hold(false);
            foreach (int id in new[] { LampId, LampColourId, WindId, StormId, TrailId, MoonId, DayId }) Shader.SetGlobalVector(id, Vector4.zero);
        }

        AudioSource Source(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            return source;
        }

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        /// <summary>By the station.</summary>
        Vector3 Stand(Vector2 p) => new Vector3(p.x, planet.HomeHeight(p.x, p.y) - 0.02f, p.y);

        /// <summary>The scene was laid against another part of the planet. Everything that travels with the player moves over.</summary>
        void Shift(Func<Vector3, Vector3> move)
        {
            player.Shift(move);
            pack.Jumped();
            eye = move(eye);
            focusAt = move(focusAt);
            view.transform.position = move(view.transform.position);
            folk.Shift(move);
            hands.Shift(move, 900f);
            band.Shift(move, 900f);
            ambush.Shift(move);
            if (plot.HasValue) plot = (move(plot.Value.at), plot.Value.turn);
            Gather(true);
        }

        void Aim() => ui.Goal(story.Now switch
        {
            JamesMeeting.Stage.Meeting => "Find James Brown",
            JamesMeeting.Stage.Waiting => "Speak to James Brown",
            JamesMeeting.Stage.Together => escape.Goal ?? tale.Goal,
            _ => escape.Goal
        });

        // ------------------------------------------------------------ talking

        void StartTalking(ResidentAgent who)
        {
            talkingTo = who;
            CrowdOf(who).Attend(who);
            Offer(SpeechOf(who).Say("toPlayer", who.who, who.mind));
        }

        /// <summary>From Chapter III on there is a ship up there. They go aboard at once, and live there until they are told otherwise.</summary>
        void KeepAboard(Resident r, Personality mind)
        {
            if (Quarters.Full(save) && !Quarters.Stays(save, r)) { Offer(speech.Say("aboard.full", r, mind)); ui.Gain($"All {Quarters.Most} bunks on your ship are taken", false); return; }
            if (Helps(r)) Release(crew.Find(h => h.who == r));
            Quarters.Take(save, r);
            contacts = null;
            Dismissed(speech.Say("aboard.yes", r, mind));
            ui.Gain($"{Speech.Name(r.look.callsign)} stays on the {Quarters.Ship(save)} now");
            Snapshot();
        }

        void SendHome(Resident r, Personality mind)
        {
            Quarters.Leave(save, r);
            contacts = null;
            Dismissed(speech.Say("aboard.out", r, mind));
            ui.Gain($"{Speech.Name(r.look.callsign)} goes home");
            Snapshot();
        }

        void Dismissed(string line)
        {
            var who = talkingTo;
            talkingTo = null;
            ui.StopTalking();
            CrowdOf(who).Dismiss(line);
        }

        ResidentCrowd CrowdOf(ResidentAgent who) => who.who is Stranger ? folk.crowd : hands.Around.Contains(who) ? hands : band.Around.Contains(who) ? band : crowd;
        Speech SpeechOf(ResidentAgent who) => who.who is Stranger ? folk.speech : speech;

        void Offer(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var choices = new System.Collections.Generic.List<(string, Action)>();
            if (r is Stranger { local: Local local })
            {
                // They have their own words, and may know something.
                foreach (string more in local.lines.Skip(1)) choices.Add(("Go on.", () => Offer(more)));
                if (escape.Seeking) choices.Add((local.name == Local.Clerk && escape.Clued ? "Is Daniel Brown in your book?" : "Have you seen Daniel Brown?", () => Offer(escape.Ask(local))));
                if (local.name == Local.Irie) choices.Add(save.station.timeSkip && !save.station.irieBack ? ("Want to travel with me?", Busy) : save.chapter >= CompanionFile.IrieFrom ? ("Come with me, Irie.", BringIrie) : ("Want to travel with me?", NotYet));
                choices.Add(("What is this place like?", () => Offer(folk.speech.Here(r, mind))));
                choices.Add(("Any advice?", () => Offer(folk.speech.About("folk.tip.base", r, mind))));
            }
            else if (r is Stranger)
            {
                var words = folk.speech;
                choices.Add(("Who are you?", () => Offer(words.Introduce(r, mind) + " " + words.Work(r, mind))));
                choices.Add(("What is this place like?", () => Offer(words.Here(r, mind))));
                choices.Add(("Where should I go next?", () => Offer(folk.Advice(talkingTo, save.station.seen, luck))));
                choices.Add(("Have you heard any news?", () => Offer(words.Say("news", r, mind))));
                choices.Add(("Any advice?", () => Offer(words.Say("tip", r, mind))));
                if (Town(r.id) != null || InCity) choices.Add((Rents(r) ? "About my room\u2026" : lodging.Of(r) != null ? "About your room\u2026" : Town(r.id) != null ? "About this house\u2026" : "About a room\u2026", () => AboutHome(speech.Say("rent.talk", r, mind))));
            }
            else
            {
                choices.Add(("What are you up to?", () => Offer(speech.Say("doing", r, mind))));
                choices.Add(("Tell me about yourself.", () => Offer(speech.Introduce(r, mind))));
                choices.Add(("What is this place like?", () => Offer(speech.About(planet.AtHome && UnityEngine.Random.value < 0.6f ? "place.antarctica" : "place.any", r, mind))));
                choices.Add(("Who are your friends?", () => Offer(OfFriends(r, mind))));
                if (AtTheirs(r)) choices.Add(("Let\u2019s work on your house.", () => Starts_(r)));
                choices.Add(("Where do you live?", () => AboutHome(OfHouse(r, mind))));
                if (Quarters.Offered(save) && !Ours.IsRecruit(r.id)) choices.Add(Quarters.Stays(save, r) && !Follows(r) ? ("You can go home now.", () => SendHome(r, mind)) : ("Stay on the ship for now.", () => KeepAboard(r, mind)));
                choices.Add(("Where have you been?", () => Offer(OfTravels(r, mind))));
                choices.Add(("Do you ever go to space?", () => Offer(OfBase(r, mind))));
                if (Loyalists.Of(r) is var side && side != Cause.None) choices.Add(($"Why {Loyalists.Called(side)}?", () => Offer(Loyalists.Reason(side))));
            }
            bool named = r is Stranger { local: not null };
            if (!named) OfNature(choices, r, mind);
            if (!named && Town(r.id) == null && GuildChoice() is (string, Action) guild) choices.Add(guild);
            if (Unlisted && !named && !Ours.Has(r.id) && Town(r.id) == null) choices.Add(("Can I have your number?", AskNumber));
            if (!named) choices.Add((Style.Ask(save.belongings, Style.Of(r, talkingTo.mind)), Challenge));
            // One good and one evil way to treat them, once.
            if (Undecided && !named)
            {
                if (!mind.Is("homeless")) choices.Add(("You look cold. Take some of my supplies.", GiveThem));
                choices.Add(("Hand over what you carry.", RobThem));
            }
            choices.Add(("Goodbye.", StopTalking));
            talkingTo.actor.Body.Speak(null, line, line.Length * 0.055f);
            ui.Talk(talkingTo, line, choices.ToArray());
        }

        /// <summary>MC Irie has a contract until the wanderer's trial.</summary>
        void NotYet()
        {
            Offer("Mi waan to, trust mi. But di Lantern have mi booked till yuh trial done. Link mi back after dat.");
            ui.Gain("MC Irie can join you in Chapter III", false);
        }

        /// <summary>In Chapter IV he has something else in hand first (Ferry/Affairs.cs).</summary>
        void Busy() => Offer("Soon, wanderer. Mi a work pon someting big, and mi need fi be yah so. Mi will ring yuh.");

        /// <summary>He leaves his post and comes along, from where he stands.</summary>
        void BringIrie()
        {
            var who = talkingTo;
            var mate = party.Join(CompanionFile.Irie, who.actor.ground, who.yaw);
            if (mate == null) { Offer("Not now. Mi voice gone."); return; }
            talkingTo = null;
            ui.StopTalking();
            folk.crowd.Vanish(who.who);
            Welcome(mate);
            Snapshot();
        }

        void Welcome(Companion mate)
        {
            contacts = null;
            ui.Notice("MC IRIE", "JOINED YOUR PARTY", 5f);
            party.Give(mate, Order.Follow);
        }

#if UNITY_EDITOR
        /// <summary>Tools > Nostravector > Try MC Irie as a companion. He is there until Play mode ends, and the save knows nothing of it.</summary>
        public string TryIrie()
        {
            if (!planet.Ready || party.Absent) return "Not in the middle of a scene.";
            if (party.Mate(CompanionFile.Irie) != null) return "He is with you already.";
            var mate = party.Visit(CompanionFile.Irie, player.at + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(1.6f, 0f, 1.6f), player.heading + 180f);
            if (mate == null) return "His body is not built yet. Run Tools > Nostravector > Rebuild Nostrapedia first.";
            Welcome(mate);
            return null;
        }
#endif

        void StopTalking()
        {
            var who = talkingTo;
            talkingTo = null;
            ui.StopTalking();
            CrowdOf(who).Dismiss(SpeechOf(who).Say("farewell", who.who, who.mind));
        }

        void Cancel()
        {
            // A fist fight can be paused, although the story has the camera.
            if (story.Holds && !escape.Brawling || leaving || jumping || Cutscenes.On) return;
            // On a gamepad the button that goes back in a menu is the one that rolls away in the open.
            // The interface may hear of it some frames later, or when it is let go.
            if (Rolled && !ui.MapOpen && !camp.SheetOpen && !camp.Building && !camp.Driving && talkingTo == null && !pause.Open && !mobile.Open) return;
            if (mobile.Open) mobile.Back();
            else if (mobile.JustChanged) { }
            else if (chartOf.Open) chartOf.Close();
            else if (chartOf.JustChanged) { }
            else if (ui.MapOpen) ui.Map(false, "");
            else if (camp.Cancel()) { }
            else if (talkingTo != null) StopTalking();
            else if (!pause.JustChanged) pause.Show();
        }

        // ------------------------------------------------------------ every frame

        struct Keys
        {
            public Vector2 move, turn;
            public bool sprint, stroll, jump, hold, use, attack, map, craft, build, rotate, remove, orders, align, phone, guild, home, make, arms;
            /// <summary>One of the orders by its number, from 1. 0 for none.</summary>
            public int order;
            /// <summary>1 to share with a companion, -1 to threaten them.</summary>
            public int deed;
            /// <summary>The attack button is down, which holds a blow back; and the rest of what a fight takes.</summary>
            public bool draw, guard, dodge, look;
            /// <summary>With bare hands: a kick, and the next way to fight.</summary>
            public bool kick, style;
            /// <summary>The next piece or material, or the one before.</summary>
            public int piece, matter;
            /// <summary>The next thing to hold, or the one before.</summary>
            public int swap;
            /// <summary>The next station on the rover's radio. The same buttons as for the thing to hold, without the wheel.</summary>
            public bool tune;
            /// <summary>The next programme of the same station. Only in a rover, where these buttons have nothing else to do.</summary>
            public bool skip;
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f), even = dt;
            bout.Breathe(dt);
            dt *= bout.Tempo;
            ambush.Tick(dt);
            if (bout.On && (story.Holds || leaving || jumping || tale.Storm > 0.3f)) bout.Stop("The bout is off");
            if (!leaving && !jumping && (planet.Ready || Time.timeSinceLevelLoad > 25f)) fade = Mathf.MoveTowards(fade, 0f, dt / 1.6f);

            bool free = !escape.Mine && talkingTo == null && !leaving && !pause.Open && !pause.JustChanged && !story.Holds && !ui.MapOpen && !camp.SheetOpen && !chartOf.Open && !chartOf.JustChanged && !mobile.Open && !mobile.JustChanged && !jumping && planet.Ready;
            touch?.Tick(free || escape.Brawling && !pause.Open && !pause.JustChanged);
            foreach (var b in planning) b.element.EnableInClassList("is-on", camp.Building);
            if (touch != null) Buttons();
            if (Gamepad.current?.buttonEast.isPressed == true) rolledAt = Time.unscaledTime;
            var keys = Read();
            Try(ref keys, dt);
            if (ui.Sheet.Writing) keys = default;
            if (Embattled) { keys.use &= escape.Fights && escape.Offer != null; keys.map = keys.craft = keys.build = keys.orders = keys.align = keys.phone = keys.guild = keys.home = keys.make = false; keys.order = keys.deed = 0; }
            if (Gamepad.current?.startButton.wasPressedThisFrame == true && !pause.Open) { Cancel(); free = false; }
            if (touch != null && touch.Menu.Pressed) { Cancel(); free = false; }
            if (chartOf.Open) { if (keys.align && !chartOf.JustChanged) chartOf.Close(); keys = default; }
            if (mobile.Open) { if (keys.phone && !mobile.JustChanged && !mobile.Writing) mobile.Close(); keys = default; }
            chartOf.Tick(even);
            if (keys.phone && (free || party.Open) && !camp.Building) { OpenPhone(); free = false; }
            if (keys.align && (free || party.Open) && !chartOf.JustChanged) { OpenChart(); free = false; }
            if (keys.deed != 0 && (free || party.Asking) && !camp.Building) QuickDeed(keys.deed > 0);
            if (keys.map && !pause.Open && talkingTo == null && !story.Holds && !leaving && !jumping && !camp.SheetOpen) ToggleMap();
            if (keys.craft && (free || camp.SheetOpen)) { camp.Toggle(); free = false; }
            else if (keys.orders && (free || party.Open) && !camp.Building) { party.Toggle(); free = false; }
            else if (keys.order > 0 && (free || party.Asking) && !camp.Building) party.Quick((Order)(keys.order - 1));
            if (keys.guild && (free || party.Open || guilding && ui.Sheet.Open) && !camp.Building) { ToggleGuild(); free = false; }
            if (keys.home && (free || party.Open || homing && ui.Sheet.Open) && !camp.Building) { ToggleHome(); free = false; }
            if (keys.make && free && !bout.On && !camp.Building) { pause.Make(); free = false; }
            Hold((free || escape.Brawling && !pause.Open) && !Mobile.On);
            if (free)
            {
                orbit += keys.turn.x;
                tilt = Mathf.Clamp(tilt - keys.turn.y, -24f, 74f);
                Watch(keys, even);
            }
            else keys = default;

            if (free && keys.swap != 0 && !camp.Building && !camp.Driving) camp.Swap(keys.swap);
            if (free && keys.tune && camp.Driving) camp.Tune();
            else if (free && keys.skip && camp.Driving) camp.Skip();
            bool building = camp.Building;
            if (free) Build(keys);
            // The press that puts the last piece up does nothing else, although the building may be over by now.
            if (building || camp.Building) keys.kick = keys.style = keys.attack = keys.use = keys.arms = keys.look = keys.draw = false;
            // Nobody swings a sword from an armchair.
            if (camp.Seat != null) keys.kick = keys.attack = keys.draw = keys.guard = keys.dodge = keys.arms = false;
            var before = player.at;
            if (escape.Mine) { }
            else if (camp.Driving) Drive(keys, dt);
            else Explore(keys, dt);
            Border(before);
            planet.Tick(player.at, view.transform.position);
            soil = planet.SoilAt(player.at);
            sky.Tick(player.at, soil);
            life.Tick(dt, player.at);
            party.Storm = tale.Storm > 0.3f;
            party.Tick(dt, camp.Driving, party.Storm);
            Answers_();
            story.Tick(dt, free && !camp.Driving);
            party.Listen(bout, dt);
            camp.radio.still = pause.Open;
            bool theirs = ambush.On && ambush.Side == Cause.Catharsis && !leaving;
            AudioDirector.Instance?.Catharsis(theirs);
            camp.radio.hush = theirs || escape.Quiet || leaving || jumping ? 0f : story.Holds || tale.Speaking || party.Speaking || mobile.Loud ? 0.3f : 1f;
            // The score makes room for the radio.
            float wanted = escape.Quiet || camp.radio.On || revels.Loud ? 0f : story.Holds || tale.Speaking || pause.Open || mobile.Loud ? Behind : Open;
            if (wanted != score && !leaving) AudioDirector.Instance?.FadeMusic(score = wanted, 1.6f);
            Live(dt, free);
            Revel(dt);
            escape.Tick(dt, free && !bout.On, sky.Day);
            shake = Mathf.Max(shake, escape.TakeJolt());
            Aim();

            crowd.gameObject.SetActive(planet.AtHome || meeting != null);
            lantern.gameObject.SetActive(planet.AtHome);
            hut.gameObject.SetActive(planet.AtHome);
            beacon.gameObject.SetActive(Mathf.Repeat(Time.time, 2.4f) < 0.35f);
            crowd.PlayerInScene = Flat(player.at);
            March(dt);
            crowd.Ring = folk.crowd.Ring = bout.On ? Flat(bout.Target) : (Vector2?)null;
            if (planet.AtHome || meeting != null) crowd.Tick(dt, DateTime.UtcNow);
            folk.indoors = tale.Storm > 0.3f && planet.PlaceOf(player.at).latitude < -62.0;
            folk.Tick(player.at, dt);
            Lend(dt);
            pause.Tick();
            bool peace = free && !bout.On;
            Ring(even, peace);
            var near = talkingTo == null && peace && !player.airborne && !camp.Driving && !camp.Building ? Nearest() : null;
            string offer = peace && !camp.Building ? camp.Driving ? camp.Offer : story.Offer ?? tale.Offer ?? escape.Offer : null, thing = peace && near == null && offer == null ? camp.Offer : null;
            var friend = peace && offer == null && near == null && thing == null && !camp.Driving && !camp.Building && !player.airborne && !player.swimming ? animals.Friend(player.at, player.heading) : null;
            var mate = peace && offer == null && near == null && thing == null && friend == null && !camp.Driving && !camp.Building && !player.airborne ? party.Facing(orbit) : null;
            var neighbour = peace && offer == null && near == null && thing == null && friend == null && mate == null && !camp.Driving && !camp.Building ? Helpable() : null;
            ui.Prompt(offer ?? (near != null ? $"Talk to {Speech.Name(near.who.look.callsign)}" : friend != null ? $"Stroke the {Wildlife.Called(friend.kind)}" : thing ?? (mate != null ? $"Give {mate.file.First} orders" : neighbour != null ? $"Help with {Speech.Name(neighbour.look.callsign)}\u2019s house" : null)));
            if (keys.use)
            {
                if (camp.Driving) { if (offer != null) camp.Use(); }
                else if (offer != null) { if (story.Offer != null) story.Use(); else if (tale.Offer != null) tale.Use(); else escape.Use(); }
                else if (near != null) StartTalking(near);
                else if (thing != null) camp.Use();
                else if (friend != null) ui.Gain(animals.Stroke(friend), true);
                else if (mate != null) party.Toggle(mate);
                else if (neighbour != null) Help(neighbour);
            }
            ui.Plan(camp.Building && talkingTo == null && !camp.SheetOpen && !ui.MapOpen && !story.Holds ? camp.builder : null);

            ui.Seated(camp.Driving);

            Look(even);
            // Nobody is seen from the inside when the camera backs into them.
            everyone.Clear();
            everyone.AddRange(crowd.Around);
            everyone.AddRange(folk.crowd.Around);
            everyone.AddRange(hands.Around);
            everyone.AddRange(band.Around);
            everyone.AddRange(ambush.pack.Around);
            foreach (var a in everyone)
            {
                var way = a.actor.ground - eye;
                a.actor.gameObject.SetActive(a == talkingTo || way.x * way.x + way.z * way.z > 0.8f && !InTheWay(a.actor.ground));
            }
            if (story.James.actor.gameObject.activeSelf) story.James.actor.Body.gameObject.SetActive(story.Holds || (story.James.actor.ground + new Vector3(0f, 1.2f, 0f) - eye).sqrMagnitude > 1.7f && !InTheWay(story.James.actor.ground));
            foreach (var c in party.Imported) if (c.Shown) c.who.actor.Body.gameObject.SetActive((c.who.actor.ground + new Vector3(0f, 1.2f, 0f) - eye).sqrMagnitude > 1.7f && !InTheWay(c.who.actor.ground));
            // With their back against a wall the camera is right behind their eyes.
            if (!camp.Driving && !story.Holds) player.actor.Body.gameObject.SetActive((player.actor.ground + new Vector3(0f, 1.35f, 0f) - eye).sqrMagnitude > 0.65f);
            else if (story.Holds) player.actor.Body.gameObject.SetActive(true);
            PushWeather(dt);
            Signs(dt);
            ui.Tick(even, fade, everyone, crowd.Around.Count, talkingTo, view, planet.AtHome || meeting != null);
        }

        readonly System.Collections.Generic.List<ResidentAgent> everyone = new System.Collections.Generic.List<ResidentAgent>();
        readonly System.Random luck = new System.Random();

        /// <summary>Somebody is after the player, or stands against them. There is time for nothing else.</summary>
        bool Embattled => bout.On || escape.Chased || escape.Fights;

        /// <summary>Only the buttons on the glass that do something right now.</summary>
        void Buttons()
        {
            bool fight = Embattled, build_ = camp.Building, drives = camp.Driving;
            static void Show(TouchPad.Button button, bool on) => button.element.EnableInClassList("is-on", on);
            if (escape.Brawling)
            {
                foreach (var b in new[] { chart, bag, command, ringer }) Show(b, false);
                Show(build, escape.Raging);
                foreach (var b in new[] { swap, shield, jump, attack }) Show(b, true);
                attack.Text = "PUNCH"; jump.Text = "GRAB"; swap.Text = "UPPER"; shield.Text = "BLOCK"; build.Text = "RAGE";
                return;
            }
            shield.Text = "GUARD";
            Show(chart, !fight); Show(bag, !fight); Show(build, !fight && !drives); Show(command, !fight && !build_); Show(ringer, !fight && !build_);
            Show(swap, !build_); Show(shield, fight); Show(jump, !drives); Show(attack, true);
            jump.Text = fight ? "DODGE" : "JUMP";
            attack.Text = build_ ? "PLACE" : drives ? "SKIP" : "ATTACK";
            build.Text = build_ ? "DONE" : "BUILD";
            swap.Text = drives ? "RADIO" : "SWAP";
            Badge();
        }

        /// <summary>The nearest person to talk to, resident or not.</summary>
        ResidentAgent Nearest()
        {
            var ours = crowd.gameObject.activeSelf ? crowd.Nearest(TalkDistance) : null;
            ours = band.Nearest(ours != null ? (ours.at - crowd.Player).magnitude : TalkDistance) ?? ours;
            ours = hands.Nearest(ours != null ? (ours.at - CrowdOf(ours).Player).magnitude : TalkDistance) ?? ours;
            return folk.crowd.Nearest(ours != null ? (ours.at - CrowdOf(ours).Player).magnitude : TalkDistance) ?? ours;
        }

        /// <summary>The mouse turns the camera while walking and is a pointer in every menu.</summary>
        void Hold(bool on)
        {
            on &= Application.isFocused;
            if (on == locked && (UnityEngine.Cursor.lockState == CursorLockMode.Locked) == on) return;
            locked = on;
            UnityEngine.Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
            UnityEngine.Cursor.visible = !on;
        }

        /// <summary>The screen names only the keys that are needed all the time. The others work without being shown; README.md lists them all.</summary>
        Keys Read()
        {
            var k = new Keys();
            var keys = Keymap.Current;
            if (keys != null)
            {
                k.move.x = (keys.dKey.isPressed || keys.rightArrowKey.isPressed ? 1f : 0f) - (keys.aKey.isPressed || keys.leftArrowKey.isPressed ? 1f : 0f);
                k.move.y = (keys.wKey.isPressed || keys.upArrowKey.isPressed ? 1f : 0f) - (keys.sKey.isPressed || keys.downArrowKey.isPressed ? 1f : 0f);
                k.sprint = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;
                k.stroll = keys.leftCtrlKey.isPressed || keys.rightCtrlKey.isPressed;
                k.jump = keys.spaceKey.wasPressedThisFrame;
                k.hold = keys.spaceKey.isPressed;
                k.use = keys.eKey.wasPressedThisFrame;
                k.attack = keys.fKey.wasPressedThisFrame;
                k.map = keys.mKey.wasPressedThisFrame;
                k.craft = keys.cKey.wasPressedThisFrame || keys.iKey.wasPressedThisFrame || keys.tabKey.wasPressedThisFrame;
                k.build = keys.bKey.wasPressedThisFrame;
                k.rotate = keys.rKey.wasPressedThisFrame;
                k.remove = keys.xKey.wasPressedThisFrame;
                k.tune = keys.qKey.wasPressedThisFrame;
                k.skip = keys.rKey.wasPressedThisFrame;
                k.swap = k.tune ? 1 : 0;
                k.draw = keys.fKey.isPressed;
                k.arms = keys.zKey.wasPressedThisFrame;
                k.kick = k.arms || keys.kKey.wasPressedThisFrame;
                k.style = keys.yKey.wasPressedThisFrame;
                k.dodge = keys.vKey.wasPressedThisFrame;
                k.matter = keys.tKey.wasPressedThisFrame ? 1 : 0;
                k.orders = keys.gKey.wasPressedThisFrame;
                k.align = keys.lKey.wasPressedThisFrame;
                k.phone = keys.pKey.wasPressedThisFrame;
                k.guild = keys.uKey.wasPressedThisFrame;
                k.home = keys.hKey.wasPressedThisFrame;
                k.make = keys.jKey.wasPressedThisFrame;
                if (!ui.MapOpen) k.deed = (keys.digit6Key.wasPressedThisFrame ? 1 : 0) - (keys.digit7Key.wasPressedThisFrame ? 1 : 0);
                k.order = keys.digit1Key.wasPressedThisFrame ? 1 : keys.digit2Key.wasPressedThisFrame ? 2 : keys.digit3Key.wasPressedThisFrame ? 3 : keys.digit4Key.wasPressedThisFrame ? 4 : keys.digit5Key.wasPressedThisFrame ? 5 : 0;
                k.piece = (keys.digit2Key.wasPressedThisFrame ? 1 : 0) - (keys.digit1Key.wasPressedThisFrame ? 1 : 0);
                if (ui.MapOpen)
                {
                    if (keys.digit1Key.wasPressedThisFrame) ui.Toggle(0);
                    if (keys.digit2Key.wasPressedThisFrame) ui.Toggle(1);
                    if (keys.digit3Key.wasPressedThisFrame) ui.Toggle(2);
                    if (keys.digit4Key.wasPressedThisFrame) ui.Toggle(3);
                    if (keys.digit5Key.wasPressedThisFrame) ui.Toggle(4);
                    if (keys.digit6Key.wasPressedThisFrame) ui.Toggle(5);
                    if (keys.nKey.wasPressedThisFrame) ui.Toggle(FrontierView.Layers.Length);
                }
            }
            var mouse = Mouse.current;
            if (mouse != null && locked)
            {
                k.turn += mouse.delta.ReadValue() * MouseTurn * GameSettings.MouseTurn;
                k.attack |= mouse.leftButton.wasPressedThisFrame;
                k.draw |= mouse.leftButton.isPressed;
                k.guard |= mouse.rightButton.isPressed;
                k.look |= mouse.middleButton.wasPressedThisFrame;
                float wheel = mouse.scroll.y.ReadValue();
                if (Mathf.Abs(wheel) > 0.01f) k.piece = k.swap = wheel < 0f ? 1 : -1;
            }
            var pad = Gamepad.current;
            if (pad != null)
            {
                var stick = pad.leftStick.ReadValue();
                k.move += stick;
                k.stroll |= stick.magnitude > 0.1f && stick.magnitude < 0.6f;
                k.turn += pad.rightStick.ReadValue() * new Vector2(150f, 90f) * Time.deltaTime;
                k.sprint |= pad.leftStickButton.isPressed || pad.rightShoulder.isPressed;
                k.jump |= pad.buttonSouth.wasPressedThisFrame;
                k.hold |= pad.buttonSouth.isPressed;
                k.use |= pad.buttonNorth.wasPressedThisFrame;
                k.attack |= pad.buttonWest.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame;
                k.draw |= pad.buttonWest.isPressed || pad.rightTrigger.isPressed;
                k.guard |= !camp.Building && pad.leftTrigger.isPressed;
                k.dodge |= pad.buttonEast.wasPressedThisFrame;
                k.look |= pad.rightStickButton.wasPressedThisFrame;
                k.map |= pad.selectButton.wasPressedThisFrame;
                if (camp.Building)
                {
                    if (pad.dpad.up.wasPressedThisFrame) k.piece = 1;
                    if (pad.dpad.down.wasPressedThisFrame) k.piece = -1;
                    if (pad.dpad.right.wasPressedThisFrame) k.matter = 1;
                    k.rotate |= pad.leftShoulder.wasPressedThisFrame;
                    k.remove |= pad.leftTrigger.wasPressedThisFrame;
                    k.build |= pad.dpad.left.wasPressedThisFrame;
                    if (pad.buttonNorth.wasPressedThisFrame) { k.tune = true; k.use = false; }
                }
                else if (!camp.SheetOpen && !ui.MapOpen && talkingTo == null)
                {
                    k.craft |= pad.dpad.up.wasPressedThisFrame;
                    k.build |= pad.dpad.right.wasPressedThisFrame;
                    k.orders |= pad.dpad.left.wasPressedThisFrame;
                    k.phone |= !mobile.Open && pad.dpad.down.wasPressedThisFrame;
                    if (pad.leftShoulder.wasPressedThisFrame) { k.swap = 1; k.tune = true; }
                    k.skip |= pad.buttonWest.wasPressedThisFrame;
                }
            }
            if (touch != null)
            {
                float push = touch.Move.magnitude;
                k.move += touch.Move;
                k.stroll |= push > 0.1f && push < 0.6f;
                k.turn += touch.Turn;
                k.sprint |= touch.Sprint;
                k.jump |= jump.Pressed;
                k.hold |= jump.Held;
                k.use |= touch.Use.Pressed;
                k.attack |= attack.Pressed;
                k.draw |= attack.Held;
                k.guard |= shield.Held;
                k.map |= chart.Pressed || ui.MapTapped;
                k.craft |= bag.Pressed;
                k.build |= build.Pressed;
                k.orders |= command.Pressed;
                k.phone |= ringer.Pressed;
                if (swap.Pressed) { k.swap = 1; k.tune = true; }
                k.skip |= attack.Pressed;
                if (planning[0].Pressed) k.piece = 1;
                if (planning[1].Pressed) k.matter = 1;
                k.rotate |= planning[2].Pressed;
                k.remove |= planning[3].Pressed;
                k.tune |= planning[4].Pressed;
            }
            // Without a keyboard: the guard, and the button to use something
            if (k.guard && k.use && !camp.Building && !camp.Driving && player.actor.drilled) { k.arms = true; k.use = false; }
            else if (k.guard && k.use && bout.On && player.actor.Grip == Grip.None && player.actor.style != Style.Plain) { k.kick = true; k.use = false; }
            k.move = Vector2.ClampMagnitude(k.move, 1f);
            return k;
        }

        void Explore(Keys keys, float dt)
        {
            // In a bout the button that jumps rolls out of the way instead, and nobody flies off.
            if (Embattled) { keys.dodge |= keys.jump; keys.jump = keys.hold = false; }
            if (escape.Held) { keys.move = Vector2.zero; keys.sprint = keys.dodge = keys.attack = keys.kick = keys.draw = false; }
            if (escape.Chased) { keys.sprint = escape.Sprints(keys.sprint && keys.move.sqrMagnitude > 0.04f, dt); keys.dodge &= escape.Rolls; }
            float a = (orbit + aslant) * Mathf.Deg2Rad;
            var wish = new Wish
            {
                way = new Vector2(keys.move.x * Mathf.Cos(a) + keys.move.y * Mathf.Sin(a), keys.move.y * Mathf.Cos(a) - keys.move.x * Mathf.Sin(a)),
                sprint = keys.sprint, stroll = keys.stroll, jump = keys.jump, holdJump = keys.hold
            };
            if (player.actor.Attacking && !player.airborne) wish.way *= 0.25f;
            if (planet.AtHome) player.at = OutsideHut(player.at);
            if (keys.style) camp.Learn();
            keys.kick &= player.actor.Grip == Grip.None && player.actor.style != Style.Plain;
            if (keys.attack || keys.kick) kicks = keys.kick && !keys.attack;
            blowWish = keys.attack || keys.kick ? 0.30f : blowWish - dt;
            if (blowWish > 0f && !bout.On && !player.swimming && !player.actor.Attacking) camp.Ready();
            // Nobody talks to people past a blade.
            player.actor.Wield(talkingTo != null || story.Holds || mobile.Open ? null : camp.InHand);
            Hear();
            Fence(keys, ref wish, dt);
            player.Tick(wish, dt);
            if (!wish.face.HasValue && wish.way.sqrMagnitude < 0.01f && !player.airborne && !player.swimming)
            {
                float goal = keys.attack || player.actor.Attacking ? orbit : talkingTo != null ? Angle(Flat(player.at), Flat(talkingTo.actor.ground)) : player.heading;
                player.heading = Mathf.MoveTowardsAngle(player.heading, goal, (talkingTo != null ? 240f : 720f) * dt);
            }

            var body = player.actor;
            float loud = GameSettings.Master * GameSettings.Effects;
            if (Strikes()) { effects.pitch = UnityEngine.Random.Range(0.9f, 1.15f); effects.PlayOneShot(body.Burning ? sweep : swing, 0.5f * loud); }
            Recoils();
            if (body.Struck && !bout.On)
            {
                bool lion = escape.Struck(camp.ArmReach);
                var animal = lion ? null : animals.Struck(player.at, player.heading, camp.ArmReach);
                if (lion) { }
                else if (camp.Struck()) { effects.PlayOneShot(smash, 0.8f * loud); shake = 0.7f; }
                else if (animal != null) Hit(animal);
                shake = Mathf.Max(shake, 0.18f);
            }
            if (body.Stepped)
            {
                effects.PlayOneShot(step, Mathf.Lerp(0.12f, 0.30f, player.Pace / 9f) * loud);
                left = !left;
                if (player.at.y - planet.Height(player.at.x, player.at.z) < 0.05f && (soil.snow > 0.4f || soil.sand > 0.3f || player.at.y - Planet.SeaLevel(player.at.x, player.at.z) < 3f))
                    prints.Add(new Vector3(player.at.x, 0f, player.at.z), player.heading, left, 0.9f, planet.Height);
            }
            if (player.Jumped) effects.PlayOneShot(step, 0.28f * loud);
            if (player.Landed) { effects.PlayOneShot(step, 0.5f * loud); shake = Mathf.Max(shake, body.squash * 0.6f); }
            if (player.Splashed) { effects.PlayOneShot(splash, 0.6f * loud); }
            pack.Tick(dt);
            bout.Tick(dt, view);
            Learn(dt);
            shake = Mathf.Max(shake, bout.TakeJolt());
        }

        static float Angle(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;

        /// <summary>The station's three modules, as boxes: left, right, near, far.</summary>
        static readonly Vector4[] Walls =
        {
            new Vector4(-4.6f, 4.6f, -1.85f, 1.85f), new Vector4(-0.4f, 2.8f, -6.8f, 0f), new Vector4(-4.75f, -2.05f, 0f, 4.9f)
        };

        static Vector3 OutsideHut(Vector3 p)
        {
            foreach (var w in Walls)
            {
                float x0 = Hut.x + w.x - 0.3f, x1 = Hut.x + w.y + 0.3f, z0 = Hut.z + w.z - 0.3f, z1 = Hut.z + w.w + 0.3f;
                if (p.x <= x0 || p.x >= x1 || p.z <= z0 || p.z >= z1 || p.y > Terra.HomeLevel + 4.2f) continue;
                float a = p.x - x0, b = x1 - p.x, c = p.z - z0, d = z1 - p.z, least = Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d));
                if (least == a) p.x = x0; else if (least == b) p.x = x1; else if (least == c) p.z = z0; else p.z = z1;
            }
            return p;
        }

        /// <summary>With a wall right behind it the camera has no room to back away and sits on the very spot it looks at. Then it keeps to the other way.</summary>
        static Quaternion Towards(Vector3 way, Quaternion other) => way.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(way, Vector3.up) : other;

        void Look(float dt)
        {
            float blend;
            Vector3 focus, wanted;
            float angle;
            shake = Mathf.MoveTowards(shake, 0f, dt * 2.2f);
            var held = story.Shot;
            if (held.HasValue)
            {
                var shot = held.Value;
                // The story cuts from shot to shot.
                bool cut = (shot.eye - eye).magnitude > 1.2f || escape.Shot.HasValue;
                eye = shot.eye;
                focusAt = cut ? shot.focus : Vector3.Lerp(focusAt, shot.focus, 1f - Mathf.Exp(-dt * 5f));
                float jolt = GameSettings.ReducedMotion ? 0f : shake * 1.4f;
                view.transform.SetPositionAndRotation(eye, Towards(focusAt - eye, view.transform.rotation) * Quaternion.Euler(Mathf.Sin(Time.time * 71f) * jolt, Mathf.Sin(Time.time * 57f) * jolt, escape.Roll));
                view.fieldOfView = shot.angle;
                placed = false;
                return;
            }
            float fast = Mathf.InverseLerp(5f, 24f, player.Pace), size = player.actor.Body.Height / 1.85f;
            if (talkingTo != null)
            {
                // Over the player's shoulder, with the face of whoever is speaking in the light.
                focus = player.actor.ground + new Vector3(0f, 1.38f, 0f);
                var them = talkingTo.actor.ground + new Vector3(0f, 1.42f, 0f);
                var line = (them - focus).normalized;
                var side = Vector3.Cross(Vector3.up, line);
                focus = Vector3.Lerp(focus, them, 0.75f);
                wanted = player.actor.ground + new Vector3(0f, 1.72f, 0f) - line * 1.55f + side * 0.85f;
                blend = 1f - Mathf.Exp(-dt * 4f);
                angle = 36f;
            }
            else if (camp.Driving)
            {
                focus = player.at + new Vector3(0f, 1.9f, 0f);
                reach = Mathf.Lerp(reach, 8.2f + fast * 2f, 1f - Mathf.Exp(-dt * 3f));
                wanted = focus - Quaternion.Euler(Mathf.Max(tilt, 2f), orbit, 0f) * new Vector3(0f, 0f, reach);
                blend = 1f - Mathf.Exp(-dt * 26f);
                angle = Mathf.Lerp(52f, 64f, fast);
            }
            else
            {
                focus = player.actor.ground + new Vector3(0f, (player.swimming ? 0.55f : 1.42f) * size, 0f);
                shoulder = Mathf.Lerp(shoulder, bout.Locked ? 0.72f : 0.35f, 1f - Mathf.Exp(-dt * 4f));
                reach = Mathf.Lerp(reach, (player.airborne && player.actor.thrust > 0f ? 5.6f : bout.On ? 4.9f : 4.4f) * size + fast * 2.4f, 1f - Mathf.Exp(-dt * 3f));
                var turn = Quaternion.Euler(tilt, orbit, 0f);
                wanted = focus - turn * new Vector3(-shoulder * size, 0f, reach);
                focus += turn * new Vector3(shoulder * size, 0f, 0f);
                blend = 1f - Mathf.Exp(-dt * 26f);
                angle = Mathf.Lerp(50f, 66f, fast);
                if (!GameSettings.ReducedMotion) angle -= 7f * bout.Close;
            }
            if (talkingTo == null) wanted = camp.town.Clear(focus, life.Around(wanted, 0.45f));
            // Between the hills: come closer rather than sink into the snow.
            float under = Mathf.Max(planet.Height(wanted.x, wanted.z), Planet.SeaLevel(wanted.x, wanted.z)) + 0.35f;
            if (wanted.y < under) wanted.y = under;

            if (!placed) { blend = 1f; focusAt = focus; }
            if (talkingTo == null && placed)
            {
                // Turning is immediate; only the distance and the following are eased.
                eye += focus - focusAt;
                focusAt = focus;
            }
            else focusAt = Vector3.Lerp(focusAt, focus, blend);
            eye = Vector3.Lerp(eye, wanted, blend);
            var towards = Towards(focusAt - eye, talkingTo != null ? view.transform.rotation : Quaternion.Euler(tilt, orbit, 0f));
            if (shake > 0f) towards *= Quaternion.Euler(Mathf.Sin(Time.time * 71f) * shake, Mathf.Sin(Time.time * 57f) * shake, 0f);
            view.transform.SetPositionAndRotation(eye, placed && talkingTo != null ? Quaternion.Slerp(view.transform.rotation, towards, blend) : towards);
            view.fieldOfView = Mathf.Lerp(view.fieldOfView, angle, placed ? 1f - Mathf.Exp(-dt * (6f + 26f * bout.Close)) : 1f);
            placed = true;
        }

        void PushWeather(float dt)
        {
            // Calm nights, since the storm that brought them here has blown itself out. Until the next one.
            float storm = tale.Storm;
            bool inside = camp.town.Covered(player.at);
            sky.Blizzard = storm;
            Rains(dt, inside);
            windOffset += new Vector3(-3.2f, -0.9f, 1.1f) * (dt * (1f + 4.5f * storm));
            float flicker = 1f + 0.05f * Mathf.Sin(Time.time * 11f) + 0.04f * Mathf.Sin(Time.time * 23f);
            lanternLight.intensity = 3.2f * flicker;
            suitLight.transform.position = player.actor.ground + new Vector3(0f, 1.75f, 0f) + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(0f, 0f, 0.8f);
            suitLight.intensity = 0.95f * (1f - sky.Day);
            suitLight.range = 4.5f;
            Vector3 lamp = lantern.position + new Vector3(0f, 0.25f, 0f);
            float strength = planet.AtHome ? 1f : 0f;
            // The ground knows one lamp: the lantern, or James's when he is nearer.
            if (story.James.actor.gameObject.activeSelf && (story.James.at - player.at).sqrMagnitude < (lamp - player.at).sqrMagnitude || !planet.AtHome)
            {
                lamp = story.James.actor.ground + new Vector3(0f, 1.05f, 0f);
                strength = story.James.actor.gameObject.activeSelf ? 0.8f * (1f - sky.Day * 0.8f) : 0f;
            }
            Shader.SetGlobalVector(LampId, new Vector4(lamp.x, lamp.y, lamp.z, 13f));
            Shader.SetGlobalVector(LampColourId, new Vector4(1f, 0.56f, 0.24f, 0f) * (1.15f * flicker * strength));
            Shader.SetGlobalVector(WindId, windOffset);
            Shader.SetGlobalVector(StormId, new Vector4(Mathf.Lerp(0.10f, 1f, storm), Mathf.Max(1f - sky.Day, storm), Mathf.Lerp(0.12f, inside ? 0.15f : 0.45f, storm) * soil.snow, 0f));
            flakes.gameObject.SetActive(soil.snow > 0.55f && (sky.Day < 0.6f || storm > 0.05f) && !(inside && storm > 0.05f));
            bool veiled = storm > 0.05f && !inside;
            veils.gameObject.SetActive(planet.AtHome && !(storm > 0.05f && inside) || veiled);
            veils.transform.position = veiled ? player.at : new Vector3(0f, Terra.HomeLevel, 0f);
            windSource.volume = (0.12f + 0.10f * soil.snow + 0.55f * storm * (inside || camp.Driving ? 0.45f : 1f) + 0.25f * Mathf.InverseLerp(8f, 27f, player.Pace)) * GameSettings.Master * GameSettings.Effects;
            windSource.pitch = 0.95f + 0.25f * Mathf.InverseLerp(5f, 27f, player.Pace);
        }

        // ------------------------------------------------------------ signs and the map

        void Signs(float dt)
        {
            var north = planet.NorthIn(player.at);
            float? goal = null;
            string distance = "";
            if (story.Now == JamesMeeting.Stage.Meeting || story.Now == JamesMeeting.Stage.Waiting)
            {
                var there = story.Now == JamesMeeting.Stage.Waiting ? Flat(story.James.at) : JamesMeeting.Spot;
                float metres;
                if (planet.AtHome) { goal = Angle(Flat(player.at), there); metres = (there - Flat(player.at)).magnitude; }
                else { goal = planet.TowardsHome(player.at); metres = (float)planet.FromHome(player.at); }
                distance = metres < 1000f ? $"JAMES  {metres:0} m" : $"JAMES  {metres / 1000f:0.0} km";
            }
            else if ((tale.Mark ?? escape.Mark).HasValue)
            {
                var (there, name) = (tale.Mark ?? escape.Mark).Value;
                goal = Angle(Flat(player.at), Flat(there));
                float metres = (there - player.at).magnitude;
                distance = metres < 1000f ? $"{name}  {metres:0} m" : $"{name}  {metres / 1000f:0.0} km";
            }
            ui.Compass(orbit, north, goal, distance);
            ui.Fuel(player.fuel, player.airborne && player.actor.thrust > 0f);

            if ((signAt -= dt) <= 0f)
            {
                signAt = 0.5f;
                var (latitude, longitude) = planet.PlaceOf(player.at);
                bool wet = player.swimming || soil.height < -1.5f;
                string land = WorldPlaces.Continent(latitude, longitude), name = wet ? WorldPlaces.Sea(latitude, longitude) : land, region = wet ? null : WorldPlaces.Region(latitude, longitude);
                var sight = camp.town.Sights.At(player.at)?.sight;
                ui.Hour(PlanetSky.Hour(longitude));
                Yawn(PlanetSky.Hour(longitude));
                ui.Sign(sight != null ? sight.name : region ?? name, $"{WorldPlaces.Degrees(latitude, longitude)}     {Mathf.Max(soil.height, 0f) + player.Above:0} m     {sky.Warmth:0} \u00b0C");
                continent = name;
                if (!wet) Tunes(land);
                if (!wet && !player.airborne && !save.station.continents.Contains(land))
                {
                    save.station.continents.Add(land);
                    if (land != Here) { tidings.Enqueue(($"CONTINENT {save.station.continents.Count} OF 7", land)); Snapshot(); }
                }
                if (sight != null) Reached(sight);
                else if (region != null) Reached(region);
                if (escape.Quiet) tidingAt = 3f;
                else if (tidings.Count > 0 && !ui.Noticing && (tidingAt -= 0.5f) <= 0f) { var (small, big) = tidings.Dequeue(); ui.Notice(small, big.ToUpperInvariant(), 5f); tidingAt = 5.5f; }
                else if (tidings.Count == 0) tidingAt = 0f;
                if (ui.MapOpen) Chart();
                Gather(false);
            }
            // Hours of walking are worth keeping even when the power goes out.
            if (!player.airborne && !player.swimming && talkingTo == null && !story.Holds && (autosaved += dt) > GameSettings.AutosaveEvery) { autosaved = 0f; if (Snapshot() != null) Autosaving.Show(GetComponent<UIDocument>()); }
        }

        void ToggleMap()
        {
            if (ui.MapOpen) { ui.Map(false, ""); return; }
            Chart();
        }

        /// <summary>From Chapter II on Africa has songs of its own. At sea the ones of the last shore play on.</summary>
        void Tunes(string land)
        {
            bool african = land == "Africa" && save.chapter >= 2;
            var audio = AudioDirector.Instance;
            if (audio == null || african == savanna) return;
            savanna = african;
            if (!african) { audio.Unhaunt(); return; }
            var songs = new AudioClip[4];
            for (int i = 0; i < songs.Length; i++) songs[i] = Resources.Load<AudioClip>("Music/Africa_" + (i + 1));
            audio.Haunt(Array.FindAll(songs, s => s != null), audio.Level);
        }
        bool savanna;

        IEnumerator Leave()
        {
            leaving = true;
            Snapshot();
            AudioDirector.Instance?.Play(Cue.Back);
            for (; fade < 1f; fade = Mathf.MoveTowards(fade, 1f, Time.unscaledDeltaTime / 0.5f)) yield return null;
            yield return SceneManager.LoadSceneAsync(menuScene);
        }
    }
}
