using UnityEngine;

namespace Nostravector
{
    /// <summary>Procedural idle: slow suit breathing, settling weight, and an occasional look across the horizon.</summary>
    public class WandererIdle : MonoBehaviour
    {
        [SerializeField] Transform chest, head, armLeft, armRight;
        [SerializeField] float breathsPerMinute = 11f;
        [SerializeField, Range(0f, 1f), Tooltip("Lower it for long hair, beards and high collars.")] float lookRange = 1f;

        Quaternion chestRest, headRest, leftRest, rightRest;
        Transform wingLeft, wingRight;
        Quaternion wingLeftRest, wingRightRest;
        Vector3 chestPosition;
        float yaw, pitch, yawVelocity, pitchVelocity, targetYaw, targetPitch, nextLook;

        public Transform Head => head;
        public bool HasBones => chest != null && head != null && armLeft != null && armRight != null;

        void Awake()
        {
            chestRest = chest.localRotation; headRest = head.localRotation;
            leftRest = armLeft.localRotation; rightRest = armRight.localRotation;
            chestPosition = chest.localPosition;
            foreach (var bone in chest.GetComponentsInChildren<Transform>())
                if (bone.name == "Wing_L") { wingLeft = bone; wingLeftRest = bone.localRotation; }
                else if (bone.name == "Wing_R") { wingRight = bone; wingRightRest = bone.localRotation; }
        }

        /// <summary>Leaves everything as it was modelled, for whoever moves the bones next.</summary>
        void OnDisable()
        {
            if (!HasBones) return;
            chest.localRotation = chestRest; head.localRotation = headRest;
            armLeft.localRotation = leftRest; armRight.localRotation = rightRest;
            chest.localPosition = chestPosition;
            if (wingLeft != null) wingLeft.localRotation = wingLeftRest;
            if (wingRight != null) wingRight.localRotation = wingRightRest;
        }

        /// <summary>Hangs something from the shoulders, so it moves with every breath.</summary>
        public void Carry(Transform item) => item.SetParent(chest, true);

        /// <summary>Fixes something to the head, so it turns when the wanderer looks around.</summary>
        public void CarryOnHead(Transform item) => item.SetParent(head, true);

        void Update()
        {
            float t = Time.time;
            float breath = Mathf.Sin(t * breathsPerMinute / 60f * Mathf.PI * 2f);
            float sway = Mathf.PerlinNoise(t * 0.11f, 2f) - 0.5f;

            if (t > nextLook)
            {
                nextLook = t + Random.Range(5f, 11f);
                targetYaw = Random.Range(-24f, 15f) * lookRange;
                targetPitch = Random.Range(-9f, 3f) * lookRange;
            }
            yaw = Mathf.SmoothDamp(yaw, targetYaw, ref yawVelocity, 1.5f);
            pitch = Mathf.SmoothDamp(pitch, targetPitch, ref pitchVelocity, 1.7f);

            chest.localPosition = chestPosition + chest.parent.InverseTransformVector(transform.up * (breath * 0.0035f));
            Turn(chest, chestRest, -0.55f * breath, sway * 2.2f, sway * 1.2f);
            Turn(armLeft, leftRest, 0.5f * breath + sway * 1.5f, 0f, -0.8f * breath);
            Turn(armRight, rightRest, 0.5f * breath - sway * 1.5f, 0f, 0.8f * breath);
            Turn(head, headRest, pitch + 0.4f * breath, yaw, 0f);
            // Wings open a little with every breath, and stretch now and then.
            float stretch = Mathf.SmoothStep(0f, 1f, Mathf.PerlinNoise(t * 0.13f, 7f) * 2.4f - 1.3f), open = 4f - 2.5f * breath - 15f * stretch, lift = 1.5f * breath + 7f * stretch;
            if (wingLeft != null) Turn(wingLeft, wingLeftRest, 0f, -open, -lift);
            if (wingRight != null) Turn(wingRight, wingRightRest, 0f, open, lift);
        }

        // Angles are about the character's own axes, whatever orientation the bones were exported with.
        void Turn(Transform bone, Quaternion rest, float x, float y, float z)
        {
            var parent = bone.parent;
            bone.localRotation =
                Quaternion.AngleAxis(y, parent.InverseTransformDirection(transform.up)) *
                Quaternion.AngleAxis(x, parent.InverseTransformDirection(transform.right)) *
                Quaternion.AngleAxis(z, parent.InverseTransformDirection(transform.forward)) * rest;
        }
    }
}
