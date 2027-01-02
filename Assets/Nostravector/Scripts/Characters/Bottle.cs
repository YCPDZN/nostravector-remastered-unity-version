using UnityEngine;

namespace Nostravector
{
    /// <summary>A bottle in the left hand of whoever never puts it down, and a mouthful every now and then while they stand still.</summary>
    public partial class PrologueActor
    {
        /// <summary>Seconds of one mouthful, and metres from the grip to the neck of the bottle.</summary>
        const float Gulp = 2.6f, Neck = 0.17f;

        Transform bottle;
        /// <summary>How long the mouthful has gone on, or how long it is until the next one when it is below 0. And how far it has come, 0 to 1.</summary>
        float drunkFor = -3f, tipped;

        public bool Bottled => bottle != null;

        /// <summary>Puts the bottle into the left hand, or takes it away. The right hand keeps whatever it has.</summary>
        public void Bottle(bool has)
        {
            if (has == (bottle != null)) return;
            if (!has) { Destroy(bottle.gameObject); bottle = null; tipped = 0f; return; }
            if (!Rigged) return;
            float size = Mathf.Clamp(body.Height / 1.85f, 0.85f, 1.25f);
            bottle = new GameObject("Bottle") { layer = gameObject.layer }.transform;
            bottle.localScale = Vector3.one * size;
            var pen = new Pen();
            Color glass = Items.Hex(0x2F4A2A), dark = Pen.Shade(glass, 0.7f), paper = Items.Hex(0xC9B98E), cork = Items.Hex(0x8A6A45);
            // The hand is round the middle of it, and the neck goes up
            pen.Paint(dark).Tube(new Vector3(0f, -0.115f, 0f), new Vector3(0f, -0.105f, 0f), 0.034f, 0.037f, 12);
            pen.Paint(glass).Tube(new Vector3(0f, -0.105f, 0f), new Vector3(0f, 0.060f, 0f), 0.037f, 0.037f, 12).Tube(new Vector3(0f, 0.060f, 0f), new Vector3(0f, 0.105f, 0f), 0.037f, 0.015f, 12).Tube(new Vector3(0f, 0.105f, 0f), new Vector3(0f, Neck, 0f), 0.014f, 0.013f, 10);
            pen.Paint(paper).Tube(new Vector3(0f, -0.075f, 0f), new Vector3(0f, -0.005f, 0f), 0.0385f, 0.0385f, 12, false);
            pen.Paint(cork).Tube(new Vector3(0f, Neck - 0.018f, 0f), new Vector3(0f, Neck - 0.006f, 0f), 0.0165f, 0.0165f, 10);
            Shown.Under(bottle, pen, "Bottle");
            bottle.SetParent(rig[HandL].bone, true);
            drunkFor = -2f - 5f * Random.value;
        }

        /// <summary>The arm that carries it, on top of the stride.</summary>
        void Nurse(float dt)
        {
            if (bottle == null) return;
            bool still = pace < 0.25f && !Attacking && !guarding && stunt == Stunt.None && greet < 0.1f && cheer < 0.1f && dance < 0.1f && twerk < 0.1f && kneel < 0.1f && collapse <= 0f;
            drunkFor += dt;
            if (drunkFor > Gulp || drunkFor > 0f && !still) drunkFor = -6f - 8f * Random.value;
            tipped = Mathf.MoveTowards(tipped, drunkFor > 0f && drunkFor < Gulp - 0.5f ? 1f : 0f, dt / 0.5f);
            float free = (1f - afloat) * (1f - cheer) * (1f - kneel) * (1f - Mathf.Clamp01(collapse * 3f)) * (Attacking || guarding || stunt != Stunt.None ? 0.2f : 1f);
            pose[ArmL] = Vector3.Lerp(pose[ArmL], new Vector3(-10f, 0f, -12f), 0.75f * free);
            pose[ForearmL] = Vector3.Lerp(pose[ForearmL], new Vector3(-62f, 12f, 0f), 0.85f * free);
            // The head goes back for it
            pose[Head_].x -= 16f * Mathf.SmoothStep(0f, 1f, tipped);
        }

        /// <summary>Once the bones are where they belong: to the mouth, or upright in the fist.</summary>
        void Tip()
        {
            if (bottle == null) return;
            bool out_ = afloat < 0.4f && collapse < 0.3f && !Folded;
            if (bottle.gameObject.activeSelf != out_) bottle.gameObject.SetActive(out_);
            if (!out_) return;
            float size = Mathf.Clamp(body.Height / 1.85f, 0.85f, 1.25f), much = Mathf.SmoothStep(0f, 1f, tipped);
            Vector3 up = Vector3.Slerp(transform.up, transform.forward, 0.18f);
            if (much > 0.01f)
            {
                var mouth = FromHead(new Vector3(0f, 0.045f * size, 0.14f * size));
                // From ahead and a little to the left, higher at the bottom than at the neck
                var into = (-transform.forward + transform.right * 0.35f - transform.up * 0.30f).normalized;
                // The fist turns on the way up, and what it holds with it, so it takes a few goes to get there
                Transform a = rig[ArmL].bone, b = rig[ForearmL].bone;
                Quaternion a0 = a.rotation, b0 = b.localRotation;
                for (int i = 0; i < 4; i++) Grasp(mouth - into * (Neck * size), 1f);
                a.rotation = Quaternion.Slerp(a0, a.rotation, much);
                b.localRotation = Quaternion.Slerp(b0, b.localRotation, much);
                up = Vector3.Slerp(up, into, much);
            }
            Transform hand = rig[HandL].bone, fore = rig[ForearmL].bone;
            bottle.SetPositionAndRotation(hand.position + (hand.position - fore.position).normalized * (0.085f * size), Quaternion.FromToRotation(Vector3.up, up));
        }
    }
}
