using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A little stage of its own for the alignment chart, high above the world where nothing else is: one figure, life-size, turning
    /// slowly from side to side, and a camera that films it into a picture.
    /// </summary>
    public class Portrait : MonoBehaviour
    {
        /// <summary>A layer nobody else uses, so no snow and no hills get into the picture.</summary>
        const int Layer = 30;
        static readonly Color Back = new Color(0.028f, 0.034f, 0.05f, 1f);

        readonly Dictionary<string, PrologueActor> cast = new Dictionary<string, PrologueActor>();
        Camera eye;
        PrologueActor now;
        float clock, close;

        public RenderTexture Picture { get; private set; }
        /// <summary>The camera comes in for their face.</summary>
        public bool Near { get; set; }

        public static Portrait Begin(int wide, int high)
        {
            var p = new GameObject("Portrait").AddComponent<Portrait>();
            p.transform.position = new Vector3(0f, 2400f, 0f);
            p.Picture = new RenderTexture(wide, high, 24, RenderTextureFormat.ARGB32) { antiAliasing = PhoneGraphics.Sparing ? 2 : 4, name = "Portrait" };
            p.eye = new GameObject("Portrait Camera").AddComponent<Camera>();
            p.eye.transform.SetParent(p.transform, false);
            p.eye.clearFlags = CameraClearFlags.SolidColor;
            p.eye.backgroundColor = Back;
            p.eye.cullingMask = 1 << Layer;
            p.eye.nearClipPlane = 0.1f;
            p.eye.farClipPlane = 14f;
            p.eye.fieldOfView = 30f;
            p.eye.allowHDR = false;
            p.eye.targetTexture = p.Picture;
            p.Lamp(new Vector3(1.7f, 2.9f, 2.9f), new Color(1f, 0.97f, 0.92f), 17f);
            p.Lamp(new Vector3(-2.3f, 2.4f, -2.2f), new Color(0.62f, 0.86f, 1f), 13f);
            p.Lamp(new Vector3(-2.2f, 1.1f, 2.6f), new Color(0.80f, 0.86f, 1f), 5f);
            return p;
        }

        void Lamp(Vector3 at, Color colour, float strength)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = at;
            lamp.type = LightType.Point;
            lamp.color = colour;
            lamp.intensity = strength;
            lamp.range = 9f;
            lamp.cullingMask = 1 << Layer;
        }

        /// <param name="dress">Puts them together, the first time they are asked for.</param>
        public void Show(string id, Func<Transform, PrologueActor> dress, float dusk)
        {
            if (now != null) now.gameObject.SetActive(false);
            if (!cast.TryGetValue(id, out now))
            {
                cast[id] = now = dress(transform);
                foreach (var t in now.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layer;
                now.pace = 0f;
                now.terrain = (_, _) => transform.position.y;
            }
            now.gameObject.SetActive(true);
            now.Body.Darken(dusk);
            clock = 0f;
            Pose(0f);
        }

        /// <summary>Somebody whose looks are still being chosen. They keep turning where they were, whatever they put on.</summary>
        public void Dress(WandererLook look, SpeciesCatalog catalog, float dusk)
        {
            const string Draft = "draft";
            float at = clock;
            if (cast.TryGetValue(Draft, out var before))
            {
                cast.Remove(Draft);
                if (now == before) now = null;
                before.gameObject.SetActive(false);
                Destroy(before.gameObject);
            }
            Show(Draft, stage => PrologueActor.Cast("Draft", look, catalog, stage), dusk);
            clock = at;
        }

        void LateUpdate() { if (now != null) Pose(Mathf.Min(Time.unscaledDeltaTime, 0.05f)); }

        void Pose(float dt)
        {
            clock += dt;
            float high = now.Body.Height;
            close = Mathf.MoveTowards(close, Near ? 1f : 0f, dt / 0.7f);
            float k = Mathf.SmoothStep(0f, 1f, close);
            eye.transform.localPosition = new Vector3(0f, high * Mathf.Lerp(0.56f, 0.90f, k), high * Mathf.Lerp(2.35f, 0.95f, k));
            eye.transform.localRotation = Quaternion.LookRotation(new Vector3(0f, high * Mathf.Lerp(0.50f, 0.86f, k), 0f) - eye.transform.localPosition, Vector3.up);
            now.ground = transform.position;
            now.yaw = Mathf.Sin(clock * 0.35f) * 31f;
            now.Pose(dt);
        }

        void OnDestroy()
        {
            if (eye != null) eye.targetTexture = null;
            if (Picture != null) { Picture.Release(); Destroy(Picture); }
        }
    }
}
