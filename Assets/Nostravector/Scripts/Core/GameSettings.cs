using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Player options. Saved in PlayerPrefs, applied the moment they change.</summary>
    public static class GameSettings
    {
        public static event Action Changed;

        public static readonly int[] FrameLimits = { 30, 60, 120, 144, -1 };
        public static readonly string[] WindowModes = { "Fullscreen", "Borderless", "Windowed" };

        public static float Master { get => F("master", 0.8f); set => Set("master", Mathf.Clamp01(value)); }
        public static float Music { get => F("music", 0.7f); set => Set("music", Mathf.Clamp01(value)); }
        public static float Effects { get => F("effects", 0.8f); set => Set("effects", Mathf.Clamp01(value)); }
        public static float Brightness { get => F("brightness", 0.5f); set => Set("brightness", Mathf.Clamp01(value)); }
        public static int WindowMode { get => I("window", 1); set => Set("window", value, true); }
        public static int Resolution { get => I("resolution", -1); set => Set("resolution", value, true); }
        public static bool VSync { get => I("vsync", 1) == 1; set => Set("vsync", value ? 1 : 0, true); }
        // Phones start at 60 and drop to 30 by themselves when they cannot keep up; see Pace.cs.
        public static int FrameLimit { get => I("limit", Mobile.On ? 1 : 4); set => Set("limit", value, true); }
        /// <summary>Frames a second, or -1 for as many as there can be.</summary>
        public static int FrameRate => FrameLimits[Mathf.Clamp(FrameLimit, 0, FrameLimits.Length - 1)];
        public static int Quality { get => I("quality", RecommendedQuality); set => Set("quality", value, true); }
        public static bool ReducedMotion { get => I("reducedMotion", 0) == 1; set => Set("reducedMotion", value ? 1 : 0, false); }

        /// <summary>From Chapter V on: the blood red of Chapter IV stays. In Chapter IV nobody is asked.</summary>
        public static bool BloodRed { get => I("bloodRed", 0) == 1; set => Set("bloodRed", value ? 1 : 0, false); }

        /// <summary>How often the game writes itself down while it is played.</summary>
        public static readonly string[] AutosaveNames = { "Off", "Every 30 seconds", "Every minute", "Every 90 seconds", "Every 5 minutes", "Every 10 minutes" };
        static readonly float[] autosaves = { float.PositiveInfinity, 30f, 60f, 90f, 300f, 600f };
        public static int Autosave { get => Mathf.Clamp(I("autosave", 3), 0, autosaves.Length - 1); set => Set("autosave", value, false); }
        /// <summary>Seconds from one to the next, and no end of them while it is off.</summary>
        public static float AutosaveEvery => autosaves[Autosave];
        public static bool Autosaves => Autosave > 0;

        /// <summary>How far the view turns with the mouse, and which way it tips. In the middle it is what it was from the start.</summary>
        public static float Mouse { get => F("mouse", 0.5f); set => Set("mouse", Mathf.Clamp01(value)); }
        public static bool InvertY { get => I("invertY", 0) == 1; set => Set("invertY", value ? 1 : 0, false); }
        public static Vector2 MouseTurn { get { float much = Mouse < 0.5f ? Mathf.Lerp(0.2f, 1f, Mouse * 2f) : Mathf.Lerp(1f, 3f, Mouse * 2f - 1f); return new Vector2(much, InvertY ? -much : much); } }

        public static readonly string[] SubtitleSizes = { "Small", "Normal", "Large", "Very large" };
        public static int Subtitles { get => Mathf.Clamp(I("subtitles", 1), 0, SubtitleSizes.Length - 1); set => Set("subtitles", value, false); }

        /// <summary>Something has changed that is kept elsewhere (Keymap.cs).</summary>
        internal static void Announce() => Changed?.Invoke();

        // First launch: pick a tier from video memory. The player's own choice wins afterwards.
        // A phone counts all of its memory as video memory, so there it says nothing.
        static int RecommendedQuality => Mobile.On ? 0 :
            Mathf.Clamp(SystemInfo.graphicsMemorySize >= 5000 ? 2 : SystemInfo.graphicsMemorySize >= 1900 ? 1 : 0, 0, QualitySettings.names.Length - 1);

        static List<Vector2Int> resolutions;
        public static List<Vector2Int> Resolutions
        {
            get
            {
                if (resolutions != null) return resolutions;
                resolutions = new List<Vector2Int>();
                foreach (var r in Screen.resolutions)
                {
                    var size = new Vector2Int(r.width, r.height);
                    if (r.width >= 1024 && !resolutions.Contains(size)) resolutions.Add(size);
                }
                if (resolutions.Count == 0) resolutions.Add(new Vector2Int(Screen.width, Screen.height));
                return resolutions;
            }
        }

        public static int ResolutionIndex
        {
            get
            {
                int saved = Resolution;
                if (saved >= 0 && saved < Resolutions.Count) return saved;
                int native = Resolutions.IndexOf(new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height));
                return native >= 0 ? native : Resolutions.Count - 1;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Changed = null;
            resolutions = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot() => ApplyDisplay();

        public static void ResetToDefaults()
        {
            foreach (var key in new[] { "master", "music", "effects", "brightness", "window", "resolution", "vsync", "limit", "quality", "reducedMotion", "bloodRed", "autosave", "mouse", "invertY", "subtitles" })
                PlayerPrefs.DeleteKey(Prefix + key);
            ApplyDisplay();
            Changed?.Invoke();
        }

        public static void Save() => PlayerPrefs.Save();

        static void ApplyDisplay()
        {
            int quality = Mathf.Clamp(Quality, 0, QualitySettings.names.Length - 1);
            if (QualitySettings.GetQualityLevel() != quality) QualitySettings.SetQualityLevel(quality, true);
            QualitySettings.vSyncCount = VSync && !Mobile.On ? 1 : 0;
            Application.targetFrameRate = FrameRate;

            if (Application.isEditor) return;
            if (Mobile.On) { PhoneGraphics.Begin(quality); return; }
            var size = Resolutions[ResolutionIndex];
            var mode = WindowMode switch
            {
                0 => FullScreenMode.ExclusiveFullScreen,
                1 => FullScreenMode.FullScreenWindow,
                _ => FullScreenMode.Windowed
            };
            if (Screen.width != size.x || Screen.height != size.y || Screen.fullScreenMode != mode)
                Screen.SetResolution(size.x, size.y, mode);
        }

        const string Prefix = "nv.";
        static float F(string key, float fallback) => PlayerPrefs.GetFloat(Prefix + key, fallback);
        static int I(string key, int fallback) => PlayerPrefs.GetInt(Prefix + key, fallback);
        static void Set(string key, float value) { PlayerPrefs.SetFloat(Prefix + key, value); Changed?.Invoke(); }
        static void Set(string key, int value, bool display)
        {
            PlayerPrefs.SetInt(Prefix + key, value);
            if (display) ApplyDisplay();
            Changed?.Invoke();
        }
    }
}
