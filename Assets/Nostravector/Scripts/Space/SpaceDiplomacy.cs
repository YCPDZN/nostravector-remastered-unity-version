using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Diplomacy, from Chapter III on: the sheet with the realms, the wars, the colonies and the crew, and what a war is like. Their ships look
    /// for the player wherever they live, their stations do not serve them, and on every world of theirs a governor and a garrison come to the
    /// ship. Whoever beats them has taken the world. The rules are in Diplomacy.cs.
    /// </summary>
    public partial class SpaceDirector
    {
        Diplomacy diplomacy;
        static readonly string[] Matters = { "Factions", "Wars", "Colonies", "Crew" };
        int matter;
        /// <summary>Seconds until the garrison of the world they stand on comes, and which world that is.</summary>
        float garrisonIn, declareIn = 12f;
        Heavens.Body garrisoned;

        bool Diplomatic => save.chapter >= 3;

        void OpensDiplomacy()
        {
            diplomacy = new Diplomacy(save)
            {
                Tell = (small, big, more) => Tells_(5f, () => { ui.Notice(small.ToUpperInvariant(), big, 5f, more); Sound(beep, 0.35f, 0.7f); }),
                Exiled = Exiles_,
                Say = (text, good) => { if (doing == Doing.Flies) ui.Gain(text); else folk.Gain(text, good); },
                Teach = Teach
            };
        }

        // ------------------------------------------------------------ every frame

        void Diplomats(float dt)
        {
            if (!Diplomatic || diplomacy == null) return;
            bool free = !Busy && !pause.Open && !Pocketed && !ui.SheetOpen && !ui.MapOpen && cave == null;
            if (Warned && !diplomacy.State.declared && free && foes.Count == 0 && (declareIn -= dt) <= 0f) { Sound(thud, 0.8f, 0.5f); diplomacy.Invaded(); Snapshot(); }
            if (free && diplomacy.Pay(dt)) Snapshot();
            if (free && diplomacy.March(dt)) Snapshot();
            Worlds_(dt, free);
            Garrisons(dt, free);
        }

        // ------------------------------------------------------------ their worlds

        /// <summary>Where the story has a place of its own nobody else steps in.</summary>
        bool Storied => cave != null || court != null || city != null || reactor != null || hermit != null || bunker != null || manor != null;

        void Garrisons(float dt, bool free)
        {
            if (doing != Doing.Ashore) { garrisoned = null; return; }
            if (on != garrisoned) { garrisoned = on; garrisonIn = 12f; announced = false; }
            bool raided = on != null && diplomacy.AttackedAt(heavens.system, on.world);
            var f = on == null || Storied ? null : diplomacy.Enemy(heavens.system, on.world);
            if (on == null || Storied || f == null && !raided) return;
            if (!free || ambush.On || !ambush.Calm()) return;
            garrisonIn -= dt;
            if (raided)
            {
                if (!announced && garrisonIn < 9f) { announced = true; ui.Notice($"{on.world.name.ToUpperInvariant()}  \u00b7  YOUR WORLD", $"{diplomacy.Attackers.ToUpperInvariant()} {(diplomacy.Attacker == null ? "ARE" : "IS")} HERE", 5f, "Beat them, and it stands"); }
                if (garrisonIn <= 0f) garrisonIn = ambush.Defend(Plunderers(on.world), diplomacy.Attackers, true) ? 60f : 3f;
                return;
            }
            string whose = diplomacy.NameOf(f);
            if (!announced && garrisonIn < 9f)
            {
                announced = true;
                ui.Notice($"{on.world.name.ToUpperInvariant()}  \u00b7  {whose.ToUpperInvariant()}", $"{(f.empire != null && diplomacy.Capital(f) == Diplomacy.Key(heavens.system, on.world) ? f.head.ToUpperInvariant() : "GOVERNOR " + Governor(f, on.world).ToUpperInvariant())} IS COMING", 5f, "Defeat them, and the world is taken");
            }
            if (garrisonIn > 0f) return;
            // Whoever is beaten by them, or runs, has a while before they come again
            if (ambush.Defend(Garrison(f, on.world), whose)) garrisonIn = 75f; else garrisonIn = 3f;
        }
        bool announced;

        static string Governor(Faction f, StarWorld w) => f.empire != null && f.empire.capital.EndsWith("/" + w.id, StringComparison.Ordinal) ? f.empire.leader : f.governors.Length == 0 ? Loyalists.Somebody(w.seed % 2 == 0, Mathf.Abs(w.seed) % 97) : f.governors[w.id == "venus" ? 1 : (int)(Residents.Hash(w.id + "|governor") * f.governors.Length) % f.governors.Length];

        /// <summary>The governor first, and then the guards.</summary>
        List<Stranger> Garrison(Faction f, StarWorld w)
        {
            if (f.empire != null) return Court_(f, w);
            bool seat = Diplomacy.Key(heavens.system, w) == diplomacy.Capital(f);
            int level = save.growth.Level;
            var those = new List<Stranger>();
            for (int i = 0; i < (seat ? 5 : 3); i++)
            {
                string id = $"garrison.{heavens.system.id}.{w.id}.{i}";
                Stranger one;
                if (f.id == Faction.Imperia) { one = Loyalists.Soldier(i * 5, level, catalog); one.id = id; }
                else one = Stranger.Made(id, f.species, false, words.Words, catalog, i);
                one.imperia = false;
                one.alignment = Alignment.Neutral;
                one.trade = i == 0 ? $"the governor of {w.name}" : "a guard of the governor";
                one.rank = i == 0 ? Mathf.Max(12, level + (seat ? 4 : 2)) : Mathf.Max(8, level - 1);
                if (i == 0) one.look.callsign = Governor(f, w).ToUpperInvariant();
                those.Add(one);
            }
            return those;
        }

        /// <summary>It is over, down there.</summary>
        void Held(bool won, int many)
        {
            if (!won || on == null) return;
            var world = on.world;
            if (ambush.Landed)
            {
                if (diplomacy.Mine(heavens.system, world) is Dominion d && diplomacy.AttackedAt(heavens.system, world)) diplomacy.Ends(d, true, true);
                Snapshot();
                return;
            }
            hangar.Earn(400 + 200 * many);
            folk.Gain($"+{400 + 200 * many} credits");
            diplomacy.Occupy(heavens.system, world);
            Snapshot();
        }

        // ------------------------------------------------------------ their ships

        static readonly string[] Hails =
        {
            "You are at war with us, wanderer, and you are in our sky.", "Cut your engines. This is the only time we will say it.", "All ships, that is the one. Weapons free.", "You should have stayed at the table.",
            "We have orders about you. They are short.", "Nobody declares war on us and flies home."
        };
        static readonly string[] Sinking = { "I am hit, I am going down!", "Tell them we held the line!", "We need more ships out here!", "Break off, break off!" };

        /// <summary>One of the realms they are at war with that has ships here.</summary>
        Faction Prowling()
        {
            if (!Diplomatic || diplomacy == null) return null;
            var those = diplomacy.Hunting(heavens.system);
            return those.Count == 0 ? null : those[Random.Range(0, those.Count)];
        }

        /// <summary>The player has gone to war with somebody who lives in this system. Asked every frame, and looked up every second.</summary>
        bool Stalked
        {
            get
            {
                if (Time.time < prowledAt) return prowled;
                prowledAt = Time.time + 1f;
                return prowled = Diplomatic && diplomacy != null && diplomacy.State.wars.Count > 0 && diplomacy.Hunting(heavens.system).Exists(f => !diplomacy.War(f).theirs);
            }
        }
        bool prowled;
        float prowledAt;

        /// <summary>A patrol of theirs has found the player.</summary>
        void Patrol(Faction f)
        {
            int many = Mathf.Clamp(2 + (Random.value < 0.45f ? 1 : 0) + (space.kills > 25 ? 1 : 0), 2, 4);
            var ahead = heading * Vector3.forward;
            // Whoever was lent to them flies with them now
            var lent = diplomacy.State.envoys.Find(e => e.to == f.id && !e.rules);
            for (int i = 0; i < many; i++)
            {
                var side = Quaternion.AngleAxis(i * 360f / many + Random.Range(-20f, 20f), ahead) * (heading * Vector3.up);
                var at = here + (double3)(float3)(ahead * Random.Range(900f, 1500f) + side * Random.Range(260f, 620f));
                bool friend = i == 0 && lent != null;
                var ship = Join(at, Quaternion.LookRotation((Vector3)(float3)(here - at)), false, false, Raiders.Navy(f, Random.Range(1, 99999)));
                ship.side = f;
                if (!friend) continue;
                ship.pilot = lent.who;
                ship.whole = ship.hull *= 1.6f;
            }
            if (pulsing) { pulsing = false; speed = Mathf.Min(speed, Ship.speed); }
            Sound(warp, 0.7f, 0.6f);
            shake = 0.7f;
            string who = lent != null ? CompanionFile.Get(lent.who)?.name : null;
            ui.Notice(diplomacy.War(f).aim == WarAim.Crush ? diplomacy.NameOf(f).ToUpperInvariant() : f.fleet.ToUpperInvariant(), $"{many} SHIPS", 4f, who != null ? $"{who} flies one of them. Shoot it down, and they come home" : "Each of them is worth 6 war score");
            Say(f.fleet.ToUpperInvariant(), Hails);
        }

        /// <summary>A ship of theirs has broken up.</summary>
        void Sunk(Foe f)
        {
            if (f.pilot != null) diplomacy.Rescued(f.pilot);
            diplomacy.Score(f.side, Diplomacy.PerShip, f.side.fleet + " ship shot down");
        }

        /// <summary>The desks of a realm they are at war with stay closed.</summary>
        bool Closed(SpaceStation s)
        {
            if (!Diplomatic || diplomacy == null || s.kind == SpaceStation.Kind.Den || !(diplomacy.Refuses(s.system, s.world) is Faction f)) return false;
            folk.Gain($"{diplomacy.NameOf(f)} does not trade with whoever it is at war with", false);
            Sound(thud, 0.3f, 1.4f);
            return true;
        }

        // ------------------------------------------------------------ the sheet

        void OpenDiplomacy()
        {
            if (Busy) return;
            if (!Diplomatic) { folk.Gain("Nobody asks for your opinion yet. Diplomacy begins in Chapter III", false); return; }
            ShowMatter(matter);
        }

        void ShowMatter(int which)
        {
            matter = which;
            var p = new CraftPage { title = "DIPLOMACY", tabs = Matters, tab = which, turn = ShowMatter, foot = $"{diplomacy.Realm}  \u00b7  {space.credits:N0} credits" };
            if (which == 0) Factions(p); else if (which == 1) Wars(p); else if (which == 2) Colonies(p); else Crew(p);
            Sheet(Page.State, p);
        }

        static CraftRow Heading(string label) => new CraftRow { heading = true, label = label };
        CraftRow Back(Action to) => new CraftRow { label = "Back", chosen = to };

        /// <summary>After something was done: the save, and the page as it is now.</summary>
        void Done(Action then) { Snapshot(); then(); }

        string Standing(Faction f)
        {
            string name = diplomacy.Realm;
            if (diplomacy.War(f) == null && Bound(f) is string bound) return bound;
            return diplomacy.War(f) is Conflict w ? w.won ? "surrendered" : $"at war  {w.score:0}/100" : diplomacy.Of(f) switch
            {
                Terms.Destroyed => "annihilated", Terms.Crushed => "resistance crushed", Terms.Subjugated => "resisting your rule", Terms.Vassal => "your puppet", Terms.Tributary => "pays you tribute", Terms.Restored => "restored", _ => "at peace"
            };
        }

        string Describe(Faction f)
        {
            var t = diplomacy.Treaty(f);
            var terms = diplomacy.Of(f);
            if (terms is Terms.Destroyed or Terms.Crushed) return "Gone. Their worlds are your colonies now.";
            if (diplomacy.Ended(f)) return f.id == "sol" ? $"Gone. {Faction.Get(Diplomacy.Terran)?.head} took the Federation over, and it is the Terran Empire now. It stands again if that loses Earth." : $"Gone: {Bound(f)}.";
            string about = terms == Terms.Subjugated ? $"They fight on in their old space: their fighters jump you there, and your colonies there are restless. Your governors never complain." : $"Led by {diplomacy.Leader(f)}. {Counted(diplomacy.Holds(f).Count)}.{(diplomacy.Seat(f) is { Length: > 0 } seat ? $"\nCapital: {seat}." : "")}";
            if (terms == Terms.Tributary) about += $"\n\nThey pay you {diplomacy.Tribute(f):N0} credits every {Diplomacy.Tributes / 60} minutes of play. {t.paid:N0} so far.";
            var serving = diplomacy.State.envoys.Where(e => e.to == f.id && !e.rules).Select(e => CompanionFile.Get(e.who)?.name).Where(n => n != null).ToList();
            if (serving.Count > 0) about += $"\n\nServing them: {string.Join(", ", serving)}.";
            if (diplomacy.War(f) is Conflict w)
            {
                if (w.won) return about + "\n\nThey have surrendered. Choose who rules them for you, and what they are called.";
                about += $"\n\nWar of {Diplomacy.Called(w.aim)}, {w.score:0} of 100. " + (w.aim == WarAim.Crush ? "Shoot down their fighters in their old space." : "Shoot down their ships in their space (+6). Land on one of their worlds and beat its governor to take it (+15, their capital +25).");
                if (w.held.Count > 0) about += $"\n\nTaken: {string.Join(", ", w.held.Select(h => Diplomacy.At(h).world?.name).Where(n => n != null).Take(12))}{(w.held.Count > 12 ? " and others" : "")}.";
                if (w.theirs) about += "\n\nTerra Imperia declared this war on you. Hawthorne will not make peace, and it does not end before he does.";
                else if (w.beside.Length > 0) about += $"\n\nThey came when {diplomacy.NameOf(Faction.Get(w.beside))} called, and leave the war with them.";
            }
            else if (terms == Terms.None && diplomacy.Beside(f).ToList() is { Count: > 0 } allies) about += $"\n\n{string.Join(" and ", allies.Select(diplomacy.NameOf)).Replace(" The ", " the ")} would come to their side.";
            if (f.empire != null && diplomacy.Court(f.empire) is { Length: > 0 } court) about += "\n\n" + court;
            if (Bound(f) is string tie) about += $"\n\nThey are the {tie}.";
            about += Feuding(f);
            return about;
        }
        static string Counted(int worlds) => worlds == 1 ? "1 world" : $"{worlds} worlds";

        void Factions(CraftPage p)
        {
            p.rows.Add(Heading("THE REALMS"));
            foreach (var f in diplomacy.Realms.ToList()) { var one = f; p.rows.Add(new CraftRow { label = diplomacy.NameOf(f), note = Standing(f), about = Describe(f), dim = diplomacy.Of(f) is Terms.Destroyed or Terms.Crushed, chosen = () => ShowFaction(one, 0) }); }
            Crowning(p);
            p.rows.Add(Heading("YOUR OWN"));
            p.rows.Add(new CraftRow { label = "Name", note = diplomacy.Realm, about = "What stands on the maps wherever your flag flies.", chosen = () => folk.Sheet.Write("YOUR REALM", "What is it called?", diplomacy.State.realm, 40, text => { diplomacy.Rename(text); Done(() => ShowMatter(0)); }) });
            p.rows.Add(new CraftRow { label = "Colour", note = diplomacy.Paint.name, about = "The colour of your realm on the maps. Choose it for the next one.", chosen = () => { diplomacy.Repaint(); Done(() => ShowMatter(0)); } });
        }

        void Wars(CraftPage p)
        {
            p.empty = "You are at peace with everybody, and nobody else is at war. A war is declared under Factions.";
            if (diplomacy.State.wars.Count > 0) p.rows.Add(Heading("YOURS"));
            foreach (var f in diplomacy.Realms.Where(f => diplomacy.War(f) != null).ToList()) { var one = f; p.rows.Add(new CraftRow { label = diplomacy.NameOf(f), note = Standing(f), about = Describe(f), chosen = () => ShowFaction(one, 1) }); }
            Feuds_(p);
        }

        /// <summary>One of the realms, and everything that can be done about it.</summary>
        void ShowFaction(Faction f, int from)
        {
            string name = diplomacy.NameOf(f);
            var p = new CraftPage { title = name.ToUpperInvariant(), foot = Standing(f) };
            void Again() => ShowFaction(f, from);
            void Offer(WarAim aim, string label) => p.rows.Add(new CraftRow { label = label, about = Diplomacy.About(aim, f), chosen = () => ShowWarning(f, aim, from) });
            var w = diplomacy.War(f);
            var terms = diplomacy.Of(f);
            if (w != null && w.won)
            {
                p.rows.Add(new CraftRow { label = diplomacy.Head(f), note = "their own", about = $"{diplomacy.Head(f)} keeps the throne, and answers to you.", chosen = () => Crowns(f, null) });
                foreach (var m in Mates.ToList()) { var one = m; p.rows.Add(new CraftRow { label = m.name, note = "companion", about = $"{m.name} leaves your crew to rule {name} for you, until you release it.", chosen = () => Crowns(f, one.id) }); }
            }
            else if (w != null)
            {
                p.rows.Add(new CraftRow { label = "How it stands", note = $"{w.score:0}/100", about = Describe(f) });
                if (!w.theirs) p.rows.Add(new CraftRow { label = "Make peace", about = "The worlds you have taken go back to them.", chosen = () => { diplomacy.Peace(f); Done(Again); } });
            }
            else if (diplomacy.Ended(f))
            {
                p.rows.Add(new CraftRow { label = "What became of them", about = Describe(f) });
                if (f.id != "sol") p.rows.Add(new CraftRow
                {
                    label = "Restoration", note = $"{Diplomacy.Restoring:N0}", dim = space.credits < Diplomacy.Restoring, about = "Pay for their return. They rise again, and every world that was theirs is theirs once more.",
                    chosen = () => { if (diplomacy.Revives(f)) Done(Again); else folk.Gain($"That takes {Diplomacy.Restoring:N0} credits", false); }
                });
            }
            else if (save.station.usurper && terms is Terms.Destroyed or Terms.Crushed) { p.rows.Add(new CraftRow { label = "Nobody is left", about = $"Everything that was theirs is yours. {Diplomacy.Head_of(f)} died in the throne room of Carax." }); Frees(); }
            else if (terms is Terms.Destroyed or Terms.Crushed)
                p.rows.Add(new CraftRow
                {
                    label = "Restoration", note = $"{Diplomacy.Restoring:N0}", dim = space.credits < Diplomacy.Restoring, about = $"Pay for the {f.people} Restoration. They rise again, and take back the worlds you took from them.",
                    chosen = () => { if (diplomacy.Restore(f)) Done(Again); else folk.Gain($"That takes {Diplomacy.Restoring:N0} credits", false); }
                });
            else if (terms == Terms.Subjugated) { Offer(WarAim.Crush, "War: crush the resistance"); Frees(); }
            else
            {
                p.rows.Add(new CraftRow { label = "Who they are", note = Counted(diplomacy.Holds(f).Count), about = Describe(f) });
                if (terms == Terms.Tributary) p.rows.Add(new CraftRow { label = "End the tribute", about = "They keep what is theirs from now on.", chosen = () => { diplomacy.Release(f); Done(Again); } });
                if (terms == Terms.Vassal)
                {
                    p.rows.Add(new CraftRow { label = "Rename them", note = name, about = "What your puppet is called on the maps.", chosen = () => folk.Sheet.Write(name.ToUpperInvariant(), "What are they called?", name, 40, text => { diplomacy.Retitle(f, text); Done(Again); }) });
                    p.rows.Add(new CraftRow { label = "Release them", about = "They are nobody\u2019s puppet any more, and whoever ruled them for you comes home.", chosen = () => { diplomacy.Release(f); Done(Again); } });
                }
                if (diplomacy.Locked(f) is string why) p.rows.Add(new CraftRow { label = "War", dim = true, about = why });
                else
                {
                    p.rows.Add(Heading("DECLARE WAR"));
                    if (diplomacy.State.holdings.Exists(h => h.by == f.id && h.from.Length > 0)) Offer(WarAim.Liberation, Diplomacy.Called(WarAim.Liberation));
                    foreach (var aim in new[] { WarAim.Annihilation, WarAim.Subjugation, WarAim.Vassalisation, WarAim.Tribute })
                        if (!(aim == WarAim.Subjugation && f.id == Diplomacy.Terran) && !(aim == WarAim.Vassalisation && terms == Terms.Vassal) && !(aim == WarAim.Tribute && terms == Terms.Tributary)) Offer(aim, Diplomacy.Called(aim));
                }
            }
            if (!diplomacy.Ended(f) && !diplomacy.Gone(f) && (w == null || f.empire?.kind == "terran")) { p.rows.Add(Heading("AND THE OTHERS")); Requests(p, f, from); }
            p.rows.Add(Back(() => ShowMatter(from)));
            Sheet(Page.State, p);
            void Frees() => p.rows.Add(new CraftRow { label = "Set them free", note = Counted(diplomacy.State.worlds.Count(d => d.from == f.id)), about = $"Everything you took from them goes back, and {name} is independent.", chosen = () => { diplomacy.Freed(f); Done(Again); } });
        }

        void ShowWarning(Faction f, WarAim aim, int from)
        {
            string name = diplomacy.NameOf(f), what = Diplomacy.Called(aim);
            string harm = f.empire == null && save.chapter <= 4 ? $"Not recommended. {name} is part of the story of this chapter, and a war on them can break quests." : $"There is no war without somebody on the other side. {name} will look for you wherever it lives.";
            var p = new CraftPage { title = "ARE YOU SURE?", foot = $"{name}  \u00b7  {what}" };
            p.rows.Add(new CraftRow { label = "Not now", about = harm, chosen = () => ShowFaction(f, from) });
            p.rows.Add(new CraftRow { label = aim == WarAim.Crush ? "Crush them anyway" : $"Declare {what} anyway", about = $"{harm}\n\n{Diplomacy.About(aim, f)}", chosen = () => { diplomacy.Declare(f, aim); Sound(thud, 0.7f, 0.5f); raidIn = Mathf.Min(raidIn, 45f); Done(() => ShowFaction(f, from)); } });
            Sheet(Page.State, p);
        }

        void Crowns(Faction f, string leader) => folk.Sheet.Write("A PUPPET STATE", "What are they called now?", f.name, 40, text => { diplomacy.Settle(f, leader, text); if (leader != null) party?.Leaves(leader); Done(() => ShowMatter(0)); });

        // ------------------------------------------------------------ colonies

        /// <summary>More worlds than this from one realm have a page of their own.</summary>
        const int OnePage = 8;

        void Colonies(CraftPage p)
        {
            p.empty = "";
            Treasury(p);
            var here_ = doing == Doing.Ashore && on != null ? on.world : null;
            if (here_ != null && diplomacy.Free(heavens.system, here_))
                p.rows.Add(new CraftRow
                {
                    label = $"Colonise {here_.name}", note = $"{Diplomacy.Founding:N0}", dim = space.credits < Diplomacy.Founding, about = $"This world belongs to nobody. Raise the flag of {diplomacy.Realm} here and it is yours.",
                    chosen = () => { if (diplomacy.Found(heavens.system, here_)) Done(() => ShowMatter(2)); else folk.Gain($"That takes {Diplomacy.Founding:N0} credits", false); }
                });
            else if (here_ == null || diplomacy.Mine(heavens.system, here_) == null)
                p.rows.Add(new CraftRow { label = "Colonise a world", dim = true, about = here_ == null ? "Land on a world that belongs to nobody, and you can colonise it from here. Worlds you take in a war become colonies too." : $"{here_.name} belongs to {Galaxy.Realm(here_.Flag(diplomacy.Chapter))}." });
            foreach (var group in diplomacy.State.worlds.GroupBy(d => d.from).OrderBy(g => g.Key.Length > 0).ToList())
            {
                var many = group.ToList();
                string from = group.Key.Length == 0 ? null : Faction.Get(group.Key)?.name ?? group.Key;
                p.rows.Add(Heading(from == null ? "FOUNDED BY YOU" : $"TAKEN FROM {from.ToUpperInvariant()}"));
                if (from == null || many.Count <= OnePage) foreach (var d in many) p.rows.Add(World_(d, () => ShowMatter(2)));
                else p.rows.Add(new CraftRow { label = Counted(many.Count), note = $"{many.Count(d => d.governor.Length > 0)} with a governor", about = $"Everything {from} held.", chosen = () => ShowTaken(from, many) });
            }
        }

        void ShowTaken(string from, List<Dominion> many)
        {
            var p = new CraftPage { title = Counted(many.Count).ToUpperInvariant(), foot = $"Taken from {from}" };
            p.rows.Add(Back(() => ShowMatter(2)));
            foreach (var d in many) p.rows.Add(World_(d, () => ShowTaken(from, many)));
            Sheet(Page.State, p);
        }

        CraftRow World_(Dominion d, Action back)
        {
            var (system, world) = Diplomacy.At(d.at);
            string who = diplomacy.Governor(d);
            return new CraftRow
            {
                label = world?.name ?? d.at, note = who ?? "no governor", chosen = () => ShowWorld(d, back),
                about = $"{system?.name}. {diplomacy.Income(d):N0} credits every {Mathf.RoundToInt(Diplomacy.Payday / 60f)} minutes.{(d.hurt > 0 ? " It was robbed, and has nothing to give for a while." : "")} {(who != null ? $"Governor {who}. Loyal, content, and never a word of complaint." : "No governor yet.")}"
            };
        }

        void ShowGovernors(Dominion d, Action back)
        {
            string name = Diplomacy.At(d.at).world?.name ?? d.at;
            var p = new CraftPage { title = $"GOVERNOR OF {name.ToUpperInvariant()}", foot = diplomacy.Governor(d) ?? "Nobody yet" };
            void Appoint(string who) { diplomacy.Appoint(d, who); Sound(beep, 0.3f, 1.2f); Done(back); }
            p.rows.Add(new CraftRow { label = "Name somebody", about = "Anybody at all. Write down who it is.", chosen = () => folk.Sheet.Write($"GOVERNOR OF {name.ToUpperInvariant()}", "Who governs it?", "", 32, text => { if (text.Length > 0) Appoint("name:" + text); else back(); }) });
            if (d.governor.Length > 0) p.rows.Add(new CraftRow { label = "Nobody", about = "The world goes without a governor.", chosen = () => Appoint("") });
            if (Mates.Any()) p.rows.Add(Heading("COMPANIONS"));
            foreach (var m in Mates.ToList()) { var one = m; p.rows.Add(new CraftRow { label = m.name, note = d.governor == "comp:" + m.id ? "governs it" : "", about = $"{m.name} governs it, and still travels with you.", chosen = () => Appoint("comp:" + one.id) }); }
            if (save.residents.Count > 0) p.rows.Add(Heading("RESIDENTS"));
            foreach (var r in save.residents.Take(60)) { var one = r; p.rows.Add(new CraftRow { label = Speech.Name(r.look.callsign), note = d.governor == "res:" + r.id ? "governs it" : "", about = "One of your residents.", chosen = () => Appoint("res:" + one.id) }); }
            p.rows.Add(Back(back));
            Sheet(Page.State, p);
        }

        // ------------------------------------------------------------ the crew

        void Crew(CraftPage p)
        {
            p.empty = "Nobody travels with you.";
            const string rule = "They serve another realm until you call them back. If you go to war with it, they fly in its fleet: beat it, or shoot their ship down, and they are with you again. They never die.";
            foreach (var f in Mates.ToList()) { var one = f; p.rows.Add(new CraftRow { label = f.name, note = "with you", about = $"{f.title}\n\nOffer {f.name} to one of the realms. {rule}", chosen = () => ShowOffers(one) }); }
            foreach (var e in diplomacy.State.envoys.ToList())
            {
                var f = Faction.Get(e.to);
                string who = CompanionFile.Get(e.who)?.name ?? e.who, whom = diplomacy.NameOf(f), id = e.who;
                bool war = diplomacy.War(f) != null;
                p.rows.Add(new CraftRow
                {
                    label = who, note = e.rules ? $"rules {whom}" : $"serves {whom}", dim = war && !e.rules,
                    about = e.rules ? $"{who} rules {whom} for you, and comes home if you release it." : war ? $"You are at war with {whom}. Shoot down the ship {who} flies, or win the war, to bring them home." : $"Choose it to call {who} home.",
                    chosen = () =>
                    {
                        if (e.rules) { ShowFaction(f, 3); return; }
                        if (!diplomacy.Recall(id)) return;
                        if (party != null) party.Join(id, feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(1.6f, 0f, -1.2f), facing);
                        Done(() => ShowMatter(3));
                    }
                });
            }
        }

        void ShowOffers(CompanionFile who)
        {
            var p = new CraftPage { title = $"OFFER {who.name.ToUpperInvariant()}", foot = "To whom?" };
            foreach (var f in diplomacy.Realms.Where(f => !diplomacy.Gone(f) && !diplomacy.Ended(f) && diplomacy.War(f) == null).ToList())
            {
                var one = f;
                p.rows.Add(new CraftRow { label = diplomacy.NameOf(f), note = Standing(f), about = $"{who.name} leaves your crew to serve {diplomacy.NameOf(f)}, until you call them home.", chosen = () => { diplomacy.Lend(who.id, one); party?.Leaves(who.id); Done(() => ShowMatter(3)); } });
            }
            p.rows.Add(Back(() => ShowMatter(3)));
            Sheet(Page.State, p);
        }
    }
}
