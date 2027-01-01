using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>A realm of a resident's: one of their own, what is left of Terra Imperia and of the Catharsis, or the Terran Empire.</summary>
    [Serializable]
    public class Empire
    {
        public string id = "", name = "", people = "";
        /// <summary>Empty for one of their own; "imperia", "catharsis" and "terran" for those of the story.</summary>
        public string kind = "";
        /// <summary>The resident who rules it, and what they are called for when they have left.</summary>
        public string ruler = "", leader = "";
        /// <summary>As "system/world".</summary>
        public string capital = "";
        public Species species;
        public Color32 colour;
        /// <summary>Seconds since it last took in a world.</summary>
        public float grown;
        /// <summary>Residents who went along into the Terran Empire.</summary>
        public List<string> members = new List<string>();
    }

    /// <summary>A war between two realms, and neither of them is the player's.</summary>
    [Serializable]
    public class Feud
    {
        public string by = "", on = "";
        public WarAim aim;
        /// <summary>The world it is about, as "system/world", for a conquest.</summary>
        public string goal = "";
        /// <summary>100 and it is won, -100 and it is lost.</summary>
        public float score;
        /// <summary>The player has set them on each other.</summary>
        public bool sent;
        /// <summary>How the dice fell for whoever began it, before it began.</summary>
        public float luck;
        /// <summary>Seconds it has been going on. After ten minutes whoever is ahead stays ahead.</summary>
        public float age;
        /// <summary>Seconds until more money is of any use to them.</summary>
        public float fed;
    }

    /// <summary>A world that another realm has now than the one of the story.</summary>
    [Serializable]
    public class Holding
    {
        public string at = "", by = "", from = "";
    }

    /// <summary>What a realm is to another one that has beaten it.</summary>
    [Serializable]
    public class Tie
    {
        public string who = "", under = "";
        public Terms terms;
    }

    /// <summary>
    /// Realms of residents, and wars that are not the player's. In the user's words: once Chapter IV is over those of Terra Imperia and of the Catharsis are neutral, as the Terra Imperia
    /// Remnants and the Catharsis Remnants. Any empire can be set on any other. If Terra Imperia wins a war of vassalisation or annihilation on the Federation, whoever led it takes the
    /// Federation over, and it is the Terran Empire; some stay behind as the Remnants, its puppet, and Darius Ancin comes to the player's ship as the president in exile. If it conquers Carax it
    /// renames the Milky Way the Plazith Rim, and if it conquers Alt-Zerry, Andromeda is the Dranvamus Galaxy, for as long as it holds them.
    /// </summary>
    public partial class Diplomacy
    {
        public const string Terran = "terran", Left = "imperia-left", Ashes = "catharsis-left";
        public const string Carax = "sgra/carax", Zerry = "m31/m31-1", Earth = "sol/earth";
        /// <summary>Seconds between two reports from a war of others, and between two things that the Terran Empire sets its mind on.</summary>
        public const float Beat = 15f, Ambition = 1200f;
        public const int Aid = 5000;
        /// <summary>The level from which residents found empires on their own, if they may.</summary>
        public const int Crowned = 35;

        /// <summary>Darius Ancin has lost Earth, or has it back.</summary>
        public Action<bool> Exiled = _ => { };

        void Tidies()
        {
            var s = State;
            s.empires ??= new List<Empire>(); s.feuds ??= new List<Feud>(); s.holdings ??= new List<Holding>(); s.bonds ??= new List<Tie>(); s.news ??= new List<string>(); s.stores ??= new List<Stack>();
            s.assault ??= new Assault();
        }

        // ------------------------------------------------------------ who they are

        public Empire Empire(string id) => State.empires.Find(e => e.id == id);
        public Resident Ruler(Empire e) => save.residents?.Find(r => r.id == e.ruler);
        static string Called(Resident r) => Speech.Name(r.look.callsign);
        static string Rank(Empire e, Resident r) => e.kind switch
        {
            "terran" => r?.look.gender == Gender.Female ? "Empress " : "Emperor ", "imperia" => "Grand Imperarch ", "catharsis" => "Herald ", _ => ""
        };
        /// <summary>For a flag and a list, where there is nobody to ask.</summary>
        internal static string Crowned_(Empire e) => (e.kind switch { "terran" => "Emperor ", "imperia" => "Grand Imperarch ", "catharsis" => "Herald ", _ => "" }) + e.leader;
        static string Crowns_(Empire e, Resident r) => Rank(e, r) + (r != null ? Called(r) : e.leader);

        /// <summary>A world of a beaten empire becomes one of the player's.</summary>
        void Keeps(Holding h, Faction f)
        {
            State.holdings.Remove(h);
            if (!State.worlds.Exists(d => d.at == h.at)) State.worlds.Add(new Dominion { at = h.at, from = f.id == Terran ? h.from : f.id });
        }

        /// <summary>Everybody who stands with an empire, whoever rules it first.</summary>
        public List<Resident> Folk(Empire e)
        {
            var all = save.residents ?? new List<Resident>();
            var terran = State.empires.Find(o => o.kind == "terran");
            bool In(Resident r) => e.kind switch
            {
                "terran" => e.members.Contains(r.id) && Loyalists.Drawn(r.look.species, r.personality) == Cause.Imperia,
                "imperia" => terran?.members.Contains(r.id) != true && Loyalists.Drawn(r.look.species, r.personality) == Cause.Imperia,
                "catharsis" => Loyalists.Drawn(r.look.species, r.personality) == Cause.Catharsis,
                _ => r.id == e.ruler
            };
            var now = DateTime.UtcNow;
            return all.Where(r => !r.look.Made || e.kind.Length == 0).Where(In).OrderBy(r => r.id == e.ruler ? 0 : 1).ThenByDescending(r => Residents.Level(r, now)).ThenBy(r => r.id, StringComparer.Ordinal).ToList();
        }

        /// <summary>The Grand Imperarch and the Emperor appoint two deputies and three pontifexes. The first deputy of the Emperor is the Grand Imperarch of the Remnants.</summary>
        public string Court(Empire e)
        {
            if (e.kind is not ("terran" or "imperia")) return "";
            var those = Folk(e).Where(r => r.id != e.ruler).Select(Called).ToList();
            if (those.Count == 0) return "";
            string text = $"{(those.Count == 1 ? "Deputy" : "Deputies")}: {string.Join(" and ", those.Take(2))}.";
            return those.Count > 2 ? text + $" {(those.Count == 3 ? "Pontifex" : "Pontifexes")}: {string.Join(", ", those.Skip(2).Take(3))}." : text;
        }

        static uint Dice(string of) { uint h = 2166136261; foreach (char c in of) h = (h ^ c) * 16777619; return h; }
        static Color32 Tint(string id) => Color.HSVToRGB(Dice(id) % 360 / 360f, 0.55f + Dice(id + "s") % 30 / 100f, 0.94f);

        /// <summary>The worlds of nobody, the nearest to somewhere first, or the farthest.</summary>
        IEnumerable<(StarSystem system, StarWorld world)> Nobodys(StarSystem from, bool far = false)
        {
            var near = Galaxy.In(from.galaxy).OrderBy(s => (s.At - from.At).sqrMagnitude * (far ? -1f : 1f));
            return near.SelectMany(s => s.worlds.Where(w => !w.minor && s.id != "sol" && s.id != "sgra" && Free(s, w)).OrderBy(w => w.id == s.home ? 0 : 1).Select(w => (s, w)));
        }

        Empire Rises(string id, string kind, string name, string people, Resident ruler, (StarSystem system, StarWorld world) at, Color32 colour)
        {
            if (at.world == null) return null;
            var e = new Empire { id = id, kind = kind, name = name, people = people, ruler = ruler?.id ?? "", leader = ruler != null ? Called(ruler) : "", species = ruler?.look.species ?? Species.Human, capital = Key(at.system, at.world), colour = colour };
            State.empires.Add(e);
            State.holdings.RemoveAll(h => h.at == e.capital);
            State.holdings.Add(new Holding { at = e.capital, by = id });
            Faction.Knows(State);
            return e;
        }

        /// <summary>A resident may have an empire, and has none yet.</summary>
        public bool May(Resident r) => r != null && !State.empires.Exists(e => e.ruler == r.id) && (Chapter < 5 && Loyalists.Of(r) == Cause.None || Chapter >= 5 && Loyalists.Drawn(r.look.species, r.personality) is not (Cause.Imperia or Cause.Catharsis));

        static readonly string[] Kinds = { "The {0} Empire", "The {0} Dominion", "The {0} League", "The Realm of {0}", "The {0} Hegemony", "The Free Worlds of {0}" };
        public static string Suggested(Resident r) => string.Format(Kinds[Dice(r.id) % Kinds.Length], Called(r));

        /// <summary>A resident raises a flag of their own, on a world of nobody's.</summary>
        public Empire Founds(Resident r, string name)
        {
            if (!May(r)) return null;
            var homes = Galaxy.Systems;
            var from = homes[Dice(r.id + "|home") % (uint)homes.Length];
            name = Clean(name).Length > 0 ? Clean(name) : Suggested(r);
            if (Faction.All.Any(f => string.Equals(f.name, name, StringComparison.OrdinalIgnoreCase)) || string.Equals(name, Realm, StringComparison.OrdinalIgnoreCase)) name += " II";
            var e = Rises("emp:" + r.id, "", name, Called(r), r, Nobodys(from).FirstOrDefault(), Tint(r.id));
            if (e == null) return null;
            News($"{Called(r)} founded {name}");
            Fly(save);
            return e;
        }

        /// <summary>What is left of Terra Imperia and of the Catharsis, once Chapter IV is over, and who rules what after somebody has left.</summary>
        /// <returns>True when something has changed.</returns>
        public bool Remains()
        {
            if (Chapter < 5) return false;
            bool any = false;
            foreach (var (id, kind, name, people, colour) in new[]
            {
                (Left, "imperia", "Terra Imperia Remnants", "Terra Imperia", new Color32(31, 196, 160, 255)), (Ashes, "catharsis", "Catharsis Remnants", "Catharsis", new Color32(196, 58, 70, 255))
            })
            {
                if (Empire(id) != null) continue;
                var those = Folk(new Empire { kind = kind });
                if (those.Count == 0) continue;
                // Whoever hates everybody else comes before whoever only loved Hawthorne
                var first = kind == "imperia" ? those.Find(r => Loyalists.Xeno(r.personality)) ?? those[0] : those[0];
                var home = kind == "imperia" ? Nobodys(Galaxy.Sol, true).FirstOrDefault() : Nobodys(Galaxy.Get("g28")).FirstOrDefault();
                any |= Rises(id, kind, name, people, first, home, colour) != null;
            }
            foreach (var e in State.empires.ToList())
            {
                if (Ruler(e) is Resident r && Folk(e).Contains(r)) { if (e.leader != Called(r)) { e.leader = Called(r); any = true; } continue; }
                if (e.ruler.Length == 0 && e.kind != "imperia") continue;
                var next = Folk(e).FirstOrDefault();
                if (next != null) { e.ruler = next.id; e.leader = Called(next); News($"{Crowns_(e, next)} rules {e.name} now"); any = true; continue; }
                if (e.ruler.Length == 0) continue;
                any = true;
                if (e.kind == "terran") { Falls(e, null); continue; }
                // Nobody is left in it
                Forgets(e.id);
                News($"{e.name} is no more: nobody is left in it");
            }
            if (any) Fly(save);
            return any;
        }

        /// <summary>An empire is gone without a trace.</summary>
        void Forgets(string id)
        {
            var s = State;
            s.empires.RemoveAll(e => e.id == id); s.holdings.RemoveAll(h => h.by == id); s.feuds.RemoveAll(f => f.by == id || f.on == id); s.bonds.RemoveAll(b => b.who == id || b.under == id && b.terms == Terms.Vassal);
            s.wars.RemoveAll(w => w.with == id); s.treaties.RemoveAll(t => t.with == id); s.envoys.RemoveAll(e => e.to == id);
            Faction.Knows(s);
        }

        /// <summary>It gives up of its own accord, because the player says so.</summary>
        public void Disbands(Empire e)
        {
            if (e.kind.Length > 0) return;
            Tell(Crowns_(e, Ruler(e)), $"{e.name.ToUpperInvariant()} IS NO MORE", "Its worlds belong to nobody again");
            News($"{e.name} disbanded because you asked for it");
            Forgets(e.id);
            Fly(save);
        }

        // ------------------------------------------------------------ whose world it is

        /// <summary>The realm that holds a world now. Null for the player's, and for nobody's.</summary>
        public Faction Owner(StarSystem s, StarWorld w)
        {
            if (s == null || w == null || w.kind == "gas" || Mine(s, w) != null) return null;
            string at = Key(s, w);
            if (State.holdings.Find(h => h.at == at) is Holding held) return Faction.Get(held.by);
            if (State.founded.Find(b => b.at == at) is Born born) return Faction.Get(born.id);
            return Faction.Of(w.Native(Chapter), Chapter);
        }
        public Faction Owner(string at) { var (s, w) = At(at); return Owner(s, w); }

        public Tie Under(Faction f) => f == null ? null : State.bonds.Find(b => b.who == f.id);
        /// <summary>Somebody else has made an end of them.</summary>
        public bool Ended(Faction f) => Under(f) is Tie { terms: Terms.Destroyed };

        /// <summary>A world changes hands between two of the others.</summary>
        /// <param name="won">In a war, and not as a gift.</param>
        void Hand(string at, string to, string from, bool won)
        {
            var (s, w) = At(at);
            if (w == null) return;
            var held = State.holdings.Find(h => h.at == at);
            State.holdings.RemoveAll(h => h.at == at);
            var own = Faction.Of(w.Native(Chapter), Chapter);
            if (own?.id != to) State.holdings.Add(new Holding { at = at, by = to, from = held != null && held.from.Length > 0 ? held.from : from ?? "" });
            foreach (var war in State.wars) war.held.Remove(at);
            if (!won || to != Terran) return;
            if (at == Carax && !State.rim) { State.rim = true; Decree("THE MILKY WAY IS NOW THE PLAZITH RIM", "the Milky Way", "the Plazith Rim"); }
            if (at == Zerry && !State.dranvamus) { State.dranvamus = true; Decree("THE ANDROMEDA GALAXY IS NOW THE DRANVAMUS GALAXY", "the Andromeda Galaxy", "the Dranvamus Galaxy"); }
        }

        void Decree(string big, string was, string now)
        {
            var e = Empire(Terran);
            if (e == null) return;
            string who = Crowns_(e, Ruler(e));
            Tell($"By decree of {who}", big, $"For as long as the Terran Empire holds {(was.Contains("Milky") ? "Carax" : "Alt-Zerry")}");
            News($"{who} renamed {was} {now}");
        }

        /// <summary>A name lasts only as long as the world that it was taken with.</summary>
        void Names()
        {
            string Who(string at) { var (s, w) = At(at); return w == null ? "" : Mine(s, w) != null ? Realm : Owner(s, w) is Faction f ? NameOf(f) : ""; }
            bool Theirs(string at) => State.holdings.Exists(h => h.at == at && h.by == Terran);
            if (State.rim && !Theirs(Carax))
            {
                State.rim = false;
                string who = Who(Carax);
                Tell(who.Length > 0 ? $"{who} has Carax" : "Carax is free", "THE PLAZITH RIM IS THE MILKY WAY AGAIN", "");
                News($"The Plazith Rim is the Milky Way again{(who.Length > 0 ? $": {who} has Carax" : "")}");
            }
            if (State.dranvamus && !Theirs(Zerry))
            {
                State.dranvamus = false;
                string who = Who(Zerry);
                Tell(who.Length > 0 ? $"{who} has Alt-Zerry" : "Alt-Zerry is free", "THE DRANVAMUS GALAXY IS ANDROMEDA AGAIN", "");
                News($"The Dranvamus Galaxy is Andromeda again{(who.Length > 0 ? $": {who} has Alt-Zerry" : "")}");
            }
        }

        /// <summary>One of the player's worlds, for somebody else. Nobody gets a name for a galaxy for a present.</summary>
        public void Gives(Dominion d, Faction to)
        {
            State.worlds.Remove(d);
            string name = At(d.at).world?.name ?? d.at;
            if (to != null) Hand(d.at, to.id, "", false);
            else if (Faction.Of(At(d.at).world?.Native(Chapter), Chapter) is Faction f && Gone(f)) State.worlds.Add(d);
            News(to != null ? $"You gave {name} to {NameOf(to)}" : $"You gave up {name}");
            Say(to != null ? $"{name} belongs to {NameOf(to)} now" : $"{name} is free", true);
            Names();
            Fly(save);
        }

        /// <summary>A realm that the player has made an end of gets its worlds and its freedom back.</summary>
        public bool Freed(Faction f)
        {
            if (!(Of(f) is Terms.Destroyed or Terms.Subjugated or Terms.Crushed)) return false;
            Returns(f);
            State.treaties.RemoveAll(t => t.with == f.id);
            State.wars.RemoveAll(w => w.with == f.id);
            Tell($"{Realm} gives everything back to them", $"{NameOf(f).ToUpperInvariant()} IS INDEPENDENT", $"{Counted_(Holds(f).Count)}, led by {Head(f)}");
            News($"You set {NameOf(f)} free");
            Names();
            Fly(save);
            return true;
        }
        static string Counted_(int n) => n == 1 ? "1 world" : $"{n} worlds";

        /// <summary>A realm that another one has made an end of rises again, for the player's money.</summary>
        public bool Revives(Faction f)
        {
            if (!Ended(f) || f.id == "sol" && Empire(Terran) != null || save.space.credits < Restoring) return false;
            save.space.credits -= Restoring;
            State.bonds.RemoveAll(b => b.who == f.id);
            var those = State.holdings.Where(h => h.from == f.id).ToList();
            foreach (var h in those) { State.holdings.Remove(h); if (f.empire != null) State.holdings.Add(new Holding { at = h.at, by = f.id }); }
            Tell("They take back what was theirs", $"{NameOf(f).ToUpperInvariant()} RISES AGAIN", Counted_(Holds(f).Count));
            News($"You paid for the return of {NameOf(f)}");
            Names();
            Fly(save);
            return true;
        }

        /// <summary>Whoever rules them has been beaten face to face, and that is the end of the war.</summary>
        public void Triumphs(Faction f) { if (War(f) is Conflict { won: false } w) { w.score = 100f; Win(f, w); } }

        /// <summary>What the player took from them is theirs again.</summary>
        void Returns(Faction f)
        {
            if (f.empire != null) foreach (var d in State.worlds.Where(w => w.from == f.id)) State.holdings.Add(new Holding { at = d.at, by = f.id });
            State.worlds.RemoveAll(w => w.from == f.id);
        }

        // ------------------------------------------------------------ setting one on another

        public Feud Feud(Faction f) => f == null ? null : State.feuds.Find(w => w.by == f.id);
        public IEnumerable<Feud> Against(Faction f) => State.feuds.Where(w => w.on == f.id);

        /// <summary>Why nobody can set them on anybody, or null.</summary>
        public string Unwilling(Faction f) =>
            Gone(f) || Ended(f) ? $"{NameOf(f)} is gone." : War(f) != null ? "You are at war with them. They will not listen to you."
            : Feud(f) is Feud w ? $"They are at war with {NameOf(Faction.Get(w.on))} already."
            : Chapter < 5 && f.empire == null ? "The realms have the Catharsis to think of. Ask again in Chapter V." : Holds(f).Count == 0 ? "They have no world to fight from." : null;

        /// <summary>Whom they could be set on.</summary>
        public List<Faction> Prey(Faction f) => Realms.Where(o => o.id != f.id && !Gone(o) && !Ended(o) && Holds(o).Count > 0 && (Chapter >= 5 || o.empire != null)
            && Under(o)?.under != f.id && Under(f)?.under != o.id && !State.feuds.Exists(w => w.by == o.id && w.on == f.id)).ToList();

        /// <summary>What they would go to war for: the capital, and the two worlds that a galaxy is named after.</summary>
        public List<string> Goals(Faction by, Faction on)
        {
            var those = Holds(on).Select(l => Key(l.system, l.world)).ToList();
            var goals = new List<string>();
            foreach (string at in new[] { Capital(on), Carax, Zerry }) if (those.Contains(at) && !goals.Contains(at)) goals.Add(at);
            // For Earth alone nobody takes the Federation over
            if (by.empire?.kind == "imperia") goals.Remove(Earth);
            return goals;
        }

        /// <summary>A world of nobody's that an empire marches on, because nobody stands in its way.</summary>
        public bool Marches(Faction by, string at)
        {
            var (s, w) = At(at);
            return w != null && Mine(s, w) == null && Owner(s, w) == null && by.empire != null && (at != Zerry || Reaches(by));
        }
        /// <summary>Andromeda is on the other side of the black hole beside Carax.</summary>
        bool Reaches(Faction by) => State.holdings.Exists(h => h.by == by.id && (h.at == Carax || h.at.StartsWith("m31/", StringComparison.Ordinal) || h.at.StartsWith("an", StringComparison.Ordinal)));
        public void March(Faction by, string at)
        {
            if (!Marches(by, at)) return;
            string name = At(at).world.name;
            Tell(NameOf(by), $"{name.ToUpperInvariant()} IS TAKEN", "Nobody stood in the way");
            News($"{NameOf(by)} took {name}");
            Hand(at, by.id, "", true);
            Names();
            Fly(save);
        }

        static readonly string[] Starts =
        {
            "\u201cThey have had it coming for years.\u201d", "\u201cI did not need much persuading.\u201d", "\u201cTell them we are on the way. No, do not. Let it be a surprise.\u201d", "\u201cThis galaxy is too small for the two of us.\u201d", "\u201cFinally somebody asks.\u201d"
        };

        public bool Sic(Faction by, Faction on, WarAim aim, string goal = "", bool sent = true)
        {
            if (by == null || on == null || Unwilling(by) != null || !Prey(by).Contains(on)) return false;
            State.feuds.Add(new Feud { by = by.id, on = on.id, aim = aim, goal = aim == WarAim.Conquest ? goal : "", sent = sent, luck = Random.Range(-6f, 6f) });
            string what = aim == WarAim.Conquest ? $"For {At(goal).world?.name}" : $"A war of {Called(aim)}";
            if (sent || by.empire?.kind == "terran") Tell(NameOf(by), $"DECLARES WAR ON {NameOf(on).ToUpperInvariant()}", $"{what}.  {Starts[Random.Range(0, Starts.Length)]}"); else Say($"{NameOf(by)} is at war with {NameOf(on)}", false);
            News($"{NameOf(by)} went to war with {NameOf(on)}: {char.ToLowerInvariant(what[0]) + what.Substring(1)}{(sent ? ", because you said so" : "")}");
            return true;
        }

        /// <summary>The player makes peace between two of the others.</summary>
        public void Calms(Feud w)
        {
            State.feuds.Remove(w);
            string text = $"{NameOf(Faction.Get(w.by))} and {NameOf(Faction.Get(w.on))} have made peace";
            Say(text, true);
            News(text + ", because you said so");
        }

        /// <summary>Money for one of the two.</summary>
        public bool Helps(Feud w, bool attacker)
        {
            if (w.fed > 0f || save.space.credits < Aid) return false;
            save.space.credits -= Aid;
            w.fed = 60f;
            w.score = Mathf.Clamp(w.score + (attacker ? 10f : -10f), -99f, 99f);
            Say($"{NameOf(Faction.Get(attacker ? w.by : w.on))} thanks you  \u00b7  {Mathf.RoundToInt(w.score):+0;-0;0}", true);
            return true;
        }

        /// <summary>What a realm can put into the field.</summary>
        public float Strength(Faction f)
        {
            float much = 12f + 9f * Mathf.Sqrt(Holds(f).Count);
            if (f.empire is Empire e)
            {
                var folk = Folk(e);
                if (folk.Count > 0) much += 0.6f * Residents.Level(folk[0], DateTime.UtcNow) + 4f * Mathf.Min(folk.Count - 1, 10);
                if (e.kind == "terran") much += 25f;
            }
            if (Of(f) == Terms.Vassal) much += 0.25f * save.growth.Level;
            foreach (var b in State.bonds) if (b.under == f.id && b.terms == Terms.Vassal) much += 8f;
            return much;
        }

        float beat;
        /// <summary>Everything that the others do among themselves.</summary>
        /// <returns>True when something is worth being written down.</returns>
        public bool Turmoil(float dt)
        {
            foreach (var w in State.feuds) w.fed = Mathf.Max(0f, w.fed - dt);
            if ((beat += dt) < Beat) return false;
            float past = beat;
            beat = 0f;
            bool any = Remains();
            State.feuds.RemoveAll(w => !Able(w));
            foreach (var w in State.feuds.ToList())
            {
                if (!State.feuds.Contains(w)) continue;
                float a = Strength(Faction.Get(w.by)), b = Strength(Faction.Get(w.on));
                w.age += past;
                w.score += Mathf.Sign(w.score) * Mathf.Max(0f, w.age / 60f - 10f) + Mathf.Clamp(16f * (a - b) / (a + b), -9f, 9f) + Random.Range(-6f, 6f) + w.luck + (w.sent ? 1.5f : 0.5f);
                if (Mathf.Abs(w.score) >= 100f) Decides(w, w.score > 0f);
                any = true;
            }
            any |= Ambitions(past);
            if (State.rulers) any |= Rulers(past);
            bool named = State.rim || State.dranvamus, two = State.rim && State.dranvamus;
            Names();
            any |= named != (State.rim || State.dranvamus) || two != (State.rim && State.dranvamus);
            if (any) Fly(save);
            return any;
        }
        /// <summary>Both sides are still there, and so is what they fight for.</summary>
        bool Able(Feud w)
        {
            Faction a = Faction.Get(w.by), b = Faction.Get(w.on);
            return a != null && b != null && Lives(a) && Lives(b) && !Gone(a) && !Gone(b) && !Ended(a) && !Ended(b) && Holds(a).Count > 0 && Holds(b).Count > 0 && (w.goal.Length == 0 || Owner(w.goal)?.id == b.id);
        }

        /// <summary>A war of two others is over.</summary>
        public void Decides(Feud w, bool won)
        {
            State.feuds.Remove(w);
            Faction a = Faction.Get(w.by), b = Faction.Get(w.on);
            if (a == null || b == null) return;
            string them = NameOf(a), theirs = NameOf(b);
            if (!won)
            {
                // Whoever attacks with more than one world pays for it with one
                var lost = a.empire == null ? default : Holds(a).FirstOrDefault(l => Key(l.system, l.world) != a.capital && Key(l.system, l.world) != Carax && Key(l.system, l.world) != Zerry);
                if (lost.world != null) Hand(Key(lost.system, lost.world), b.id, a.id, true);
                Tell($"{theirs} stands", $"{them.ToUpperInvariant()} IS BEATEN BACK", lost.world != null ? $"{lost.world.name} is the price of it" : "");
                News($"{them} lost its war on {theirs}");
                return;
            }
            News($"{them} won its war on {theirs}");
            if (a.empire?.kind == "imperia" && b.id == "sol" && w.aim != WarAim.Conquest) { Forms(a.empire, w.aim); return; }
            switch (w.aim)
            {
                case WarAim.Conquest:
                    string name = At(w.goal).world?.name ?? "";
                    Hand(w.goal, a.id, b.id, true);
                    if (w.goal != Carax && w.goal != Zerry || a.id != Terran) Tell(them, $"{name.ToUpperInvariant()} IS TAKEN", $"{theirs} has lost it");
                    if (w.goal == Earth && b.id == Terran) Falls(b.empire, a);
                    break;
                case WarAim.Vassalisation:
                    Loosens(b);
                    State.bonds.RemoveAll(o => o.who == b.id);
                    State.bonds.Add(new Tie { who = b.id, under = a.id, terms = Terms.Vassal });
                    Tell($"{theirs} surrenders", $"PUPPET OF {them.ToUpperInvariant()}", "");
                    break;
                default:
                    if (b.id == Terran)
                    {
                        foreach (var l in Holds(b)) if (State.holdings.Find(h => h.at == Key(l.system, l.world))?.from != "sol") Hand(Key(l.system, l.world), a.id, b.id, true);
                        Falls(b.empire, a);
                        break;
                    }
                    Loosens(b);
                    foreach (var l in Holds(b)) Hand(Key(l.system, l.world), a.id, b.id, true);
                    State.bonds.RemoveAll(o => o.who == b.id || o.under == b.id && o.terms == Terms.Vassal);
                    State.bonds.Add(new Tie { who = b.id, under = a.id, terms = Terms.Destroyed });
                    Tell($"{them} takes every world they held", $"{theirs.ToUpperInvariant()} IS DESTROYED", "");
                    break;
            }
        }

        /// <summary>Whatever the player had with a realm that somebody else has beaten is over.</summary>
        void Loosens(Faction f)
        {
            if (Of(f) is Terms.Vassal or Terms.Tributary) Say($"{NameOf(f)} does not answer to you any more", false);
            State.treaties.RemoveAll(t => t.with == f.id);
            if (State.wars.RemoveAll(w => w.with == f.id) > 0) Say($"Your war with {NameOf(f)} is over: somebody else has won it", false);
            Home(f, null);
        }

        // ------------------------------------------------------------ the Terran Empire

        /// <summary>Terra Imperia has beaten the Federation. Whoever led it takes that over and gives it a new name, and not everybody goes along.</summary>
        void Forms(Empire e, WarAim aim)
        {
            var sol = Faction.Get("sol");
            var those = Folk(e);
            var first = Ruler(e) ?? those.FirstOrDefault();
            string who = first != null ? Called(first) : e.leader;
            var land = Holds(sol).Select(l => Key(l.system, l.world)).ToList();
            Loosens(sol);
            State.bonds.RemoveAll(b => b.who == "sol" || b.under == "sol");
            State.bonds.Add(new Tie { who = "sol", under = Terran, terms = Terms.Destroyed });
            State.feuds.RemoveAll(w => w.by == "sol" || w.on == "sol");
            Forgets(Terran);
            var t = new Empire
            {
                id = Terran, kind = "terran", name = "The Terran Empire", people = "Terran", ruler = first?.id ?? "", leader = who, species = Species.Human, capital = Earth, colour = new Color32(122, 246, 214, 255)
            };
            // Every second one of the rest wants nothing to do with New London, and there is always somebody
            var rest = those.Where(r => r != first).ToList();
            if (first != null) t.members.Add(first.id);
            for (int i = 1; i < rest.Count; i += 2) t.members.Add(rest[i].id);
            State.empires.Add(t);
            Faction.Knows(State);
            foreach (string at in land) Hand(at, Terran, "sol", false);
            var stays = rest.FirstOrDefault(r => !t.members.Contains(r.id));
            e.ruler = stays?.id ?? "";
            e.leader = stays != null ? Called(stays) : Loyalists.Somebody(Dice(e.id + who) % 2 == 0, (int)(Dice(who) % 97));
            State.bonds.RemoveAll(b => b.who == e.id);
            State.bonds.Add(new Tie { who = e.id, under = Terran, terms = Terms.Vassal });
            string crown = Crowns_(t, first);
            Tell($"{crown} takes the House of Commons", "THE TERRAN EMPIRE", $"{Counted_(land.Count)}, and its capital is New London, on Earth");
            Tell("Some of them want nothing to do with New London", "THE REMNANTS STAY BEHIND", $"{Crowns_(e, stays)} leads them, as a puppet of the Terran Empire");
            News($"{who} {(aim == WarAim.Vassalisation ? "made the Federation surrender" : "broke the Federation")}, and it is the Terran Empire now, under {crown}");
            Fly(save);
            Exiled(true);
        }

        /// <summary>Earth is lost, and with it the empire. What was the Federation's is the Federation's again, and everybody in it is Terra Imperia's as before.</summary>
        void Falls(Empire t, Faction to)
        {
            string crown = Crowns_(t, Ruler(t)), first = t.ruler, was = t.leader;
            State.holdings.RemoveAll(h => h.by == Terran && h.from == "sol" || h.from == "sol" && to != null && h.by == to.id && h.at == Earth);
            Forgets(Terran);
            State.bonds.RemoveAll(b => b.who == "sol" || b.under == Terran);
            if (Empire(Left) is Empire e && first.Length > 0 && Folk(e).Exists(r => r.id == first)) { e.ruler = first; e.leader = was; }
            Tell($"{crown} has lost New London", "THE TERRAN EMPIRE FALLS", dead ? "The Human Federation of Sol stands again" : "Darius Ancin restores the Human Federation of Sol");
            News("The Terran Empire fell, and the Federation stands again");
            Names();
            Fly(save);
            Exiled(false);
        }
        /// <summary>He did not live to see any of this.</summary>
        bool dead => save.station != null && (save.station.usurper || save.station.slain?.Contains("darius") == true);

        /// <summary>What the Terran Empire wants: Carax, and then Alt-Zerry. Not from the player.</summary>
        bool Ambitions(float dt)
        {
            var f = Faction.Get(Terran);
            if (f == null || Gone(f) || (State.ambition += dt) < Ambition) return false;
            State.ambition = 0f;
            if (Feud(f) != null || War(f) != null || Of(f) == Terms.Vassal) return false;
            foreach (string at in new[] { Carax, Zerry })
            {
                if (State.holdings.Exists(h => h.at == at && h.by == Terran) || at == Zerry && !Reaches(f)) continue;
                if (Marches(f, at)) { March(f, at); return true; }
                if (Owner(at) is Faction on && Prey(f).Contains(on)) return Sic(f, on, WarAim.Conquest, at, false);
            }
            return false;
        }

        // ------------------------------------------------------------ left to themselves

        float founds, grows, quarrels;
        /// <summary>Only when the player has allowed it: residents found empires, take in worlds and go to war with each other, and a villain may go to war with the player.</summary>
        bool Rulers(float dt)
        {
            bool any = false;
            var now = DateTime.UtcNow;
            var own = State.empires.Where(e => e.kind.Length == 0 && Faction.Get(e.id) is Faction f && !Gone(f) && !Ended(f)).ToList();
            int most = Mathf.Clamp((save.residents?.Count ?? 0) / 6, 4, 24);
            if ((founds += dt) > 150f && own.Count < most)
            {
                founds = 0f;
                var next = save.residents?.Where(r => May(r) && Residents.Level(r, now) >= Crowned).OrderBy(r => r.alignment == Alignment.Villain ? 0 : r.alignment == Alignment.Neutral ? 1 : 2).ThenBy(r => Dice(r.id)).FirstOrDefault();
                if (next != null && Founds(next, "") is Empire e) { Say($"{Called(next)} has founded {e.name}", true); any = true; }
            }
            if ((grows += dt) > 60f)
            {
                grows = 0f;
                foreach (var e in own)
                {
                    if ((e.grown += 60f) < 240f) continue;
                    e.grown = 0f;
                    int has = State.holdings.Count(h => h.by == e.id);
                    if (has >= 3 + (Ruler(e) is Resident r ? Residents.Level(r, now) / 10 : 0) || !(At(e.capital).system is StarSystem home)) continue;
                    var at = Nobodys(home).FirstOrDefault();
                    if (at.world == null) continue;
                    State.holdings.Add(new Holding { at = Key(at.system, at.world), by = e.id });
                    any = true;
                }
            }
            if ((quarrels += dt) > 360f)
            {
                quarrels = 0f;
                var able = own.Where(e => Unwilling(Faction.Get(e.id)) == null && (Ruler(e)?.alignment ?? Alignment.Neutral) != Alignment.Hero).ToList();
                if (able.Count == 0) return any;
                var e = able[Random.Range(0, able.Count)];
                var f = Faction.Get(e.id);
                if (Ruler(e)?.alignment == Alignment.Villain && State.wars.Count(w => Faction.Get(w.with)?.empire != null) < 2 && Of(f) == Terms.None && State.worlds.Count > 0 && Random.value < 0.25f)
                {
                    State.wars.Add(new Conflict { with = f.id, aim = WarAim.Annihilation });
                    Tell(Crowns_(e, Ruler(e)), $"{e.name.ToUpperInvariant()} DECLARES WAR ON YOU", "They will come for your colonies. Diplomacy, Wars");
                    News($"{e.name} went to war with you");
                    return true;
                }
                var prey = Prey(f).Where(o => o.empire != null && o.empire.kind != "terran").ToList();
                if (prey.Count > 0 && State.feuds.Count < 3) any |= Sic(f, prey[Random.Range(0, prey.Count)], Random.value < 0.5f ? WarAim.Annihilation : WarAim.Vassalisation, "", false);
            }
            return any;
        }

        /// <summary>A line for the pages about wars. The last thirty are kept.</summary>
        void News(string text)
        {
            State.news.Insert(0, text);
            if (State.news.Count > 30) State.news.RemoveRange(30, State.news.Count - 30);
        }

        /// <summary>All of it in the flags of the maps.</summary>
        static void Flies(ExpeditionSave save, int chapter, Dictionary<object, string> flags, Dictionary<string, Color32> colours)
        {
            var s = save.space.state;
            Galaxies.Rim = s.rim; Galaxies.Dranvamus = s.dranvamus;
            if (s.holdings == null || s.bonds == null) return;
            string Name(string id) => Faction.Get(id) is Faction f ? NameOf(f, s.treaties.Find(t => t.with == id)) : "";
            string Tail(string id) => s.treaties.Find(t => t.with == id) is Treaty { terms: Terms.Vassal } ? $" \u00b7 puppet of {Named(save)}" : s.bonds.Find(b => b.who == id) is Tie { terms: Terms.Vassal } b ? $" \u00b7 puppet of {Name(b.under)}" : "";
            foreach (var b in s.bonds)
            {
                if (b.terms != Terms.Vassal || !(Faction.Get(b.who) is Faction f) || f.empire != null) continue;
                foreach (var l in Lands(f, chapter)) flags[l.world] = $"{Name(b.who)} \u00b7 puppet of {Name(b.under)}";
            }
            foreach (var h in s.holdings)
            {
                var (y, w) = At(h.at);
                if (w == null || !(Faction.Get(h.by) is Faction f)) continue;
                string name = Name(h.by);
                colours[name] = f.colour;
                flags[w] = name + (f.empire?.capital == h.at ? $" \u00b7 their capital, {f.head}" : h.from.Length > 0 && Faction.Get(h.from) is Faction was ? $" \u00b7 taken from {was.name}" : "") + Tail(h.by);
                if (y.home == w.id || y.home.Length == 0 || !flags.ContainsKey(y) && y.Native(chapter).StartsWith("Unclaimed", StringComparison.Ordinal)) flags[y] = name;
            }
        }
    }
}
