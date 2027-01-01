using System;
using UnityEngine;

namespace Nostravector
{
    [Serializable]
    public class Outfit
    {
        public string name;
        public WandererBody body;
        [Tooltip("Worn by soldiers. Nobody else is given it by chance.")] public bool uniform;
    }

    [Serializable]
    public class Face
    {
        public string name;
        public Mesh mesh;
        public Material material;
        [Tooltip("The same face without its beard. Leave both empty for faces that never had one.")]
        public Mesh shaven;
        public Material shavenMaterial;

        public bool HasBeard => shaven != null;
    }

    [Serializable]
    public class HairStyle
    {
        public string name;
        public Material material;
        [Tooltip("A soldier's helmet rather than hair. Nobody else is given it by chance.")] public bool uniform;
        [Tooltip("The style fitted to each face, in the order of the faces. Empty for a shaved head.")]
        public Mesh[] fits = Array.Empty<Mesh>();
    }

    /// <summary>Armour, faces and hair that can be combined freely. Empty for species with a single model.</summary>
    [Serializable]
    public class Wardrobe
    {
        public Outfit[] outfits = Array.Empty<Outfit>();
        public Face[] faces = Array.Empty<Face>();
        public HairStyle[] hair = Array.Empty<HairStyle>();

        public bool IsEmpty => outfits.Length == 0;
        /// <summary>False when an import renamed something and a part went missing.</summary>
        public bool IsWhole =>
            Array.TrueForAll(outfits, o => o.body != null && o.body.IsWhole) &&
            Array.TrueForAll(faces, f => f.mesh != null && f.material != null && (f.shaven == null) == (f.shavenMaterial == null)) &&
            Array.TrueForAll(hair, h => Array.TrueForAll(h.fits, m => m != null) && (h.fits.Length == 0 || h.material != null));

        /// <summary>What everybody can wear. The uniforms are at the end of both lists.</summary>
        public Outfit[] Civil => Array.FindAll(outfits, o => !o.uniform);
        public HairStyle[] CivilHair => Array.FindAll(hair, h => !h.uniform);

        /// <summary>Saves can hold a number from the other wardrobe, or from a longer list.</summary>
        public static T Pick<T>(T[] list, int index) => list[index >= 0 && index < list.Length ? index : 0];
    }

    [Serializable]
    public class SpeciesEntry
    {
        public Species species;
        public string homeLabel, home;
        [TextArea(2, 6)] public string[] lore;
        public string hairLabel;
        public Color[] skin, hair, armour, trim, visor;
        [Tooltip("The first skin tone is painted on like the others, because the model was coloured for somebody else.")]
        public bool dyedSkin;
        public WandererBody male;
        [Tooltip("Leave empty when every gender shares one model.")]
        public WandererBody female;
        public Wardrobe maleWardrobe = new Wardrobe(), femaleWardrobe = new Wardrobe();
        [Tooltip("Who speaks to them in the dream of Chapter I, when the station does not know. Two take turns.")]
        public WandererBody[] leaders = Array.Empty<WandererBody>();

        public bool HasTwoBuilds => female != null || !femaleWardrobe.IsEmpty;

        bool UsesSecond(WandererLook look) => HasTwoBuilds && (look.gender == Gender.Female || (look.gender == Gender.NonBinary && look.build == 1));

        public Wardrobe WardrobeFor(WandererLook look) => UsesSecond(look) ? femaleWardrobe : maleWardrobe;

        public WandererBody BodyFor(WandererLook look)
        {
            if (look.leader && leaders.Length > 0 && leaders[0] != null) return leaders[0];
            var wardrobe = WardrobeFor(look);
            if (!wardrobe.IsEmpty) return Wardrobe.Pick(wardrobe.outfits, look.outfit).body;
            return UsesSecond(look) ? female : male;
        }

        /// <summary>Beards are for men and non-binary wanderers whose model, or chosen face, has one.</summary>
        public bool CanGrowBeard(WandererLook look)
        {
            if (look.gender == Gender.Female) return false;
            var body = BodyFor(look);
            return body.TakesHead ? Wardrobe.Pick(WardrobeFor(look).faces, look.face).HasBeard : body.HasBeard;
        }
    }

    /// <summary>The playable species: lore, palettes and models.</summary>
    public class SpeciesCatalog : ScriptableObject
    {
        public SpeciesEntry[] entries;
        [Tooltip("People who only appear in the story, in their own clothes. Found by the name of their prefab.")]
        public WandererBody[] story = Array.Empty<WandererBody>();
        [Tooltip("What soldiers carry, barrel ahead and the grip in the middle.")]
        public GameObject[] rifles = Array.Empty<GameObject>();

        /// <summary>The army whose colours are blue and gold, and the one in black and cyan, as their armour is called in the wardrobe.</summary>
        public const string Federation = "Federation", Imperia = "Terra Imperia";

        /// <summary>Null when the project has not been set up with them yet.</summary>
        public GameObject Rifle(string army) => Array.Find(rifles, r => r != null && r.name == "Rifle_" + army.Replace(" ", ""));

        /// <summary>Somebody in uniform. The same name is always the same person, and every face there is can be under the helmet.</summary>
        /// <param name="goggles">They cover the eyes. Officers go without.</param>
        public WandererLook Soldier(string who, string army, bool goggles, Gender gender = Gender.Male)
        {
            var look = new WandererLook { callsign = who, species = Species.Human, gender = gender };
            var entry = this[Species.Human];
            var wardrobe = entry.WardrobeFor(look);
            int Roll(int count, string key) => Mathf.Min((int)(Residents.Hash($"{key}|{who}") * count), Mathf.Max(count - 1, 0));
            look.outfit = Mathf.Max(0, Array.FindIndex(wardrobe.outfits, o => o.name == army));
            look.hairStyle = Mathf.Max(0, Array.FindIndex(wardrobe.hair, h => h.name == army + (goggles ? " goggles" : " helmet")));
            look.face = Roll(wardrobe.faces.Length, "face");
            look.skin = Roll(entry.skin.Length, "skin");
            look.beard = Roll(2, "beard") == 0;
            return look;
        }

        /// <summary>Null when the project has not been set up with them yet.</summary>
        public WandererBody Person(string name)
        {
            var known = Array.Find(story, b => b != null && b.name == name);
            if (known != null) return known;
            // It was made for the nightmares, and is kept there
            if (name == "CatharsisSpawn") return Resources.Load<GameObject>("Nightmare/Cast/CatharsisSpawn")?.GetComponent<WandererBody>();
            // The leaders are kept with their people
            foreach (var e in entries) if (e.leaders != null) foreach (var b in e.leaders) if (b != null && b.name == name) return b;
            return null;
        }

        /// <summary>The model of anybody, whether they were made in the character creator or come from the story.</summary>
        public WandererBody BodyFor(WandererLook look) => string.IsNullOrEmpty(look.person) || Person(look.person) is not WandererBody known ? this[look.species].BodyFor(look) : known;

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
