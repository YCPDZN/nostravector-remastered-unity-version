using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Nostravector
{
    /// <summary>
    /// Who a resident is: temperament, something they love, how they talk, an old job and perhaps a catchphrase.
    /// Read from the player's own words; whatever the words leave open comes from their id, so it never changes by itself.
    /// </summary>
    public class Personality
    {
        static readonly (string name, Regex words)[] TraitWords = Read(
            "shy", @"shy|quiet|timid|introvert\w*|reserved|nervous|awkward", "bold", @"bold|confident|brave|fearless|outgoing|extrovert\w*|daring",
            "funny", @"funny|joker|jokes?|humou?r\w*|silly|goofy|playful|witty|comedian", "grumpy", @"grump\w*|grouch\w*|cranky|moody|irritable|cynical|miserable",
            "kind", @"kind|gentle|caring|sweet|warm|friendly|helpful|nice|compassionate", "sarcastic", @"sarcas\w*|snark\w*|deadpan|dry",
            "cheerful", @"cheer\w*|happy|bubbly|optimis\w*|sunny|energetic|upbeat|positive", "calm", @"calm|stoic|patient|chill|relaxed|zen|serene",
            "curious", @"curious|nerd\w*|geek\w*|scholar\w*|smart|clever|scientist|bookish|inquisitive", "dramatic", @"dramatic|theatrical|flamboyant|extra",
            "lazy", @"lazy|sleepy|slacker|tired", "charming", @"charming|charismatic|smooth|flirt\w*|romantic|affectionate",
            "proud", @"proud|arrogant|vain|cocky|smug|pompous", "loyal", @"loyal|devoted|faithful|protective");

        static readonly (string name, Regex words)[] LikeWords = Read(
            "mining", @"mine|mining|miner|rocks?|ores?|crystals?|digging", "building", @"build\w*|architect\w*|bases?|construct\w*|craft\w*",
            "exploring", @"explor\w*|wander\w*|travel\w*|adventur\w*|discover\w*", "trading", @"trad\w*|merchant|money|business|haggl\w*|bargain\w*",
            "fighting", @"fight\w*|combat|warrior|duel\w*|battle\w*|brawl\w*", "dancing", @"danc\w*|music|sing\w*|party|parties",
            "cooking", @"cook\w*|food|chef|baking|eat\w*", "flying", @"fly\w*|pilot\w*|ships?", "nature", @"nature|plants?|garden\w*|animals?|trees?");

        static readonly (string name, Regex words)[] StyleWords = Read(
            "formal", @"formal|polite|posh|proper|eloquent|refined", "casual", @"slang|casual|gamer|internet", "pirate", @"pirate\w*",
            "poetic", @"poet\w*|philosoph\w*|wise", "terse", @"few words|terse|blunt|curt", "loud", @"loud|shouts?|yells?|booming");

        static readonly Dictionary<Alignment, string[]> Temperaments = new Dictionary<Alignment, string[]>
        {
            [Alignment.Hero] = new[] { "kind", "cheerful", "loyal", "calm", "charming", "curious", "funny", "bold", "shy", "kind", "loyal" },
            [Alignment.Villain] = new[] { "grumpy", "proud", "sarcastic", "bold", "dramatic", "charming", "lazy", "proud", "sarcastic" },
            [Alignment.Neutral] = TraitWords.Select(t => t.name).ToArray()
        };
        static readonly (string, string)[] Clashes = { ("shy", "bold"), ("cheerful", "grumpy"), ("calm", "dramatic"), ("lazy", "bold"), ("shy", "proud"), ("shy", "dramatic") };
        static readonly (string id, string name)[] Jobs =
        {
            ("miner", "a miner"), ("pilot", "a freight pilot"), ("medic", "a medic"), ("soldier", "a soldier"), ("trader", "a trader"), ("cook", "a ship\u2019s cook"),
            ("scholar", "a teacher"), ("farmer", "a farmer"), ("smuggler", "a smuggler"), ("engineer", "an engineer"), ("pilgrim", "a pilgrim"), ("musician", "a musician")
        };
        static readonly string[] Catchphrases =
        {
            "by the stars", "steady on", "that\u2019s the spirit", "not today", "easy does it", "well, well", "mark my words", "onwards",
            "no regrets", "every day a new sky", "what a time to be alive", "slow and steady"
        };

        /// <summary>Things to tap when the player is stuck for words, by what they are about.</summary>
        public static readonly (string name, string[] ideas)[] IdeaGroups =
        {
            ("Nature", Nature.All.Where(k => k.idea.Length > 0).OrderBy(k => k.given).Select(k => k.idea).ToArray()),
            ("Temper", new[] { "shy", "bold", "funny", "grumpy", "kind", "sarcastic", "cheerful", "calm", "curious", "dramatic", "lazy", "charming", "proud" }),
            ("Habits", new[] { "loves mining", "loves exploring", "loves fighting", "loves dancing", "loves cooking", "formal", "casual", "talks like a pirate", "poetic", "few words", "loud" }),
            ("Sides", new[]
            {
                "loyal to Hawthorne", "hates xenos", "loves the Catharsis", "serves Lord Zark",
                "friendly with the HFOS", "admires the Grek Empire", "serves the Chompy Empire", "believes in Timpur", "loyal to the Erisian Empire", "follows Archamus"
            })
        };
        public static readonly string[] Ideas = IdeaGroups.SelectMany(g => g.ideas).ToArray();

        public readonly string[] traits, likes, styles;
        /// <summary>What they are before anything else, if they are anything of the kind (Nature.cs).</summary>
        public readonly string[] natures;
        public readonly string catchphrase, job, jobName;

        /// <param name="born">What they are without having been described that way.</param>
        public Personality(string id, Alignment alignment, string words, string born = null, WandererLook look = null)
        {
            float H(string key) => Residents.Hash($"{id}|{key}");
            T Pick<T>(IReadOnlyList<T> from, string key) => from[Math.Min((int)(H(key) * from.Count), from.Count - 1)];

            string text = (words ?? "").ToLowerInvariant();
            traits = Find(TraitWords, text);
            likes = Find(LikeWords, text);
            styles = Find(StyleWords, text);
            natures = born != null ? new[] { born } : Nature.Read(words, look);
            var quoted = Regex.Match(words ?? "", "[\"\u201c\u201d]([^\"\u201c\u201d]{2,60})[\"\u201c\u201d]");
            // Quotation marks with nothing but spaces or full stops between them say nothing.
            catchphrase = quoted.Success && quoted.Groups[1].Value.Trim(' ', '.', '!', '?').Length > 0 ? quoted.Groups[1].Value.Trim() : null;
            (job, jobName) = Pick(Jobs, "job");

            if (catchphrase == null && traits.Length == 0 && natures.Length == 0 && H("cq") < 0.4f) catchphrase = Pick(Catchphrases, "cq2");
            if (traits.Length == 0 && natures.Length == 0)
            {
                string first = Pick(Temperaments[alignment], "t1"), second = Pick(Temperaments[Alignment.Neutral], "t2");
                bool clash = first == second || Clashes.Any(c => c == (first, second) || c == (second, first));
                traits = H("t2n") < 0.45f && !clash ? new[] { first, second } : new[] { first };
            }
            if (likes.Length == 0) likes = new[] { Pick(LikeWords, "l1").name };
            if (text.Trim().Length == 0 && natures.Length == 0)
            {
                float s = H("st");
                string style = s < 0.06f ? "formal" : s < 0.09f ? "poetic" : s < 0.13f ? "terse" : s < 0.15f ? "loud" : s < 0.16f ? "pirate" : null;
                if (style != null) styles = new[] { style };
            }
        }

        public Personality(Resident r) : this(r.id, r.alignment, r.personality, Nature.Born(r), r.look) { }

        public bool Is(string trait) => Array.IndexOf(traits, trait) >= 0 || Array.IndexOf(natures, trait) >= 0;
        public bool Loves(string thing) => Array.IndexOf(likes, thing) >= 0;
        public bool Talks(string style) => Array.IndexOf(styles, style) >= 0;

        /// <summary>One sentence for the menu.</summary>
        public string Summary
        {
            get
            {
                var manner = natures.Select(n => Nature.Get(n).called).Concat(traits.Where(t => Array.IndexOf(natures, t) < 0)).Concat(styles.Select(s => s == "pirate" ? "talks like a pirate" : s == "terse" ? "a person of few words" : s));
                string text = $"{string.Join(", ", manner)}. Loves {string.Join(", ", likes)}. Used to be {jobName}.";
                if (catchphrase != null) text += $" Says \u201c{catchphrase}\u201d.";
                return char.ToUpperInvariant(text[0]) + text.Substring(1);
            }
        }

        static (string, Regex)[] Read(params string[] pairs)
        {
            var list = new (string, Regex)[pairs.Length / 2];
            for (int i = 0; i < list.Length; i++) list[i] = (pairs[i * 2], new Regex($@"\b(?:{pairs[i * 2 + 1]})\b"));
            return list;
        }

        static string[] Find((string name, Regex words)[] list, string text) => list.Where(e => e.words.IsMatch(text)).Select(e => e.name).ToArray();
    }
}
