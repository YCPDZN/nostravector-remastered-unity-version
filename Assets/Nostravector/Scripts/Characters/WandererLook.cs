using System;

namespace Nostravector
{
    public enum Species { Human, Erisian, Chompy, Grek, Taredesiban, Oilkoumene, Hamadalian, Minotaurus }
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

        public WandererLook Clone() => (WandererLook)MemberwiseClone();
    }
}
