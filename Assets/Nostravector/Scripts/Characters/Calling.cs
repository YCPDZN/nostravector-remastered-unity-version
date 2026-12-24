using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>The Nostraphone in somebody's right hand: they hold it up before them and look down at it, or hold it to their ear.</summary>
    public partial class PrologueActor
    {
        /// <summary>The upper arm and the forearm of somebody on the phone, worked out from the human skeleton.</summary>
        static readonly Vector3 ToEar = new Vector3(-32f, -57f, 51f), AtEar = new Vector3(-134f, 0f, 0f);
        static readonly Color Case = new Color(0.07f, 0.08f, 0.11f), Glass = new Color(0.36f, 0.62f, 1f);

        /// <summary>They look at their phone. Whatever was in that hand has to be put away first.</summary>
        [NonSerialized] public bool onPhone;
        /// <summary>They have somebody on the line and hold it to their ear.</summary>
        [NonSerialized] public bool onCall;
        Transform mobile;
        float calling, listening;

        /// <summary>The arm that holds it. Comes after everything else the arm could do.</summary>
        void Call(float dt)
        {
            listening = Mathf.MoveTowards(listening, onCall && !swimming && attack < 0 && stunt == Stunt.None ? 1f : 0f, dt / 0.45f);
            if (listening > 0f)
            {
                float k = Mathf.SmoothStep(0f, 1f, listening) * (1f - afloat);
                pose[ArmR] = Vector3.Lerp(pose[ArmR], ToEar, k);
                pose[ForearmR] = Vector3.Lerp(pose[ForearmR], AtEar, k);
                pose[Head_] += new Vector3(4f, 0f, -7f) * k;
            }
            calling = Mathf.MoveTowards(calling, onPhone && !swimming && attack < 0 && stunt == Stunt.None ? 1f : 0f, dt / 0.28f);
            if (calling <= 0f) return;
            float w = Mathf.SmoothStep(0f, 1f, calling) * (1f - afloat), typing = Mathf.Sin(Time.time * 7f) * Mathf.Clamp01(Mathf.Sin(Time.time * 0.9f) * 2f);
            pose[ArmR] = Vector3.Lerp(pose[ArmR], new Vector3(-34f, 0f, -8f), w);
            pose[ForearmR] = Vector3.Lerp(pose[ForearmR], new Vector3(-92f + typing, 0f, 0f), w);
            pose[Head_] = Vector3.Lerp(pose[Head_], new Vector3(18f, 4f, 0f), w * 0.9f);
        }

        /// <summary>Once the bones are where they belong. The screen always faces whoever reads it, and lights up their face.</summary>
        void HoldPhone()
        {
            bool seen = (calling > 0.25f || listening > 0.45f) && afloat < 0.4f && Rigged;
            if (mobile == null)
            {
                if (!seen) return;
                mobile = new GameObject("Nostraphone") { layer = gameObject.layer }.transform;
                var pen = new Pen();
                pen.Paint(Case).Box(0f, 0f, 0f, 0.080f, 0.164f, 0.012f);
                pen.Paint(new Color(0.55f, 0.58f, 0.64f)).Box(-0.022f, 0.060f, -0.008f, 0.024f, 0.024f, 0.006f);
                pen.Shine(Glass).Box(0f, 0.002f, 0.0065f, 0.070f, 0.146f, 0.002f);
                Shown.Under(mobile, pen, "Nostraphone");
                mobile.localScale = Vector3.one * Mathf.Clamp(body.Height / 1.85f, 0.85f, 1.25f);
                // On the bone, so it is hidden together with the body.
                mobile.SetParent(rig[HandR].bone, true);
            }
            if (mobile.gameObject.activeSelf != seen) mobile.gameObject.SetActive(seen);
            if (!seen) return;
            Transform hand = rig[HandR].bone, fore = rig[ForearmR].bone;
            var at = hand.position + (hand.position - fore.position).normalized * (0.10f * mobile.lossyScale.x);
            if (listening > calling)
            {
                // Flat against the cheek: its top at the ear, its lower end at the mouth. The bones know where the head is turned.
                var skull = rig[Head_].bone;
                float size = mobile.lossyScale.x;
                var turned = Quaternion.AngleAxis(headYaw, transform.up);
                Vector3 beside = turned * transform.right, ahead = turned * transform.forward, cheek = skull.position + (beside * 0.115f + transform.up * 0.075f + ahead * 0.055f) * size;
                mobile.SetPositionAndRotation(Vector3.Lerp(at, cheek, Mathf.SmoothStep(0f, 1f, listening) * 0.75f), Quaternion.LookRotation(-beside, transform.up * 0.85f - ahead * 0.5f));
                return;
            }
            var face = rig[Head_].bone.position + transform.up * 0.08f + transform.forward * 0.08f - at;
            mobile.SetPositionAndRotation(at, Quaternion.LookRotation(face, transform.up));
        }
    }
}
