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
    }
}
