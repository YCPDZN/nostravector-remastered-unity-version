using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nostravector
{
    public enum MenuShot { Arrival, Main, Settings, Credits, Launch, Create, Portrait, File }

    /// <summary>Glides between framed shots, with handheld drift and a little pointer parallax.</summary>
    [RequireComponent(typeof(Camera))]
    public class MenuCamera : MonoBehaviour
    {
        [Serializable]
        public struct Shot
        {
            public MenuShot id;
            public Vector3 position;
            public Vector3 euler;
            public float fieldOfView;
            public float seconds;
            [Tooltip("How much the shot rises and falls with the wanderer's height.")] public float follow;
        }

        [SerializeField] Shot[] shots;
        [SerializeField] float driftMeters = 0.045f;
        [SerializeField] float parallaxMeters = 0.16f;

        Camera cam;
        Vector3 fromPosition, position;
        Quaternion fromRotation, rotation;
        float fromFov, fov, progress = 1f;
        Shot target;
        Vector2 parallax;
        float lift, follow, fromFollow;

        /// <summary>Height of whoever is standing on the ridge, in metres.</summary>
        public float SubjectHeight { get; set; } = 1.85f;
        public MenuShot Current => target.id;
        /// <summary>Somebody else frames the picture for now. The shots wait.</summary>
        public (Vector3 eye, Quaternion look, float angle)? Held { get; set; }

        void Awake()
        {
            cam = GetComponent<Camera>();
            Cut(MenuShot.Main);
        }

        public void Cut(MenuShot shot)
        {
            target = Find(shot);
            position = target.position;
            rotation = Quaternion.Euler(target.euler);
            fov = target.fieldOfView;
            follow = target.follow;
            progress = 1f;
        }

        public void Move(MenuShot shot)
        {
            fromPosition = position; fromRotation = rotation; fromFov = fov; fromFollow = follow;
            target = Find(shot);
            progress = 0f;
        }

        /// <summary>Where a shot is taken from.</summary>
        public (Vector3 eye, Quaternion look, float angle) Frames(MenuShot shot) { var s = Find(shot); return (s.position, Quaternion.Euler(s.euler), s.fieldOfView); }

        Shot Find(MenuShot shot)
        {
            foreach (var s in shots) if (s.id == shot) return s;
            throw new InvalidOperationException($"MenuCamera has no shot '{shot}'.");
        }

        void LateUpdate()
        {
            bool still = GameSettings.ReducedMotion;
            float dt = Time.unscaledDeltaTime;
            if (progress < 1f)
            {
                float seconds = still && target.id != MenuShot.Launch ? 0.6f : target.id == MenuShot.Launch ? MainMenuController.LaunchTime : target.seconds;
                progress = Mathf.Min(1f, progress + dt / Mathf.Max(seconds, 0.01f));
                float e = target.id == MenuShot.Launch
                    ? progress * progress * progress
                    : progress * progress * progress * (progress * (progress * 6f - 15f) + 10f);
                position = Vector3.Lerp(fromPosition, target.position, e);
                rotation = Quaternion.Slerp(fromRotation, Quaternion.Euler(target.euler), e);
                fov = Mathf.Lerp(fromFov, target.fieldOfView, e);
                follow = Mathf.Lerp(fromFollow, target.follow, e);
            }

            if (Held is { } held) { position = held.eye; rotation = held.look; fov = held.angle; follow = 0f; }

            lift = Mathf.Lerp(lift, (SubjectHeight - 1.85f) * 0.92f, 1f - Mathf.Exp(-5f * dt));

            Vector2 pointer = Vector2.zero;
            if (!still && Application.isFocused && Mouse.current != null)
            {
                Vector2 p = Mouse.current.position.ReadValue();
                pointer = new Vector2(Mathf.Clamp(p.x / Screen.width * 2f - 1f, -1f, 1f), Mathf.Clamp(p.y / Screen.height * 2f - 1f, -1f, 1f));
            }
            parallax = Vector2.Lerp(parallax, pointer, 1f - Mathf.Exp(-2.2f * dt));

            float t = Time.unscaledTime * 0.13f;
            Vector3 drift = still ? Vector3.zero : new Vector3(
                Mathf.PerlinNoise(t, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, t) - 0.5f, Mathf.PerlinNoise(t, t + 5f) - 0.5f) * 2f * driftMeters;
            Vector3 local = drift + new Vector3(parallax.x, parallax.y * 0.5f, 0f) * parallaxMeters;
            transform.SetPositionAndRotation(
                position + Vector3.up * (lift * follow) + rotation * local,
                rotation * Quaternion.Euler(-parallax.y * 0.35f, parallax.x * 0.6f, 0f));
            cam.fieldOfView = fov;
        }
    }
}
