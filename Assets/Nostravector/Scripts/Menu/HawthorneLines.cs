using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What Thomas Hawthorne says on the main menu of Chapter III, word for word from the browser game: sixty lines for anybody, a few for
    /// each species he has an opinion of, and some for whoever travels with the boy he was. And what Orion Mascar says there after him.
    /// </summary>
    [Serializable]
    public class HawthorneLines
    {
        [Serializable] public class Race { public string species; public string[] lines; }

        /// <summary>Young Thomas, among the companions.</summary>
        const string Boy = "orion-thomas";

        public string[] general, boy;
        public Race[] races;

        /// <param name="who">Hawthorne, or Orion once he has taken his place.</param>
        public static HawthorneLines Load(string who = "Hawthorne") => JsonUtility.FromJson<HawthorneLines>(Resources.Load<TextAsset>("Menu/" + who).text);

        /// <summary>In the order of the browser game: the boy first, then everything else shuffled, with one for their species after every two.</summary>
        public List<string> For(ExpeditionSave save)
        {
            var those = new List<string>();
            if (save?.party != null && save.party.Exists(c => c.id == Boy)) those.AddRange(VillainLines.Shuffled(boy));
            those.AddRange(VillainLines.Shuffled(general));

            string species = (save?.look ?? new WandererLook()).species.ToString();
            var own = Array.Find(races, r => r.species == species)?.lines ?? Array.Empty<string>();
            var all = new List<string>();
            int told = 0;
            for (int i = 0; i < those.Count; i++)
            {
                all.Add(those[i]);
                if (i % 2 == 1 && told < own.Length) all.Add(own[told++]);
            }
            while (told < own.Length) all.Add(own[told++]);
            return all;
        }
    }
}
