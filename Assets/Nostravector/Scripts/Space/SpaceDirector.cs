using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Space, from Chapter III on. The wanderer flies the ship they own between the worlds of a system, jumps to the next one, and lands in its
    /// stations, where ships and goods change hands, or on its worlds. This part begins it, reads the keys and keeps the save. How a ship
    /// flies is in SpaceFlight.cs, fights in SpaceBattle.cs, landing on a world in SpaceAshore.cs, landing in a station and walking about in
    /// it in SpaceDock.cs, and what is bought and sold there in SpaceDesk.cs.
    /// </summary>
    public partial class SpaceDirector : MonoBehaviour
    {
        /// <summary>The name of the scene, which is also where a save says they are.</summary>
        public const string Here = "Space";
        /// <summary>Tools > Nostravector > Preview space. Nothing of it is saved.</summary>
        public const string Preview = "Nostravector.SpacePreview";
        /// <summary>They set out from Earth, so they begin beside it and not where they were last time.</summary>
        public static bool FromEarth;

        [SerializeField] Camera view;
        [SerializeField] Light key;
        [SerializeField] SpeciesCatalog catalog;
        [SerializeField] string menuScene = "MainMenu";

        enum Doing { Flies, Docks, Walks, Leaves, Jumps, Lands, Ashore, Rises, Delves, Gone }
        Doing doing = Doing.Flies;

        ExpeditionSave save;
        SpaceSave space;
        Hangar hangar;
        Heavens heavens;
        SpaceView ui;
        PauseMenu pause;
        TouchPad touch;
        TouchPad.Button fire, boost, brake, chart, launch, sack, builds, command;
        TouchPad.Button[] planning = Array.Empty<TouchPad.Button>();
        bool real, leaving, locked;
        float black = 1f, autosaved;
        AudioSource engine;
        // Several, because the pitch of one belongs to everything it still plays: a shot would change the voice of an explosion
        readonly AudioSource[] effects = new AudioSource[8];
        int nextEffect;
        AudioClip bolt, smash, thud, warp, beep, motor, step, swing;

        /// <summary>Where the middle of the scene is.</summary>
        double3 here;

        /// <summary>
        /// The game of somebody who only looks at it, on its way up from the Earth: a preview goes on in space with its own story, and never with the one that is
        /// saved. FrontierDirector.Visiting is the way back down.
        /// </summary>
        public static ExpeditionSave Visiting;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void NobodyVisits() => Visiting = null;
        bool visiting;

        void Start()
        {
            save = Visiting ?? SaveSystem.Load();
            visiting = Visiting != null;
            Visiting = null;
#if UNITY_EDITOR
            bool rehearsal = UnityEditor.SessionState.GetBool(Preview, false);
            UnityEditor.SessionState.EraseBool(Preview);
            bool footage = UnityEditor.SessionState.GetBool(Footage, false);
            UnityEditor.SessionState.EraseBool(Footage);
            string mountain = UnityEditor.SessionState.GetString(MountainAt, "");
            UnityEditor.SessionState.EraseString(MountainAt);
            string toured = UnityEditor.SessionState.GetString(DecksOf, "");
            UnityEditor.SessionState.EraseString(DecksOf);
            string stormy = UnityEditor.SessionState.GetString(StormAt, "");
            UnityEditor.SessionState.EraseString(StormAt);
            rehearsal |= footage || stormy.Length > 0 || mountain.Length > 0 || toured.Length > 0;
#else
            bool rehearsal = false;
#endif
            real = save != null && !rehearsal && !visiting;
            save ??= new ExpeditionSave();
            save.belongings ??= new Belongings();
            save.station ??= new StationProgress();
            save.space ??= new SpaceSave();
            save.growth ??= new Growth();
            save.standing ??= new Standing();
            // Whoever shot their way out of the hold before there was a file on them has met them
            if (save.station != null && save.station.holdCleared) save.station.Meets("spawn");
            Reborn.Tidy(save);
            save.phone ??= new Handset();
            save.works ??= new Works();
            save.guild ??= new Guild();
            save.residents ??= new List<Resident>();
            save.outlands ??= new List<Outland>();
            if (rehearsal) { save.space = new SpaceSave { credits = 1500000, cells = 25, taught = true, rockets = 12 }; save.station.nightmare = true; }
            // A preview begins before the end of the Nostra, however far their own game is
            if (rehearsal && save.station.nostraLost)
            {
                var was = save.station;
                was.nostraLost = was.betrayed = was.landfall = was.timeSkip = was.woken = was.archMet = was.archShown = was.jewelGiven = false;
                was.nameless = 0; save.chapter = 3;
            }
            space = save.space;
            hangar = new Hangar(save);
            OpensDiplomacy();
            if (Galaxy.Get(space.system) == null) space.system = "sol";

#if UNITY_EDITOR
            var watch = System.Diagnostics.Stopwatch.StartNew();
#endif
            Mobile.Fit(GetComponent<UIDocument>(), true);
            var root = GetComponent<UIDocument>().rootVisualElement;
            Era.Held = save.chapter == 4 && save.station.timeSkip && save.station.nameless == 0;
            Era.Dress(root, save);
            ui = new SpaceView(root);
            OpenFolk(root);
            ui.Earth = folk;
            pause = new PauseMenu(root, Snapshot, folk.Refocus, () => { if (!leaving) StartCoroutine(Quit()); }, OpenChart, OpenPhone, OpenGuild, OpenHome, OpenOrders,
                new ResidentDesk { catalog = catalog, save = () => save, where = r => lives.Words(r, DateTime.UtcNow), sent = SendsIn, changed = Altered }, OpenDiplomacy, raised: Raised) { Preview = !real };
            if (Mobile.On)
            {
                touch = new TouchPad(root, "Left thumb: up and down for the engines, sideways to roll.  Right thumb steers.");
                fire = touch.Add("FIRE", "pad__attack", true);
                boost = touch.Add("PULSE", "pad__jump", true);
                brake = touch.Add("BRAKE", "pad__guard");
                chart = touch.Add("GALAXY", "pad__map");
                launch = touch.Add("ROCKET", "pad__special");
                sack = touch.Add("BAG", "pad__bag");
                builds = touch.Add("BUILD", "pad__build");
                command = touch.Add("ORDERS", "pad__orders");
                planning = new[] { touch.Add("PIECE", "pad__plan"), touch.Add("MATERIAL", "pad__plan"), touch.Add("TURN", "pad__plan"), touch.Add("REMOVE", "pad__plan"), touch.Add("GROUP", "pad__plan") };
                foreach (var (button, style) in planning.Zip(new[] { "piece", "matter", "turn", "away", "group" }, (b, n) => (b, n))) button.element.AddToClassList("pad__plan--" + style);
            }
            ui.Picked = Points;
            ui.Shut = () => { if (ui.MapOpen) CloseMap(); else ui.Back(); };

            for (int i = 0; i < effects.Length; i++) effects[i] = gameObject.AddComponent<AudioSource>();
            engine = gameObject.AddComponent<AudioSource>();
            engine.loop = true; engine.clip = Sounds.Engine(); engine.volume = 0f; engine.Play();
            bolt = Sounds.Flash(); smash = Sounds.Smash(); thud = Sounds.Thud(); warp = Sounds.Warp(); beep = Sounds.Beep(); motor = Sounds.Motor(); step = Sounds.Beep();
            swing = Sounds.Swing(); blast = Sounds.Blast(); zap = Sounds.Zap(); ping = Sounds.Ping();
            blasts = Blasts.Begin(transform);
            OpenPockets(root);
            Lamps();
            Eye();
            view.farClipPlane = 90000f;
            view.nearClipPlane = 0.25f;

            key.intensity = Sunlight;
            HomeWorld.Turn(save.works?.clock ?? 0.0);
#if UNITY_EDITOR
            if (footage) Cast();
            else if (stormy.Length > 0) Weather(stormy);
#endif
#if UNITY_EDITOR
            if (mountain.Length > 0) { Rehearses(mountain); return; }
            if (toured.Length > 0) { ShowsDecks(toured); return; }
#endif
            if (Far_ && (real || visiting)) { Comes_far(); return; }
            if (save.station.walkOut && (real || visiting)) { Begins_five(); return; }
            if (Owed_()) return;
            if (Climbing && (real || visiting)) { Lands_carax(); return; }
            if (Besieging && (real || visiting)) { if (save.station.ulmiraSeen) Comes_up(); else { Arrive(false); StartCoroutine(Opens_siege()); } return; }
            if (InHouse) { InHouse = false; if (real || visiting) { ComesIn(); return; } }
            if (Below) { Below = false; if (real) { ComesDown(); return; } }
            if (ToWake) Lies();
            int slept = space.aboard;
            Recalls();
            bool gate = FromGate && !space.docked && Tamez_World;
            FromGate = false;
            Arrive(space.docked);
            if (gate) Emerges();
            if (slept > 0) StartCoroutine(WakesAboard(slept, "back"));
            else if (back != null && back.at == Below_ + Hallowed_ && Open_) StartCoroutine(Wakes_keep(back));
            else if (back != null && back.at.StartsWith(Below_) && back.at != Below_ + Hallowed_) StartCoroutine(Wakes_below(back));
            if (real) { save.place = new Place { scene = Here }; save.chapter = Mathf.Max(save.chapter, 3); space.landed = false; Snapshot(); }
            AudioDirector.Instance?.FadeMusic(0.72f, 3f);
            // Once the two years are over: 2 Years Later, Darkness in the Cosmos, Is There More Out There, and You Changed, So Has the Galaxy
            if (Awake4) AudioDirector.Instance?.Join(new[] { 1, 2, 3, 4 }.Select(n => Resources.Load<AudioClip>("Music/Cosmos_" + n)).ToArray());
            if (Seeks && !save.station.mountain) StartCoroutine(Tells());
            else if (real && !witnessed && !save.station.charon) StartCoroutine(Bids(5f));
            if (real || visiting) Resumes_();
#if UNITY_EDITOR
            Debug.Log($"Space: ready after {watch.ElapsedMilliseconds} ms");
#endif
        }

        void Sound(AudioClip clip, float loud, float pitch = 1f)
        {
            var from = effects[nextEffect = (nextEffect + 1) % effects.Length];
            from.pitch = pitch;
            from.PlayOneShot(clip, loud * GameSettings.Master * GameSettings.Effects);
        }

        /// <summary>For the slots of the pause menu, and whenever something has changed.</summary>
        ExpeditionSave Snapshot()
        {
            if (!real || pause?.Loading == true || doing == Doing.Gone) return null;
            // While they are on their way back to where they were it is still called what it was called
            if (back == null || doing is Doing.Flies or Doing.Walks or Doing.Ashore) save.location = cave != null ? cave.nest ? Outpost.Name : cave.camp ? heavens.bodies.Find(q => q.world.id == cave.bastion.world)?.world.name ?? cave.bastion.name : cave.aboard ? Cygnus.Name : cave.deep ? "Research station" : cave.house ? "New London" : Tower ? "Carax" : cave.hold || cave.pinnacle ? "Ulmira I" : "Olympus Mons, Mars" : decks != null ? $"Aboard the {Ship.name}" : doing == Doing.Walks || space.docked ? heavens.station.name : space.ground.Any && on != null ? on.world.name : heavens.system.name;
            Notes_();
            SaveSystem.Write(save);
            return save;
        }

        void OnApplicationPause(bool away) { if (away && ui != null && !leaving) Snapshot(); }
        /// <summary>The window is closed, or Play is stopped: up to the last moment, and not to the last time it was written by itself.</summary>
        void OnApplicationQuit() => OnApplicationPause(GameSettings.Autosaves);
        void OnDisable() { Time.timeScale = 1f; Hold(false); Closes(); }

        IEnumerator Quit()
        {
            leaving = true;
            Snapshot();
            AudioDirector.Instance?.Play(Cue.Back);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.unscaledDeltaTime / 0.5f)) { ui.Black = black; yield return null; }
            yield return SceneManager.LoadSceneAsync(menuScene);
        }

        /// <summary>Into another scene, with the save as it is now. "returns" when they come back to the very spot they stand on.</summary>
        IEnumerator To(string scene, bool returns = false)
        {
            leaving = true;
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.unscaledDeltaTime / 1.1f)) { ui.Black = black; yield return null; }
            doing = Doing.Gone;
            if (!returns) Forgets_();
            if (real) SaveSystem.Write(save);
            yield return SceneManager.LoadSceneAsync(scene);
        }

        // ------------------------------------------------------------ the keys

        struct Keys
        {
            public Vector2 turn;
            public Vector2 move;
            public float push, roll;
            public bool pulse, fire, fired, use, map, back, sprint, up, down, choose, brake, rocket, pick, jump, hold, guard, start, arms, kick, style;
            /// <summary>The same keys as in Chapters I and II: the bag, building, orders, alignment, phone, guild, home, a dodge and a stroll.</summary>
            public bool craft, build, orders, align, phone, guild, home, make, dodge, stroll, state;
            /// <summary>The radio of the ship: the next station, and the next programme on it.</summary>
            public bool tune, skip;
            /// <summary>One of the orders by its number, 1 to share with a companion and -1 to threaten them, and the next thing to hold or the one before.</summary>
            public int order, deed, swap;
            /// <summary>While something is built: the next piece or the one before, the next material, turning it, and taking down what they look at.</summary>
            public int piece, matter;
            public bool rotate, remove, copy;
        }

        Keys Read(float dt)
        {
            var k = new Keys();
            var keys = Keymap.Current;
            if (keys != null)
            {
                bool Down(UnityEngine.InputSystem.Controls.KeyControl c) => c.isPressed;
                bool Hit(UnityEngine.InputSystem.Controls.KeyControl c) => c.wasPressedThisFrame;
                k.push = (Down(keys.wKey) ? 1f : 0f) - (Down(keys.sKey) ? 1f : 0f);
                k.roll = (Down(keys.aKey) ? 1f : 0f) - (Down(keys.dKey) ? 1f : 0f);
                k.move = new Vector2((Down(keys.dKey) || Down(keys.rightArrowKey) ? 1f : 0f) - (Down(keys.aKey) || Down(keys.leftArrowKey) ? 1f : 0f), (Down(keys.wKey) || Down(keys.upArrowKey) ? 1f : 0f) - (Down(keys.sKey) || Down(keys.downArrowKey) ? 1f : 0f));
                k.turn += new Vector2((Down(keys.rightArrowKey) ? 1f : 0f) - (Down(keys.leftArrowKey) ? 1f : 0f), (Down(keys.upArrowKey) ? 1f : 0f) - (Down(keys.downArrowKey) ? 1f : 0f)) * (60f * dt);
                k.pulse = k.sprint = Down(keys.leftShiftKey) || Down(keys.rightShiftKey);
                k.fire = Down(keys.fKey); k.fired = Hit(keys.fKey);
                k.brake = Down(keys.xKey);
                k.rocket = k.rotate = Hit(keys.rKey); k.pick = Hit(keys.tKey); k.matter = k.pick ? 1 : 0; k.remove = Hit(keys.xKey);
                k.piece = (Hit(keys.digit2Key) ? 1 : 0) - (Hit(keys.digit1Key) ? 1 : 0);
                k.tune = Hit(keys.qKey); k.skip = Hit(keys.nKey);
                k.swap = k.tune ? 1 : 0;
                k.craft = Hit(keys.cKey) || Hit(keys.iKey) || Hit(keys.tabKey);
                k.build = Hit(keys.bKey); k.orders = Hit(keys.gKey); k.align = Hit(keys.lKey); k.phone = Hit(keys.pKey); k.guild = Hit(keys.uKey); k.home = Hit(keys.hKey); k.make = Hit(keys.jKey); k.state = Hit(keys.oKey);
                k.arms = Hit(keys.zKey); k.kick = k.arms || Hit(keys.kKey); k.style = Hit(keys.yKey);
                k.dodge = Hit(keys.vKey); k.stroll = Down(keys.leftCtrlKey) || Down(keys.rightCtrlKey);
                k.order = Hit(keys.digit1Key) ? 1 : Hit(keys.digit2Key) ? 2 : Hit(keys.digit3Key) ? 3 : Hit(keys.digit4Key) ? 4 : Hit(keys.digit5Key) ? 5 : 0;
                k.deed = (Hit(keys.digit6Key) ? 1 : 0) - (Hit(keys.digit7Key) ? 1 : 0);
                k.jump = Hit(keys.spaceKey); k.hold = Down(keys.spaceKey);
                k.use = Hit(keys.eKey);
                k.map = Hit(keys.mKey);
                k.back = Hit(keys.escapeKey);
                k.up = Hit(keys.upArrowKey) || Hit(keys.wKey); k.down = Hit(keys.downArrowKey) || Hit(keys.sKey);
                k.choose = Hit(keys.enterKey) || Hit(keys.numpadEnterKey) || Hit(keys.eKey);
            }
            var mouse = Mouse.current;
            if (mouse != null && locked)
            {
                k.turn += mouse.delta.ReadValue() * 0.09f * GameSettings.MouseTurn;
                k.fire |= mouse.leftButton.isPressed; k.fired |= mouse.leftButton.wasPressedThisFrame;
                k.guard |= mouse.rightButton.isPressed;
                k.rocket |= mouse.rightButton.wasPressedThisFrame; k.pick |= mouse.middleButton.wasPressedThisFrame; k.copy |= mouse.middleButton.wasPressedThisFrame;
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > 0.01f) k.swap = k.piece = wheel < 0f ? 1 : -1;
            }
            var pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 left = pad.leftStick.ReadValue(), right = pad.rightStick.ReadValue();
                k.push += pad.rightTrigger.ReadValue() - pad.leftTrigger.ReadValue() + (doing == Doing.Flies ? 0f : left.y);
                k.move += left;
                // In flight the left stick steers, as in every other ship; on foot the right one looks about.
                k.turn += (doing == Doing.Flies ? left + right * 0.6f : right * 2f) * (62f * dt);
                k.roll += (pad.leftShoulder.isPressed ? 1f : 0f) - (pad.rightShoulder.isPressed ? 1f : 0f);
                k.jump |= pad.buttonSouth.wasPressedThisFrame; k.hold |= pad.buttonSouth.isPressed;
                if (doing == Doing.Flies) { k.rocket |= pad.dpad.up.wasPressedThisFrame; k.pick |= pad.rightStickButton.wasPressedThisFrame; }
                k.pulse |= pad.buttonSouth.isPressed; k.sprint |= pad.leftStickButton.isPressed || pad.rightShoulder.isPressed;
                k.fire |= pad.buttonWest.isPressed; k.fired |= pad.buttonWest.wasPressedThisFrame;
                k.brake |= pad.leftStickButton.isPressed;
                k.use |= pad.buttonNorth.wasPressedThisFrame;
                k.map |= pad.selectButton.wasPressedThisFrame;
                k.back |= pad.buttonEast.wasPressedThisFrame || pad.startButton.wasPressedThisFrame;
                k.start = pad.startButton.wasPressedThisFrame;
                if (doing == Doing.Flies) { k.tune |= pad.dpad.right.wasPressedThisFrame; k.skip |= pad.dpad.left.wasPressedThisFrame; k.phone |= pad.dpad.down.wasPressedThisFrame; }
                else if (Building)
                {
                    k.piece += (pad.dpad.up.wasPressedThisFrame ? 1 : 0) - (pad.dpad.down.wasPressedThisFrame ? 1 : 0);
                    if (pad.dpad.right.wasPressedThisFrame) k.matter = 1;
                    k.rotate |= pad.leftShoulder.wasPressedThisFrame; k.remove |= pad.leftTrigger.wasPressedThisFrame;
                    k.build |= pad.dpad.left.wasPressedThisFrame; k.fired |= pad.rightTrigger.wasPressedThisFrame;
                    k.copy |= pad.rightStickButton.wasPressedThisFrame;
                    if (pad.buttonNorth.wasPressedThisFrame) { k.tune = true; k.use = false; }
                }
                else if (!bout.On)
                {
                    k.craft |= pad.dpad.up.wasPressedThisFrame; k.build |= pad.dpad.right.wasPressedThisFrame; k.orders |= pad.dpad.left.wasPressedThisFrame; k.phone |= pad.dpad.down.wasPressedThisFrame;
                    if (pad.leftShoulder.wasPressedThisFrame) { k.swap = 1; k.tune = true; }
                    k.skip |= Driving && pad.buttonWest.wasPressedThisFrame;
                    k.stroll |= left.magnitude > 0.1f && left.magnitude < 0.6f;
                }
                if (bout.On)
                {
                    // In a fight the buttons do what they do on Earth
                    k.jump |= pad.buttonEast.wasPressedThisFrame; k.guard |= pad.leftTrigger.isPressed || pad.leftShoulder.isPressed;
                    k.fire |= pad.rightTrigger.isPressed; k.fired |= pad.rightTrigger.wasPressedThisFrame;
                    k.pick |= pad.rightStickButton.wasPressedThisFrame; if (pad.dpad.right.wasPressedThisFrame) k.swap = 1;
                }
                k.up |= pad.dpad.up.wasPressedThisFrame; k.down |= pad.dpad.down.wasPressedThisFrame;
                k.choose |= pad.buttonSouth.wasPressedThisFrame;
            }
            if (touch != null)
            {
                k.move += touch.Move; k.push += touch.Move.y; k.roll -= touch.Move.x;
                k.turn += touch.Turn * 0.6f;
                k.pulse |= boost.Held; k.sprint |= touch.Sprint;
                k.fire |= fire.Held; k.fired |= fire.Pressed; k.brake |= brake.Held; k.guard |= brake.Held;
                k.use |= touch.Use.Pressed; k.map |= chart.Pressed; k.back |= touch.Menu.Pressed;
                k.jump |= boost.Pressed; k.hold |= boost.Held; k.rocket |= launch.Pressed;
                k.craft |= sack.Pressed; k.build |= builds.Pressed; k.orders |= command.Pressed;
                if (planning[0].Pressed) k.piece = 1;
                if (planning[1].Pressed) k.matter = 1;
                k.rotate |= planning[2].Pressed; k.remove |= planning[3].Pressed; k.tune |= planning[4].Pressed;
            }
            // Without a keyboard: the guard, and the button to use something
            if (walker != null && walker.drilled && doing != Doing.Flies && !Building && !Driving)
            {
                if (pad != null) k.guard |= pad.leftTrigger.isPressed;
                if (k.guard && k.use) { k.arms = true; k.use = k.choose = false; }
            }
            else if (walker != null && bout.On && walker.Grip == Grip.None && walker.style != Style.Plain && k.guard && k.use) { k.kick = true; k.use = k.choose = false; }
            k.push = Mathf.Clamp(k.push, -1f, 1f); k.roll = Mathf.Clamp(k.roll, -1f, 1f);
            k.move = Vector2.ClampMagnitude(k.move, 1f);
            return k;
        }

        void Hold(bool on)
        {
            on &= Application.isFocused;
            if (on == locked && (UnityEngine.Cursor.lockState == CursorLockMode.Locked) == on) return;
            locked = on;
            UnityEngine.Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
            UnityEngine.Cursor.visible = !on;
        }

        // ------------------------------------------------------------ every frame

        void LateUpdate()
        {
            if (doing == Doing.Gone) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            bout.Breathe(dt);
            float even = dt;
            if (bout.On && !(doing is Doing.Walks or Doing.Ashore)) bout.Stop(null);
            if (!pause.Open && doing is Doing.Walks or Doing.Ashore) { dt *= bout.Tempo; me.at = feet; me.heading = facing; ambush.Tick(dt); }
            Tracks_(even);
            bool paused = pause.Open || pause.JustChanged, open = ui.SheetOpen || ui.MapOpen || ui.PlanOpen, talks = talkingTo != null || attends || Time.unscaledTime - hushed < 0.15f;
            Thumbs();
            touch?.Tick(!paused && !open && !talks && !Pocketed && (doing is Doing.Flies or Doing.Walks or Doing.Ashore));
            var keys = Read(dt);
#if UNITY_EDITOR || REHEARSAL
            if (films) keys = Acts();
#endif
            // On a board there are only the ways to steer it
            if (race != null) keys = new Keys { move = keys.move, push = keys.push, sprint = keys.sprint, hold = keys.hold, use = keys.use, back = keys.back, up = keys.up, down = keys.down, choose = keys.choose };
            else if (Pockets(keys, !paused && !leaving && !open && !talks && !bout.On)) keys = default;
            if (paused || leaving) keys = default;
            else if (ui.SheetOpen)
            {
                if (keys.up) ui.Step(-1);
                if (keys.down) ui.Step(1);
                if (keys.back) ui.Back();
                else if (keys.choose) ui.Choose();
                keys = default;
            }
            else if (ui.PlanOpen)
            {
                // Once more for the map of the galaxy
                if (keys.map) { ui.Unroll(false); OpenMap(); }
                else if (keys.back || keys.use) ui.Unroll(false);
                keys = default;
            }
            else if (ui.MapOpen)
            {
                if (keys.up || keys.down) Next(keys.down ? 1 : -1);
                if (keys.back || keys.map) CloseMap();
                else if (keys.choose) Set();
                keys = default;
            }
            // The conversation has the keys: up, down, Enter and Esc
            else if (talks) keys = default;
            else if (bout.On)
            {
                if (keys.start || Keymap.Current?.escapeKey.wasPressedThisFrame == true || touch?.Menu.Pressed == true) { pause.Show(); keys = default; }
                keys.use = false;
            }
            else if (keys.back && Building) { camping.Cancel(); keys = default; }
            else if (keys.back) { pause.Show(); keys = default; }
            else if (keys.map && doing is Doing.Flies or Doing.Walks or Doing.Ashore) { if (decks != null || InPrecincts) ui.Unroll(true); else if (doing == Doing.Ashore) Unfolds(); else OpenMap(); keys = default; }
            Hold(!Mobile.On && !paused && !talks && !Pocketed && !ui.SheetOpen && !ui.MapOpen && !ui.PlanOpen && doing is Doing.Flies or Doing.Walks or Doing.Ashore && !leaving && !Mobile.On);

            if (!leaving && !dozes && doing is Doing.Flies or Doing.Walks or Doing.Ashore) black = Mathf.MoveTowards(black, 0f, dt / 1.2f);
            if (shade_.HasValue) black = shade_.Value;
            ui.Black = black;
            if (doing == Doing.Flies) Fly(keys, dt);
            else if (doing == Doing.Walks) Walk(keys, dt);
            else if (doing == Doing.Ashore) Stroll(keys, dt);
            Towns();
            Hermits();
            Bunkers();
            Manors();
            Flagship();
            Courts(dt);
            Cities(dt);
            Homes(dt);
            Weathers(paused ? 0f : dt);
            heavens.Tick(here, key, inside != null, dt);
            Daylight();
            Lamplight();
            Lamplit_();
            Rampages(paused ? 0f : dt);
            Shots(dt);
            Seen(even);
            Whereabouts(dt);
            Charts_();
            Carried(keys, even);
            ui.Tick(dt);
            pause.Tick();
#if UNITY_EDITOR || REHEARSAL
            Frames();
#endif
            if (!leaving) Notes_(Time.unscaledTime);
            if (real && !leaving && (autosaved += Time.deltaTime) > GameSettings.AutosaveEvery && doing is Doing.Flies or Doing.Walks or Doing.Ashore) { autosaved = 0f; Snapshot(); Autosaving.Show(GetComponent<UIDocument>()); }
        }

        /// <summary>What the buttons on the glass of a phone say: in flight one thing, in a fight another.</summary>
        void Thumbs()
        {
            if (touch == null) return;
            int now = bout.On ? 1 : Building ? 2 : Driving ? 3 : doing is Doing.Walks or Doing.Ashore ? 4 : 0;
            if (now == thumbs) return;
            thumbs = now;
            static void On(TouchPad.Button b, bool on) => b.element.EnableInClassList("is-on", on);
            fire.Text = now switch { 1 => "STRIKE", 2 => "PLACE", 3 => "SKIP", 4 => "ATTACK", _ => "FIRE" };
            boost.Text = now switch { 0 => "PULSE", 1 => "DODGE", _ => "JUMP" };
            brake.Text = now == 0 ? "BRAKE" : "GUARD";
            builds.Text = now == 2 ? "DONE" : "BUILD";
            On(launch, now == 0); On(sack, now != 1); On(builds, now is 2 or 4); On(command, now is 0 or 4); On(brake, now is 0 or 1 or 4); On(boost, now != 3);
            foreach (var b in planning) On(b, now == 2);
        }
        int thumbs = -1;

        string Goal => WithHim(Main_);
        string Main_
        {
            get
            {
                if (bout.On) return null;
                if (Awake4) return Awake_;
                if (sealed_) return Lost_;
                if (decks != null) return moored == Mooring.Space ? "Look around the ship, or take the helm" : "Look around the ship, take the helm, or leave by the ramp";
                string errand = Errand;
                // Close to him, and in his mountain, nothing else is in the way
                if (errand != null && (cave != null || hermit != null || court != null || reactor != null || !space.parcel.Any)) return errand;
                if (space.parcel.Any)
                {
                    if (Galaxy.Get(space.parcel.to) is StarSystem to) return to.id == space.system ? $"Hand in the parcel at {SpaceStation.Of(to).name}" : $"Take the parcel to {to.name}";
                }
                if (lair == Lair.Fights) return $"Break the pirates of {heavens.den.station.name}";
                return space.visited.Count == 0 ? $"Land at {heavens.ports[0].station.name}" : doing == Doing.Flies && space.visited.Count < 2 ? "Open the galaxy map and jump to another system" : null;
            }
        }

        // ------------------------------------------------------------ the map

        StarSystem pointed;

        void OpenMap()
        {
            ui.Map(true, heavens.system);
            warned_ = false;
            hangar.Open = ToCarax ? Pinnacle.Next : "";
            ui.Conquest(Mascar_.InSpace ? Mascar_.fallen : null, Mascar_.InSpace ? Mascar_.system : "", Taunts.LevelFor(save, 3));
            Points(ToCarax && heavens.system.id != Pinnacle.Next && Galaxy.Get(Pinnacle.Next) is StarSystem hole ? hole : ToHold && heavens.system.id != Gaol.System_ && Galaxy.Get(Gaol.System_) is StarSystem core ? core : ToPalace && heavens.system.id != Alphinos.System_ && Galaxy.Get(Alphinos.System_) is StarSystem steca ? steca : ToUlmira && Galaxy.Get(Pinnacle.System_) is StarSystem needle ? needle : ToManor && heavens.system.id != Tamez.System_ && Galaxy.Get(Tamez.System_) is StarSystem rim_ ? rim_ : ToInformant && heavens.system.id != "malana" && (!ToSilas || heavens.system.id == "sol") ? Galaxy.Get("malana") : ToSilas && Hollow == null ? Galaxy.Sol : space.parcel.Any && Galaxy.Get(space.parcel.to) is StarSystem to && to.galaxy == heavens.system.galaxy ? to : heavens.system);
            if (pointed != heavens.system) ui.Choose(pointed);
            Sound(beep, 0.25f);
        }

        /// <summary>From star to star without a mouse: the nearest first.</summary>
        void Next(int by)
        {
            var near = new List<StarSystem>(Galaxy.Near(heavens.system, 60));
            int at = near.IndexOf(pointed);
            var to = near[(at + by + near.Count) % near.Count];
            ui.Choose(to);
            before = null;
            Points(to);
        }

        void CloseMap() { ui.Map(false); Sound(beep, 0.2f, 0.8f); }

        void Points(StarSystem to)
        {
            pointed = to;
            var s = SpaceStation.Of(to);
            int far = Galaxy.Distance(heavens.system, to);
            bool lost = Mascar_.InSpace && Mascar_.fallen.Contains(to.id);
            string text = $"{(lost ? "The Imperium of Orion Mascar  \u00b7  conquered" : s.Flies)}\n{to.starType}  \u00b7  {to.worlds.Length} worlds\n\n{s.name}\n{s.trade}  \u00b7  {s.Wealth}  \u00b7  {s.mood}\nPays {Percent(s.gives)} for goods, asks {Percent(s.asks)} for warp cells";
            if (to != heavens.system) text += $"\n\n{far:N0} light years  \u00b7  {hangar.Cells(far)} of your {space.cells} warp cells";
            if (Mascar_.InSpace && Mascar_.system == to.id) text += $"\n\nORION MASCAR IS HERE  \u00b7  LV {Taunts.LevelFor(save, 3)}\n{(to == heavens.system ? "He is held here while you stay" : $"He takes it in {Mathf.CeilToInt(Mascar_.next)} s, unless you go there")}";
            text += $"\n{to.worlds.Count(w => w.kind != "station" && !w.minor)} stations" + (SpaceStation.Den(to) == null ? "" : space.cleared.Contains(to.id) ? "  \u00b7  its pirates have given up" : "  \u00b7  pirates have one of them");
            if (space.visited.Contains(to.id)) text += "\nYou have been there";
            var ours = save.residents.Where(r => lives.Port(r, DateTime.UtcNow)?.system == to).Select(r => Speech.Name(r.look.callsign)).ToList();
            foreach (var one in save.station.risen) if (one.hunts && Reborn.System(one) == to) text += $"\n{one.name.ToUpperInvariant()} IS HERE  \u00b7  {Reborn.Spot(one)}  \u00b7  LV {one.level}";
            if (ours.Count > 0) text += $"\n{(ours.Count > 5 ? $"{ours.Count} of your residents have" : string.Join(", ", ours) + (ours.Count == 1 ? " has" : " have"))} a base there";
            string keys = Mobile.On ? "Tap the star again to jump" : "Enter or click it again to jump.  M closes the map";
            ui.Info(to.name, text, hangar.Jumps(to) ?? (doing == Doing.Flies || Adrift ? keys : "Take off first, then jump"));
            if (Time.unscaledTime - pointedAt < 0.6f && before == to) Set();
            before = to;
            pointedAt = Time.unscaledTime;
        }
        StarSystem before;
        float pointedAt = -9f;

        static string Percent(float of) { int p = Mathf.RoundToInt((of - 1f) * 100f); return p == 0 ? "the usual price" : p > 0 ? $"{p}% more than usual" : $"{-p}% less than usual"; }

        /// <summary>The course is set, if she can go there.</summary>
        void Set()
        {
            if (pointed == null || !(doing == Doing.Flies || Adrift) || leaving) return;
            if (!(pointed != heavens.system && hangar.Jumps(pointed) != null) && Warned_to(pointed)) return;
            if (Only_Carax(pointed)) return;
            if (hangar.Jumps(pointed) is string no) { ui.Info(pointed.name, no, "Choose another star"); Sound(thud, 0.4f); return; }
            ui.Map(false);
            StartCoroutine(Adrift ? Unboards(true, pointed) : Jump(pointed));
        }
    }
}
