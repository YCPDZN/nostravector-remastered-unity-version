using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What is said on the main menu of Chapter IV: by Darius Ancin for now, and once he shows himself by Lord Zark, his word for word from the browser game,
    /// fifteen lines for anybody and five for each of the first six species.
    /// </summary>
    [Serializable]
    public class ZarkLines
    {
        [Serializable] public class Race { public string species; public string[] lines; }

        public string[] general;
        /// <summary>Only while Orion Mascar is the Grand Imperarch. Lord Zark has none.</summary>
        public string[] orion;
        public Race[] races;

        public static ZarkLines Load(string who) => JsonUtility.FromJson<ZarkLines>(Resources.Load<TextAsset>("Menu/" + who).text);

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
            if (orion != null && Era.OrionReigns(save)) for (int i = 0; i < orion.Length; i++) all.Insert(Mathf.Min(3 + 7 * i, all.Count), orion[i]);
            return all;
        }
    }
}
