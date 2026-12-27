using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Whom somebody has sworn themselves to.</summary>
    public enum Cause { None, Imperia, Catharsis }

    /// <summary>
    /// Residents who take the side of Terra Imperia or of the Catharsis, and Terra Imperia's soldiers. Nobody is made to: it is what the player
    /// wrote about them that decides. A Human who hates xenos, or who loves Thomas Hawthorne, joins Terra Imperia from Chapter III on.
    /// The Catharsis takes anybody, of whatever people, who loves it or serves Lord Zark. Those of Terra Imperia turn villain and go for the
    /// player at once. Those of the Catharsis are neutral in Chapter III, and turn in Chapter IV. Whoever is written anew leaves again. The words that count for Terra Imperia are those of the browser game.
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
        public static void At(int chapter) { Rising = chapter >= From; Turned = chapter >= Turning; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Rising = Turned = false; known.Clear(); }

        static readonly Regex Hates = new Regex(@"\b(hate[sd]?|hating|despise[sd]?|loathe[sd]?|can['\u2019]?t stand|disgusted by|detest[sd]?)\b[^.!?]{0,30}\b(xenos?|aliens?|non-?humans?|chompy|grek|erisians?|taredesibans?|oilkoumene|lizards?)\b|\bxenophob|\bhumanity first\b|\bhumans? (only|first|above all)\b|\bhuman supremac|\bpure(st)? humans?\b|\b(alien|xeno) scum\b", RegexOptions.IgnoreCase);
        static readonly Regex Loves = new Regex(@"\b(love[sd]?|like[sd]?|admire[sd]?|worship(s|ped)?|idoli[sz]e[sd]?|follow(s|ed)?|serve[sd]?|loyal to|devoted to|believe[sd]? in|hail(s|ed)?)\b[^.!?]{0,20}\b(thomas )?hawthorne\b|\bhawthorne (is|was) right\b|\bhail (the )?(grand )?imperarch\b|\bterra imperia (forever|is right|will rise|rules)\b", RegexOptions.IgnoreCase);
        const string Dark = @"(the )?catharsis|(lord )?zark|(the )?prime evil";
        /// <summary>"Doesn't love the Catharsis" is no reason to join it.</summary>
        static readonly Regex Zealous = new Regex(@"(?<!(\b(not|never|no longer)|n['\u2019]?t)\s+(\w+\s+)?)\b(love[sd]?|like[sd]?|adore[sd]?|admire[sd]?|worship(s|ped|ping)?|idoli[sz]e[sd]?|follow(s|ed|er of|ing)?|serve[sd]?|servant of|serving|loyal to|devoted to|sworn to|obey(s|ed)?|pray(s|ed)? to|believe[sd]? in|hail(s|ed)?|join(s|ed)?|kneel(s|ed)? (to|before))\b[^.!?]{0,20}\b(" + Dark + @")\b|\b(catharsis|zark) (is|was) right\b|\bcatharsis (forever|will rise|rules|lover|fan|cultist|zealot|worshipper)\b|\bzark (forever|rules)\b", RegexOptions.IgnoreCase);
        static readonly Dictionary<string, Cause> known = new Dictionary<string, Cause>();

        /// <summary>Whom somebody would join who is described like that.</summary>
        public static Cause Drawn(Species species, string words)
        {
            if (string.IsNullOrEmpty(words)) return Cause.None;
            string key = (species == Species.Human ? "h|" : "x|") + words;
            if (known.TryGetValue(key, out var side)) return side;
            if (known.Count > 2000) known.Clear();
            // Whoever is drawn to both hears Zark the louder: he has Hawthorne as well
            return known[key] = Zealous.IsMatch(words) ? Cause.Catharsis : species == Species.Human && (Hates.IsMatch(words) || Loves.IsMatch(words)) ? Cause.Imperia : Cause.None;
        }

        /// <summary>Whose they are now.</summary>
        public static Cause Of(Resident r) => r is Stranger s ? s.imperia ? Cause.Imperia : Cause.None : Rising ? Drawn(r.look.species, r.personality) : Cause.None;
        /// <summary>They would go for the player.</summary>
        public static bool Hostile(Resident r) => Of(r) is var side && (side == Cause.Imperia || side == Cause.Catharsis && Turned);
        public static string Called(Cause side) => side == Cause.Catharsis ? "the Catharsis" : "Terra Imperia";

        /// <summary>Under what the player wrote, in the menu.</summary>
        public static string Reading(Species species, string words) => Drawn(species, words) switch
        {
            Cause.Catharsis => "They listen to Lord Zark. In Chapter III they join the Catharsis and leave you be. In Chapter IV they come for you.",
            Cause.Imperia => Hates.IsMatch(words) ? "Humanity first, and humanity alone. In Chapter III they join Terra Imperia and come for you." : "They believe in Thomas Hawthorne. In Chapter III they join Terra Imperia and come for you.",
            _ => null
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

        static string One(string[] lines) => lines[Random.Range(0, lines.Length)];
        static string One(Cause side, string[] imperia, string[] dark, string[] guards = null) => One(side == Cause.Catharsis ? dark : side == Cause.None && guards != null ? guards : imperia);
        public static string Shout(Cause side) => One(side, Charge, DarkCharge, GuardCharge);
        public static string Come(Cause side) => One(side, Joining, DarkJoining, GuardJoining);
        public static string Spring(Cause side) => One(side, Trap, DarkTrap);
        public static string Reason(Cause side) => One(side, Why, DarkWhy);
        /// <param name="won">Whether they did. Null when nobody did.</param>
        public static string After(Cause side, bool? won) => won == null ? One(side, Off, DarkOff, GuardOff) : won.Value ? One(side, Winning, DarkWinning, GuardWinning) : One(side, Beaten, DarkBeaten, GuardBeaten);
        /// <summary>What one of them mutters now and then. Null for something else, and for everybody else.</summary>
        public static string Muse(Resident r)
        {
            var side = Of(r);
            return side != Cause.None && (r is Stranger || Random.value < 0.45f) ? One(side, Creed, DarkCreed) : null;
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
        public static Resident Follower(int number, int level, SpeciesCatalog catalog)
        {
            bool woman = number % 2 == 1;
            var names = woman ? Women : Men;
            string id = $"follower.{number}";
            var look = Stranger.Made(id, Species.Human, false, _ => names, catalog, woman ? 1 : 0).look;
            look.callsign = names[number / 2 * 7 % names.Length].ToUpperInvariant();
            return new Resident { id = id, look = look, alignment = Alignment.Villain, personality = "Loves Thomas Hawthorne.", level = level, sentAtUtcTicks = System.DateTime.UtcNow.Ticks };
        }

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
