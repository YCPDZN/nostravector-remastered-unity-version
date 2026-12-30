using System;

namespace Nostravector
{
    public enum Species { Human, Erisian, Chompy, Grek, Taredesiban, Oilkoumene, Hamadalian, Minotaurus, Grob, Conqrix }
    public enum Gender { Male, Female, NonBinary }

    /// <summary>Everything chosen in the character creator. Colour fields index the species' palettes; 0 is the original.</summary>
    [Serializable]
    public class WandererLook
    {
        public string callsign = "WANDERER";
        public Species species = Species.Human;
        public Gender gender = Gender.Male;
        public int build;
        public int skin, hair, armour, trim, visor;
        public bool beard = true;
        /// <summary>What they wear and how their head looks, for species with a wardrobe.</summary>
        public int outfit, face, hairStyle;
        /// <summary>Not one of their people but the one who leads them, in the body from the Nostrapedia. For Javek, who travels along.</summary>
        public bool leader;

        /// <summary>Somebody from the story in the body they have there, by the name of their prefab. Empty for everybody else.</summary>
        public string person = "";
        /// <summary>Somebody of a species from the Species Creator: its body and colours, as Kin.Code. Empty for everybody else, and then nothing above but the callsign counts.</summary>
        public string made = "";
        public bool Made => !string.IsNullOrEmpty(made);
        /// <summary>What their people are called.</summary>
        public string People => Made ? Kin.From(made)?.Called ?? "Unknown" : species.ToString();

        /// <summary>Terra Imperia's black, for the capes of those who lead it. Nobody else has a say about the colour of theirs, and no save knows it.</summary>
        [NonSerialized] public UnityEngine.Color? cloak;
        /// <summary>Somebody else's armour, painted over; and Silas Brennan, whom nobody has seen without his helmet.</summary>
        [NonSerialized] public UnityEngine.Color? plate, edge;
        [NonSerialized] public bool brennan;
        public static readonly UnityEngine.Color Imperial = new UnityEngine.Color32(0x15, 0x16, 0x1B, 0xFF);

        public WandererLook Clone() => (WandererLook)MemberwiseClone();
    }
}
