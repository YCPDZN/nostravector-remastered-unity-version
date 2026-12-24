using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>Somebody in the player's phone.</summary>
    public class Contact
    {
        public enum Kind { Companion, Resident, Friend, Service }
        public Kind kind;
        public string id, name;
        /// <summary>One line under the name: where they are, or what they do.</summary>
        public string about = "";
        public Color colour = Palette.Silver;
        /// <summary>For residents and friends.</summary>
        public Resident who;
        public Personality mind;
        /// <summary>For companions.</summary>
        public Companion mate;
        /// <summary>Only what was said before can still be read.</summary>
        public bool gone;
    }

    /// <summary>
    /// What people text. The player writes whatever they like; this finds out what it was about and picks a line that suits whoever
    /// answers, from Resources/PhoneLines.json. Residents and friends sound like themselves, because their temperament and way of
    /// talking go through Speech like everything else they say. Companions have lines of their own under their id.
    /// </summary>
    public class Texting : Speech
    {
        /// <summary>What a message can be about. The first that fits counts, so the narrow ones come before the wide ones.</summary>
        static readonly (string about, Regex words)[] Subjects = Read(
            "insult", @"stupid|idiots?|hate (you|u)|shut up|ugly|losers?|you (stink|suck|smell)|annoying|boring|worst|useless|coward|rubbish",
            "sorry", @"sorry|apolog\w*|forgive me|my fault|my bad",
            "lease", @"rent|landlord|landlady|tenants?|lease|evict\w*",
            "love", @"love (you|u|ya)|like you|miss(ed)? (you|u)|best friend|you.?re (the best|great|amazing|lovely|awesome|my favou?rite)|proud of you|hugs?",
            "thanks", @"thanks?|thank you|thx|ty|cheers",
            "build", @"(help|hand|assist)\b.*\b(build\w*|house|home|hut|roof|walls?)|(build|finish|fix|repair)\b.*\b(house|home|hut|roof|walls?)|(lend|give) me a hand|i (need|could use) a hand|(tp|teleport|beam)( over)?( here| to me)?|come (over )?and (help|build)|help me out here",
            "joke", @"jokes?|funny|make me laugh|laugh|haha\w*|lol|lmao",
            "video", @"videos?|channel|nostra ?tube|subscrib\w*|stream|views|viral|film|record\w*",
            "meet", @"meet( up)?|come over|hang ?out|visit|join me|see you soon|where can i find you",
            "where", @"where|whereabouts|location",
            "friends", @"your friends|who.*friends?|friends with",
            "who", @"who (is|are|r) (this|you|u)|who.?s this|new phone|your name",
            "how", @"how (are|r|is|was|have)( you| u| things| it)?.*|how.?s it going|(are )?you (ok|okay|all ?right)|what.?s wrong|feeling",
            "doing", @"what.*(doing|up to)|what.?s up|whats up|wyd|sup|busy|plans?|news",
            "help", @"help|emergency|lost|trouble|sos|stuck|danger|advice",
            "food", @"food|eat\w*|hungry|dinner|lunch|breakfast|soup|snacks?|cook\w*|biscuits?",
            "weather", @"weather|cold|snow\w*|storm|blizzard|freezing|warm|sky",
            "bye", @"bye|goodbye|good ?night|night|see (you|ya)|later|gtg|farewell",
            "hello", @"hi+|hello+|hey+|yo|greetings|good (morning|evening|afternoon|day)|morning|howdy|ahoy",
            "yes", @"yes|yeah|yep|yup|ok|okay|sure|of course|deal|great|cool|nice",
            "no", @"no|nope|nah|never|not really");

        static readonly (Order order, Regex words)[] Told =
        {
            (Order.Build, Word(@"build\b.*\b(house|hut|shelter|roof|home|something)|put up a (house|hut|shelter|roof)")),
            (Order.Base, Word(@"(back|go|return|head|wait|meet me)\b.*\b(base|station|camp|home)")),
            (Order.Mine, Word(@"(go|start|keep|please) (and )?(mine|mining|dig|digging)|^(mine|dig)|(mine|dig) (for )?(me|some|us|here|ore|stone|coal|wood)|get (me |us )?(some )?(ore|stone|coal|wood|iron)")),
            (Order.Explore, Word(@"(go|start|please) (and )?(explore|exploring|scout|scouting)|^(explore|scout)|(look|scout) (around|ahead)")),
            (Order.Wander, Word(@"^wander|wander (around|about)|stretch your legs|take a (walk|break)|stay (around )?here")),
            (Order.Follow, Word(@"follow( me| us)?|come (here|back|with me|to me|along|on)|to me|stay (close|with me)|on me|with me"))
        };
        static readonly Regex Not = Word(@"don.?t|do not|never|stop|not to");

        readonly string callsign;

        public Texting(string residents, string phone, string callsign) : base(residents, callsign, "Earth", phone) => this.callsign = callsign;

        static Regex Word(string words) => new Regex(words.StartsWith("^") ? words : $@"\b(?:{words})\b", RegexOptions.IgnoreCase);
        static (string, Regex)[] Read(params string[] pairs)
        {
            var list = new (string, Regex)[pairs.Length / 2];
            for (int i = 0; i < list.Length; i++) list[i] = (pairs[i * 2], Word(pairs[i * 2 + 1]));
            return list;
        }

        /// <summary>What a message is about, or "other".</summary>
        public static string Subject(string words)
        {
            words = Plain(words);
            foreach (var (about, those) in Subjects) if (those.IsMatch(words)) return about;
            return "other";
        }

        /// <summary>Whether a message tells a companion to do something.</summary>
        public static Order? OrderIn(string words)
        {
            words = Plain(words);
            if (Not.IsMatch(words)) return null;
            // "Where did you come back from?" is a question and not an order.
            if (Regex.IsMatch(words, @"^(where|who|why|when|how|what|did|do|does|have|has|are|is|was|were)\b", RegexOptions.IgnoreCase)) return null;
            foreach (var (order, those) in Told) if (those.IsMatch(words)) return order;
            return null;
        }

        static string Plain(string words) => words.Replace('\u2019', '\'').Trim();

        // ------------------------------------------------------------ residents and friends

        /// <summary>An answer from somebody with a temperament.</summary>
        /// <param name="where">Where they are, in words: "By the lantern in Antarctica".</param>
        /// <param name="trip">They are travelling.</param>
        public string From(Contact c, string about, string where, bool trip)
        {
            if (about == "doing") return trip ? Placed("text.doing.trip", where, c) : Say("doing", c.who, c.mind);
            // A cook would rather talk about cooking.
            return Placed("text." + about, where, c) ?? Say("text.other", c.who, c.mind);
        }

        /// <summary>Puts "By the lantern" where a line has {where}. In the middle of a sentence it begins small.</summary>
        public string Placed(string kind, string where, Contact c)
        {
            string line = kind == "text.doing.trip" ? Finish(Pick(kind), c.who, c.mind) : Say(kind, c.who, c.mind);
            return line == null ? null : Fill(line, "where", where);
        }

        protected override string Unknown(string key) => key == "where" || key == "title" || key == "met" ? "{" + key + "}" : "";

        /// <summary>Sets a place or a title into a line that has a gap for it.</summary>
        public static string Fill(string line, string gap, string words)
        {
            string hole = "{" + gap + "}";
            foreach (string found in new[] { hole, hole.ToUpperInvariant() })
                for (int at = line.IndexOf(found, StringComparison.Ordinal); at >= 0; at = line.IndexOf(found, at + words.Length, StringComparison.Ordinal))
                {
                    string before = line.Substring(0, at).TrimEnd();
                    bool opens = before.Length == 0 || ".!?:".IndexOf(before[before.Length - 1]) >= 0;
                    string own = gap != "where" || words.Length == 0 ? words : (opens ? char.ToUpperInvariant(words[0]) : char.ToLowerInvariant(words[0])) + words.Substring(1);
                    line = line.Substring(0, at) + own + line.Substring(at + found.Length);
                }
            return line;
        }

        // ------------------------------------------------------------ everybody else

        /// <summary>A line of a companion or the network. Whoever has none of their own about this says something that always fits.</summary>
        public string Line(string id, string about)
        {
            string own = Pick($"{id}.{about}") ?? (id != "service" ? Pick("mate." + about) : null) ?? Pick(id + ".other") ?? Pick("mate.other");
            return own.Replace("{player}", Name(callsign));
        }

        public bool Has(string id, string about) => sets.ContainsKey($"{id}.{about}");
        public IReadOnlyList<string> All(string key) => sets.TryGetValue(key, out var lines) ? lines : Array.Empty<string>();

        /// <summary>Seconds somebody takes to read a message and type this.</summary>
        public static float Seconds(string line) => 1.2f + Mathf.Min(line.Length * 0.035f, 4f) + Random.Range(0f, 1.6f);
    }
}
