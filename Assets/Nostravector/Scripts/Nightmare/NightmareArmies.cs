using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Those who send armies into a nightmare. Every people has a file of its own in Resources/Nightmare/Crowd. The zealots are Taredesibans in black and red, and the tribes are the Conqrix before they had an empire: bronze and steel, with amber in the pipes. The Haecans are the Grob of one city, in what they wore to work.</summary>
    public enum Army { Minotaurus, Conqrix, Hamadalian, Taredesiban, Zealot, Grob, Oilkoumene, Tribes, Haecan, Chompy, Erisian }

    /// <summary>Somebody in the ranks: who, where, how large they are next to the others of their people, and what they do.</summary>
    public struct Post
    {
        public Army army;
        public Vector3 at;
        public float turn, size;
        /// <summary>Which of the colours of their people they have, and how they stand: "StandA", "StandB", and for the Minotaurus "Roar" and "Low", for the Conqrix "Kneel".</summary>
        public int look;
        public string pose, arms;
        /// <summary>The fire in them is out.</summary>
        public bool cold;
    }

    public static partial class NightmareSets
    {
        /// <summary>Whoever stands in the place that is being drawn. Build takes them from here.</summary>
        public static readonly List<Post> Posts = new List<Post>();

        static void Muster(Pen pen, Army army, Vector3 at, float turn, float from, float to, string pose, string arms = "", bool cold = false) =>
            Posts.Add(new Post { army = army, at = at, turn = turn, size = pen.Next(from, to), look = Posts.Count * 7 % 5, pose = pose, arms = arms, cold = cold });
    }

    /// <summary>
    /// Armies made of the same models as everybody else. A model has about a hundred thousand triangles, so those in the ranks are copies
    /// with a tenth of them, in a handful of poses, that wear the materials and the colours of the originals. They only sway a little.
    /// The files were made from the ones in Art; the Hamadalians are Flacario's model.
    /// </summary>
    public class Crowd : MonoBehaviour
    {
        /// <summary>What one kind of soldier is painted with, part by part.</summary>
        class Kit { public readonly Dictionary<string, (Material skin, MaterialPropertyBlock warm, MaterialPropertyBlock cold)> parts = new Dictionary<string, (Material, MaterialPropertyBlock, MaterialPropertyBlock)>(); public bool beard; }

        static readonly int Glow = Shader.PropertyToID("_Glow");
        static readonly Dictionary<(Army, int), Kit> kits = new Dictionary<(Army, int), Kit>();
        static SpeciesCatalog catalog;

        struct Man { public Transform it; public Quaternion stands; public float seed; }
        Man[] men;

        /// <summary>Has to be told where the species are before the first place is built.</summary>
        public static void From(SpeciesCatalog all) { catalog = all; kits.Clear(); }

        static GameObject Models(Army army) => Resources.Load<GameObject>("Nightmare/Crowd/" + (army switch { Army.Zealot => Army.Taredesiban, Army.Tribes => Army.Conqrix, Army.Haecan => Army.Grob, _ => army }));

        public static void Begin(Transform parent, List<Post> posts)
        {
            if (catalog == null || posts.Count == 0) return;
            var crowd = new GameObject("The armies").AddComponent<Crowd>();
            crowd.transform.SetParent(parent, false);
            var men = new List<Man>();
            var arms = new Dictionary<string, Transform>();
            for (int i = 0; i < posts.Count; i++)
            {
                // A phone draws every second one of those further back.
                var post = posts[i];
                if (PhoneGraphics.Sparing && (i & 1) == 1 && new Vector2(post.at.x, post.at.z).magnitude > 11f) continue;
                var man = new GameObject(post.army.ToString()).transform;
                man.SetParent(crowd.transform, false);
                man.localPosition = post.at;
                man.localRotation = Quaternion.Euler(0f, post.turn, 0f);
                man.localScale = Vector3.one * post.size;
                if (!Dress(man, post.army, post.look, post.pose, post.cold, !PhoneGraphics.Sparing)) { Destroy(man.gameObject); continue; }
                if (post.arms.Length > 0) Arm(man, post, arms, crowd.transform);
                men.Add(new Man { it = man, stands = man.localRotation, seed = i * 1.7f });
            }
            crowd.men = men.ToArray();
        }

        /// <summary>Puts the parts of one pose under somebody. False if their people have no file, or no such pose.</summary>
        static bool Dress(Transform man, Army army, int look, string pose, bool cold, bool shadows)
        {
            var models = Models(army);
            var kit = Of(army, look);
            if (models == null || kit == null) return false;
            bool any = false;
            foreach (var from in models.GetComponentsInChildren<MeshFilter>(true))
            {
                int k = from.name.IndexOf('_');
                if (k < 0 || from.name.Substring(0, k) != pose) continue;
                string part = from.name.Substring(k + 1);
                if (part == (kit.beard ? "Bare" : "Beard")) continue;
                var o = Part(man, models.transform, from, kit, part, cold, shadows);
                any |= o != null;
            }
            return any;
        }

        static Transform Part(Transform under, Transform root, MeshFilter from, Kit kit, string part, bool cold, bool shadows)
        {
            // Wings and everything else that has no material of its own wears the one of the body.
            if (!kit.parts.TryGetValue(part, out var paint) && !kit.parts.TryGetValue("Body", out paint)) return null;
            var o = new GameObject(part, typeof(MeshFilter), typeof(MeshRenderer)).transform;
            o.SetParent(under, false);
            var way = root.worldToLocalMatrix * from.transform.localToWorldMatrix;
            o.localPosition = way.GetColumn(3);
            o.localRotation = way.rotation;
            o.localScale = way.lossyScale;
            o.GetComponent<MeshFilter>().sharedMesh = from.sharedMesh;
            var view = o.GetComponent<MeshRenderer>();
            view.sharedMaterial = paint.skin;
            view.SetPropertyBlock(cold ? paint.cold : paint.warm);
            view.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            view.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            view.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            return o;
        }

        // ------------------------------------------------------------ what they wear

        static Kit Of(Army army, int look)
        {
            if (kits.TryGetValue((army, look), out var known)) return known;
            var kit = new Kit { beard = army == Army.Chompy || (army == Army.Taredesiban || army == Army.Zealot) && look % 2 == 1 };
            GameObject model = null;
            WandererBody body = null;
            // Asleep, so nothing on them wakes up: they are only here to be looked at.
            var room = new GameObject("Wardrobe");
            room.SetActive(false);
            if (army == Army.Hamadalian)
            {
                model = Resources.Load<GameObject>("Nightmare/Cast/Legionary");
                if (model == null) Debug.LogWarning("The nightmare has no body for \"Legionary\". Use Tools > Nostravector > Rebuild the war's people.");
            }
            else
            {
                var kind = army switch { Army.Minotaurus => Species.Minotaurus, Army.Conqrix or Army.Tribes => Species.Conqrix, Army.Grob or Army.Haecan => Species.Grob, Army.Oilkoumene => Species.Oilkoumene, Army.Chompy => Species.Chompy, Army.Erisian => Species.Erisian, _ => Species.Taredesiban };
                var who = new WandererLook { species = kind, beard = kit.beard };
                // The Minotaurus come in every colour that rock and flame can make, and most of them are red.
                if (army == Army.Minotaurus) { who.skin = new[] { 0, 5, 0, 1, 6 }[look % 5]; who.hair = new[] { 0, 1, 4, 5, 3 }[look % 5]; }
                if (army == Army.Grob) who.skin = new[] { 0, 1, 0, 3, 2 }[look % 5];
                if (army == Army.Haecan) who.skin = new[] { 0, 2, 1, 5, 0 }[look % 5];
                if (army == Army.Chompy) who.hair = new[] { 0, 1, 2, 4, 0 }[look % 5];
                body = Instantiate(catalog.BodyFor(who), room.transform);
                body.Apply(who, catalog[kind]);
                var (plate, trim) = army switch
                {
                    Army.Minotaurus => (0x3A2C28, 0xFF7A30),
                    Army.Conqrix => (look % 2 == 0 ? 0x423932 : 0x3A3F4B, 0x774781),
                    Army.Zealot => (0x1A1418, 0xC81A18),
                    Army.Oilkoumene => (look % 2 == 0 ? 0x24202E : 0x2C2438, 0x8A4DFF),
                    Army.Tribes => (look % 3 == 0 ? 0x6E5444 : look % 3 == 1 ? 0x5A5148 : 0x5E6470, 0xE8962E),
                    Army.Grob => (look % 2 == 0 ? 0x2A2C34 : 0x33363E, 0x4C8E67),
                    Army.Haecan => (new[] { 0x6E6252, 0x5C5A50, 0x7A6A4E, 0x545864, 0x66503E }[look % 5], 0x8A8272),
                    Army.Chompy => (look % 2 == 0 ? 0x2A2434 : 0x3A2A4E, 0xC9A24A),
                    Army.Erisian => (look % 2 == 0 ? 0x4A5A78 : 0x5A6688, 0xA9DCFF),
                    _ => (0x35385A, 0x59E7E1)
                };
                body.Dye(Items.Hex(plate), Items.Hex(trim));
                model = body.gameObject;
            }
            if (model != null)
                foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    MaterialPropertyBlock warm = new MaterialPropertyBlock(), cold = new MaterialPropertyBlock();
                    if (body != null) { skin.GetPropertyBlock(warm); skin.GetPropertyBlock(cold); }
                    cold.SetFloat(Glow, 0.10f);
                    kit.parts[skin.name] = (skin.sharedMaterial, warm, cold);
                }
            Destroy(room);
            return kits[(army, look)] = kit.parts.Count > 0 ? kit : null;
        }

        /// <summary>Where the right hand is in each pose, in metres: to the side, up, and forward.</summary>
        static Vector3 Palm(Army army, bool ready) => army switch
        {
            Army.Oilkoumene => ready ? new Vector3(0.530f, 1.104f, 0.361f) : new Vector3(0.478f, 0.976f, 0.189f),
            Army.Conqrix or Army.Tribes => ready ? new Vector3(0.821f, 1.673f, 0.334f) : new Vector3(0.776f, 1.410f, 0.244f),
            Army.Hamadalian => ready ? new Vector3(0.506f, 1.154f, 0.472f) : new Vector3(0.455f, 0.979f, 0.353f),
            Army.Chompy => ready ? new Vector3(0.380f, 1.275f, 0.551f) : new Vector3(0.380f, 1.037f, 0.396f),
            Army.Erisian => ready ? new Vector3(0.343f, 1.258f, 0.591f) : new Vector3(0.343f, 1.021f, 0.441f),
            Army.Grob or Army.Haecan => ready ? new Vector3(0.474f, 1.077f, 0.459f) : new Vector3(0.538f, 0.912f, 0.206f),
            Army.Taredesiban or Army.Zealot => ready ? new Vector3(0.422f, 1.070f, 0.479f) : new Vector3(0.478f, 0.913f, 0.231f),
            _ => new Vector3(0.535f, 0.917f, 0.764f)
        };

        static void Arm(Transform man, Post post, Dictionary<string, Transform> made, Transform keep)
        {
            var (grip, matter) = Arms.Of(post.arms);
            if (matter == null) return;
            // One of each kind is drawn, and everybody else has a copy of it.
            if (!made.TryGetValue(post.arms, out var first))
            {
                first = new GameObject("Arm").transform;
                first.SetParent(keep, false);
                var pen = new Pen();
                Arms.Draw(pen, grip, matter);
                Shown.Under(first, pen, "Arm");
                first.gameObject.SetActive(false);
                made[post.arms] = first;
            }
            bool ready = post.pose == "StandB";
            var arm = Instantiate(first, man, false);
            arm.localPosition = Palm(post.army, ready);
            arm.localRotation = grip == Grip.Spear ? Quaternion.LookRotation(ready ? new Vector3(0.06f, 0.80f, 0.60f) : new Vector3(0.05f, 0.99f, 0.08f), Vector3.back) : Quaternion.LookRotation(new Vector3(0.10f, ready ? 0.55f : -0.40f, 0.85f), Vector3.up);
            arm.localScale = Vector3.one * (post.army == Army.Conqrix || post.army == Army.Tribes ? 1.25f : 1.05f);
            arm.gameObject.SetActive(true);
        }

        /// <summary>Nobody stands quite still.</summary>
        void Update()
        {
            if (men == null) return;
            float t = Time.time;
            foreach (var m in men) m.it.localRotation = m.stands * Quaternion.Euler(0.7f * Mathf.Sin(t * 1.3f + m.seed), 1.6f * Mathf.Sin(t * 0.47f + m.seed * 2.3f), 0.5f * Mathf.Sin(t * 0.9f + m.seed * 1.7f));
        }

        // ------------------------------------------------------------ in the air

        /// <summary>One of the Minotaurus as they fly, under this. Gives back both wings, or null if they cannot be had.</summary>
        public static (Transform left, Transform right)? Flyer(Transform under, int look)
        {
            var models = catalog != null ? Models(Army.Minotaurus) : null;
            var kit = models != null ? Of(Army.Minotaurus, look) : null;
            if (kit == null) return null;
            Transform left = null, right = null;
            foreach (var from in models.GetComponentsInChildren<MeshFilter>(true))
            {
                if (!from.name.StartsWith("Fly_")) continue;
                string part = from.name.Substring(4);
                bool wing = part.StartsWith("Wing");
                var hinge = under;
                if (wing)
                {
                    // It turns where it meets the shoulder, and the file has its middle there.
                    hinge = new GameObject(part).transform;
                    hinge.SetParent(under, false);
                    hinge.localPosition = (models.transform.worldToLocalMatrix * from.transform.localToWorldMatrix).GetColumn(3);
                    if (part == "WingL") left = hinge; else right = hinge;
                }
                var it = Part(hinge, models.transform, from, kit, part, false, false);
                if (it != null && wing) it.localPosition = Vector3.zero;
            }
            return left != null && right != null ? (left, right) : ((Transform, Transform)?)null;
        }
    }
}
