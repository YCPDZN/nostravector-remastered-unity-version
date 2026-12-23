using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Small sounds that are made up instead of recorded: the jetpack, blows, water and breaking stone.</summary>
    public static class Sounds
    {
        const int Rate = 44100;

        static AudioClip Make(string name, float seconds, Func<float, System.Random, float> at, bool loops = false)
        {
            int n = (int)(seconds * Rate), join = loops ? Rate / 10 : 0;
            var raw = new float[n + join];
            var random = new System.Random(name.GetHashCode());
            float top = 0.001f;
            for (int i = 0; i < raw.Length; i++) { raw[i] = at(i / (float)Rate, random); top = Mathf.Max(top, Mathf.Abs(raw[i])); }
            // The end of a loop is folded into its beginning.
            for (int i = 0; i < join; i++) { float w = i / (float)join; raw[i] = raw[i] * w + raw[n + i] * (1f - w); }
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = raw[i] / top * 0.9f;
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float White(System.Random r) => (float)r.NextDouble() * 2f - 1f;

        public static AudioClip Jet()
        {
            float low = 0f, mid = 0f;
            return Make("Jet", 2f, (t, r) =>
            {
                float w = White(r);
                low += (w - low) * 0.035f;
                mid += (w - mid) * 0.22f;
                return low * 2.6f + (mid - low) * 0.42f + Mathf.Sin(t * Mathf.PI * 2f * 58f) * 0.07f;
            }, true);
        }

        public static AudioClip Swing()
        {
            float a = 0f, b = 0f;
            return Make("Swing", 0.26f, (t, r) =>
            {
                float bell = Mathf.Sin(Mathf.Clamp01(t / 0.26f) * Mathf.PI), k = 0.05f + 0.22f * bell;
                a += (White(r) - a) * k;
                b += (a - b) * k * 0.5f;
                return (a - b) * bell * bell;
            });
        }

        public static AudioClip Smash()
        {
            float a = 0f;
            return Make("Smash", 0.8f, (t, r) =>
            {
                a += (White(r) - a) * Mathf.Lerp(0.5f, 0.06f, Mathf.Clamp01(t * 3f));
                float rubble = r.NextDouble() < 0.0016 * Mathf.Exp(-t * 3f) * 4f ? White(r) * 2f : 0f;
                return a * Mathf.Exp(-t * 9f) * 1.6f + Mathf.Sin(t * 420f * Mathf.Exp(-t * 7f)) * Mathf.Exp(-t * 14f) + rubble * Mathf.Exp(-t * 3f);
            });
        }

        public static AudioClip Splash()
        {
            float a = 0f, b = 0f;
            return Make("Splash", 0.7f, (t, r) =>
            {
                a += (White(r) - a) * 0.30f;
                b += (a - b) * 0.05f;
                return (a - b) * Mathf.Min(1f, t * 40f) * Mathf.Exp(-t * 6.5f);
            });
        }

        /// <summary>The rover's engine at an even pace. Its pitch follows the speed.</summary>
        public static AudioClip Motor()
        {
            float low = 0f;
            return Make("Motor", 2f, (t, r) =>
            {
                low += (White(r) - low) * 0.12f;
                float hum = Mathf.Sin(t * Mathf.PI * 2f * 46f) + 0.6f * Mathf.Sin(t * Mathf.PI * 2f * 92f + 0.6f) + 0.35f * Mathf.Sin(t * Mathf.PI * 2f * 138f);
                return hum * (0.85f + 0.15f * Mathf.Sin(t * Mathf.PI * 2f * 23f)) + low * 1.4f;
            }, true);
        }

        /// <summary>Something was put up, or put together.</summary>
        public static AudioClip Build()
        {
            float a = 0f;
            return Make("Build", 0.34f, (t, r) =>
            {
                float knock = Mathf.Exp(-t * 34f) + 0.7f * Mathf.Exp(-Mathf.Abs(t - 0.13f) * 46f) * (t > 0.13f ? 1f : 0f);
                a += (White(r) - a) * 0.35f;
                return (Mathf.Sin(t * 1180f) * 0.5f + Mathf.Sin(t * 760f) * 0.6f + a) * knock;
            });
        }

        /// <summary>The teleporter: a tone that climbs and falls apart.</summary>
        public static AudioClip Warp() => Make("Warp", 1.6f, (t, r) =>
        {
            float bell = Mathf.Min(1f, t * 3f) * Mathf.Exp(-Mathf.Max(0f, t - 0.7f) * 4.5f), up = 180f * t + 260f * t * t;
            return (Mathf.Sin(up * Mathf.PI * 2f) + 0.5f * Mathf.Sin(up * Mathf.PI * 3.01f) + 0.25f * Mathf.Sin(up * Mathf.PI * 4.98f) + White(r) * 0.12f) * bell;
        });

        /// <summary>The suit's own warning.</summary>
        public static AudioClip Beep() => Make("Beep", 0.42f, (t, r) => (t < 0.14f || t > 0.2f && t < 0.34f ? 1f : 0f) * (Mathf.Sin(t * Mathf.PI * 2f * 988f) + 0.3f * Mathf.Sin(t * Mathf.PI * 2f * 1976f)));
    }
}
