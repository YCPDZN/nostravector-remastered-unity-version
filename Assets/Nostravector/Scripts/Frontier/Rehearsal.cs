using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A bout to try out, from Tools > Nostravector > Preview a bout in the editor: on the ice by the station, with somebody new after every
    /// bout, and without a save. Either you fight, or the wanderer fights by themselves and you watch. Or Terra Imperia jumps the wanderer who
    /// is played, one of them or ten: they fight by themselves until a key is pressed. A built game knows nothing of it.
    /// </summary>
    public partial class FrontierDirector
    {
        partial void Trying(ref bool trial);
        /// <summary>Beside the ship at the station, with all of Chapter III done up to him.</summary>
        void Occupied()
        {
            Downpour();
            var story = save.station;
            story.khazglar = story.mountain = story.imperarch = story.nightmare = story.charon = story.charonMet = story.jamesRisen = true;
            if (!story.company.Contains("nico")) story.company.Add("nico");
            save.chapter = 3;
            save.space ??= new SpaceSave();
            save.space.landed = true;
            save.place = new Place { scene = Here, x = 1.6f, z = -9f, heading = 180f, orbit = 180f };
            StationDirector.Trial = true;
        }

        partial void Try(ref Keys keys, float dt);
        partial void Borrow();

#if UNITY_EDITOR
        /// <summary>For the editor's session: 0 for no trial, 1 to fight, 2 to watch, 3 to be jumped by one and 4 by ten; and how many there have been.</summary>
        public const string Trial = "Nostravector.Trial", Trials = "Nostravector.Trials";
        static readonly Species[] Folk = { Species.Taredesiban, Species.Erisian, Species.Human, Species.Conqrix, Species.Grek, Species.Chompy, Species.Oilkoumene, Species.Hamadalian, Species.Grob, Species.Minotaurus };
        static readonly string[] Kit = { "weapon.sword.sapphire", "weapon.naginata.diamond", "weapon.axe.metal", "weapon.scythe.ruby", "weapon.spear.emerald", "weapon.sword.metal", "hands" };
        int trying, trials;
        float idle, chance, touched = -99f;
        FoeOnTrial rival;
        /// <summary>The player's own residents who have joined Terra Imperia. They come first.</summary>
        readonly System.Collections.Generic.List<Resident> sworn = new System.Collections.Generic.List<Resident>();

        partial void Trying(ref bool trial)
        {
            trying = UnityEditor.SessionState.GetInt(Trial, 0);
            trials = UnityEditor.SessionState.GetInt(Trials, 0);
            trial = trying > 0;
        }

        /// <summary>Whoever is jumped is the wanderer who is played, with what they carry and have learnt. Only a copy: nothing goes back.</summary>
        partial void Borrow()
        {
            if (trying == Rainy) { Downpour(); return; }
            if (trying == Homely) { Downpour(); save.works.clock = PlanetSky.DaySeconds * (1.0 + 19.2 / 24.0); foreach (var (item, count) in new[] { ("wood", 200), ("stone", 200), ("cloth", 80), ("scrap", 60), ("coal", 40), ("plate", 40), ("crystal", 20), ("obsidian", 10) }) save.belongings.Add(item, count); return; }
            if (trying == Doorway) { Occupied(); return; }
            if (trying == Moored) { Beside_her(); return; }
            if (trying == Lantern) { Before_the_lantern(); return; }
            if (trying == Reaper) { At_the_pier(); return; }
            if (trying is Vengeful or Armoured or Early) { Before_his_house(trying == Armoured, trying == Early); return; }
            if (trying == Graveside) { Before_the_churchyard(); return; }
            if (trying is Ringing_ or Browns or Brown) { Before_the_farmhouse(trying); return; }
            if (trying < 3) return;
            var own = SaveSystem.Load();
            if (own == null) return;
            if (own.residents != null) sworn.AddRange(own.residents.FindAll(r => Loyalists.Drawn(r.look.species, r.personality) == Cause.Imperia));
            save.look = own.look;
            save.belongings = own.belongings ?? save.belongings;
            save.growth = own.growth ?? save.growth;
            if (Arms.IsWeapon(save.belongings.InHand)) return;
            save.belongings.Add(Kit[0], 1);
            save.belongings.Hold(Kit[0]);
        }

        /// <summary>One of them, or one after the other until there are ten.</summary>
        void Jumped(ref Keys keys, float dt)
        {
            if (ui.MapOpen || pause.Open || camp.SheetOpen || chartOf.Open || mobile.Open || talkingTo != null) { idle = 0f; return; }
            if (keys.move.sqrMagnitude > 0.04f || keys.attack || keys.guard || keys.dodge || keys.jump) touched = Time.time;
            if (!bout.On)
            {
                idle = ambush.On ? 0f : idle + dt;
                if (idle > 1.5f) { idle = 0f; ambush.Jump(trying == 3 ? 1 : Ambush.Most, sworn); }
                return;
            }
            // Whoever presses a key fights for themselves
            if (Time.time - touched < 5f) return;
            keys = default;
            if (!bout.Fighting) return;
            PrologueActor blow = null;
            foreach (var a in ambush.pack.Around) if (a.actor.Attacking && a.actor.ToHit < 0.34f && (Flat(player.at) - Flat(a.actor.ground)).magnitude < 3f && (blow == null || a.actor.ToHit < blow.ToHit)) blow = a.actor;
            Duels(ref keys, blow);
        }

        /// <summary>The number of the trial in which it rains.</summary>
        public const int Rainy = 5;
        /// <summary>And of the one in which James Brown waits behind the door of the research station.</summary>
        public const int Doorway = 6;
        /// <summary>And of the one in which they have just come down from space (Space/HomeWorld.cs).</summary>
        public const int Moored = 7;
        /// <summary>And of the one in the door of The Salt Lantern, with Daniel Brown in the corner (Ferry/Cantina.cs).</summary>
        public const int Lantern = 8;
        /// <summary>And of the one on the pier of the Ross Sea ferry, as Croxian Mascar steps off her (Ferry/Pier.cs).</summary>
        public const int Reaper = 9;
        /// <summary>And of the three on the road outside Ad-Nostra: Orion Mascar on foot, in the Mascar Frame, and on foot in the middle of Chapter III (Ferry/Vengeful.cs).</summary>
        public const int Vengeful = 10, Armoured = 11, Early = 12;
        /// <summary>And of the one outside the churchyard where Josiah Williams II stands (Ferry/Graveside.cs).</summary>
        public const int Graveside = 13;
        /// <summary>And of the three of Ferry/Affairs.cs: MC Irie rings; in front of the farmhouse with Croxian and Orion Mascar; and there with Nico alone.</summary>
        public const int Ringing_ = 14, Browns = 15, Brown = 16;
        /// <summary>And of the one with a finished home and people who sit by its fire (Crafting/ShowHome.cs).</summary>
        public const int Homely = 17;
        bool housed;

        /// <summary>Puts the home where the ground nearby is the most level, and the player before its gate.</summary>
        void Houses()
        {
            housed = true;
            Vector3 spot = player.at;
            float best = float.PositiveInfinity;
            for (int i = 0; i < 90; i++)
            {
                float r = i * 2.4f, far = 12f + i * 0.9f, low = float.PositiveInfinity, high = float.NegativeInfinity;
                var at = player.at + new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)) * far;
                for (int x = -3; x <= 5; x++)
                    for (int z = -5; z <= 2; z++)
                    {
                        float h = planet.Height(at.x + x * 3.6f, at.z + z * 4f);
                        low = Mathf.Min(low, h < planet.Sea(at.x, at.z) ? h - 50f : h); high = Mathf.Max(high, h);
                    }
                if (high - low < best) { best = high - low; spot = at; }
            }
            float top = float.NegativeInfinity;
            for (int x = -1; x <= 11; x++) for (int z = -3; z <= 5; z++) top = Mathf.Max(top, planet.Height(spot.x + x * 1.5f, spot.z + z * 1.5f));
            var v = camp.town.Found(spot, top + 0.1f, 0f);
            global::Nostravector.ShowHome.Build(p =>
            {
                // The garden follows the ground, and the bridge its pond
                var kind = Pieces.Get(p.kind);
                if (p.y < 0.1f && kind.snap == Snap.Free && (p.z < -4.5f || p.x < -1.5f || p.x > 16.5f)) { var q = v.Scene(p); p.y = planet.Height(q.x, q.z) - v.at.y; }
                v.site.pieces.Add(p);
            });
            camp.town.Redraw(v);
            var gate = v.Scene(new Vector3(3f, 0f, -24f));
            player.Put(new Vector3(gate.x, planet.Height(gate.x, gate.z), gate.z), v.turn);
            orbit = v.turn;
            // Whoever lives with the player, or somebody who might
            var own = SaveSystem.Load()?.residents;
            var people = new System.Collections.Generic.List<Resident>();
            for (int i = 0; i < 5; i++)
                people.Add(own != null && i < own.Count ? own[i] : new Resident { id = "guest" + i, personality = "Kind. Loves gardens.", level = 5, sentAtUtcTicks = System.DateTime.UtcNow.AddDays(-3).Ticks, look = new WandererLook { callsign = new[] { "Maren", "Teo", "Ilka", "Bram", "Suri" }[i], species = Folk[i * 2 % Folk.Length], gender = i % 2 == 0 ? Gender.Female : Gender.Male } });
            var fire = v.Scene(new Vector3(-4f, 0f, -9f));
            crowd.Present = _ => people.ConvertAll(r => (r, new Vector2(fire.x, fire.z) - crowd.Origin, 4f));
        }

        public const string TrialAt = Trial + "At";

        void Beside_her()
        {
            // Whoever has come down in the middle of a preview goes on with that one
            if (!visiting)
            {
                Downpour();
                var story = save.station;
                story.nostraLost = story.betrayed = story.landfall = false;
                save.chapter = 3;
            }
            save.space ??= new SpaceSave();
            save.space.landed = true;
            var m = save.space.berth = JsonUtility.FromJson<Moorage>(UnityEditor.SessionState.GetString(TrialAt, "{}"));
            save.works.clock = PlanetSky.DaySeconds * (1.0 + (180.0 - m.longitude - 25.0) / 360.0);
            save.place = new Place { scene = Here, roaming = true, latitude = m.latitude, longitude = m.longitude, heading = m.yaw };
        }

        void Before_the_lantern()
        {
            Downpour();
            var story = save.station;
            Tells_up_to(story, UpToTheFerry + "escaped landed joined called farm lions inside nico town clue ");
            save.chapter = 2;
            Stands_by(Sights.Get(AdNostra.Id), AdNostra.Spot(AdNostra.RoomDoor, 0f, AdNostra.RoomFront + 1.2f));
        }

        void At_the_pier()
        {
            Downpour();
            Tells_up_to(save.station, UpToTheFerry);
            save.chapter = 1;
            Stands_by(Sights.Get("ferry"), new Vector3(-20f, 0f, 0f));
            Escape.Unmet = true;
        }

        /// <summary>Chapter IV, or the War of Restoration in Chapter III, a stone's throw from him. Whoever has not come that far in their own game is as strong here as somebody who has.</summary>
        void Before_his_house(bool armoured, bool early)
        {
            Downpour();
            var story = save.station;
            story.orionGone = story.siegeWon = story.warCalled = story.fractured = story.jamesRisen = story.jamesBeaten = true;
            story.nameless = 99;
            story.company.Clear();
            if (!story.chosenBadly.Contains(Fate.Croxian)) story.chosenBadly.Add(Fate.Croxian);
            story.mascar.phase = armoured ? 2 : 1;
            story.solFree = story.nostraLost = story.betrayed = story.archMet = story.archShown = story.landfall = story.timeSkip = story.woken = story.jewelGiven = !early;
            save.chapter = early ? 3 : 4;
            while (save.growth.Level < (early ? 26 : 34)) save.growth.experience += 500;
            if (!Arms.IsWeapon(save.belongings.InHand)) { save.belongings.Add(Kit[0], 1); save.belongings.Hold(Kit[0]); }
            Stands_by(Sights.Get(AdNostra.Id), AdNostra.Spot(-14f, 0f, -3f));
            save.place.heading = save.place.orbit = 72f;
        }

        /// <summary>Chapter IV, with the Jewel of Archamus behind them and nobody after them.</summary>
        void Before_the_churchyard()
        {
            Downpour();
            var story = save.station;
            story.orionGone = story.josiahMet = story.josiahLight = story.irieCalled = story.irieMet = story.danielDone = story.irieBack = false;
            story.solFree = story.nostraLost = story.betrayed = story.archMet = story.archShown = story.landfall = story.timeSkip = story.woken = story.jewelGiven = true;
            story.nameless = 99;
            story.company.Clear();
            save.chapter = 4;
            while (save.growth.Level < 34) save.growth.experience += 500;
            Stands_by(Sights.Get(Churchyard.Id), new Vector3(Churchyard.Gate.x, 0f, -30f));
            save.place.heading = save.place.orbit = 0f;
        }

        /// <summary>Chapter IV, with Josiah Williams II along: in the street before The Salt Lantern when the phone rings, or in front of the farmhouse.</summary>
        void Before_the_farmhouse(int which)
        {
            Before_the_churchyard();
            var story = save.station;
            story.josiahMet = story.josiahLight = true;
            story.irieCalled = story.irieMet = which != Ringing_;
            story.danielDone = story.irieBack = false;
            story.chosenBadly.Remove(Fate.Croxian);
            story.company.AddRange(new[] { "nico", "malia" });
            if (which == Brown) { story.orionGone = true; story.chosenBadly.Add(Fate.Croxian); story.mascar.phase = 3; } else story.company.Add("croxian");
            if (which == Ringing_) Stands_by(Sights.Get(AdNostra.Id), AdNostra.Spot(-88f, 0f, 2f));
            else { Stands_by(Sights.Get("farm"), new Vector3(-22f, 0f, 0f)); save.place.heading = save.place.orbit = 90f; }
        }

        /// <summary>What has been done when the ferry comes for them.</summary>
        const string UpToTheFerry = " woke talked slept left sawMeeting found table linked warned sheltered weathered bedded dreaming dreamt rover terminal pushed ";
        /// <summary>This much of the story has happened, and nothing else.</summary>
        static void Tells_up_to(StationProgress story, string done)
        {
            foreach (var f in typeof(StationProgress).GetFields()) if (f.FieldType == typeof(bool)) f.SetValue(story, done.Contains(" " + f.Name + " "));
        }

        /// <summary>So many metres east and north of a place, in the middle of its morning.</summary>
        void Stands_by(Sight place, Vector3 at)
        {
            double metre = 180.0 / (System.Math.PI * Terra.Radius);
            save.works.clock = PlanetSky.DaySeconds * (1.0 + (180.0 - place.longitude - 25.0) / 360.0);
            save.place = new Place { scene = Here, roaming = true, latitude = place.latitude + at.z * metre, longitude = place.longitude + at.x * metre / System.Math.Cos(place.latitude * System.Math.PI / 180.0), heading = 180f };
        }
        bool brewed;

        /// <summary>A field in France on a summer morning, with everything in Antarctica long over.</summary>
        void Downpour()
        {
            var own = SaveSystem.Load();
            if (own != null) { save.look = own.look; save.belongings = own.belongings ?? save.belongings; save.growth = own.growth ?? save.growth; }
            foreach (var f in typeof(StationProgress).GetFields())
                if (f.FieldType == typeof(bool) && f.Name != "nightmare" && f.Name != "hawthorneBeaten" && f.Name != "timeSkip" && f.Name != "mountain" && f.Name != "khazglar" && f.Name != "imperarch" && f.Name != "charon" && f.Name != "charonMet" && f.Name != "nyrexia" && !f.Name.StartsWith("james") && !f.Name.StartsWith("hak") && !f.Name.StartsWith("cygnus") && !f.Name.StartsWith("eris") && !f.Name.StartsWith("siege") && !f.Name.StartsWith("orion") && f.Name != "karrVision" && f.Name != "thomasAsked" && f.Name != "noxImperia" && f.Name != "charonBack" && f.Name != "roamer") f.SetValue(save.station, true);
            save.works = new Works { clock = 2400.0 * (1.0 + 10.5 / 24.0) };
            save.place = new Place { scene = Here, roaming = true, latitude = 47.3, longitude = 1.2 };
        }

        partial void Try(ref Keys keys, float dt)
        {
            if (trying == Rainy)
            {
                if (!brewed && rain != null && planet.Ready) { brewed = true; rain.left = rain.kind.warns + 2f; }
                return;
            }
            if (trying == Homely) { if (!housed && planet.Ready) Houses(); return; }
            if (trying is Doorway or Moored or Lantern or Reaper or Vengeful or Armoured or Early or Graveside or Ringing_ or Browns or Brown) return;
            if (trying > 2) { if (planet.Ready && fade <= 0.2f) Jumped(ref keys, dt); return; }
            if (trying == 0 || !planet.Ready || fade > 0.2f) return;
            if (!bout.On)
            {
                // Not behind a map or a menu.
                if (ui.MapOpen || pause.Open || camp.SheetOpen || chartOf.Open || mobile.Open || talkingTo != null) { idle = 0f; return; }
                if ((idle += dt) < 0.8f) return;
                idle = 0f;
                if (rival != null) Destroy(rival.Body.gameObject);
                var with = Kit[trials % Kit.Length];
                save.belongings.Add(with, 1);
                save.belongings.Hold(with == "hands" ? null : with);
                var species = Folk[trials % Folk.Length];
                var look = new WandererLook { callsign = species.ToString(), species = species, gender = trials % 3 == 1 ? Gender.Female : Gender.Male, armour = trials % 5, beard = trials % 2 == 0 };
                rival = new FoeOnTrial(look, Kit[(trials + 2) % (Kit.Length - 1)], catalog, planet, transform, player.at + new Vector3(Mathf.Sin(player.heading * Mathf.Deg2Rad), 0f, Mathf.Cos(player.heading * Mathf.Deg2Rad)) * 3.6f);
                UnityEditor.SessionState.SetInt(Trials, ++trials);
                Spar(rival);
                return;
            }
            rival.Breathe(dt);
            if (trying < 2) return;
            keys = default;
            if (!bout.Fighting) return;
            float near = (Flat(player.at) - Flat(bout.Target)).magnitude;
            Duels(ref keys, rival.Body.Attacking && rival.Body.ToHit < 0.34f && near < 3f ? rival.Body : null);
            if (!rival.Body.Attacking) chance = Random.value;
        }

        PrologueActor before;
        /// <summary>Nobody at the keys: somebody who fights well, but not too well.</summary>
        /// <param name="blow">Whoever is about to hit them. Null for nobody.</param>
        void Duels(ref Keys keys, PrologueActor blow)
        {
            float far = (Flat(player.at) - Flat(bout.Target)).magnitude;
            bool comes = blow != null;
            if (trying > 2 && blow != before) { before = blow; if (comes) chance = Random.value; }
            if (comes && chance < 0.45f) { keys.guard = true; return; }
            if (comes && chance < 0.70f) { keys.dodge = true; keys.move = new Vector2(chance < 0.57f ? 1f : -1f, 0.2f); return; }
            if (comes && chance < 0.85f) { keys.attack = true; return; }
            if (far > 2.1f) keys.move = new Vector2(0.25f * Mathf.Sin(Time.time), 1f);
            else if (bout.Able && Mathf.Repeat(Time.time, 3.4f) < 2.0f) { keys.attack = Mathf.Repeat(Time.time, 0.34f) < 0.05f; keys.draw = Mathf.Repeat(Time.time, 6.8f) > 5.2f; }
            else keys.move = new Vector2(Mathf.Sin(Time.time * 0.7f) > 0f ? 1f : -1f, 0f);
        }

        class FoeOnTrial : Foe
        {
            readonly PrologueActor body;
            readonly Planet planet;
            Vector3 at;
            float pace;

            public FoeOnTrial(WandererLook look, string arms, SpeciesCatalog catalog, Planet planet, Transform under, Vector3 where)
            {
                this.planet = planet;
                name = look.callsign; weapon = arms; level = 12; might = 0.8f; wit = 0.05f; fire = 0.1f;
                body = PrologueActor.Cast(name, look, catalog, under);
                body.terrain = planet.Height;
                body.pace = 0f;
                body.yaw = 180f;
                body.Wield(arms);
                at = where;
                Breathe(0f);
            }

            public override PrologueActor Body => body;
            public override bool Here => body != null;

            public override void Go(Vector2 speed, bool dashing, float face, float dt)
            {
                at += new Vector3(speed.x, 0f, speed.y) * dt;
                body.yaw = Mathf.MoveTowardsAngle(body.yaw, face, 620f * dt);
                pace = dashing ? 0f : Mathf.MoveTowards(pace, speed.magnitude, dt * 22f);
                body.pace = pace;
                body.stray = !dashing && speed.sqrMagnitude > 0.09f ? Mathf.DeltaAngle(body.yaw, Mathf.Atan2(speed.x, speed.y) * Mathf.Rad2Deg) : 0f;
            }

            public void Breathe(float dt)
            {
                at.y = planet.Height(at.x, at.z);
                body.ground = at;
                body.Pose(dt);
            }

            public override void End(bool? won) { body.Calm(); body.kneel = body.cheer = 0f; body.pace = 0f; body.stray = 0f; }
        }
#endif
    }
}
