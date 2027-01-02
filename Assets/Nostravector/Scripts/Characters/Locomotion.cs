using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// How everybody gets around: walking, running and sprinting from one set of step curves that follow the ground speed,
    /// jumping, the jetpack, swimming and a three-hit combination. Rolling and guarding are in Fighting.cs. Angles are in degrees about the character's own axes, so one
    /// set of numbers serves all eight species; stride length follows their legs.
    /// </summary>
    public partial class PrologueActor
    {
        const int Hips = 0, Chest = 1, Head_ = 2, ThighL = 3, ThighR = 4, ShinL = 5, ShinR = 6, FootL = 7, FootR = 8,
            ArmL = 9, ArmR = 10, ForearmL = 11, ForearmR = 12, HandL = 13, HandR = 14, Count = 15;
        static readonly string[] Names = { "Hips", "Chest", "Head", "Thigh_L", "Thigh_R", "Shin_L", "Shin_R", "Foot_L", "Foot_R", "Arm_L", "Arm_R", "Forearm_L", "Forearm_R", "Hand_L", "Hand_R" };

        // One stride of the right leg in ten steps, heel strike first; the left leg is half a stride behind.
        class Gait
        {
            public float[] hip, knee, ankle;
            public float stride, arm, elbow, lean, hop, twist, mid;
        }
        static readonly Gait Walking = new Gait
        {
            hip = new float[] { 22, 18, 10, 2, -6, -11, -6, 8, 20, 25 }, knee = new float[] { 4, 14, 12, 6, 6, 14, 42, 60, 38, 10 }, ankle = new float[] { 0, -6, 2, 7, 10, 4, -14, -6, 0, 1 },
            stride = 1.5f, arm = 21f, elbow = 14f, lean = 2f, hop = 0f, twist = 6f, mid = 0.15f
        };
        static readonly Gait Running = new Gait
        {
            hip = new float[] { 32, 26, 14, 0, -12, -14, 0, 24, 44, 42 }, knee = new float[] { 18, 36, 38, 24, 16, 38, 80, 98, 70, 30 }, ankle = new float[] { 4, 14, 20, 10, -14, -24, -10, 0, 4, 4 },
            stride = 2.7f, arm = 38f, elbow = 82f, lean = 9f, hop = 0.06f, twist = 11f, mid = 0.15f
        };
        static readonly Gait Sprinting = new Gait
        {
            hip = new float[] { 30, 16, -2, -18, -24, -8, 24, 56, 68, 52 }, knee = new float[] { 22, 30, 26, 16, 24, 72, 112, 112, 72, 32 }, ankle = new float[] { 0, 14, 8, -16, -26, -16, 0, 4, 4, 2 },
            stride = 4.1f, arm = 58f, elbow = 92f, lean = 17f, hop = 0.09f, twist = 14f, mid = 0.12f
        };

        /// <summary>Metres a second over the ground. Below zero the older <see cref="walk"/> is used instead.</summary>
        public float pace = -1f;
        public bool airborne, swimming;
        /// <summary>Metres a second upwards while in the air.</summary>
        public float climb;
        /// <summary>How hard the jetpack pushes, 0 to 1.</summary>
        public float thrust;
        /// <summary>1 at the moment of a hard landing; it wears off by itself.</summary>
        public float squash;
        /// <summary>The height of the ground anywhere near. Feet then stand on slopes instead of floating over them.</summary>
        public Func<float, float, float> terrain;

        /// <summary>True for the frame in which a blow lands.</summary>
        public bool Struck { get; private set; }
        public bool Attacking => attack >= 0;
        /// <summary>True when the model has hands and feet of its own to move.</summary>
        public bool Rigged => joints.ContainsKey("Foot_L") && joints.ContainsKey("Hand_L");
        public Transform Back => joints["Chest"].bone;
        public WandererBody Body => body;

        WandererBody body;
        readonly Joint[] rig = new Joint[Count];
        readonly Vector3[] pose = new Vector3[Count], layer = new Vector3[Count];
        readonly Vector3[] soles = new Vector3[4];
        Joint[] tail, wings;
        float spread, flap, beating;
        /// <summary>True for people who fly by themselves and need no jetpack.</summary>
        public bool Winged => wings != null && wings.Length > 0;
        /// <summary>1 under a roof: the wings are folded flat against the back. 0 outside.</summary>
        [NonSerialized] public float furled;
        /// <summary>How hard the wings push down right now, 0 to 1.</summary>
        public float Wingbeat => beating * Mathf.Max(0f, -Mathf.Cos(flap));
        float leg = 0.9f, cycle, going, flying, floating, afloat, stroke, rising, lastYaw, bank, attackTime, sinceAttack = 9f;
        int attack = -1, combo;
        Vector3 lastPlace, drift;
        /// <summary>How fast the deck under them goes, in metres a second. Capes and coats only trail behind what they walk themselves.</summary>
        [NonSerialized] public Vector3 deckway;

        /// <summary>The fist or fists doing the work, for the streak behind them.</summary>
        public Vector3 Fist => Armed ? End : Technique != null ? Limb : attack == 1 ? HandAt("Hand_L") : attack == 2 ? (HandAt("Hand_L") + HandAt("Hand_R")) * 0.5f : HandAt("Hand_R");
        Vector3 HandAt(string name) => joints.TryGetValue(name, out var j) ? j.bone.position + (j.bone.position - j.bone.parent.position).normalized * 0.1f : transform.position;

        void Measure()
        {
            for (int i = 0; i < Count; i++) joints.TryGetValue(Names[i], out rig[i]);
            tail = joints.ContainsKey("Tail_1") ? new[] { joints["Tail_1"], joints["Tail_2"], joints["Tail_3"] } : Array.Empty<Joint>();
            wings = joints.ContainsKey("Wing_L") && joints.ContainsKey("Wing_R") ? new[] { joints["Wing_L"], joints["Wing_R"] } : Array.Empty<Joint>();
            if (!Rigged) return;
            leg = transform.InverseTransformPoint(rig[ThighR].bone.position).y;
            // Whoever has a tail walks on their toes: the joint above them is a heel that never touches the ground.
            float heel = tail.Length > 0 ? 0.10f : -0.07f, toe = tail.Length > 0 ? 0.30f : 0.19f;
            for (int side = 0; side < 2; side++)
            {
                var foot = rig[FootL + side].bone;
                var p = transform.InverseTransformPoint(foot.position);
                soles[side * 2] = foot.InverseTransformPoint(transform.TransformPoint(new Vector3(p.x, 0f, p.z + heel * leg)));
                soles[side * 2 + 1] = foot.InverseTransformPoint(transform.TransformPoint(new Vector3(p.x, 0f, p.z + toe * leg)));
            }
            lastPlace = ground;
            lastYaw = yaw;
        }

        /// <summary>Starts the next blow of the combination: right, left, and then both hands from above.</summary>
        public bool Attack()
        {
            if (attack >= 0 && attackTime < Free_ || !Recovered) return false;
            bool on = sinceAttack < 0.45f || attack >= 0;
            // Out of a roll they come up with the backhand.
            combo = stunt == Stunt.Roll ? 1 : sinceAttack < 0.45f || attack >= 0 ? (combo + 1) % 3 : 0;
            // One blow runs into the next: the arm goes from where it is, and not by way of rest.
            chained = attack >= 0 || stunt != Stunt.None;
            if (chained) Cut(grip == Grip.None && style != Style.Plain ? 0.07f : 0.13f);
            bounce = 0f;
            stunt = Stunt.None;
            attack = combo;
            if (grip == Grip.None) Follow(on);
            attackTime = charge = delay = 0f;
            drill = drilled && grip == Grip.Rifle && combo == 2 ? Drill.Burst : Drill.None;
            beat = 0;
            flash = false;
            Blows++;
            return true;
        }

        void Still() { for (int i = 0; i < Count; i++) pose[i] = Vector3.zero; }
        void Turn(int bone, float x, float y, float z) => pose[bone] = new Vector3(x, y, z);
        void Lay(int bone, float x, float y = 0f, float z = 0f) => layer[bone] = new Vector3(x, y, z);
        void Clear() { for (int i = 0; i < Count; i++) layer[i] = Vector3.zero; }
        void Blend(float w, int from = 0, int to = Count) { if (w > 0f) for (int i = from; i < to; i++) pose[i] = Vector3.LerpUnclamped(pose[i], layer[i], w); }

        static float At(float[] curve, float phase)
        {
            float u = Mathf.Repeat(phase, 1f) * curve.Length;
            int i = (int)u, n = curve.Length;
            float t = u - i, a = curve[(i + n - 1) % n], b = curve[i % n], c = curve[(i + 1) % n], d = curve[(i + 2) % n];
            return b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));
        }

        /// <summary>Waving, cheering and dancing with real arms.</summary>
        void Express(float beat, float t)
        {
            if (greet > 0f)
            {
                float wave = Mathf.Sin(t * 9f);
                pose[ArmR] = Vector3.Lerp(pose[ArmR], new Vector3(-28f, 0f, 92f), greet);
                pose[ForearmR] = Vector3.Lerp(pose[ForearmR], new Vector3(-14f, 0f, 62f + 20f * wave), greet);
            }
            if (cheer > 0f)
            {
                float up = 112f + 16f * beat;
                pose[ArmL] = Vector3.Lerp(pose[ArmL], new Vector3(-up, 0f, -26f), cheer);
                pose[ArmR] = Vector3.Lerp(pose[ArmR], new Vector3(-up, 0f, 26f), cheer);
                pose[ForearmL] = pose[ForearmR] = Vector3.Lerp(pose[ForearmL], new Vector3(-26f, 0f, 0f), cheer);
            }
            if (dance > 0f)
            {
                float half = Mathf.Sin(t * 3.6f);
                pose[ArmL] = Vector3.Lerp(pose[ArmL], new Vector3(-48f + 26f * half, 0f, -30f - 12f * beat), dance);
                pose[ArmR] = Vector3.Lerp(pose[ArmR], new Vector3(-48f - 26f * half, 0f, 30f + 12f * beat), dance);
                pose[ForearmL] = Vector3.Lerp(pose[ForearmL], new Vector3(-62f, 0f, 0f), dance);
                pose[ForearmR] = Vector3.Lerp(pose[ForearmR], new Vector3(-62f, 0f, 0f), dance);
            }
        }

        // ------------------------------------------------------------ the layers

        void Move(float dt)
        {
            Struck = Thrown = Closed = Slammed = false;
            whirl = high_ = 0f;
            if (pace < 0f || !Rigged) return;
            Stepped = false;
            float ease(float value, bool on, float seconds) => Mathf.MoveTowards(value, on ? 1f : 0f, dt / seconds);
            bool jet = airborne && thrust > 0.01f;
            flying = ease(flying, airborne && !jet && !swimming, 0.13f);
            floating = ease(floating, jet, jet ? 0.22f : 0.35f);
            afloat = ease(afloat, swimming, 0.45f);
            going = Mathf.MoveTowards(going, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.08f, 0.7f, pace)), dt * 6f);
            float turn = Mathf.DeltaAngle(lastYaw, yaw) / Mathf.Max(dt, 0.001f);
            lastYaw = yaw;
            bank = Mathf.Lerp(bank, Mathf.Clamp(-turn * pace * 0.012f, -16f, 16f), 1f - Mathf.Exp(-dt * 7f));
            squash = Mathf.MoveTowards(squash, 0f, dt * 3.2f);

            float pitch = 0f, lift = 0f;
            float onFoot = 1f - Mathf.Max(afloat, Mathf.Max(flying, floating));
            lift += Step(dt, onFoot);
            pitch += InTheAir(ref lift) + InTheWater(dt, ref lift);
            if (squash > 0f)
            {
                float s = Mathf.Sin(Mathf.Clamp01(squash) * Mathf.PI * 0.5f) * onFoot;
                for (int side = 0; side < 2; side++) { pose[ThighL + side].x -= 38f * s; pose[ShinL + side].x += 72f * s; pose[FootL + side].x -= 34f * s; }
                pose[Chest].x += 22f * s;
                pose[ArmL] += new Vector3(12f, 0f, -26f) * s;
                pose[ArmR] += new Vector3(12f, 0f, 26f) * s;
            }
            step_ = dt;
            Twerks();
            Bear(dt);
            Nurse(dt);
            Ready(dt, onFoot);
            Shield(dt, onFoot);
            Strike(dt, ref lift);
            float spin = Perform(dt, onFoot, ref lift);
            Call(dt);
            Smooth(dt);

            transform.SetPositionAndRotation(transform.position + new Vector3(0f, lift, 0f), transform.rotation * Quaternion.Euler(pitch, whirl, bank * (1f - afloat)));
            if (spin != 0f) Tumble(spin);
            standing = Mathf.Max(Mathf.Max(going, Mathf.Max(guard, poise)), squash > 0f || attack >= 0 || stunt != Stunt.None ? 1f : twerk) * onFoot;
            planted = onFoot * (1f - Mathf.Max(Mathf.Max(kneel, seated), collapse));

            var speed = (ground - lastPlace) / Mathf.Max(dt, 0.001f);
            if (speed.sqrMagnitude > 90f * 90f) speed = Vector3.zero;   // moved, not walked
            else speed -= deckway;
            lastPlace = ground;
            drift = Vector3.Lerp(drift, Vector3.ClampMagnitude(-speed * 0.055f + new Vector3(0f, speed.magnitude * 0.018f, 0f), 0.62f), 1f - Mathf.Exp(-dt * 5f));
            if (body != null) body.Drift(drift);
        }
        float standing, planted;
        /// <summary>Seconds that this frame lasts for them.</summary>
        float step_;

        /// <summary>Walk, run and sprint, mixed by speed. Returns how far the stride lifts the whole body.</summary>
        float Step(float dt, float onFoot)
        {
            float run = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(2.1f, 3.4f, pace)), sprint = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(5.4f, 7.8f, pace));
            float Mix(float w, float r, float s) => Mathf.Lerp(Mathf.Lerp(w, r, run), s, sprint);
            Gait a = Walking, b = Running, c = Sprinting;
            float size = leg / 0.9f;
            // A stroll takes shorter steps than a march; the same curves cover both.
            float small = Mathf.Lerp(Mathf.Lerp(0.55f, 1f, Mathf.InverseLerp(0.2f, 1.7f, pace)), 1f, run);
            float stride = Mathf.Lerp(Mathf.Lerp(Walking.stride * small, Running.stride, run), Sprinting.stride, sprint) * size;
            float before = cycle;
            // Sideways the hips turn along with the way they go; further round than that the stride runs backwards.
            float off = Mathf.DeltaAngle(0f, stray), side_ = Mathf.Abs(off) > 100f ? Mathf.DeltaAngle(180f, off) : off;
            if (onFoot > 0f) cycle = Mathf.Repeat(cycle + dt * pace / stride * (Mathf.Abs(off) > 100f ? -1f : 1f), 1f);
            aside = Mathf.Lerp(aside, side_ * 0.78f, 1f - Mathf.Exp(-dt * 10f));
            if (going <= 0f) return 0f;
            Stepped = onFoot > 0.5f && pace > 0.3f && before < 0.5f != cycle < 0.5f;

            Clear();
            for (int side = 0; side < 2; side++)
            {
                float p = cycle + (side == 0 ? 0.5f : 0f);
                Lay(ThighL + side, -Mix(At(a.hip, p), At(b.hip, p), At(c.hip, p)) * small);
                Lay(ShinL + side, Mix(At(a.knee, p), At(b.knee, p), At(c.knee, p)) * small);
                Lay(FootL + side, -Mix(At(a.ankle, p), At(b.ankle, p), At(c.ankle, p)) * small);
                float swing = Mathf.Cos((p + 0.02f) * Mathf.PI * 2f), arm = Mix(a.arm, b.arm, c.arm) * small, elbow = Mix(a.elbow, b.elbow, c.elbow), out_ = (side == 0 ? -1f : 1f) * Mathf.Lerp(3f, 9f, run);
                Lay(ArmL + side, swing * arm + 6f * run, 0f, out_);
                Lay(ForearmL + side, -elbow - swing * -0.22f * arm, 0f, 0f);
            }
            float across = Mathf.Cos(cycle * Mathf.PI * 2f), twist = Mix(a.twist, b.twist, c.twist), lean = Mix(a.lean, b.lean, c.lean);
            Lay(Hips, lean * 0.35f, -across * twist * 0.5f, Mathf.Sin(cycle * Mathf.PI * 2f) * 2.5f);
            Lay(Chest, lean * 0.65f, across * twist, Mathf.Sin(cycle * Mathf.PI * 2f) * -2f);
            Lay(Head_, -lean * 0.75f + headPitch, -across * twist * 0.5f + headYaw);
            Blend(going * onFoot);
            if (Mathf.Abs(aside) > 0.1f)
            {
                float w = going * onFoot;
                pose[Hips].y += aside * w;
                pose[Chest].y -= aside * 0.86f * w;
                pose[Head_].y -= aside * 0.14f * w;
            }
            float mid = Mix(a.mid, b.mid, c.mid);
            return Mix(a.hop, b.hop, c.hop) * size * (0.5f - 0.5f * Mathf.Cos((cycle - mid) * Mathf.PI * 4f)) * going * onFoot;
        }

        float InTheAir(ref float lift)
        {
            float t = Clock, pitch = 0f;
            if (flying > 0f)
            {
                rising = Mathf.Lerp(rising, Mathf.InverseLerp(-7f, 3.5f, climb), 0.2f);
                float up = rising, far = Mathf.InverseLerp(2f, 8f, pace), flap = Mathf.Sin(t * 13f) * 6f * (1f - up);
                Clear();
                Lay(ThighR, Mathf.Lerp(-24f, -62f, up)); Lay(ShinR, Mathf.Lerp(34f, 78f, up)); Lay(FootR, Mathf.Lerp(14f, 24f, up));
                Lay(ThighL, Mathf.Lerp(-10f, 14f + 12f * far, up)); Lay(ShinL, Mathf.Lerp(24f, 34f, up)); Lay(FootL, Mathf.Lerp(16f, 34f, up));
                Lay(ArmL, Mathf.Lerp(-24f, -52f, up), 0f, Mathf.Lerp(-66f, -26f, up) + flap); Lay(ForearmL, Mathf.Lerp(-30f, -58f, up));
                Lay(ArmR, Mathf.Lerp(-18f, 26f, up), 0f, Mathf.Lerp(66f, 24f, up) - flap); Lay(ForearmR, Mathf.Lerp(-30f, -48f, up));
                Lay(Hips, 4f); Lay(Chest, Mathf.Lerp(10f, 4f, up)); Lay(Head_, Mathf.Lerp(8f, -6f, up));
                Blend(flying);
                pitch += 7f * far * up * flying;
            }
            if (floating > 0f)
            {
                float fast = Mathf.InverseLerp(1f, 15f, pace), hum = Mathf.Sin(t * 2.3f), shake = Mathf.Sin(t * 31f) * 0.5f;
                Clear();
                Lay(ThighL, Mathf.Lerp(-10f, 10f, fast) + hum * 4f); Lay(ThighR, Mathf.Lerp(4f, 16f, fast) - hum * 4f);
                Lay(ShinL, Mathf.Lerp(26f, 12f, fast) + hum * 3f); Lay(ShinR, Mathf.Lerp(38f, 22f, fast) - hum * 3f);
                Lay(FootL, 28f); Lay(FootR, 32f);
                Lay(ArmL, Mathf.Lerp(6f, 26f, fast), 0f, -26f - 3f * hum + shake); Lay(ArmR, Mathf.Lerp(6f, 26f, fast), 0f, 26f + 3f * hum + shake);
                Lay(ForearmL, -24f); Lay(ForearmR, -24f);
                Lay(Hips, 0f); Lay(Chest, 4f); Lay(Head_, -0.72f * Mathf.Lerp(4f, 48f, fast));
                Blend(floating);
                pitch += Mathf.Lerp(4f, 48f, fast) * floating;
                lift += hum * 0.05f * floating;
            }
            return pitch;
        }

        float InTheWater(float dt, ref float lift)
        {
            if (afloat <= 0f) return 0f;
            float moving = Mathf.InverseLerp(0.3f, 1.4f, pace), t = Clock;
            stroke = Mathf.Repeat(stroke + dt * Mathf.Lerp(0.5f, 0.95f, Mathf.InverseLerp(1f, 3.2f, pace)), 1f);
            float kick = Mathf.Sin(t * 9f), scull = Mathf.Sin(t * 2.6f);
            Clear();
            for (int side = 0; side < 2; side++)
            {
                float sign = side == 0 ? -1f : 1f, p = Mathf.Repeat(stroke + side * 0.5f, 1f) * Mathf.PI * 2f;
                // Reach ahead, pull down past the chest, and come out wide over the water.
                float reach = 0.5f + 0.5f * Mathf.Cos(p), wide = Mathf.Max(0f, -Mathf.Sin(p));
                Vector3 arm = new Vector3(Mathf.Lerp(-22f, -148f, reach), 0f, sign * (6f + 58f * wide)), fore = new Vector3(-12f - 66f * wide, 0f, 0f);
                Lay(ArmL + side, 0f); layer[ArmL + side] = Vector3.Lerp(new Vector3(-34f, 0f, sign * (46f + 12f * scull)), arm, moving);
                layer[ForearmL + side] = Vector3.Lerp(new Vector3(-38f, 0f, 0f), fore, moving);
                Lay(ThighL + side, Mathf.Lerp(-26f + sign * scull * 12f, 5f + sign * kick * 13f, moving));
                Lay(ShinL + side, Mathf.Lerp(48f - sign * scull * 14f, 12f - sign * kick * 9f, moving));
                Lay(FootL + side, 34f);
            }
            Lay(Hips, 0f, Mathf.Sin(stroke * Mathf.PI * 2f) * 7f * moving);
            Lay(Chest, 0f, Mathf.Sin(stroke * Mathf.PI * 2f) * 13f * moving);
            Lay(Head_, Mathf.Lerp(-4f, -52f, moving));
            Blend(afloat);
            // The body pivots at the feet, so lying down also means coming up to the surface.
            float prone = Mathf.Lerp(8f, 76f, moving);
            lift += (Mathf.Lerp(-leg * 1.42f, -leg * 0.30f, moving) + Mathf.Sin(t * 1.7f) * 0.05f) * afloat;
            return prone * afloat;
        }

        static readonly float[] Lengths = { 0.44f, 0.44f, 0.66f };

        void Strike(float dt, ref float lift)
        {
            sinceAttack += dt;
            if (attack < 0) return;
            float before = attackTime;
            attackTime += dt * haste / Length_;
            // Held back with the arm drawn, for as long as they like or up to a point.
            if (before < Drawn && attackTime >= Drawn && drill is Drill.None or Drill.Burst && (delay > 0f || holding && grip != Grip.Pick && charge < LongestCharge))
            {
                attackTime = Drawn - 0.0001f;
                delay -= dt;
                charge += dt;
                Gathers();
            }
            else if (before < Drawn && attackTime >= Drawn && drilled && charge > 0.14f && drill is Drill.None or Drill.Burst)
            {
                // Held back, there is no burst; and with somebody in reach they are off the ground
                drill = Drill.None;
                if (charge > 0.30f && spring.HasValue && grip == Grip.Rifle) { Springs_(); before = 0f; }
            }
            var beats = Beats_(drill);
            Struck = beat < beats.Length && attackTime >= beats[beat];
            if (Struck) beat++;
            Thrown = drill == Drill.Lob && before < 0.42f && attackTime >= 0.42f;
            Closed = drill == Drill.Hold && before < Shuts && attackTime >= Shuts;
            // From the crossed arms to the shoulder within a moment
            if (drill == Drill.Hold && before < Opens && attackTime >= Opens) Cut(0.16f);
            if (Struck && Shoots) Fires();
            if (attackTime >= 1f) { attack = -1; sinceAttack = 0f; flash = false; drill = Drill.None; return; }
            float u = attackTime;
            float ready = chained ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.Min(u / 0.17f, 1f)), done = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Lowers, 1f, u));
            // The hips go first, then the shoulders, then the arm.
            float swing = Whip(0f), hips = Whip(0.045f), chest = Whip(0.022f);
            float W(float a, float b) => Mathf.LerpUnclamped(a, b, swing);
            float H(float a, float b) => Mathf.LerpUnclamped(a, b, hips);
            float C(float a, float b) => Mathf.LerpUnclamped(a, b, chest);
            Clear();
            float whole = Levelled ? -1f : Performs(u, ref lift);
            if (whole >= 0f) { }
            else if (grip != Grip.None) lift += Blow(swing, hips, chest, u, Went, done);
            else if (Bare) whole = Fights(u, ref lift);
            else if (attack == 2)
            {
                Lay(Hips, H(-9f, 16f)); Lay(Chest, C(-20f, 36f)); Lay(Head_, C(8f, -20f));
                Lay(ArmL, W(-150f, -52f), 0f, W(-10f, 2f)); Lay(ArmR, W(-150f, -52f), 0f, W(10f, -2f));
                Lay(ForearmL, W(-50f, -8f)); Lay(ForearmR, W(-50f, -8f));
                Lay(ThighL, H(-8f, -48f)); Lay(ShinL, H(14f, 56f)); Lay(FootL, H(0f, -10f));
                Lay(ThighR, H(8f, -6f)); Lay(ShinR, H(14f, 58f)); Lay(FootR, H(8f, -14f));
                lift += 0.20f * Mathf.Sin(Mathf.InverseLerp(Drawn, Hit + 0.04f, u) * Mathf.PI) * (1f - done);
            }
            else
            {
                // The left hook is the right cross in a mirror, thrown wider.
                bool left = attack == 1;
                float m = left ? -1f : 1f, wide = left ? 30f : 8f;
                int near = left ? ArmL : ArmR, far = left ? ArmR : ArmL, nearFore = near + 2, farFore = far + 2;
                Lay(Hips, H(3f, 9f), m * H(20f, -24f)); Lay(Chest, C(4f, 14f), m * C(34f, -36f), m * C(4f, -7f)); Lay(Head_, -8f, m * C(-34f, 46f));
                Lay(near, W(-34f, -88f), 0f, m * W(16f + wide, left ? 14f : 2f)); Lay(nearFore, W(-112f, left ? -36f : -6f));
                Lay(far, W(-46f, -30f), 0f, -m * 12f); Lay(farFore, -108f);
                Lay(left ? ThighR : ThighL, H(-20f, -40f)); Lay(left ? ShinR : ShinL, H(28f, 42f)); Lay(left ? FootR : FootL, H(-6f, 0f));
                Lay(left ? ThighL : ThighR, H(4f, 24f)); Lay(left ? ShinL : ShinR, H(26f, 14f)); Lay(left ? FootL : FootR, H(-20f, -22f));
            }
            float w = whole >= 0f ? whole : ready * (1f - done), legs = w * (1f - (Bare && technique.Kicks ? 0f : Mathf.Clamp01(pace / 2.4f))) * (1f - Mathf.Max(flying, Mathf.Max(floating, afloat)));
            Blend(w, Hips, ThighL);
            Blend(legs, ThighL, ArmL);
            Blend(w, ArmL, Count);
            striking = w;
        }

        // ------------------------------------------------------------ onto the bones

        void Settle()
        {
            for (int i = 0; i < Count; i++) Set(rig[i], pose[i]);
            for (int i = 0; i < tail.Length; i++)
            {
                float t = Clock * 1.9f - i * 0.8f, lively = 0.6f + going + floating;
                Set(tail[i], new Vector3(Mathf.Sin(t * 0.7f) * 3f - going * 5f, Mathf.Sin(t) * 9f * lively + Mathf.Sin(cycle * Mathf.PI * 2f - i * 0.7f) * 8f * going, 0f));
            }
            Beat();
            if (pace < 0f || !Rigged) return;
            if (stunt is Stunt.Roll or Stunt.Thrown || Tricks) { transform.position += new Vector3(0f, ground.y + high_ - Lying(), 0f); return; }
            if (planted <= 0f) return;

            // Bring the lowest heel or toe down onto the ground, keeping the bounce of the stride.
            float hop = transform.position.y - ground.y;
            if (standing > 0f) transform.position += new Vector3(0f, -Lowest() * standing, 0f);
            if (terrain == null) return;
            float l = Under(FootL), r = Under(FootR), drop = Mathf.Clamp(Mathf.Min(l, r), -0.4f, 0f);
            transform.position += new Vector3(0f, drop * planted, 0f);
            Plant(ThighL, (l - drop) * planted, hop);
            Plant(ThighR, (r - drop) * planted, hop);

            float Lowest()
            {
                float low = float.MaxValue;
                for (int i = 0; i < 4; i++) low = Mathf.Min(low, rig[FootL + i / 2].bone.TransformPoint(soles[i]).y);
                return low - ground.y - hop;
            }
            float Under(int foot)
            {
                var p = rig[foot].bone.position;
                return Mathf.Clamp(terrain(p.x, p.z) - terrain(ground.x, ground.z), -0.45f, 0.45f);
            }
        }

        /// <summary>Wings fold back on the ground, open in the air and beat while they climb.</summary>
        void Beat()
        {
            if (!Winged) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f), up = Mathf.Max(flying, floating);
            spread = Mathf.Lerp(spread, up, 1f - Mathf.Exp(-dt * 9f));
            beating = Mathf.Lerp(beating, floating, 1f - Mathf.Exp(-dt * 7f));
            flap = Mathf.Repeat(flap + dt * Mathf.Lerp(2f, 11f, beating), Mathf.PI * 2f);
            float bounce = Mathf.Abs(Mathf.Sin(cycle * Mathf.PI * 2f)) * going * (1f - spread), tuck = stunt == Stunt.Roll ? 16f : 0f;
            float back = Mathf.Lerp(20f + 3f * Mathf.Sin(Clock * 1.3f) + 5f * bounce + tuck, -14f, spread);
            float lift = Mathf.Lerp(-3f + 4f * bounce, 9f + Mathf.Sin(flap) * Mathf.Lerp(3f, 33f, beating), spread), pitch = Mathf.Cos(flap) * 10f * beating * spread;
            float shut = furled * (1f - spread), breath = Mathf.Sin(Clock * 1.3f);
            pitch = Mathf.Lerp(pitch, -50f, shut); back = Mathf.Lerp(back, 45f + 1.5f * breath, shut); lift = Mathf.Lerp(lift, -35f + breath, shut);
            Set(wings[0], new Vector3(pitch, -back, -lift));
            Set(wings[1], new Vector3(pitch, back, lift));
        }

        /// <summary>Raises one foot by bending the leg above it.</summary>
        void Plant(int thigh, float up, float hop)
        {
            if (up < 0.004f) return;
            Transform a = rig[thigh].bone, b = rig[thigh + 2].bone, c = rig[thigh + 4].bone;
            var keep = c.rotation;
            Vector3 pa = a.position, pb = b.position, pc = c.position, to = pc + new Vector3(0f, up, 0f);
            float ab = (pb - pa).magnitude, bc = (pc - pb).magnitude, ac = (pc - pa).magnitude, at = Mathf.Clamp((to - pa).magnitude, Mathf.Abs(ab - bc) + 0.02f, ab + bc - 0.002f);
            var axis = Vector3.Cross(pc - pa, pb - pa);
            axis = axis.sqrMagnitude < 1e-6f || Vector3.Dot(axis, transform.right) > 0f ? -transform.right : axis.normalized;
            float Corner(float p, float q, float opposite) => Mathf.Acos(Mathf.Clamp((p * p + q * q - opposite * opposite) / (2f * p * q), -1f, 1f)) * Mathf.Rad2Deg;
            a.rotation = Quaternion.AngleAxis(Corner(ab, at, bc) - Corner(ab, ac, bc), axis) * a.rotation;
            b.rotation = Quaternion.AngleAxis(Corner(ab, bc, at) - Corner(ab, bc, ac), axis) * b.rotation;
            a.rotation = Quaternion.FromToRotation(c.position - pa, to - pa) * a.rotation;
            c.rotation = keep;
        }

        static void Set(Joint j, Vector3 turn)
        {
            if (j != null) j.bone.localRotation = Quaternion.AngleAxis(turn.y, j.up) * Quaternion.AngleAxis(turn.x, j.right) * Quaternion.AngleAxis(turn.z, j.forward) * j.rest;
        }
    }
}
