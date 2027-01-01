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
        /// <summary>MC Irie, who can be asked along from this chapter on.</summary>
        public const string Irie = "irie";
        public const int IrieFrom = 3;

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
        /// <summary>The same for the answers to an order, if somebody recorded those at another time of their life.</summary>
        public string ordersVoice = "";
        /// <summary>The weapon they bring along, as an item. They can trade it. Empty for none.</summary>
        public string arms = "";
        /// <summary>The level they come with. They rise from there together with the wanderer (Levels.cs).</summary>
        public int level = 20;
        public string[] orders = Array.Empty<string>();
        /// <summary>What they say in a fight: one set for heroes and the undecided, one for villains. Without a second set the first serves.</summary>
        public string[] hero = Array.Empty<string>(), villain = Array.Empty<string>();

        /// <summary>"She", for the lines in the menus that would say "he" otherwise.</summary>
        public bool she;
        public string He => she ? "She" : "He";
        public string Him => she ? "her" : "him";

        /// <summary>What everybody calls them. Lords are called by their name, and MC Irie by all of it.</summary>
        public string First => name.StartsWith("MC ") ? name : name.StartsWith("Lord ") ? name.Substring(5) : name.Split(' ')[0];

        public (string text, string recording) Answer(Order order) => (orders[(int)order], $"Companions/{(ordersVoice.Length > 0 ? ordersVoice : voice)}_Order_{(int)order + 1}");

        public (string text, string recording) Says(Moment moment, Alignment alignment)
        {
            bool dark = alignment == Alignment.Villain && villain.Length > 0;
            return ((dark ? villain : hero)[(int)moment], $"Companions/{voice}_{(dark ? "Villain" : "Hero")}_{(int)moment + 1}");
        }

        /// <summary>
        /// Their body: from the human wardrobe, or the one they have in the story or in their own game. Null for James, who is in the story
        /// already, and for those who are not in this game yet.
        /// </summary>
        public WandererLook Look(SpeciesCatalog catalog) => (Reborn.Kind(id) ?? id) switch
        {
            "orion-thomas" => Dressed(catalog, Gender.Male, "Thomas", "Swept"),
            "orion" => Dressed(catalog, Gender.Male, "Orion", "Slick"),
            "croxian" => Cloaked(Dressed(catalog, Gender.Male, "Croxian", "Short")),
            "malia" => Cloaked(Dressed(catalog, Gender.Female, "Malia", "Braid")),
            "javek" => new WandererLook { callsign = name.ToUpperInvariant(), species = Species.Grob, leader = true },
            "nico" => Known(catalog, Species.Human, "Nico"),
            Irie => Known(catalog, Species.Human, "Irie"),
            "khazglar" => Known(catalog, Species.Hamadalian, "Khazglar"),
            "charon" => Known(catalog, Species.Human, "Charon"),
            "kizna" => Known(catalog, Species.Human, "Kizna"),
            "james-ti" => Known(catalog, Species.Human, "JamesPontifex"),
            "tigris" => Known(catalog, Species.Human, "Tigris"),
            "nyrexia" => Known(catalog, Species.Erisian, "Nyrexia"),
            "tyrotaronus" => Known(catalog, Species.Oilkoumene, "Tyrotaronus"),
            "sevirrus" => Known(catalog, Species.Chompy, "Sevirrus"),
            // The three who fight beside them at the siege of Janira Prime
            "hak" => Known(catalog, Species.Chompy, "HakChompjak"),
            // His cousin and his cousin's sons, at the siege of Carax. As they are in the film before Ulmira (Tools/Films/ulmira.py)
            "arixal" => Known(catalog, Species.Chompy, "Arixal"),
            "archamus" => Known(catalog, Species.Grek, "Archamus"),
            "am-grek" => Known(catalog, Species.Grek, "AmGrek"),
            "timpur" => Known(catalog, Species.Taredesiban, "TimpurIV"),
            "kiv" => Son(1, true, 0xD0202C, 0x5A0C12),
            "zhar" => Son(4, false, 0x1FA24A, 0x0C4A22),
            "ulma" => Son(6, true, 0x8A3AD8, 0x3A1260),
            "darius" => Known(catalog, Species.Human, "DariusAncin") ?? Dressed(catalog, Gender.Male, "Darius", "Swept"),
            "vishara" => Known(catalog, Species.Erisian, "Vishara"),
            // Those of Nox Imperia, who fight beside them in the war in Sol
            "silas" => Night(Dressed(catalog, Gender.Male, "Croxian", "Short"), true),
            "nox-1" => Night(catalog.Soldier("NOX I", "Terra Imperia", true), false),
            "nox-2" => Night(catalog.Soldier("NOX II", "Terra Imperia", false, Gender.Female), false),
            "josiah2" => Known(catalog, Species.Human, "JosiahWilliams"),
            "pontifex" => Known(catalog, Species.Human, "PontifexMaximus"),
            Hatchery.Id => Known(catalog, Species.Minotaurus, "CatharsisSpawn"),
            "sister" => Known(catalog, Species.Human, "SisterOfHawthorne"),
            "pbc-josiah" => Known(catalog, Species.Human, "JosiahRichards"),
            "pbc-peter" => Known(catalog, Species.Human, "PeterChambers"),
            "pbc-gareth" => Known(catalog, Species.Human, Turned ? "GarethWilliamsSuit" : "GarethWilliams"),
            "pbc-kevin" => Known(catalog, Species.Human, "KevinMurderhorn"),
            _ => look?.Clone()
        };
        /// <summary>For those whom the player has made.</summary>
        [NonSerialized] public WandererLook look;

        /// <summary>The game they are in, so somebody who has turned can look like it. Era.cs sets it with every scene.</summary>
        public static ExpeditionSave Kept { get; set; }
        /// <summary>They have become a villain at this wanderer's side.</summary>
        public bool Turned => Morals.Of(Kept?.standing?.Known(id).at ?? 0f) == Alignment.Villain;

        WandererLook Dressed(SpeciesCatalog catalog, Gender gender, string who, string hair)
        {
            var wardrobe = gender == Gender.Female ? catalog[Species.Human].femaleWardrobe : catalog[Species.Human].maleWardrobe;
            return new WandererLook
            {
                callsign = name.ToUpperInvariant(), species = Species.Human, gender = gender,
                outfit = Mathf.Max(0, Array.FindIndex(wardrobe.outfits, o => o.name == who)),
                face = Mathf.Max(0, Array.FindIndex(wardrobe.faces, f => f.name == who)),
                hairStyle = Mathf.Max(0, Array.FindIndex(wardrobe.hair, h => h.name == hair))
            };
        }

        /// <summary>Terra Imperia's armour in black, with a cold blue edge.</summary>
        static WandererLook Night(WandererLook look, bool brennan)
        {
            look.plate = new UnityEngine.Color(0.030f, 0.034f, 0.045f); look.edge = new UnityEngine.Color(0.10f, 0.70f, 0.95f); look.brennan = brennan;
            return look;
        }

        /// <summary>In the black cape that Terra Imperia's commanders wear.</summary>
        static WandererLook Cloaked(WandererLook look) { look.cloak = WandererLook.Imperial; return look; }

        /// <summary>A Chompy in black, each of them with a colour of his own.</summary>
        WandererLook Son(int hair, bool beard, int edge, int cape)
        {
            static UnityEngine.Color C(int rgb) => new UnityEngine.Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 0xFF);
            return new WandererLook { callsign = name.ToUpperInvariant(), species = Species.Chompy, hair = hair, beard = beard, plate = C(0x0C0B0E), edge = C(edge), cloak = C(cape) };
        }

        WandererLook Known(SpeciesCatalog catalog, Species species, string person) =>
            catalog.Person(person) != null ? new WandererLook { callsign = name.ToUpperInvariant(), species = species, person = person } : null;

        // ------------------------------------------------------------ all of them

        [Serializable] class List { public CompanionFile[] companions = Array.Empty<CompanionFile>(); }
        static CompanionFile[] all;

        public static CompanionFile[] All => all ??= JsonUtility.FromJson<List>(Resources.Load<TextAsset>("CompanionLines").text).companions;
        public static CompanionFile Get(string id)
        {
            var file = Array.Find(All, c => c.id == id);
            if (file == null) return Reborn.File(Kept, id) ?? Uplifts.File(Kept, id);
            if (id == "darius") { file.rank ??= file.title; file.title = Exiled ? "President in exile" : file.rank; }
            // Each of them has a name of their own, and another game has somebody else
            if (Anointed(id))
            {
                if (file.rank == null) { file.rank = file.name; file.grade = file.level; }
                file.name = Kept?.station?.Called(id) is string own && own.Length > 0 ? own : file.rank;
                file.level = Mathf.Max(file.grade, Reborn.Find(Kept?.station, id)?.level ?? 0);
            }
            return file;
        }
        /// <summary>The Terran Empire has taken Earth from Darius Ancin.</summary>
        public static bool Exiled;
        /// <summary>One of those whom the player makes out of somebody they have beaten.</summary>
        public static bool Anointed(string id) => Reborn.Kind(id) != null;
        /// <summary>What they are called for as long as nobody has made one.</summary>
        [NonSerialized] public string rank;
        [NonSerialized] public int grade;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() { all = null; Kept = null; Exiled = false; }
    }

    /// <summary>Somebody from another game who was brought into this save.</summary>
    [Serializable]
    public class Comrade
    {
        public string id = "";
    }
}
