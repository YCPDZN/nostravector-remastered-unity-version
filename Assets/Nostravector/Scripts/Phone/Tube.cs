using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>A comment under a video.</summary>
    [Serializable]
    public class Remark
    {
        public string who = "", kind = "fan", words = "";
        [NonSerialized] public int index;
        [NonSerialized] public Answer answer;
        [NonSerialized] public bool mine;
    }

    /// <summary>Somebody else in a film that is shot on a set.</summary>
    [Serializable]
    public class Extra
    {
        public string name = "";
        /// <summary>Which people they are of. Empty for somebody the player knows, who comes in person.</summary>
        public string species = "";
        /// <summary>They only ever wave, and nobody asks them.</summary>
        public bool waves;
    }

    /// <summary>A video as it is watched, whoever made it.</summary>
    [Serializable]
    public class Film
    {
        public string id = "", channel = "", title = "", scene = "talk", land = "ice";
        public double views;
        public string[] captions = Array.Empty<string>();
        public Remark[] remarks = Array.Empty<Remark>();
        /// <summary>Who else is in it, and what hangs on the line: fish, giant, boot, crown or nothing.</summary>
        public Extra[] guests = Array.Empty<Extra>();
        public string prize = "fish";

        /// <summary>The leader who plays in it as themselves. Empty for everybody else's.</summary>
        [NonSerialized] public string star = "";
        [NonSerialized] public DateTime at;
        /// <summary>Set for a video of the player's own.</summary>
        [NonSerialized] public Clip clip;
        [NonSerialized] public Color suit, second;
        /// <summary>Which wanderer or resident made it. Null for the regular channels.</summary>
        [NonSerialized] public string maker;
        /// <summary>Who is in it with whoever made it. Empty for nobody.</summary>
        [NonSerialized] public string with = "";

        /// <summary>Seconds that one of its lines stays.</summary>
        public static float Stay(string line) => Mathf.Clamp(1.5f + line.Length * 0.052f, 2.2f, 6f);
        public float Length => captions.Sum(Stay);
    }

    /// <summary>A leader with a channel of their own.</summary>
    [Serializable]
    public class Leader
    {
        /// <summary>Also the name of their file in Resources/Stars.</summary>
        public string id = "", channel = "", about = "", suit = "#808080", second = "#c0c0c0";
        public double subscribers;
        public Film[] films = Array.Empty<Film>();
        [NonSerialized] public Color colour;
    }

    /// <summary>What a video can be about.</summary>
    [Serializable]
    public class FilmKind
    {
        public string id = "", name = "", about = "", scene = "";
        public string[] titles = Array.Empty<string>(), bait = Array.Empty<string>(), captions = Array.Empty<string>();
    }

    /// <summary>
    /// NostraTube: the videos of the regular channels, those of the residents, and the player's own channel with its fans, trolls and
    /// haters. The leaders of the galaxy have channels as well. The videos and every comment are in Resources/TubeLines.json, and those
    /// of the leaders in Resources/TubeLeaders.json. How often something was watched, who subscribed and which
    /// comments have come in follow from the clock, so a video goes on spreading while the game is closed.
    /// </summary>
    public class Tube
    {
        [Serializable] class Set { public string key = ""; public string[] lines = Array.Empty<string>(); }
        [Serializable] class Heads { public Leader[] leaders = Array.Empty<Leader>(); }
        [Serializable] class Pack { public Film[] films = Array.Empty<Film>(); public FilmKind[] kinds = Array.Empty<FilmKind>(); public string[] names = Array.Empty<string>(); public Set[] sets = Array.Empty<Set>(); }

        /// <summary>He has seen all of them, and he was not impressed.</summary>
        public const string Nigel = "Nigel_Unimpressed";
        /// <summary>Kind words until he starts to waver, and until he gives in.</summary>
        public const int Softens = 3, Yields = 6;
        const int MostClips = 40, MostRemarks = 40, Listed = 9, FromResidents = 3, FromLeaders = 3;
        /// <summary>Minutes until most people have seen a video, minutes before the battery lets them film again, and minutes that the front page stays the same.</summary>
        const double Spread = 22, Rest = 2, Slot = 20;

        /// <summary>Subscribers, what it is called, and what comes in the parcel.</summary>
        public static readonly (int subscribers, string name, (string item, int count)[] parcel)[] Awards =
        {
            (100, "Bronze Penguin", new[] { ("cloth", 6), ("coal", 10), ("wood", 10) }),
            (1000, "Silver Penguin", new[] { ("plate", 8), ("crystal", 6) }),
            (10000, "Golden Penguin", new[] { ("gold", 8), ("diamond", 3) }),
            (100000, "Diamond Penguin", new[] { ("sunstone", 6), ("lunar", 4) })
        };

        static readonly Color[] Suits = { Items.Hex(0xD9A13A), Items.Hex(0x4FA3D9), Items.Hex(0xC4574B), Items.Hex(0x6DB57A), Items.Hex(0x9A78C8), Items.Hex(0xD9D4C8), Items.Hex(0xE08A4E), Items.Hex(0x5BC0B8) };

        readonly Channel own;
        readonly IReadOnlyList<Resident> residents;
        readonly Dictionary<string, string[]> sets;
        readonly Film[] films;
        readonly string[] names;
        readonly string name;
        readonly Color suit;
        /// <summary>The last few places a resident has been to.</summary>
        public Func<Resident, DateTime, string> Travelled;

        public FilmKind[] Kinds { get; }
        /// <summary>Those who rule, and still find the time to upload.</summary>
        public Leader[] Leaders { get; }
        /// <summary>What the player's channel is called.</summary>
        public string Name => name;
        public Channel Own => own;
        public Color Suit => suit;

        public Tube(string json, string heads, Channel own, string name, Color suit, IReadOnlyList<Resident> residents)
        {
            var pack = JsonUtility.FromJson<Pack>(json);
            films = pack.films; Kinds = pack.kinds; names = pack.names;
            sets = pack.sets.ToDictionary(s => s.key, s => s.lines);
            this.own = own; this.name = name; this.suit = suit; this.residents = residents;
            foreach (var f in films)
            {
                f.suit = SuitOf(f.channel);
                f.second = SuitOf(f.channel, "second");
                f.at = default;
            }
            Leaders = JsonUtility.FromJson<Heads>(heads).leaders;
            foreach (var l in Leaders)
            {
                ColorUtility.TryParseHtmlString(l.suit, out l.colour);
                ColorUtility.TryParseHtmlString(l.second, out var second);
                foreach (var f in l.films) { f.star = l.id; f.channel = l.channel; f.suit = l.colour; f.second = second; }
            }
        }

        public Leader LeaderOf(string channel) => Array.Find(Leaders, l => l.channel == channel);
        /// <summary>The colour of whoever has this name: a leader keeps theirs under other people's videos too.</summary>
        public Color? ColourOf(string who) => LeaderOf(who)?.colour;

        /// <summary>Everything on the channel of a leader, the newest first.</summary>
        public List<Film> By(Leader l, DateTime utc) { foreach (var f in l.films) Aged(f, utc); return l.films.OrderByDescending(f => f.at).ToList(); }
        static void Aged(Film f, DateTime utc) => f.at = utc.AddHours(-(3.0 + H(f.id, "age") * H(f.id, "age") * 9000.0));

        /// <summary>Every video of a channel somebody else has. Residents have none, for theirs come and go.</summary>
        public List<Film> On(string channel, DateTime utc)
        {
            if (LeaderOf(channel) is Leader l) return By(l, utc);
            var all = films.Where(f => f.channel == channel).ToList();
            foreach (var f in all) Aged(f, utc);
            return all;
        }

        /// <summary>How many follow somebody else's channel.</summary>
        public double Followers(string channel) => (LeaderOf(channel)?.subscribers ?? films.Where(f => f.channel == channel).Sum(f => f.views) * 0.11) + (Follows(channel) ? 1 : 0);

        // ------------------------------------------------------------ chance that always falls the same way

        /// <summary>What differs has to come first: the last letters of a text hardly change its hash.</summary>
        static float H(string first, string key) => Residents.Hash($"{first}|{key}|nostratube");
        static T Pick<T>(IReadOnlyList<T> from, float at) => from[Math.Min((int)(at * from.Count), from.Count - 1)];
        static Color SuitOf(string who, string key = "suit") => Pick(Suits, H(who, key));
        string[] Lines(string key) => sets.TryGetValue(key, out var lines) ? lines : Array.Empty<string>();
        public string Any(string key) { var lines = Lines(key); return lines.Length == 0 ? "" : lines[Random.Range(0, lines.Length)]; }

        static string Filled(string line, string who, string with, string place) => line.Replace("{name}", who).Replace("{channel}", who).Replace("{with}", with).Replace("{place}", place);
        public static string Opened(string line) => line.Length == 0 ? line : char.ToUpperInvariant(line[0]) + line.Substring(1);

        // ------------------------------------------------------------ the front page

        /// <summary>What is on now. Channels the player follows come first, and every so often all of it changes.</summary>
        public List<Film> Page(DateTime utc)
        {
            string slot = ((long)(utc.Ticks / (double)TimeSpan.TicksPerMinute / Slot)).ToString();
            var chosen = films.OrderBy(f => H($"{slot}.{f.id}", "page") - (own.following.Contains(f.channel) ? 0.45f : 0f)).Take(Listed).ToList();
            foreach (var f in chosen) Aged(f, utc);
            // No two of the same leader at once.
            var heads = Leaders.OrderBy(l => H($"{slot}.{l.id}", "page") - (own.following.Contains(l.channel) ? 0.45f : 0f)).Take(FromLeaders).ToList();
            for (int i = 0; i < heads.Count; i++) { var f = Pick(heads[i].films, H($"{slot}.{heads[i].id}", "film")); Aged(f, utc); chosen.Insert(Math.Min(i * 4, chosen.Count), f); }
            // Residents have channels as well, and a phone.
            var people = residents.Where(r => Residents.Away(r, utc).TotalMinutes > 10).OrderBy(r => H($"{slot}.{r.id}", "page")).Take(FromResidents).ToList();
            for (int i = 0; i < people.Count; i++) chosen.Insert(Math.Min(1 + i * 3, chosen.Count), By(people[i], slot, utc));
            return chosen;
        }

        Film By(Resident r, string slot, DateTime utc)
        {
            string id = $"{slot}.{r.id}", who = Speech.Name(r.look.callsign), place = Travelled?.Invoke(r, utc) ?? Residents.Antarctica;
            var kind = Pick(Kinds, H(id, "kind"));
            var other = residents.Count > 1 ? Pick(residents.Where(o => o != r).ToList(), H(id, "with")) : null;
            string with = other != null ? Speech.Name(other.look.callsign) : "my camera";
            string title = Pick(H(id, "bait") < 0.4f ? kind.bait : kind.titles, H(id, "title"));
            var remarks = new List<Remark>();
            for (int i = 0; i < 4; i++)
            {
                float h = H($"{i}.{id}", "sort");
                string sort = h < 0.45f ? "fan" : h < 0.7f ? "troll" : h < 0.92f ? "hater" : "bot";
                remarks.Add(new Remark { index = i, kind = sort, who = Pick(names, H($"{i}.{id}", "who")), words = Filled(Pick(Lines("remark." + sort), H($"{i}.{id}", "words")), who, with, place) });
            }
            return new Film
            {
                id = id, maker = r.id, with = other != null ? with : "", guests = Beside(kind.scene, other != null ? with : ""), channel = who, title = Opened(Filled(title, who, with, place)), scene = kind.scene, land = LandOf(place), suit = SuitOf(r.id), second = SuitOf(r.id, "second"),
                captions = kind.captions.Select(c => Opened(Filled(c, who, with, place))).ToArray(), remarks = remarks.ToArray(),
                views = 40 + 3000 * Math.Pow(H(id, "views"), 4) + Residents.Level(r, utc) * 9, at = utc.AddMinutes(-5 - 50 * H(id, "age"))
            };
        }

        /// <summary>What the player's camera sees while they film.</summary>
        public Film Shooting(FilmKind kind, string with, string place, Color second) => new Film
        {
            id = "camera", maker = "you", with = with, guests = Beside(kind.scene, with), channel = name, scene = kind.scene, land = LandOf(place), suit = suit, second = second,
            captions = kind.captions.Select(c => Opened(Filled(c, name, with.Length > 0 ? with : "my camera", place))).ToArray()
        };

        /// <summary>Who stands beside the star of a film: whoever they brought. A kitchen that is inspected always has a cook.</summary>
        public static Extra[] Beside(string scene, string with) => with.Length > 0 ? new[] { new Extra { name = with } } : scene == "inspection" ? new[] { new Extra { name = "Cook", species = "Human" } } : Array.Empty<Extra>();

        /// <summary>Which of the four backdrops suits a place.</summary>
        public static string LandOf(string place)
        {
            bool In(params string[] those) => those.Any(t => place.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            if (In("Antarctica", "Pole", "Greenland", "Alps", "Everest", "Himalaya", "Alaska", "Siberia", "Sami", "Baikal", "Kilimanjaro", "Rock", "Timberline", "Ferry", "Station")) return "ice";
            if (In("Sahara", "Gobi", "Giza", "Petra", "Uluru", "Outback", "Atacama", "Kalahari", "Arabia", "Grand Canyon", "Oasis", "Great Pyramid")) return "desert";
            if (In("London", "Paris", "Kingston", "Beijing", "Harbin", "New York", "Los Angeles", "Tokyo", "Colosseum", "Rio", "Taj", "Harbour", "Terminal")) return "city";
            return "green";
        }

        // ------------------------------------------------------------ liking, following, writing underneath

        public bool Liked(Film f) => own.liked.Contains(f.id);
        public bool Disliked(Film f) => own.disliked.Contains(f.id);

        public void Vote(Film f, bool good)
        {
            var (to, from) = good ? (own.liked, own.disliked) : (own.disliked, own.liked);
            from.Remove(f.id);
            if (!to.Remove(f.id)) to.Add(f.id);
            if (to.Count > 200) to.RemoveAt(0);
        }

        public bool Follows(string channel) => own.following.Contains(channel);
        public void Follow(string channel) { if (!own.following.Remove(channel)) own.following.Add(channel); }

        static readonly string[] Rude = { "hate", "worst", "bad", "stupid", "boring", "ugly", "refund", "0/10", "terrible", "awful", "rubbish", "fake", "stop", "cringe", "better" };
        static readonly string[] Nice = { "love", "great", "best", "good", "nice", "amazing", "funny", "laugh", "thank", "brilliant", "cool", "wow", "haha", "lol", "protect" };

        /// <summary>The player writes under somebody else's video. It takes a moment until somebody has something to say about that.</summary>
        public Remarked Write(Film f, string words, DateTime utc)
        {
            string low = words.ToLowerInvariant();
            string mood = Rude.Any(low.Contains) ? "answer.rude" : Nice.Any(low.Contains) ? "answer.nice" : "answer.other";
            var r = new Remarked { film = f.id, words = words, who = names[Random.Range(0, names.Length)], back = Any(mood), at = utc.AddSeconds(Random.Range(3f, 7f)).Ticks };
            own.remarks.Add(r);
            if (own.remarks.Count > MostRemarks) own.remarks.RemoveAt(0);
            return r;
        }

        public IEnumerable<Remarked> Written(Film f) => own.remarks.Where(r => r.film == f.id);
        public string Quick(string mood) => Any("quick." + mood);

        // ------------------------------------------------------------ the player's channel

        /// <summary>Minutes until the camera is charged, or 0.</summary>
        public double Charging(DateTime utc)
        {
            if (own.clips.Count == 0) return 0;
            return Math.Max(0, Rest - (utc - new DateTime(own.clips.Max(c => c.at), DateTimeKind.Utc)).TotalMinutes);
        }

        public FilmKind Kind(string id) => Array.Find(Kinds, k => k.id == id) ?? Kinds[0];

        /// <summary>A title nobody has to think up.</summary>
        public string Idea(FilmKind kind, bool bait, string with, string place, string not = null)
        {
            var options = (bait ? kind.bait : kind.titles).Select(t => Opened(Filled(t, name, with, place))).Where(t => t != not).ToList();
            return options[Random.Range(0, options.Count)];
        }

        /// <param name="spot">Where it was filmed, for whether anybody has filmed there before.</param>
        public Clip Post(FilmKind kind, string title, bool bait, string with, string place, string spot, float quality, DateTime utc)
        {
            double subscribers = Subscribers(utc);
            float luck = Random.Range(0.65f, 1.5f);
            // The same thing three times running is a rut.
            foreach (var c in own.clips.Skip(Math.Max(0, own.clips.Count - 3))) if (c.kind == kind.id) luck *= 0.65f;
            bool fresh = !own.places.Contains(spot);
            if (fresh) { own.places.Add(spot); luck *= 1.5f; }
            if (with.Length > 0) luck *= 1.15f;
            if (bait) luck *= 1.7f;
            bool viral = own.clips.Count > 0 && Random.value < 0.04f + 0.08f * quality;
            if (viral) luck *= Random.Range(6f, 14f);
            var clip = new Clip
            {
                id = Person.NewId(), kind = kind.id, title = title, place = place, with = with, land = LandOf(place), bait = bait, quality = quality, viral = viral, at = utc.Ticks, nigel = own.nigel,
                reach = (float)((140.0 + 0.7 * subscribers + 25.0 * Math.Sqrt(subscribers)) * (0.35 + 1.4 * quality) * luck),
                hate = Mathf.Clamp01(0.16f + (bait ? 0.22f : 0f) + (1f - quality) * 0.26f + Mathf.Min((float)subscribers / 40000f, 0.1f))
            };
            own.clips.Add(clip);
            if (own.clips.Count > MostClips) { own.kept += Won(own.clips[0], utc); own.clips.RemoveAt(0); }
            return clip;
        }

        /// <summary>Those who came because of it stay away again.</summary>
        public void Remove(Clip clip) => own.clips.Remove(clip);

        static double Spreads(Clip c, DateTime utc)
        {
            double minutes = Math.Max(0, (utc.Ticks - c.at) / (double)TimeSpan.TicksPerMinute);
            return 1.0 - Math.Exp(-minutes / (c.viral ? Spread * 2.0 : Spread));
        }

        public static long Views(Clip c, DateTime utc) => (long)(c.reach * (1f + c.boost) * Spreads(c, utc));
        public static long Likes(Clip c, DateTime utc) => (long)(Views(c, utc) * (0.05 + 0.10 * c.quality) * (1f - c.hate * 0.6f));
        public static long Dislikes(Clip c, DateTime utc) => (long)(Views(c, utc) * 0.07 * (c.hate + c.boost * 0.5f));
        /// <summary>Subscribers it brought.</summary>
        public static int Won(Clip c, DateTime utc) => (int)(Views(c, utc) * (0.035 + 0.075 * c.quality) * (c.bait ? 0.6 : 1.0)) + c.bonus;

        public int Subscribers(DateTime utc) => Math.Max(0, own.kept + own.clips.Sum(c => Won(c, utc)));
        public long Watched(DateTime utc) => own.clips.Sum(c => Views(c, utc));

        public Film Of(Clip c)
        {
            var kind = Kind(c.kind);
            string with = c.with.Length > 0 ? c.with : "my camera";
            return new Film
            {
                id = c.id, clip = c, maker = "you", with = c.with, guests = Beside(kind.scene, c.with), channel = name, title = c.title, scene = kind.scene, land = c.land, suit = suit, second = SuitOf(with), at = new DateTime(c.at, DateTimeKind.Utc),
                captions = kind.captions.Select(l => Opened(Filled(l, name, with, c.place))).ToArray()
            };
        }

        // ------------------------------------------------------------ fans, trolls and haters

        public static int Comments(Clip c, DateTime utc) => Mathf.Clamp((int)(2.2 * Math.Log(1.0 + Views(c, utc) / 12.0)), 0, 18);
        /// <summary>Comments nobody has read yet, on all of the player's videos.</summary>
        public int News(DateTime utc) => own.clips.Sum(c => Math.Max(0, Comments(c, utc) - c.seen));

        /// <summary>What has been written under one of the player's videos so far, the oldest first.</summary>
        public List<Remark> Under(Clip c, DateTime utc)
        {
            var list = new List<Remark>();
            int count = Comments(c, utc), his = 1 + (int)(H(c.id, "nigel") * 2.99f);
            // Only those who lived here when it came out, so that a comment never changes who wrote it.
            var neighbours = residents.Where(r => r.sentAtUtcTicks < c.at).ToList();
            for (int i = 0; i < count; i++)
            {
                var answer = c.answers.Find(a => a.index == i);
                string key = $"{i}.{c.id}", sort, who, line;
                float h = H(key, "sort");
                if (i == his)
                {
                    sort = "nigel"; who = Nigel;
                    line = Pick(Lines(c.nigel >= Yields ? "nigel.fan" : c.nigel >= Softens ? "nigel.soft" : "nigel.hate"), H(key, "words"));
                }
                else
                {
                    sort = h < c.hate * 0.45f ? "troll" : h < c.hate ? "hater" : h > 0.95f ? "bot" : "fan";
                    who = Pick(names, H(key, "who"));
                    string about = "remark." + sort;
                    if (sort == "fan" && neighbours.Count > 0 && h > 0.80f) { about = "remark.resident"; who = Speech.Name(Pick(neighbours, H(key, "who")).look.callsign); }
                    else if (sort == "fan" && H(key, "about") < 0.28f) about = "remark." + c.kind;
                    else if (c.bait && sort != "bot" && sort != "fan" && H(key, "about") < 0.35f) about = "remark.bait";
                    line = Pick(Lines(about), H(key, "words"));
                }
                line = Filled(line, name, c.with, c.place);
                // The same words twice under one video would give them away.
                if (list.Exists(r => r.words == line)) { var more = Lines("remark." + (sort == "nigel" ? "hater" : sort)); line = Filled(Array.Find(more, m => !list.Exists(r => r.words == Filled(m, name, c.with, c.place))) ?? line, name, c.with, c.place); }
                list.Add(new Remark { index = i, kind = sort, who = who, words = line, answer = answer });
            }
            return list;
        }

        /// <summary>What can be answered to somebody.</summary>
        public static Reply[] Options(string kind) => kind == "fan" ? new[] { Reply.Thanks } : new[] { Reply.Kind, Reply.Clap, Reply.Hide };

        /// <summary>
        /// The player answers. A kind word may win a hater over, and nobody has ever tried one on Nigel. Clapping back makes a show of
        /// it: more people come to watch, and more of them are angry.
        /// </summary>
        public Answer Respond(Clip c, Remark r, Reply how, DateTime utc)
        {
            var answer = new Answer { index = r.index, how = how, at = utc.AddSeconds(Random.Range(2.5f, 5f)).Ticks };
            bool his = r.kind == "nigel", friendly = his && c.nigel >= Yields;
            switch (how)
            {
                case Reply.Kind:
                    answer.said = Any("mine.kind");
                    answer.back = friendly ? Any("back.thanks") : Any("back.kind." + r.kind);
                    if (his) { own.nigel = Math.Min(own.nigel + 1, 9); c.bonus++; }
                    else if (r.kind == "hater" && Random.value < 0.6f) c.bonus += 2;
                    break;
                case Reply.Clap:
                    answer.said = Any("mine.clap");
                    answer.back = Any("back.clap." + r.kind);
                    c.boost = Mathf.Min(c.boost + 0.06f, 0.4f);
                    if (his) own.nigel = Math.Max(own.nigel - 1, 0);
                    break;
                case Reply.Thanks:
                    answer.said = Any("mine.thanks");
                    answer.back = Any("back.thanks");
                    c.bonus++;
                    break;
            }
            answer.said = Filled(answer.said, name, c.with, c.place);
            answer.back = Filled(answer.back, name, c.with, c.place);
            c.answers.Add(answer);
            r.answer = answer;
            return answer;
        }

        /// <summary>A prize the player has earned since they last looked, or null.</summary>
        public (int subscribers, string name, (string item, int count)[] parcel)? Award(DateTime utc)
        {
            if (own.awards >= Awards.Length || Subscribers(utc) < Awards[own.awards].subscribers) return null;
            return Awards[own.awards++];
        }

        // ------------------------------------------------------------ in words

        /// <summary>"4.1M", "880K", "312".</summary>
        public static string Short(double number)
        {
            var c = System.Globalization.CultureInfo.InvariantCulture;
            if (number >= 1e6) return (Math.Floor(number / 1e5) / 10.0).ToString(number < 1e7 ? "0.#" : "0", c) + "M";
            if (number >= 1e3) return (Math.Floor(number / 1e2) / 10.0).ToString(number < 1e4 ? "0.#" : "0", c) + "K";
            return ((long)number).ToString(c);
        }

        public static string Count(double number, string one, string many) => $"{Short(number)} {(number >= 1 && number < 2 ? one : many)}";

        public static string Ago(DateTime at, DateTime utc)
        {
            double minutes = (utc - at).TotalMinutes;
            string Say(double n, string unit) => $"{(int)n} {unit}{((int)n == 1 ? "" : "s")} ago";
            return minutes < 1 ? "just now" : minutes < 60 ? Say(minutes, "minute") : minutes < 1440 ? Say(minutes / 60, "hour") : minutes < 10080 ? Say(minutes / 1440, "day")
                : minutes < 43800 ? Say(minutes / 10080, "week") : minutes < 525600 ? Say(minutes / 43800, "month") : Say(minutes / 525600, "year");
        }
    }
}
