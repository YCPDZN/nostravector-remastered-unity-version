using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Moves one character through the prologue by turning its bones: trudging, collapsing, kneeling.
    /// Works on every species. Bodies without leg bones sink into the snow where the others bend their knees.
    /// </summary>
    public class PrologueActor : MonoBehaviour
    {
        class Joint
        {
            public Transform bone;
            public Quaternion rest;
            public Vector3 right, up, forward; // the character's own axes, as the bone's parent sees them
        }

        /// <summary>How hard they are walking, 0 to 1.</summary>
        public float walk;
        /// <summary>0 upright, 0.5 on their knees, 1 face down.</summary>
        public float collapse;
        /// <summary>0 standing, 1 down on one knee.</summary>
        public float kneel;
        /// <summary>Raises the right arm, for a lantern.</summary>
        public float raise;
        /// <summary>Folds both arms across the chest against the cold.</summary>
        public float huddle;
        /// <summary>Degrees.</summary>
        public float hunch, sway, headPitch, headYaw;
        public Vector3 ground;
        public float yaw;
        public float stepsPerSecond = 1.5f;

        readonly Dictionary<string, Joint> joints = new Dictionary<string, Joint>();
        float phase;
        bool stepped;

        public bool HasLegs => joints.ContainsKey("Thigh_L") && joints.ContainsKey("Shin_L");
        /// <summary>True for the frame in which a foot lands.</summary>
        public bool Stepped { get; private set; }
        public Transform Head => joints["Head"].bone;

        public Vector3 Palm
        {
            get
            {
                if (joints.TryGetValue("Hand_R", out var hand))
                    return hand.bone.position + (hand.bone.position - joints["Forearm_R"].bone.position).normalized * 0.12f;
                return joints["Arm_R"].bone.position + transform.up * -0.6f;
            }
        }

        public void Take(WandererBody body)
        {
            var idle = body.GetComponent<WandererIdle>();
            if (idle != null) idle.enabled = false;
            joints.Clear();
            foreach (var bone in body.GetComponentsInChildren<Transform>())
            {
                if (bone.parent == null || joints.ContainsKey(bone.name)) continue;
                joints[bone.name] = new Joint
                {
                    bone = bone, rest = bone.localRotation,
                    right = bone.parent.InverseTransformDirection(transform.right),
                    up = bone.parent.InverseTransformDirection(transform.up),
                    forward = bone.parent.InverseTransformDirection(transform.forward)
                };
            }
        }

        public void Pose(float dt)
        {
            phase += dt * stepsPerSecond * Mathf.PI * walk;
            float s = Mathf.Sin(phase), c = Mathf.Cos(phase), t = Time.time;
            Stepped = walk > 0.2f && s > 0f != stepped;
            stepped = s > 0f;
            float breath = Mathf.Sin(t * 1.7f);

            float knees = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(collapse / 0.45f));
            float fall = Mathf.Clamp01((collapse - 0.45f) / 0.55f);
            fall *= fall;                                       // gravity, not a hinge
            bool legs = HasLegs;

            // On their knees the hips drop by a shin; face down they rest on the drift they fell into.
            float drop = Mathf.Lerp(-0.48f * knees, 0.05f, fall) - 0.42f * kneel;
            float bob = Mathf.Abs(c) * 0.035f * walk - 0.05f * walk;
            transform.SetPositionAndRotation(ground + new Vector3(0f, drop + bob, 0f),
                Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(90f * fall, 0f, sway * (1f - fall)));

            float stride = 27f * walk;
            Turn("Hips", 0f, s * 4f * walk, 0f);
            Turn("Chest", hunch * (1f - 0.8f * fall) + 10f * knees * (1f - fall) + breath * 0.8f, -s * 7f * walk, s * 2.5f * walk);
            Turn("Head", Mathf.Lerp(headPitch + 14f * knees, -10f, fall), Mathf.Lerp(headYaw, 38f, fall), 0f);

            if (legs)
            {
                float left = -s * stride, right = s * stride;
                float bendL = Mathf.Max(0f, c) * 46f * walk + 10f * walk, bendR = Mathf.Max(0f, -c) * 46f * walk + 10f * walk;
                float down = knees * (1f - fall);
                Turn("Thigh_L", left - 12f * down - 82f * kneel - 3f * fall, 0f, 0f);
                Turn("Thigh_R", right - 4f * down + 6f * kneel + 2f * fall, 0f, 0f);
                Turn("Shin_L", bendL + 92f * down + 84f * kneel + 5f * fall, 0f, 0f);
                Turn("Shin_R", bendR + 88f * down + 84f * kneel + 3f * fall, 0f, 0f);
            }

            // Arms: swing, hug, brace for the fall, and finally lie where they landed.
            float hug = huddle * (1f - fall), swing = 22f * walk * (1f - huddle);
            float brace = Mathf.Sin(Mathf.Clamp01(collapse * 1.15f) * Mathf.PI) * 34f;
            Turn("Arm_L", s * swing - 34f * hug - brace - 128f * fall, 16f * hug, 6f * fall);
            Turn("Forearm_L", -12f * walk - 78f * hug - 24f * fall, 30f * hug, 0f);
            Turn("Arm_R", Mathf.Lerp(-s * swing - 30f * hug - brace - 62f * fall, -58f, raise), -16f * hug, -10f * raise - 14f * fall);
            Turn("Forearm_R", Mathf.Lerp(-12f * walk - 82f * hug - 40f * fall, -46f, raise), -30f * hug, 0f);
        }

        void Turn(string name, float x, float y, float z)
        {
            if (!joints.TryGetValue(name, out var j)) return;
            j.bone.localRotation = Quaternion.AngleAxis(y, j.up) * Quaternion.AngleAxis(x, j.right) * Quaternion.AngleAxis(z, j.forward) * j.rest;
        }
    }
}
