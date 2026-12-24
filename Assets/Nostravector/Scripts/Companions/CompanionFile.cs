using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What a companion can be told to do. Their answers in CompanionLines.json are in the same order.</summary>
    public enum Order { Mine, Explore, Base, Wander, Follow, Build }

    /// <summary>The five moments of a fight for which every companion has a line, in the order of CompanionLines.json.</summary>
    public enum Moment { Begins, Fells, Hurt, Trouble, Won }

    /// <summary>
    /// One companion and everything they say, from Resources/CompanionLines.json. The words are those of the browser game. Most of them
    /// are not in this game yet; their lines wait here until they are.
    /// </summary>
    [Serializable]
    public class CompanionFile
    {
        public string id = "", name = "";
        /// <summary>The game they come from, for those who are imported. Empty for the people of this one.</summary>
        public string game = "";
        /// <summary>They can be met, or imported, already.</summary>
        public bool here;
        public bool imported;
        /// <summary>Nobody can tell what goes on in them: their chart says UNKNOWN and never moves.</summary>
        public bool unread;
        public string title = "", home = "", born = "", nature = "", about = "";
        /// <summary>What the names of their recordings in Resources/Companions begin with. Without a recording a line is only written.</summary>
        public string voice = "";
        /// <summary>The weapon they bring along, as an item. They can trade it. Empty for none.</summary>
        public string arms = "";
        /// <summary>For sparring.</summary>
        public int level = 20;
        public string[] orders = Array.Empty<string>();
        /// <summary>What they say in a fight: one set for heroes and the undecided, one for villains. Without a second set the first serves.</summary>
        public string[] hero = Array.Empty<string>(), villain = Array.Empty<string>();

        public string First => name.Split(' ')[0];

        public (string text, string recording) Answer(Order order) => (orders[(int)order], $"Companions/{voice}_Order_{(int)order + 1}");

        public (string text, string recording) Says(Moment moment, Alignment alignment)
        {
            bool dark = alignment == Alignment.Villain && villain.Length > 0;
            return ((dark ? villain : hero)[(int)moment], $"Companions/{voice}_{(dark ? "Villain" : "Hero")}_{(int)moment + 1}");
        }

        /// <summary>Orion Mascar, or whoever is imported, in the model they have in their own game. Null for the others.</summary>
        public WandererLook Look(SpeciesCatalog catalog)
        {
            if (id == "javek") return new WandererLook { callsign = name.ToUpperInvariant(), species = Species.Grob, leader = true };
            if (id != "orion-thomas" && id != "orion") return null;
            bool elder = id == "orion";
            var wardrobe = catalog[Species.Human].maleWardrobe;
            return new WandererLook
            {
                callsign = name.ToUpperInvariant(), species = Species.Human, gender = Gender.Male,
                outfit = Mathf.Max(0, Array.FindIndex(wardrobe.outfits, o => o.name == (elder ? "Orion" : "Thomas"))),
                face = Mathf.Max(0, Array.FindIndex(wardrobe.faces, f => f.name == (elder ? "Orion" : "Thomas"))),
                hairStyle = Mathf.Max(0, Array.FindIndex(wardrobe.hair, h => h.name == (elder ? "Slick" : "Swept")))
            };
        }

        // ------------------------------------------------------------ all of them

        [Serializable] class List { public CompanionFile[] companions = Array.Empty<CompanionFile>(); }
        static CompanionFile[] all;

        public static CompanionFile[] All => all ??= JsonUtility.FromJson<List>(Resources.Load<TextAsset>("CompanionLines").text).companions;
        public static CompanionFile Get(string id) => Array.Find(All, c => c.id == id);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => all = null;
    }

    /// <summary>Somebody from another game who was brought into this save.</summary>
    [Serializable]
    public class Comrade
    {
        public string id = "";
    }
}
