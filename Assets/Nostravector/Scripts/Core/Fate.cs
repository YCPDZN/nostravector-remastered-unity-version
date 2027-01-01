using System;
using System.Linq;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// "Your actions will be remembered": the few choices that decide how the story ends, as in the browser game. Nyrexia Erisconos, James
    /// Brown, Tigris, Croxian Mascar and Malia de Toro, and Orion Mascar if Croxian Mascar died; and last of all the outpost on Xonexi. Each is made once and kept in the save. What is said
    /// afterwards depends on how they have chosen so far: the first slip is forgiven, and after that it gets less kind.
    /// </summary>
    public static class Fate
    {
        public const string Nyrexia = "nyrexia", James = "james", Tigris = "tigris", Croxian = "croxian", Malia = "malia", Orion = "orion", Outpost = "xonexi";
        static readonly string[] Always = { Nyrexia, James, Tigris, Croxian, Malia };

        /// <summary>It counts the first time, and never again.</summary>
        /// <param name="well">She was taken along; they were spared; and Orion Mascar was not.</param>
        public static bool Choose(StationProgress story, string what, bool well)
        {
            if (story.chosenWell.Contains(what) || story.chosenBadly.Contains(what)) return false;
            (well ? story.chosenWell : story.chosenBadly).Add(what);
            return true;
        }

        /// <summary>How many there are on the way they are going, how many of them are made, and how many of those were wrong.</summary>
        public static (int all, int made, int wrong) Tally(StationProgress story)
        {
            // What becomes of the outpost on Xonexi is the last of them, and only counts from Chapter IV on
            var all = (story.chosenBadly.Contains(Croxian) ? Always.Append(Orion) : Always).Concat(story.timeSkip || story.outpost > 0 ? new[] { Outpost } : Array.Empty<string>()).ToArray();
            int wrong = all.Count(story.chosenBadly.Contains);
            return (all.Length, wrong + all.Count(story.chosenWell.Contains), wrong);
        }

        /// <summary>
        /// The road to the bad ending, in the user's words: who dies on which floor of the Bastion of Carax, in this order. Those in one row die together (Space/SpaceFallen.cs). Tigris is dead
        /// by then, since the Cygnus. Whoever is not in here and still with them dies at the very end (Nightmare/NightmareEnding.cs).
        /// </summary>
        public static readonly string[][][] Doomed =
        {
            new string[0][],
            new[] { new[] { "timpur" }, new[] { "nico" } },
            new[] { new[] { "am-grek" }, new[] { "javek" }, new[] { "charon" }, new[] { "vishara" } },
            new[] { new[] { "pbc-kevin", "sevirrus" }, new[] { "khazglar" }, new[] { "kizna" }, new[] { "pbc-gareth", "josiah2" }, new[] { "hak" } },
            new[] { new[] { "silas", "irie" }, new[] { "darius" }, new[] { "orion-thomas" } },
            new[] { new[] { "tyrotaronus" }, new[] { "pbc-josiah" }, new[] { "kiv", "zhar", "ulma", "arixal" }, new[] { "archamus" } }
        };

        /// <summary>
        /// Where all of it leads, as in the browser game: "good" if James Brown, Croxian Mascar and Malia de Toro were spared and the outpost was not kept; "bad" if all three of them were
        /// killed, Orion Mascar was left alive, Nyrexia never came along and the outpost was kept; and "neutral" for everything in between.
        /// </summary>
        public static string Road(StationProgress s)
        {
            if (s == null) return "neutral";
            bool Well(string what) => s.chosenWell.Contains(what);
            bool Badly(string what) => s.chosenBadly.Contains(what);
            bool kept = Badly(Outpost) || s.outpost == 2;
            if (Well(James) && Well(Croxian) && Well(Malia)) return kept ? "neutral" : "good";
            return Badly(James) && Badly(Croxian) && Badly(Malia) && !Well(Orion) && !s.nyrexia && kept ? "bad" : "neutral";
        }

        static readonly (string big, string below)[][] Lines =
        {
            new[]
            {
                ("GOOD CALL", "Keep choosing like that and the galaxy might just make it."), ("THAT\u2019S THE ONE", "People will be glad you were there."),
                ("RIGHT AGAIN", "Whatever is coming, you\u2019re ready for it.")
            },
            new[] { ("ONE SLIP", "Everybody gets one. Make the next one count."), ("NOT YOUR FINEST MOMENT", "But it\u2019s not over. Keep going.") },
            new[] { ("TWO WRONG TURNS", "Bold strategy. Let\u2019s see if it pays off."), ("WELL, THAT\u2019S TWO", "Interesting choices you\u2019re making.") },
            new[] { ("THREE", "Are you doing this on purpose?"), ("WOW", "Somebody, somewhere, is taking notes on this.") },
            new[] { ("FOUR", "The wrong way every time. Truly committed to the bit."), ("FOUR", "At this point the Catharsis should be sending you a thank-you card.") },
            new[] { ("FIVE", "You had to work hard to get this far off the path."), ("FIVE", "There is hardly anybody left to disappoint.") },
            new[] { ("EVERY SINGLE ONE", "Impressive, honestly.") }
        };

        /// <summary>What to say about the choice they have just made.</summary>
        public static (string small, string big, string below) Verdict(StationProgress story)
        {
            var (all, made, wrong) = Tally(story);
            var from = Lines[Math.Min(wrong, Lines.Length - 1)];
            // Nobody is right again the first time
            var (big, below) = from[Random.Range(0, wrong == 0 && made < 2 ? 2 : from.Length)];
            return ($"{made} OF {all} CHOICES MADE", big, below);
        }
    }
}
