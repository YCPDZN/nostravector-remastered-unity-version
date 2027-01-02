using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>Whom somebody has sworn themselves to.</summary>
    public enum Cause { None, Imperia, Catharsis, Sol, Grek, Chompy, Timpur, Erisian, Order, Terran }

    /// <summary>
    /// Residents who take the side of Terra Imperia or of the Catharsis, and Terra Imperia's soldiers. Nobody is made to: it is what the player
    /// wrote about them that decides. A Human who hates xenos, or who loves Thomas Hawthorne, joins Terra Imperia from Chapter III on.
    /// The Catharsis takes anybody, of whatever people, who loves it or serves Lord Zark. Those of Terra Imperia turn villain and go for the
    /// player at once. Those of the Catharsis are neutral in Chapter III, and turn in Chapter IV. Whoever is written anew leaves again.
    /// The other realms of the galaxy go by the same rule: whoever is described as a friend or a member of one joins it, of whatever people.
    /// They leave the player be, until the player is at war with that realm (Diplomacy.cs). Friends of the Federation defend Darius Ancin in the
    /// House of Commons as well (SpaceCommons.cs). The words that count for Terra Imperia are those of the browser game.
    /// Police officers stand with the government of their own people, and whoever has fallen from the faith with the Catharsis (Nature.cs).
    /// </summary>
    public static class Loyalists
    {
        /// <summary>The chapter from which both of them are about, and the only one in which Terra Imperia's soldiers still patrol.</summary>
        public const int From = 3;
        /// <summary>The chapter in which the Catharsis turns on everybody.</summary>
        public const int Turning = 4;
        /// <summary>It has come that far for whoever is played.</summary>
        public static bool Rising { get; private set; }
        /// <summary>And so far that Zark calls his own to arms.</summary>
        public static bool Turned { get; private set; }
        /// <summary>Chapter IV is over. What is left of both has nothing against the player any more.</summary>
        public static bool Over { get; private set; }
        /// <summary>Residents who went along into the Terran Empire (Space/Empires.cs).</summary>
        static readonly HashSet<string> terran = new HashSet<string>();
        public static void At(int chapter) => At(chapter, null, null);
        public static void At(ExpeditionSave save) => At(save.chapter, save.station, save.space?.state);
        static void At(int chapter, StationProgress story, Statecraft state)
        {
            Over = chapter > Turning;
            Rising = chapter >= From; Turned = chapter >= Turning && !Over;
            there.Clear(); foes.Clear(); terran.Clear();
            if (!Rising) return;
            if (state != null) Faction.Knows(state);
            if (state?.empires?.Find(e => e.kind == "terran") is Empire reigns) terran.UnionWith(reigns.members);
            if (Over) foreach (var (side, id) in new[] { (Cause.Imperia, Diplomacy.Left), (Cause.Catharsis, Diplomacy.Ashes) }) if (Warring(state, id)) foes.Add(side);
            foreach (var (side, id) in Realms)
            {
                if (!(Faction.Get(id) is Faction f) || !f.Lives(chapter == 4 && story != null && !story.timeSkip ? 3 : Mathf.Clamp(chapter, 3, 5), story)) continue;
                var terms = state?.treaties?.Find(t => t.with == id)?.terms ?? Terms.None;
                if (terms is Terms.Destroyed or Terms.Crushed or Terms.Subjugated && !Warring(state, id)) continue;
                there.Add(side);
                if (Warring(state, id)) foes.Add(side);
            }
        }
        static bool Warring(Statecraft state, string id) => state?.wars != null && state.wars.Exists(w => w.with == id && !w.won);

        /// <summary>The realms that somebody can belong to, by their id among the factions.</summary>
        public static readonly (Cause side, string id)[] Realms =
        {
            (Cause.Sol, "sol"), (Cause.Grek, "grek"), (Cause.Chompy, "chompy"), (Cause.Timpur, "timpur"), (Cause.Erisian, "erisian"), (Cause.Order, "order"), (Cause.Terran, Diplomacy.Terran)
        };
        /// <summary>Those that are about now, and those that the player is at war with.</summary>
        static readonly HashSet<Cause> there = new HashSet<Cause>(), foes = new HashSet<Cause>();
        /// <summary>One of the realms, and not Terra Imperia or the Catharsis.</summary>
        public static bool Realm(Cause side) => side >= Cause.Sol;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Rising = Turned = Over = false; terran.Clear(); known.Clear(); friends.Clear(); there.Clear(); foes.Clear(); }

        static readonly Regex Hates = new Regex(@"\b(hate[sd]?|hating|despise[sd]?|loathe[sd]?|can['\u2019]?t stand|disgusted by|detest[sd]?)\b[^.!?]{0,30}\b(xenos?|aliens?|non-?humans?|chompy|grek|erisians?|taredesibans?|oilkoumene|lizards?)\b|\bxenophob|\bhumanity first\b|\bhumans? (only|first|above all)\b|\bhuman supremac|\bpure(st)? humans?\b|\b(alien|xeno) scum\b", RegexOptions.IgnoreCase);
        static readonly Regex Loves = new Regex(@"\b(love[sd]?|like[sd]?|admire[sd]?|worship(s|ped)?|idoli[sz]e[sd]?|follow(s|ed)?|serve[sd]?|loyal to|devoted to|believe[sd]? in|hail(s|ed)?)\b[^.!?]{0,20}\b(thomas )?hawthorne\b|\bhawthorne (is|was) right\b|\bhail (the )?(grand )?imperarch\b|\bterra imperia (forever|is right|will rise|rules)\b", RegexOptions.IgnoreCase);
        const string Dark = @"(the )?catharsis|(lord )?zark|(the )?prime evil";
        /// <summary>"Doesn't love the Catharsis" is no reason to join it.</summary>
        static readonly Regex Zealous = new Regex(@"(?<!(\b(not|never|no longer)|n['\u2019]?t)\s+(\w+\s+)?)\b(love[sd]?|like[sd]?|adore[sd]?|admire[sd]?|worship(s|ped|ping)?|idoli[sz]e[sd]?|follow(s|ed|er of|ing)?|serve[sd]?|servant of|serving|loyal to|devoted to|sworn to|obey(s|ed)?|pray(s|ed)? to|believe[sd]? in|hail(s|ed)?|join(s|ed)?|kneel(s|ed)? (to|before))\b[^.!?]{0,20}\b(" + Dark + @")\b|\b(catharsis|zark) (is|was) right\b|\bcatharsis (forever|will rise|rules|lover|fan|cultist|zealot|worshipper)\b|\bzark (forever|rules)\b", RegexOptions.IgnoreCase);
        const string End = @"(?=\s*([.,;:!?)\u201d""]|and\b|or\b|but\b|$))";
        /// <summary>What a realm goes by, and who stands for it.</summary>
        static readonly (Cause side, string names)[] Names =
        {
            (Cause.Sol, @"h\.?f\.?o\.?s\b\.?|(human )?federation( of sol)?|(president )?darius ancin|(president )?ancin|president darius"),
            (Cause.Grek, @"grek (empire|fleet)|am-?grek|greks?" + End),
            (Cause.Chompy, @"chompy (empire|navy)|(emperor )?hak( chompjak)?|chomp(y|ies)" + End),
            (Cause.Timpur, @"(republic of )?timpur( iv| empire| republic)?" + End + @"|republic of timpur|timpur republic|first consul"),
            (Cause.Erisian, @"erisian (empire|republic|guard)|(matriarch )?vishara|erisians?" + End),
            (Cause.Order, @"order of archamus|archamus")
        };
        /// <summary>Not "used to serve", "no longer with" or "doesn't like", and not "loves to fight" either.</summary>
        const string Unless = @"(?<!(\b(not|never|no longer|hardly|barely|used to|refuses to|stopped)|n['\u2019]?t)\s+(\w+\s+)?)(?<!\b(ex-|ex |former |once a |pretends to |not an? ))",
            Between = @"(?:(?!\b(fight\w*|hat(e|es|ed|ing)|kill\w*|destroy\w*|against|beat\w*|rob\w*|mock\w*|enem(y|ies)|leav\w*|betray\w*|spy\w*|raid\w*|shoot\w*|burn\w*|nobody|except|not|but)\b)[^.!?]){0,24}?";
        static readonly (Cause side, Regex words)[] Friendly = Array.ConvertAll(Names, n => (n.side, new Regex(
            Unless + @"\b(love[sd]?|like[sd]?|adore[sd]?|admire[sd]?|worship(s|ped)?|idoli[sz]e[sd]?|follow(s|ed|er of|ing)?|serve[sd]?|servant of|serving|loyal to|loyalist of|devoted to|sworn to|obey(s|ed)?|pray(s|ed)? to|believe[sd]? in|hail(s|ed)?|join(s|ed)?|kneel(s|ed)? (to|before)|trust(s|ed)?|support(s|ed|er of)?|respect(s|ed)?|back(s|ed)|vote[sd]? for|work(s|ed)? (for|with)|(fight|fought)s? (for|with|beside)|stand(s|ing)? (with|by)|side[sd]? with|sympathi[sz]e[sd]? with|allied (to|with)|friend(s|ly)? (of|to|with|towards?)|friendly|(member|citizen|soldier|officer|guard|agent|ally|fan|veteran|patriot|subject|pilot|marine|priest|disciple) (of|in|for)|part of|belongs? to|enlisted (in|with)|long live|glory to|proud of)\b" + Between + @"\b(" + n.names + @")"
            + @"|" + Unless + @"\b(" + n.names + @")[ -]+(friendly|friend|loyalist|supporter|member|soldier|officer|guard|agent|ally|fan|lover|veteran|patriot|sympathi[sz]er|marine|pilot|forever|(is|was) right|will rise|rules)\b", RegexOptions.IgnoreCase)));
        /// <summary>Most people never mention any of them, and are not looked at any closer.</summary>
        static readonly string[] Mentions = { "hfos", "h.f", "federation", "ancin", "president", "grek", "chomp", "hak", "timpur", "first consul", "eris", "vishara", "archamus" };
        static readonly Dictionary<string, Cause[]> friends = new Dictionary<string, Cause[]>();
        /// <summary>Every realm that somebody described like that is a friend of, whoever they have sworn themselves to.</summary>
        static Cause[] Friends(string words)
        {
            if (string.IsNullOrEmpty(words)) return Array.Empty<Cause>();
            if (friends.TryGetValue(words, out var those)) return those;
            if (friends.Count > 2000) friends.Clear();
            if (!Array.Exists(Mentions, m => words.IndexOf(m, StringComparison.OrdinalIgnoreCase) >= 0)) return friends[words] = Array.Empty<Cause>();
            return friends[words] = Friendly.Select(f => (f.side, hit: f.words.Match(words))).Where(f => f.hit.Success).OrderBy(f => f.hit.Index).ThenBy(f => f.hit.Length).Select(f => f.side).ToArray();
        }
        /// <summary>They hate everybody who is not Human, and did not only follow Hawthorne.</summary>
        public static bool Xeno(string words) => !string.IsNullOrEmpty(words) && Hates.IsMatch(words);
        public static bool Friend(string words, Cause of) => Array.IndexOf(Friends(words), of) >= 0;
        static readonly Dictionary<string, Cause> known = new Dictionary<string, Cause>();

        /// <summary>Whom somebody would join who is described like that.</summary>
        public static Cause Drawn(Species species, string words)
        {
            if (string.IsNullOrEmpty(words)) return Cause.None;
            string key = (int)species + "|" + words;
            if (known.TryGetValue(key, out var side)) return side;
            if (known.Count > 2000) known.Clear();
            // Whoever is drawn to both hears Zark the louder: he has Hawthorne as well
            return known[key] = Zealous.IsMatch(words) || Array.IndexOf(Nature.Read(words), "fallen") >= 0 ? Cause.Catharsis : species == Species.Human && (Hates.IsMatch(words) || Loves.IsMatch(words)) ? Cause.Imperia : Friends(words) is var those && those.Length > 0 ? those[0] : Array.IndexOf(Nature.Read(words), "police") >= 0 ? Nature.Government(species) : Cause.None;
        }

        /// <summary>Whose they are now.</summary>
        public static Cause Of(Resident r) => r is Stranger s ? s.imperia ? Cause.Imperia : Cause.None : Rising && !r.look.Made ? Drawn(r.look.species, Nature.Bio(r)) is var side && side == Cause.Imperia && terran.Contains(r.id) ? Cause.Terran : Now(side) : Cause.None;
        /// <summary>A realm that is gone has nobody. The Order of Archamus becomes one with the Grek Empire in Chapter IV.</summary>
        static Cause Now(Cause side) => !Realm(side) || there.Contains(side) ? side : side == Cause.Order && there.Contains(Cause.Grek) ? Cause.Grek : Cause.None;
        /// <summary>They would go for the player.</summary>
        public static bool Hostile(Resident r) => Of(r) is var side && (side == Cause.Imperia && (!Over || r is Stranger) || side == Cause.Catharsis && Turned || foes.Contains(side));
        public static string Called(Cause side) => side switch
        {
            Cause.Terran => "the Terran Empire", Cause.Catharsis when Over => "the Catharsis Remnants", Cause.Imperia when Over => "the Terra Imperia Remnants",
            Cause.Catharsis => "the Catharsis", Cause.Sol => "the HFOS", Cause.Grek => "the Grek Empire", Cause.Chompy => "the Chompy Empire", Cause.Timpur => "the Republic of Timpur",
            Cause.Erisian => "the Erisian Empire", Cause.Order => "the Order of Archamus", _ => "Terra Imperia"
        };

        /// <summary>Under what the player wrote, in the menu.</summary>
        public static string Reading(Species species, string words) => Drawn(species, words) switch
        {
            Cause.Catharsis => "They listen to Lord Zark. In Chapter III they join the Catharsis and leave you be. In Chapter IV they come for you, and after it they are the Catharsis Remnants and have nothing against you.",
            Cause.Imperia => Hates.IsMatch(words) ? "Humanity first, and humanity alone. In Chapter III they join Terra Imperia and come for you. After Chapter IV they are its Remnants, and leave you be." : "They believe in Thomas Hawthorne. In Chapter III they join Terra Imperia and come for you. After Chapter IV they are its Remnants, and leave you be.",
            Cause.None => null,
            var side => $"They stand with {Called(side)}. In Chapter III they join it and leave you be, but go to war with it and they come for you."
        };

        // ------------------------------------------------------------ what they say

        static readonly string[] Creed =
        {
            "Humanity first.", "Hail the Grand Imperarch.", "Terra Imperia will rise.", "For humanity. Only humanity.", "Hawthorne was right about all of it.", "One people, one Earth, one Imperarch.",
            "You sit down to eat with xenos. I have seen you.", "Mercury was only the beginning."
        };
        static readonly string[] Charge =
        {
            "For humanity!", "There. That is the one.", "The Imperarch sends his regards.", "You should have stayed on your ice.", "Terra Imperia does not forget!", "Take them down!", "Friend of xenos. Your walk ends here."
        };
        static readonly string[] Joining = { "Hold on, I\u2019m coming!", "Two of us now. What will you do?", "Nobody lays a hand on one of ours!", "For Hawthorne!", "Get round behind them!", "Humanity first!", "You picked the wrong one." };
        static readonly string[] Trap = { "You really came alone? Now!", "Did you think I was by myself?", "Friends! Over here!" };
        static readonly string[] Beaten = { "Enough. Enough! We\u2019re going.", "The Imperarch will hear of this.", "This isn\u2019t over.", "You fight like ten of us." };
        static readonly string[] Winning = { "Humanity first. Remember that.", "Stay down.", "Tell your xeno friends.", "And that was us being polite." };
        static readonly string[] Off = { "Run, then!", "We know where to find you.", "This isn\u2019t over." };
        static readonly string[] Why =
        {
            "Because somebody has to say it. Humanity first, and then we shall see about the rest.", "I heard Hawthorne speak once. I have not been afraid of anything since.",
            "Look around you. How many of these faces were born on Earth? Exactly.", "They laughed at us for thirty years. They will not laugh at Terra Imperia."
        };

        // The Catharsis speaks softly, and all of it says "we".
        static readonly string[] DarkCreed =
        {
            "The Catharsis is not an army. It is a tide.", "The stars are going out, one by one. Listen.", "Useless\u2026 all of it. It is a relief, really.", "Zark spoke to me again last night. He knows your name.",
            "Silence is so much more honest.", "The dark remembers every name.", "Hope is a small fire in a very large night.", "We are not angry with you. We are only hungry."
        };
        static readonly string[] DarkCharge = { "Lord Zark has heard your heartbeat.", "Kneel, and be eaten last.", "Come closer. The dark has teeth.", "You call yourself a wanderer. We call you lost.", "Every light you kindle, we snuff.", "This is not a war. It is a feeding." };
        static readonly string[] DarkJoining = { "We are many.", "The tide comes in.", "Zark sees you.", "Do not run. It only makes us faster.", "Into the dark with them!", "One of us is never alone." };
        static readonly string[] DarkTrap = { "Did you hear that? They did.", "You fight one of us. You fight the hunger.", "Come. All of you. They are here." };
        static readonly string[] DarkBeaten = { "This changes\u2026 nothing\u2026", "You can beat his servants. Not the hunger.", "The dark is patient.", "We will be back by morning." };
        static readonly string[] DarkWinning = { "Useless.", "Lie still. It is quieter that way.", "See how long you stand.", "Zark will remember you. Briefly." };
        static readonly string[] DarkOff = { "Run back to your ice, little one.", "He will be there before you.", "The dark is wherever you go." };
        static readonly string[] DarkWhy =
        {
            "Everybody else promised me something. Zark promised me nothing at all, and I have slept well ever since.", "Have you ever stood quite still in the dark and felt it look back? No? Then I cannot explain it.",
            "Sevirrus heard that voice once, and it gave him an empire. I only asked for some quiet.", "It spreads whether you fight it or not. I got tired of fighting."
        };

        // Those who guard a world of a realm the player is at war with
        static readonly string[] GuardCharge = { "This world is ours. You will have to take it out of my hands.", "You land here? You?", "You wanted a war. Here it is.", "Not one step further." };
        static readonly string[] GuardJoining = { "Guards! Hold the base!", "With the governor!", "Do not let them past!", "Here! They are over here!" };
        static readonly string[] GuardBeaten = { "Enough\u2026 the base is yours.", "We yield. Leave us our names.", "Take it, then. Somebody will take it back." };
        static readonly string[] GuardWinning = { "And tell the others what it costs to land here.", "Back to your ship. Go.", "This world stands." };
        static readonly string[] GuardOff = { "Run, and do not land here again!", "They are leaving. Hold your places." };

        // And those of the other realms, by what they believe in and why
        static readonly Dictionary<Cause, (string[] creed, string[] why)> Hearts = new Dictionary<Cause, (string[], string[])>
        {
            [Cause.Sol] = (new[] { "One Federation, from Mercury to the ice.", "Say what you like about the HFOS. The lights stay on.", "President Ancin keeps his promises. Ask anybody.", "I still salute the flag. Every morning." },
                new[] { "My whole street was rebuilt by the Federation. You do not forget who came.", "Somebody has to keep order. I would rather it were ours.", "I took an oath once, and I am still in it." }),
            [Cause.Grek] = (new[] { "The Grek remember everything. I like that in a people.", "Carax stands. Carax has always stood.", "There is a Grek word for patience. It is also their word for victory." },
                new[] { "They were writing law when we were still afraid of thunder.", "A Grek gave me water once, and asked for nothing. That is an empire." }),
            [Cause.Chompy] = (new[] { "Long live the Emperor, and long may he shout.", "Aridaxx never sleeps, and neither does its navy.", "You have not lived until you have marched behind a Chompy drum." },
                new[] { "They laugh louder and hit harder than anybody. What is there not to like?", "Hak never asked me where I was from. He asked me what I could do." }),
            [Cause.Timpur] = (new[] { "In Timpur they vote on it first. Then they vote again.", "A republic is slow. So is a river, and look what it does to stone.", "The Hall of Oaths is still standing. That says enough." },
                new[] { "Because over there my voice counts as much as a senator\u2019s. Nearly.", "Everybody else has a throne. Timpur has a chair, and you can ask for it back." }),
            [Cause.Erisian] = (new[] { "Eris is cold, and her daughters are not.", "Stand up straight. Somebody from Eris may be looking.", "The Matriarch does not raise her voice. She has never had to." },
                new[] { "I saw the Citadel once, with the ice behind it. I have been homesick for it ever since, and I am not even from there.", "They keep their word on Eris. It is the only warm thing they have." }),
            [Cause.Order] = (new[] { "Archamus sees you. Do not worry. It is a kind look.", "Light a lamp for somebody tonight.", "Every light was lit by somebody." },
                new[] { "I was in the dark for a long time. Then somebody read me the Teachings.", "He asks for so little, and he means all of it." }),
            [Cause.Terran] = (new[] { "New London is ours. Say it with me. New London is ours.", "Hawthorne only dreamt of that chair.", "One Earth, one people, one throne.", "The Federation asked nicely for thirty years. We did not ask." },
                new[] { "Because somebody finally did what the others only shouted about.", "I was there when they took the flag down from the House. I have never been so sure of anything." })
        };
        // What is left of Terra Imperia and of the Catharsis, when nobody gives them orders any more
        static readonly string[] LeftCreed =
        {
            "Hawthorne is dead. We are still here. Nobody told us what to do about that.", "We have nothing against you. Not any more. It is a strange feeling.", "I kept the uniform. I do not wear it.", "There is a world at the far end of the map where nobody laughs at us.",
            "Say what you like about us. We know how to keep a garrison warm."
        };
        static readonly string[] AshCreed =
        {
            "It is quiet without him. I used to want that.", "Nobody speaks to me at night any more. I still leave the lamp off.", "We are what is left when the tide goes out.", "You broke the throne. Some of us slept well for the first time.", "The dark is only dark now. I am getting used to it."
        };
        static readonly string[] LeftWhy = { "I was wrong about a great many things. I am not sure yet which ones.", "Where else would I go? They know my name there, and what I did, and they still pass me the bread." };
        static readonly string[] AshWhy = { "Because somebody has to remember what it was, or it comes back.", "We lost everything together. That holds longer than an oath." };
        static readonly string[] RealmCharge = { "You are at war with {0}. Then you are at war with me.", "Did you think that {0} had no friends out here?", "For {0}!", "You wanted this war. Here is your share of it." };
        static readonly string[] RealmJoining = { "For {0}!", "I am with you!", "There! That is the one!", "Two of us now. Still want your war?" };
        static readonly string[] RealmTrap = { "You did not think I came alone? Now!", "Friends of {0}! Over here!" };
        static readonly string[] RealmBeaten = { "Enough\u2026 you win this one.", "{0} will still be there tomorrow.", "All right. All right! We yield." };
        static readonly string[] RealmWinning = { "Make peace with {0}. It is cheaper.", "Stay down, and think about your war." };
        static readonly string[] RealmOff = { "Run, then! The war will find you.", "Leave {0} alone!" };
        static readonly string[] House = { "Get away from the President!", "The Federation stands!", "I took an oath to the HFOS!", "You will not touch him!", "For the Federation!", "I know what they say about him. I do not care!" };
        /// <summary>One of them comes through the doors of the House of Commons to help Darius Ancin.</summary>
        public static string Defends(int number) => House[number % House.Length];
        static string Theirs(Cause side, string[] lines) { string said = string.Format(One(lines), Called(side)); return char.ToUpperInvariant(said[0]) + said.Substring(1); }

        static string One(string[] lines) => lines[Random.Range(0, lines.Length)];
        static string One(Cause side, string[] imperia, string[] dark, string[] guards = null) => One(side == Cause.Catharsis ? dark : side == Cause.None && guards != null ? guards : imperia);
        public static string Shout(Cause side) => Realm(side) ? Theirs(side, RealmCharge) : One(side, Charge, DarkCharge, GuardCharge);
        public static string Come(Cause side) => Realm(side) ? Theirs(side, RealmJoining) : One(side, Joining, DarkJoining, GuardJoining);
        public static string Spring(Cause side) => Realm(side) ? Theirs(side, RealmTrap) : One(side, Trap, DarkTrap);
        public static string Reason(Cause side) => Realm(side) ? One(Hearts[side].why) : Over ? One(side, LeftWhy, AshWhy) : One(side, Why, DarkWhy);
        /// <param name="won">Whether they did. Null when nobody did.</param>
        public static string After(Cause side, bool? won) => Realm(side) ? Theirs(side, won == null ? RealmOff : won.Value ? RealmWinning : RealmBeaten) : won == null ? One(side, Off, DarkOff, GuardOff) : won.Value ? One(side, Winning, DarkWinning, GuardWinning) : One(side, Beaten, DarkBeaten, GuardBeaten);
        /// <summary>What one of them mutters now and then. Null for something else, and for everybody else.</summary>
        public static string Muse(Resident r)
        {
            var side = Of(r);
            return side != Cause.None && (r is Stranger || Random.value < 0.45f) ? Realm(side) ? One(Hearts[side].creed) : Over ? One(side, LeftCreed, AshCreed) : One(side, Creed, DarkCreed) : null;
        }

        // ------------------------------------------------------------ soldiers

        static readonly string[] Ranks = { "Centurion", "Legionary", "Decurion", "Optio", "Praetorian", "Sergeant" };
        static readonly string[] Men =
        {
            "Marcus Vale", "Corvin Hale", "Dorian Kade", "Lucan Thorne", "Galen Ashford", "Tobias Rook", "Cassius Wren", "Bram Holloway", "Evander Crane", "Rhys Calloway", "Magnus Sterling", "Aldric Voss",
            "Owen Harrow", "Felix Morrow", "Victor Hask", "Damon Reyes", "Elias Fenwick", "Conrad Steele", "Jasper Quill"
        };
        static readonly string[] Women =
        {
            "Livia Vale", "Aurelia Crane", "Seraphine Holt", "Cassia Wren", "Octavia Rook", "Marisol Hale", "Imogen Steele", "Valeria Quill", "Juno Ashford", "Petra Calloway", "Elara Voss", "Sabine Morrow",
            "Lucia Thorne", "Drusilla Kade", "Nerissa Brennan", "Tamsin Harrow"
        };

        /// <summary>A resident who has joined Terra Imperia, for the previews in the editor: nobody's in particular, in clothes and colours of their own.</summary>
        public static Resident Follower(int number, int level, SpeciesCatalog catalog, bool dark = false)
        {
            bool woman = number % 2 == 1;
            var names = woman ? Women : Men;
            string id = $"follower.{number}";
            var look = Stranger.Made(id, Species.Human, false, _ => names, catalog, woman ? 1 : 0).look;
            look.callsign = names[number / 2 * 7 % names.Length].ToUpperInvariant();
            return new Resident { id = id, look = look, alignment = Alignment.Villain, personality = dark ? "Serves Lord Zark." : "Loves Thomas Hawthorne.", level = level, sentAtUtcTicks = System.DateTime.UtcNow.Ticks };
        }

        /// <summary>A name that a soldier could have.</summary>
        public static string Somebody(bool woman, int number) => woman ? Women[number % Women.Length] : Men[number % Men.Length];

        /// <summary>A soldier of Terra Imperia, as strong as the player but never a beginner.</summary>
        public static Stranger Soldier(int number, int level, SpeciesCatalog catalog)
        {
            bool woman = number % 5 == 1 || number % 5 == 4;
            var names = woman ? Women : Men;
            string name = names[number / 2 % names.Length];
            return new Stranger
            {
                id = $"imperia.{number}", alignment = Alignment.Villain, trade = $"a {Ranks[number % Ranks.Length]} of Terra Imperia", rank = Mathf.Max(8, level), imperia = true,
                look = catalog.Soldier(name.ToUpperInvariant(), SpeciesCatalog.Imperia, number % 3 != 0, woman ? Gender.Female : Gender.Male)
            };
        }
    }
}
