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

        /// <summary>A phone in a pocket: it buzzes twice, with a small bell above.</summary>
        public static AudioClip Buzz() => Make("Buzz", 0.62f, (t, r) =>
        {
            float beat = Mathf.Repeat(t, 0.26f), on = t < 0.52f && beat < 0.15f ? Mathf.Sin(beat / 0.15f * Mathf.PI) : 0f;
            float motor = Mathf.Sign(Mathf.Sin(t * Mathf.PI * 2f * 156f)) * 0.35f + Mathf.Sin(t * Mathf.PI * 2f * 312f) * 0.3f + White(r) * 0.04f;
            float bell = (Mathf.Sin(t * Mathf.PI * 2f * 1318f) + Mathf.Sin(t * Mathf.PI * 2f * 1976f) * 0.5f) * Mathf.Exp(-t * 9f);
            return motor * on * 0.6f + bell * 0.5f;
        });

        /// <summary>Two blades, or a blade and a shaft.</summary>
        public static AudioClip Clash()
        {
            float a = 0f;
            return Make("Clash", 0.42f, (t, r) =>
            {
                a += (White(r) - a) * 0.6f;
                float ring = 0f;
                foreach (float f in new[] { 1240f, 2075f, 3310f, 4480f }) ring += Mathf.Sin(t * Mathf.PI * 2f * f) * Mathf.Exp(-t * (9f + f * 0.004f));
                return ring * 0.4f + a * Mathf.Exp(-t * 60f) * 1.4f;
            });
        }

        /// <summary>A blow knocked aside at the right moment.</summary>
        public static AudioClip Parry() => Make("Parry", 0.95f, (t, r) =>
        {
            float ring = 0f;
            foreach (float f in new[] { 1660f, 2490f, 3735f, 5210f }) ring += Mathf.Sin(t * Mathf.PI * 2f * f * (1f + 0.002f * Mathf.Sin(t * 40f))) * Mathf.Exp(-t * (3.2f + f * 0.0008f));
            return ring + White(r) * Mathf.Exp(-t * 90f) * 2f;
        });

        /// <summary>A blow that got through.</summary>
        public static AudioClip Thud()
        {
            float a = 0f;
            return Make("Thud", 0.30f, (t, r) =>
            {
                a += (White(r) - a) * 0.18f;
                return Mathf.Sin(t * Mathf.PI * 2f * 88f * Mathf.Exp(-t * 5f)) * Mathf.Exp(-t * 15f) + a * Mathf.Exp(-t * 24f) * 1.8f;
            });
        }

        /// <summary>The flash counter: the air is cut, and then it rings.</summary>
        public static AudioClip Flash()
        {
            float a = 0f, b = 0f;
            return Make("Flash", 1.3f, (t, r) =>
            {
                a += (White(r) - a) * 0.75f;
                b += (a - b) * 0.25f;
                float ring = 0f;
                foreach (float f in new[] { 880f, 1318f, 2637f, 3951f }) ring += Mathf.Sin(t * Mathf.PI * 2f * f);
                return (a - b) * Mathf.Exp(-t * 16f) * 2.2f + ring * 0.3f * Mathf.Min(1f, t * 14f) * Mathf.Exp(-t * 3.4f);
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

        /// <summary>Between two stations: a hiss, and a whistle that slides through it.</summary>
        public static AudioClip Tuning()
        {
            float a = 0f;
            return Make("Tuning", 0.5f, (t, r) =>
            {
                a += (White(r) - a) * 0.5f;
                return (a * 0.9f + 0.2f * Mathf.Sin(Mathf.PI * 2f * (2100f * t - 1700f * t * t))) * Mathf.Clamp01(t * 60f) * Mathf.Clamp01((0.5f - t) * 7f);
            });
        }

        // ------------------------------------------------------------ the ferry, and what follows

        /// <summary>One beat of a heart: two dull strokes.</summary>
        public static AudioClip Heart() => Make("Heart", 0.62f, (t, r) =>
        {
            float Stroke(float at, float hard) { float u = t - at; return u < 0f ? 0f : hard * Mathf.Sin(u * 2f * Mathf.PI * (46f + 26f * Mathf.Exp(-u * 26f))) * Mathf.Exp(-u * 15f) * Mathf.Clamp01(u * 160f); }
            return Stroke(0f, 1f) + Stroke(0.21f, 0.62f);
        });

        /// <summary>Ears that ring.</summary>
        public static AudioClip Ringing() => Make("Ringing", 3f, (t, r) => (Mathf.Sin(t * Mathf.PI * 2f * 3400f) + 0.45f * Mathf.Sin(t * Mathf.PI * 2f * 3407f) + 0.2f * Mathf.Sin(t * Mathf.PI * 2f * 5100f)) * 0.5f, true);

        /// <summary>The suit's monitor when there is nothing left to count.</summary>
        public static AudioClip Flatline() => Make("Flatline", 1f, (t, r) => Mathf.Sin(t * Mathf.PI * 2f * 880f) + 0.18f * Mathf.Sin(t * Mathf.PI * 2f * 1760f), true);

        /// <summary>Breath that is forced out: a cough, or a gasp when it is slow.</summary>
        public static AudioClip Gasp(bool cough)
        {
            float a = 0f, b = 0f, seconds = cough ? 0.42f : 0.75f;
            return Make(cough ? "Cough" : "Gasp", seconds, (t, r) =>
            {
                float bell = cough ? Mathf.Clamp01(t * 90f) * Mathf.Exp(-t * 11f) + 0.45f * Mathf.Clamp01((t - 0.17f) * 70f) * Mathf.Exp(-Mathf.Max(0f, t - 0.17f) * 13f) : Mathf.Pow(Mathf.Sin(Mathf.Clamp01(t / seconds) * Mathf.PI), 1.6f);
                a += (White(r) - a) * (cough ? 0.20f : 0.32f); b += (a - b) * 0.05f;
                return ((a - b) + (cough ? 0.5f * b * Mathf.Sin(t * Mathf.PI * 2f * 118f) : 0f)) * bell;
            });
        }

        /// <summary>A ship's horn, two notes at once.</summary>
        public static AudioClip Horn() => Make("Horn", 2.6f, (t, r) =>
        {
            float bell = Mathf.Clamp01(t * 7f) * Mathf.Clamp01((2.6f - t) * 2.4f), sum = 0f;
            foreach (float f in new[] { 98f, 123.5f }) for (int k = 1; k < 7; k++) sum += Mathf.Sin(t * Mathf.PI * 2f * f * k + k) / k;
            return sum * bell;
        });

        /// <summary>The engine under the deck.</summary>
        public static AudioClip Engine()
        {
            float low = 0f;
            return Make("Engine", 2f, (t, r) =>
            {
                low += (White(r) - low) * 0.05f;
                return Mathf.Sin(t * Mathf.PI * 2f * 34f) + 0.5f * Mathf.Sin(t * Mathf.PI * 2f * 68f + 1f) + 0.9f * low * (1f + 0.6f * Mathf.Sin(t * Mathf.PI * 2f * 8f));
            }, true);
        }

        /// <summary>The sea along the side of something.</summary>
        public static AudioClip Waves()
        {
            float a = 0f, b = 0f;
            return Make("Waves", 6f, (t, r) =>
            {
                a += (White(r) - a) * 0.12f; b += (a - b) * 0.012f;
                return (a - b) * (0.45f + 0.35f * Mathf.Sin(t * Mathf.PI * 2f / 3f) + 0.2f * Mathf.Sin(t * Mathf.PI * 2f / 2f + 1f));
            }, true);
        }

        /// <summary>A long blade that turns over and over in the air.</summary>
        public static AudioClip Whirl()
        {
            float a = 0f, b = 0f;
            return Make("Whirl", 1f, (t, r) =>
            {
                float turn = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(t * Mathf.PI * 2f * 5f), 2.2f);
                a += (White(r) - a) * (0.08f + 0.30f * turn); b += (a - b) * 0.06f;
                return (a - b) * (0.15f + turn);
            }, true);
        }
    }
}
