using UnityEngine;

namespace Nostravector
{
    /// <summary>The light in which somebody appears or is gone. It stands for a moment and draws itself together.</summary>
    public class Beam : MonoBehaviour
    {
        const float Lasts = 0.75f, High = 4.2f, Wide = 0.62f;
        static readonly Color Tint = new Color(0.45f, 0.88f, 1f, 0.55f);
        static readonly int ColourId = Shader.PropertyToID("_BaseColor");

        Material clear;
        Light glow;
        float age;

        /// <param name="feet">In the scene.</param>
        public static void Flash(Vector3 feet)
        {
            var b = new GameObject("Beam").AddComponent<Beam>();
            b.transform.position = feet;
            var pen = new Pen();
            pen.Paint(Tint).Tube(Vector3.zero, new Vector3(0f, High, 0f), Wide, Wide * 0.7f, 14, false);
            Shown.Under(b.transform, pen, "Light", false);
            b.clear = new Material(Resources.Load<Material>("Crafting/Plan"));
            foreach (var r in b.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = b.clear;
            b.glow = new GameObject("Glow").AddComponent<Light>();
            b.glow.transform.SetParent(b.transform, false);
            b.glow.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            b.glow.type = LightType.Point;
            b.glow.range = 7f;
            b.glow.color = new Color(Tint.r, Tint.g, Tint.b);
            b.Look();
        }

        void Look()
        {
            float left = 1f - age / Lasts;
            transform.localScale = new Vector3(left, 1f + 0.5f * (1f - left), left);
            clear.SetColor(ColourId, new Color(Tint.r, Tint.g, Tint.b, Tint.a * left));
            glow.intensity = 3f * left;
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= Lasts) Destroy(gameObject); else Look();
        }

        void OnDestroy() => Destroy(clear);
    }
}
