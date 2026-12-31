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

        [SerializeField, Tooltip("They carry a pack of their own, so the jetpack needs none.")] bool packed;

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
        static readonly int FacePose = Shader.PropertyToID("_FacePose");
        static readonly int[] FaceRows = { Shader.PropertyToID("_FaceX"), Shader.PropertyToID("_FaceY"), Shader.PropertyToID("_FaceZ") };
        static readonly int[] Eyes = { Shader.PropertyToID("_EyeA"), Shader.PropertyToID("_EyeB"), Shader.PropertyToID("_EyeC"), Shader.PropertyToID("_EyeD") };
        static readonly int EyeUp = Shader.PropertyToID("_EyeUp"), EyeLow = Shader.PropertyToID("_EyeLow"), Lid = Shader.PropertyToID("_Lid");
        static readonly int Mouth = Shader.PropertyToID("_Mouth"), Jaw = Shader.PropertyToID("_Jaw"), FaceDepth = Shader.PropertyToID("_FaceDepth");
        MaterialPropertyBlock block, cloth;
        FaceMotion motion;
        Features features;
        Vector4 pose;
        Matrix4x4 outOfFace = Matrix4x4.identity;
        MeshRenderer face, hair;
        bool? painted;
        float dusk;

        public float Height => height;
        public bool HasBeard => beard != null;
        public bool TakesHead => neck != null;
        public bool Packed => packed;
        public bool HasCape => cape != null && cape.GetComponent<MeshFilter>().sharedMesh != null;
        /// <summary>False when the prefab lost its model, for example because the import renamed something.</summary>
        public bool IsWhole => body != null && TryGetComponent<WandererIdle>(out var idle) && idle.HasBones;

        void Awake()
        {
            var idle = GetComponent<WandererIdle>();
            if (cape != null) idle.Carry(cape.transform);
            if (neck != null) idle.CarryOnHead(neck);
            // A closed helmet hides whatever the face does.
            if (helmet == null && idle != null && idle.Head != null) { motion = FaceMotion.Begin(this, idle.Head); Look(); }
        }

        /// <summary>A body that was drawn and not modelled: somebody from the Species Creator (Kin/KinBody.cs).</summary>
        public void Made(Renderer skin, float high) { body = skin; height = high; painted = false; }
        /// <summary>Until when they are talking, for mouths that are moved elsewhere.</summary>
        public float SpeaksUntil { get; private set; }

        // ------------------------------------------------------------ the living face

        public bool HasFeatures => features != null;
        public bool IsSeen => TakesHead ? face != null && face.isVisible : body != null && body.isVisible;

        /// <summary>Moves the lips to a recording that plays, or to the words when there is none. "seconds" is how long the words take.</summary>
        public void Speak(AudioSource voice, string words, float seconds) { SpeaksUntil = Time.time + seconds; if (motion != null) motion.Speak(voice, words, seconds); }
        public void Hush() { SpeaksUntil = 0f; if (motion != null) motion.Hush(); }

        /// <summary>Eyes shut, for somebody who sleeps.</summary>
        public void Dozes(bool on) { if (motion != null) motion.Asleep = on; }
        /// <summary>Something else has their face: the jaw hangs at least this far open, 1 is as far as it should go, and the eyes do not blink.</summary>
        public void Possess(float gape, bool staring) { if (motion != null) { motion.Gape = gape; motion.Staring = staring; } }

        /// <summary>The eyes that can be seen, and where they are in the scene. Only while the face is alive.</summary>
        public int EyeCount => features != null && pose.w > 0f ? Mathf.Min(features.eyes.Length / 6, Eyes.Length) : 0;
        public Vector3 Eye(int i) => outOfFace.MultiplyPoint3x4(new Vector3(features.eyes[i * 6], features.eyes[i * 6 + 1], (features.depth[0] + features.depth[1]) * 0.5f));

        /// <summary>Finds out whose face this is.</summary>
        void Look()
        {
            pose = Vector4.zero;
            features = motion == null ? null : TakesHead ? (face != null && face.gameObject.activeSelf ? Features.Of(face.sharedMaterial) : null) : body != null ? Features.Of(body.sharedMaterial) : null;
            if (features == null) return;
            block ??= new MaterialPropertyBlock();
            var e = features.eyes;
            int count = Mathf.Min(e.Length / 6, Eyes.Length);
            Vector4 up = Vector4.zero, low = Vector4.zero;
            for (int i = 0; i < count; i++)
            {
                block.SetVector(Eyes[i], new Vector4(e[i * 6], e[i * 6 + 1], e[i * 6 + 2], e[i * 6 + 3]));
                up[i] = e[i * 6 + 4];
                low[i] = e[i * 6 + 5];
            }
            block.SetVector(EyeUp, up);
            block.SetVector(EyeLow, low);
            block.SetVector(Lid, Four(features.lid));
            block.SetVector(Mouth, Four(features.mouth));
            block.SetVector(Jaw, Four(features.jaw));
            block.SetVector(FaceDepth, new Vector4(features.depth[0], features.depth[1], features.depth[2], count));
        }

        static Vector4 Four(float[] v) => new Vector4(v[0], v[1], v[2], v[3]);

        /// <param name="how">Lids shut, jaw open, lips wide, and 1.</param>
        /// <param name="modelled">From the scene to where the head was when it was modelled.</param>
        public void Live(Vector4 how, Matrix4x4 modelled)
        {
            // A head from the wardrobe is measured by itself, without the armour under it.
            if (TakesHead) modelled = face.transform.worldToLocalMatrix;
            pose = how;
            outOfFace = modelled.inverse;
            for (int i = 0; i < FaceRows.Length; i++) block.SetVector(FaceRows[i], modelled.GetRow(i));
            Send();
        }

        /// <summary>Too far away for anybody to notice.</summary>
        public void Still()
        {
            pose = Vector4.zero;
            if (block != null) Send();
        }

        /// <summary>Takes the cape off, for people who never had one, or puts it back on.</summary>
        public void WearCape(bool on) { if (cape != null) cape.gameObject.SetActive(on); }

        public void Apply(WandererLook look, SpeciesEntry entry)
        {
            if (look.Made) return;
            block ??= new MaterialPropertyBlock();
            if (TakesHead) PutOnHead(look, entry.WardrobeFor(look));
            bool helmeted = entry.visor.Length > 0 && !TakesHead;
            block.SetColor(SkinTint, helmeted ? Tint(entry.visor, look.visor) : Tint(entry.skin, look.skin, entry.dyedSkin && string.IsNullOrEmpty(look.person)));
            block.SetColor(ArmourTint, Tint(entry.armour, look.armour));
            block.SetColor(TrimTint, Tint(entry.trim, look.trim));
            block.SetColor(HairTint, Tint(entry.hair, look.hair));

            // The cloth is Erisian magenta underneath, so it is dyed even when the trim keeps its original colour.
            cloth ??= new MaterialPropertyBlock();
            var dye = entry.trim[look.trim > 0 && look.trim < entry.trim.Length ? look.trim : 0];
            if (look.cloak is Color own) { dye = own; WearCape(true); }
            dye.a = 1f;
            cloth.SetColor(TrimTint, dye);

            bool bearded = beard != null && look.beard && entry.CanGrowBeard(look);
            if (beard != null) beard.gameObject.SetActive(bearded);
            if (shaven != null) shaven.gameObject.SetActive(!bearded);
            Look();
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

        /// <summary>A cape cut differently from the one that comes with this body.</summary>
        public void WearCape(Mesh cut) { if (cape != null) cape.GetComponent<MeshFilter>().sharedMesh = cut; }

        /// <summary>A cape in a colour of its own.</summary>
        public void DyeCape(Color colour)
        {
            cloth ??= new MaterialPropertyBlock();
            cloth.SetColor(TrimTint, colour);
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
            Look();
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

        /// <summary>
        /// Takes what was modelled into their hands away from them, so they can carry something else. An arm that was modelled holding a
        /// staff comes down like the other one.
        /// </summary>
        public void EmptyHands()
        {
            foreach (var bone in GetComponentsInChildren<Transform>())
            {
                if (!bone.name.StartsWith("Held_")) continue;
                bone.localScale = Vector3.one * 0.0001f;
                var fore = bone.parent.parent;
                float raised = Vector3.SignedAngle(Vector3.down, Vector3.ProjectOnPlane(transform.InverseTransformDirection(bone.parent.position - fore.position), Vector3.right), Vector3.left);
                if (raised > 45f) fore.rotation = Quaternion.AngleAxis(raised - 12f, transform.right) * fore.rotation;
            }
        }

        /// <summary>The model says which parts of it are cloth, and which only joined a hand to a leg.</summary>
        public bool Painted => painted ??= body is SkinnedMeshRenderer skin && skin.sharedMesh != null && skin.sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color);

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
            block.SetVector(Trailing, Painted ? metres : Vector3.zero);
            cloth?.SetVector(Trailing, metres);
            Send();
        }

        void Send()
        {
            block.SetFloat(Dusk, 0f);
            block.SetVector(FacePose, Vector4.zero);
            Wear(hair);
            block.SetVector(FacePose, pose);
            Wear(face);
            block.SetFloat(Dusk, dusk);
            // Under a head from the wardrobe the body has no part in the face.
            if (TakesHead) block.SetVector(FacePose, Vector4.zero);
            Wear(body); Wear(beard); Wear(shaven);
            if (cape != null) cape.SetPropertyBlock(cloth);
        }

        void Wear(Renderer part) { if (part != null) part.SetPropertyBlock(block); }

        /// <param name="always">The first colour is not what the model already looks like.</param>
        static Color Tint(Color[] palette, int index, bool always = false)
        {
            if (index < 0 || index >= palette.Length) index = 0;
            if (index >= palette.Length || index == 0 && !always) return new Color(1f, 1f, 1f, 0f);
            var colour = palette[index];
            colour.a = 1f;
            return colour;
        }
    }
}
