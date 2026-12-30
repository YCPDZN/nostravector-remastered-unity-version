using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// How somebody moves who was made in the Species Creator. Two legs walk like everybody's, and arms, blows and gestures are everybody's as well. Any other
    /// number of legs is set down one after the other from here, a body without legs winds its way along, and whatever else they have lives by itself.
    /// </summary>
    public partial class PrologueActor
    {
        KinBody kin;
        Transform[] kinBones;
        Quaternion[] armRest;
        float kinCycle, kinClock, kinBlink = 2f, kinTilt, kinRise, kinWings, kinSeed, kinShift;

        /// <summary>Made in the Species Creator.</summary>
        public bool OwnKind => kin != null;
        /// <summary>From the spine to the skin at the shoulders, how level their back is, and whether they have wings from there.</summary>
        public float Thickness => kin == null ? 0.2f : kin.kin.spine[kin.chest].r;
        public float Level => kin?.level ?? 0f;
        public bool Flaps => kin != null && kin.joints.ContainsKey("Flap");
        /// <summary>For stages that go on while time stands still.</summary>
        [NonSerialized] public float ownClock = -1f;
        /// <summary>Their mouth goes, without anything being said.</summary>
        [NonSerialized] public bool talks;
        float Clock => ownClock >= 0f ? ownClock : Time.time;

        public void Take(WandererBody body, KinBody kind, Transform[] bones)
        {
            kin = kind;
            kinBones = bones;
            kinSeed = Mathf.Repeat(GetInstanceID() * 0.137f, 7f);
            armRest = new Quaternion[kind.arms.Count];
            // Arms are let down for walking about: in the creator they are where one likes to look at them
            for (int i = 0; i < kind.arms.Count; i++)
            {
                var l = kind.arms[i];
                float upper = (l.b - l.a).magnitude, fore = (l.c - l.b).magnitude, whole = upper + fore + l.thick * 2.5f, room = l.a.y * 0.86f;
                float down = Mathf.Min(whole * 0.96f, room), ahead = Mathf.Sqrt(Mathf.Max(whole * whole - down * down, 0.0004f));
                var hang = new Vector3(l.side * whole * 0.16f, -down, ahead * 0.85f).normalized;
                var bend = Quaternion.AngleAxis(-14f, Vector3.right) * hang;
                var turn = Quaternion.FromToRotation((l.b - l.a).normalized, hang);
                bones[l.upper].localRotation = armRest[i] = turn;
                bones[l.lower].localRotation = Quaternion.Inverse(turn) * Quaternion.FromToRotation((l.c - l.b).normalized, bend);
            }
            Take(body);
        }

        Vector3 Flat_(Vector3 local) => Quaternion.Euler(0f, yaw, 0f) * local;

        /// <summary>After everything else, once a frame.</summary>
        void OwnWays(float dt)
        {
            if (kin == null) return;
            kinClock += dt;
            float t = kinClock + kinSeed, speed = pace >= 0f ? pace : walk * 1.3f, move = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.6f, speed));
            float air = Mathf.Max(flying, floating), down = Mathf.Max(collapse, supine), upright = 1f - kin.level;
            int pairs = kin.legs.Count / 2;
            bool rolls = stunt == Stunt.Roll;
            float long_ = 0f;
            foreach (var l in kin.legs) long_ = Mathf.Max(long_, l.a.y);
            float stride = pairs == 0 ? 0.9f : Mathf.Lerp(long_ * 1.5f, long_ * 3.4f, Mathf.InverseLerp(1f, 6f, speed));
            kinCycle = Mathf.Repeat(kinCycle + dt * speed / Mathf.Max(stride, 0.25f), 1f);

            if (pairs != 1 && !rolls && down < 0.4f)
            {
                // The back of somebody level does not lean the way a person's does
                float k = Mathf.Lerp(1f, 0.28f, kin.level);
                Set(rig[Hips], new Vector3(pose[Hips].x * k, pose[Hips].y * 0.5f, pose[Hips].z * k));
                Set(rig[Chest], new Vector3(pose[Chest].x * Mathf.Lerp(1f, 0.4f, kin.level), pose[Chest].y * 0.6f, pose[Chest].z * 0.6f));
                Stands(dt, t, speed, move, air, stride, pairs);
            }
            if (kin.legs.Count > 2 && (rolls || down >= 0.4f)) foreach (var l in kin.legs) if (l.pair > 0) Folds(l, 0.6f);
            Others(t, move);
            Trails(t, move, air, speed);
            Lives(dt, t, air);
        }

        /// <summary>On the ground with all feet, along its slope, one after the other.</summary>
        void Stands(float dt, float t, float speed, float move, float air, float stride, int pairs)
        {
            var ahead = Flat_(Vector3.forward);
            float High(Vector3 p) => terrain != null ? terrain(p.x, p.z) : ground.y;
            float here = terrain != null ? High(ground) : ground.y, half = Mathf.Max(kin.Length * 0.32f, 0.2f), tilt = 0f, rise = 0f;
            if (terrain != null && air < 0.5f)
            {
                float a = High(ground + ahead * half), b = High(ground - ahead * half);
                if (Mathf.Abs(a - b) < half * 3f) { tilt = Mathf.Atan2(b - a, half * 2f) * Mathf.Rad2Deg; rise = Mathf.Clamp((a + b) * 0.5f - here, -0.3f, 0.3f); }
            }
            float soon = 1f - Mathf.Exp(-dt * 9f);
            kinTilt = Mathf.Lerp(kinTilt, Mathf.Clamp(tilt, -34f, 34f) * (1f - air), soon);
            kinRise = Mathf.Lerp(kinRise, rise * (1f - air), soon);
            float gallop = Mathf.InverseLerp(3.5f, 7f, speed), beat = kinCycle * Mathf.PI * 2f;
            float bob = pairs == 0 ? 0f : (Mathf.Abs(Mathf.Sin(beat)) * 0.05f * move + Mathf.Max(0f, Mathf.Sin(beat * 1f)) * 0.10f * gallop) * kin.legs[0].a.y;
            float hop = (dance + cheer) * Mathf.Abs(Mathf.Sin(t * 5.2f)) * 0.14f, sit = -0.34f * Mathf.Max(seated, kneel) * (pairs == 0 ? 0f : kin.legs[0].a.y);
            float swim = afloat * -0.45f * kin.height, fly = air * Mathf.Sin(t * 2.1f) * 0.04f;
            transform.SetPositionAndRotation(ground + new Vector3(0f, kinRise + bob + hop + sit + swim + fly, 0f) + ahead * (0.22f * striking * kin.level),
                Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(kinTilt + (gallop * Mathf.Sin(beat) * 5f + 9f * air * move) * kin.level, 0f, sway + dance * Mathf.Sin(t * 5.2f) * 7f + bank * 0.5f));
            var turned = Quaternion.Euler(kinTilt, yaw, 0f);
            foreach (var l in kin.legs)
            {
                // Those opposite each other together; at a gallop the hind ones and then the others
                float phase = Mathf.Repeat(kinCycle + (l.side > 0 ? 0f : Mathf.Lerp(0.5f, 0.14f, gallop)) + l.pair * Mathf.Lerp(0.5f, 0.42f, gallop), 1f), on = Mathf.Lerp(0.62f, 0.42f, gallop), step, lift;
                if (phase < on) { step = 0.5f - phase / on; lift = 0f; } else { float u = (phase - on) / (1f - on); step = -0.5f + Mathf.SmoothStep(0f, 1f, u); lift = Mathf.Sin(u * Mathf.PI); }
                float reach = Mathf.Min(stride * on, l.a.y * 1.5f) * move, stamp = dance * Mathf.Max(0f, Mathf.Sin(t * 5.2f + l.pair * 1.6f + (l.side > 0 ? 0f : Mathf.PI)));
                var foot = ground + Flat_(new Vector3(l.c.x, 0f, l.c.z + step * reach));
                float floor = terrain != null ? High(foot) : ground.y;
                if (Mathf.Abs(floor - ground.y) > l.a.y) floor = ground.y;
                foot.y = floor + l.ankle + (lift * move * Mathf.Lerp(0.22f, 0.36f, gallop) + stamp * 0.25f) * l.a.y;
                if (air + afloat > 0.01f)
                {
                    float paddle = Mathf.Sin(t * 6f + l.pair * 1.7f + (l.side > 0 ? 0f : Mathf.PI)) * 0.16f * l.a.y * afloat;
                    foot = Vector3.Lerp(foot, transform.TransformPoint(new Vector3(l.c.x * 0.85f, l.c.y + l.a.y * 0.24f, l.c.z - l.a.y * 0.25f + paddle)), Mathf.Max(air, afloat));
                }
                Steps(l, foot, turned * Quaternion.AngleAxis(lift * move * 26f, Vector3.right));
            }
        }

        /// <summary>Bends one leg so that its foot is there.</summary>
        void Steps(KinBody.Limb l, Vector3 foot, Quaternion sole)
        {
            Transform a = kinBones[l.upper], b = kinBones[l.lower], c = kinBones[l.end];
            float ab = (l.b - l.a).magnitude, bc = (l.c - l.b).magnitude;
            Vector3 pa = a.position, to = foot - pa;
            float far = Mathf.Clamp(to.magnitude, Mathf.Abs(ab - bc) + 0.005f, (ab + bc) * 0.999f);
            if (to.sqrMagnitude < 1e-6f) return;
            var way = to.normalized;
            // The knee goes on pointing to where it was made to point
            Vector3 rest = (l.c - l.a).normalized, out_ = Vector3.ProjectOnPlane(l.b - l.a, rest);
            if (out_.sqrMagnitude < 1e-5f) out_ = new Vector3(0f, 0f, l.pair == 0 ? -1f : 1f);
            var hint = Vector3.ProjectOnPlane(transform.rotation * out_, way);
            if (hint.sqrMagnitude < 1e-6f) return;
            hint.Normalize();
            float cos = Mathf.Clamp((ab * ab + far * far - bc * bc) / (2f * ab * far), -1f, 1f);
            var knee = pa + way * (ab * cos) + hint * (ab * Mathf.Sqrt(1f - cos * cos));
            Quaternion Frame(Vector3 along, Vector3 side) => Quaternion.LookRotation(along, side);
            Vector3 was = out_.normalized;
            a.rotation = Frame(knee - pa, hint) * Quaternion.Inverse(Frame(l.b - l.a, was));
            b.rotation = Frame(pa + way * far - b.position, hint) * Quaternion.Inverse(Frame(l.c - l.b, was));
            c.rotation = sole;
        }

        void Folds(KinBody.Limb l, float much)
        {
            kinBones[l.upper].localRotation = Quaternion.AngleAxis(-40f * much, Vector3.right);
            kinBones[l.lower].localRotation = Quaternion.AngleAxis(70f * much, Vector3.right);
        }

        /// <summary>The second pair of arms, and the third: they do what the first does, only less and later.</summary>
        void Others(float t, float move)
        {
            for (int i = 0; i < kin.arms.Count; i++)
            {
                var l = kin.arms[i];
                if (l.pair == 0) continue;
                int near = l.side < 0 ? ArmL : ArmR;
                var p = pose[near] * (0.72f - 0.12f * l.pair) + new Vector3(Mathf.Sin(t * 1.3f + l.pair) * 3f - 7f * l.pair, 0f, l.side * 7f * l.pair);
                kinBones[l.upper].localRotation = Quaternion.AngleAxis(p.y, Vector3.up) * Quaternion.AngleAxis(p.x, Vector3.right) * Quaternion.AngleAxis(p.z, Vector3.forward) * armRest[i];
            }
        }

        /// <summary>The tail goes after them, and a body without legs winds.</summary>
        void Trails(float t, float move, float air, float speed)
        {
            bool winds = kin.legs.Count == 0;
            float wide = winds ? 17f * move : 0f, beat = kinCycle * Mathf.PI * 2f;
            for (int i = 0; i < kin.rump.Count; i++)
            {
                float late = i * 0.85f, lazy = Mathf.Sin(t * 1.25f - late) * Mathf.Lerp(5f, 9f, i / 4f), wag = Mathf.Sin(t * 11f - late) * 13f * Mathf.Max(greet, Mathf.Max(cheer, dance));
                float side = lazy + wag + Mathf.Sin(beat - late) * (winds ? wide : 7f * move), up = winds ? 0f : -Mathf.Min(speed, 7f) * 1.3f * kin.level + Mathf.Sin(t * 0.8f - late) * 2f;
                kinBones[kin.rump[i]].localRotation = Quaternion.Euler(up, side, 0f);
            }
            for (int i = 0; i < kin.neck.Count; i++)
                kinBones[kin.neck[i]].localRotation = Quaternion.Euler(Mathf.Sin(t * 1.1f + i) * 1.2f, winds ? Mathf.Sin(beat + (i + 1) * 0.9f) * wide * 0.7f : 0f, 0f);
        }

        // ------------------------------------------------------------ eyes, ears, mouth and wings

        List<KinBody.Joint> Those(string name) => kin.joints.TryGetValue(name, out var l) ? l : None_;
        static readonly List<KinBody.Joint> None_ = new List<KinBody.Joint>();

        void Lives(float dt, float t, float air)
        {
            if ((kinBlink -= dt) < -0.16f) kinBlink = 1.6f + Mathf.Repeat(t * 7.31f, 4.2f);
            float shut = kinBlink < 0f ? Mathf.Sin(Mathf.Clamp01(-kinBlink / 0.16f) * Mathf.PI) : 0f;
            shut = Mathf.Max(shut, Mathf.Clamp01(Mathf.Max(collapse, supine) * 1.4f - 0.6f));
            foreach (var j in Those("Eye")) kinBones[j.bone].localScale = new Vector3(1f, 1f - 0.92f * shut, 1f);
            foreach (var j in Those("Stalk")) kinBones[j.bone].localRotation = Quaternion.Euler(Mathf.Sin(t * 0.9f + j.side) * 9f, Mathf.Sin(t * 0.6f + j.side * 2f) * 14f, 0f);

            float voice = talks || body != null && body.SpeaksUntil > Time.time ? Mathf.Clamp01(0.25f + 0.55f * Mathf.Sin(t * 19f) * Mathf.Sin(t * 7.3f + 1f) + 0.35f * Mathf.Sin(t * 31f)) : 0f;
            float gape = Mathf.Max(voice, Mathf.Max(cheer * 0.7f, attack >= 0 ? Mathf.Sin(Mathf.Clamp01(attackTime) * Mathf.PI) : 0f));
            foreach (var j in Those("Jaw")) kinBones[j.bone].localRotation = Quaternion.Euler(gape * 24f, 0f, 0f);
            foreach (string s in Mandibles) foreach (var j in Those(s)) kinBones[j.bone].localRotation = Quaternion.Euler(0f, (s == "MandibleL" ? -1f : 1f) * (6f + gape * 26f + 3f * Mathf.Sin(t * 2.3f)), 0f);
            foreach (var j in Those("Trunk")) kinBones[j.bone].localRotation = Quaternion.Euler(Mathf.Sin(t * 1.1f) * 8f - 34f * Mathf.Max(greet, cheer), Mathf.Sin(t * 0.7f) * 9f, 0f);
            foreach (var j in Those("Trunk2")) kinBones[j.bone].localRotation = Quaternion.Euler(Mathf.Sin(t * 1.1f - 0.9f) * 15f - 40f * Mathf.Max(greet, cheer), Mathf.Sin(t * 0.7f - 0.9f) * 14f, 0f);

            float twitch = Mathf.Max(0f, Mathf.Sin(t * 0.73f) - 0.93f) * 14f;
            foreach (var j in Those("Ear")) kinBones[j.bone].localRotation = Quaternion.Euler(-Mathf.Min(pace, 6f) * 3.5f * Mathf.Clamp01(going) + Mathf.Sin(t * 26f) * 14f * twitch, 0f, j.side * (Mathf.Sin(t * 1.4f + j.side) * 4f + 10f * greet));

            // Folded back over the ground, and beating in the air
            kinWings = Mathf.Lerp(kinWings, Mathf.Max(air, 0.75f * Mathf.Max(cheer, dance)), 1f - Mathf.Exp(-dt * 7f));
            float beat_ = Mathf.Sin(t * 12f), late_ = Mathf.Sin(t * 12f - 1f), breath = Mathf.Sin(t * 1.5f) * 2f;
            foreach (var j in Those("Flap")) kinBones[j.bone].localRotation = Quaternion.Slerp(Quaternion.Euler(0f, j.side * (58f + breath), j.side * (22f + breath)), Quaternion.Euler(0f, 0f, j.side * (beat_ * 34f + 8f)), kinWings);
            foreach (var j in Those("Flap2")) kinBones[j.bone].localRotation = Quaternion.Slerp(Quaternion.Euler(0f, j.side * 26f, 0f), Quaternion.Euler(0f, 0f, j.side * late_ * 26f), kinWings);
        }
        static readonly string[] Mandibles = { "MandibleL", "MandibleR" };
    }
}
