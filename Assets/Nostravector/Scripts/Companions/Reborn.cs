using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>One of those whom the player has beaten and anointed: after them, or one of their crew. Kept in the save.</summary>
    [Serializable]
    public class Risen
    {
        /// <summary>"pontifex:2". The first ones of older saves have no number.</summary>
        public string id = "", name = "";
        /// <summary>They are after whoever made them. Otherwise they serve.</summary>
        public bool hunts;
        /// <summary>How often they have beaten the player, and their level. Every time makes them much stronger.</summary>
        public int kills, level;
        /// <summary>Where they are while they hunt: a world as "sol/mars", or Reborn.Ship or Reborn.Hold. Empty for somewhere between the stars.</summary>
        public string at = "";
        /// <summary>Since when, in UTC ticks.</summary>
        public long since;
        /// <summary>One of the crew who stays on the ship.</summary>
        public bool rests;
        /// <summary>The resident in whose guard they stood. Empty for the decks of the Cygnus and the dark under Ulmira I.</summary>
        public string from = "";
        public string Kind => Reborn.Kind(id) ?? "";
    }

    /// <summary>
    /// A Pontifex Maximus, a Sister of Hawthorne or a Spawn of the Catharsis, made out of somebody who was beaten. As in the browser game there can be as many
    /// of them as the player likes, each with a name, a level and a file of their own, but only one of each kind is after them at a time. Those roam from world
    /// to world and come for the player where they meet; every time that they win they come back much stronger. Beaten again they kneel: they join the crew, and
    /// from there they can settle down as residents. A resident like that keeps a guard, and whoever beats them and their guard may anoint one of it. So there
    /// are always new ones, long after Terra Imperia is gone. What happens in the scene is in Space/SpaceReborn.cs.
    /// </summary>
    public static class Reborn
    {
        public const string Pontifex = "pontifex", Sister = "sister", Spawn = "spawn";
        public static readonly string[] Kinds = { Pontifex, Sister, Spawn };
        /// <summary>Not worlds: the decks of the Cygnus, and the hold under the needle of Ulmira.</summary>
        public const string Ship = "#cygnus", Hold = "#hold";
        public const int Top = 100;
        /// <summary>What claws do, against a bare hand.</summary>
        public const float Claws = 3.2f;
        /// <summary>Minutes in one place, and the same while the player is on the ground in that system.</summary>
        const double Stays = 9, Nears = 3;

        /// <summary>Which of the three an id is about, or null.</summary>
        public static string Kind(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            int cut = id.IndexOf(':');
            return Array.Find(Kinds, k => cut < 0 ? k == id : k.Length == cut && id.StartsWith(k, StringComparison.Ordinal));
        }
        static string Person(string kind) => kind == Pontifex ? "PontifexMaximus" : kind == Sister ? "SisterOfHawthorne" : "CatharsisSpawn";
        /// <summary>Which of them somebody is by their body, or null.</summary>
        public static string Of(WandererLook look) => string.IsNullOrEmpty(look?.person) ? null : Array.Find(Kinds, k => Person(k) == look.person);
        public static string Title(string kind) => kind == Pontifex ? "Pontifex Maximus" : kind == Sister ? "Sister of Hawthorne" : "Spawn of the Catharsis";
        public static string Arms(string kind) => kind == Pontifex ? "weapon.scythe.pontifex" : kind == Sister ? "weapon.scythe.sister" : "";
        public static string He(string kind) => kind == Pontifex ? "he" : kind == Sister ? "she" : "it";
        public static string Him(string kind) => kind == Pontifex ? "him" : kind == Sister ? "her" : "it";
        public static string His(string kind) => kind == Pontifex ? "his" : kind == Sister ? "her" : "its";
        public static WandererLook Look(string kind, string name) => new WandererLook { callsign = name.ToUpperInvariant(), species = kind == Spawn ? Species.Minotaurus : Species.Human, gender = kind == Sister ? Gender.Female : Gender.Male, person = Person(kind) };
        static int Least(string kind) => kind == Spawn ? 30 : 20;

        // ------------------------------------------------------------ who there is

        public static Risen Find(StationProgress story, string id) => story?.risen?.Find(r => r.id == id);
        /// <summary>The one of a kind who is after the player, or null.</summary>
        public static Risen Hunter(StationProgress story, string kind) => story?.risen?.Find(r => r.hunts && r.Kind == kind);
        public static IEnumerable<Risen> Crew(StationProgress story) => (story?.risen ?? new List<Risen>()).Where(r => !r.hunts);
        /// <summary>Residents who were anointed once.</summary>
        public static IEnumerable<Resident> Settled(ExpeditionSave save) => (save?.residents ?? new List<Resident>()).Where(r => Of(r.look) != null);
        public static bool Any(ExpeditionSave save) => save?.station?.risen?.Count > 0 || Settled(save).Any();

        /// <summary>Older saves knew one of each, and a name for it. From here on they are like all the others.</summary>
        public static void Tidy(ExpeditionSave save)
        {
            var s = save.station;
            s.risen ??= new List<Risen>();
            s.named ??= new List<StationProgress.Given>();
            foreach (var (kind, hunts) in new[] { (Pontifex, s.pontifexHunts), (Sister, s.sisterHunts), (Spawn, s.spawnHunts) })
            {
                bool serves = s.company.Contains(kind);
                if (hunts > 0 || serves)
                {
                    var one = Find(s, kind);
                    if (one == null)
                    {
                        string name = s.named.Find(n => n.id == kind)?.name;
                        s.risen.Add(one = new Risen { id = kind, name = !string.IsNullOrEmpty(name) ? name : kind == Spawn ? "Orun-thar" : Loyalists.Somebody(kind == Sister, Random.Range(0, 900)) });
                    }
                    one.hunts = !serves;
                    one.level = Mathf.Max(one.level, Least(kind));
                    if (one.hunts) { one.at = kind == Spawn ? Hold : Ship; while (one.kills < hunts - 1) Wins(one); }
                }
                s.named.RemoveAll(n => n.id == kind);
            }
            s.pontifexHunts = s.sisterHunts = s.spawnHunts = 0;
            // Whoever has left the crew in some other way is not one of them any more
            s.risen.RemoveAll(r => r.Kind.Length == 0 || !r.hunts && !s.company.Contains(r.id));
        }

        // ------------------------------------------------------------ what becomes of them

        /// <summary>Somebody gets up again, as something else, and is after the player from now on.</summary>
        public static Risen Makes(ExpeditionSave save, string kind, string name, string at, string from = "")
        {
            var s = save.station;
            var one = new Risen { id = $"{kind}:{++s.anointed}", name = name, hunts = true, level = Mathf.Clamp((save.growth?.Level ?? 1) + 3, Least(kind), Top), at = at, from = from, since = DateTime.UtcNow.Ticks };
            s.risen.Add(one);
            return one;
        }

        /// <summary>They have beaten the player: eight levels and an eighth of what they had, as in the browser game.</summary>
        public static void Wins(Risen one)
        {
            one.kills++;
            one.level = Mathf.Min(Top, one.level + 8 + Mathf.RoundToInt(one.level * 0.12f));
        }

        /// <summary>They kneel, and are one of the crew.</summary>
        public static void Joins(ExpeditionSave save, Risen one)
        {
            one.hunts = false; one.at = "";
            if (!save.station.company.Contains(one.id)) save.station.company.Add(one.id);
        }

        /// <summary>Dead, or gone for good.</summary>
        public static void Ends(ExpeditionSave save, Risen one)
        {
            save.station.risen.Remove(one);
            save.station.company.Remove(one.id);
            save.standing?.bonds?.RemoveAll(b => b.id == one.id);
            save.growth?.company?.RemoveAll(c => c.who == one.id);
        }

        /// <summary>One of the crew settles down in this world for good. Null when there is no room, or they are away for the player.</summary>
        public static Resident Settles(ExpeditionSave save, Risen one)
        {
            if (one.hunts || save.residents.Count >= Residents.Most || save.space?.state?.Away(one.id) == true) return null;
            var file = CompanionFile.Get(one.id);
            var r = Residents.Made(global::Nostravector.Person.NewId(), Look(one.Kind, one.name), Morals.Of(save.standing?.Known(one.id).at ?? -60f),
                one.Kind == Spawn ? "Was beaten twice and given a name. Loves fighting. Says little." : "Was a soldier once, until somebody gave them a burning heart. Loves fighting.", DateTime.UtcNow);
            r.level = file != null ? Mathf.Min(Top, Levels.Companion(save.growth, file)) : one.level;
            r.held = Arms(one.Kind);
            Ends(save, one);
            return r;
        }

        static readonly string[] Brood_ = { "First", "Second" };
        /// <summary>Those who stand guard for a resident who was anointed once: a man and a woman in armour, or two more Spawn.</summary>
        public static List<Stranger> Guard(Resident lord, int level, SpeciesCatalog catalog)
        {
            string kind = Of(lord.look), whose = Speech.Name(lord.look.callsign);
            var guard = new List<Stranger>();
            int n = Random.Range(0, 900), rank = Mathf.Max(8, level - 4);
            for (int i = 0; i < 2; i++)
            {
                if (kind == Spawn)
                {
                    guard.Add(new Stranger { id = $"guard.{lord.id}.{i}", alignment = Alignment.Villain, trade = $"one of the brood of {whose}", rank = rank, look = Look(Spawn, $"The {Brood_[i]} of the Brood") });
                    continue;
                }
                Stranger s;
                do s = Loyalists.Soldier(n++, rank, catalog); while (s.look.gender == Gender.Female != (i == 1));
                s.id = $"guard.{lord.id}.{i}"; s.imperia = false; s.trade = $"one of the guard of {whose}";
                guard.Add(s);
            }
            return guard;
        }
        /// <summary>What a beaten soldier would become.</summary>
        public static string Becomes(Resident who) => Of(who.look) ?? (who.look.gender == Gender.Female ? Sister : Pontifex);

        // ------------------------------------------------------------ where they are

        static readonly string[] Shut = { "sgra", "g28" };
        static string Key(StarSystem s, StarWorld w) => s.id + "/" + w.id;
        static List<string> Worlds(StarSystem s) => s == null || Array.IndexOf(Shut, s.id) >= 0 ? new List<string>() : s.worlds.Where(w => w.kind != "gas" && w.kind != "station" && !w.minor).Select(w => Key(s, w)).ToList();

        /// <summary>
        /// Whoever hunts moves on after a while: mostly to where the player is, sometimes back to the dark under Ulmira or to a star that the player knows.
        /// Where the player stands on a world of the same system they come there next, and there they stay. True when they have moved.
        /// </summary>
        /// <param name="ashore">The world that the player walks on, as "sol/mars". Empty for none.</param>
        public static bool Roams(ExpeditionSave save, Risen one, DateTime utc, StarSystem near, string ashore)
        {
            if (!one.hunts || one.at == Ship && !save.station.cygnusTaken || one.at.Length > 0 && one.at == ashore) return false;
            if (one.since <= 0 || one.since > utc.Ticks) one.since = utc.Ticks;
            bool close = near != null && one.at.StartsWith(near.id + "/", StringComparison.Ordinal), lands = ashore.Length > 0 && near != null && Array.IndexOf(Shut, near.id) < 0;
            if (new TimeSpan(utc.Ticks - one.since).TotalMinutes < (close && lands ? Nears : Stays)) return false;
            string to = "";
            var here = Worlds(near);
            float luck = Random.value;
            if (close && lands) to = ashore;
            else if (one.Kind == Spawn && save.station.ulmiraFallen && one.at != Hold && luck < 0.15f) to = Hold;
            else if (here.Count > 0 && luck < 0.75f) to = here[Random.Range(0, here.Count)];
            else
            {
                var known = (save.space?.visited ?? new List<string>()).Select(Galaxy.Get).Where(s => s != null && s != near && Worlds(s).Count > 0).ToList();
                var some = Worlds(known.Count > 0 ? known[Random.Range(0, known.Count)] : Galaxy.Sol);
                to = some[Random.Range(0, some.Count)];
            }
            one.since = utc.Ticks;
            if (to == one.at) return false;
            one.at = to;
            return true;
        }

        /// <summary>The star they are at, or null.</summary>
        public static StarSystem System(Risen one) => one.at.IndexOf('/') is int cut && cut > 0 ? Galaxy.Get(one.at.Substring(0, cut)) : one.at == Hold ? Galaxy.Get("g28") : one.at == Ship ? Galaxy.Sol : null;
        static StarWorld World(Risen one) => System(one) is StarSystem s && one.at.IndexOf('/') is int cut && cut > 0 ? Array.Find(s.worlds, w => w.id == one.at.Substring(cut + 1)) : null;
        /// <summary>"on Mars, in Sol".</summary>
        public static string Where(Risen one) => one.at == Hold ? "in the dark under Ulmira I" : one.at == Ship ? "aboard the Cygnus Terra Imperius" : World(one) is StarWorld w ? $"on {w.name}, in {System(one).name}" : "between the stars";
        /// <summary>"Mars", for the end of a line.</summary>
        public static string Spot(Risen one) => one.at == Hold ? "Ulmira I" : one.at == Ship ? "the Cygnus" : World(one)?.name ?? "on the way";
        public static string Since(Risen one, DateTime utc)
        {
            int minutes = one.since <= 0 ? 0 : (int)new TimeSpan(Math.Max(0, utc.Ticks - one.since)).TotalMinutes;
            return minutes < 1 ? "since a moment ago" : minutes < 60 ? $"for {minutes} minute{(minutes == 1 ? "" : "s")}" : $"for {minutes / 60} hour{(minutes / 60 == 1 ? "" : "s")}";
        }
        public static string Beat(Risen one) => one.kills == 0 ? "never yet" : one.kills == 1 ? "once" : one.kills == 2 ? "twice" : $"{one.kills} times";

        // ------------------------------------------------------------ their files

        static readonly Dictionary<string, CompanionFile> files = new Dictionary<string, CompanionFile>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Forget() => files.Clear();

        /// <summary>One of them as a companion like all the others: the words and the voice of their kind, and a name and a level of their own.</summary>
        public static CompanionFile File(ExpeditionSave save, string id)
        {
            if (!(Kind(id) is string kind) || !(Find(save?.station, id) is Risen one)) return null;
            var like = Array.Find(CompanionFile.All, c => c.id == kind);
            if (like == null) return null;
            if (!files.TryGetValue(id, out var file)) { files[id] = file = JsonUtility.FromJson<CompanionFile>(JsonUtility.ToJson(like)); file.id = id; file.rank = Title(kind); file.grade = one.level; }
            file.name = one.name;
            file.level = one.level;
            if (one.from.Length > 0)
                file.about = kind == Spawn ? $"A Spawn of the Catharsis from the brood of {one.from}. It was beaten, and given a name instead of an end. It hunted whoever did that, until it knelt a second time."
                    : $"One of the guard of {one.from}, who went down on one knee, and was anointed instead of killed. The heart they were given does not tire.";
            return file;
        }

        /// <summary>The Nostrapedia has one file for each of those who serve, by their own name, in place of the one that is written for their kind.</summary>
        public static Nostrapedia.Entry[] Files(Nostrapedia.Entry[] entries, ExpeditionSave save)
        {
            if (!Crew(save?.station).Any()) return entries;
            var all = new List<Nostrapedia.Entry>();
            foreach (var e in entries)
            {
                var those = e.id.EndsWith("-left", StringComparison.Ordinal) && Kind(Nostrapedia.Mate(e.id)) is string kind ? Crew(save.station).Where(r => r.Kind == kind).ToList() : null;
                if (those == null || those.Count == 0) { all.Add(e); continue; }
                foreach (var one in those) all.Add(Written(e, one, save));
            }
            return all.ToArray();
        }

        static Nostrapedia.Entry Written(Nostrapedia.Entry of, Risen one, ExpeditionSave save)
        {
            var e = of.Copy();
            e.mate = one.id;
            var facts = of.facts.ToList();
            if (one.from.Length > 0)
            {
                string kind = one.Kind;
                int once = facts.FindIndex(f => f.label is "Once" or "Home");
                if (once >= 0) facts[once] = new Nostrapedia.Fact { label = facts[once].label, value = kind == Spawn ? $"The brood of {one.from}" : $"One of the guard of {one.from}" };
                e.text = kind == Spawn ? new[]
                {
                    $"{of.name} was one of the brood that {one.from} kept. You broke through all of them, and when this one knelt you gave it a name.",
                    "It hunted you from world to world, and it grew with every time that it won. When you beat it again it knelt, and followed you."
                } : new[]
                {
                    $"{(kind == Sister ? "She" : "He")} stood guard for {one.from}, who was anointed by you as well. You beat them all, and instead of an end you gave {Him(kind)} a burning heart.",
                    $"{(kind == Sister ? "She" : "He")} hunted you for it from world to world, and grew stronger every time that {He(kind)} won. Then you beat {Him(kind)} a second time, and {He(kind)} knelt."
                };
            }
            facts.Add(new Nostrapedia.Fact { label = "Level", value = (CompanionFile.Kept == save && save.growth != null && CompanionFile.Get(one.id) is CompanionFile file ? Levels.Companion(save.growth, file) : one.level).ToString() });
            facts.Add(new Nostrapedia.Fact { label = "Has beaten you", value = char.ToUpperInvariant(Beat(one)[0]) + Beat(one).Substring(1) });
            e.facts = facts.ToArray();
            return e;
        }
    }
}
