using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// What the other realms do among themselves, as the player sees it: the pages on which one is set on another, the worlds of residents and who stands on them, the attacks on the player's
    /// own, and the Emperor of the Terran Empire in the House of Commons. The rules are in Empires.cs and Colonies.cs.
    /// </summary>
    public partial class SpaceDirector
    {
        // ------------------------------------------------------------ news

        /// <summary>Great things, one after the other and not on top of each other.</summary>
        readonly Queue<(float lasts, Action tell)> tidings = new Queue<(float, Action)>();
        float tidingsAt;
        void Tells_(float lasts, Action tell)
        {
            if (tidings.Count == 0 && Time.time >= tidingsAt) { tidingsAt = Time.time + lasts; tell(); } else tidings.Enqueue((lasts, tell));
        }

        /// <summary>Darius Ancin has lost Earth, or has it back.</summary>
        void Exiles_(bool gone)
        {
            if (save.station.usurper || save.station.slain.Contains("darius")) return;
            bool along = Mates.Any(m => m.id == "darius") || save.station.company.Contains("darius");
            if (gone && !along)
                Tells_(6f, () => Comes_("darius", feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(1.7f, 0f, -1.1f), facing, "The president in exile. He got out of New London with one sword and no luggage, and he is on your ship"));
            else if (along) Tells_(5f, () => ui.Notice("DARIUS ANCIN", gone ? "PRESIDENT IN EXILE" : "PRESIDENT AGAIN", 4.6f, gone ? "He stays with you" : "He stays with you, for as long as you want him"));
        }

        /// <summary>Every frame, while nothing else goes on.</summary>
        void Worlds_(float dt, bool free)
        {
            if (free && tidings.Count > 0 && Time.time >= tidingsAt) { var (lasts, tell) = tidings.Dequeue(); tidingsAt = Time.time + lasts; tell(); }
            if (!free) return;
            bool there = doing == Doing.Ashore && on != null && diplomacy.AttackedAt(heavens.system, on.world);
            bool any = diplomacy.Yields(dt);
            any |= diplomacy.Besieged(dt, there);
            any |= diplomacy.Turmoil(dt);
            if (!any) return;
            Loyalists.At(save);
            Snapshot();
        }

        // ------------------------------------------------------------ who stands on a world

        static readonly string[] Robbers = { "a raider", "a deserter", "a smuggler", "a pirate", "a hired gun" };
        static readonly Species[] Rabble = { Species.Human, Species.Chompy, Species.Grek, Species.Erisian, Species.Taredesiban };

        /// <summary>Somebody has come for the world they stand on: raiders, or soldiers of whoever wants it.</summary>
        List<Stranger> Plunderers(StarWorld w)
        {
            if (diplomacy.Attacker is Faction f) return Garrison(f, w).Select((s, i) => { s.trade = i == 0 ? "the captain of the landing" : "a soldier of the landing"; return s; }).ToList();
            var those = new List<Stranger>();
            int level = save.growth.Level;
            for (int i = 0; i < 3; i++)
            {
                string id = $"raid.{w.id}.{Random.Range(0, 9999)}";
                var one = Stranger.Made(id, Rabble[Random.Range(0, Rabble.Length)], false, words.Words, catalog, i);
                one.alignment = Alignment.Neutral; one.trade = Robbers[Random.Range(0, Robbers.Length)];
                one.rank = Mathf.Max(8, level + (i == 0 ? 1 : -1));
                those.Add(one);
            }
            return those;
        }

        /// <summary>Whoever rules an empire of residents stands on its capital, with those who are sworn to them. Anywhere else there are soldiers.</summary>
        List<Stranger> Court_(Faction f, StarWorld w)
        {
            bool seat = Diplomacy.Key(heavens.system, w) == diplomacy.Capital(f);
            int level = save.growth.Level;
            var now = DateTime.UtcNow;
            var those = new List<Stranger>();
            foreach (var r in seat ? diplomacy.Folk(f.empire).Take(4) : Enumerable.Empty<Resident>())
                those.Add(new Stranger
                {
                    id = $"garrison.{r.id}", look = r.look.Clone(), personality = r.personality, worn = r.worn, held = r.held, sentAtUtcTicks = r.sentAtUtcTicks, alignment = Alignment.Neutral,
                    trade = those.Count == 0 ? $"the ruler of {diplomacy.NameOf(f)}" : "one of their court", rank = Mathf.Max(those.Count == 0 ? level + 3 : level - 1, Mathf.Min(Residents.Level(r, now), level + 8))
                });
            for (int i = those.Count; i < (seat ? 4 : 3); i++)
            {
                string id = $"garrison.{heavens.system.id}.{w.id}.{i}";
                var one = f.empire.kind is "terran" or "imperia" ? Loyalists.Soldier(i * 5 + w.seed % 7, level, catalog) : Stranger.Made(id, f.species, false, words.Words, catalog, i);
                one.id = id; one.imperia = false; one.alignment = Alignment.Neutral;
                one.trade = i == 0 ? $"the governor of {w.name}" : "a guard of the governor";
                one.rank = i == 0 ? Mathf.Max(12, level + 2) : Mathf.Max(8, level - 1);
                if (i == 0) one.look.callsign = Governor(f, w).ToUpperInvariant();
                those.Add(one);
            }
            return those;
        }

        // ------------------------------------------------------------ one realm set on another

        string Bound(Faction f) => diplomacy.Under(f) is Tie b && Faction.Get(b.under) is Faction o ? b.terms == Terms.Vassal ? $"puppet of {diplomacy.NameOf(o)}" : f.id == "sol" && o.empire?.kind == "terran" ? "the Terran Empire now" : $"destroyed by {diplomacy.NameOf(o)}" : null;

        /// <summary>What there is to say about the wars that they have with each other.</summary>
        string Feuding(Faction f)
        {
            var text = new List<string>();
            if (diplomacy.Feud(f) is Feud w) text.Add($"At war with {diplomacy.NameOf(Faction.Get(w.on))}{(w.aim == WarAim.Conquest ? $" for {Diplomacy.At(w.goal).world?.name}" : $", a war of {Diplomacy.Called(w.aim)}")}: {Standing(w)}.");
            foreach (var o in diplomacy.Against(f)) text.Add($"{diplomacy.NameOf(Faction.Get(o.by))} is at war with them: {Standing(o)}.");
            return text.Count == 0 ? "" : "\n\n" + string.Join(" ", text);
        }
        static string Standing(Feud w) => w.score >= 60f ? "nearly won" : w.score >= 20f ? "going well for them" : w.score > -20f ? "it could go either way" : w.score > -60f ? "going badly for them" : "nearly lost";

        /// <summary>Everything that can be asked of a realm besides a war of the player's own.</summary>
        void Requests(CraftPage p, Faction f, int from)
        {
            var feud = diplomacy.Feud(f);
            string no = diplomacy.Unwilling(f);
            if (feud != null) p.rows.Add(new CraftRow { label = "Their war", note = Standing(feud), about = Feuding(f).Trim(), chosen = () => ShowFeud(feud, () => ShowFaction(f, from)) });
            else p.rows.Add(new CraftRow { label = "Set them on somebody", dim = no != null, about = no ?? $"Talk {diplomacy.NameOf(f)} into a war with somebody else. You are not in it, and nobody can say how it ends.", chosen = no != null ? (Action)null : () => ShowPrey(f, from) });
            if (f.empire == null) return;
            if (f.empire.kind == "terran" && diplomacy.War(f) is Conflict { won: false }) p.rows.Add(new CraftRow
            {
                label = $"Challenge {f.head}", dim = heavens.system.id != "sol" || doing == Doing.Walks && decks != null, about = heavens.system.id == "sol" ? "In the House of Commons, in New London. Win there, and the war is won." : "The throne stands in the House of Commons, in New London. Fly to Sol first.",
                chosen = heavens.system.id != "sol" ? (Action)null : () => StartCoroutine(Challenges())
            });
            foreach (var (at, name) in new[] { (Diplomacy.Carax, "Carax"), (Diplomacy.Zerry, "Alt-Zerry") })
                if (f.empire.kind == "terran" && no == null && diplomacy.Marches(f, at)) p.rows.Add(new CraftRow { label = $"Send them to {name}", about = $"{name} belongs to nobody. They would only have to land there.", chosen = () => { diplomacy.March(f, at); Done(() => ShowFaction(f, from)); } });
            if (f.empire.kind.Length == 0 && diplomacy.War(f) == null) p.rows.Add(new CraftRow { label = "Ask them to disband", about = $"{f.head} gives up the empire, and its worlds belong to nobody again.", chosen = () => { diplomacy.Disbands(f.empire); Done(() => ShowMatter(from)); } });
        }

        void ShowPrey(Faction f, int from)
        {
            var p = new CraftPage { title = "SET THEM ON", foot = diplomacy.NameOf(f), empty = "There is nobody they could go to war with." };
            foreach (var o in diplomacy.Prey(f))
            {
                var on = o;
                float a = diplomacy.Strength(f), b = diplomacy.Strength(o);
                string odds = a > b * 1.5f ? "they are much stronger" : a > b * 1.12f ? "they are stronger" : b > a * 1.5f ? "they are much weaker" : b > a * 1.12f ? "they are weaker" : "they are a match";
                p.rows.Add(new CraftRow { label = diplomacy.NameOf(o), note = odds, about = $"{Describe(o)}\n\nAgainst {diplomacy.NameOf(o)}, {odds}.", chosen = () => ShowCause(f, on, from) });
            }
            p.rows.Add(Back(() => ShowFaction(f, from)));
            Sheet(Page.State, p);
        }

        void ShowCause(Faction f, Faction on, int from)
        {
            string them = diplomacy.NameOf(f), theirs = diplomacy.NameOf(on);
            bool earth = f.empire?.kind == "imperia" && on.id == "sol";
            var p = new CraftPage { title = "WHAT FOR?", foot = $"{them}  \u00b7  {theirs}" };
            void Cause_(string label, WarAim aim, string goal, string about) => p.rows.Add(new CraftRow { label = label, about = about, chosen = () => { if (diplomacy.Sic(f, on, aim, goal)) Sound(thud, 0.7f, 0.5f); Done(() => ShowFaction(f, from)); } });
            string crowned = $"\n\nIf they win, {f.empire?.leader} takes the Federation over and gives it another name.";
            Cause_("Vassalisation", WarAim.Vassalisation, "", earth ? $"They make the Federation surrender.{crowned}" : $"If they win, {theirs} becomes their puppet.");
            Cause_("Annihilation", WarAim.Annihilation, "", earth ? $"They break the Federation, and take every world it has.{crowned}" : $"If they win, every world that {theirs} holds is theirs.");
            foreach (string at in diplomacy.Goals(f, on)) { var (_, w) = Diplomacy.At(at); Cause_($"For {w.name}", WarAim.Conquest, at, $"For {w.name}, and nothing else."); }
            p.rows.Add(Back(() => ShowPrey(f, from)));
            Sheet(Page.State, p);
        }

        /// <summary>A war of two others: money for one of them, or peace.</summary>
        void ShowFeud(Feud w, Action back)
        {
            Faction a = Faction.Get(w.by), b = Faction.Get(w.on);
            if (a == null || b == null || !diplomacy.State.feuds.Contains(w)) { back(); return; }
            string them = diplomacy.NameOf(a), theirs = diplomacy.NameOf(b);
            var p = new CraftPage { title = "THEIR WAR", foot = $"{them}  \u00b7  {theirs}  \u00b7  {space.credits:N0} credits" };
            void Again() => ShowFeud(w, back);
            p.rows.Add(new CraftRow { label = "How it stands", note = $"{w.score:+0;-0;0}", about = $"{them} went to war with {theirs}{(w.aim == WarAim.Conquest ? $" for {Diplomacy.At(w.goal).world?.name}" : $": {Diplomacy.Called(w.aim)}")}. For them it is {Standing(w)}.\n\nAt +100 they have won, and at -100 they are beaten back." });
            foreach (var (side, name) in new[] { (true, them), (false, theirs) })
            {
                bool first = side;
                p.rows.Add(new CraftRow
                {
                    label = $"Help {name}", note = $"{Diplomacy.Aid:N0}", dim = w.fed > 0f || space.credits < Diplomacy.Aid, about = w.fed > 0f ? "They are still spending what you sent. Ask again in a minute." : $"{Diplomacy.Aid:N0} credits for {name}. It is worth 10 to them.",
                    chosen = () => { if (diplomacy.Helps(w, first)) Done(Again); else folk.Gain(w.fed > 0f ? "They have enough for now" : $"That takes {Diplomacy.Aid:N0} credits", false); }
                });
            }
            p.rows.Add(new CraftRow { label = "Make peace between them", about = "Both of them go home, and nothing changes hands.", chosen = () => { diplomacy.Calms(w); Done(back); } });
            p.rows.Add(Back(back));
            Sheet(Page.State, p);
        }

        /// <summary>The wars that are not the player's, and what has come of the others.</summary>
        void Feuds_(CraftPage p)
        {
            var s = diplomacy.State;
            if (s.feuds.Count > 0) p.rows.Add(Heading("THEIRS"));
            foreach (var w in s.feuds.ToList())
            {
                var one = w;
                p.rows.Add(new CraftRow { label = $"{diplomacy.NameOf(Faction.Get(w.by))} against {diplomacy.NameOf(Faction.Get(w.on))}", note = $"{w.score:+0;-0;0}", about = $"{(w.aim == WarAim.Conquest ? $"For {Diplomacy.At(w.goal).world?.name}" : Diplomacy.Called(w.aim))}. For whoever began it, it is {Standing(w)}.", chosen = () => ShowFeud(one, () => ShowMatter(1)) });
            }
            if (s.news.Count == 0) return;
            p.rows.Add(Heading("WHAT HAS HAPPENED"));
            foreach (string line in s.news.Take(12)) p.rows.Add(new CraftRow { label = line, dim = true, about = line + "." });
        }

        /// <summary>Under the realms: what residents may do, and whom the player can give an empire.</summary>
        void Crowning(CraftPage p)
        {
            if (save.residents.Count == 0) return;
            bool on_ = diplomacy.State.rulers;
            p.rows.Add(Heading("RESIDENTS"));
            p.rows.Add(new CraftRow { label = "An empire for a resident", about = "One of your residents raises a flag of their own, on a world that belongs to nobody. You can go to war with it, or set it on somebody.", chosen = ShowHeirs });
            p.rows.Add(new CraftRow
            {
                label = "They do it on their own", note = on_ ? "on" : "off", about = $"On: residents found empires once they are at level {Diplomacy.Crowned}, take in more worlds and go to war with each other. A villain among them may go to war with you. Off: none of it happens unless you say so, and wars that have begun go on.",
                chosen = () => { diplomacy.State.rulers = !on_; Done(() => ShowMatter(0)); }
            });
        }

        void ShowHeirs()
        {
            var p = new CraftPage { title = "AN EMPIRE FOR WHOM?", foot = diplomacy.Realm, empty = "Nobody who lives here could have one." };
            var now = DateTime.UtcNow;
            foreach (var r in save.residents.Where(diplomacy.May).OrderByDescending(r => Residents.Level(r, now)).Take(60).ToList())
            {
                var one = r;
                p.rows.Add(new CraftRow
                {
                    label = Speech.Name(r.look.callsign), note = $"level {Residents.Level(r, now)}", about = $"{r.look.species}, {r.alignment.ToString().ToLowerInvariant()}. What is the empire called?",
                    chosen = () => folk.Sheet.Write("A NEW EMPIRE", "What is it called?", Diplomacy.Suggested(one), 36, text =>
                    {
                        var e = diplomacy.Founds(one, text);
                        if (e == null) { folk.Gain("There is no room for it", false); ShowMatter(0); return; }
                        var (s, w) = Diplomacy.At(e.capital);
                        Done(() => ShowFaction(Faction.Get(e.id), 0));
                        Tells_(5f, () => ui.Notice(Speech.Name(one.look.callsign).ToUpperInvariant(), $"{e.name.ToUpperInvariant()} IS FOUNDED", 4.8f, $"On {w.name}, {s.name}"));
                    })
                });
            }
            p.rows.Add(Back(() => ShowMatter(0)));
            Sheet(Page.State, p);
        }

        // ------------------------------------------------------------ one's own worlds

        static readonly (string name, string about)[] Toils =
        {
            ("Trade", "They sell what they make, and most of it comes to you in credits."), ("Mine", "They dig. Less money, and a good deal more in the stores."), ("Guard", "They build walls and keep watch. Less money and nothing for the stores, but it is hard to take it from them.")
        };

        void Treasury(CraftPage p)
        {
            var s = diplomacy.State;
            if (s.worlds.Count == 0) return;
            if (diplomacy.Attacked)
            {
                var (y, w) = Diplomacy.At(s.assault.at);
                p.rows.Add(new CraftRow { label = $"{w?.name} is under attack", note = $"{Mathf.CeilToInt(s.assault.left / 60f)} min", about = $"{diplomacy.Attackers} landed on {w?.name}, {y?.name}. Land there and beat them. If nobody comes, it stands on its own with a chance of {Mathf.RoundToInt(100f * (s.worlds.Find(d => d.at == s.assault.at) is Dominion d_ ? diplomacy.Odds(d_) : 0f))} in 100." });
            }
            int next = Mathf.CeilToInt((Diplomacy.Payday - s.paid) / 60f);
            p.rows.Add(new CraftRow { label = "What they bring in", note = $"{diplomacy.Income():N0}", about = $"{diplomacy.Income():N0} credits every {Mathf.RoundToInt(Diplomacy.Payday / 60f)} minutes of play, and the next in {next}. Every world also brings something into the stores. A governor gets more out of a world: most of all a companion, and then a resident. The first ten worlds pay the most." });
            int many = s.stores.Sum(i => i.count);
            p.rows.Add(new CraftRow
            {
                label = "The stores", note = many == 0 ? "empty" : $"{many}", dim = many == 0, about = many == 0 ? "Nothing yet. What your worlds dig up and make lies here until you fetch it." : string.Join(", ", s.stores.Where(i => i.count > 0).Select(i => $"{i.count} {Items.Get(i.id).name.ToLowerInvariant()}")) + ".\n\nChoose it to take all of it along.",
                chosen = many == 0 ? (Action)null : () => { int had = diplomacy.Fetches(); folk.Gain($"{had} things from your worlds are in your bag"); Sound(beep, 0.3f, 1.2f); Done(() => ShowMatter(2)); }
            });
            int without = s.worlds.Count(d => d.governor.Length == 0);
            if (without > 0) p.rows.Add(new CraftRow { label = "Governors for the rest", note = $"{without}", about = "Your people find somebody for every world that has nobody. You can put somebody else there at any time.", chosen = () => { folk.Gain($"{diplomacy.Fills()} governors appointed"); Done(() => ShowMatter(2)); } });
        }

        void ShowWorld(Dominion d, Action back)
        {
            if (!diplomacy.State.worlds.Contains(d)) { back(); return; }
            var (system, world) = Diplomacy.At(d.at);
            void Again() => ShowWorld(d, back);
            var p = new CraftPage { title = (world?.name ?? d.at).ToUpperInvariant(), foot = system?.name ?? "" };
            string who = diplomacy.Governor(d);
            var goods = Diplomacy.Goods(world);
            p.rows.Add(new CraftRow { label = "Governor", note = who ?? "nobody", about = who != null ? $"Governor {who}. Loyal, content, and never a word of complaint." : "No governor yet. With one it yields more, and is harder to take.", chosen = () => ShowGovernors(d, Again) });
            p.rows.Add(new CraftRow { label = "What they do", note = Toils[(int)d.toil].name, about = $"{Toils[(int)d.toil].about}\n\nChoose it for something else.", chosen = () => { d.toil = (Toil)(((int)d.toil + 1) % Toils.Length); Sound(beep, 0.3f, 1.2f); Done(Again); } });
            p.rows.Add(new CraftRow { label = "What it brings in", note = $"{diplomacy.Income(d):N0}", about = $"{diplomacy.Income(d):N0} credits every {Mathf.RoundToInt(Diplomacy.Payday / 60f)} minutes, with {Items.Get(goods[0]).name.ToLowerInvariant()} and now and then {Items.Get(goods[1]).name.ToLowerInvariant()}.{(d.hurt > 0 ? "\n\nIt was robbed, and has nothing to give for a while." : "")}{(diplomacy.Restless(d) ? "\n\nThe resistance is active here, and it gives half of what it could." : "")}" });
            p.rows.Add(new CraftRow { label = "If somebody comes for it", note = $"{Mathf.RoundToInt(diplomacy.Odds(d) * 100f)} in 100", about = "How likely it stands on its own, when you are not there." });
            p.rows.Add(new CraftRow { label = "Give it to somebody", about = "To one of the other realms. It is theirs from then on.", chosen = () => ShowGift(d, back) });
            p.rows.Add(Back(back));
            Sheet(Page.State, p);
        }

        void ShowGift(Dominion d, Action back)
        {
            string name = Diplomacy.At(d.at).world?.name ?? d.at;
            var p = new CraftPage { title = $"WHO GETS {name.ToUpperInvariant()}?", foot = diplomacy.Realm };
            foreach (var f in diplomacy.Realms.Where(f => !diplomacy.Gone(f) && !diplomacy.Ended(f) && diplomacy.War(f) == null).ToList())
            {
                var to = f;
                p.rows.Add(new CraftRow { label = diplomacy.NameOf(f), note = Standing(f), about = $"{name} belongs to {diplomacy.NameOf(f)} from now on.{(f.id == Diplomacy.Terran && d.at is Diplomacy.Carax or Diplomacy.Zerry ? " They will not rename anything for a present: that takes a war." : "")}", chosen = () => { diplomacy.Gives(d, to); Done(back); } });
            }
            p.rows.Add(Back(() => ShowWorld(d, back)));
            Sheet(Page.State, p);
        }

        // ------------------------------------------------------------ the Emperor

        /// <summary>The House of Commons, and the one who sits in it now is the Emperor of the Terran Empire.</summary>
        public static bool InThrone;
        bool throned;
        Rival emperor;

        static Crypt.Line E(string text) => new Crypt.Line { text = text, at = "" };
        static readonly Crypt.Line[] Receives =
        {
            E("So you came yourself. Good. I would have been insulted by an army."),
            E("Look up there. Thomas Hawthorne wanted this chair all his life, and he died in a tower at the other end of the galaxy. I walked in by the front door."),
            E("You could have stopped all of this. You let it happen, or you wanted it to. I have never been sure which, and I have stopped asking.")
        };
        static readonly Crypt.Line Asks_throne = E("Well? Do you want the chair, or did you only come to look at it?"), Waits_throne = E("Then look. It costs nothing."), Begins_throne = E("For Earth! For New London! For the empire!"),
            Second_throne = E("Guards! Close the doors! Nobody leaves this House before it has voted!"), Third_throne = E("I BUILT this! You will not take it from me with a piece of sharpened metal!"),
            Calls_throne = E("Guards! Show our guest how we debate in here!"), Again_throne = E("Back again. The chair is still taken.");
        static readonly Crypt.Line[] Boasts =
        {
            E("One Earth! One throne! And you, on the carpet!"), E("They sing in the streets out there! Some of them even mean it!"), E("Hawthorne would have given you a speech! I give you THIS!"),
            E("I used to sweep a station floor while you flew past the window!"), E("You gave me your blessing once! I am giving it back!"), E("Ancin ran! He left his coat on the hook!")
        };
        static readonly Crypt.Line[] Concedes_ =
        {
            E("Enough\u2026 Enough. I can count. It is the first thing they teach you in here."), E("Take the flag down, then. But leave the chair. Somebody always wants the chair.")
        };

        /// <summary>The one who sits in the House. Null while there is no Terran Empire.</summary>
        Resident Throned_ => Faction.Get(Diplomacy.Terran)?.empire is Empire e ? diplomacy.Ruler(e) : null;

        IEnumerator Challenges()
        {
            if (leaving || Throned_ == null) yield break;
            folk.Sheet.Close(); page = Page.None;
            ui.Notice(Faction.Get(Diplomacy.Terran).head.ToUpperInvariant(), "YOU HAVE BEEN LET IN", 3f, "The House of Commons, New London");
            InHouse = InThrone = true;
            Snapshot();
            yield return To("Space");
        }

        /// <summary>The House stands, and the Emperor is in the chair of it.</summary>
        void Sits_emperor()
        {
            var r = Throned_;
            if (r == null) { throned = false; return; }
            string name = Speech.Name(r.look.callsign);
            bool she = r.look.gender == Gender.Female;
            int level = Mathf.Clamp(Mathf.Max(save.growth.Level + 2, Residents.Level(r, DateTime.UtcNow)), 40, 110);
            emperor = new Rival
            {
                id = "emperor", name = name, title = (she ? "Empress" : "Emperor") + " of the Terran Empire", arms = "weapon.sword.service", her = she ? "her" : "his", light = new Color(0.48f, 0.96f, 0.84f), grand = false,
                hint = "Step off the line of a charge, and strike while there is no breath left for another", second = "THE HOUSE IS CLOSED", third = "NOBODY TAKES THIS CHAIR", waits = $"{name} has sat down again",
                begins = Begins_throne, speaks2 = Second_throne, speaks3 = Third_throne, beaten = Concedes_[0], taunts = Boasts, slow = 0.90f, mends = 0.10f, reaps = 1.35f, charges = 1.5f, leaps = 0.9f, volleys = 0.5f, blinks = 0f, spirals = 0.2f, drags = 0f, chains = 1
            };
            pont = new Pont { who = emperor, level = level, hard = 1f + 0.012f * (Mathf.Min(level, 42) - 18), most = 7600f * Levels.Might(Mathf.Min(level, 60) - 15) * (1f + 0.08f * Mathf.Clamp(Friends - 3, -3, 7)) };
            pont.health = pont.most;
            pont.actor = PrologueActor.Cast(name, r.look, catalog, inside);
            if (r.worn != null && r.worn.Exists(w => !string.IsNullOrEmpty(w))) Armoury.Dress(pont.actor, r.look, catalog, r.worn);
            Sits_down();
        }

        /// <summary>What is said before it, and whether they are ready.</summary>
        IEnumerator Receives_(bool fresh)
        {
            addressed = true;
            Quiets();
            if (pont.actor.seated > 0.5f || fresh) { pont.actor.seated = fresh ? 1f : 0f; if (!fresh) pont.at = Commons.Steps + new Vector3(0f, 0f, -1.2f); }
            var stand = fresh ? new Vector3(Mathf.Clamp(feet.x, -1.6f, 1.6f), 0f, 62f) : cave.Inside(new Vector3(Mathf.Clamp(feet.x, -2.5f, 2.5f), 0f, pont.at.z - 4.2f), 0.4f);
            feet = stand; facing = Direction(Flat(pont.at - feet));
            Gathers(stand);
            Behind_(stand, Vector3.back);
            regards = pont.at;
            folk.Skip(true);
            if (fresh)
            {
                ui.Notice(emperor.title.ToUpperInvariant(), emperor.Caps, 4f, "");
                Vector3 chair = pont.at;
                for (int i = 0; i < Receives.Length && !skipped_; i++)
                {
                    int n = i;
                    yield return Growls(Receives[i], (t, _) => { if (n == 1) Shoots(chair + new Vector3(-2.4f + 0.06f * t, 2.6f, -7.2f), chair + new Vector3(0f, 1.5f, 0f), 44f); else Shoots(chair + new Vector3(n == 0 ? 2.0f - 0.05f * t : -0.7f, n == 0 ? 1.0f : 1.25f, n == 0 ? -6.4f + 0.22f * t : -2.3f), chair + new Vector3(0f, 1.1f, 0f), 36f); });
                    if (pont == null) yield break;
                }
                pont.actor.seated = 0f;
                pont.at = Commons.Steps + new Vector3(0f, 0f, -1.2f); pont.yaw = 180f;
                regards = pont.at;
            }
            else if (called_ < 0) { yield return Growls(Again_throne, Rounds(pont.at, 0)); if (pont == null) yield break; }
            folk.Hush();
            folk.Skip(false);
            int said = 0;
            yield return Asks_what(emperor.name, $"{emperor.title}  \u00b7  Level {pont.level}", Asks_throne.text, pont.at, n => said = n, "I want the chair.", "Not yet.");
            if (pont == null) yield break;
            parley = false;
            if (said == 1) { Shouts(emperor.Caps, Waits_throne.text, "", pont.actor); Stirs(); yield break; }
            pont.actor.Wield(emperor.arms);
            Squares();
            pont.phase = pont.health < pont.most * 0.32f ? 3 : pont.health < pont.most * 0.64f ? 2 : 1;
            called_ = pont.phase - 1; session = 0f;
            resumed = pont.phase > 1 ? pont.phase : 0;
            gloating = 0f; holds_ = 5f;
            came_ = 0; sworeAt = 3.4f;
            sworn_.Clear();
            if (Faction.Get(Diplomacy.Terran)?.empire is Empire e) sworn_.AddRange(diplomacy.Folk(e).Where(r => r.id != e.ruler).Take(Ambush.Limit));
            Roars(Begins_throne);
        }

        /// <summary>Down on one knee, before all of them. The war is over, and the House belongs to the Federation again, or to whoever won it.</summary>
        IEnumerator Abdicates()
        {
            beasts.Yields();
            facingOff = null;
            AudioDirector.Instance?.FadeMusic(0f, 1.6f);
            skipped_ = false;
            yield return Sinks(true);
            if (pont == null) yield break;
            folk.Skip(true);
            if (!skipped_) yield return Growls(Concedes_[1], Portrait(pont.at));
            if (pont == null) yield break;
            folk.Hush();
            folk.Skip(false);
            for (float t = 0f; t < 1.6f; t += Time.deltaTime)
            {
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                black = Mathf.Clamp01(t / 1.4f); ui.Black = black;
                yield return null;
                if (cave == null) yield break;
            }
            tidings.Clear(); tidingsAt = 0f;
            diplomacy.Triumphs(Faction.Get(Diplomacy.Terran));
            Told_("emperor", 3000f);
            parley = staged = scripted = false;
            ui.Letterbox(false);
            Snapshot();
            // All of it is said while the screen is dark
            for (float t = 0f; t < 1.5f || tidings.Count > 0 || Time.time < tidingsAt; t += Time.deltaTime)
            {
                black = 1f; ui.Black = 1f;
                if (tidings.Count > 0 && Time.time >= tidingsAt) { var (lasts, tell) = tidings.Dequeue(); tidingsAt = Time.time + lasts; tell(); }
                yield return null;
            }
            yield return Goes_out();
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>Tools > Nostravector > Empires: over Sol a minute before Terra Imperia wins its war on the Federation, "throne" in the House of Commons, and "raid" on a colony that somebody has come for.</summary>
        void Rehearses_empires(string part)
        {
            save.chapter = 5;
            save.station.timeSkip = save.station.zarkDown = true; save.station.ending = "good";
            save.residents.Clear();
            for (int i = 0; i < 7; i++) save.residents.Add(Loyalists.Follower(i, 48 - i * 3, catalog));
            for (int i = 0; i < 3; i++) save.residents.Add(Loyalists.Follower(20 + i, 36 + i, catalog, true));
            space.credits = Mathf.Max(space.credits, 200000);
            space.docked = false; space.ground = new Grounded();
            space.state = new Statecraft();
            OpensDiplomacy();
            diplomacy.Remains();
            Loyalists.At(save);
            Faction left = Faction.Get(Diplomacy.Left), sol = Faction.Get("sol");
            if (part == "throne")
            {
                diplomacy.Sic(left, sol, WarAim.Vassalisation);
                diplomacy.Exiled = _ => { };
                diplomacy.Decides(space.state.feuds[0], true);
                diplomacy.Declare(Faction.Get(Diplomacy.Terran), WarAim.Liberation);
                tidings.Clear();
                InThrone = true;
                ComesIn();
                return;
            }
            var home = Galaxy.Sol;
            if (part == "raid")
            {
                // The nearest world that somebody can walk on
                home = Galaxy.Near(Galaxy.Sol, 60).First(s => s.worlds.Any(w => w.kind is "rock" or "desert" or "earth" && !w.minor && diplomacy.Free(s, w)));
                foreach (var w in home.worlds.Where(w => diplomacy.Free(home, w) && !w.minor)) space.state.worlds.Add(new Dominion { at = Diplomacy.Key(home, w), governor = "name:Ada Lindqvist" });
                space.state.assault = new Assault { at = space.state.worlds.First(d => Diplomacy.At(d.at).world.kind is "rock" or "desert" or "earth").at, left = Diplomacy.Warning };
                Diplomacy.Fly(save);
            }
            else { diplomacy.Sic(left, sol, WarAim.Vassalisation); space.state.feuds[0].score = 92f; space.state.feuds[0].luck = 6f; }
            tidings.Clear(); tidingsAt = Time.time + 6f;
            space.system = home.id;
            Arrive(false);
            Settle();
            if (part == "raid") Tells_(6f, () => ui.Notice("RAIDERS", $"{Diplomacy.At(space.state.assault.at).world.name.ToUpperInvariant()} IS UNDER ATTACK", 6f, "Land there. Diplomacy, Colonies has the rest"));
            else Tells_(6f, () => ui.Notice("TERRA IMPERIA REMNANTS", "AT WAR WITH THE FEDERATION", 6f, "Because you said so. Wait a minute, or look under Diplomacy, Wars"));
        }
#endif
    }
}
