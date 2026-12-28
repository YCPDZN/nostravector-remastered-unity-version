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

        /// <summary>A ship breaks up: a crack, and then a long low roll.</summary>
        public static AudioClip Blast()
        {
            float low = 0f, mid = 0f;
            return Make("Blast", 2.4f, (t, r) =>
            {
                float w = White(r);
                low += (w - low) * 0.012f; mid += (w - mid) * 0.09f;
                return w * Mathf.Exp(-t * 34f) * 0.7f + mid * Mathf.Exp(-t * 6f) * 1.6f + low * 9f * Mathf.Exp(-t * 1.9f) + Mathf.Sin(t * Mathf.PI * 2f * (62f - 14f * t)) * Mathf.Exp(-t * 3.2f) * 0.8f;
            });
        }

        /// <summary>One bolt from a ship's gun.</summary>
        public static AudioClip Zap()
        {
            float phase = 0f, low = 0f;
            return Make("Zap", 0.30f, (t, r) =>
            {
                phase += (180f + 1500f * Mathf.Exp(-t * 22f)) / Rate;
                float w = White(r);
                low += (w - low) * 0.2f;
                return (Mathf.Sin(phase * Mathf.PI * 2f) + 0.35f * Mathf.Sin(phase * Mathf.PI * 4f)) * Mathf.Exp(-t * 13f) + low * Mathf.Exp(-t * 40f) * 1.2f;
            });
        }

        /// <summary>Something rings off a shield.</summary>
        public static AudioClip Ping() => Make("Ping", 0.42f, (t, r) => (Mathf.Sin(t * Mathf.PI * 2f * 1240f) + 0.6f * Mathf.Sin(t * Mathf.PI * 2f * 1861f) + 0.3f * Mathf.Sin(t * Mathf.PI * 2f * 2790f)) * Mathf.Exp(-t * 11f) + White(r) * Mathf.Exp(-t * 90f) * 0.5f);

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

        /// <summary>A pistol out in the open: a crack, a thump, and what comes back from the ice.</summary>
        public static AudioClip Gunshot()
        {
            float a = 0f;
            return Make("Gunshot", 1.4f, (t, r) =>
            {
                float w = White(r);
                a += (w - a) * Mathf.Lerp(0.85f, 0.05f, Mathf.Clamp01(t * 5f));
                return w * Mathf.Exp(-t * 80f) * 1.2f + a * (Mathf.Exp(-t * 11f) * 1.6f + Mathf.Exp(-t * 3.4f) * 0.35f) + Mathf.Sin(t * Mathf.PI * 2f * 74f * Mathf.Exp(-t * 5f)) * Mathf.Exp(-t * 15f) * 0.9f;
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

        /// <summary>Four bars of what they dance to in the Perihelion: a kick on every beat, a bass between them, and a run of notes over it. 124 beats a minute.</summary>
        public static AudioClip Club()
        {
            const float Beat = 60f / 124f;
            float[] roots = { 55f, 55f, 43.65f, 49f };
            int[] run = { 0, 7, 12, 15, 12, 7, 19, 15, 0, 12, 7, 15, 22, 19, 12, 7 };
            float soft = 0f;
            return Make("Club", Beat * 16f, (t, r) =>
            {
                float beats = t / Beat, on = beats - Mathf.Floor(beats), at = on * Beat, step = beats * 4f - Mathf.Floor(beats * 4f);
                float root = roots[(int)(beats / 4f) % 4];
                float kick = Mathf.Sin(Mathf.PI * 2f * (46f * at + 5.2f * (1f - Mathf.Exp(-at * 34f)))) * Mathf.Exp(-at * 8.5f) * 1.5f;
                float duck = Mathf.Clamp01(on * 2.2f);
                // The bass keeps out of the way of the kick
                float saw = 2f * Mathf.Repeat(root * t, 1f) - 1f + 0.6f * (2f * Mathf.Repeat(root * 1.005f * t, 1f) - 1f);
                soft += (saw * duck * (step < 0.8f ? 1f : 0f) - soft) * 0.10f;
                float note = root * 4f * Mathf.Pow(2f, run[(int)(beats * 4f) % 16] / 12f), pluck = (Mathf.Sin(Mathf.PI * 2f * note * t) + 0.35f * Mathf.Sin(Mathf.PI * 4f * note * t)) * Mathf.Exp(-step * 5f) * 0.26f * duck;
                float hat = White(r) * Mathf.Exp(-Mathf.Repeat(on + 0.5f, 1f) * 17f) * 0.22f, clap = (int)beats % 2 == 1 ? White(r) * Mathf.Exp(-at * 22f) * 0.34f : 0f;
                return kick + soft * 0.8f + pluck + hat + clap;
            }, true);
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

        // ------------------------------------------------------------ storms

        /// <summary>Wind that never quite stops: a low push with a whistle in it.</summary>
        public static AudioClip Gale()
        {
            float a = 0f, b = 0f, low = 0f, band = 0f;
            return Make("Gale", 9f, (t, r) =>
            {
                float gust = 0.62f + 0.24f * Mathf.Sin(t * Mathf.PI * 2f / 4.5f) + 0.14f * Mathf.Sin(t * Mathf.PI * 2f / 1.8f + 1f), w = White(r);
                a += (w - a) * (0.05f + 0.07f * gust); b += (a - b) * 0.010f;
                // The whistle: noise through something that rings, higher the harder it blows
                float ring = 0.030f + 0.030f * gust;
                low += ring * band; band += ring * (w * 0.12f - low - 0.05f * band);
                return (a - b) * gust + band * 0.10f * gust * gust;
            }, true);
        }

        /// <summary>Rain on the ground all around, and single drops near by.</summary>
        public static AudioClip Rain()
        {
            float a = 0f, b = 0f, drop = 0f;
            return Make("Rain", 7f, (t, r) =>
            {
                float w = White(r);
                a += (w - a) * 0.42f; b += (a - b) * 0.09f;
                drop *= 0.994f;
                if (r.NextDouble() < 0.0011) drop = 0.35f + 0.65f * (float)r.NextDouble();
                return (a - b) * 0.55f + w * drop * 0.35f;
            }, true);
        }

        /// <summary>Thunder: it cracks, and then it rolls for a while.</summary>
        public static AudioClip Thunder()
        {
            float low = 0f, mid = 0f, deep = 0f;
            return Make("Thunder", 4.2f, (t, r) =>
            {
                float w = White(r);
                mid += (w - mid) * 0.11f; low += (w - low) * 0.014f; deep += (low - deep) * 0.03f;
                float roll = 0.55f + 0.45f * Mathf.Sin(t * 9f + 2f * Mathf.Sin(t * 3.1f));
                return mid * Mathf.Exp(-t * 7f) * 1.2f + (low * 7f * roll + deep * 9f) * Mathf.Exp(-t * 0.95f) * Mathf.Clamp01(t * 14f);
            });
        }

        /// <summary>The suit warns of the weather: up and down, three times.</summary>
        public static AudioClip Alarm() => Make("Alarm", 1.65f, (t, r) =>
        {
            float u = t % 0.55f, on = Mathf.Clamp01(u * 60f) * Mathf.Clamp01((0.42f - u) * 40f), high = u < 0.21f ? 740f : 554f;
            return on * (Mathf.Sin(t * Mathf.PI * 2f * high) + 0.35f * Mathf.Sin(t * Mathf.PI * 4f * high) + 0.15f * Mathf.Sin(t * Mathf.PI * 6f * high));
        });

        // ------------------------------------------------------------ the night of the lions

        /// <summary>An old telephone in a coat: two bells, twice.</summary>
        public static AudioClip Ring() => Make("Ring", 2.1f, (t, r) =>
        {
            float u = Mathf.Repeat(t, 1.1f), on = u < 0.72f ? Mathf.Clamp01(u * 60f) * Mathf.Clamp01((0.72f - u) * 30f) : 0f;
            float strike = 0.55f + 0.45f * Mathf.Sign(Mathf.Sin(t * Mathf.PI * 2f * 21f));
            return (Mathf.Sin(t * Mathf.PI * 2f * 1046f) * strike + Mathf.Sin(t * Mathf.PI * 2f * 1318f) * (1f - strike * 0.6f) + 0.25f * Mathf.Sin(t * Mathf.PI * 2f * 2637f)) * on;
        });

        /// <summary>A lion. The short one is what it does before it jumps, the pained one when it has been hit.</summary>
        public static AudioClip Roar(int kind)
        {
            float a = 0f, b = 0f, phase = 0f, seconds = kind == 0 ? 1.9f : kind == 1 ? 0.85f : 0.55f;
            return Make(kind == 0 ? "Roar" : kind == 1 ? "Growl" : "Yelp", seconds, (t, r) =>
            {
                float u = t / seconds, bell = kind == 1 ? Mathf.Pow(Mathf.Sin(u * Mathf.PI), 0.7f) : Mathf.Clamp01(t * 14f) * Mathf.Pow(1f - u, kind == 0 ? 1.1f : 1.6f);
                float pitch = kind == 0 ? Mathf.Lerp(118f, 62f, u) + 26f * Mathf.Sin(u * Mathf.PI) : kind == 1 ? 58f + 14f * u : Mathf.Lerp(260f, 130f, u);
                phase += pitch / Rate;
                // The throat: a hard buzz that flutters, with breath in it.
                float buzz = 0f;
                for (int k = 1; k < 9; k++) buzz += Mathf.Sin(phase * Mathf.PI * 2f * k + k * k) / Mathf.Sqrt(k);
                float flutter = 0.62f + 0.38f * Mathf.Sin(t * Mathf.PI * 2f * (kind == 1 ? 27f : 34f) + 2f * Mathf.Sin(t * 19f));
                a += (White(r) - a) * 0.16f; b += (a - b) * 0.03f;
                return (buzz * 0.42f + (a - b) * (kind == 2 ? 1.2f : 2.1f)) * flutter * bell;
            });
        }

        /// <summary>An energy sword is lit, or put out.</summary>
        public static AudioClip Kindle(bool on)
        {
            float phase = 0f, a = 0f, seconds = on ? 0.75f : 0.5f;
            return Make(on ? "Kindle" : "Quench", seconds, (t, r) =>
            {
                float u = t / seconds, bell = on ? Mathf.Clamp01(t * 30f) * Mathf.Pow(1f - u, 0.8f) : Mathf.Clamp01(t * 60f) * (1f - u) * (1f - u);
                phase += (on ? Mathf.Lerp(60f, 128f, Mathf.Clamp01(t * 5f)) : Mathf.Lerp(128f, 38f, u)) / Rate;
                float hum = 0f;
                for (int k = 1; k < 7; k++) hum += Mathf.Sin(phase * Mathf.PI * 2f * k) / k;
                a += (White(r) - a) * 0.55f;
                return hum * bell + a * Mathf.Exp(-t * (on ? 16f : 9f)) * 0.9f;
            });
        }

        /// <summary>It goes through the air: the hum swells and drops as it passes.</summary>
        public static AudioClip Hum()
        {
            float phase = 0f, a = 0f;
            return Make("Hum", 0.42f, (t, r) =>
            {
                float u = t / 0.42f, bell = Mathf.Pow(Mathf.Sin(u * Mathf.PI), 1.4f);
                phase += Mathf.Lerp(168f, 92f, Mathf.SmoothStep(0f, 1f, u)) / Rate;
                float hum = 0f;
                for (int k = 1; k < 8; k++) hum += Mathf.Sin(phase * Mathf.PI * 2f * k) / k;
                a += (White(r) - a) * 0.12f;
                return (hum * 0.8f + a * 1.1f) * bell;
            });
        }

        /// <summary>And it meets something.</summary>
        public static AudioClip Sear()
        {
            float a = 0f, b = 0f;
            return Make("Sear", 0.5f, (t, r) =>
            {
                float w = White(r);
                a += (w - a) * 0.6f; b += (a - b) * 0.12f;
                float crackle = r.NextDouble() < 0.02 ? w * 1.6f : 0f;
                return ((a - b) * 1.3f + crackle) * Mathf.Exp(-t * 9f) + Mathf.Sin(t * Mathf.PI * 2f * 104f) * Mathf.Exp(-t * 13f);
            });
        }
    }
}
