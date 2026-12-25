using UnityEngine;

namespace Nostravector
{
    /// <summary>One arm of somebody who holds the world between their hands.</summary>
    public static class WorldGrip
    {
        /// <summary>Puts a hand somewhere: the elbow bends towards "hint", and the palm turns to the world.</summary>
        /// <param name="outward">The character's own side that this arm is on.</param>
        /// <param name="grip">How far the palm turns, 0 to 1.</param>
        public static void Bend(Transform upper, Transform fore, Transform wrist, Vector3 outward, Vector3 world, Vector3 hand, Vector3 hint, float grip)
        {
            Vector3 s = upper.position, e = fore.position, w = wrist.position;
            float a = (e - s).magnitude, b = (w - e).magnitude;
            var along = (w - e).normalized;
            var palm = Vector3.ProjectOnPlane(-outward, along).normalized;                  // modelled with the palms to the thighs
            var line = hand - s;
            float far = Mathf.Clamp(line.magnitude, Mathf.Abs(a - b) * 1.05f, (a + b) * 0.995f);
            line = line.normalized;
            float on = (a * a - b * b + far * far) / (2f * far);
            var elbow = s + line * on + Vector3.ProjectOnPlane(hint, line).normalized * Mathf.Sqrt(Mathf.Max(a * a - on * on, 0f));
            hand = s + line * far;

            var q = Quaternion.FromToRotation(e - s, elbow - s);
            upper.rotation = q * upper.rotation;
            palm = q * palm;
            q = Quaternion.FromToRotation(wrist.position - elbow, hand - elbow);
            fore.rotation = q * fore.rotation;
            palm = q * palm;

            along = (hand - elbow).normalized;
            var towards = Vector3.ProjectOnPlane(world - hand, along);
            if (towards.sqrMagnitude < 1e-6f || grip <= 0f) return;
            float twist = Mathf.Clamp(Vector3.SignedAngle(Vector3.ProjectOnPlane(palm, along), towards, along), -80f, 80f) * grip;
            fore.rotation = Quaternion.AngleAxis(twist * 0.45f, along) * fore.rotation;
            wrist.rotation = Quaternion.AngleAxis(twist * 0.55f, along) * wrist.rotation;
        }
    }
}
