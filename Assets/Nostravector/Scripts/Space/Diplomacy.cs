using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What a war is fought for.</summary>
    public enum WarAim { Annihilation, Subjugation, Vassalisation, Tribute, Crush, Conquest, Liberation }

    /// <summary>What became of a realm that lost.</summary>
    public enum Terms { None, Destroyed, Crushed, Subjugated, Vassal, Tributary, Restored }

    /// <summary>A war of the player's.</summary>
    [Serializable]
    public class Conflict
    {
        public string with = "";
        public WarAim aim;
        /// <summary>100 wins it.</summary>
        public float score;
        /// <summary>They have surrendered and wait for their terms.</summary>
        public bool won;
        /// <summary>They declared it, and only they could end it.</summary>
        public bool theirs;
        /// <summary>Whose call they came to. Empty for whoever is in it for themselves.</summary>
        public string beside = "";
        /// <summary>Their worlds that the player has taken, as "system/world".</summary>
        public List<string> held = new List<string>();
    }

    [Serializable]
    public class Treaty
    {
        public string with = "";
        public Terms terms;
        /// <summary>What a puppet is called now, and the companion who rules it. Empty for their own name and their own leader.</summary>
        public string name = "", leader = "";
        /// <summary>Seconds since they last paid, and all they have paid.</summary>
        public float since;
        public int paid;
    }

    /// <summary>A world that is the player's.</summary>
    [Serializable]
    public class Dominion
    {
        /// <summary>As "system/world".</summary>
        public string at = "";
        /// <summary>"comp:" and a companion, "res:" and a resident, "name:" and what somebody is called. Empty for nobody.</summary>
        public string governor = "";
        /// <summary>The realm it was taken from. Empty for one that belonged to nobody.</summary>
        public string from = "";
        /// <summary>What its people do, and how many paydays it will take them to get over the last raid (Colonies.cs).</summary>
        public Toil toil;
        public int hurt;
    }

    /// <summary>A companion who serves another realm.</summary>
    [Serializable]
    public class Envoy
    {
        public string who = "", to = "";
        /// <summary>They sit on its throne, for the player.</summary>
        public bool rules;
    }

    /// <summary>What the player is to the realms of the galaxy.</summary>
    [Serializable]
    public class Statecraft
    {
        public string realm = "";
        public int colour;
        /// <summary>Terra Imperia's declaration of war has been heard.</summary>
        public bool declared;
        public List<Conflict> wars = new List<Conflict>();
        public List<Treaty> treaties = new List<Treaty>();
        public List<Dominion> worlds = new List<Dominion>();
        public List<Envoy> envoys = new List<Envoy>();
        /// <summary>Realms of species that the player has made.</summary>
        public List<Born> founded = new List<Born>();

        /// <summary>The realms of residents, the wars of others, and whose worlds and whose puppets that has made (Empires.cs).</summary>
        public List<Empire> empires = new List<Empire>();
        public List<Feud> feuds = new List<Feud>();
        public List<Holding> holdings = new List<Holding>();
        public List<Tie> bonds = new List<Tie>();
        /// <summary>What has become of them, the latest first.</summary>
        public List<string> news = new List<string>();
        /// <summary>Residents may found empires and go to war on their own.</summary>
        public bool rulers;
        /// <summary>The Terran Empire has renamed the Milky Way, and Andromeda.</summary>
        public bool rim, dranvamus;
        public float ambition;
        /// <summary>Seconds since the worlds last paid, and until somebody comes for one of them; what lies in the stores; and who is on the way (Colonies.cs).</summary>
        public float paid, calm;
        public List<Stack> stores = new List<Stack>();
        public Assault assault = new Assault();

        public bool Away(string companion) => envoys.Exists(e => e.who == companion);
    }

    /// <summary>One of the realms of the story.</summary>
    public class Faction
    {
        public string id, name, people, fleet, capital = "";
        /// <summary>How the flags of its worlds begin.</summary>
        public string flag;
        public Species species;
        public Color32 colour;
        public int from = 3, until = 5;
        /// <summary>Some come and go with the story. Null for those who are always there.</summary>
        public Func<StationProgress, bool> there;
        public bool Lives(int chapter, StationProgress story) => chapter >= from && (chapter <= until || id == Imperia && story?.OrionReigns == true) && (there == null || story != null && there(story));
        /// <summary>Who governs its worlds.</summary>
        public string[] governors = Array.Empty<string>();

        /// <summary>Whoever rules it, for those that the player has called into being. Null for the realms of the story.</summary>
        public string head;
        /// <summary>All of them, with those of this game.</summary>
        public static Faction[] All { get; private set; }
        static Faction() => All = Known;
        /// <summary>The empire behind it, for those of residents.</summary>
        public Empire empire;
        public static void Knows(Statecraft state) => All = state == null || (state.founded?.Count ?? 0) + (state.empires?.Count ?? 0) == 0 ? Known : Known.Concat((state.founded ?? new List<Born>()).Select(b => new Faction
        {
            id = b.id, name = b.name, flag = b.name, people = b.people, fleet = b.name, capital = b.at, species = Species.Human, colour = b.colour, head = b.leader
        })).Concat((state.empires ?? new List<Empire>()).Select(e => new Faction
        {
            id = e.id, name = e.name, flag = e.name, people = e.people, fleet = e.name, capital = e.capital, species = e.species, colour = e.colour, head = Diplomacy.Crowned_(e), empire = e
        })).ToArray();

        static readonly Faction[] Known =
        {
            new Faction { id = "chompy", name = "The Chompy Empire", flag = "The Chompy Empire", people = "Chompy", fleet = "Chompy Navy", capital = "steca/aridaxx", species = Species.Chompy, colour = new Color32(154, 92, 255, 255), governors = new[] { "Kraxa", "Hiss-Tamar", "Vorro", "Chazzik", "Ombrel" } },
            new Faction { id = "timpur", name = "The Republic of Timpur", flag = "The Republic of Timpur", people = "Timpur", fleet = "Timpur Republic Guard", capital = "g471/g471-1", species = Species.Taredesiban, colour = new Color32(46, 230, 255, 255), governors = new[] { "Senator Ivaro", "Senator Quellith", "Senator Darsa" } },
            new Faction { id = "grek", name = "The Grek Empire", flag = "The Grek", people = "Grek", fleet = "Grek Fleet", capital = "sgra/carax", species = Species.Grek, colour = new Color32(63, 212, 94, 255), governors = new[] { "Hierarch Ur-Kel", "Hierarch Om-Vash", "Hierarch Ka-Dren" } },
            new Faction { id = "catharsis", name = "The Catharsis", flag = "The Catharsis", people = "Catharsis", fleet = "Catharsis", capital = "g28/g28-1", species = Species.Human, colour = new Color32(227, 36, 47, 255), until = 4, governors = new[] { "Herald Vyx", "Herald Ossen" } },
            new Faction { id = "sol", name = "Human Federation of Sol", flag = "Human Federation of Sol", people = "Human", fleet = "Federation Navy", capital = "sol/earth", species = Species.Human, colour = new Color32(63, 134, 255, 255), governors = new[] { "Marshal Okafor", "Marshal Brandt", "Marshal Reyes" } },
            new Faction { id = "erisian", name = "The Erisian Empire", flag = "The Erisian Empire", people = "Erisian", fleet = "Erisian Guard", capital = "sol/eris", species = Species.Erisian, colour = new Color32(255, 111, 196, 255), governors = new[] { "Lady Seraveth", "Lord Aldrecai", "Lady Ysmira" } },
            new Faction { id = Imperia, name = "Terra Imperia", flag = "Terra Imperia", people = "Human", fleet = "Terra Imperia", capital = "sol/mercury", species = Species.Human, colour = new Color32(31, 196, 160, 255), until = 3, there = s => !s.hawthorneBeaten || s.OrionReigns, governors = new[] { "Aurelian Voss", "Septimus Crane" } },
            new Faction { id = Nox, name = "Nox Imperia", flag = "Nox Imperia", people = "Human", fleet = "Nox Imperia", capital = "sol/venus", species = Species.Human, colour = new Color32(58, 170, 255, 255), there = s => s.noxImperia, governors = new[] { "Silas Brennan" } },
            new Faction { id = Exiles, name = "The Erisian Resistance", flag = "The Erisian Resistance", people = "Erisian", fleet = "Erisian Resistance", species = Species.Erisian, colour = new Color32(201, 154, 224, 255), until = 3, there = s => s.warCalled && !s.erisFree },
            new Faction { id = Humans, name = "The Human Resistance", flag = "The Human Resistance", people = "Human", fleet = "Human Resistance", species = Species.Human, colour = new Color32(159, 208, 255, 255), until = 3, there = s => s.warCalled && !s.hawthorneBeaten },
            new Faction { id = "order", name = "The Order of Archamus", flag = "The Order of Archamus", people = "Archamite", fleet = "Order of Archamus", capital = "malana/archiostal", species = Species.Grek, colour = new Color32(255, 211, 106, 255), until = 3, governors = new[] { "Brother Om-Tesh", "Sister Ur-Ven" } }
        };
        public const string Imperia = "imperia", Nox = "nox", Exiles = "erisres", Humans = "humres";
        public static Faction Get(string id) => Array.Find(All, f => f.id == id);
        /// <summary>Whose flag that is, or null for nobody's.</summary>
        public static Faction Of(string flag, int chapter) => Array.Find(Known, f => chapter >= f.from && chapter <= f.until && flag != null && flag.StartsWith(f.flag, StringComparison.Ordinal));
    }

    /// <summary>
    /// The rules of the browser game's Diplomacy: wars on the realms of the story and what they are fought for, worlds of one's own and who
    /// governs them, and companions who serve somebody else. Everything here changes the save and the flags, and nothing else. What it means
    /// in the world is in SpaceDiplomacy.cs. A war is won at a score of 100: each of their ships shot down where they live counts 6, each of
    /// their worlds taken 15, and their capital 25.
    /// </summary>
    public partial class Diplomacy
    {
        public const int PerShip = 6, PerWorld = 15, PerCapital = 25, Tributes = 300;
        /// <summary>In credits. The browser game counts in units, and a Unity ship costs a good deal more of these than of those.</summary>
        public const int Founding = 5000, Restoring = 100000;
        /// <summary>Terra Imperia's war does not end before Hawthorne does.</summary>
        const float Stands = 99f;

        static readonly (string name, string about)[] Aims =
        {
            ("Annihilation", "Destroy them completely. Every world they hold becomes one of your colonies."),
            ("Subjugation", "Like Annihilation, every world they held becomes your colony, but a {0} Resistance rises from the ashes and fights you in their old space until you crush it."),
            ("Vassalisation", "Make them your puppet. Afterwards you choose their leader, one of your companions or their own, and can rename them."),
            ("Tribute", "Like Vassalisation, but they keep their own leader and name, and pay you tribute for as long as the arrangement stands."),
            ("Crush the resistance", "War on a resistance: shoot down its fighters in its old space until it breaks."),
            ("Conquest", "For one world, and no more than that."),
            ("Liberation", "Every world they have taken goes back to whoever it was taken from.")
        };
        public static string Called(WarAim aim) => Aims[(int)aim].name;
        public static string About(WarAim aim, Faction f) => f.id == Terran && aim is WarAim.Annihilation or WarAim.Liberation ? aim == WarAim.Liberation ? "An end to the Terran Empire. The Federation has its worlds back, and everything else they took goes back as well." : "An end to the Terran Empire. The Federation has its worlds back, and everything else they hold is yours." : string.Format(Aims[(int)aim].about, f.people);

        public static readonly (string name, Color32 colour)[] Colours =
        {
            ("Gold", new Color32(255, 211, 106, 255)), ("Ember", new Color32(255, 138, 61, 255)), ("Rose", new Color32(255, 122, 150, 255)), ("Ice", new Color32(159, 230, 255, 255)),
            ("Lime", new Color32(196, 240, 90, 255)), ("Silver", new Color32(206, 212, 224, 255)), ("Plum", new Color32(196, 110, 220, 255)), ("Jade", new Color32(90, 220, 180, 255))
        };

        readonly ExpeditionSave save;
        /// <summary>Something great has happened: a small line, a big one, and what it means.</summary>
        public Action<string, string, string> Tell = (_, __, ___) => { };
        /// <summary>Something small has, and whether it is good.</summary>
        public Action<string, bool> Say = (_, __) => { };
        /// <summary>What the player learns by it.</summary>
        public Action<float> Teach = _ => { };

        public Diplomacy(ExpeditionSave save)
        {
            this.save = save;
            var s = State;
            s.wars ??= new List<Conflict>(); s.treaties ??= new List<Treaty>(); s.worlds ??= new List<Dominion>(); s.envoys ??= new List<Envoy>(); s.founded ??= new List<Born>();
            Tidies();
            Faction.Knows(s);
            // Whoever went out of the story while somebody was at war with them, or served them
            s.wars.RemoveAll(w => !Lives(Faction.Get(w.with)) || w.with == Faction.Imperia && save.station?.hawthorneBeaten == true);
            s.envoys.RemoveAll(e => !Lives(Faction.Get(e.to)));
            Fly(save);
        }

        public Statecraft State => save.space.state ??= new Statecraft();
        public int Chapter => ChapterOf(save);
        /// <summary>Chapter IV begins for the realms when the two years are over. Until then everything is as it was: Carax is the Grek's, and the Order is there.</summary>
        public static int ChapterOf(ExpeditionSave save) => save.chapter == 4 && save.station?.timeSkip != true ? 3 : Mathf.Clamp(save.chapter, 3, 5);

        /// <summary>
        /// Where a realm is ruled from now, as "system/world", in the user's words: the Grek from Carax and then from Archiostal; the Federation from Earth,
        /// from Mars once Hawthorne has taken the Earth, from nowhere during the War of Restoration, and from Earth again when he is dead; Terra Imperia from
        /// Mercury, and under Orion Mascar from wherever he is; Nox Imperia from Venus, and then from Mercury; the Catharsis
        /// from Ulmira I, and from Carax once that has fallen. The rest never move.
        /// </summary>
        public string Capital(Faction f)
        {
            var s = save.station;
            bool dead = s?.hawthorneBeaten == true;
            return f.id switch
            {
                "grek" => Chapter >= 4 ? "malana/archiostal" : f.capital,
                "catharsis" => s?.ulmiraFallen == true ? "sgra/carax" : f.capital,
                "sol" => dead || Chapter >= 4 || s == null ? f.capital : s.warCalled ? "" : s.imperarch ? "sol/mars" : f.capital,
                Faction.Imperia => dead ? "" : f.capital,
                Faction.Nox => dead ? "sol/mercury" : f.capital,
                _ => f.capital
            };
        }
        /// <summary>The same in words, or empty for the resistances, which have none.</summary>
        public string Seat(Faction f)
        {
            if (f.id == Faction.Imperia && save.station?.hawthorneBeaten == true) return save.station.mascar.InSpace && Galaxy.Get(save.station.mascar.system) is StarSystem at ? $"wherever Orion Mascar is, and now that is {at.name}" : "wherever Orion Mascar is";
            string key = Capital(f);
            if (key.Length == 0) return f.id == "sol" ? "none, they are landless" : "";
            if (f.id == "erisian" && Usurped(save)) return "Eris, held by Alexia Erisconos for Terra Imperia";
            var (system, world) = At(key);
            return world == null ? "" : system.id == "sol" ? world.name : $"{world.name}, {system.name}";
        }
        /// <summary>From the time skip until the real Darius Ancin is home, the Federation does what Lord Zark wants.</summary>
        static bool Strung(ExpeditionSave save) => ChapterOf(save) == 4 && save.station?.ancinFreed != true;
        bool Lives(Faction f) => f != null && f.Lives(Chapter, save.station);

        public string Realm => Named(save);
        internal static string Named(ExpeditionSave save) => string.IsNullOrEmpty(save.space?.state?.realm) ? "The Wanderer\u2019s Dominion" : save.space.state.realm;
        /// <summary>A name that can stand in a flag.</summary>
        static string Clean(string name) => string.Join(" ", (name ?? "").Split(new[] { ' ', '\u00b7' }, StringSplitOptions.RemoveEmptyEntries));
        public void Rename(string realm) { State.realm = Clean(realm); Fly(save); }
        public void Repaint() { State.colour = (State.colour + 1) % Colours.Length; Fly(save); }
        public (string name, Color32 colour) Paint => Colours[Mathf.Abs(State.colour) % Colours.Length];

        // ------------------------------------------------------------ who is who

        public IEnumerable<Faction> Realms => Faction.All.Where(Lives);
        public Conflict War(Faction f) => f == null ? null : State.wars.Find(w => w.with == f.id);
        /// <summary>The fighting goes on.</summary>
        public bool Fights(Faction f) => War(f) is Conflict w && !w.won;
        public Treaty Treaty(Faction f) => f == null ? null : State.treaties.Find(t => t.with == f.id);
        public Terms Of(Faction f) => Treaty(f)?.terms ?? Terms.None;
        public bool Gone(Faction f) => Of(f) is Terms.Destroyed or Terms.Crushed or Terms.Subjugated;

        public string NameOf(Faction f) => NameOf(f, Treaty(f));
        static string NameOf(Faction f, Treaty t) => t == null ? f.name : t.terms == Terms.Subjugated ? $"The {f.people} Resistance" : t.name.Length > 0 ? t.name : f.name;

        /// <summary>Their own leader, whoever rules them now.</summary>
        public string Head(Faction f) => f.head ?? f.id switch
        {
            // Whoever led them died in the throne room of Carax
            "chompy" or "timpur" or "grek" or "sol" or "erisian" when Chapter >= 5 && save.station?.usurper == true => "a council of their own",
            "chompy" => "Emperor Hak Chompjak V", "timpur" => "Timpur IV, First Consul, answering to Aridaxx", "grek" => Chapter >= 4 ? "Archamus and Am-Grek, co-leaders" : "Am-Grek, High Hierarch", "catharsis" => "Lord Zark",
            "sol" => Strung(save) ? "President Darius Ancin, answering to Lord Zark" : "President Darius Ancin", "erisian" => Usurped(save) ? "Alexia Erisconos, usurper" : "Vishara Erisconos, Matriarch", Faction.Imperia => save.station?.hawthorneBeaten == true ? "Orion Mascar, Grand Imperarch" : "Thomas Hawthorne, Grand Imperarch", Faction.Nox => "Silas Brennan", Faction.Exiles => "Vishara Erisconos, Matriarch in exile", Faction.Humans => "Darius Ancin, President in exile", _ => "Archamus"
        };
        public string Leader(Faction f) => Treaty(f) is Treaty { terms: Terms.Vassal, leader: { Length: > 0 } who } ? $"{Companion(who)}, your companion" : Head(f);
        static string Companion(string id) => CompanionFile.Get(id)?.name ?? id;

        /// <summary>Why nobody can go to war with them, or null.</summary>
        public string Locked(Faction f) => f.id == Faction.Imperia ? save.station?.hawthorneBeaten == true ? "There is no world of his to take. Find Orion Mascar among the stars, and beat him." : "Hawthorne does not wait to be asked. When Terra Imperia\u2019s war comes, it will be he who declares it."
            : f.id is Faction.Nox or Faction.Exiles or Faction.Humans ? $"{f.name} fights beside you against Terra Imperia."
            : f.id == "catharsis" && Chapter == 4 ? "Lord Zark cannot be beaten yet. The Catharsis stands until the siege of Carax." : null;

        /// <summary>Who comes when they call: the Emperor's puppets, and the Emperor for his puppets.</summary>
        public IEnumerable<Faction> Beside(Faction f)
        {
            var bloc = new List<string> { "chompy", "timpur" };
            if (!Usurped(save)) bloc.Add("erisian");
            // A puppet calls whoever pulls its strings, and the other way round
            var bound = State.bonds.Where(b => b.terms == Terms.Vassal && (b.who == f.id || b.under == f.id)).Select(b => b.who == f.id ? b.under : b.who).ToList();
            if (bound.Count > 0) return bound.Concat(bloc.Contains(f.id) ? bloc : new List<string>()).Distinct().Where(id => id != f.id).Select(Faction.Get).Where(o => o != null && Lives(o) && !Ended(o) && Of(o) == Terms.None && War(o) == null);
            return bloc.Contains(f.id) ? bloc.Where(id => id != f.id).Select(Faction.Get).Where(o => Lives(o) && Of(o) == Terms.None && War(o) == null) : Enumerable.Empty<Faction>();
        }

        // ------------------------------------------------------------ whose world is whose

        static readonly Dictionary<(string, int), List<(StarSystem system, StarWorld world)>> lands = new Dictionary<(string, int), List<(StarSystem, StarWorld)>>();

        public static string Key(StarSystem s, StarWorld w) => s.id + "/" + w.id;
        public static (StarSystem system, StarWorld world) At(string key)
        {
            int cut = key.IndexOf('/');
            var s = cut < 0 ? null : Galaxy.Get(key.Substring(0, cut));
            return (s, s == null ? null : Array.Find(s.worlds, w => w.id == key.Substring(cut + 1)));
        }

        /// <summary>All that is theirs in the story, stations too. Nobody holds a gas giant.</summary>
        static List<(StarSystem system, StarWorld world)> Lands(Faction f, int chapter)
        {
            if (f.empire != null) return new List<(StarSystem, StarWorld)>();
            if (f.head != null) return At(f.capital) is var home && home.world != null ? new List<(StarSystem, StarWorld)> { home } : new List<(StarSystem, StarWorld)>();
            if (lands.TryGetValue((f.id, chapter), out var known)) return known;
            return lands[(f.id, chapter)] = Galaxy.Systems.SelectMany(s => s.worlds.Where(w => w.kind != "gas" && Faction.Of(w.Native(chapter), chapter) == f).Select(w => (s, w))).ToList();
        }

        /// <summary>Venus, and Mercury too once Hawthorne is dead.</summary>
        static List<(StarSystem system, StarWorld world)> Silas_(ExpeditionSave save) => new[] { "venus", "mercury" }.Where(id => save.station != null && save.station.noxImperia && (id == "venus" || save.station.hawthorneBeaten)).Select(id => At("sol/" + id)).ToList();

        /// <summary>What they still have of it.</summary>
        public List<(StarSystem system, StarWorld world)> Holds(Faction f)
        {
            var lost = new HashSet<string>(State.worlds.Select(w => w.at));
            // Neither goes by the flags of the browser game: what Silas Brennan holds, and Terra Imperia without Hawthorne
            if (f.id == "sol" && Capital(f).Length == 0) return new List<(StarSystem, StarWorld)>();
            if (f.id == Faction.Nox) return Silas_(save).Where(l => !lost.Contains(Key(l.system, l.world))).ToList();
            if (f.id == Faction.Imperia && save.station?.hawthorneBeaten == true) return new List<(StarSystem, StarWorld)>();
            foreach (var h in State.holdings) if (h.by != f.id) lost.Add(h.at);
            var those = Lands(f, Chapter).Where(l => !lost.Contains(Key(l.system, l.world))).ToList();
            foreach (var h in State.holdings) if (h.by == f.id && !lost.Contains(h.at) && At(h.at) is var l && l.world != null && !those.Contains(l)) those.Add(l);
            return those;
        }

        public Dominion Mine(StarSystem s, StarWorld w) => s == null || w == null ? null : State.worlds.Find(d => d.at == Key(s, w));

        /// <summary>The realm that holds a world against the player: they are at war, and it has not been taken yet.</summary>
        public Faction Enemy(StarSystem s, StarWorld w)
        {
            if (s == null || w == null || w.kind == "gas" || State.wars.Count == 0 || Mine(s, w) != null) return null;
            var f = Owner(s, w);
            if (Silas(s, w, f)) return null;
            return Fights(f) && War(f).aim != WarAim.Crush && !War(f).held.Contains(Key(s, w)) ? f : null;
        }

        /// <summary>Venus is not Terra Imperia’s any more once Silas Brennan holds it: no governor of theirs comes, and its stations trade again.</summary>
        bool Silas(StarSystem s, StarWorld w, Faction f) => s != null && s.id == "sol" && w != null && w.id == "venus" && f != null && f.id == Faction.Imperia && save.station != null && save.station.noxImperia;

        /// <summary>Whose ships look for the player in a system.</summary>
        public List<Faction> Hunting(StarSystem s)
        {
            var those = new List<Faction>();
            foreach (var w in State.wars)
            {
                var f = Faction.Get(w.with);
                if (w.won || f == null) continue;
                if (w.aim == WarAim.Crush ? Lands(f, Chapter).Exists(l => l.system == s) : Faction.Of(s.Native(Chapter), Chapter) == f || Holds(f).Exists(l => l.system == s)) those.Add(f);
            }
            return those;
        }

        /// <summary>The realm behind the desks of a station, if the player is at war with it.</summary>
        public Faction Refuses(StarSystem s, StarWorld w) => w != null && (Mine(s, w) != null || Silas(s, w, Faction.Of(w.Native(Chapter), Chapter))) ? null
            : (w != null ? Owner(s, w) : Faction.Of(s.Native(Chapter), Chapter)) is Faction f && Fights(f) && War(f).aim != WarAim.Crush && !(w != null && War(f).held.Contains(Key(s, w))) ? f : null;

        /// <summary>Nobody's world, and nobody's flag on it.</summary>
        public bool Free(StarSystem s, StarWorld w) => s != null && w != null && w.kind != "gas" && w.kind != "station" && Mine(s, w) == null && !State.founded.Exists(b => b.at == Key(s, w)) && !State.holdings.Exists(h => h.at == Key(s, w))
            && w.Native(Chapter) is string flag && (flag.StartsWith("Unclaimed", StringComparison.Ordinal) || flag.StartsWith("Former Catharsis space", StringComparison.Ordinal));

        // ------------------------------------------------------------ wars

        public void Declare(Faction f, WarAim aim)
        {
            if (War(f) != null || aim != WarAim.Crush && Locked(f) != null) return;
            State.wars.Add(new Conflict { with = f.id, aim = aim });
            Say($"War declared on {NameOf(f)}  \u00b7  {Called(aim)}", false);
            if (aim != WarAim.Crush)
            {
                var called = Beside(f).ToList();
                foreach (var o in called) State.wars.Add(new Conflict { with = o.id, aim = aim, beside = f.id });
                var ours = Banners.Where(o => o != f).ToList();
                if (ours.Count > 0) Tell($"{Realm} calls its puppets", $"{string.Join(" AND ", ours.Select(NameOf)).ToUpperInvariant()} {(ours.Count == 1 ? "GOES" : "GO")} TO WAR WITH YOU", called.Count == 0 ? $"Against {NameOf(f)}" : $"Against {NameOf(f)}, with {string.Join(" and ", called.Select(NameOf))} beside it");
                else if (called.Count > 0) Tell($"{NameOf(f)} calls its allies", $"{string.Join(" and ", called.Select(NameOf)).ToUpperInvariant()} {(called.Count == 1 ? "JOINS" : "JOIN")} THE WAR", "Each of them has a war score of its own");
            }
            Fly(save);
        }

        /// <summary>Darius Ancin and Silas Brennan have given their word: the Federation and Nox Imperia are the player's puppets, whatever was before.</summary>
        /// <returns>What they are called.</returns>
        public List<string> Pledge()
        {
            var those = new List<string>();
            foreach (string id in new[] { "sol", Faction.Nox })
            {
                var f = Faction.Get(id);
                if (!Lives(f)) continue;
                State.wars.RemoveAll(w => w.with == id);
                // What was taken from them is theirs again
                if (Gone(f)) State.worlds.RemoveAll(w => w.from == id);
                Bind(f, Terms.Vassal);
                those.Add(f.name);
            }
            Fly(save);
            return those;
        }

        /// <summary>The realms that go to war whenever the player does: their puppets, as long as nobody is at war with them.</summary>
        public IEnumerable<Faction> Banners => Realms.Where(f => Of(f) == Terms.Vassal && War(f) == null);
        /// <summary>Seconds between two reports from them, and what each is worth.</summary>
        const float Reports = 75f;
        const int Worth = 3;
        float reported;
        int turn_;
        /// <summary>The puppets fight on their own as well, against whoever the player has declared war on. True when something has come of it.</summary>
        public bool March(float dt)
        {
            if (!State.wars.Exists(w => !w.won && !w.theirs)) { reported = 0f; return false; }
            if ((reported += dt) < Reports) return false;
            reported = 0f;
            var those = Banners.ToList();
            var foes = State.wars.Where(w => !w.won && !w.theirs && Faction.Get(w.with) != null).ToList();
            if (those.Count == 0 || foes.Count == 0) return false;
            var by = those[turn_ % those.Count];
            var on = Faction.Get(foes[turn_++ % foes.Count].with);
            Score(on, Worth, $"the {by.fleet} has struck {NameOf(on)}");
            return true;
        }

        /// <summary>Terra Imperia's war: on the player, on Eris and on the Federation.</summary>
        public void Invaded()
        {
            State.declared = true;
            var f = Faction.Get(Faction.Imperia);
            if (!Lives(f) || Of(f) != Terms.None || War(f) != null) return;
            State.wars.Add(new Conflict { with = f.id, aim = WarAim.Vassalisation, theirs = true });
            Tell("Terra Imperia", "DECLARES A WAR OF VASSALISATION", "On you, the Erisian Empire and the Human Federation of Sol. Land on Mercury or Venus and beat the governor to take it. Your wars are under Diplomacy, in the menu");
            Fly(save);
        }

        /// <summary>What was taken goes back.</summary>
        public bool Peace(Faction f)
        {
            if (!(War(f) is Conflict w) || w.theirs || w.won) return false;
            State.wars.Remove(w);
            Say($"Peace with {NameOf(f)}. The worlds you took are theirs again", true);
            StandDown(f);
            Fly(save);
            return true;
        }

        void StandDown(Faction f)
        {
            var gone = State.wars.Where(w => w.beside == f.id && !w.won).ToList();
            foreach (var w in gone) State.wars.Remove(w);
            if (gone.Count > 0) Say($"{string.Join(" and ", gone.Select(w => NameOf(Faction.Get(w.with))))} {(gone.Count == 1 ? "lays" : "lay")} down their arms with them", true);
        }

        public void Score(Faction f, int by, string why)
        {
            if (!Fights(f)) return;
            var w = War(f);
            float most = w.theirs ? Stands : 100f;
            w.score = Mathf.Min(most, w.score + by);
            Say($"+{by} war score  \u00b7  {why}  \u00b7  {w.score:0}/100", true);
            if (w.score >= 100f) Win(f, w);
        }

        /// <summary>The governor of a world is beaten. Terra Imperia's worlds are the player's at once; the others are held until there is peace.</summary>
        /// <summary>A world becomes theirs by the story, and not by a war.</summary>
        public void Takes(string at)
        {
            var (s, world) = At(at);
            if (world == null || Mine(s, world) != null) return;
            var f = Faction.Of(world.Native(Chapter), Chapter);
            foreach (var w in State.wars) w.held.Remove(at);
            State.worlds.Add(new Dominion { at = at, from = f?.id ?? "" });
            State.holdings.RemoveAll(h => h.at == at);
            Fly(save);
        }

        public void Occupy(StarSystem s, StarWorld world)
        {
            var f = Enemy(s, world);
            if (f == null) return;
            var w = War(f);
            string at = Key(s, world);
            w.held.Add(at);
            if (w.theirs) { State.worlds.Add(new Dominion { at = at, from = f.id }); Tell(NameOf(f), $"{world.name.ToUpperInvariant()} IS YOURS", "Appoint a governor under Diplomacy, Colonies"); }
            else Tell(NameOf(f), $"{world.name.ToUpperInvariant()} OCCUPIED", "It goes back if you make peace");
            Fly(save);
            Score(f, at == Capital(f) ? PerCapital : PerWorld, at == Capital(f) ? "their capital taken" : $"{world.name} taken");
        }

        void Win(Faction f, Conflict w)
        {
            w.won = true;
            string name = NameOf(f).ToUpperInvariant();
            switch (w.aim)
            {
                case WarAim.Liberation:
                case WarAim.Annihilation when f.id == Terran:
                case WarAim.Subjugation when f.id == Terran:
                    State.wars.Remove(w);
                    if (w.aim != WarAim.Liberation) foreach (var h in State.holdings.Where(h => h.by == f.id && h.from != "sol").ToList()) Keeps(h, f);
                    News($"You beat {NameOf(f)}");
                    if (f.id == Terran) { Falls(f.empire, null); break; }
                    int back = State.holdings.RemoveAll(h => h.by == f.id && h.from.Length > 0);
                    Tell($"{Counted_(back)} that they had taken", $"{name} GIVES THEM BACK", "");
                    Home(f, null);
                    break;
                case WarAim.Annihilation:
                case WarAim.Subjugation:
                    foreach (var l in Holds(f)) State.worlds.Add(new Dominion { at = Key(l.system, l.world), from = f.id });
                    State.holdings.RemoveAll(h => h.by == f.id);
                    State.feuds.RemoveAll(o => o.by == f.id || o.on == f.id);
                    State.bonds.RemoveAll(b => b.who == f.id || b.under == f.id && b.terms == Terms.Vassal);
                    bool sub = w.aim == WarAim.Subjugation;
                    Bind(f, sub ? Terms.Subjugated : Terms.Destroyed);
                    State.wars.Remove(w);
                    Tell(sub ? $"The {f.people} Resistance rises in their old space" : $"{Realm} takes every world they held", $"{name} {(sub ? "SUBJUGATED" : "ANNIHILATED")}", "");
                    Home(f, null);
                    break;
                case WarAim.Crush:
                    Bind(f, Terms.Crushed);
                    State.wars.Remove(w);
                    Tell("Their old worlds are quiet now", $"{name} IS CRUSHED", "");
                    break;
                case WarAim.Tribute:
                    Bind(f, Terms.Tributary);
                    State.wars.Remove(w);
                    Tell($"{Tribute(f):N0} credits every {Tributes / 60} minutes", $"{name} PAYS TRIBUTE", "");
                    Home(f, null);
                    break;
                default:
                    Tell("Open Diplomacy to choose their leader and their name", $"{name} SURRENDERS", "");
                    break;
            }
            Teach(400f);
            StandDown(f);
            Names();
            Fly(save);
        }

        Treaty Bind(Faction f, Terms terms)
        {
            State.treaties.RemoveAll(t => t.with == f.id);
            var made = new Treaty { with = f.id, terms = terms };
            State.treaties.Add(made);
            return made;
        }

        /// <summary>They have surrendered: who rules them, and what they are called.</summary>
        /// <param name="leader">A companion, or null for their own.</param>
        public void Settle(Faction f, string leader, string name)
        {
            if (!(War(f) is Conflict { won: true } w)) return;
            Home(f, null);
            State.wars.Remove(w);
            var t = Bind(f, Terms.Vassal);
            t.name = Clean(name) == f.name ? "" : Clean(name);
            t.leader = leader ?? "";
            if (t.leader.Length > 0) { State.envoys.RemoveAll(e => e.who == t.leader); State.envoys.Add(new Envoy { who = t.leader, to = f.id, rules = true }); }
            Tell(t.leader.Length > 0 ? $"{Companion(t.leader)} rules for you" : $"{Head(f)} keeps the throne, under you", $"{NameOf(f).ToUpperInvariant()}, A PUPPET STATE", "");
            Fly(save);
        }

        /// <summary>A realm that was not there before, on a world that belonged to nobody. It answers to the player.</summary>
        public void Raise(Born born)
        {
            born.name = Clean(born.name);
            State.founded.Add(born);
            Faction.Knows(State);
            Bind(Faction.Get(born.id), Terms.Vassal);
            Fly(save);
        }

        public void Retitle(Faction f, string name) { if (Treaty(f) is Treaty { terms: Terms.Vassal } t && Clean(name).Length > 0) { t.name = Clean(name) == f.name ? "" : Clean(name); Fly(save); } }

        /// <summary>A puppet, or somebody who pays, is free again.</summary>
        public void Release(Faction f)
        {
            if (!(Of(f) is Terms.Vassal or Terms.Tributary)) return;
            bool ruled = Of(f) == Terms.Vassal;
            State.treaties.RemoveAll(t => t.with == f.id);
            Say(ruled ? $"{f.name} is free again" : $"{f.name} pays no more tribute", true);
            if (ruled) Home(f, "They hand back the throne and come home");
            Fly(save);
        }

        /// <summary>Who of them was there when the lights went out.</summary>
        public static string Head_of(Faction f) => f.id switch { "chompy" => "Hak Chompjak V", "timpur" => "Timpur IV", "grek" => "Am-Grek", "order" => "Archamus", "sol" => "Darius Ancin", "erisian" => "Vishara Erisconos", _ => "Lord Zark" };

        /// <summary>Whoever took the throne of Carax over the bodies of all the leaders holds everything that was theirs. Nobody rises again.</summary>
        public void Conquers()
        {
            foreach (string id in new[] { "chompy", "timpur", "grek", "erisian", "sol", "order", "catharsis" })
            {
                var f = Faction.Get(id);
                if (f == null) continue;
                foreach (var l in Holds(f)) State.worlds.Add(new Dominion { at = Key(l.system, l.world), from = f.id });
                State.wars.RemoveAll(w => w.with == f.id);
                if (Of(f) != Terms.Destroyed) Bind(f, Terms.Destroyed);
                State.envoys.RemoveAll(e => e.to == f.id);
            }
            State.declared = true;
            Fly(save);
        }

        /// <summary>A realm that was destroyed rises again, and takes back what was taken from it.</summary>
        public bool Restore(Faction f)
        {
            if (save.station?.usurper == true) return false;
            if (!(Of(f) is Terms.Destroyed or Terms.Crushed) || save.space.credits < Restoring) return false;
            save.space.credits -= Restoring;
            Returns(f);
            Bind(f, Terms.Restored).name = $"The {f.people} Restoration";
            Tell("They take back the worlds you took from them", $"THE {f.people.ToUpperInvariant()} RESTORATION", "");
            Fly(save);
            return true;
        }

        public int Tribute(Faction f) => Mathf.Clamp(40 + 3 * Holds(f).Count, 60, 600) * 25;

        /// <summary>Whoever pays, pays by the clock.</summary>
        /// <returns>True when somebody has paid.</returns>
        public bool Pay(float dt)
        {
            bool any = false;
            foreach (var t in State.treaties)
            {
                if (t.terms != Terms.Tributary || (t.since += dt) < Tributes) continue;
                t.since = 0f;
                var f = Faction.Get(t.with);
                int much = Tribute(f);
                t.paid += much;
                save.space.credits += much;
                Say($"Tribute from {NameOf(f)}  \u00b7  +{much:N0} credits", true);
                any = true;
            }
            return any;
        }

        // ------------------------------------------------------------ worlds of one's own

        public bool Found(StarSystem s, StarWorld w)
        {
            if (!Free(s, w) || save.space.credits < Founding) return false;
            save.space.credits -= Founding;
            State.worlds.Add(new Dominion { at = Key(s, w) });
            Names();
            Tell(Realm, $"{w.name.ToUpperInvariant()} COLONISED", "Your flag flies here now. Appoint a governor under Diplomacy, Colonies");
            Teach(150f);
            Fly(save);
            return true;
        }

        public void Appoint(Dominion d, string governor) { d.governor = governor ?? ""; Fly(save); }

        public string Governor(Dominion d) => Governor(save, d);
        static string Governor(ExpeditionSave save, Dominion d)
        {
            int cut = d.governor.IndexOf(':');
            if (cut < 0) return null;
            string who = d.governor.Substring(cut + 1);
            return d.governor.StartsWith("comp:", StringComparison.Ordinal) ? Companion(who)
                : d.governor.StartsWith("res:", StringComparison.Ordinal) ? save.residents?.Find(r => r.id == who) is Resident r ? Speech.Name(r.look.callsign) : "a resident who has left" : Clean(who);
        }

        // ------------------------------------------------------------ companions

        public Envoy Serving(string companion) => State.envoys.Find(e => e.who == companion);

        public void Lend(string companion, Faction f)
        {
            if (Serving(companion) != null || Gone(f)) return;
            State.envoys.Add(new Envoy { who = companion, to = f.id });
            Say($"{Companion(companion)} leaves to serve {NameOf(f)}", true);
        }

        /// <summary>Not out of a war, and not off a throne.</summary>
        public bool Recall(string companion)
        {
            if (!(Serving(companion) is Envoy { rules: false } e) || War(Faction.Get(e.to)) != null) return false;
            State.envoys.Remove(e);
            Say($"{Companion(companion)} is back with you", true);
            return true;
        }

        /// <summary>Their ship was shot down. They are never hurt.</summary>
        public void Rescued(string companion)
        {
            if (State.envoys.RemoveAll(e => e.who == companion) > 0) Tell("Back with you, safe and sound", $"{Companion(companion).ToUpperInvariant()} REJOINED YOUR CREW", "");
        }

        void Home(Faction f, string why)
        {
            var back = State.envoys.Where(e => e.to == f.id).Select(e => Companion(e.who).ToUpperInvariant()).ToList();
            if (back.Count == 0) return;
            State.envoys.RemoveAll(e => e.to == f.id);
            Tell(why ?? "Back with you, safe and sound", $"{string.Join(" AND ", back)} REJOINED YOUR CREW", "");
        }

        // ------------------------------------------------------------ flags

        /// <summary>The story has moved on: whoever is gone is at war with nobody, and the flags are laid out again.</summary>
        public void Flies()
        {
            // Hawthorne's war ends with him, whoever takes his place
            State.wars.RemoveAll(w => !Lives(Faction.Get(w.with)) || w.with == Faction.Imperia && save.station?.hawthorneBeaten == true);
            Fly(save);
        }

        /// <summary>Alexia Erisconos sits on her sister's throne.</summary>
        static bool Usurped(ExpeditionSave save) => save.station?.erisFallen == true && !save.station.erisFree && ChapterOf(save) == 3;

        /// <summary>
        /// Lays all of it over the flags of the story: on the maps, on the phone and wherever a realm is named. Who lives somewhere and how a
        /// place is built goes by the flag of the story as before.
        /// </summary>
        public static void Fly(ExpeditionSave save)
        {
            var flags = new Dictionary<object, string>();
            var colours = new Dictionary<string, Color32>();
            Galaxy.Fly(flags, colours);
            Galaxy.Now = save == null || save.chapter < 3 ? 3 : ChapterOf(save);
            Galaxy.UlmiraFallen = save?.station?.ulmiraFallen == true && Galaxy.Now == 4;
            Faction.Knows(save?.space?.state);
            Galaxies.Rim = Galaxies.Dranvamus = false;
            CompanionFile.Exiled = save?.space?.state?.bonds?.Exists(b => b.who == "sol" && b.under == Terran) == true;
            if (save == null || save.chapter < 3) return;
            int chapter = ChapterOf(save);
            bool fallen = Usurped(save);
            if (fallen) foreach (var l in Lands(Faction.Get("erisian"), chapter)) flags[l.world] = "The Erisian Empire \u00b7 puppet of Terra Imperia";
            var story = save.station;
            if (story != null && story.noxImperia && Galaxy.Get("sol") is StarSystem sol)
            {
                // Venus is Silas Brennan's, and once Hawthorne is dead Mercury as well: he rules from there
                foreach (var (_, w) in Silas_(save)) flags[w] = w.id == "mercury" || !story.hawthorneBeaten ? "Nox Imperia \u00b7 their capital, held by Silas Brennan" : "Nox Imperia \u00b7 held by Silas Brennan";
                colours["Nox Imperia"] = Faction.Get(Faction.Nox).colour;
            }
            if (Galaxy.UlmiraFallen && Galaxy.Get("sgra")?.worlds.FirstOrDefault(w => w.id == "carax") is StarWorld carax) flags[carax] = "The Catharsis \u00b7 their capital since Ulmira I fell";
            var home_ = Lands(Faction.Get("sol"), chapter);
            if (story != null && chapter == 3 && story.imperarch && !story.hawthorneBeaten)
            {
                // The Earth has fallen, and they are on Mars; and then they have nothing left
                foreach (var l in home_) if (story.warCalled || l.world.id is "earth" or "moon") flags[l.world] = "Terra Imperia \u00b7 occupied";
                if (!story.warCalled && home_.Find(l => l.world.id == "mars").world is StarWorld mars) flags[mars] = "Human Federation of Sol \u00b7 capital in exile, President Darius Ancin";
                if (story.warCalled && Galaxy.Get("sol") is StarSystem taken) flags[taken] = "Terra Imperia \u00b7 all of Sol, but for Eris";
            }
            else if (Strung(save)) foreach (var l in home_) flags[l.world] = l.world.id == "earth" ? "Human Federation of Sol \u00b7 puppet of the Catharsis \u00b7 the capital" : "Human Federation of Sol \u00b7 puppet of the Catharsis";
            var s = save.space?.state;
            if (s == null || s.wars == null || s.treaties == null || s.worlds == null) return;
            string realm = Named(save);
            colours[realm] = Colours[Mathf.Abs(s.colour) % Colours.Length].colour;
            foreach (var t in s.treaties)
            {
                var f = Faction.Get(t.with);
                if (f == null) continue;
                string name = NameOf(f, t);
                string flag = t.terms switch { Terms.Vassal => $"{name} \u00b7 puppet of {realm}", Terms.Tributary => $"{name} \u00b7 tributary of {realm}", Terms.Restored => name, _ => null };
                colours[name] = f.colour;
                foreach (var l in f.id == Faction.Nox ? Silas_(save) : Lands(f, chapter)) if (flag != null) flags[l.world] = flag;
                foreach (var y in Galaxy.Systems) if (Faction.Of(y.Native(chapter), chapter) == f) flags[y] = flag ?? realm;
            }
            Flies(save, chapter, flags, colours);
            foreach (var w in s.wars)
                foreach (string at in w.held) if (At(at).world is StarWorld world && Faction.Get(w.with) is Faction f) flags[world] = $"{NameOf(f, null)} \u00b7 occupied by {realm}";
            foreach (var d in s.worlds)
            {
                var (y, world) = At(d.at);
                if (world == null) continue;
                bool restless = d.from.Length > 0 && s.treaties.Exists(t => t.with == d.from && t.terms == Terms.Subjugated);
                flags[world] = $"{realm} \u00b7 {(Governor(save, d) is string who ? "governor " + who : "colony, no governor yet")}{(restless ? " \u00b7 resistance active" : "")}";
                if (y.home == world.id) flags[y] = realm;
            }
        }
    }
}
