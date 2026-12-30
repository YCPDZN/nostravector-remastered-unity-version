using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What Orion Mascar does with his arms crossed: a red ring that rolls out over the ground, and what is round whoever was still inside it at the end and cannot
    /// move. It only draws and hums. Who is held, and for how long, is up to whoever began it.
    /// </summary>
    public class Stasis : MonoBehaviour
    {
        /// <summary>Metres that the ring reaches, seconds that it holds somebody, and one who takes more than that; and seconds until it can be done again, when it caught somebody and when not.</summary>
        public const float Wide = 10.5f, Holds = 2.6f, Hard = 1.9f, Again = 14f, Sooner = 4f;
        static readonly Color Crimson = new Color(1f, 0.12f, 0.16f);
        const int Around = 48;
        static AudioClip zap, hum;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => zap = hum = null;

        // The ring
        Streak wave;
        readonly Vector3[] way = new Vector3[Around + 1];
        Func<Vector3> middle;
        Func<Vector3, Vector3> on;
        Func<float> far;
        // Whoever is held
        Streak shackle, haze;
        Func<Vector3?> who;
        float left, turn;
        AudioSource ear;
        float quiet = 2.5f;

        static Stasis Begins(Transform under, string name)
        {
            var s = new GameObject(name).AddComponent<Stasis>();
            s.transform.SetParent(under, false);
            return s;
        }

        /// <summary>The ring, for as long as "far" says how far out it is, 0 to 1. Below nought it goes.</summary>
        /// <param name="on">Where the ring lies above or before a spot: on the ground, and not through a wall.</param>
        public static void Rolls(Transform under, Func<Vector3> middle, Func<Vector3, Vector3> on, Func<float> far)
        {
            var s = Begins(under, "Ring");
            s.middle = middle; s.on = on; s.far = far;
            s.wave = Streak.Begin(s.transform, Crimson, Streak.Kind.Stripe, "Wave", Around);
            s.Rolls_();
        }

        /// <summary>Somebody cannot move. "who" says where their feet are, or null once it is over for them.</summary>
        public static void Binds(Transform under, Func<Vector3?> who, float seconds)
        {
            var s = Begins(under, "Stasis");
            s.who = who; s.left = seconds;
            s.shackle = Streak.Begin(s.transform, Crimson, Streak.Kind.Ward, "Shackle");
            s.haze = Streak.Begin(s.transform, Crimson, Streak.Kind.Ball, "Light");
            s.Binds_(0f);
        }

        /// <summary>The moment in which it closes.</summary>
        public static void Closes(Transform under, bool caught)
        {
            var s = Begins(under, "Stasis sound");
            s.ear = s.gameObject.AddComponent<AudioSource>();
            s.ear.playOnAwake = false; s.ear.spatialBlend = 0f;
            float loud = GameSettings.Master * GameSettings.Effects;
            s.ear.PlayOneShot(zap ??= Sounds.Zap(), 0.6f * loud);
            if (caught) s.ear.PlayOneShot(hum ??= Sounds.Hum(), 0.55f * loud);
        }

        void Update()
        {
            if (wave != null) { Rolls_(); return; }
            if (who != null) { Binds_(Time.deltaTime); return; }
            if ((quiet -= Time.deltaTime) <= 0f) Destroy(gameObject);
        }

        void Rolls_()
        {
            float k = far();
            if (k < 0f) { wave.Hide(); Destroy(gameObject); return; }
            var mid = middle();
            float reach = Mathf.Lerp(0.5f, Wide, k);
            for (int i = 0; i <= Around; i++)
            {
                float a = i * Mathf.PI * 2f / Around;
                way[i] = on(mid + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * reach) + new Vector3(0f, 0.25f, 0f);
            }
            wave.Along(way, 0.55f, 1.3f * Mathf.Clamp01(k * 8f + 0.2f));
        }

        void Binds_(float dt)
        {
            left -= dt; turn += dt;
            var at = who();
            if (left <= 0f || at == null) { shackle.Hide(); haze.Hide(); Destroy(gameObject); return; }
            float k = Mathf.Clamp01(left * 3f);
            shackle.Flat(at.Value + new Vector3(0f, 0.2f + 1.5f * Mathf.PingPong(turn * 1.3f, 1f), 0f), 2.4f, turn * 160f, 1.1f * k);
            haze.Around(at.Value + new Vector3(0f, 1f, 0f), 2.6f, 0.30f * k);
        }
    }
}
