using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>Hangs what a pen has drawn into the scene, with the materials the rest of the world's gear wears.</summary>
    public static class Shown
    {
        static readonly int Hot = Shader.PropertyToID("_Hot");
        static readonly Dictionary<Color32, Material> lamps = new Dictionary<Color32, Material>();

        /// <summary>One mesh for everything solid and one for each colour of light. Clear them with Strip.</summary>
        public static void Under(Transform parent, Pen pen, string name, bool shadows = true)
        {
            if (!pen.solid.Empty) Mesh(parent, pen.solid.Make(name), Resources.Load<Material>("Planet/Gear"), name, shadows);
            if (!pen.glass.Empty) Mesh(parent, pen.glass.Make(name + " glass"), Resources.Load<Material>("Crafting/Glass"), name + " glass", false);
            foreach (var pair in pen.glows) if (!pair.Value.Empty) Mesh(parent, pair.Value.Make(name + " light"), Lamp(pair.Key), name + " light", false);
        }

        /// <summary>One mesh that goes when its object goes.</summary>
        public static GameObject Mesh(Transform parent, UnityEngine.Mesh mesh, Material material, string name, bool shadows)
        {
            var o = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)) { layer = parent.gameObject.layer };
            o.transform.SetParent(parent, false);
            o.GetComponent<MeshFilter>().sharedMesh = mesh;
            var view = o.GetComponent<MeshRenderer>();
            view.sharedMaterial = material;
            view.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            view.lightProbeUsage = LightProbeUsage.Off;
            view.reflectionProbeUsage = ReflectionProbeUsage.Off;
            o.AddComponent<Drawn>();
            return o;
        }

        /// <summary>The material of a lamp in one colour, shared by everything that shines in it.</summary>
        public static Material Lamp(Color32 colour)
        {
            if (lamps.TryGetValue(colour, out var known) && known != null) return known;
            var lamp = new Material(Resources.Load<Material>("Planet/GearLight")) { name = "Lamp" };
            lamp.SetColor(Hot, ((Color)colour).linear * 2.2f);
            return lamps[colour] = lamp;
        }

        /// <summary>Takes away what Under put there.</summary>
        public static void Strip(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--) if (parent.GetChild(i).TryGetComponent<Drawn>(out var d)) Object.Destroy(d.gameObject);
        }
    }

    /// <summary>A mesh that was made while playing goes when its object goes.</summary>
    public class Drawn : MonoBehaviour
    {
        void OnDestroy() { if (TryGetComponent<MeshFilter>(out var f)) Destroy(f.sharedMesh); }
    }
}
