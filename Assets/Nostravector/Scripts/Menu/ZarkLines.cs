using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What Lord Zark says on the main menu, word for word from the browser game: fifteen lines for anybody, and five for each of the first six species.</summary>
    [Serializable]
    public class ZarkLines
    {
        [Serializable] public class Race { public string species; public string[] lines; }

        public string[] general;
        public Race[] races;

        public static ZarkLines Load() => JsonUtility.FromJson<ZarkLines>(Resources.Load<TextAsset>("Menu/Zark").text);

        /// <summary>As the browser game has it: in their order, with one for their species after every two.</summary>
        public List<string> For(ExpeditionSave save)
        {
            string species = (save?.look ?? new WandererLook()).species.ToString();
            var own = Array.Find(races, r => r.species == species)?.lines ?? Array.Empty<string>();
            var all = new List<string>();
            int told = 0;
            for (int i = 0; i < general.Length; i++)
            {
                all.Add(general[i]);
                if (i % 2 == 1 && told < own.Length) all.Add(own[told++]);
            }
            while (told < own.Length) all.Add(own[told++]);
            return all;
        }
    }
}
