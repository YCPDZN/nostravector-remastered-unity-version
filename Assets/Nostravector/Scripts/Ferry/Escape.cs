using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The way out of Antarctica, and what comes after it, from the morning after the dream on: James lends his rover, the player
    /// drives to the Ross Sea ferry, James shows what he is, Croxian Mascar steps off the ship, and the wanderer gets away with a wound
    /// they carry as far as Africa. This part keeps track of the story. The pier is in Pier.cs, the crossing in Voyage.cs, Chapter II begins in Farm.cs and ends in Flight.cs.
    /// Except for the captain's and those in Birth.cs, words and voices are from the browser game. Whatever has no recording in Resources/Ferry is only written.
    /// </summary>
    public partial class Escape : MonoBehaviour
    {
        static readonly string[] Rover =
        {
            "I want to get out of Antarctica. You can take my rover to the nearest ferry. It\u2019s about a kilometre away. I parked it next to the teleporter.",
            "And Antarctica is only the beginning. Once we reach the ferry, I mean to keep going. Out past this planet entirely. I want to see the Sol System with my own eyes: the red dust of Mars, the frozen seas of Europa, Saturn and its rings through the window of a ship. Ice and snow have been my whole world for too long."
        };

        /// <summary>While this is set a scene holds the camera.</summary>
        public (Vector3 eye, Vector3 focus, float angle)? Shot { get; private set; }
        /// <summary>Degrees by which the camera is tilted.</summary>
        public float Roll { get; private set; }
        /// <summary>A scene moves the player's body, and nobody else does.</summary>
        public bool Mine { get; private set; }
        /// <summary>Croxian Mascar is after them.</summary>
        public bool Chased { get; private set; }
        /// <summary>No music but what this brings along.</summary>
        public bool Quiet { get; private set; }
        /// <summary>For the camera: how hard something just hit. It is told once.</summary>
        public float TakeJolt() { float j = jolt; jolt = 0f; return j; }
        float jolt;

        public event Action Changed;
        /// <summary>Lays the scene against another place on Earth and puts the player there.</summary>
        public Action<double, double> Carry;
        /// <summary>Turns the camera to look this way, in degrees.</summary>
        public Action<float> Face;
        /// <summary>News that waits its turn.</summary>
        public Action<string, string> Tell;

        Planet planet;
        PlanetLife life;
        JamesMeeting james;
        Party party;
        FrontierView ui;
        Camp camp;
        Settlement town;
        Explorer player;
        ExpeditionSave save;
        SpeciesCatalog catalog;
        Action<AudioClip, float> sound;

        SightView ferry, harbour, london;
        Ship ship;
        Croxian crox;
        Brennan silas;
        Blood blood, spray;
        AudioSource voice, score, hum, ring;
        Volume eyes;
        ColorAdjustments grade;
        DepthOfField soft;
        AudioClip horn, bang, thud, splash, heart, cough, gasp, step;
        Coroutine playing;
        /// <summary>This scene is seen to its end: nothing skips it.</summary>
        bool whole;
        bool skipped, speaking, drove, real;
        /// <summary>Whoever skips a scene they watch again has seen enough of it.</summary>
        bool stopped;
        string speaker;
        /// <summary>The player can do as they like in this frame, so time may run against them.</summary>
        bool hands;
        float dayNow, heartRate, heartLoud, nextBeat, beat;

        StationProgress Told => save.station;

        public static Escape Begin(Planet planet, PlanetLife life, JamesMeeting james, Party party, FrontierView ui, Camp camp, Explorer player, ExpeditionSave save, bool real, SpeciesCatalog catalog, AudioClip step, Action<AudioClip, float> sound)
        {
            var e = new GameObject("The way out").AddComponent<Escape>();
            e.planet = planet; e.life = life; e.james = james; e.party = party; e.ui = ui; e.camp = camp; e.town = camp.town; e.player = player; e.save = save; e.real = real; e.catalog = catalog; e.step = step; e.sound = sound;
            e.ship = e.town.Ship;
            e.ferry = e.town.Sights.All.Find(v => v.sight.id == "ferry");
            e.harbour = e.town.Sights.All.Find(v => v.sight.id == AdNostra.Id);
            e.farm = e.town.Sights.All.Find(v => v.sight.id == "farm");
            e.london = e.town.Sights.All.Find(v => v.sight.id == "london");
            e.graves = e.town.Sights.All.Find(v => v.sight.id == Churchyard.Id);
            e.blood = Blood.Begin(p => Mathf.Max(e.planet.Height(p.x, p.z), Planet.SeaLevel(p.x, p.z), e.town.Top(p.x, p.z, p.y + 0.3f)));
            e.blood.transform.SetParent(e.transform, false);
            e.spray = Blood.Begin(p => Planet.SeaLevel(p.x, p.z) - 0.1f, true);
            e.spray.transform.SetParent(e.transform, false);
            e.voice = e.Source(false); e.score = e.Source(true); e.hum = e.Source(true); e.ring = e.Source(true);
            e.ring.clip = Sounds.Ringing();
            e.hum.clip = Sounds.Waves();
            e.horn = Sounds.Horn(); e.bang = Sounds.Gunshot(); e.thud = Sounds.Thud(); e.splash = Sounds.Splash(); e.heart = Sounds.Heart(); e.cough = Sounds.Gasp(true); e.gasp = Sounds.Gasp(false);
            james.Other = () => e.Shot;

            // Whoever was out in the world before there was a ferry stays free to go anywhere.
            var told = e.Told;
            if (!told.landed && !told.roamer && !told.escaped && told.continents.Exists(c => c != "Antarctica")) told.roamer = true;
            planet.Moved += e.Shift;
            // Loaded in the middle of the crossing: it begins again.
            if (told.escaped && !told.landed) e.playing = e.StartCoroutine(e.Voyage());
            return e;
        }

        AudioSource Source(bool loop)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            return s;
        }

        void OnDestroy() { if (eyes != null && eyes.profile != null) Destroy(eyes.profile); }

        void Shift(Func<Vector3, Vector3> move)
        {
            crox?.Shift(move);
            silas?.Shift(move);
            lions?.Shift(move);
            hawthorne?.Shift(move);
            malia?.Shift(move);
            duel?.Shift(move);
            neighbours?.Shift(move);
            brawl?.Shift(move);
            if (sailing) course = move(course);
            blood.transform.position = move(blood.transform.position);
        }

        // ------------------------------------------------------------ what to do next

        public string Goal
        {
            get
            {
                if (VengefulGoal is string revenge) return revenge;
                if (GraveGoal is string grave) return grave;
                if (AffairGoal is string affair) return affair;
                if (!Told.dreamt) return null;
                if (Told.landed) return FarmGoal;
                if (Chased) return sail < 1f ? "Run to the second berth" : "Get aboard the ferry";
                if (pushing) return "Push James into the water";
                if (Told.pushed) return "Get aboard the ferry";
                if (!Told.rover) return Reachable ? "Speak to James Brown" : "Return to the research station with James";
                if (Told.terminal) return "Walk out onto the pier with James";
                return drove || camp.Driving ? "Drive to the Ross Sea ferry" : "Take James\u2019s rover by the teleporter";
            }
        }

        /// <summary>Whether somebody could drive to the ferry from here. A wanderer with the whole world open may be on another continent.</summary>
        bool Reachable
        {
            get
            {
                var p = planet.PlaceOf(player.at);
                return Unity.Mathematics.math.dot(Terra.Direction(p.latitude, p.longitude), ferry.sight.Direction) > 0.9996;   // a degree and a half
            }
        }

        public string Offer =>
            Avenging ? null : GraveOffer is string speaks ? speaks : AffairOffer is string affair ? affair :
            pushing ? (Flat(james.James.at) - Flat(player.at)).magnitude < 2.4f ? "Push James into the water" : null
            : Told.landed ? FarmOffer
            : playing == null && Told.dreamt && !Told.rover && !Told.pushed && Reachable && james.Close ? "Speak to James Brown" : null;

        public void Use()
        {
            if (pushing) { if (Offer != null) pushed = true; return; }
            if (GraveOffer != null) { playing = StartCoroutine(AtHisSide()); return; }
            if (AffairOffer != null) { AffairUse(); return; }
            if (Told.landed) { FarmUse(); return; }
            if (Offer == null) return;
            james.Tell(Rover, "Ferry/Rover_", () =>
            {
                Told.rover = true;
                ParkRover();
                ui.Notice("JAMES\u2019S ROVER  \u00b7  BY THE TELEPORTER", "TAKE IT TO THE FERRY", 6f);
                Changed?.Invoke();
            });
        }

        /// <summary>Where the compass points.</summary>
        public (Vector3 at, string name)? Mark
        {
            get
            {
                if (VengefulMark is (Vector3 at, string name) revenge) return revenge;
                if (GraveMark.HasValue) return GraveMark;
                if (AffairMark.HasValue) return AffairMark;
                if (Told.landed) return FarmMark;
                if (!Told.dreamt || Told.escaped) return null;
                if (Chased) return (sail < 1f ? Pier(Harbours.Jetty, Harbours.Deck, 34f) : ship.Scene(new Vector3(-8f, Ship.Deck, Ship.Gate)), "FERRY");
                if (pushing) return (james.James.at, "JAMES");
                if (!Told.rover && !Told.pushed) return james.Close || !Reachable ? ((Vector3, string)?)null : (james.James.at, "JAMES");
                var pier = Pier(0f, 0f, 6f);
                if (!Told.pushed && !drove && !camp.Driving && Nearest() is Rover r && (r.at - player.at).magnitude < Mathf.Min(400f, (pier - player.at).magnitude)) return (r.at, "ROVER");
                return (pier, "FERRY");
            }
        }

        Rover Nearest()
        {
            Rover best = null;
            foreach (var r in town.Rovers) if (best == null || (r.at - player.at).sqrMagnitude < (best.at - player.at).sqrMagnitude) best = r;
            return best;
        }

        /// <summary>Beside the nearest teleporter that belongs to the player or the station, where there is room for it.</summary>
        void ParkRover()
        {
            Vector3 pad = player.at;
            float least = float.PositiveInfinity;
            foreach (var v in town.Sites)
                foreach (var p in v.site.pieces)
                {
                    if (p.kind != "teleporter" || v.site.owner.Length > 0 && !(planet.AtHome && v.site.id == v.site.owner)) continue;
                    float far = (v.Scene(p) - player.at).magnitude;
                    if (far < least) { least = far; pad = v.Scene(p); }
                }
            var to = Flat(ferry.at) - Flat(pad);
            float ahead = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
            foreach (float away in new[] { 5f, 6.5f, 8.5f, 11f, 15f, 20f })
                for (int i = 0; i < 12; i++)
                {
                    float a = (ahead + (i % 2 == 0 ? 1f : -1f) * (i + 1) / 2 * 30f) * Mathf.Deg2Rad;
                    var p = pad + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * away;
                    p.y = planet.Height(p.x, p.z);
                    if (p.y < Planet.SeaLevel(p.x, p.z) + 0.3f || (p - player.at).magnitude < 2.8f || town.Built(p) || InHut(p)) continue;
                    var clear = life.Around(town.Around(p, 2.2f), 1.8f);
                    if ((Flat(clear) - Flat(p)).sqrMagnitude > 0.01f) continue;
                    float steep = Mathf.Max(Mathf.Abs(planet.Height(p.x + 2f, p.z) - planet.Height(p.x - 2f, p.z)), Mathf.Abs(planet.Height(p.x, p.z + 2f) - planet.Height(p.x, p.z - 2f)));
                    if (steep > 1.4f) continue;
                    town.Park(p, ahead);
                    return;
                }
            town.Park(player.at + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(0f, 0f, 5f), ahead);
        }

        /// <summary>The research station itself is not one of the settlement's houses.</summary>
        bool InHut(Vector3 p) => planet.AtHome && p.x > -3f && p.x < 13f && p.z > -32f && p.z < -13f;

        // ------------------------------------------------------------ every frame

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Smooth(float u) => Mathf.SmoothStep(0f, 1f, u);
        static float Part(float t, float from, float to) => Mathf.Clamp01((t - from) / (to - from));

        /// <param name="free">The player can do as they like.</param>
        public void Tick(float dt, bool free, float day)
        {
            dayNow = day;
            hands = free;
            if (camp.Driving && Told.rover && !drove) { drove = true; if (!Told.terminal) ui.Notice("THE FERRY IS ABOUT A KILOMETRE AWAY", "DRIVE TO THE FERRY", 5f); }
            Moor();
            ship.Tick(dt, day);
            ClimbOut(dt);
            if (Told.dreamt && !Told.escaped && ferry.root != null && playing == null && free)
            {
                var q = Harbours.Local(ferry, player.at);
                if (!Told.terminal && Told.rover && new Vector2(q.x, q.z).magnitude < 75f) { Told.terminal = true; Changed?.Invoke(); }
                bool foot = !camp.Driving && !player.airborne && !player.swimming;
                if (foot && !Told.pushed && james.Now == JamesMeeting.Stage.Together && q.z > 7f && q.z < 70f && q.x > -4.2f && q.x < 19f && q.y > -0.6f) playing = StartCoroutine(Betrayal());
                else if (foot && Told.pushed && q.z > -4f && q.z < 70f && q.x > -8f && q.x < 19f) { playing = StartCoroutine(Arrival(!Unmet)); Unmet = false; }
            }
            if (Chased) Chase(dt);
            if (Told.landed) FarmTick(dt, free);
            VengefulTick(dt, free);
            GraveTick();
            AffairTick(dt, free);
            Act(dt);
            blood.Tick(dt);
            spray.Tick(dt);
            if (score.isPlaying) score.volume = 0.42f * scoreLevel * GameSettings.Master * GameSettings.Music;
            scoreLevel = Mathf.MoveTowards(scoreLevel, scoreTo, dt / 1.8f);
            if (score.isPlaying && scoreLevel <= 0f && scoreTo <= 0f) score.Stop();
            beat = Mathf.MoveTowards(beat, 0f, dt * 4.5f);
            if (heartRate > 0f && (nextBeat -= dt) <= 0f) { nextBeat = 1f / heartRate; beat = 1f; sound(heart, heartLoud); }
        }
        float scoreLevel, scoreTo;

        /// <summary>Where the ferry lies while nobody sails it: at the pier, on its way round to the second berth, or at the pier of Ad-Nostra.</summary>
        void Moor()
        {
            if (sailing) return;
            // She plies between the two, and waits wherever the wanderer is.
            bool cape = Told.escaped && (!Told.landed || Off(harbour) < Off(ferry));
            var there = cape ? harbour : ferry;
            bool on = there.root != null && there.root.gameObject.activeSelf;
            if (ship.gameObject.activeSelf != on) ship.gameObject.SetActive(on);
            if (!on) return;
            if (cape) { Lay(AdNostra.Scene(harbour, AdNostra.Berth.x, AdNostra.Berth.y, AdNostra.Berth.z), AdNostra.Heading(harbour, -1f, 0f)); ship.Tied = true; ship.pace = 0f; ship.swell = 0.08f; return; }
            var (x, z) = Round(sail);
            Lay(Pier(12f + x, Harbours.Sea, 44f + z), Harbours.Heading(ferry, 0f, 1f));
            if (playing == null) ship.Tied = Told.landed;
        }

        /// <summary>Nobody has to swim round to the shore: at the piers of the ferry they pull themselves up.</summary>
        void ClimbOut(float dt)
        {
            if (player.swimming && !Mine && harbour.root != null && (harbour.at - player.at).sqrMagnitude < 90000f) { ClimbAshore(dt); return; }
            if (!player.swimming || Mine || ferry.root == null || (ferry.at - player.at).sqrMagnitude > 40000f) { reached = 0f; return; }
            var q = Harbours.Local(ferry, player.at);
            foreach (var (x0, x1, z1) in new[] { (-3.5f, 3.5f, 51f), (Harbours.Jetty - 2.5f, Harbours.Jetty + 2.5f, Harbours.JettyEnd) })
            {
                float x = Mathf.Clamp(q.x, x0, x1), z = Mathf.Clamp(q.z, 3f, z1);
                if (new Vector2(q.x - x, q.z - z).magnitude > 1.8f) continue;
                if ((reached += dt) < 0.7f) return;
                reached = 0f;
                player.Put(Pier(Mathf.Clamp(q.x, x0 + 0.7f, x1 - 0.7f), Harbours.Deck, Mathf.Clamp(q.z, 3.7f, z1 - 0.7f)), player.heading);
                player.actor.squash = 0.8f;
                sound(splash, 0.35f);
                return;
            }
            reached = 0f;
        }
        float reached;

        /// <summary>The same at Ad-Nostra: its two piers and the quay.</summary>
        void ClimbAshore(float dt)
        {
            var q = AdNostra.Local(harbour, player.at);
            foreach (var (x0, x1, z0, z1, up) in new[] { (AdNostra.PierEnd, AdNostra.West, -AdNostra.PierSide, AdNostra.PierSide, AdNostra.Deck), (-232f, AdNostra.West, -31f, -25f, AdNostra.Deck), (AdNostra.West, AdNostra.West + 6f, -70f, 70f, 0.06f) })
            {
                float x = Mathf.Clamp(q.x, x0, x1), z = Mathf.Clamp(q.z, z0, z1);
                if (new Vector2(q.x - x, q.z - z).magnitude > 1.8f) continue;
                if ((reached += dt) < 0.7f) return;
                reached = 0f;
                player.Put(AdNostra.Scene(harbour, Mathf.Clamp(q.x, x0 + 0.7f, x1 - 0.7f), up, Mathf.Clamp(q.z, z0 + 0.7f, z1 - 0.7f)), player.heading);
                player.actor.squash = 0.8f;
                sound(splash, 0.35f);
                return;
            }
            reached = 0f;
        }

        /// <summary>Whoever stands on it goes along.</summary>
        void Lay(Vector3 where, float turn)
        {
            bool aboard = !Mine && ship.Aboard(player.at);
            var spot = ship.Local(player.at);
            float before = ship.turn;
            ship.Put(where, turn);
            if (!aboard) return;
            var now = ship.Scene(spot);
            if ((now - player.at).sqrMagnitude > 25f) return;
            player.actor.ground += now - player.at;
            player.at = now;
            player.heading += turn - before;
        }

        /// <summary>A preview begins at the pier without having met him (Frontier/Rehearsal.cs).</summary>
        public static bool Unmet;
        Vector3 Pier(float x, float y, float z) => Harbours.Scene(ferry, x, y, z);

        // ------------------------------------------------------------ words

        IEnumerator Say(string who, string text, string file, float pause = 0.7f)
        {
            var clip = Resources.Load<AudioClip>(file.StartsWith("/") ? file.Substring(1) : "Ferry/" + file);
            float length = clip != null ? clip.length : text.Length * 0.058f + 1.1f, rate = Mathf.Clamp(length * 0.82f / text.Length, 0.012f, 0.055f);
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            speaking = true;
            speaker = who;
            var face = FaceOf(who);
            if (face != null) face.Speak(voice, text, length);
            ui.Speak(who);
            yield return null;
            // The first press shows all the words while the voice goes on, and the second goes on to the next line
            bool whole_ = false;
            for (float t = 0f; t < length + pause; t += Time.deltaTime)
            {
                if (Skipping()) break;
                if (Onward()) { if (whole_ || t >= text.Length * rate) break; whole_ = true; }
                ui.Type(text, whole_ ? text.Length : (int)(t / rate));
                yield return null;
            }
            voice.Stop();
            if (face != null) face.Hush();
            speaking = false;
            yield return null;
        }

        /// <summary>Whose lips move to a line. Null for the suit and the narrator.</summary>
        WandererBody FaceOf(string who)
        {
            var actor = Extra(who) is PrologueActor extra && extra != null ? extra : who == "JAMES BROWN" ? james.James.actor : who == "CROXIAN MASCAR" || who == "???" && introducing ? (crox != null ? crox.Body : null) : who == Captain ? captain : who == "???" || who == Mascar ? orion : who == Mother ? nico : null;
            return actor != null ? actor.Body : null;
        }

        /// <summary>Says something while the game goes on.</summary>
        void Bark(string text, string file)
        {
            var clip = Resources.Load<AudioClip>("Ferry/" + file);
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            var face = FaceOf("CROXIAN MASCAR");
            if (face != null) face.Speak(voice, text, clip != null ? clip.length : 2.5f);
            ui.Speak("CROXIAN MASCAR");
            ui.Type(text, text.Length);
            barkUntil = Time.time + (clip != null ? clip.length : 2.5f) + 0.5f;
        }
        float barkUntil;

        static bool Onward()
        {
            var keys = Keyboard.current; var mouse = Mouse.current; var pad = Gamepad.current;
            return keys != null && (keys.eKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame)
                || mouse != null && mouse.leftButton.wasPressedThisFrame || pad != null && pad.buttonSouth.wasPressedThisFrame || Mobile.Tapped;
        }

        bool Skipping()
        {
            if (whole) return false;
            var keys = Keyboard.current; var pad = Gamepad.current;
            if ((keys != null && keys.escapeKey.wasPressedThisFrame || pad != null && pad.buttonEast.wasPressedThisFrame) && SkipKey.Pressed() || ui.SkipTapped) skipped = stopped = true;
            return skipped;
        }

        /// <summary>For so long, or until it is skipped.</summary>
        IEnumerator For(float seconds, Action<float> each = null)
        {
            for (float t = 0f; t < seconds && !Skipping(); t += Time.deltaTime) { each?.Invoke(t); yield return null; }
        }

        void Film(bool on)
        {
            ui.Letterbox(on);
            ui.Skip(on && !whole);
            if (on) { skipped = false; return; }
            ui.Hush();
            Shot = null;
            Roll = 0f;
        }

        /// <summary>Closes or opens the picture, however far it is.</summary>
        IEnumerator Darken(float to, float seconds)
        {
            while (!Mathf.Approximately(dark, to)) { dark = Mathf.MoveTowards(dark, to, Time.deltaTime / Mathf.Max(seconds, 0.01f)); ui.Black = dark; yield return null; }
        }
        void Dark(float now) { dark = now; ui.Black = now; }
        float dark;

        /// <summary>The camera behind somebody's shoulder, with the other one's face in the light. A camera of 0 stands with the listener.</summary>
        void Over(PrologueActor speaker, PrologueActor listener, float side, float angle = 32f, float near = 1.15f)
        {
            Vector3 s = speaker.Head.position + new Vector3(0f, 0.03f, 0f), l = listener.Head.position;
            var line = s - l;
            line.y *= 0.4f;
            line.Normalize();
            var right = Vector3.Cross(Vector3.up, line) * side;
            float size = Mathf.Max(1f, listener.Body.Height / 1.85f);
            Shot = (l - line * near * size + right * 0.60f * size + new Vector3(0f, 0.10f, 0f), s - right * 0.10f, angle);
        }

        /// <summary>One face, from so many metres in front of it and this far to the side.</summary>
        void Close(PrologueActor who, float away, float side, float up = 0.02f, float angle = 30f)
        {
            var head = who.Head.position + new Vector3(0f, 0.05f, 0f);
            var ahead = Quaternion.Euler(0f, who.yaw, 0f) * new Vector3(side, up, 1f).normalized;
            Shot = (head + ahead * away, head - new Vector3(0f, 0.04f, 0f), angle);
        }

        // ------------------------------------------------------------ how the wanderer sees

        /// <param name="grey">0 as it is, 1 without any colour.</param>
        void See(float redness, float tunnel, float lids, float grey, float blur)
        {
            ui.Red = redness; ui.Tunnel = tunnel; ui.Lids = lids;
            if (grey <= 0f && blur <= 0f) { if (eyes != null) eyes.weight = 0f; return; }
            if (eyes == null)
            {
                eyes = gameObject.AddComponent<Volume>();
                eyes.isGlobal = true;
                eyes.priority = 60f;
                eyes.profile = ScriptableObject.CreateInstance<VolumeProfile>();
                grade = eyes.profile.Add<ColorAdjustments>();
                soft = eyes.profile.Add<DepthOfField>();
                soft.mode.Override(DepthOfFieldMode.Gaussian);
                soft.gaussianStart.Override(0f);
                soft.highQualitySampling.Override(true);
            }
            eyes.weight = 1f;
            grade.saturation.Override(-100f * grey);
            soft.active = blur > 0.02f && !PhoneGraphics.Sparing;
            soft.gaussianEnd.Override(Mathf.Lerp(60f, 1.5f, blur));
            soft.gaussianMaxRadius.Override(Mathf.Lerp(0.5f, 1.5f, blur));
        }
        void SeeClearly() => See(0f, 0f, 0f, 0f, 0f);

        // ------------------------------------------------------------ the wound

        Vector3 wound;
        float bleeding;

        /// <summary>The left side, under the ribs. Has to be called while they stand upright.</summary>
        void Wounded()
        {
            var body = player.actor;
            float size = body.Body.Height / 1.85f;
            var chest = body.Bone("Chest");
            var hips = body.Bone("Hips");
            var at = Vector3.Lerp(hips.position, chest.position, 0.55f) + body.transform.rotation * new Vector3(-0.13f, 0f, 0.11f) * size;
            wound = chest.InverseTransformPoint(at);
        }
        Vector3 WoundAt => player.actor.Bone("Chest").TransformPoint(wound);

        // ------------------------------------------------------------ whoever is on stage

        /// <summary>Everybody a scene has borrowed takes up their pose for this frame.</summary>
        void Act(float dt)
        {
            var w = player.actor;
            if (Mine)
            {
                // Only the older poses know how to fall; the newer ones know how to be hit.
                bool low = w.collapse > 0f || w.supine > 0f || w.walk > 0f && walking || w.clutch > 0f;
                float stride = w.walk;
                w.pace = low ? -1f : 0f;
                w.airborne = w.swimming = false;
                w.walk = low ? stride : 0f;
                w.Pose(dt);
            }
            if (bleeding > 0f) w.Body.Bleed(WoundAt, bleeding * w.Body.Height / 1.85f);

            if (james.Borrowed && !falling)
            {
                var j = james.James;
                bool talks = speaking && speaker == "JAMES BROWN";
                Nod(j.actor, talks);
                j.actor.raise = Mathf.MoveTowards(j.actor.raise, gun != null ? 1f : 0f, dt * 2.4f);
                j.Tick(new Wish { face = Look(j.at, player.at) }, dt);
                if (gun != null) gun.SetPositionAndRotation(j.actor.Palm, Quaternion.Euler(0f, j.actor.yaw, 0f) * Quaternion.Euler(-6f, 0f, 0f));
            }
            if (watching) silas.Watch(player.actor.ground, dt);
            if (introducing)
            {
                Nod(crox.Body, speaking);
                crox.Walk(crossing ?? crox.who.at, true, Look(crox.who.at, player.at), dt);
            }
        }
        bool walking;

        static void Nod(PrologueActor who, bool talks)
        {
            float t = Time.time;
            who.headPitch = talks ? Mathf.Sin(t * 6.2f) * 2.6f + 1f : 1.5f;
            who.headYaw = Mathf.Sin(t * 0.6f) * (talks ? 3f : 5f);
            who.hunch = 1.5f + Mathf.Sin(t * 0.8f);
        }

        /// <summary>Gives the player their body back.</summary>
        void Release()
        {
            var w = player.actor;
            Mine = walking = false;
            w.collapse = w.supine = w.hunch = w.sway = w.huddle = w.clutch = w.headPitch = w.headYaw = w.kneel = w.walk = w.lunge = 0f;
            w.leftArm.much = w.rightArm.much = 0f;
            w.stepsPerSecond = 1.5f;
            w.pace = 0f;
            bleeding = 0f;
            w.Body.Bleed(Vector3.zero, 0f);
        }
    }
}
