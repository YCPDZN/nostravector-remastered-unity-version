using System;
using System.Collections.Generic;

namespace Nostravector
{
    /// <summary>
    /// Who lives where in space. Most people on a world, and in the stations, are of the people whose flag flies there: Grek under the Grek
    /// Empire and the Order of Archamus, Chompy under the Emperor, and so on. Where there is no flag everybody lives beside everybody.
    /// </summary>
    public static class Populace
    {
        /// <summary>How many of ten belong to the majority.</summary>
        const float Most = 0.72f;
        static readonly Species[] Peoples = { Species.Human, Species.Chompy, Species.Grek, Species.Erisian, Species.Taredesiban };

        /// <summary>Whose world it is. Null when it is nobody's.</summary>
        public static Species? Majority(string realm)
        {
            bool Has(string word) => realm != null && realm.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0;
            return Has("Obra-Spira") ? Species.Oilkoumene : Has("Erisian") ? Species.Erisian : Has("Chompy") ? Species.Chompy : Has("Grek") || Has("Archamus") ? Species.Grek : Has("Timpur") || Has("Taredesiban") ? Species.Taredesiban : Has("Human") || Has("Terra Imperia") ? Species.Human : (Species?)null;
        }

        /// <summary>The realm that holds a world in Chapter III, where space opens.</summary>
        public static string Realm(StarWorld world) => Galaxy.Realm(world.Native(Loyalists.From));

        /// <summary>The people somebody belongs to. The same id always gives the same.</summary>
        public static Species Of(string realm, string id)
        {
            var main = Majority(realm);
            float h = Residents.Hash(id + "|people");
            // Hawthorne's worlds have no room for anybody else
            if (main.HasValue && (h < Most || realm.Contains("Terra Imperia"))) return main.Value;
            return Other(main, id);
        }

        static Species Other(Species? than, string id)
        {
            var from = Array.FindAll(Peoples, p => p != than);
            return from[Math.Min((int)(Residents.Hash(id + "|other") * from.Length), from.Length - 1)];
        }

        /// <summary>Somebody who lives there, or is passing through.</summary>
        /// <param name="number">Whoever stands about somewhere is numbered. Three of every four are of the majority, however few there are.</param>
        public static Stranger Somebody(string realm, string id, int number, FolkSpeech words, SpeciesCatalog catalog) =>
            Stranger.Made(id, Majority(realm) is Species main ? number % 4 != 2 || realm.Contains("Terra Imperia") ? main : Other(main, id) : Of(realm, id), realm == null || realm == "Unclaimed" || number % 4 == 3, words.Words, catalog, number);

        /// <summary>One line about it, for whoever has just landed.</summary>
        public static string About(string realm) => Majority(realm) is Species main
            ? realm.Contains("Terra Imperia") ? "Only Humans live here" : $"Most who live here are {(main is Species.Human or Species.Erisian or Species.Taredesiban ? main + "s" : main.ToString())}"
            : "People of every kind live here";

        /// <summary>The set of lines about living there.</summary>
        public static string Talk(string realm) => "at.world." + (Majority(realm) is Species main && main != Species.Oilkoumene ? main.ToString().ToLowerInvariant() : "any");

        // ------------------------------------------------------------ what a town is called

        static readonly Dictionary<Species, (string[] first, string[] second)> Names = new Dictionary<Species, (string[], string[])>
        {
            [Species.Human] = (new[] { "New ", "Port ", "Fort ", "Old ", "Upper ", "Little " }, new[] { "Harbin", "Hope", "Calloway", "Lisbon", "Mercy", "Dawson", "Ararat", "Kisumu", "Juneau", "Plenty" }),
            [Species.Chompy] = (new[] { "Kor", "Zar", "Vel", "Tix", "Rax", "Mox" }, new[] { "varn", "akka", "ixar", "oth", "aldran", "emmok", "uvak", "ozzar" }),
            [Species.Grek] = (new[] { "Gor-", "Thu-", "Ur-", "Brak-", "Mor-", "Dun-" }, new[] { "Hessa", "Varn", "Olm", "Tamun", "Keth", "Grath", "Boda", "Ruun" }),
            [Species.Erisian] = (new[] { "Vis", "Ael", "Nyr", "Cae", "Sel", "Thal" }, new[] { "morane", "issa", "ethil", "ondriel", "avere", "iath", "enna", "oriel" }),
            [Species.Oilkoumene] = (new[] { "Obra-", "Spi", "Cyr", "Tyr", "Vel", "Zar" }, new[] { "Ithra", "Anthe", "Orune", "Mairis", "Ellion", "Othea", "Seraph", "Kyrene" }),
            [Species.Taredesiban] = (new[] { "Tal ", "Ser ", "Ithe ", "Qua ", "Elo ", "Mir " }, new[] { "Dessar", "Orivane", "Umeth", "Callis", "Averan", "Issoral", "Tarim", "Elessi" })
        };

        public static string Town(Species people, int seed)
        {
            var (first, second) = Names[people];
            return first[seed % first.Length] + second[seed / 7 % second.Length];
        }
    }
}
