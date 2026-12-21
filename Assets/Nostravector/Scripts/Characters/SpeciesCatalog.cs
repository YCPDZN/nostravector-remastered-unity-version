using System;
using UnityEngine;

namespace Nostravector
{
    [Serializable]
    public class SpeciesEntry
    {
        public Species species;
        public string homeLabel, home;
        [TextArea(2, 6)] public string[] lore;
        public string hairLabel;
        public Color[] skin, hair, armour, trim, visor;
        public WandererBody male;
        [Tooltip("Leave empty when every gender shares one model.")]
        public WandererBody female;

        public bool HasTwoBuilds => female != null;

        public WandererBody BodyFor(WandererLook look)
        {
            if (female == null) return male;
            bool second = look.gender == Gender.Female || (look.gender == Gender.NonBinary && look.build == 1);
            return second ? female : male;
        }

        /// <summary>Beards are for men and non-binary wanderers whose model has one.</summary>
        public bool CanGrowBeard(WandererLook look) => look.gender != Gender.Female && BodyFor(look).HasBeard;
    }

    /// <summary>The playable species: lore, palettes and models.</summary>
    public class SpeciesCatalog : ScriptableObject
    {
        public SpeciesEntry[] entries;

        public SpeciesEntry this[Species species]
        {
            get
            {
                foreach (var entry in entries) if (entry.species == species) return entry;
                throw new ArgumentOutOfRangeException(nameof(species), species, "Not in the catalogue.");
            }
        }
    }
}
