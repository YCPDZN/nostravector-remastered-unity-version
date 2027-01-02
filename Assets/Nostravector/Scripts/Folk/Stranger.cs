using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Somebody the player did not make: a townsperson or a traveller. They live in no save and are thought up anew from their id, so
    /// the same person stands at the same corner for the whole day.
    /// </summary>
    public class Stranger : Resident
    {
        /// <summary>What they do, as in "a tea merchant".</summary>
        public string trade;
        /// <summary>The level of a soldier, or of somebody with a name. 0 for everybody else, who have one of their own.</summary>
        public int rank;
        /// <summary>A soldier of Terra Imperia.</summary>
        public bool imperia;
        /// <summary>Somebody with a place in the story, who has their own words. Null for everybody else.</summary>
        public Local local;
        /// <summary>One of those whom the player has anointed, and who has come for it.</summary>
        public Risen risen;
        /// <summary>The same for a name tag.</summary>
        public string Role
        {
            get
            {
                string bare = trade.StartsWith("an ") ? trade.Substring(3) : trade.StartsWith("a ") ? trade.Substring(2) : trade;
                return char.ToUpperInvariant(bare[0]) + bare.Substring(1);
            }
        }

        /// <summary>
        /// Who lives on Earth, out of every ten: four Humans, two Chompy, two Grek, one Erisian and one Taredesiban. The Oilkoumene, the
        /// Hamadalians and the Minotaurus keep to themselves. Mixed, because neighbours in this list stand next to each other in a street.
        /// </summary>
        public static readonly Species[] Peoples =
        {
            Species.Human, Species.Chompy, Species.Grek, Species.Human, Species.Erisian,
            Species.Human, Species.Chompy, Species.Grek, Species.Human, Species.Taredesiban
        };

        /// <summary>Thinks somebody up. The same id always gives the same person.</summary>
        /// <param name="names">Lists of words by key, from FolkLines.</param>
        /// <param name="turn">Men and women take turns: even numbers have a man's body, odd ones a woman's. Null leaves it to chance.</param>
        public static Stranger Made(string id, Species species, bool onTheRoad, Func<string, string[]> names, SpeciesCatalog catalog, int? turn = null)
        {
            float H(string key) => Residents.Hash($"{id}|{key}");
            T Pick<T>(IReadOnlyList<T> from, string key) => from[Math.Min((int)(H(key) * from.Count), from.Count - 1)];
            int Roll(Array options, string key) => options == null || options.Length == 0 ? 0 : Math.Min((int)(H(key) * options.Length), options.Length - 1);

            string people = species.ToString().ToLowerInvariant();
            float g = H("gender");
            bool second = turn.HasValue ? (turn.Value & 1) == 1 : g < 0.84f ? g >= 0.42f : H("build") >= 0.5f;
            var gender = g >= 0.84f ? Gender.NonBinary : second ? Gender.Female : Gender.Male;
            string name;
            if (species == Species.Human) name = Pick(names($"names.human.{(gender == Gender.Male ? "male" : gender == Gender.Female ? "female" : "nb")}"), "first") + " " + Pick(names("names.human.last"), "last");
            else
            {
                name = Pick(names($"names.{people}.a"), "first") + Pick(names($"names.{people}.b"), "second");
                var families = names($"names.{people}.last");
                if (families != null) name += " " + Pick(families, "last");
            }
            var look = new WandererLook { callsign = name.ToUpperInvariant(), species = species, gender = gender, build = gender == Gender.NonBinary ? (second ? 1 : 0) : H("build") < 0.5f ? 0 : 1, beard = H("beard") < 0.55f };
            if (catalog != null)
            {
                var entry = catalog[species];
                look.skin = Roll(entry.skin, "skin"); look.hair = Roll(entry.hair, "hair"); look.armour = Roll(entry.armour, "armour"); look.trim = Roll(entry.trim, "trim"); look.visor = Roll(entry.visor, "visor");
                var wardrobe = entry.WardrobeFor(look);
                look.outfit = Roll(wardrobe.Civil, "outfit"); look.face = Roll(wardrobe.faces, "face"); look.hairStyle = Roll(wardrobe.CivilHair, "style");
            }
            // Most people are neither heroes nor villains.
            float a = H("side");
            return new Stranger
            {
                id = id, look = look, alignment = a < 0.72f ? Alignment.Neutral : a < 0.94f ? Alignment.Hero : Alignment.Villain,
                trade = Pick(names(onTheRoad && H("road") < 0.55f ? "jobs.road" : "jobs." + people), "trade")
            };
        }
    }

    /// <summary>What strangers say. They know their city and their trade, but not the player.</summary>
    public class FolkSpeech : Speech
    {
        /// <summary>The place or landscape they are in, as in the lines: at.london, land.The Sahara.</summary>
        public string where = "land.any";
        /// <summary>What the residents among them say, who do know the player.</summary>
        public Speech residents;
        bool Ours(Resident who) => residents != null && !(who is Stranger);

        public FolkSpeech(string residents, string folk) : base(residents, "traveller", "Earth", folk) { }

        /// <summary>More of them, for a place that is not on Earth.</summary>
        public FolkSpeech With(string more) { Add(more); return this; }

        public string[] Words(string key) => sets.TryGetValue(key, out var lines) ? lines : null;

        public override string Say(string kind, Resident who, Personality mind, string other = null)
        {
            if (Ours(who)) return residents.Say(kind, who, mind, other);
            // Whoever is known by name calls out what they always call out.
            if (who is Stranger { local: Local known }) return kind == "farewell" || kind == "bye" ? Finish(Pick("folk.farewell.base"), who, mind, other) : known.lines[0];
            if (Nature.Line(kind, who, mind) is string theirs) return Finish(theirs, who, mind, other, true);
            string own = "folk." + kind;
            if (!sets.ContainsKey(own + ".base")) return base.Say(kind, who, mind, other);
            string people = $"{own}.{who.look.species.ToString().ToLowerInvariant()}";
            return Finish(Pick(sets.ContainsKey(people) && UnityEngine.Random.value < 0.5f ? people : own + ".base"), who, mind, other);
        }

        public override string Muse(Resident who, Personality mind)
        {
            if (Ours(who)) return residents.Muse(who, mind);
            if (who is Stranger { local: Local known }) return known.lines[0];
            if (Brooded(who, mind) is string theirs) return theirs;
            float r = UnityEngine.Random.value;
            if (r < 0.42f) return Here(who, mind);
            if (r < 0.60f) return Work(who, mind);
            if (r < 0.72f) return Finish(Pick("likes." + mind.likes[0]), who, mind);
            if (r < 0.80f && who.look.species != Species.Human) return Finish(Pick("species." + who.look.species.ToString().ToLowerInvariant()), who, mind);
            return Say("muse", who, mind);
        }

        /// <summary>About the place they stand in.</summary>
        public string Here(Resident who, Personality mind) => Finish(Pick(sets.ContainsKey(where) ? where : "land.any"), who, mind);
        public string Work(Resident who, Personality mind) => Finish(Pick("work." + ((Stranger)who).trade), who, mind);
        public override string Introduce(Resident who, Personality mind) => Ours(who) ? residents.Introduce(who, mind) : Own("intro", who, mind) ?? Finish(Pick("folk.intro.base").Replace("{work}", ((Stranger)who).trade), who, mind);
    }
}
