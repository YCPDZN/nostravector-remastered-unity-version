using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What the rifle brings along besides its rounds, once Orion Mascar has shown them how: a grenade on its way and what it does when it lands, and the
    /// ring of force under whoever has come down from a leap. It hurts nobody by itself: it says when and where.
    /// </summary>
    public class Shell : MonoBehaviour
    {
        /// <summary>Metres around a grenade in which somebody is hit, what that is worth in plain shots, and seconds until the next one.</summary>
        public const float Wide = 3.6f, Worth = 2.0f, Again = 6f, Throws = 13f;
        const float Bursts = 0.55f;
        static AudioClip blast, thump;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => blast = thump = null;

        Streak ball, trail, ring, core;
        Light flash;
        AudioSource ear;
        Vector3 from, to;
        Color colour;
        float gone, flies, wide, loud;
        bool landed;
        Action<Vector3> lands;

        static Shell Begins(Transform under, Color colour, float wide)
        {
            var s = new GameObject("Shell").AddComponent<Shell>();
            s.transform.SetParent(under, false);
            s.colour = colour; s.wide = wide;
            s.ball = Streak.Begin(s.transform, colour, Streak.Kind.Ball, "Ball");
            s.trail = Streak.Begin(s.transform, colour, Streak.Kind.Stripe, "Trail");
            s.ring = Streak.Begin(s.transform, colour, Streak.Kind.Ward, "Ring");
            s.core = Streak.Begin(s.transform, new Color(1f, 0.48f, 0.16f), Streak.Kind.Ball, "Core");
            s.flash = new GameObject("Flash").AddComponent<Light>();
            s.flash.transform.SetParent(s.transform, false);
            s.flash.type = LightType.Point; s.flash.color = colour; s.flash.range = wide * 2.4f; s.flash.intensity = 0f; s.flash.shadows = LightShadows.None;
            s.ear = s.gameObject.AddComponent<AudioSource>();
            s.ear.playOnAwake = false; s.ear.spatialBlend = 0f;
            return s;
        }

        /// <summary>From a hand to a spot on the ground, both in the scene.</summary>
        public static void Throw(Transform under, Vector3 from, Vector3 to, Color colour, Action<Vector3> lands)
        {
            var s = Begins(under, colour, Wide);
            s.from = s.transform.InverseTransformPoint(from); s.to = s.transform.InverseTransformPoint(to); s.lands = lands; s.loud = 0.62f;
            s.flies = Mathf.Lerp(0.42f, 0.85f, Mathf.InverseLerp(2f, Throws, (to - from).magnitude));
            s.Shows();
        }

        /// <summary>Only the ring, and at once.</summary>
        public static void Stamp(Transform under, Vector3 at, Color colour, float wide)
        {
            var s = Begins(under, colour, wide);
            s.from = s.to = s.transform.InverseTransformPoint(at); s.loud = 0.40f;
            s.Shows();
        }

        void Update() { gone += Time.deltaTime; Shows(); }

        Vector3 Out(Vector3 p) => transform.TransformPoint(p);
        Vector3 Way(float k) => Vector3.Lerp(from, to, k) + new Vector3(0f, (1.1f + 0.10f * (to - from).magnitude) * 4f * k * (1f - k), 0f);

        void Shows()
        {
            float calm = GameSettings.ReducedMotion ? 0.45f : 1f;
            if (gone < flies)
            {
                float k = gone / flies;
                Vector3 at = Way(k), was = Way(Mathf.Max(0f, k - 0.16f));
                ball.Around(Out(at), 0.34f, 0.9f);
                trail.Between(Out(was), Out(at), 0.12f, 0.6f);
                return;
            }
            float t = gone - flies;
            if (!landed)
            {
                landed = true;
                ball.Hide(); trail.Hide();
                flash.transform.localPosition = to + new Vector3(0f, 0.7f, 0f);
                ear.pitch = UnityEngine.Random.Range(0.92f, 1.08f) * (lands != null ? 1.1f : 0.7f);
                ear.PlayOneShot(lands != null ? blast ??= Sounds.Blast() : thump ??= Sounds.Thud(), loud * GameSettings.Master * GameSettings.Effects);
                lands?.Invoke(Out(to));
            }
            if (t >= Bursts)
            {
                ring.Hide(); core.Hide(); flash.enabled = false;
                // The sound takes longer than the light
                if (t > 2.6f) Destroy(gameObject);
                return;
            }
            float u = t / Bursts, out_ = 1f - (1f - u) * (1f - u), left = 1f - u;
            ring.Flat(Out(to + new Vector3(0f, 0.06f, 0f)), wide * 2f * Mathf.Lerp(0.25f, 1f, out_), 40f * u, 0.9f * left);
            if (lands != null) core.Around(Out(to + new Vector3(0f, 0.6f + 0.5f * out_, 0f)), wide * Mathf.Lerp(0.5f, 1.25f, out_), 0.85f * left * left * calm);
            flash.intensity = 9f * left * left * calm;
        }
    }
}
