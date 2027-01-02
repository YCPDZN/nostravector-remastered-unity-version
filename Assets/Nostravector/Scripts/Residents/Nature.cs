using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// What somebody is before they are anything else: a rebel, a drunk, a police officer, somebody from the hood. A nature has lines of its
    /// own (Resources/NatureLines.json), changes how every other line sounds, and makes them do things to each other (ResidentCrowd.cs).
    /// The player writes it into the description. Whoever has none gets one by their id, or none, but never one of those that only the
    /// player can give.
    /// </summary>
    public static class Nature
    {
        public class Kind
        {
            /// <summary>What the lines go by, what the player taps, and what stands in the menu.</summary>
            public string id, idea, called;
            /// <summary>Nobody is like that unless the player says so.</summary>
            public bool given;
            /// <summary>Only women are like that.</summary>
            public bool she;
            public Regex words;
            /// <summary>How much of what they say comes from it, 0 to 1.</summary>
            public float much;
        }

        /// <summary>"Not rude" and "hates the police" make nobody rude, or an officer.</summary>
        const string Unless = @"(?<!\b(?:not|never|no longer|isn['\u2019]?t|hate[sd]?|hating|despise[sd]?|used to be|stopped being|former|ex|hunts?|robs?|fights?|against)[\s-]+(?:an? |the |all |very |so |really |being )?)";
        static Kind One(string id, string idea, string called, float much, string words, bool given = false, bool she = false) =>
            new Kind { id = id, idea = idea, called = called, much = much, given = given, she = she, words = new Regex($@"{Unless}\b(?:{words})", RegexOptions.IgnoreCase) };

        public static readonly Kind[] All =
        {
            One("roadman", "UK roadman", "a UK roadman", 0.85f, @"road ?m[ae]n\b", true),
            One("hood", "from the hood", "from the hood", 0.85f, @"the (hood|ghetto)\b|gangst(er|a)s?\b", true),
            One("addict", "addict", "an addict", 0.8f, @"(drug |alcohol )?addicts?\b|addicted to (drugs|alcohol|drink|the bottle|pills)\b|alcoholic\b|junkie\b|struggles with (drugs|alcohol|addiction|drink)", true),
            One("drunk", "drunk", "a drunk", 0.8f, @"drunk(ard|en)?\b|always drinking\b|boozer\b", true),
            One("fallen", "fallen religious", "fallen from the faith", 1f, @"fallen (religious|believer|priest|from (the |their |his |her )?faith)\b|lost (the|their|his|her) faith\b", true),
            One("chosen", "Prime Secretary\u2019s Chosen", "the Prime Secretary\u2019s Chosen", 0.95f, @"prime secretary", true),
            // The one in the garden shed is something else
            One("hoe", "hoe", "a hoe", 0.85f, @"(?<!\b(garden|with (a|her|his|my)|wields? (a|her)|carries (a|her)) )hoes?\b(?! (and|or) (rake|spade|shovel))|man.?eater\b|boy.?crazy\b|(falls|falling) (in love with|for) (every|any|all) (man|men|guys?)\b", true, true),
            One("turnt", "turnt up", "turnt up", 0.85f, @"turnt\b([ -]?up\b)?|party (animals?|monster|machine|person|girl)\b|(loves?|likes?|lives?|wants?|always) (to party|partying|for (the |a )?part(y|ies))\b|parties (hard|all (the time|night|day)|every (night|day))\b|ravers?\b", true, true),
            One("aggressive", "aggressive", "aggressive", 0.75f, @"aggressive\b|violent\b|hot.?head(ed)?\b|short.?tempered\b|(starts?|picks?|loves? (to start|starting|picking)) fights\b|troublemaker\b"),
            One("rude", "rude", "rude", 0.85f, @"rude\b|obnoxious\b|insulting\b|disrespectful\b|impolite\b"),
            One("homeless", "homeless", "homeless", 0.8f, @"homeless\b|lives? on the streets?\b|sleeps? rough\b|rough sleeper\b|(has )?no home\b"),
            One("religious", "religious", "religious", 0.75f, @"religious\b|devout\b|pious\b|god.?fearing\b|(a |true |deep )believer\b|prays (a lot|daily|every)\b"),
            One("rich", "rich", "rich", 0.75f, @"rich\b|wealthy\b|posh\b|(m|b)illionaire\b|aristocrat(ic)?\b|snob(bish|by)?\b|upper.?class\b"),
            One("laidback", "laid back", "laid back", 0.75f, @"laid.?back\b|easy.?going\b|mellow\b|chilled( out)?\b"),
            One("politician", "politician", "a politician", 0.75f, @"politicians?\b|senator\b|diplomat(ic)?\b|statesman\b|stateswoman\b|mayor\b"),
            One("rebel", "rebel", "a rebel", 0.75f, @"rebel(s|lious)?\b|anarchist\b|hates? (all )?(authority|the government|governments|the police|cops|the law|being told what to do)\b|revolutionary\b|anti.?(establishment|authority)\b"),
            One("police", "police officer", "a police officer", 0.75f, @"police(man|woman| officer)?\b|cops?\b|constable\b|sheriff\b|law enforcement\b"),
            One("foul", "foul mouthed", "foul mouthed", 0.8f, @"foul.?mouth(ed)?\b|potty.?mouth(ed)?\b|swears? (a lot|all the time|constantly|like|too much)\b|(loves?|likes?) (to swear|swearing|to curse|cursing)\b|profan\w*"),
            One("xenophobe", "xenophobic", "xenophobic", 0.75f, @"xenophob\w*|hates? (all )?(humans|other (races|species|peoples)|outsiders|foreigners)\b"),
            One("xenophile", "xenophile", "a xenophile", 0.75f, @"xenophil\w*|(loves?|adores?|likes?) (all )?(aliens|xenos|other (races|species|peoples))\b"),
            One("kind", "supportive", "kind", 0.6f, @"(?<!of a )kind\b(?! of)|supportive\b|(?<!\w )friendly\b(?! (with|to|towards?)\b)|(?<=(very|really|so|and) )friendly\b(?! (with|to|towards?)\b)"),
            One("loyal", "loyal", "loyal", 0.7f, @"loyal\b(?! to (?!you\b|me\b|the player\b))|obedient\b|never talks? back\b"),
            One("sober", "", "sober", 0.6f, @"sober\b|recovering (addict|alcoholic)\b")
        };
        public static Kind Get(string id) => Array.Find(All, k => k.id == id);

        static readonly string[] Nobody = Array.Empty<string>();
        static readonly Dictionary<string, string[]> read = new Dictionary<string, string[]>();
        /// <summary>What is in a description.</summary>
        public static string[] Read(string words)
        {
            if (string.IsNullOrWhiteSpace(words)) return Nobody;
            if (read.TryGetValue(words, out var known)) return known;
            if (read.Count > 2000) read.Clear();
            var found = All.Where(k => k.words.IsMatch(words)).Select(k => k.id).ToList();
            if (Loyalists.Xeno(words) && !found.Contains("xenophobe")) found.Add("xenophobe");
            // Whoever has fallen from it is not religious, and whoever is clean is no addict
            if (found.Contains("fallen")) found.Remove("religious");
            if (found.Contains("sober")) { found.Remove("addict"); found.Remove("drunk"); }
            if (Young(words)) found.RemoveAll(k => Get(k).she);
            return read[words] = found.ToArray();
        }
        /// <summary>What is in the description of somebody, without what they cannot be.</summary>
        public static string[] Read(string words, WandererLook look)
        {
            var all = Read(words);
            return Array.Exists(all, k => Get(k).she) && !Woman(look) ? all.Where(k => !Get(k).she).ToArray() : all;
        }
        /// <summary>A body from the Species Creator is neither.</summary>
        public static bool Woman(WandererLook look) => look != null && look.gender == Gender.Female && !look.Made;
        public static bool Man(WandererLook look) => look != null && look.gender == Gender.Male && !look.Made;
        static readonly Regex Minor = new Regex(@"\b((?<!\b(has|have|having|with|(mother|father|parent) of) (a|an|one|his|her|their) )(child|kid|toddler|baby|infant)|minor|teens?|teen.?age[dr]?|pre.?teen|school.?(girl|boy|kid|child)|under.?aged?|(little|young|small) (girl|boy)"
            + @"|([0-9]|1[0-7]|(one|two|three|four|five|six|seven|eight|nine|ten|eleven|twelve|(thir|four|fif|six|seven)teen))[ -]?(years?[ -]old|y\/?o)|(thir|four|fif|six|seven)teen|(is|am|aged?|only|just|turned|[a-z]+['\u2019][ms]) ([0-9]|1[0-7])(?=\s*([.,;!?]|$|and\b)))(?!\w)", RegexOptions.IgnoreCase);
        /// <summary>Somebody who is described as a child. Nobody flirts with them, and they flirt with nobody.</summary>
        public static bool Young(string words) => !string.IsNullOrEmpty(words) && Minor.IsMatch(words);
        /// <summary>The one who is played is a man. The directors say so.</summary>
        public static bool Him;

        // ------------------------------------------------------------ those whom nobody has described

        /// <summary>What comes by itself, and how often among a hundred.</summary>
        static readonly (string id, float often)[] Lots =
        {
            ("aggressive", 6f), ("rude", 7f), ("religious", 9f), ("rich", 7f), ("laidback", 9f), ("politician", 5f), ("rebel", 7f), ("police", 6f), ("foul", 7f), ("xenophobe", 4f), ("xenophile", 7f), ("kind", 10f), ("loyal", 6f)
        };
        static string Lot(string id, Alignment side, bool stranger)
        {
            float r = Residents.Hash(id + "|nature") * 100f;
            // Only people without a house by the lantern can be without one
            if (stranger && (r -= 5f) < 0f) return "homeless";
            foreach (var (kind, often) in Lots)
                if ((r -= often) < 0f)
                    return stranger && kind == "loyal" || side == Alignment.Hero && kind is "aggressive" or "xenophobe" || side == Alignment.Villain && kind is "kind" or "loyal" ? null : kind;
            return null;
        }

        /// <summary>People with a part to play keep to it.</summary>
        static readonly Regex Official = new Regex(@"governor|guard|soldier|captain|imperia|raider|deserter|pirate|hired gun|brood|dealer|courier|master|trader in|fence|warden|priest|guest|veteran|sharpshooter", RegexOptions.IgnoreCase);

        /// <summary>The nature of somebody without a description. Null for none.</summary>
        public static string Born(Resident r)
        {
            if (r == null || string.IsNullOrEmpty(r.id) || r.id == "player" || !string.IsNullOrWhiteSpace(r.personality) || r.look != null && r.look.Made) return null;
            if (!(r is Stranger s)) return Lot(r.id, r.alignment, false);
            if (s.local != null || s.imperia || s.risen != null || s.rank > 0 || !string.IsNullOrEmpty(s.held) || string.IsNullOrEmpty(s.trade) || Official.IsMatch(s.trade)) return null;
            return Lot(s.id, s.alignment, true);
        }
        /// <summary>For the menu, before there is anybody.</summary>
        public static string Born(string id, Alignment side) => Lot(id, side, false);

        public static bool Has(Resident r, string nature) => string.IsNullOrWhiteSpace(r.personality) ? Born(r) == nature : Array.IndexOf(Read(r.personality, r.look), nature) >= 0;

        /// <summary>The description, or what would be in it. Only the police count: somebody who was born that way holds an office, but no grudge.</summary>
        public static string Bio(Resident r) => !string.IsNullOrWhiteSpace(r.personality) ? r.personality : Born(r) == "police" ? "police officer" : "";

        /// <summary>The police of a people serve whoever governs it. Peoples without a government have none.</summary>
        public static Cause Government(Species species) => species switch
        {
            Species.Human => Cause.Sol, Species.Grek => Cause.Grek, Species.Chompy => Cause.Chompy, Species.Taredesiban => Cause.Timpur, Species.Erisian => Cause.Erisian, _ => Cause.None
        };

        /// <summary>To whom they pray: it is not the same name everywhere, nor always the same one behind it.</summary>
        public static string God(Resident r) => r.look.species switch
        {
            Species.Human => "God", Species.Conqrix => "Obsidnia", Species.Chompy => "Jllamjak",
            Species.Oilkoumene => r.alignment == Alignment.Villain ? "Zark" : "Archamus",
            Species.Hamadalian => r.alignment == Alignment.Villain ? "Zark" : "Archamus",
            _ => "Archamus"
        };

        // ------------------------------------------------------------ becoming somebody else

        /// <summary>A life on the street ends in gratitude. Which kind depends on who it is.</summary>
        public static string Grateful(Resident r) => r.alignment == Alignment.Villain || Residents.Hash(r.id + "|grateful") < 0.5f ? "loyal" : "kind";

        /// <summary>Takes one nature out of a description and puts another in its place. The rest of what the player wrote stays.</summary>
        public static string Swapped(string words, string from, string to)
        {
            if (string.IsNullOrWhiteSpace(words)) return char.ToUpperInvariant(to[0]) + to.Substring(1) + ".";
            bool done = false;
            string text = Get(from).words.Replace(words, m =>
            {
                if (done) return "";
                done = true;
                // "A homeless miner" becomes "a kind miner", and "an addict" becomes "sober"
                return char.IsUpper(m.Value[0]) ? char.ToUpperInvariant(to[0]) + to.Substring(1) : to;
            });
            text = Regex.Replace(text, $@"\b(an?) {to}\b(?=\s*([.,;!?]|$))", to, RegexOptions.IgnoreCase);
            if (to != "sober") text = Regex.Replace(text, $@"\ban ({to})\b", "a $1");
            text = Regex.Replace(text, @"(,\s*){2,}", ", ").Trim();
            return done ? char.IsUpper(words.TrimStart()[0]) && text.Length > 0 ? char.ToUpperInvariant(text[0]) + text.Substring(1) : text : text.TrimEnd('.', ' ') + ", " + to;
        }

        /// <summary>Credits for somebody on the street, and whether the player has them.</summary>
        public const int Alms = 50;
        public static bool Money(ExpeditionSave save) => save.space != null && save.space.credits >= Alms;

        /// <summary>The only Prime Secretary anybody can ask for an autograph, and what he makes of it. He has no recordings of these.</summary>
        public const string Idol = "pbc-josiah";
        public static readonly string[] Signed =
        {
            "An autograph. In triplicate, I assume.", "I have signed the end of governments. I suppose I can sign this. Hold still.", "You have the wrong Prime Secretary, I fear. But the signature is perfectly valid. There you are.",
            "How odd. Thirty years in office, and nobody ever asked. Very well. To whom do I make it out?", "There is a form for that. \u2026Oh, give me the pen.", "A war, you say? Then you had better have it in writing."
        };

        /// <summary>It goes into everything in the save that knows them.</summary>
        public static void Became(ExpeditionSave save, Resident r, string from, string to)
        {
            r.personality = Swapped(r.personality, from, to);
            Kept(save, r);
        }

        /// <summary>Whoever else in the save knows them hears who they are now.</summary>
        public static void Kept(ExpeditionSave save, Resident r)
        {
            if (save.works?.townsfolk?.Find(t => t.id == r.id) is Townsperson t) (t.personality, t.alignment) = (r.personality, r.alignment);
            if (save.phone?.friends?.Find(f => f.id == r.id) is Friend f) (f.personality, f.alignment) = (r.personality, r.alignment);
        }

        // ------------------------------------------------------------ what they say

        [Serializable] class Set { public string key; public string[] lines; }
        [Serializable] class Pair { public string kind, first, second; }
        [Serializable] class Pack { public Set[] sets; public Pair[] pairs; }
        static Dictionary<string, string[]> sets;
        static ILookup<string, Pair> pairs;
        static void Open()
        {
            if (sets != null) return;
            var file = Resources.Load<TextAsset>("NatureLines");
            var pack = file != null ? JsonUtility.FromJson<Pack>(file.text) : new Pack { sets = Array.Empty<Set>(), pairs = Array.Empty<Pair>() };
            sets = pack.sets.ToDictionary(s => s.key, s => s.lines);
            pairs = pack.pairs.ToLookup(p => p.kind);
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Him = false; sets = null; pairs = null; read.Clear(); }

        /// <summary>Other places ask for the same thing by other names.</summary>
        static string Plain(string kind) => kind switch { "up.toPlayer" or "board" or "town" or "text.hello" => "toPlayer", "text.other" => "muse", _ => kind };

        /// <summary>One of the lines that only somebody like that has, or null for whatever everybody else says.</summary>
        /// <param name="always">It has to be one, where there is one.</param>
        public static string Line(string kind, Resident who, Personality mind, bool always = false)
        {
            if (mind.natures.Length == 0) return null;
            Open();
            kind = Plain(kind);
            if (kind == "toPlayer" && Him && mind.Is("hoe")) kind = "woo";
            string one = null;
            int seen = 0;
            foreach (string n in mind.natures) if (sets.ContainsKey($"{kind}.{n}") && Random.Range(0, ++seen) == 0) one = n;
            if (one == null || !always && Random.value > Get(one).much) return null;
            string key = $"{kind}.{one}", own = $"{key}.{(one == "religious" ? God(who).ToLowerInvariant() : who.look.species.ToString().ToLowerInvariant())}";
            var lines = sets[sets.ContainsKey(own) && Random.value < 0.5f ? own : key];
            return lines[Random.Range(0, lines.Length)];
        }

        /// <summary>Somebody who can hardly speak of anything else.</summary>
        public static bool Obsessed(Personality mind) => mind.Is("fallen") || mind.Is("chosen") || mind.Is("drunk");

        /// <summary>What two of them say to each other in a scene. Whoever is spoken to can make it another one.</summary>
        public static (string first, string second)? Exchange(string scene, Personality other, Resident them)
        {
            Open();
            string kind = scene;
            foreach (string n in other.natures) if (pairs.Contains($"{scene}.{n}")) { kind = $"{scene}.{n}"; break; }
            foreach (string n in new[] { them.alignment.ToString(), them.look.species.ToString() }) if (kind == scene && pairs.Contains($"{scene}.{n.ToLowerInvariant()}")) kind = $"{scene}.{n.ToLowerInvariant()}";
            var options = pairs[kind].ToArray();
            if (options.Length == 0) return null;
            var e = options[Random.Range(0, options.Length)];
            return (e.first, e.second);
        }
        public static bool Plays(string scene) { Open(); return pairs.Contains(scene); }

        // ------------------------------------------------------------ what they do to each other

        /// <summary>They go for each other with their fists, or with what they carry. Nobody is ever hurt by it.</summary>
        public static bool Blows(string scene) => scene is "spar" or "fight";

        /// <summary>What the first of them would start with the second, and how much they want to. Nobody here ever starts with the player.</summary>
        public static List<(string scene, float want)> Between(Resident a, Personality m, Resident b, Personality n)
        {
            var out_ = new List<(string, float)>();
            void Add(bool so, string scene, float want) { if (so) out_.Add((scene, want)); }
            bool alien = a.look.species != b.look.species || a.look.Made != b.look.Made;
            Add(m.Is("aggressive"), "fight", 5f); Add(m.Is("drunk") || m.Is("hood"), "fight", 0.7f);
            Add(m.Is("xenophobe") && alien, "xeno", 5f); Add(m.Is("xenophile") && alien, "admire", 4f);
            Add(m.Is("addict"), "beg", 5f); Add(m.Is("homeless"), "change", 4f);
            Add(m.Is("hood"), n.Is("police") ? "cops" : "crime", n.Is("police") ? 5f : 2.5f); Add(m.Is("hood"), "hood", 2f);
            Add(m.Is("police") && (n.Is("hood") || n.Is("rebel") || n.Is("drunk") || n.Is("addict") || n.Is("aggressive") || n.Is("roadman")), "stop", 5f); Add(m.Is("police"), "stop", 1.2f);
            Add(m.Is("rebel") && (n.Is("police") || n.Is("politician") || n.Is("rich")), "revolt", 6f); Add(m.Is("rebel"), "revolt", 1f);
            Add(m.Is("kind") && n.Is("xenophobe"), "scold", 6f); Add(m.Is("kind") && n.Is("homeless"), "give", 6f); Add(m.Is("kind") && (n.Is("addict") || n.Is("drunk")), "rehab", 6f);
            Add(m.Is("religious") && n.Is("fallen"), "heresy", 6f); Add(m.Is("religious"), "preach", 2.5f);
            Add(m.Is("fallen"), "zark", 5f); Add(m.Is("chosen"), "war", 5f);
            Add(m.Is("rude"), "rude", 4f); Add(m.Is("rich"), "sneer", 3f); Add(m.Is("politician"), "campaign", 3f);
            Add(m.Is("roadman"), "road", 3.5f); Add(m.Is("foul"), "swear", 3f); Add(m.Is("laidback"), "chill", 2.5f);
            if (m.Is("hoe") && Man(b.look) && !Young(b.personality)) Add(true, Tempted(a, b, n, alien) ? "swoon" : "spurned", 7f);
            Add(m.Is("turnt") && !Young(b.personality), "party", 4.5f);
            Add(m.Is("drunk"), "drunk", 4f); Add(m.Is("sober") && (n.Is("addict") || n.Is("drunk")), "rehab", 5f);
            return out_;
        }

        /// <summary>Whether a man goes home with her. It is always the same for the same two.</summary>
        static bool Tempted(Resident her, Resident him, Personality his, bool alien) =>
            !(his.Is("religious") || his.Is("police") || his.Is("rude") || his.Is("loyal") || his.Is("xenophobe") && alien) && Residents.Hash($"{her.id}|{him.id}|tempted") < (his.Is("shy") ? 0.5f : 0.8f);

        // ------------------------------------------------------------ how they say it

        static string All_(string s, params (string from, string to)[] words)
        {
            foreach (var (from, to) in words)
                s = Regex.Replace(s, $@"\b(?:{from})(?!\w)", m =>
                {
                    // "I" is always a capital, and what takes its place only where a sentence begins
                    string before = s.Substring(0, m.Index).TrimEnd();
                    bool begins = before.Length == 0 || ".!?:\u2026".IndexOf(before[before.Length - 1]) >= 0;
                    return begins && char.IsUpper(m.Value[0]) ? char.ToUpperInvariant(to[0]) + to.Substring(1) : to;
                }, RegexOptions.IgnoreCase);
            return s;
        }
        static string Ends(string s, float often, params string[] with) => Random.value < often && s.EndsWith(".") && !s.EndsWith("..") ? s.Substring(0, s.Length - 1) + with[Random.Range(0, with.Length)] : s;
        static string Begins(string s, float often, params string[] with) => Random.value < often ? with[Random.Range(0, with.Length)] + " " + s : s;
        static readonly Regex Gaps = new Regex(@"(\{\w+\}|\[\w+\])");

        /// <summary>Their own way of saying what anybody could have said.</summary>
        /// <param name="own">The line was written for somebody like that already.</param>
        public static string Voice(string s, Personality mind, bool own)
        {
            if (mind.natures.Length == 0 || string.IsNullOrEmpty(s)) return s;
            if (!own)
            {
                if (mind.Is("roadman"))
                    s = Ends(All_(s, ("hello|hi|hey|good (?:morning|day|evening)", "wagwan"), ("I\u2019m not|I am not", "man ain\u2019t"), ("isn\u2019t|aren\u2019t", "ain\u2019t"), ("I\u2019m|I am", "man\u2019s"), ("my friend", "my g"), ("friends", "mandem"), ("friend", "bruv"), ("very|so many|a lot of", "bare"),
                        ("really", "proper"), ("something", "suttin"), ("nothing", "nuttin"), ("them", "dem"), ("going to", "gonna"), ("good|great", "peng"), ("house|home", "yard"), ("food", "scran"), ("bad|terrible", "peak")), 0.6f, ", innit.", ", fam.", ", you get me?", ", bruv.", ", swear down.", ", still.", ", and that\u2019s on my mum\u2019s life.");
                else if (mind.Is("hood"))
                    s = Ends(Regex.Replace(All_(s, ("hello|hi|hey|good (?:morning|day|evening)", "yo"), ("isn\u2019t|aren\u2019t|am not|don\u2019t have", "ain\u2019t"), ("I\u2019m not", "I ain\u2019t"), ("my friend|friend", "homie"), ("friends", "homies"), ("going to", "finna"), ("want to", "wanna"), ("them", "\u2019em"),
                        ("house|home", "crib"), ("money", "paper"), ("really|very", "straight up"), ("police", "cops"), ("yes(?=[.,!?])", "hell yeah")), @"(?<=\b(?!str|spr)\w{3,})ing\b", "in\u2019"), 0.6f, ", ya feel me?", ", homie.", ", on God.", ", no cap.", ". Real talk.", ", damn.", ", and that\u2019s real shit.");
                if (mind.Is("foul") || (mind.Is("roadman") || mind.Is("hood")) && Random.value < 0.25f) s = Swears(s);
                if (mind.Is("rich")) s = Ends(All_(s, ("hello|hi|hey", "good day"), ("very|really", "frightfully"), ("good|nice", "rather splendid"), ("yes(?=[.,!?])", "quite"), ("food", "supper"), ("cheap", "dreadfully common")), 0.45f, ", darling.", ", naturally.", ". One does what one can.", ". How quaint.", ". I shall have somebody see to it.");
                if (mind.Is("laidback")) s = Ends(All_(s, ("hello|hi|hey", "heyyy"), ("yes(?=[.,!?])", "yeah, sure"), ("no(?=[.,!?])", "nah")), 0.55f, ", man.", ". No rush, though.", ". It\u2019s all good.", ", you know?", "\u2026 whenever.", ". Easy.");
                if (mind.Is("politician")) s = Begins(All_(s, ("hello|hi|hey", "good day"), ("I think", "it is my considered view that"), ("maybe", "in due course")), 0.35f, "Let me be perfectly clear.", "I thank you for the question.", "As I have always said:", "With the greatest respect:", "I will say this much.");
                if (mind.Is("rude")) s = Ends(s, 0.45f, ". Not that you\u2019d understand.", ". Now piss off.", ". Are you still here?", ". Was that so hard?", ". Don\u2019t breathe on me.");
                if (mind.Is("police")) s = Ends(s, 0.3f, ". Move along.", ". Keep your hands where I can see them.", ", and that is for the record.", ". Stay out of trouble.");
                if (mind.Is("hoe")) s = Ends(s, 0.5f, ", honey.", ", baby.", ", gorgeous.", ". Mwah.", ". Call me.");
                if (mind.Is("turnt")) s = Begins(Ends(All_(s, ("hello|hi|hey|good (?:morning|day|evening)", "ayyy"), ("great", "lit"), ("yes(?=[.,!?])", "yesss"), ("my friend", "bestie"), ("meeting|gathering", "party")), 0.55f, "! Let\u2019s go!", "! Woo!", ". Turn it up!", ", baby!", ". We\u2019re so up right now."), 0.2f, "Ayyy!", "Wooo!", "Oh my days.");
                if (mind.Is("addict")) s = Regex.Replace(s, @"(?<=^|[.!?]\s)(I|W|T|Y)(?=\w*\b)", m => Random.value < 0.4f ? $"{m.Value}\u2026 {m.Value}" : m.Value);
            }
            return mind.Is("drunk") ? Slurred(s) : s;
        }

        static string Swears(string s)
        {
            string said = All_(s, ("very|really", "fucking"), ("terrible|bad", "shit"), ("nothing", "fuck all"), ("idiot", "dickhead"));
            if (said == s && Random.value < 0.6f) said = new Regex(@"\b(the|a|my|this|that) (?=[a-z])").Replace(s, m => m.Value + new[] { "bloody ", "damn ", "fucking " }[Random.Range(0, 3)], 1);
            return Ends(Begins(said, 0.2f, "Fucking hell.", "Shit.", "Christ.", "Bollocks."), 0.25f, ", for fuck\u2019s sake.", ", damn it.", ". Bastards.");
        }

        static readonly string[] Hiccups = { " *hic*", "\u2026 *hic*", "\u2026", "\u2026 wha\u2019 was I\u2026" };
        /// <summary>It comes out soft and too long. Names keep their shape, more or less.</summary>
        static string Slurred(string s)
        {
            var parts = Gaps.Split(s);
            for (int i = 0; i < parts.Length; i += 2)
            {
                string p = Regex.Replace(parts[i], @"(?<![A-Z])s(?![hs\u2019'])(?=[a-z])", m => Random.value < 0.6f ? "sh" : m.Value);
                p = Regex.Replace(p, @"(?<=[a-z]{2})(ing|nd)\b", m => m.Value == "ing" ? "in\u2019" : "n\u2019");
                p = Regex.Replace(p, @"(?<=[a-z])([aeo])(?=[a-z]*[,.!?])", m => Random.value < 0.18f ? m.Value + m.Value + m.Value : m.Value);
                parts[i] = Regex.Replace(p, @"(?<=\w)(?=[,.!?](\s|$))", m => Random.value < 0.22f ? Hiccups[Random.Range(0, Hiccups.Length)] : "");
            }
            return string.Concat(parts);
        }
    }
}
