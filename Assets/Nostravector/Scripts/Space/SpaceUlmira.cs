using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, part 13: the siege of Ulmira I, from where nobody turns back. Whoever sets the course there is warned once. Then a film (Tools/Films/ulmira.py), and they stand in the
    /// needle with everybody they have: a handful of the Catharsis, what is left of Croxian Mascar if they killed him, and Draven (Pinnacle.cs). If Malia de Toro lives and Croxian does
    /// not, she and Nico have it out after that, to the death, and the player is Nico. Whoever loses is gone for good. In the user's words.
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Rival Remains = new Rival
        {
            id = "croxian-catharsis", name = "Croxian Mascar", title = "What the Catharsis made of him", arms = null, hint = "Two scythes, and they come from both sides. Roll out of the ring, and strike while he turns", light = new Color(0.30f, 0.86f, 1f),
            second = "HE REMEMBERS", third = "NOTHING HURTS HIM ANY MORE", waits = "He is waiting for you to get up", speaks2 = Pinnacle.CroxianSecond, speaks3 = Pinnacle.CroxianThird, beaten = Pinnacle.CroxianFalls,
            slow = 0.96f, mends = 0.22f, reaps = 1.5f, charges = 0.9f, leaps = 2.0f, volleys = 0f, blinks = 0f, spirals = 1.1f, drags = 0f, chains = 1
        },
        Disciple = new Rival
        {
            id = "draven", name = "Draven", title = "Disciple of Sevirrus", arms = "weapon.sword.obsidian", hint = "He runs straight at you, again and again. Step off his line, and strike when he stops", light = new Color(1f, 0.16f, 0.10f),
            second = "HE FIGHTS LIKE HIS PRINCE", third = "HE HAS WAITED FOR THIS FOR 335 YEARS", waits = "Draven has gone back to his prayer", speaks2 = Pinnacle.DravenSecond, speaks3 = Pinnacle.DravenThird, beaten = Pinnacle.DravenFalls,
            slow = 0.88f, mends = 0.20f, reaps = 1.2f, charges = 2.0f, leaps = 0.9f, volleys = 0.9f, blinks = 0.9f, spirals = 0f, drags = 0.7f, chains = 2
        };

        /// <summary>Hak Chompjak and the leaders are ready, and it has not been done yet.</summary>
        bool ToUlmira => Awake4 && save.station.hakWar && !save.station.ulmiraFallen;
        /// <summary>They have jumped. Until it is over there is nothing else for them.</summary>
        bool Besieging => ToUlmira && save.station.noReturn;
        bool warned_;
        /// <summary>The needle is theirs. Nothing is left to do in there but to walk back to the ship.</summary>
        bool homeward_;

        /// <summary>Draven on his knees at the far end, for as long as it is not his turn.</summary>
        PrologueActor praying_;
        float broodFor;
        /// <summary>Malia and Nico.</summary>
        Player_ duelM, duelN, duelMe;
        bool duels_;

        bool DuelDue
        {
            get
            {
                var s = save.station;
                return !s.duelDone && s.chosenBadly.Contains(Fate.Croxian) && !s.chosenBadly.Contains(Fate.Malia) && s.company.Contains("malia") && s.company.Contains("nico") && s.duelDead == "";
            }
        }

        string Ulmira_goal
        {
            get
            {
                if (Tower) return Carax_goal;
                if (cave != null && cave.pinnacle)
                {
                    if (homeward_) return "Return to your ship  \u00b7  by the door you came in";
                    if (duels_) return "You are Nico. Beat Malia de Toro, or die";
                    if (brood != null && brood.Left > 0) return $"Break through the Catharsis  \u00b7  {brood.Left} of them";
                    if (pont != null) return Fights ? "Beat " + pont.who.name : pont.who == Remains ? "Somebody is standing in the hall" : "Draven is praying at the far end of the hall";
                    return "";
                }
                return heavens.system.id == Pinnacle.System_ ? "Open the map and set the course for Ulmira Hollow once more. There is no way back from it" : "Jump to Ulmira Hollow: the siege of Ulmira I. There is no way back from it";
            }
        }

        // ------------------------------------------------------------ the way there

        /// <summary>The course leads to where nobody turns back. They are told once, and have to say it again. True if it is taken care of.</summary>
        bool Warned_to(StarSystem to)
        {
            // There already, in a save from before there was a siege of it
            if (to != null && to.id == Pinnacle.Next && ToCarax && heavens.system.id == Pinnacle.Next) { ui.Map(false); Reaches_Carax(); return true; }
            if (to == null || to.id != Pinnacle.System_ || !ToUlmira) return false;
            if (!warned_)
            {
                warned_ = true;
                ui.Info("THE PATH OF NO RETURN", "Once you jump to Ulmira you cannot turn back: no jumps, no teleporters, and straight on to what comes after it.\n\nEverybody who travels with you comes along. Finish whatever is still open out here first.", Mobile.On ? "Tap Ulmira Hollow again to go" : "Enter or click it again to go.  M closes the map");
                Sound(thud, 0.9f, 0.5f);
                return true;
            }
            ui.Map(false);
            StartCoroutine(Crosses());
            return true;
        }

        IEnumerator Crosses()
        {
            doing = Doing.Jumps;
            ui.Prompt(null);
            ui.Letterbox(true);
            Sound(thud, 1f, 0.45f);
            ui.Notice("ULMIRA I", "THE PATH OF NO RETURN", 4f, "");
            AudioDirector.Instance?.FadeMusic(0f, 1.6f);
            var way = heading * Vector3.forward;
            for (float t = 0f; t < 3.4f; t += Time.deltaTime)
            {
                if (t > 1.2f && t - Time.deltaTime <= 1.2f) Sound(warp, 0.9f);
                black = Mathf.Clamp01((t - 2.1f) / 1.1f);
                ui.Black = black;
                yield return null;
            }
            black = 1f; ui.Black = 1f;
            if (Galaxy.Get(Pinnacle.System_) is StarSystem needle && needle != heavens.system) hangar.Jump(needle);
            space.system = Pinnacle.System_;
            space.docked = false; space.ground = new Grounded(); space.stood = null; space.aboard = 0;
            save.station.noReturn = true;
            if (real) save.place = new Place { scene = Here };
            Snapshot();
            yield return Opens_siege();
        }

        /// <summary>The film first, and then the needle. Somebody who only looks goes straight there.</summary>
        IEnumerator Opens_siege()
        {
            if (!save.station.ulmiraSeen && real && Filmed(NightmareDirector.Ulmira))
            {
                leaving = true;
                NightmareDirector.Showing = NightmareDirector.Ulmira;
                yield return To(NightmareDirector.Here, true);
                yield break;
            }
            save.station.ulmiraSeen = true;
            if (real && cave == null && (heavens == null || doing == Doing.Jumps)) { Snapshot(); yield return To(Here); yield break; }
            yield return null;
            Comes_up();
        }

        // ------------------------------------------------------------ up there

        /// <summary>From the film, or a save: in the door of the hall, with everybody they have.</summary>
        void Comes_up()
        {
            // Whatever they stood in before would stay standing in the middle of the needle
            if (cave != null) Crumble(); else if (inside != null) Empty();
            space.ground = new Grounded();
            space.docked = false;
            Arrive(false);
            StopAllCoroutines();
            vigour = MostVigour;
            space.aboard = 0;
            ui.Flying(false);
            ui.Letterbox(false);
            if (save.station.shellBreaker && save.belongings.Count(Arms.ShellBreaker) == 0) save.belongings.Add(Arms.ShellBreaker, 1);
            // Nobody stays behind tonight, and those two least of all
            foreach (string id in new[] { "nico", "malia" }) if (save.station.company.Contains(id) && !save.station.Ahead(id) && !save.party.Exists(c => c.id == id)) save.party.Add(new Comrade { id = id });
            Delves(Pinnacle.Floor, false);
            doing = Doing.Walks;
            black = 1f; ui.Black = 1f;
            StartCoroutine(Shades_in());
            if (real) { save.place = new Place { scene = Here }; save.chapter = Mathf.Max(save.chapter, 4); Snapshot(); }
            AudioDirector.Instance?.FadeMusic(0.45f, 2f);
            ui.Notice("THE SIEGE OF ULMIRA I", "THE NEEDLE", 5.5f, "Hak, Arixal and his sons hold the gates below. The hall is yours");
        }
        IEnumerator Shades_in() { for (float t = 1f; t > 0f; t -= Time.deltaTime / 1.2f) { black = t; ui.Black = t; yield return null; } black = 0f; ui.Black = 0f; }

        /// <summary>The hall has been put up. Whatever they have done already stays done.</summary>
        void Mounts_needle()
        {
            if (Tower) { Mounts_tower(); return; }
            Kindles();
            foreach (var c in curtain) if (c != null) Destroy(c.gameObject);
            curtain = null;
            hisSaid = false;
            brood = null; praying_ = null; duelM = duelN = duelMe = null; duels_ = homeward_ = false;
            var s = save.station;
            if (!s.dravenBeaten && !s.croxianLaid)
            {
                brood = new Brood(inside, catalog, impacts)
                {
                    Inside = (p, wide) => cave.Inside(p, Mathf.Min(wide, 0.45f)), Toward = (a, b) => cave.Toward(a, b), Ray = (a, b) => cave.Sees(a, b) ? 1f : 0f, Mauls = Claws_, Breaks = Broken_, Sound = (clip, loud, pitch) => Sound(clip, loud, pitch),
                    Spots = o => brood.Wakes(o)
                };
                int many = PhoneGraphics.Sparing ? 3 : 5;
                for (int i = 0; i < many; i++) brood.Add(cave.Inside(new Vector3((i % 2 == 0 ? -1f : 1f) * (1.6f + 0.5f * i), 0f, 25f + 3.4f * i), 0.5f), 180f, 3.2f, false);
                broodFor = 0f;
            }
            Nexts();
        }

        void Leaves_needle() { Leaves_tower(); brood?.Remove(); brood = null; praying_ = null; duelM = duelN = duelMe = null; duels_ = homeward_ = false; }

        /// <summary>Whose turn it is now.</summary>
        void Nexts()
        {
            var s = save.station;
            pont = null;
            hisSaid = false;
            if (Era.CroxianTaken(save) && !s.croxianLaid && !s.dravenBeaten)
            {
                Places(Remains, Pinnacle.Lower, 6600f);
                var a = praying_ = PrologueActor.Cast(Disciple.name, Of_(Species.Chompy, "Draven"), catalog, inside);
                a.pace = 0f; a.kneel = 1f;
                a.ground = Cavern.Seat + new Vector3(0f, 0f, -5.4f); a.yaw = 0f;
                return;
            }
            if (!s.dravenBeaten) { if (praying_ != null) Destroy(praying_.gameObject); praying_ = null; Places(Disciple, Pinnacle.Level, 9000f); pont.at = Cavern.Seat + new Vector3(0f, 0f, -5.4f); return; }
            if (DuelDue) StartCoroutine(Crosses_blades()); else Turns_home();
        }

        void Places(Rival who, int level, float most)
        {
            pont = new Pont { who = who, level = level, hard = 1f + 0.012f * (level - 18), most = most * Levels.Might(level - 15) };
            pont.health = pont.most;
            pont.actor = PrologueActor.Cast(who.name, who == Remains ? Person_("CatharsisCroxian", 0, "CROXIAN MASCAR") : Of_(Species.Chompy, "Draven"), catalog, inside);
            pont.actor.pace = 0f;
            if (who.arms != null) pont.actor.Wield(who.arms);
            Awaits();
        }

        /// <summary>Every frame while they walk about in there.</summary>
        void Towers(float dt)
        {
            if (Tower) { Climbs_(dt); return; }
            if (praying_ != null) Prays_on(dt);
            if (brood != null)
            {
                Prowls_brood(dt);
                if (pont != null) { Kneels_on(); Stood_(dt); }
                if (brood.Left > 0) return;
                if ((broodFor += dt) < 1.6f) return;
                brood.Remove(); brood = null;
                Sound(ping, 0.4f, 0.7f);
                ui.Notice("THE HALL IS OPEN", pont?.who == Remains ? "SOMEBODY IS STANDING IN IT" : "DRAVEN IS PRAYING", 4.4f, pont?.who == Remains ? "He has his back to you, and a scythe in each hand" : "He has not even turned round");
                return;
            }
            if (duels_) { Duelling(dt); return; }
            if (homeward_) { foreach (var p in new[] { duelM, duelN }) if (p?.actor != null) Poses_duellist(p, dt); return; }
            if (pont != null && pont.does == Pont.Does.Waits && !pont.fights && !scripted) Kneels_on();
            Lurks(dt);
        }

        void Kneels_on() { if (pont.who != Disciple || pont.does != Pont.Does.Waits) return; pont.at = Cavern.Seat + new Vector3(0f, 0f, -5.4f); pont.actor.kneel = 1f; pont.actor.headPitch = 16f; }
        void Prays_on(float dt) { praying_.kneel = 1f; praying_.hunch = 9f; praying_.headPitch = 16f + 1.5f * Mathf.Sin(Time.time * 0.8f); praying_.Pose(dt); }

        /// <summary>In a scene: only the bodies.</summary>
        void Attends_needle(float dt)
        {
            if (praying_ != null) Prays_on(dt);
            brood?.Tick(feet, false, false, 0f);
            foreach (var p in new[] { duelM, duelN, duelMe }) if (p?.actor != null && p.actor != walker) Poses_duellist(p, dt);
        }

        /// <summary>What he has to say before it begins.</summary>
        IEnumerator Opens_needle()
        {
            if (Tower) { yield return Opens_tower(); yield break; }
            pont.actor.kneel = 0f;
            var lines = pont.who == Remains ? Pinnacle.Croxian : Pinnacle.Draven;
            for (int i = 0; i < lines.Length && !skipped_; i++) { yield return Growls(lines[i], Around_him(i == 0 ? 0 : 2)); if (pont == null) yield break; }
        }

        // ------------------------------------------------------------ and how it ends for each of them

        /// <summary>He goes down, says what he still has to say, and does not get up again.</summary>
        IEnumerator Lays_()
        {
            if (Tower) { yield return Ends_tower(); yield break; }
            var who = pont.who;
            bool croxian = who == Remains;
            yield return Sinks(true);
            if (pont == null) yield break;
            var k = pont;
            var a = k.actor;
            Vector3 way = toMe, side = Vector3.Cross(Vector3.up, -way);
            if (croxian)
            {
                var nico = save.station.company.Contains("nico") ? party?.Mate("nico") : null;
                if (nico != null)
                {
                    var hers = cave.Inside(k.at + way * 1.5f + side * 0.9f, 0.3f);
                    nico.who.Put(hers, Direction(Flat(k.at - hers)));
                    if (!skipped_) yield return Growls(Pinnacle.CroxianSees, Around_him(2));
                    if (pont == null) yield break;
                    if (!skipped_) yield return Growls(Pinnacle.NicoTells, (t, _) => Shoots(k.at - way * 0.9f - side * 0.7f + new Vector3(0f, 1.25f, 0f), hers + new Vector3(0f, 1.50f, 0f), 34f), "NICO", nico.who.actor);
                    if (pont == null) yield break;
                    if (!skipped_) yield return Growls(Pinnacle.CroxianGoes, (t, _) => Shoots(k.at + way * (1.5f - 0.03f * t) - side * 0.5f + new Vector3(0f, 1.1f, 0f), k.at + new Vector3(0f, 1.25f, 0f), 31f));
                }
                else if (!skipped_) yield return Growls(Pinnacle.CroxianAlone, Around_him(0));
            }
            else if (!skipped_) yield return Growls(Pinnacle.DravenEnds, (t, _) => Shoots(k.at + way * (1.7f - 0.03f * t) + side * 0.5f + new Vector3(0f, 1.05f, 0f), k.at + new Vector3(0f, 1.12f, 0f), 32f));
            if (pont == null) yield break;
            folk.Hush(); folk.Skip(false);
            voice_.Stop();
            cavern.hush = 1f;
            Vector3 at = k.at;
            corpse = a; pont = null;
            Sound(thud, 0.9f, 0.5f);
            for (float t = 0f; t < 3.6f; t += Time.deltaTime)
            {
                float fall = Mathf.Clamp01(t / 1.3f);
                corpse.kneel = 1f - Mathf.Clamp01(fall * 2f); corpse.pace = -1f; corpse.collapse = Mathf.Lerp(0.45f, 1f, fall); corpse.hunch = corpse.headPitch = 0f; corpse.ground = at;
                // What the Catharsis put into him goes out of him again
                if (croxian && t > 1.5f) { float u = Mathf.Clamp01((t - 1.5f) / 1.6f); glare.Around(inside.TransformPoint(at + new Vector3(0f, 0.5f + 2.2f * u, 0f)), 0.6f + 1.6f * u, 1.1f * (1f - u)); }
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(at - way * (0.6f + 0.2f * t) + side * 3.1f + new Vector3(0f, 1.1f + 0.25f * t, 0f), at + way * 0.6f + new Vector3(0f, 0.35f, 0f), 42f);
                yield return null;
                if (cave == null) yield break;
            }
            glare.Hide();
            cavern.hush = 0f;
            if (croxian) { Destroy(corpse.gameObject); corpse = null; }
            if (croxian) save.station.croxianLaid = true; else { save.station.dravenBeaten = true; save.station.Meets("draven"); }
            Told_(croxian ? "croxian.laid" : "draven.beaten", croxian ? 1600f : 2600f);
            Settles_();
            parley = false;
            ui.Notice(who.Caps, croxian ? "HE IS AT REST" : "HE DIED ON HIS KNEES", 5f, croxian ? "Draven has heard all of it, and has not turned round" : "The needle is yours");
            Snapshot();
            if (!croxian) { for (float t = 0f; t < 4.6f; t += Time.deltaTime) yield return null; if (cave == null) yield break; }
            Nexts();
        }

        // ------------------------------------------------------------ Nico and Malia

        void Poses_duellist(Player_ p, float dt)
        {
            var a = p.actor;
            a.pace = 0f;
            p.down = Mathf.MoveTowards(p.down, p.downTo, dt * 1.2f);
            a.kneel = Mathf.Clamp01(p.down) * (1f - Mathf.Clamp01(p.down - 1f));
            a.collapse = Mathf.Clamp01(p.down - 1f);
            a.hunch = 16f * a.kneel;
            a.ground = p.at; a.yaw = p.yaw;
            a.Pose(dt);
        }

        /// <summary>Nobody comes between them this time.</summary>
        IEnumerator Crosses_blades()
        {
            for (float t = 0f; t < 1.2f; t += Time.deltaTime) { yield return null; if (cave == null) yield break; }
            Quiets();
            for (float b = 0f; b < 1f; b += Time.deltaTime / 0.7f) { shade_ = b; Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (cave == null) yield break; }
            if (party != null) { party.Absent = true; party.Tick(0f, false, false); }
            allies.Clear();
            Vector3 mid = Cavern.Centre + new Vector3(0f, 0f, 2f);
            Player_ Puts__(string id, PrologueActor body, Vector3 at, float yaw) { body.pace = 0f; body.Calm(); var p = new Player_ { id = id, name = id == "me" ? "" : CompanionFile.Get(id).name.ToUpperInvariant(), actor = body, at = cave.Inside(at, 0.4f), yaw = yaw }; body.ground = p.at; body.yaw = yaw; body.Pose(0f); return p; }
            PrologueActor Cast__(string id) => PrologueActor.Cast(CompanionFile.Get(id).name, CompanionFile.Get(id).Look(catalog), catalog, inside);
            duelM = Puts__("malia", Cast__("malia"), mid + new Vector3(-1.7f, 0f, 0f), 90f);
            duelN = Puts__("nico", Cast__("nico"), mid + new Vector3(1.7f, 0f, 0f), 270f);
            duelM.on = duelN; duelN.on = duelM;
            feet = cave.Inside(mid + new Vector3(0f, 0f, -5f), 0.4f); facing = 0f; regards = mid;
            Player_ m = duelM, n = duelN;
            Action<float, float> Film(int i, bool hers)
            {
                Player_ s = hers ? m : n, l = hers ? n : m;
                Vector3 to = (l.at - s.at).normalized, off = Vector3.Cross(Vector3.up, to) * (hers ? -1f : 1f);
                return i % 2 == 0 ? (t, _) => Shoots(s.at + to * (1.5f - 0.03f * t) + off * 0.55f + new Vector3(0f, 1.52f, 0f), s.at + new Vector3(0f, 1.50f, 0f), 34f)
                    : (t, _) => Shoots(l.at + to * 0.7f + off * 0.6f + new Vector3(0f, 1.66f, 0f), s.at + new Vector3(0f, 1.42f, 0f), 38f);
            }
            IEnumerator Says__((bool malia, Crypt.Line line) q, int i) { parley = true; yield return Growls(q.line, Film(i, q.malia), q.malia ? m.name : n.name, (q.malia ? m : n).actor); }
            StartCoroutine(Shade_off());
            folk.Skip(true);
            m.actor.Wield(CompanionFile.Get("malia").arms);
            for (int i = 0; i < Pinnacle.Quarrel.Length && !skipped_; i++)
            {
                // Without what is left of him nobody asked for anybody
                yield return Says__(Pinnacle.Quarrel[i], i);
                if (cave == null) yield break;
            }
            folk.Hush(); folk.Skip(false);

            // The player is Nico from here on
            n.actor.Wield(CompanionFile.Get("nico").arms);
            var mine = walker; var myPack = pack; var myAt = feet;
            duelMe = Puts__("me", mine, feet, 0f);
            m.actor.Calm(); n.actor.Calm();
            walker = me.actor = n.actor;
            pack = null;
            Stirs();
            feet = n.at; facing = orbit = n.yaw; going = Vector2.zero; wished = dodged = 0f; placed = false; tilt = 14f;
            duels_ = true;
            var her = CompanionFile.Get("malia");
            bout.Begin(new FoeMalia(m, n, Mathf.Max(save.growth.Level, her.level), p => cave.Inside(p, 0.4f), () => duels_ && cave != null, her.arms), "YOU ARE NICO", "TO THE DEATH");
            bout.Ends = won => won ? ("MALIA DE TORO", "FALLS") : ("NICO", "FALLS");
            int said = 0;
            float over = 0f, quiet = 0f;
            bool won_ = false, over_ = false;
            while (bout.On && over < 1.2f)
            {
                if (bout.Over) { over += Time.deltaTime; won_ = bout.Won; over_ = true; }
                quiet = voice_.isPlaying ? 0f : quiet + Time.deltaTime;
                if (quiet > 0.5f && !bout.Over)
                {
                    int next = (said & 4) == 0 && bout.Fighting && bout.Theirs < 0.66f ? 2 : bout.Fighting && (said & 8) == 0 && bout.Mine < 0.5f ? 3 : bout.Fighting && (said & 16) == 0 && bout.Theirs < 0.30f ? 4 : -1;
                    if (next >= 0) { said |= 1 << next; quiet = 0f; Shouts(her.name.ToUpperInvariant(), her.villain[next], $"Companions/{her.voice}_Villain_{next + 1}", m.actor); }
                }
                yield return null;
                if (cave == null) yield break;
            }
            bout.Stop(null);
            duels_ = false;
            n.at = feet; n.yaw = facing;
            walker = me.actor = mine;
            pack = myPack;
            duelMe = null;
            feet = myAt; facing = 0f;
            m.actor.Calm(); n.actor.Calm();
            if (!over_)
            {
                // Somebody called it off, and it is not over like that
                Destroy(m.actor.gameObject); Destroy(n.actor.gameObject); duelM = duelN = null;
                yield return Crosses_blades();
                yield break;
            }
            yield return Ends_duel(won_);
        }
        IEnumerator Shade_off() { for (float b = 1f; b > 0f; b -= Time.deltaTime / 1f) { shade_ = b; yield return null; } shade_ = null; black = 0f; ui.Black = 0f; }

        void Duelling(float dt)
        {
            if (duelMe?.actor != null) Poses_duellist(duelMe, dt);
            if (duelN != null) { duelN.at = feet; duelN.yaw = facing; }
        }

        /// <summary>One of them stays there. What is left of the crew is one fewer, for good.</summary>
        IEnumerator Ends_duel(bool nicoWon)
        {
            Quiets();
            Player_ m = duelM, n = duelN, dead = nicoWon ? m : n, lives_ = nicoWon ? n : m;
            dead.down = dead.downTo = 1f;
            dead.actor.Wield(null);
            var gap = Flat(lives_.at - dead.at);
            var way = gap.sqrMagnitude > 0.01f ? new Vector3(gap.x, 0f, gap.y).normalized : Vector3.back;
            lives_.at = cave.Inside(dead.at + way * 1.5f, 0.3f);
            lives_.yaw = Direction(Flat(dead.at - lives_.at)); dead.yaw = lives_.yaw + 180f;
            regards = dead.at;
            var side = Vector3.Cross(Vector3.up, way);
            AudioDirector.Instance?.FadeMusic(0.1f, 1.2f);
            cavern.hush = 0.6f;
            var lines = nicoWon ? Pinnacle.NicoWins : Pinnacle.MaliaWins;
            folk.Skip(true);
            for (int i = 0; i < lines.Length; i++)
            {
                var (hers, line) = lines[i];
                var who = hers ? m : n;
                // The last of it is said to somebody who no longer hears it
                if (i == 1) { dead.downTo = 2f; lives_.downTo = 1f; lives_.actor.Wield(null); Sound(thud, 0.6f, 0.5f); }
                parley = true;
                if (!skipped_) yield return Growls(line, (t, _) => { if (who == dead) Shoots(dead.at + way * (1.35f - 0.03f * t) + side * 0.6f + new Vector3(0f, 0.95f, 0f), dead.at + new Vector3(0f, 1.05f, 0f), 34f); else Shoots(dead.at - way * 1.5f + side * (1.2f - 0.04f * t) + new Vector3(0f, 0.75f, 0f), lives_.at + new Vector3(0f, 1.0f, 0f), 40f); }, who.name, who.actor);
                if (cave == null) yield break;
            }
            dead.downTo = 2f; lives_.downTo = 1f;
            folk.Hush(); folk.Skip(false);
            string gone = nicoWon ? "malia" : "nico";
            save.station.duelDone = true;
            save.station.duelDead = gone;
            save.station.company.Remove(gone);
            save.party.RemoveAll(c => c.id == gone);
            party?.Steps(gone);
            ui.Notice(CompanionFile.Get(gone).name.ToUpperInvariant(), "IS DEAD", 6f, nicoWon ? "Nico won, and will never talk about it" : "Her son is waiting for her at home");
            Snapshot();
            for (float t = 0f; t < 6.2f; t += Time.deltaTime)
            {
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(dead.at + side * (3.4f + 0.3f * t) + way * 0.6f + new Vector3(0f, 1.2f + 0.45f * t, 0f), (dead.at + lives_.at) * 0.5f + new Vector3(0f, 0.5f, 0f), 44f);
                if (t > 4.8f) shade_ = Mathf.Clamp01((t - 4.8f) / 1.3f);
                yield return null;
                if (cave == null) yield break;
            }
            shade_ = 1f;
            // The dead one stays where she fell, and the other one walks beside the player again
            Destroy(lives_.actor.gameObject);
            if (lives_ == duelM) duelM = null; else duelN = null;
            dead.down = 2f;
            Stirs();
            AudioDirector.Instance?.FadeMusic(0.45f, 2f);
            cavern.hush = 0f;
            if (party != null) party.Absent = false;
            yield return null;
            if (cave == null) yield break;
            Allies();
            StartCoroutine(Shade_off());
            Turns_home();
        }

        // ------------------------------------------------------------ back to the ship, and straight on

        /// <summary>Nobody is left who wants anything from them in there. In the user's words: return to the ship, and warp to Carax.</summary>
        void Turns_home()
        {
            homeward_ = true;
            Sound(ping, 0.45f, 0.7f);
            ui.Notice("THE NEEDLE IS YOURS", "RETURN TO YOUR SHIP", 6f, "By the door you came in. Then warp to Carax");
            Snapshot();
        }

        /// <summary>Out by the door and up to the ship, over the world that they have taken. Nothing is loaded for it. From there it goes straight on to Carax, which is part 14.</summary>
        IEnumerator Falls_needle()
        {
            homeward_ = false;
            doing = Doing.Delves;
            scripted = true;
            party?.Hush(true);
            ui.Prompt(null);
            Sound(thud, 0.4f, 0.6f);
            for (float b = black; b < 1f; b += Time.deltaTime / 0.7f) { black = b; ui.Black = b; yield return null; }
            black = 1f; ui.Black = 1f; shade_ = null;
            save.station.ulmiraFallen = true;
            Told_("ulmira", 3000f);
            space.system = Pinnacle.System_;
            space.docked = false; space.ground = new Grounded(); space.stood = null;
            scripted = staged = parley = false;
            ui.Letterbox(false);
            Crumble();
            if (party != null) party.Absent = false;
            Arrive(false);
            StartCoroutine(Shades_in());
            if (!save.growth.told.Contains("ulmira.after")) save.growth.told.Add("ulmira.after");
            Says_Carax();
            // With Ulmira I gone the Catharsis is ruled from Carax: the star map and Diplomacy say so from here on
            diplomacy.Takes(Pinnacle.Prize);
            Diplomacy.Fly(save);
            folk.Gain("Ulmira I is yours. Appoint a governor under Diplomacy");
            folk.Gain("Carax is the capital of the Catharsis now");
            if (real) save.place = new Place { scene = Here };
            Snapshot();
        }

        void Says_Carax() => ui.Notice("ULMIRA I HAS FALLEN", "WARP TO CARAX", 7f, Mobile.On ? "Open the map and tap Carax\u2019s star twice. It costs no warp cells" : "M opens the map. Carax is marked, and it costs no warp cells");

        /// <summary>A save that begins out there, with Carax still before them.</summary>
        IEnumerator Looks_on(float after)
        {
            if (!ToCarax) yield break;
            yield return Quiet_(after);
            if (leaving || !ToCarax) yield break;
            if (heavens.system.id == Pinnacle.Next && !save.station.caraxReached) { Reaches_Carax(); yield break; }
            Sound(ping, 0.5f, 0.6f);
            if (heavens.system.id == Pinnacle.Next) ui.Notice("THE SIEGE OF CARAX", "LORD ZARK IS WAITING", 7f, Mobile.On ? "Open the map and tap this star to land" : "M opens the map. Choose this star to land"); else Says_Carax();
        }

        /// <summary>Every other course is closed until they have been there. True if it is taken care of.</summary>
        bool Only_Carax(StarSystem to)
        {
            if (!ToCarax || save.station.caraxReached || to == null || to == heavens.system || to.id == Pinnacle.Next) return false;
            ui.Info(to.name, "There is no way back. Lord Zark knows that Ulmira I has fallen, and he is waiting for you on Carax.", "Set the course for Sagittarius A*");
            Sound(thud, 0.5f, 0.6f);
            return true;
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>Tools > Nostravector > Path of No Return: "siege" from the door, "siegecroxian" with what is left of him, "siegedraven" before Draven, "siegeduel" with only the two of them left, "siegehome" when it is all over.</summary>
        void Rehearses_siege(string part)
        {
            var s = save.station;
            s.hakWar = s.noReturn = s.ulmiraSeen = true;
            s.croxianLaid = part is "siegedraven" or "siegeduel" or "siegehome"; s.dravenBeaten = part is "siegeduel" or "siegehome"; s.duelDone = s.ulmiraFallen = s.caraxReached = s.caraxSeen = s.zarkDown = false; s.duelDead = "";
            if (part is "siegecroxian" or "siegeduel") { s.orionGone = true; if (!s.chosenBadly.Contains(Fate.Croxian)) s.chosenBadly.Add(Fate.Croxian); s.company.Remove("croxian"); save.party.RemoveAll(c => c.id is "orion" or "croxian"); }
            foreach (string id in new[] { "nico", "malia" }) if (!s.company.Contains(id)) s.company.Add(id);
            Comes_up();
            if (part == "siegecroxian" && brood != null) { brood.Remove(); brood = null; }
            if (part == "siegedraven") feet = new Vector3(0f, 0f, 30f);
        }
#endif
    }
}
