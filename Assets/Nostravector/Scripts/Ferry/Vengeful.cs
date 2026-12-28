using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Whoever killed Croxian Mascar has made an enemy of his father. From the War of Restoration on, in Chapter III, IV and V, Orion Mascar waits for them by his house on the road outside
    /// Ad-Nostra, his arms folded, beneath a red beacon that can be seen from the town. There is no door to go through and no scene to watch: they walk up to him, and he
    /// begins. The town does not look on: its guards have their rifles on him, and if the wanderer is stuck everybody comes out (Combat/Defenders.cs).
    /// The fight itself is Combat/MascarFight.cs, what he says is Core/Vengeance.cs, and the end of it is up in space (Space/SpaceMascar.cs).
    /// </summary>
    public partial class Escape
    {
        /// <summary>Where he waits, in the numbers of the town: across the road from his own front door.</summary>
        static readonly Vector3 Vigil = new Vector3(24f, 0f, -15f);
        MascarFight duel;
        /// <summary>Those of Ad-Nostra who will not have him at their gate.</summary>
        Defenders neighbours;
        float lasted;
        bool hailed;
        Taunts taunts;
        float sneered, stung, graze;
        bool themed;
        AudioClip clash;
        string warned = "";

        /// <summary>He and the wanderer are at it, and it is them who hold the reins.</summary>
        bool Avenging => duel != null && duel.On_ && playing == null && !Mine;
        /// <summary>He has them in his stasis: they can do nothing but raise their guard.</summary>
        public bool Held => Avenging && duel.Held > 0f && neighbours?.Marked == null;

        string VengefulGoal => !Told.OrionWaits || playing != null ? null
            : Avenging ? duel.phase == 1 ? "Side quest  \u00b7  Defeat Orion Mascar" : "Side quest  \u00b7  Bring down the Mascar Frame"
            : Off(harbour) < Abroad ? "Side quest  \u00b7  Orion Mascar is waiting at his house outside Ad-Nostra" : null;

        (Vector3 at, string name)? VengefulMark => !Told.OrionWaits || playing != null || Off(harbour) > Abroad ? ((Vector3, string)?)null
            : (duel != null ? duel.at : Town(Vigil.x, Vigil.z), "ORION MASCAR");

        void VengefulTick(float dt, bool free)
        {
            // While they are on the Earth, the rest of the galaxy is his
            if (Told.OrionRampages && Told.mascar.Conquers(dt, "sol") is StarSystem taken) { Tell?.Invoke(Told.mascar.Tally.ToUpperInvariant(), $"ORION MASCAR HAS TAKEN {taken.name.ToUpperInvariant()}"); Changed?.Invoke(); }
            // Beaten in space, or not yet angry: there is nobody here
            bool here = Told.OrionWaits && Standing(harbour) && Off(harbour) < 700.0;
            if (duel == null)
            {
                Disband(dt);
                if (Told.OrionWaits && !Told.mascar.told && free && playing == null)
                {
                    Told.mascar.told = true;
                    ui.Notice("SIDE QUEST  \u00b7  HE WAITS AT HIS HOUSE OUTSIDE AD-NOSTRA", "ORION MASCAR WANTS REVENGE", 7f);
                    Changed?.Invoke();
                }
                if (!here || playing != null) return;
                Appears();
            }
            if (!here && !duel.On_ && duel.does != MascarFight.Does.Gone) { Vanishes(); return; }

            bool on = Avenging;
            if (duel.does == MascarFight.Does.Waits)
            {
                duel.post = duel.at = On(Town(Vigil.x, Vigil.z, 0f));
                float far = (Flat(duel.at) - Flat(player.at)).magnitude;
                if (playing == null && free && !Mine && !camp.Driving && !player.airborne && !player.swimming && far < MascarFight.Near && Mathf.Abs(player.at.y - duel.at.y) < 9f) Provoked();
            }
            else if (on && duel.Fights && (Flat(duel.post) - Flat(player.at)).magnitude > MascarFight.Far)
            {
                Tell?.Invoke("COME BACK WHEN YOU ARE READY", "ORION GOES BACK TO HIS BEACON");
                Waits_again();
                on = false;
            }

            duel.Tick(dt, neighbours.Aim(player.at), neighbours.Marked == null && player.actor.Untouchable, on && free);
            jolt = Mathf.Max(jolt, duel.TakeJolt());
            if (Time.time > sneered && sneered > 0f) { sneered = 0f; ui.Hush(); }
            stung -= dt; graze -= dt;
            if (duel != null) Neighbours(dt, Avenging && free);
            if (duel == null || !(on = Avenging)) return;
            if (duel.Fights) taunts.Tick(duel.phase);

            health = Mathf.Min(Full, health + 1.6f * dt);
            float low = Full * 0.35f;
            hurt = Mathf.MoveTowards(hurt, health < low ? 0.30f : 0f, dt * 0.8f);
            ui.Red = hurt + beat * (health < low ? 0.16f : 0f);
            heartRate = health < low ? 1.7f : 0f; heartLoud = 0.6f;
            ui.Duel(duel.phase == 1 ? Mascar : "THE MASCAR FRAME", duel.Left, 1f, Mathf.Clamp01(health / Full), 1f, Vector3.zero, false, false, duel.Open, null, duel.Level, save.growth.Level);
            ui.Phase($"Phase {duel.phase} of 3");
            party.Battle(duel.Fights, Mathf.Clamp01(health / Full), dt, false, false);
            Warned();
        }

        /// <summary>What to do about it, the first time each of them comes.</summary>
        void Warned()
        {
            string what = duel.does switch
            {
                MascarFight.Does.Holds => "His arms are crossed. Get out of the ring, or roll through it",
                MascarFight.Does.Charges or MascarFight.Does.Lobs or MascarFight.Does.Leaps or MascarFight.Does.Rains or MascarFight.Does.Punches or MascarFight.Does.Barrages => "Get off the red circles",
                MascarFight.Does.Stamps or MascarFight.Does.Stomps => "Roll through the ring as it reaches you",
                MascarFight.Does.Rests when duel.phase == 2 => "It is on the ground. Hit it now",
                _ => null
            };
            if (what == null || warned.Contains(what)) return;
            warned += what;
            ui.Gain(what);
        }

        void Appears()
        {
            // The man who walked beside them, in the armour he wore then: nothing about him has been painted over
            var man = PrologueActor.Cast("Orion Mascar", CompanionFile.Get("orion").Look(catalog), catalog, transform);
            man.pace = 0f;
            man.terrain = (x, z) => On(new Vector3(x, player.at.y, z)).y;
            duel = new MascarFight(transform, man, Rifle())
            {
                Ranks = phase => Taunts.LevelFor(save, phase),
                On = On,
                Over = p => On(new Vector3(p.x, p.y + 60f, p.z)),
                Room = (p, room) => life.Around(town.Around(p, room), room),
                Sees = (a, b) => (town.Clear(a, b) - b).sqrMagnitude < 0.04f,
                Hits = Stung,
                Pulls = by => { if (neighbours.Marked != null) neighbours.Pulled(by); else if (!player.actor.Untouchable) player.at = On(life.Around(town.Around(player.at + by, 0.4f), 0.3f)); },
                Sound = sound,
                Says = (line, must) => taunts.Cue(duel.phase, line, must),
                Beaten = Defeated,
                Boards = () => { ui.Notice("PHASE TWO", "THE MASCAR FRAME", 4f); taunts.Cue(2, 0, true); foreach (var f in new[] { 1, 6, 11 }) Resources.LoadAsync<AudioClip>("Mascar/Second_" + (f + 1)); },
                Strips = () => { ui.Notice("PHASE THREE", "THE ORBITAL RAMPAGE", 5f); taunts.Cue(3, 0, true); },
                Leaves = Lifts_off
            };
            taunts = new Taunts { Says = Sneers };
            duel.Awaits(Town(Vigil.x, Vigil.z, 0f), Told.mascar.phase);
            neighbours?.Ends();
            neighbours = new Defenders(duel, Neighbour) { On = On, Room = duel.Room, Sees = duel.Sees, Sound = sound, gate = Town(AdNostra.Gate - 1f, 0f, 0f) };
            hailed = false;
            duel.yaw = Look(duel.at, player.at);
            Resources.LoadAsync<AudioClip>("Nightmare/VengefulMascar");
            for (int i = 0; i < Taunts.Lines[duel.phase].Length; i++) Resources.LoadAsync<AudioClip>("Mascar/" + (duel.phase == 1 ? "First_" : "Second_") + (i + 1));
        }

        void Vanishes()
        {
            Calls_off();
            duel.Ends();
            duel = null;
            // Whoever has something to celebrate goes home on foot
            if (neighbours == null || neighbours.Home) return;
            neighbours.Ends();
            neighbours = null;
        }

        /// <summary>The number in the row: the watch are Federation guards, and the rest are whoever has a rifle at home.</summary>
        (PrologueActor, Transform) Neighbour(int n)
        {
            string name = n < Defenders.Watch ? "HFOS GUARD " + (n + 1) : "NEIGHBOUR " + (n + 1);
            var who = PrologueActor.Cast(name, n < Defenders.Watch ? catalog.Soldier(name, SpeciesCatalog.Federation, n > 0, n == 1 ? Gender.Female : Gender.Male) : Defenders.Neighbour(name, catalog, n), catalog, transform);
            who.Body.WearCape(false);
            who.pace = 0f;
            who.terrain = (x, z) => On(new Vector3(x, player.at.y, z)).y;
            return (who, Rifle());
        }

        /// <summary>What the town does about him: it keeps its rifles on him, and comes out when the wanderer is stuck.</summary>
        void Neighbours(float dt, bool live)
        {
            if (neighbours == null) return;
            var m = Told.mascar;
            if (live && duel.Fights) lasted += dt;
            bool stuck = m.falls >= Defenders.Stuck, reigns = Era.OrionReigns(save);
            if (live && duel.Fights && (stuck || lasted > Defenders.Long) && neighbours.Rises())
                ui.Notice(reigns ? "NOBODY LEAVES THE GRAND IMPERARCH AT THEIR GATE" : "NOBODY LEAVES TERRA IMPERIA AT THEIR GATE", "AD-NOSTRA COMES OUT", 5f);
            neighbours.Tick(dt, live, Mathf.Clamp(1f + 0.5f * (m.falls - Defenders.Stuck), 1f, 2.5f));
            // A word at the gate, before it begins
            if (hailed || duel.On_ || playing != null || sneered > 0f || !(neighbours.Speaker is Defenders.One one) || (Flat(one.at) - Flat(player.at)).magnitude > 16f) return;
            hailed = true;
            string text = stuck ? "You are not doing this on your own again. The whole town is behind the gate."
                : m.falls > 0 ? "Back on your feet? Good. We have not taken our rifles off him."
                : (reigns ? "That is the Grand Imperarch" : "That is Terra Imperia\u2019s commander") + ", and he does not get past us. When you go for him, we shoot.";
            ui.Speak("HFOS GUARD");
            ui.Type(text, text.Length);
            sneered = Time.time + 5.5f;
        }

        /// <summary>He is gone, and they are still in the road.</summary>
        void Disband(float dt)
        {
            if (neighbours == null || neighbours.Tick(dt, false, 1f)) return;
            neighbours = null;
        }

        /// <summary>The first shot falls, and with it the music.</summary>
        void Provoked()
        {
            health = Full;
            hurt = stung = 0f;
            lasted = 0f;
            duel.Begins();
            ui.Notice(duel.phase == 1 ? "SIDE QUEST  \u00b7  PHASE ONE" : "SIDE QUEST  \u00b7  PHASE TWO", duel.phase == 1 ? $"{(Era.OrionReigns(save) ? "GRAND IMPERARCH " : "")}ORION MASCAR  \u00b7  LV {duel.Level}" : "THE MASCAR FRAME", 4f);
            party.Hush(true);
            taunts.Cue(duel.phase, 0, true);
            themed = Quiet = true;
            score.clip = Taunts.Song;
            score.loop = true;
            if (score.clip != null) score.Play();
            scoreTo = 1f;
            foreach (var c in party.All) { var mate = Mate_(c); c.led = () => Avenges(mate); }
        }

        /// <summary>The bars go, and so does his song.</summary>
        void Calls_off()
        {
            if (!themed) return;
            themed = Quiet = false;
            scoreTo = 0f;
            hurt = heartRate = 0f;
            ui.Red = 0f;
            ui.EndDuel();
            Sheathe();
        }

        void Waits_again()
        {
            Calls_off();
            taunts.Stops();
            if (sneered > 0f) { sneered = 0f; voice.Stop(); ui.Hush(); }
            duel.Awaits(duel.post, Told.mascar.phase);
        }

        void Sneers(string text, AudioClip clip, float length)
        {
            party.Hush();
            voice.Stop();
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            if (duel != null && duel.man.gameObject.activeSelf) duel.man.Body.Speak(voice, text, length);
            ui.Speak(Mascar);
            ui.Type(text, text.Length);
            sneered = Time.time + length;
        }

        /// <summary>He is beaten, on foot or in the Frame, and that much is done for good.</summary>
        void Defeated(int which)
        {
            if (which == 1) Told.mascar.phase = 2; else Told.mascar.Lifts();
            health = Mathf.Max(health, Full * 0.7f);
            party.Felled(null);
            Changed?.Invoke();
        }

        void Lifts_off()
        {
            Calls_off();
            neighbours?.Cheers();
            taunts.Cue(3, 1, true);
            Tell?.Invoke("FIND HIM IN SPACE AND SHOOT HIM DOWN", "ORION MASCAR HAS GONE TO ORBIT");
            Fetches(Town(70f, 0f, 0f), Town(112f, 0f, 0f));
            StartCoroutine(Fades_out());
        }
        IEnumerator Fades_out()
        {
            // What is still in the air may come down first, and he may finish his sentence
            while (duel != null && sneered > 0f) yield return null;
            if (duel != null) Vanishes();
        }

        void Stung(float raw, Vector3 from, bool quick)
        {
            if (!Avenging) return;
            // Somebody else's turn, unless they are standing right beside them
            if (neighbours?.Marked is Defenders.One other)
            {
                neighbours.Struck(quick);
                if ((Flat(other.at) - Flat(player.at)).magnitude > 2.5f) return;
            }
            if ((quick ? graze : stung) > 0f) return;
            if (player.actor.Untouchable) { ui.Word("DODGED", 0.7f); return; }
            if (quick) graze = 0.12f; else stung = 0.8f;
            if (Wound(raw, from)) playing = StartCoroutine(Shot_down());
        }

        /// <summary>The player swings at him.</summary>
        bool Avenged_(float further)
        {
            var (grip, matter) = Arms.Of(camp.InHand);
            float much = Difficulties.DamageDealt(8f + Arms.Bite(grip, matter) * (1f + 1.15f * player.actor.Charged) * (player.actor.Combo == 2 ? 1.35f : 1f) * Levels.Might(save.growth.Level - 1));
            if (!(duel.Struck(player.at, player.heading, further, much) is Vector3 met)) return false;
            sound(duel.phase == 2 ? clash ??= Sounds.Clash() : player.actor.Burning ? sear ??= Sounds.Sear() : thud, 0.9f);
            life.Burst(met, 0.25f, 5);
            jolt = Mathf.Max(jolt, 0.5f);
            return true;
        }

        /// <summary>It begins again a little way down the road, with all his strength back in this phase, unless the town is there to hold him.</summary>
        IEnumerator Shot_down()
        {
            Mine = true;
            party.Hush(true);
            ui.EndDuel();
            heartRate = 0f;
            ui.Letterbox(true);
            var w = player.actor;
            w.Calm();
            var eye = player.at + Quaternion.Euler(0f, player.heading + 28f, 0f) * new Vector3(0f, 1.4f, 3.6f);
            for (float t = 0f; t < 2.4f; t += Time.deltaTime)
            {
                w.collapse = Mathf.Clamp01(t / 1.3f);
                Film(eye, w.Head.position, 44f);
                Dark(Part(t, 1.1f, 2.3f));
                yield return null;
            }
            Told.mascar.falls++;
            Changed?.Invoke();
            // With the town in the road he has his hands full, and what he has lost stays lost
            bool held = neighbours != null && neighbours.Out;
            ui.Notice(duel.phase == 1 ? "ORION MASCAR BROUGHT YOU DOWN" : "THE MASCAR FRAME BROUGHT YOU DOWN", held ? "AD-NOSTRA IS HOLDING HIM" : "AGAIN", 3f);
            blood.Clean();
            yield return new WaitForSeconds(1.2f);
            Release();
            Shot = null;
            ui.Letterbox(false);
            if (held) { health = Full; hurt = stung = 0f; duel.Goes_on(); neighbours.Covers(8f); } else { Waits_again(); hailed = false; }
            // Forty metres off, on the road towards the town
            var back = On(Town(-14f, -3f, 0f));
            player.Put(back, Look(back, duel.post));
            Face?.Invoke(player.heading);
            int i = 0;
            foreach (var c in party.All) if (c.Shown) c.who.Put(On(back + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(i++ % 2 == 0 ? 1.7f : -1.7f, 0f, -1f - i * 0.6f)), player.heading);
            playing = null;
            yield return Darken(0f, 0.8f);
        }

        /// <summary>Those who came along go for him as well, whenever he is within reach of the ground.</summary>
        Wish? Avenges(Ally ally)
        {
            if (!Avenging || !duel.Fights) return null;
            var c = ally.who.who;
            var body = c.actor;
            if (c.airborne || c.swimming || (Flat(c.at) - Flat(player.at)).magnitude > 24f) return null;
            body.Wield(ally.who.Weapon);
            if (!ally.drawn) { ally.drawn = true; ally.cuts = 0; ally.next = Random.Range(0.2f, 0.8f); }
            var (grip, matter) = Arms.Of(ally.who.Weapon);
            float reach = Arms.Reach(grip), close = (duel.phase == 1 ? 1.8f : 3.6f) + reach, far = (Flat(duel.at) - Flat(c.at)).magnitude;
            if (body.Struck && duel.Struck(c.at, c.heading, reach, (7f + 0.30f * Arms.Bite(grip, matter)) * (body.Combo == 2 ? 1.35f : 1f) * Levels.Might(ally.who.Gained)) != null) sound(thud, 0.6f);
            ally.next -= Time.deltaTime;
            float face = Look(c.at, duel.at);
            var way = far > 0.05f ? (Flat(duel.at) - Flat(c.at)) / far : Vector2.up;
            if (body.Attacking) { float rush = body.Rush; return new Wish { face = face, dashing = rush > 0f && far > close, dash = way * rush }; }
            var aside = Clear(c.at, player.at, 1.4f);
            foreach (var a in allies) if (a != ally && a.who.Shown) aside += Clear(c.at, a.who.who.at, 1.2f);
            float keep = duel.phase == 2 && duel.Above > 2.6f ? 11f : 3.4f;
            if (ally.next > 0f || keep > 5f) return new Wish { way = Vector2.ClampMagnitude(way * Mathf.Clamp(far - Mathf.Max(keep, close + 0.6f), -0.5f, 0.5f) + aside, 1f), sprint = far > 14f, face = face };
            if (far > close) return new Wish { way = Vector2.ClampMagnitude(way + aside, 1f), sprint = far > 6f, face = far < 4f ? face : (float?)null };
            if (Mathf.Abs(Mathf.DeltaAngle(c.heading, face)) < 25f && body.Attack()) { ally.next = Random.Range(1.9f, 2.8f); sound(swing ??= Sounds.Swing(), 0.5f); }
            return new Wish { face = face };
        }
    }
}
