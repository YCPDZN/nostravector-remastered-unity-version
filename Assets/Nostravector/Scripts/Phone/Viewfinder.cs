using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Nostravector
{
    /// <summary>
    /// The camera of the Nostraphone. It sees what the player sees, without anything that is written across the screen, or it is turned
    /// round and sees the player.
    /// </summary>
    [DefaultExecutionOrder(500)]    // after the view has moved
    public class Viewfinder : MonoBehaviour
    {
        const int Wide = 960, High = 540, SmallWide = 384, SmallHigh = 216;

        Camera view, eye;
        Func<(Vector3 head, float heading)> self;
        RenderTexture picture;

        public RenderTexture Picture => picture;
        /// <summary>True for a picture of oneself.</summary>
        public bool Turned { get; set; }

        /// <param name="self">Where the player's eyes are, and which way they look.</param>
        public static Viewfinder Begin(Camera view, Func<(Vector3 head, float heading)> self)
        {
            var v = new GameObject("Viewfinder").AddComponent<Viewfinder>();
            v.view = view; v.self = self;
            v.gameObject.SetActive(false);
            return v;
        }

        public void Open()
        {
            if (eye == null)
            {
                bool plain = PhoneGraphics.Sparing;
                picture = new RenderTexture(plain ? Wide * 2 / 3 : Wide, plain ? High * 2 / 3 : High, 24, RenderTextureFormat.ARGB32) { name = "Viewfinder", antiAliasing = plain ? 1 : 2 };
                eye = gameObject.AddComponent<Camera>();
                eye.CopyFrom(view);
                var from = view.GetUniversalAdditionalCameraData(); var to = eye.GetUniversalAdditionalCameraData();
                to.renderPostProcessing = from.renderPostProcessing;
                to.renderShadows = from.renderShadows;
            }
            gameObject.SetActive(true);
            Follow();
        }

        public void Shut() => gameObject.SetActive(false);

        void LateUpdate() => Follow();

        void Follow()
        {
            eye.targetTexture = picture;
            eye.aspect = (float)picture.width / picture.height;
            eye.rect = new Rect(0f, 0f, 1f, 1f);
            eye.cullingMask = view.cullingMask;
            eye.nearClipPlane = view.nearClipPlane;
            eye.farClipPlane = view.farClipPlane;
            if (!Turned)
            {
                eye.fieldOfView = view.fieldOfView;
                eye.transform.SetPositionAndRotation(view.transform.position, view.transform.rotation);
                return;
            }
            // At arm's length, a little from above, as everybody does it.
            var (head, heading) = self();
            var ahead = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
            var at = head + ahead * 1.15f + Quaternion.Euler(0f, heading, 0f) * new Vector3(0.22f, 0.14f, 0f);
            eye.fieldOfView = 52f;
            eye.transform.SetPositionAndRotation(at, Quaternion.LookRotation(head + new Vector3(0f, -0.10f, 0f) - at, Vector3.up));
        }

        /// <summary>What it shows right now, as a file in the album. Null when it could not be kept.</summary>
        public string Take()
        {
            var shot = Print(picture.width, picture.height);
            var small = Print(SmallWide, SmallHigh);
            string file = Album.Keep(shot, small);
            Destroy(shot);
            Destroy(small);
            return file;
        }

        Texture2D Print(int wide, int high)
        {
            var before = RenderTexture.active;
            var shot = new Texture2D(wide, high, TextureFormat.RGB24, false);
            // A picture with smoothed edges has to be put together first.
            var flat = RenderTexture.GetTemporary(wide, high, 0, picture.format);
            Graphics.Blit(picture, flat);
            RenderTexture.active = flat;
            shot.ReadPixels(new Rect(0f, 0f, wide, high), 0, 0);
            shot.Apply();
            RenderTexture.active = before;
            RenderTexture.ReleaseTemporary(flat);
            return shot;
        }

        void OnDestroy()
        {
            if (eye != null) eye.targetTexture = null;
            if (picture != null) { picture.Release(); Destroy(picture); }
        }
    }
}
