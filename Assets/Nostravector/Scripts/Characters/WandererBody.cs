using UnityEngine;

namespace Nostravector
{
    /// <summary>One character model: swaps its beard and paints its regions.</summary>
    public class WandererBody : MonoBehaviour
    {
        [SerializeField] float height = 1.85f;
        [SerializeField] Renderer body, beard, shaven;

        static readonly int SkinTint = Shader.PropertyToID("_SkinTint");
        static readonly int ArmourTint = Shader.PropertyToID("_ArmourTint");
        static readonly int TrimTint = Shader.PropertyToID("_TrimTint");
        static readonly int HairTint = Shader.PropertyToID("_HairTint");
        static readonly int Redacted = Shader.PropertyToID("_Redacted");
        MaterialPropertyBlock block;

        public float Height => height;
        public bool HasBeard => beard != null;
        /// <summary>False when the prefab lost its model, for example because the import renamed something.</summary>
        public bool IsWhole => body != null && TryGetComponent<WandererIdle>(out var idle) && idle.HasBones;

        public void Apply(WandererLook look, SpeciesEntry entry)
        {
            block ??= new MaterialPropertyBlock();
            bool helmeted = entry.visor.Length > 0;
            block.SetColor(SkinTint, helmeted ? Tint(entry.visor, look.visor) : Tint(entry.skin, look.skin));
            block.SetColor(ArmourTint, Tint(entry.armour, look.armour));
            block.SetColor(TrimTint, Tint(entry.trim, look.trim));
            block.SetColor(HairTint, Tint(entry.hair, look.hair));

            bool bearded = beard != null && look.beard && entry.CanGrowBeard(look);
            if (beard != null) beard.gameObject.SetActive(bearded);
            if (shaven != null) shaven.gameObject.SetActive(!bearded);
            Send();
        }

        /// <summary>Blacks the figure out to an outline, for people whose files are still classified.</summary>
        public void Redact(bool on)
        {
            block ??= new MaterialPropertyBlock();
            block.SetFloat(Redacted, on ? 1f : 0f);
            Send();
        }

        void Send()
        {
            foreach (var part in new[] { body, beard, shaven })
                if (part != null) part.SetPropertyBlock(block);
        }

        static Color Tint(Color[] palette, int index)
        {
            if (index <= 0 || index >= palette.Length) return new Color(1f, 1f, 1f, 0f);
            var colour = palette[index];
            colour.a = 1f;
            return colour;
        }
    }
}
