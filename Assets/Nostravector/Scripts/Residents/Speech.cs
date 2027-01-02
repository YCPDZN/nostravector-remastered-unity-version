using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// What residents say. The lines are the browser game's (Resources/ResidentLines.json); this picks one that suits the
    /// speaker, fills in the names and puts their own way of talking on top. Text only: residents have no voices.
    /// </summary>
    public class Speech
    {
        [Serializable] class Set { public string key; public string[] lines; }
        [Serializable] class Exchange { public string kind, first, second; }
        [Serializable] class Pack { public Set[] sets; public Exchange[] pairs; }

        static readonly string[] Finds = { "ice", "stone", "scrap metal", "frost crystal" };
        static readonly string[] Elsewhere = { "Malana", "Aridaxx", "Eris", "Mars", "the Moon" };

        protected readonly Dictionary<string, string[]> sets;
        readonly ILookup<string, Exchange> pairs;
        readonly string player;
        /// <summary>Where the conversation takes place: Antarctica, or wherever they met.</summary>
        public string place;

        /// <param name="more">More lines in the same form. Where both have talks for two, these are taken.</param>
        public Speech(string json, string player, string place, string more = null)
        {
            var pack = JsonUtility.FromJson<Pack>(json);
            sets = pack.sets.ToDictionary(s => s.key, s => s.lines);
            var both = pack.pairs;
            if (more != null)
            {
                var own = JsonUtility.FromJson<Pack>(more);
                foreach (var s in own.sets) sets[s.key] = s.lines;
                both = own.pairs.Concat(both.Where(p => own.pairs.All(o => o.kind != p.kind))).ToArray();
            }
            pairs = both.ToLookup(p => p.kind);
            this.player = player;
            this.place = place;
        }

        /// <summary>More lines in the same form. A set that is there already is replaced.</summary>
        protected void Add(string json) { foreach (var s in JsonUtility.FromJson<Pack>(json).sets) sets[s.key] = s.lines; }

        /// <summary>A line that names a place: "I have been to {where}."</summary>
        public string Of(string kind, string where, Resident who, Personality mind, string other = null)
        {
            string line = Say(kind, who, mind, other)?.Replace("[where]", where).Replace("[WHERE]", where.ToUpperInvariant());
            return string.IsNullOrEmpty(line) ? line : char.ToUpperInvariant(line[0]) + line.Substring(1);
        }

        /// <summary>A line of one kind, such as greet, bye or doing: by temperament, then alignment, then whatever suits anybody.</summary>
        public virtual string Say(string kind, Resident who, Personality mind, string other = null)
        {
            if (Nature.Line(kind, who, mind) is string theirs) return Finish(theirs, who, mind, other, true);
            var own = mind.traits.Concat(mind.likes).Where(k => sets.ContainsKey($"{kind}.{k}")).ToArray();
            string side = $"{kind}.{who.alignment.ToString().ToLowerInvariant()}", anyone = kind + ".base";
            float r = Random.value;
            string key = own.Length > 0 && r < 0.55f ? $"{kind}.{own[Random.Range(0, own.Length)]}"
                : sets.ContainsKey(side) && r < 0.8f ? side : sets.ContainsKey(anyone) ? anyone : sets.ContainsKey(side) ? side : own.Length > 0 ? $"{kind}.{own[0]}" : null;
            return key == null ? null : Finish(Pick(key), who, mind, other);
        }

        /// <summary>Whatever is on their mind: their old job, what they love, their people, the ice.</summary>
        public virtual string Muse(Resident who, Personality mind)
        {
            if (Brooded(who, mind) is string theirs) return theirs;
            float r = Random.value;
            if (r < 0.40f) return Say("muse", who, mind);
            if (r < 0.52f) return Finish(Pick("job." + mind.job), who, mind);
            if (r < 0.62f) return Finish(Pick("likes." + mind.likes[0]), who, mind);
            if (r < 0.74f) return Finish(Pick(who.look.Made ? "species.made" : "species." + who.look.species.ToString().ToLowerInvariant()), who, mind);
            if (r < 0.86f) return Say("wander", who, mind);
            return Finish(Pick(place != Residents.Antarctica ? "place.any" : r < 0.93f ? "place.antarctica" : "chapter.1"), who, mind);
        }

        /// <summary>What goes through the head of somebody of a nature. Null for everybody else, and when it is something else for once.</summary>
        protected string Brooded(Resident who, Personality mind) =>
            mind.natures.Length > 0 && (Nature.Obsessed(mind) || Random.value < 0.65f) && Nature.Line("muse", who, mind, true) is string theirs ? Finish(theirs, who, mind, null, true) : null;

        /// <summary>A line that only somebody of that nature has. Null for everybody else.</summary>
        public string Own(string kind, Resident who, Personality mind) => Nature.Line(kind, who, mind, true) is string theirs ? Finish(theirs, who, mind, null, true) : null;

        /// <summary>Two people in one of the scenes that come of what they are. Null when there are no words for it.</summary>
        public (string first, string second)? Scene(string scene, Resident a, Personality mindA, Resident b, Personality mindB) =>
            Nature.Exchange(scene, mindB, b) is (string first, string second) ? (Finish(first, a, mindA, b.look.callsign, true), Finish(second, b, mindB, a.look.callsign, true)) : ((string, string)?)null;

        public string About(string key, Resident who, Personality mind) => Finish(Pick(key), who, mind);

        /// <summary>Who they are, where they come from, what they did and what they love.</summary>
        public virtual string Introduce(Resident who, Personality mind) =>
            $"{Say("intro", who, mind)} {Finish($"I was {mind.jobName} before all this.", who, mind)} {Finish(Pick("likes." + mind.likes[0]), who, mind)}";

        /// <summary>Two people, back and forth.</summary>
        public (string first, string second) Exchanged(string kind, Resident a, Personality mindA, Resident b, Personality mindB)
        {
            var options = pairs[kind].ToArray();
            var e = options[Random.Range(0, options.Length)];
            return (Finish(e.first, a, mindA, b.look.callsign), Finish(e.second, b, mindB, a.look.callsign));
        }

        protected string Pick(string key) => sets.TryGetValue(key, out var lines) ? lines[Random.Range(0, lines.Length)] : null;

        protected string Finish(string line, Resident who, Personality mind, string other = null, bool own = false)
        {
            if (line == null) return null;
            // Worlds are something you stand on, but Antarctica is somewhere you are in.
            line = line.Replace("on {place}", "in {place}").Replace("On {place}", "In {place}");
            line = Regex.Replace(line, @"\{(\w+)\}", m => m.Groups[1].Value switch
            {
                "place" => place,
                "player" => Name(player),
                "b" => Name(other ?? player),
                "name" => Name(who.look.callsign),
                "species" => who.look.People,
                "home" => who.look.Made ? "a world that is not on any map" : Residents.Homeworld(who.look.species),
                "other" => Elsewhere[Random.Range(0, Elsewhere.Length)],
                "res" => Finds[Random.Range(0, Finds.Length)],
                "god" => Nature.God(who),
                "gov" => Nature.Government(who.look.species) is var law && law != Cause.None ? Loyalists.Called(law) : "the law",
                "lv" => Residents.Level(who, DateTime.UtcNow).ToString(),
                _ => Unknown(m.Groups[1].Value)
            });
            return Voice(Nature.Voice(char.ToUpperInvariant(line[0]) + line.Substring(1), mind, own), mind);
        }

        /// <summary>For gaps in a line that somebody else fills in later.</summary>
        protected virtual string Unknown(string key) => "";

        /// <summary>Callsigns are kept in capitals, which reads like shouting in the middle of a sentence. Rich text tags in them are not markup.</summary>
        public static string Name(string callsign)
        {
            string name = Regex.Replace(callsign.Replace("<", "").Replace(">", "").Trim().ToLowerInvariant(), @"(^|[\s\-\u2019'])(\p{L})", m => m.Groups[1].Value + m.Groups[2].Value.ToUpperInvariant());
            if (name.StartsWith("Mc ")) name = "MC " + name.Substring(3);
            return name.Length > 0 ? name : "Wanderer";
        }

        static string Voice(string s, Personality mind)
        {
            if (mind.Talks("terse"))
            {
                s = Regex.Split(s, @"(?<=[.!?])\s")[0];
                if (s.Length > 52) s = Regex.Replace(s.Substring(0, 50), @"\s\S*$", "").TrimEnd(' ', ',', ';', ':', '.', '\u2013', '\u2014', '\u2026') + ".";
            }
            if (mind.Talks("formal"))
                foreach (var (from, to) in new[] { ("I\u2019m", "I am"), ("don\u2019t", "do not"), ("can\u2019t", "cannot"), ("it\u2019s", "it is"), ("It\u2019s", "It is"), ("won\u2019t", "will not"), ("you\u2019re", "you are"), ("Hey", "Good day"), ("Hi", "Good day") })
                    s = Regex.Replace(s, $@"\b{from}\b", to);
            if (mind.Talks("casual") && Random.value < 0.35f) s = s.TrimEnd('.') + new[] { ", honestly.", ", no lie.", ", for real." }[Random.Range(0, 3)];
            if (mind.Talks("pirate"))
            {
                s = Regex.Replace(Regex.Replace(Regex.Replace(s, @"\bmy\b", "me"), @"\byou\b", "ye"), @"\b(Hello|Hi|Hey)\b", "Ahoy");
                if (Random.value < 0.3f) s = s.TrimEnd('.', '!', '?') + new[] { ". Arr!", "! Yo ho!", ", savvy?" }[Random.Range(0, 3)];
            }
            if (mind.Talks("loud")) { if (Random.value < 0.35f) s = s.ToUpperInvariant(); if (s.EndsWith(".") && !s.EndsWith("..")) s = s.Substring(0, s.Length - 1) + "!"; }
            if (mind.Talks("poetic") && Random.value < 0.2f) s += new[] { " Like stars, we drift.", " Such is the way of dust and light.", " The void listens." }[Random.Range(0, 3)];
            if (mind.catchphrase != null && Random.value < 0.12f)
                s += $" {char.ToUpperInvariant(mind.catchphrase[0])}{mind.catchphrase.Substring(1).TrimEnd('.', '!', '?')}.";
            return s;
        }
    }
}
