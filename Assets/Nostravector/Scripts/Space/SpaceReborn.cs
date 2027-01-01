using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Those whom the player has anointed (Companions/Reborn.cs), wherever there is ground to stand on. Whoever is after them goes from world to world and can be
    /// followed in the list of the anointed and on the star map; where they meet it comes to a fight. And those who have settled down as residents can be
    /// challenged, with the guard that they keep: one of the guard may be anointed then, and so it begins again.
    /// </summary>
    public partial class SpaceDirector
    {
        float roamAt, huntIn = 30f, daredUntil;
        string trod = "";
        /// <summary>The one who is fighting them here now; the resident they have challenged, and who was asked and is not here yet.</summary>
        Risen prey_;
        Resident lord_, dared;
        int said_;
        bool judging;
        readonly Dictionary<string, Stranger> bodies_ = new Dictionary<string, Stranger>();

        /// <summary>The world below their feet, as "sol/mars". Empty for everywhere else.</summary>
        string Trodden => doing == Doing.Ashore && on != null && cave == null ? heavens.system.id + "/" + on.world.id : "";
        /// <summary>The story has other plans for them just now.</summary>
        bool Spared_ => save.station.Kidnapped || save.station.Blockaded || save.station.nostraLost && !save.station.woken || save.station.noReturn && !save.station.ulmiraFallen || ToCarax;

        /// <summary>Every frame: they move on, and come for the player where both of them are.</summary>
        void Tracks_(float dt)
        {
            string here = Trodden;
            if (!Spared_ && Time.time >= roamAt)
            {
                roamAt = Time.time + 8f;
                foreach (var r in save.station.risen.ToList()) if (Reborn.Roams(save, r, DateTime.UtcNow, heavens.system, here)) Seen_at(r, here);
            }
            if (here != trod)
            {
                trod = here;
                if (here.Length > 0 && save.station.risen.Find(r => r.hunts && r.at == here) is Risen waits)
                {
                    huntIn = Random.Range(22f, 40f);
                    if (!Spared_) folk.Gain($"{waits.name} is on this world too. {(waits.Kind == Reborn.Pontifex ? "He" : waits.Kind == Reborn.Sister ? "She" : "It")} knows that you are here", false);
                }
            }
            if (!(doing is Doing.Walks or Doing.Ashore) || pause.Open) return;
            if (dared != null)
            {
                if (Time.time > daredUntil || !save.residents.Contains(dared)) { dared = null; folk.Gain("Not here. Challenge them where there is room to fight", false); }
                else if (Dares(dared)) dared = null;
            }
            if (prey_ != null && bout.On && !bout.Over) Taunts_();
            if (here.Length == 0 || Storied || Spared_ || judging || bout.On || ambush.On || (huntIn -= dt) > 0f) return;
            if (!(save.station.risen.Find(r => r.hunts && r.at == here) is Risen one)) { huntIn = 3f; return; }
            huntIn = 4f;
            Comes_for(one);
        }

        void Seen_at(Risen one, string here)
        {
            if (here.Length > 0 && one.at == here)
            {
                ui.Notice($"{Reborn.Title(one.Kind).ToUpperInvariant()}  \u00b7  LV {one.level}", $"{one.name.ToUpperInvariant()} HAS LANDED HERE", 5f, $"{(one.Kind == Reborn.Pontifex ? "He" : one.Kind == Reborn.Sister ? "She" : "It")} has followed you to {on.world.name}");
                huntIn = Random.Range(16f, 30f);
                Sound(warp, 0.4f, 0.5f);
            }
            else if (Reborn.System(one) == heavens.system) folk.Gain($"{one.name} was seen {Reborn.Where(one)}", false);
        }

        // ------------------------------------------------------------ somebody they have made

        bool Comes_for(Risen one)
        {
            if (!(CompanionFile.Get(one.id) is CompanionFile file) || !(file.Look(catalog) is WandererLook look)) return false;
            if (!bodies_.TryGetValue(one.id, out var who)) bodies_[one.id] = who = new Stranger { id = "risen." + one.id, alignment = Alignment.Villain };
            who.look = look; who.risen = one; who.rank = one.level; who.held = Reborn.Arms(one.Kind); who.trade = Reborn.Title(one.Kind);
            bool again = one.kills > 0;
            if (!ambush.Faces(new Ambush.Motive
            {
                small = $"{Reborn.Title(one.Kind).ToUpperInvariant()}  \u00b7  LV {one.level}", big = $"{one.name.ToUpperInvariant()} HAS FOUND YOU",
                says = _ => { Cries(one, again ? 4 : 0); return ""; }
            }, new Resident[] { who })) return false;
            prey_ = one; lord_ = null; said_ = 0;
            huntIn = 120f;
            return true;
        }

        /// <summary>One of the five lines that they have for the cruel, with its recording.</summary>
        void Cries(Risen one, int line)
        {
            if (!(CompanionFile.Get(one.id) is CompanionFile file)) return;
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            Shouts(one.name.ToUpperInvariant(), file.villain[line], $"Companions/{file.voice}_Villain_{line + 1}", Body_(one));
        }
        PrologueActor Body_(Risen one) => Stood_(one)?.actor;
        ResidentAgent Stood_(Risen one) => ambush.pack.Around.Find(a => a.who is Stranger s && s.risen == one);

        void Taunts_()
        {
            if (voice_ != null && voice_.isPlaying) return;
            if (said_ == 0 && bout.Theirs < 0.62f) { said_ = 1; Cries(prey_, 2); }
            else if (said_ == 1 && bout.Theirs < 0.30f) { said_ = 2; Cries(prey_, 1); }
        }

        // ------------------------------------------------------------ a resident and their guard

        /// <summary>From a conversation or from the list of the anointed: they come as soon as there is room for it.</summary>
        void Dared(Resident who)
        {
            if (Helps(who)) { folk.Gain($"{Speech.Name(who.look.callsign)} is busy with your house", false); return; }
            dared = who;
            daredUntil = Time.time + 32f;
            if (Time.time - metAt < 24f) folk.Gain($"{Speech.Name(who.look.callsign)} is on the way, with {Reborn.His(Reborn.Of(who.look))} guard");
        }

        void DaresThem()
        {
            var who = talkingTo.who;
            Farewell(Reborn.Of(who.look) == Reborn.Spawn ? "It bares its teeth. That is a yes." : Reborn.Of(who.look) == Reborn.Sister ? "You want to see what I have taught them? Come, then." : "You made me. Let us see whether you can still unmake me.");
            Dared(who);
        }

        bool Dares(Resident lord)
        {
            string name = Speech.Name(lord.look.callsign), kind = Reborn.Of(lord.look);
            var all = new List<Resident> { lord };
            int level = Mathf.Max(lord.level, save.growth.Level);
            all.AddRange(Reborn.Guard(lord, level, catalog));
            if (!ambush.Faces(new Ambush.Motive
            {
                small = $"{Reborn.Title(kind).ToUpperInvariant()}  \u00b7  AND {Reborn.His(kind).ToUpperInvariant()} GUARD", big = $"YOU HAVE CHALLENGED {name.ToUpperInvariant()}",
                says = r => r == lord ? kind == Reborn.Spawn ? "" : "Guard! To me!" : kind == Reborn.Spawn ? "" : r.look.gender == Gender.Female ? $"For {name}!" : "You will not touch them!",
                after = (r, won) => r == lord && kind != Reborn.Spawn ? won == true ? "You were faster the first time." : won == false ? "Still you. It is always you." : "Another day, then." : ""
            }, all)) return false;
            lord_ = lord; prey_ = null;
            return true;
        }

        // ------------------------------------------------------------ what comes of it

        /// <summary>A fight of these is over. False for everybody else’s, which brings what it always does.</summary>
        bool Reckons(bool won)
        {
            if (ambush.Own == null)
            {
                // Soldiers on patrol, as in the browser game: whoever led them may be anointed
                if (won && ambush.Patrol && save.chapter == Loyalists.From && save.station.jamesBeaten && ambush.Came.OfType<Stranger>().FirstOrDefault(s => s.imperia) is Stranger first && Reborn.Hunter(save.station, Reborn.Becomes(first)) == null)
                    StartCoroutine(Judges_guard(new List<Resident> { first }, null));
                return false;
            }
            if (prey_ is Risen one)
            {
                prey_ = null;
                if (won) { StartCoroutine(Judges_hunter(one)); return true; }
                int was = one.level;
                Reborn.Wins(one);
                one.since = DateTime.UtcNow.Ticks;
                huntIn = Random.Range(170f, 260f);
                ui.Notice($"{one.name.ToUpperInvariant()} LEAVES YOU FOR DEAD", $"STRONGER THAN BEFORE  \u00b7  LV {was} \u2192 {one.level}", 6f, $"{char.ToUpperInvariant(Reborn.He(one.Kind)[0])}{Reborn.He(one.Kind).Substring(1)} has beaten you {Reborn.Beat(one)}, and grows with every time");
                Snapshot();
                return true;
            }
            if (lord_ is Resident lord)
            {
                lord_ = null;
                if (won) StartCoroutine(Judges_guard(ambush.Came.Where(r => r != lord).ToList(), lord));
                else folk.Gain($"{Speech.Name(lord.look.callsign)} and {Reborn.His(Reborn.Of(lord.look))} guard have beaten you", false);
            }
            return true;
        }

        /// <summary>The bout has ended, they are on their knees, and the question stands. What was chosen comes back through it.</summary>
        IEnumerator Asks(string title, Color colour, string about, string line, List<ResidentAgent> kneel, List<(string, Action)> says, Func<bool> chosen)
        {
            Attends(true);
            folk.Skip(false);
            answer = null;
            askedAt = Time.unscaledTime;
            if (kneel.Count > 0) ambush.pack.Attend(kneel[0]);
            folk.Ask(title, colour, about, line, says.ToArray());
            while (!chosen() && attends)
            {
                // Nobody walks away from this one
                answer = null;
                foreach (var a in kneel) if (a.actor != null) a.actor.kneel = Mathf.MoveTowards(a.actor.kneel, 1f, Time.deltaTime * 2.4f);
                yield return null;
            }
            folk.StopTalking();
            yield return null;
        }

        IEnumerator Judges_hunter(Risen one)
        {
            judging = ambush.Keeps = true;
            while (bout.On) yield return null;
            var stood = Stood_(one);
            var kneel = new List<ResidentAgent>();
            if (stood != null) kneel.Add(stood);
            var file = CompanionFile.Get(one.id);
            string him = Reborn.Him(one.Kind), line = file.hero[0];
            int chosen = -1;
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            var clip = Resources.Load<AudioClip>($"Companions/{file.voice}_Hero_1");
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            stood?.actor.Body.Speak(voice_, line, clip != null ? clip.length : 3f);
            yield return Asks($"Decide {Reborn.His(one.Kind)} fate", Light_(one.Kind), $"{one.name}  \u00b7  {Reborn.Title(one.Kind)}  \u00b7  Level {one.level}", line, kneel,
                new List<(string, Action)> { ("Rise, and come with me.", () => chosen = 0), ($"Kill {him}.", () => chosen = 1), ($"Let {him} go.", () => chosen = 2) }, () => chosen >= 0);
            Attends(false);
            var at = stood?.actor != null ? stood.actor.ground : feet + Ahead3_(facing) * 2f;
            float yaw = stood?.actor != null ? stood.actor.yaw : facing + 180f;
            if (chosen == 1) { walker.Attack(); Sound(swing, 0.8f, 0.8f); yield return new WaitForSeconds(0.7f); }
            Sound(warp, 0.6f, 0.6f);
            Beam.Flash(at);
            ambush.Leave();
            if (chosen == 0)
            {
                Reborn.Joins(save, one);
                party?.Join(one.id, at, yaw);
                ui.Notice(one.name.ToUpperInvariant(), "JOINS YOUR CREW", 6f, $"{Reborn.Title(one.Kind)}  \u00b7  level {one.level}");
            }
            else if (chosen >= 0)
            {
                Reborn.Ends(save, one);
                ui.Notice(one.name.ToUpperInvariant(), chosen == 1 ? $"IS DEAD" : $"GOES {(one.Kind == Reborn.Spawn ? "ITS" : one.Kind == Reborn.Sister ? "HER" : "HIS")} OWN WAY", 4.5f, chosen == 1 ? "You can anoint another one now" : "Nobody has ever let one of them go");
            }
            judging = false;
            Snapshot();
        }

        /// <param name="lord">The resident whose guard they were. Null for soldiers on patrol.</param>
        IEnumerator Judges_guard(List<Resident> beaten, Resident lord)
        {
            judging = ambush.Keeps = true;
            while (bout.On) yield return null;
            var kneel = ambush.pack.Around.Where(a => beaten.Contains(a.who)).ToList();
            var says = new List<(string, Action)>();
            var hunters = new List<Risen>();
            int chosen = -1;
            for (int i = 0; i < beaten.Count; i++)
            {
                int which = i;
                string kind = Reborn.Becomes(beaten[i]);
                if (Reborn.Hunter(save.station, kind) is Risen other) { if (!hunters.Contains(other)) hunters.Add(other); continue; }
                // Two of a brood are all the same to look at
                if (kind == Reborn.Spawn) { if (says.Count == 0) says.Add(("Anoint one of them.", () => chosen = which)); }
                else says.Add(($"Anoint {Speech.Name(beaten[i].look.callsign)}. ({Reborn.Title(kind)})", () => chosen = which));
            }
            bool can = says.Count > 0;
            says.Add((beaten.Count > 1 ? "Leave them." : "Leave it at that.", () => chosen = 99));
            string first = beaten.Count > 0 ? Reborn.Becomes(beaten[0]) : Reborn.Pontifex, whose = lord != null ? Speech.Name(lord.look.callsign) : "";
            string line = can ? first == Reborn.Spawn ? Hatchery.Waits : "Whatever you are going to do, do it." : "They are on their knees, but not for you to take.";
            if (hunters.Count > 0) line += $" ({string.Join(" and ", hunters.Select(h => h.name))} {(hunters.Count == 1 ? "is" : "are")} still after you. Only one of each kind can be.)";
            yield return Asks("Decide what becomes of them", Light_(first), lord != null ? first == Reborn.Spawn ? $"The brood of {whose}" : $"The guard of {whose}" : $"{Speech.Name(beaten[0].look.callsign)}  \u00b7  Terra Imperia", line, kneel, says, () => chosen >= 0);
            Attends(false);
            if (chosen >= 0 && chosen < beaten.Count)
            {
                var who = beaten[chosen];
                string kind = Reborn.Becomes(who), name = kind == Reborn.Spawn ? Hatchery.Christens() : Speech.Name(who.look.callsign);
                Sound(warp, 0.8f, 0.5f); Sound(ping, 0.6f, 0.5f);
                folk.Flare();
                var made = Reborn.Makes(save, kind, name, "", whose);
                // They get some way off first, and then they come back
                made.since = DateTime.UtcNow.AddMinutes(-6).Ticks;
                if (kind == Reborn.Spawn) ui.Notice("YOU HAVE GIVEN IT A NAME", name.ToUpperInvariant(), 6f, "It is gone before you can say it twice. It will come for you, wherever you are");
                else ui.Notice($"{name.ToUpperInvariant()} GETS UP AGAIN", Reborn.Title(kind).ToUpperInvariant(), 6f, $"{(kind == Reborn.Sister ? "She" : "He")} will hunt you from world to world. Follow {Reborn.Him(kind)} under The anointed, among your companions");
            }
            foreach (var a in kneel) if (a.actor != null) Beam.Flash(a.actor.ground);
            ambush.Leave();
            judging = false;
            Snapshot();
        }

        static Vector3 Ahead3_(float degrees) => new Vector3(Mathf.Sin(degrees * Mathf.Deg2Rad), 0f, Mathf.Cos(degrees * Mathf.Deg2Rad));
        static Color Light_(string kind) => kind == Reborn.Pontifex ? Cygnus.Pontifex.light : kind == Reborn.Sister ? Cygnus.Sister.light : Hatchery.Light;

        // ------------------------------------------------------------ the list of them

        /// <summary>Everybody whom they have anointed, and where each of them is now.</summary>
        void OpenRisen()
        {
            if (Busy) return;
            var now = DateTime.UtcNow;
            var p = new CraftPage { title = "THE ANOINTED", foot = "As many as you like can serve you. Only one Pontifex, one Sister and one Spawn can be after you at a time.", empty = "You have not anointed anybody yet." };
            var story = save.station;
            var after = story.risen.Where(r => r.hunts).ToList();
            var crew = Reborn.Crew(story).ToList();
            var lords = Reborn.Settled(save).ToList();
            if (after.Count > 0) p.rows.Add(new CraftRow { heading = true, label = "AFTER YOU" });
            foreach (var r in after)
            {
                var one = r;
                var star = Reborn.System(one);
                p.rows.Add(new CraftRow
                {
                    label = one.name, note = Reborn.Spot(one),
                    about = $"{Reborn.Title(one.Kind)}\n\nLevel {one.level}\nHas beaten you: {Reborn.Beat(one)}\n\nNow: {Reborn.Where(one)}, {Reborn.Since(one, now)}.\n\n{(one.at == Trodden && Trodden.Length > 0 ? "On this world, and looking for you." : "Every time that you are beaten makes them much stronger. Go there, or wait: they come to you.")}" + (star != null ? "\n\nChoose them to see it on the star map." : ""),
                    chosen = () => { if (star == null) { folk.Gain($"Nobody knows where {one.name} is just now", false); return; } Stow(); OpenMap(); if (pointed != star) { ui.Choose(star); Points(star); } }
                });
            }
            if (crew.Count > 0) p.rows.Add(new CraftRow { heading = true, label = "IN YOUR CREW" });
            foreach (var r in crew)
            {
                var one = r;
                var file = CompanionFile.Get(one.id);
                var bond = story != null && file != null ? save.standing.Known(one.id) : null;
                string where = Whereabouts(one);
                p.rows.Add(new CraftRow
                {
                    label = one.name, note = where,
                    about = $"{Reborn.Title(one.Kind)}\n\nLevel {(file != null ? Levels.Companion(save.growth, file) : one.level)}\nHad beaten you: {Reborn.Beat(one)}" + (bond != null ? $"\n\nAlignment: {Morals.Named(file, bond.at)} ({Morals.Number(bond.at)})\nInfluence: {bond.influence:0}" : "") + $"\n\nNow: {where}.",
                    chosen = () => ShowRisen(one)
                });
            }
            if (lords.Count > 0) p.rows.Add(new CraftRow { heading = true, label = "RESIDENTS, WITH A GUARD OF THEIR OWN" });
            foreach (var r in lords)
            {
                var one = r;
                string words_ = lives.Words(one, now);
                p.rows.Add(new CraftRow
                {
                    label = Speech.Name(one.look.callsign), note = Loosely(words_),
                    about = $"{Reborn.Title(Reborn.Of(one.look))}\n\nLevel {one.level}\n\nNow: {words_}.\n\nChallenge them and their guard. When all of them are beaten you can anoint one of the guard, who hunts you then as the others did.",
                    chosen = () => ShowLord(one)
                });
            }
            if (p.rows.Count == 0) p.rows.Add(new CraftRow { label = "Nobody yet", dim = true, about = "Beat a soldier of Terra Imperia aboard the Cygnus or the leader of a patrol in Chapter III, or a Spawn under Ulmira I in Chapter IV. Whoever goes down on one knee can be anointed." });
            p.rows.Add(new CraftRow { label = "Back", chosen = () => { Stow(); if (Mates.Any()) OpenOrders(); } });
            Sheet(Page.Orders, p);
        }

        /// <summary>The short form for the end of a line.</summary>
        static string Loosely(string words) => words.Length > 26 ? words.Substring(0, 25).TrimEnd() + "\u2026" : words;

        string Whereabouts(Risen one) => space.state?.Away(one.id) == true ? "away on your behalf" : one.rests ? "on the ship" : "with you";

        void ShowRisen(Risen one)
        {
            var file = CompanionFile.Get(one.id);
            if (file == null || one.hunts) { OpenRisen(); return; }
            string him = Reborn.Him(one.Kind);
            bool away = space.state?.Away(one.id) == true, full = save.residents.Count >= Residents.Most;
            var p = new CraftPage { title = one.name.ToUpperInvariant(), foot = $"{Reborn.Title(one.Kind)}, level {Levels.Companion(save.growth, file)}. Now {Whereabouts(one)}." };
            if (one.rests) p.rows.Add(new CraftRow { label = "Bring along", about = $"{one.name} walks with you again, wherever you land.", chosen = () => { one.rests = false; party?.Join(one.id, feet + Ahead3_(facing + 90f) * 2f, facing); folk.Gain($"{one.name} comes along"); Snapshot(); ShowRisen(one); } });
            else p.rows.Add(new CraftRow { label = "Leave on the ship", dim = away, about = $"{one.name} stays aboard, until you want {him} back.", chosen = () => { if (away) { folk.Gain($"{one.name} is away", false); return; } one.rests = true; party?.Steps(one.id); folk.Gain($"{one.name} stays on the ship"); Snapshot(); ShowRisen(one); } });
            p.rows.Add(new CraftRow
            {
                label = "Make a resident", dim = away || full,
                about = full ? $"There are {Residents.Most} residents already." : away ? $"{one.name} is away on your behalf. Call {him} back first." : $"{one.name} leaves your crew for good, and lives in this world like everybody else, with a guard of {Reborn.His(one.Kind)} own. Whoever beats them all can anoint one of that guard.",
                chosen = () => { if (away || full) return; SurelySettles(one); }
            });
            p.rows.Add(new CraftRow { label = "Back", chosen = OpenRisen });
            Sheet(Page.Orders, p);
        }

        void SurelySettles(Risen one)
        {
            var p = new CraftPage { title = $"{one.name.ToUpperInvariant()}, A RESIDENT?", foot = "This cannot be taken back." };
            p.rows.Add(new CraftRow { label = "Yes, let them settle down", about = $"{one.name} gives back what you lent, and leaves your crew for good.", chosen = () => { Stow(); Settles_down(one); } });
            p.rows.Add(new CraftRow { label = "No", chosen = () => ShowRisen(one) });
            Sheet(Page.Orders, p);
        }

        void Settles_down(Risen one)
        {
            if (space.state?.Away(one.id) == true || save.residents.Count >= Residents.Most) return;
            party?.Leaves(one.id);
            if (Reborn.Settles(save, one) is Resident r) SendsIn(r);
        }

        void ShowLord(Resident one)
        {
            string name = Speech.Name(one.look.callsign), kind = Reborn.Of(one.look);
            var p = new CraftPage { title = name.ToUpperInvariant(), foot = $"{Reborn.Title(kind)}, level {one.level}. Now {lives.Words(one, DateTime.UtcNow)}." };
            p.rows.Add(new CraftRow { label = $"Challenge {name} and {Reborn.His(kind)} guard", about = "Three against one, and it is no friendly bout. They come to where you are. Beat them all, and you can anoint one of the guard.", chosen = () => { Stow(); if (doing is Doing.Walks or Doing.Ashore) Dared(one); else folk.Gain("Land somewhere first", false); } });
            p.rows.Add(new CraftRow { label = "Back", chosen = OpenRisen });
            Sheet(Page.Orders, p);
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>Tools > Nostravector > Path of No Return: a hunter lands where the player is, or a resident who was anointed once waits with their guard.</summary>
        IEnumerator Rehearses_risen(bool lord)
        {
            var s = save.station;
            s.hakWar = s.noReturn = s.ulmiraSeen = s.croxianLaid = s.dravenBeaten = s.duelDone = s.ulmiraFallen = s.caraxReached = true;
            foreach (var r in s.risen.ToList()) Reborn.Ends(save, r);
            diplomacy.Takes(Pinnacle.Prize);
            // On foot, by the ship at the spaceport of Ulmira
            var m = Metropolis.All.First(q => q.id == Gaol.City);
            var pad = m.At(m.Pad);
            space.ground = new Grounded { world = Gaol.World, x = pad.x, y = pad.y, z = pad.z, yaw = 180f };
            black = 1f; ui.Black = 1f;
            yield return null;
            StartCoroutine(WakeAshore(heavens.bodies.Find(b => b.world.id == Gaol.World)));
            while (doing != Doing.Ashore || walker == null) yield return null;
            metAt = -99f;
            if (!lord)
            {
                var one = Reborn.Makes(save, Reborn.Sister, Loyalists.Somebody(true, 7), Trodden);
                trod = Trodden;
                Seen_at(one, Trodden);
                huntIn = 10f;
                yield break;
            }
            var made = Reborn.Makes(save, Reborn.Pontifex, Loyalists.Somebody(false, 12), "");
            Reborn.Joins(save, made);
            if (!(Reborn.Settles(save, made) is Resident lives_)) yield break;
            SendsIn(lives_);
            yield return new WaitForSeconds(7f);
            Dared(lives_);
        }
#endif
    }
}
