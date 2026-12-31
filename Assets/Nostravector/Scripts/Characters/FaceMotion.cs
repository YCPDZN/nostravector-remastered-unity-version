using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Where the eyes and the mouth are in one of the faces, measured on its model in metres. x to its right as Unity counts, y up, z ahead.</summary>
    [Serializable]
    public class Features
    {
        /// <summary>The picture the face is painted with, without its ending.</summary>
        public string name;
        /// <summary>Six for every eye: middle x and y, half its width, slope, how far it reaches up and down. Covered and mechanical eyes are left out.</summary>
        public float[] eyes;
        public float[] lid, mouth, jaw, depth;

        [Serializable] class Book { public Features[] faces; }
        static Dictionary<string, Features> all;

        /// <summary>Null for masks, helmets, robots and whoever else keeps a straight face.</summary>
        public static Features Of(Material painted)
        {
            var picture = painted != null ? painted.GetTexture("_BaseMap") : null;
            if (picture == null) return null;
            if (all == null)
            {
                all = new Dictionary<string, Features>();
                var file = Resources.Load<TextAsset>("Faces");
                if (file != null) foreach (var f in JsonUtility.FromJson<Book>(file.text).faces) all[f.name] = f;
            }
            string name = picture.name;
            const string Ending = "_BaseColor";
            if (name.EndsWith(Ending, StringComparison.Ordinal)) name = name.Substring(0, name.Length - Ending.Length);
            return all.TryGetValue(name, out var found) ? found : null;
        }
    }

    /// <summary>
    /// Blinks, and moves the mouth to whatever its owner says: by ear when there is a recording, by the letters when there is none.
    /// The models have no lids and no jaw of their own, so NVCharacter.shader makes them. This tells it where the face is and what it does.
    /// </summary>
    [DefaultExecutionOrder(1000)]       // after everybody has been posed
    public class FaceMotion : MonoBehaviour
    {
        const float Far = 16f, Shut = 0.07f, Closed = 0.04f, Opens = 0.13f;

        WandererBody body;
        Transform head;
        Matrix4x4 atRest;
        bool on;

        float blinkAt, blinked = 99f;
        bool twice;

        AudioSource voice;
        AudioClip clip;
        string words;
        float seconds, spoken, silent, loudest, open, wide;
        static readonly float[] heard = new float[512], pitches = new float[512];

        /// <summary>How far the jaw hangs open at the least, and whether the eyes stay open.</summary>
        public float Gape { get; set; }
        public bool Staring { get; set; }
        /// <summary>The eyes are shut, and stay so.</summary>
        public bool Asleep { get; set; }

        /// <summary>A second pair of eyes: the camera of a film, while one is shot.</summary>
        public static Transform Filmed;

        public static FaceMotion Begin(WandererBody body, Transform head)
        {
            var f = body.gameObject.AddComponent<FaceMotion>();
            f.body = body;
            f.head = head;
            // Nobody has moved yet. From now on the head tells where the face it was modelled with has gone.
            f.atRest = body.transform.worldToLocalMatrix * head.localToWorldMatrix;
            f.blinkAt = Time.time + UnityEngine.Random.Range(0.3f, 4f);
            return f;
        }

        /// <param name="from">Where the recording plays. It may be null, or have nothing to play.</param>
        public void Speak(AudioSource from, string text, float length)
        {
            voice = from != null && from.isPlaying ? from : null;
            clip = voice != null ? voice.clip : null;
            words = string.IsNullOrEmpty(text) ? null : text;
            seconds = Mathf.Max(length, 0.1f);
            spoken = silent = loudest = 0f;
        }

        public void Hush() { voice = null; words = null; }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), jaw = 0f, lips = 0f;
            if (voice != null || words != null) Say(dt, out jaw, out lips);
            jaw = Mathf.Max(jaw, Gape);
            open = Mathf.Lerp(open, jaw, 1f - Mathf.Exp(-(jaw > open ? 30f : 18f) * dt));
            wide = Mathf.Lerp(wide, lips, 1f - Mathf.Exp(-14f * dt));

            bool near = body.HasFeatures && body.IsSeen && Near();
            if (!near && !on) return;
            on = near;
            if (!on) { body.Still(); return; }
            body.Live(new Vector4(Staring ? 0f : Lids(), open < 0.03f ? 0f : open, wide, 1f), atRest * head.worldToLocalMatrix);
        }

        bool Near()
        {
            if (Filmed != null && (Filmed.position - head.position).sqrMagnitude < Far * Far) return true;
            var view = Camera.main;
            return view == null || (view.transform.position - head.position).sqrMagnitude < Far * Far;
        }

        // ------------------------------------------------------------ eyes

        /// <summary>0 for open eyes, 1 for shut ones.</summary>
        float Lids()
        {
            if (Asleep) return 1f;
            if (Time.time >= blinkAt)
            {
                blinked = 0f;
                twice = !twice && UnityEngine.Random.value < 0.14f;
                blinkAt = Time.time + (twice ? 0.32f : UnityEngine.Random.Range(2.2f, 6.5f));
            }
            else blinked += Time.deltaTime;
            float t = blinked;
            return t < Shut ? Mathf.SmoothStep(0f, 1f, t / Shut) : t < Shut + Closed ? 1f : Mathf.SmoothStep(1f, 0f, (t - Shut - Closed) / Opens);
        }

        // ------------------------------------------------------------ mouth

        void Say(float dt, out float jaw, out float lips)
        {
            jaw = lips = 0f;
            spoken += dt;
            if (voice != null)
            {
                if (!voice.isPlaying || voice.clip != clip) { Hush(); return; }
                if (Listen(dt, out jaw, out lips)) { silent = 0f; return; }
                // A moment of silence is a pause between two words. With the sound off it goes on, and then the letters have to do.
                silent += dt;
                if (silent < 0.8f || words == null) { jaw = lips = 0f; return; }
            }
            if (words == null) return;
            if (spoken > seconds) { if (voice == null) words = null; return; }
            Read(words[Mathf.Clamp((int)(spoken / seconds * words.Length), 0, words.Length - 1)], out jaw, out lips);
        }

        /// <summary>The louder, the wider the jaw. Hissing and bright vowels pull the lips apart, dark ones make them round. False when there is nothing to hear.</summary>
        bool Listen(float dt, out float jaw, out float lips)
        {
            voice.GetOutputData(heard, 0);
            float sum = 0f;
            foreach (float s in heard) sum += s * s;
            float loud = Mathf.Sqrt(sum / heard.Length);
            // Measured against the loudest moment lately, so that neither the recording nor the volume matters.
            loudest = Mathf.Max(loud, loudest * Mathf.Exp(-0.35f * dt), 0.0005f);
            jaw = Mathf.Clamp01((loud / loudest - 0.10f) / 0.62f);
            lips = 0f;
            if (loud < 0.0002f) return false;

            voice.GetSpectrumData(pitches, 0, FFTWindow.Blackman);
            float step = AudioSettings.outputSampleRate * 0.5f / pitches.Length, dark = 0f, bright = 0f;
            for (int i = 1; i < pitches.Length; i++)
            {
                float hertz = i * step;
                if (hertz > 3600f) break;
                if (hertz > 250f && hertz < 900f) dark += pitches[i]; else if (hertz > 1700f) bright += pitches[i];
            }
            float light = bright / (bright + dark + 1e-7f);
            lips = Mathf.Lerp(-0.20f, 0.10f, (light - 0.08f) / 0.45f) * Mathf.Clamp01(jaw * 3f);
            jaw *= light > 0.7f ? 0.5f : 0.9f;      // teeth together for an s
            return true;
        }

        static void Read(char letter, out float jaw, out float lips)
        {
            switch (char.ToLowerInvariant(letter))
            {
                case 'a': (jaw, lips) = (0.85f, 0f); break;
                case 'e': (jaw, lips) = (0.50f, 0.07f); break;
                case 'i': case 'y': (jaw, lips) = (0.38f, 0.10f); break;
                case 'o': (jaw, lips) = (0.65f, -0.18f); break;
                case 'u': case 'w': case 'q': (jaw, lips) = (0.32f, -0.22f); break;
                case 'm': case 'b': case 'p': (jaw, lips) = (0f, 0f); break;
                case 'f': case 'v': (jaw, lips) = (0.10f, 0.03f); break;
                default: (jaw, lips) = char.IsLetterOrDigit(letter) ? (0.26f, 0.02f) : (0.05f, 0f); break;
            }
        }
    }
}
