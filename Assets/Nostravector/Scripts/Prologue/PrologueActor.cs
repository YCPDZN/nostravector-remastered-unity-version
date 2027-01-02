using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Moves one character by turning its bones: trudging, collapsing, kneeling, waving. Works on every species.
    /// Walking, running, sprinting, jumping, flying, swimming and fighting are in Locomotion.cs.
    /// Bodies without leg bones sink into the snow where the others bend their knees.
    /// </summary>
    public partial class PrologueActor : MonoBehaviour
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
        /// <summary>0 upright, 1 flat on their back with a hand on their side.</summary>
        public float supine;
        /// <summary>Presses the right hand to the left side, where it hurts, and lets the other arm hang.</summary>
        public float clutch;
        /// <summary>0 standing, 1 down on one knee.</summary>
        public float kneel;
        /// <summary>0 standing, 1 on the edge of a bed, with one hand in their lap and the other out to their left.</summary>
        public float seated;
        /// <summary>An arm a scene has a use for: the upper arm, the forearm, and how much of it, 0 to 1.</summary>
        [System.NonSerialized] public (Vector3 upper, Vector3 fore, float much) leftArm, rightArm;
        /// <summary>Raises the right arm, for a lantern.</summary>
        public float raise;
        /// <summary>Folds both arms across the chest against the cold.</summary>
        public float huddle;
        /// <summary>
        /// For people with time on their hands, each 0 to 1: a wave, hops with both arms up, a dance, and a lunge.
        /// </summary>
        public float greet, cheer, dance, lunge;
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
        /// <summary>One of the bones by its name, or null for bodies that do without it.</summary>
        public Transform Bone(string name) => joints.TryGetValue(name, out var j) ? j.bone : null;

        /// <summary>Stands as it was modelled, so things can be fitted to it. The next Pose takes over again.</summary>
        public void AtRest() { foreach (var j in joints.Values) j.bone.localRotation = j.rest; }

        public Vector3 Palm => PalmOf("R", new Vector3(0f, -0.6f, 0f));

        /// <summary>The palm of the left ("L") or right ("R") hand. Where the whole arm is one bone, the hand hangs at grip as it was modelled.</summary>
        public Vector3 PalmOf(string side, Vector3 grip)
        {
            if (joints.TryGetValue("Hand_" + side, out var hand))
                return hand.bone.position + (hand.bone.position - joints["Forearm_" + side].bone.position).normalized * 0.12f;
            var arm = joints["Arm_" + side];
            var turned = arm.bone.localRotation * Quaternion.Inverse(arm.rest) * (arm.right * grip.x + arm.up * grip.y + arm.forward * grip.z);
            return arm.bone.position + arm.bone.parent.rotation * turned;
        }

        /// <summary>A place on the head, in metres from its joint as the character was modelled: right, up and ahead.</summary>
        public Vector3 FromHead(Vector3 at)
        {
            var head = joints["Head"];
            var turned = head.bone.localRotation * Quaternion.Inverse(head.rest) * (head.right * at.x + head.up * at.y + head.forward * at.z);
            return head.bone.position + head.bone.parent.rotation * turned;
        }

        /// <summary>Puts somebody into the scene, dressed and ready to be moved.</summary>
        public static PrologueActor Cast(string name, WandererLook look, SpeciesCatalog catalog, Transform parent)
        {
            if (look.Made) return KinBody.Cast(name, look, parent);
            var entry = catalog[look.species];
            bool known = !string.IsNullOrEmpty(look.person);
            var actor = Cast(name, catalog.BodyFor(look), parent, body => { body.Apply(look, entry); if (look.plate is Color plate) body.Dye(plate, look.edge ?? plate); if (known) body.EmptyHands(); });
            if (look.brennan)
            {
                actor.body.Bareheaded();
                JamesMeeting.SilasHelmet(actor.Head, actor.transform.rotation);
                actor.transform.localScale = Vector3.one * 1.09f;
            }
            // Whatever still joins a hand to a hip is hidden from here on (Editor/ModelMender.cs marks it).
            if (actor.body.Painted) actor.body.LetLimbsPart();
            return actor;
        }

        /// <summary>The same for somebody who always looks the way they were modelled.</summary>
        public static PrologueActor Cast(string name, WandererBody model, Transform parent, System.Action<WandererBody> dress = null)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            var body = Instantiate(model, root);
            body.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            dress?.Invoke(body);
            var actor = root.gameObject.AddComponent<PrologueActor>();
            actor.Take(body);
            if (!actor.Rigged) body.LetLimbsPart();     // the others have hands that were never joined to their legs
            return actor;
        }

        public void Take(WandererBody body)
        {
            var idle = body.GetComponent<WandererIdle>();
            if (idle != null) idle.enabled = false;
            this.body = body;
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
            Measure();
        }

        public void Pose(float dt)
        {
            if (pace >= 0f) walk = 0f;
            Still();
            phase += dt * stepsPerSecond * Mathf.PI * walk;
            float s = Mathf.Sin(phase), c = Mathf.Cos(phase), t = Clock;
            Stepped = walk > 0.2f && s > 0f != stepped;
            stepped = s > 0f;
            float breath = Mathf.Sin(t * 1.7f);

            float knees = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(collapse / 0.45f));
            float fall = Mathf.Clamp01((collapse - 0.45f) / 0.55f);
            fall *= fall;                                       // gravity, not a hinge
            bool legs = HasLegs;

            // On their knees the hips drop by a shin; face down they rest on the drift they fell into.
            float drop = Mathf.Lerp(-0.48f * knees, 0.05f, fall) - 0.42f * kneel - 0.31f * seated;
            float bob = Mathf.Abs(c) * 0.035f * walk - 0.05f * walk;
            transform.SetPositionAndRotation(ground + new Vector3(0f, drop + bob, 0f),
                Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(90f * fall, 0f, sway * (1f - fall)));

            float stride = 27f * walk;
            float beat = Mathf.Sin(t * 7.2f), half = Mathf.Sin(t * 3.6f);
            transform.position += new Vector3(0f, (Mathf.Abs(beat) * 0.05f - 0.04f) * dance + Mathf.Max(0f, beat) * 0.16f * cheer - 0.05f * lunge, 0f)
                + transform.right * (half * 0.09f * dance) + transform.forward * (0.16f * lunge);
            float nod = Mathf.Max(0f, Mathf.Sin(t * 5.2f)) * greet;
            Turn(Hips, 0f, s * 4f * walk + half * 16f * dance, beat * 3f * dance);
            Turn(Chest, hunch * (1f - 0.8f * fall) + 10f * knees * (1f - fall) + breath * 0.8f + 9f * greet + 8f * lunge, -s * 7f * walk - half * 14f * dance - 22f * lunge, s * 2.5f * walk + half * 6f * dance);
            Turn(Head_, Mathf.Lerp(headPitch + 14f * knees + 12f * nod, -10f, fall), Mathf.Lerp(headYaw + 18f * lunge, 38f, fall), half * 7f * dance);

            if (legs)
            {
                float left = -s * stride, right = s * stride;
                float bendL = Mathf.Max(0f, c) * 46f * walk + 10f * walk, bendR = Mathf.Max(0f, -c) * 46f * walk + 10f * walk;
                float down = knees * (1f - fall), hop = Mathf.Max(0f, -beat) * cheer;
                float stepL = Mathf.Max(0f, half) * dance, stepR = Mathf.Max(0f, -half) * dance;
                Turn(ThighL, left - 12f * down - 82f * kneel - 3f * fall - 24f * stepL - 12f * hop - 26f * lunge, 0f, 0f);
                Turn(ThighR, right - 4f * down + 6f * kneel + 2f * fall - 24f * stepR - 12f * hop + 15f * lunge, 0f, 0f);
                Turn(ShinL, bendL + 92f * down + 84f * kneel + 5f * fall + 44f * stepL + 24f * hop + 28f * lunge, 0f, 0f);
                Turn(ShinR, bendR + 88f * down + 84f * kneel + 3f * fall + 44f * stepR + 24f * hop + 6f * lunge, 0f, 0f);
                if (seated > 0f) { pose[ThighL].x -= 78f * seated; pose[ThighR].x -= 74f * seated; pose[ShinL].x += 80f * seated; pose[ShinR].x += 72f * seated; }
            }

            // Arms: swing, hug, brace for the fall, and finally lie where they landed.
            float hug = huddle * (1f - fall), swing = 22f * walk * (1f - huddle);
            float brace = Mathf.Sin(Mathf.Clamp01(collapse * 1.15f) * Mathf.PI) * 34f;
            float lift = half * 15f * dance;
            float armL = s * swing + lift - 12f * cheer - 34f * hug - brace - 128f * fall, armR = Mathf.Lerp(-s * swing - lift - 12f * cheer - 15f * lunge - 30f * hug - brace - 62f * fall, -58f, raise);
            float foreL = -12f * walk - 78f * hug - 24f * fall, foreR = Mathf.Lerp(-12f * walk - 82f * hug - 40f * fall, -46f, raise);
            Turn(ArmL, armL, 16f * hug, 6f * fall);
            Turn(ForearmL, foreL, 30f * hug, 0f);
            Turn(ArmR, armR, -16f * hug, -10f * raise - 14f * fall);
            Turn(ForearmR, foreR, -30f * hug, 0f);
            if (seated > 0f)
            {
                pose[ArmR] = Vector3.Lerp(pose[ArmR], new Vector3(-24f, 0f, 2f), seated); pose[ForearmR] = Vector3.Lerp(pose[ForearmR], new Vector3(-46f, -18f, 0f), seated);
                pose[ArmL] = Vector3.Lerp(pose[ArmL], new Vector3(-34f, 0f, -30f), seated); pose[ForearmL] = Vector3.Lerp(pose[ForearmL], new Vector3(-22f, 0f, 0f), seated);
            }
            if (clutch > 0f)
            {
                float c0 = Mathf.SmoothStep(0f, 1f, clutch) * (1f - fall);
                pose[ArmR] = Vector3.Lerp(pose[ArmR], new Vector3(-20f, -30f, 3f), c0); pose[ForearmR] = Vector3.Lerp(pose[ForearmR], new Vector3(-84f, -36f, 0f), c0);
                pose[ArmL] = Vector3.Lerp(pose[ArmL], new Vector3(pose[ArmL].x * 0.5f + 2f, 0f, -9f), c0); pose[ForearmL] = Vector3.Lerp(pose[ForearmL], new Vector3(-16f, 0f, 0f), c0);
            }
            if (supine > 0f) Lie();
            if (leftArm.much > 0f) { pose[ArmL] = Vector3.Lerp(pose[ArmL], leftArm.upper, leftArm.much); pose[ForearmL] = Vector3.Lerp(pose[ForearmL], leftArm.fore, leftArm.much); }
            if (rightArm.much > 0f) { pose[ArmR] = Vector3.Lerp(pose[ArmR], rightArm.upper, rightArm.much); pose[ForearmR] = Vector3.Lerp(pose[ForearmR], rightArm.fore, rightArm.much); }
            if (Rigged) Express(beat, t);
            Move(dt);
            Settle();
            OwnWays(dt);
            Hold();
            Tip();
            HoldPhone();
        }

        /// <summary>On their back: one leg drawn up a little, the right hand pressed to the left side, the other where it fell.</summary>
        void Lie()
        {
            float s = Mathf.SmoothStep(0f, 1f, supine), size = body != null ? body.Height / 1.85f : 1f, breath = Mathf.Sin(Clock * 2.6f);
            transform.SetPositionAndRotation(ground + new Vector3(0f, 0.15f * size * s, 0f), Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(-88f * s, 0f, 0f));
            void To(int bone, float x, float y, float z) => pose[bone] = Vector3.Lerp(pose[bone], new Vector3(x, y, z), s);
            To(Hips, 0f, 0f, 0f); To(Chest, 3f + breath * 1.6f, 0f, 0f); To(Head_, 12f + headPitch, headYaw, 0f);
            To(ThighL, -7f, 0f, 0f); To(ShinL, 8f, 0f, 0f); To(ThighR, -34f, 0f, 0f); To(ShinR, 62f, 0f, 0f);
            To(ArmL, 8f, 0f, -34f); To(ForearmL, -14f, 0f, 0f);
            To(ArmR, -16f, -26f, 4f); To(ForearmR, -92f, -34f, 0f);
        }
    }
}
