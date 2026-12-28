using UnityEngine;

namespace Nostravector
{
    /// <summary>One round from a rifle: a red line that is gone again at once, what it throws on the walls, and the crack of it. It hurts nobody by itself.</summary>
    public class Round_ : MonoBehaviour
    {
        const float Lasts = 0.16f, Far = 24f;
        static AudioClip crack;
        Streak line, mouth;
        Light flash;
        Vector3 from, way;
        float gone;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => crack = null;

        /// <summary>In the scene, or in whatever moves with them.</summary>
        public static void Fire(Transform under, Vector3 from, Vector3 way, Color colour, float strong)
        {
            var s = new GameObject("Round").AddComponent<Round_>();
            if (under != null) s.transform.SetParent(under, false);
            s.from = from; s.way = way.normalized;
            s.line = Streak.Begin(s.transform, colour, Streak.Kind.Stripe, "Line");
            s.mouth = Streak.Begin(s.transform, colour, Streak.Kind.Ball, "Mouth");
            s.flash = s.gameObject.AddComponent<Light>();
            s.flash.type = LightType.Point; s.flash.color = colour; s.flash.range = 6f; s.flash.intensity = 0f; s.flash.shadows = LightShadows.None;
            s.transform.position = from;
            var ear = s.gameObject.AddComponent<AudioSource>();
            ear.playOnAwake = false; ear.spatialBlend = 0f;
            ear.pitch = Random.Range(0.80f, 0.90f) - 0.12f * strong;
            ear.PlayOneShot(crack ??= Sounds.Gunshot(), 0.42f * GameSettings.Master * GameSettings.Effects);
            s.Shows();
        }

        void Update() { gone += Time.deltaTime; Shows(); }

        void Shows()
        {
            if (gone >= Lasts)
            {
                line.Hide(); mouth.Hide(); flash.enabled = false;
                // The sound takes longer than the light
                if (gone > 1.6f) Destroy(gameObject);
                return;
            }
            float k = 1f - gone / Lasts, calm = GameSettings.ReducedMotion ? 0.5f : 1f;
            line.Between(from + way * (Far * 0.35f * (1f - k)), from + way * Far, 0.05f + 0.05f * k, 1.3f * k * k);
            mouth.Around(from, 0.30f + 0.25f * (1f - k), 0.8f * k * calm);
            flash.intensity = 7f * k * k * calm;
        }
    }

    public partial class PrologueActor
    {
        /// <summary>The round leaves the muzzle in the moment in which a blow would land.</summary>
        void Fires()
        {
            var ahead = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            if (transform.parent != null) ahead = transform.parent.rotation * ahead;
            var from = arm != null ? arm.position + arm.forward * (0.88f * armSize) : transform.position + Vector3.up * 1.3f;
            Round_.Fire(null, from, ahead, wake, Charged);
        }
    }
}
