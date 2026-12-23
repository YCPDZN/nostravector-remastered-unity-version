using UnityEngine;

namespace Nostravector
{
    /// <summary>One character model: swaps its beard, paints its regions, hangs its cape and puts a head on armour that comes without one.</summary>
    public class WandererBody : MonoBehaviour
    {
        [SerializeField] float height = 1.85f;
        [SerializeField] Renderer body, beard, shaven;
        [SerializeField, Tooltip("Leave empty when the model already wears one.")] MeshRenderer cape;
        [SerializeField, Tooltip("Where a face and hair go. Leave empty when the model has its own head.")] Transform neck;
        [SerializeField, Tooltip("A closed helmet and its lit visor, for people from the story who never take theirs off.")] Renderer helmet, visor;

        static readonly int SkinTint = Shader.PropertyToID("_SkinTint");
        static readonly int ArmourTint = Shader.PropertyToID("_ArmourTint");
        static readonly int TrimTint = Shader.PropertyToID("_TrimTint");
        static readonly int HairTint = Shader.PropertyToID("_HairTint");
        static readonly int Redacted = Shader.PropertyToID("_Redacted");
        static readonly int Dusk = Shader.PropertyToID("_Dusk");
        static readonly int Wounded = Shader.PropertyToID("_Wound");
        static readonly int Bright = Shader.PropertyToID("_Bright");
        static readonly int Trailing = Shader.PropertyToID("_Drift");
        static readonly int Posed = Shader.PropertyToID("_Posed");
        MaterialPropertyBlock block, cloth;
        MeshRenderer face, hair;
        bool? painted;
        float dusk;

        public float Height => height;
        public bool HasBeard => beard != null;
        public bool TakesHead => neck != null;
        public bool HasCape => cape != null && cape.GetComponent<MeshFilter>().sharedMesh != null;
        /// <summary>False when the prefab lost its model, for example because the import renamed something.</summary>
        public bool IsWhole => body != null && TryGetComponent<WandererIdle>(out var idle) && idle.HasBones;

        void Awake()
        {
            var idle = GetComponent<WandererIdle>();
            if (cape != null) idle.Carry(cape.transform);
            if (neck != null) idle.CarryOnHead(neck);
        }

        /// <summary>Takes the cape off, for people who never had one, or puts it back on.</summary>
        public void WearCape(bool on) { if (cape != null) cape.gameObject.SetActive(on); }

        public void Apply(WandererLook look, SpeciesEntry entry)
        {
            block ??= new MaterialPropertyBlock();
            if (TakesHead) PutOnHead(look, entry.WardrobeFor(look));
            bool helmeted = entry.visor.Length > 0 && !TakesHead;
            block.SetColor(SkinTint, helmeted ? Tint(entry.visor, look.visor) : Tint(entry.skin, look.skin));
            block.SetColor(ArmourTint, Tint(entry.armour, look.armour));
            block.SetColor(TrimTint, Tint(entry.trim, look.trim));
            block.SetColor(HairTint, Tint(entry.hair, look.hair));

            // The cloth is Erisian magenta underneath, so it is dyed even when the trim keeps its original colour.
            cloth ??= new MaterialPropertyBlock();
            var dye = entry.trim[look.trim > 0 && look.trim < entry.trim.Length ? look.trim : 0];
            dye.a = 1f;
            cloth.SetColor(TrimTint, dye);

            bool bearded = beard != null && look.beard && entry.CanGrowBeard(look);
            if (beard != null) beard.gameObject.SetActive(bearded);
            if (shaven != null) shaven.gameObject.SetActive(!bearded);
            Send();
        }

        /// <summary>Colours that are not in anybody's palette, for people from the story.</summary>
        public void Dye(Color armour, Color trim)
        {
            block ??= new MaterialPropertyBlock();
            block.SetColor(ArmourTint, armour);
            block.SetColor(TrimTint, trim);
            cloth?.SetColor(TrimTint, armour);
            Send();
        }

        /// <summary>The clothes of somebody who turns to evil: 0 as they were made, 1 nearly black.</summary>
        public void Darken(float how)
        {
            if (Mathf.Approximately(how, dusk)) return;
            dusk = how;
            block ??= new MaterialPropertyBlock();
            cloth ??= new MaterialPropertyBlock();
            cloth.SetFloat(Dusk, dusk);
            Send();
        }

        /// <summary>Blood on whatever they wear, around a spot in the scene. It has to be told again whenever they move. No radius for none.</summary>
        public void Bleed(Vector3 where, float radius)
        {
            block ??= new MaterialPropertyBlock();
            block.SetVector(Wounded, new Vector4(where.x, where.y, where.z, radius));
            Send();
        }

        /// <summary>Takes off the face and hair, to make room for a closed helmet. Returns where it goes.</summary>
        public Transform Bareheaded()
        {
            if (face != null) face.gameObject.SetActive(false);
            if (hair != null) hair.gameObject.SetActive(false);
            return neck;
        }

        void PutOnHead(WandererLook look, Wardrobe wardrobe)
        {
            if (face == null) { face = HeadPart("Face"); hair = HeadPart("Hair"); }
            var chosen = Wardrobe.Pick(wardrobe.faces, look.face);
            bool clean = chosen.HasBeard && !look.beard;
            Wear(face, clean ? chosen.shaven : chosen.mesh, clean ? chosen.shavenMaterial : chosen.material);
            var style = Wardrobe.Pick(wardrobe.hair, look.hairStyle);
            int fit = System.Array.IndexOf(wardrobe.faces, chosen);
            Wear(hair, fit < style.fits.Length ? style.fits[fit] : null, style.material);
        }

        MeshRenderer HeadPart(string name)
        {
            var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)) { layer = gameObject.layer };
            part.transform.SetParent(neck, false);
            return part.GetComponent<MeshRenderer>();
        }

        static void Wear(MeshRenderer part, Mesh mesh, Material material)
        {
            part.gameObject.SetActive(mesh != null);
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.sharedMaterial = material;
        }

        /// <summary>Blacks the figure out to an outline, for people whose files are still classified.</summary>
        public void Redact(bool on)
        {
            block ??= new MaterialPropertyBlock();
            block.SetFloat(Redacted, on ? 1f : 0f);
            cloth ??= new MaterialPropertyBlock();
            cloth.SetFloat(Redacted, on ? 1f : 0f);
            Send();
            if (visor != null) visor.enabled = !on;
            if (helmet == null) return;
            // Helmets have a simpler material, without an outline. At no brightness it is black.
            MaterialPropertyBlock shell = null;
            if (on) { shell = new MaterialPropertyBlock(); shell.SetFloat(Bright, 0f); }
            helmet.SetPropertyBlock(shell);
        }

        /// <summary>For characters that move their limbs: hides the skin that joins their hands to their thighs.</summary>
        public void LetLimbsPart()
        {
            block ??= new MaterialPropertyBlock();
            block.SetFloat(Posed, 1f);
            Send();
        }

        /// <summary>Lets capes and coat tails trail behind somebody who moves, in metres at the hem.</summary>
        public void Drift(Vector3 metres)
        {
            if (block == null) return;
            // A model without painted cloth counts as all cloth to the shader, so it is left alone.
            painted ??= body is SkinnedMeshRenderer skin && skin.sharedMesh != null && skin.sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color);
            block.SetVector(Trailing, painted.Value ? metres : Vector3.zero);
            cloth?.SetVector(Trailing, metres);
            Send();
        }

        void Send()
        {
            block.SetFloat(Dusk, 0f);
            Wear(face); Wear(hair);
            block.SetFloat(Dusk, dusk);
            Wear(body); Wear(beard); Wear(shaven);
            if (cape != null) cape.SetPropertyBlock(cloth);
        }

        void Wear(Renderer part) { if (part != null) part.SetPropertyBlock(block); }

        static Color Tint(Color[] palette, int index)
        {
            if (index <= 0 || index >= palette.Length) return new Color(1f, 1f, 1f, 0f);
            var colour = palette[index];
            colour.a = 1f;
            return colour;
        }
    }
}
