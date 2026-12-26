using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Residents who take the side of Terra Imperia, and its soldiers. Nobody is made to: it is what the player wrote about them that
    /// decides. A Human who hates xenos, or who loves Thomas Hawthorne, joins from Chapter III on, turns villain and goes for the player.
    /// Whoever is written anew leaves again. The words that count are those of the browser game.
    /// </summary>
    public static class Loyalists
    {
        /// <summary>The chapter from which Terra Imperia is about, and the only one in which its soldiers still patrol.</summary>
        public const int From = 3;
        /// <summary>It has come that far for whoever is played.</summary>
        public static bool Rising { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Rising = false; known.Clear(); }

        static readonly Regex Hates = new Regex(@"\b(hate[sd]?|hating|despise[sd]?|loathe[sd]?|can['\u2019]?t stand|disgusted by|detest[sd]?)\b[^.!?]{0,30}\b(xenos?|aliens?|non-?humans?|chompy|grek|erisians?|taredesibans?|oilkoumene|lizards?)\b|\bxenophob|\bhumanity first\b|\bhumans? (only|first|above all)\b|\bhuman supremac|\bpure(st)? humans?\b|\b(alien|xeno) scum\b", RegexOptions.IgnoreCase);
        static readonly Regex Loves = new Regex(@"\b(love[sd]?|like[sd]?|admire[sd]?|worship(s|ped)?|idoli[sz]e[sd]?|follow(s|ed)?|serve[sd]?|loyal to|devoted to|believe[sd]? in|hail(s|ed)?)\b[^.!?]{0,20}\b(thomas )?hawthorne\b|\bhawthorne (is|was) right\b|\bhail (the )?(grand )?imperarch\b|\bterra imperia (forever|is right|will rise|rules)\b", RegexOptions.IgnoreCase);
        static readonly Dictionary<string, bool> known = new Dictionary<string, bool>();

        /// <summary>What it says about them is what Terra Imperia wants to hear.</summary>
        public static bool Believes(Species species, string words)
        {
            if (species != Species.Human || string.IsNullOrEmpty(words)) return false;
            if (known.TryGetValue(words, out bool yes)) return yes;
            if (known.Count > 2000) known.Clear();
            return known[words] = Hates.IsMatch(words) || Loves.IsMatch(words);
        }
        public static bool Believes(Resident r) => !(r is Stranger) && Believes(r.look.species, r.personality);

        /// <summary>One of them now.</summary>
        public static bool Loyal(Resident r) => r is Stranger { imperia: true } || Rising && Believes(r);

        /// <summary>Under what the player wrote, in the menu.</summary>
        public static string Reading(Species species, string words) => !Believes(species, words) ? null
            : Hates.IsMatch(words) ? "Humanity first, and humanity alone. In Chapter III they join Terra Imperia and come for you."
            : "They believe in Thomas Hawthorne. In Chapter III they join Terra Imperia and come for you.";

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

        static string One(string[] lines) => lines[Random.Range(0, lines.Length)];
        public static string Shout() => One(Charge);
        public static string Come() => One(Joining);
        public static string Spring() => One(Trap);
        public static string Reason() => One(Why);
        /// <param name="won">Whether they did. Null when nobody did.</param>
        public static string After(bool? won) => One(won == null ? Off : won.Value ? Winning : Beaten);
        /// <summary>What one of them mutters now and then. Null for something else, and for everybody else.</summary>
        public static string Muse(Resident r) => r is Stranger { imperia: true } || Loyal(r) && Random.value < 0.45f ? One(Creed) : null;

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
