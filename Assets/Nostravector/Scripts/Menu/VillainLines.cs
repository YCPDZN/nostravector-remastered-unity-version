using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What a villain says on the main menu, from the browser game: a hundred lines for each species and a hundred for anybody.
    /// Nobody is named before the wanderer has heard of them; general lines fill the gaps.
    /// </summary>
    [Serializable]
    public class VillainLines
    {
        [Serializable] public class Race { public string species; public string[] lines; }

        public string[] general, shouts, whispers, laughs, crushes, dark;
        public Race[] races;

        const int Most = 100;
        static readonly (Regex name, Func<Species, int, bool, bool> known)[] Names =
        {
            (new Regex("Hawthorne|Imperarch|Terra Imperia"), (own, chapter, dreamt) => chapter >= 3),
            (new Regex("Ancin|Darius|Federation|Resistance"), (own, chapter, dreamt) => Met(Species.Human, own, chapter, dreamt)),
            (new Regex(@"\bHak\b|Chompjak"), (own, chapter, dreamt) => Met(Species.Chompy, own, chapter, dreamt)),
            (new Regex("Am-Grek"), (own, chapter, dreamt) => Met(Species.Grek, own, chapter, dreamt)),
            (new Regex("Matriarch"), (own, chapter, dreamt) => Met(Species.Erisian, own, chapter, dreamt)),
            (new Regex("Timpur IV"), (own, chapter, dreamt) => Met(Species.Taredesiban, own, chapter, dreamt)),
            (new Regex("Flandra|Flacario|Jacobus"), (own, chapter, dreamt) => Met(Species.Hamadalian, own, chapter, dreamt)),
            (new Regex("Horpmala"), (own, chapter, dreamt) => Met(Species.Minotaurus, own, chapter, dreamt)),
            (new Regex("Javek"), (own, chapter, dreamt) => Met(Species.Grob, own, chapter, dreamt)),
            (new Regex("Obsidnia"), (own, chapter, dreamt) => own == Species.Taredesiban || own == Species.Hamadalian || own == Species.Grob || own == Species.Conqrix || chapter >= 4),
            (new Regex("Tyromairon|Tyronihlus|Primercer|Tyrotaronus|Obra-Spira|Warden|great spire|processional"), (own, chapter, dreamt) => chapter >= 4)
        };

        /// <summary>The leader of their own species spoke to them in the dream of Chapter I. The others they meet in Chapter III.</summary>
        static bool Met(Species leads, Species own, int chapter, bool dreamt) => chapter >= 3 || own == leads && dreamt;

        public static VillainLines Load() => JsonUtility.FromJson<VillainLines>(Resources.Load<TextAsset>("Menu/Villain").text);

        /// <summary>What this one says, shuffled.</summary>
        public List<string> For(Species species, int chapter, bool dreamt)
        {
            var own = new List<string>();
            foreach (var race in races)
                if (race.species == species.ToString())
                    foreach (string line in race.lines)
                        if (Array.TrueForAll(Names, n => !n.name.IsMatch(line) || n.known(species, chapter, dreamt))) own.Add(line);
            var rest = Shuffled(general);
            own.AddRange(rest.GetRange(0, Mathf.Clamp(Most - own.Count, 0, rest.Count)));
            return Shuffled(own);
        }

        public static List<string> Shuffled(IEnumerable<string> those)
        {
            var list = new List<string>(those);
            for (int i = list.Count - 1; i > 0; i--) { int j = UnityEngine.Random.Range(0, i + 1); (list[i], list[j]) = (list[j], list[i]); }
            return list;
        }

        public static string Any(string[] those) => those[UnityEngine.Random.Range(0, those.Length)];
    }
}
