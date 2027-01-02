using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What Orion Mascar does with a rifle besides shooting straight.</summary>
    public enum Drill { None, Burst, Butt, Lob, Leap, Charge, Hold }

    /// <summary>
    /// Orion's way with the carapace rifle, for whoever he has taught it (Combat/MascarFight.cs is where it comes from): the third of three quick shots is a
    /// burst of four, the butt for whoever is too close, a grenade, a leap onto them when the trigger was held back, the shoulder when they come running,
    /// and the crossed arms, which hold everybody around in place while six rounds go into them.
    /// Each is a blow like any other, only that some of them land more than once. Who is hit is up to whoever moves them.
    /// </summary>
    public partial class PrologueActor
    {
        /// <summary>They know how. It counts for a rifle and nothing else.</summary>
        [NonSerialized] public bool drilled;
        /// <summary>Metres to whoever they would leap onto. Null when there is nobody, and then a shot that was held back is only a stronger one.</summary>
        [NonSerialized] public float? spring;

        /// <summary>Metres between their head and the ceiling.</summary>
        [NonSerialized] public float headroom = 9f;

        Drill drill;
        int beat;
        float leapFar;

        /// <summary>What they are doing just now. None for a plain shot too.</summary>
        public Drill Drill => attack < 0 ? Drill.None : drill;
        /// <summary>True for the frame in which a grenade leaves their hand.</summary>
        public bool Thrown { get; private set; }
        /// <summary>True for the frame in which whoever is inside the ring cannot move any more.</summary>
        public bool Closed { get; private set; }
        /// <summary>Their arms are crossed. The rifle is out of the way.</summary>
        public bool Folded => attack >= 0 && drill == Drill.Hold && attackTime > 0.04f && attackTime < Opens;
        /// <summary>From the crossed arms to the last round no blow puts them off. It hurts all the same.</summary>
        bool Unmoved => attack >= 0 && drill == Drill.Hold && attackTime < Lowers;
        /// <summary>How far out the ring is, 0 to 1. Below nought there is none.</summary>
        public float Ring => attack < 0 || drill != Drill.Hold || attackTime > Shuts ? -1f : Mathf.InverseLerp(0.08f, Shuts, attackTime);
        /// <summary>Nobody was inside it, and so there is nobody to shoot at.</summary>
        public void Lets_go() { if (attack >= 0 && drill == Drill.Hold) { Cut(0.18f); beat = Six_.Length; attackTime = Mathf.Max(attackTime, 0.90f); } }
        /// <summary>On the way to somebody, and nothing else decides where they go.</summary>
        public bool Carried => attack >= 0 && drill is Drill.Leap or Drill.Charge && attackTime < Ends_(drill);
        /// <summary>Off the ground in the middle of a leap.</summary>
        public bool Leaping => attack >= 0 && drill == Drill.Leap && attackTime > Off && attackTime < Down_;

        /// <summary>Metres past the reach of an arm, degrees to either side, and what one hit is worth in plain ones.</summary>
        public float Reaches => Technique is Technique t ? t.reach : Drill switch { Drill.Butt => 0.5f, Drill.Leap => Stamps - 1.9f, Drill.Charge => 0.2f, _ => Arms.Reach(grip) };
        public float Sweeps => Drill switch { Drill.Butt => 62f, Drill.Leap => 180f, Drill.Charge => 75f, _ => Arms.Sweep(grip) };
        public float Force => Technique is Technique t ? t.force * (1f + 0.4f * Charged) : Drill switch { Drill.Burst or Drill.Hold => 0.62f, Drill.Butt => 1.25f, Drill.Leap => 2.1f + 0.5f * Charged, Drill.Charge => 0.75f, _ => (1f + 1.15f * Charged) * (Combo == 2 ? 1.35f : 1f) };
        /// <summary>How hard it looks and feels, 0 to 1.</summary>
        public float Hardness => Technique is Technique t ? Mathf.Clamp01(t.hard + 0.3f * Charged) : Drill switch { Drill.Burst or Drill.Hold => 0.2f, Drill.Butt => 0.6f, Drill.Leap => 1f, Drill.Charge => 0.7f, _ => Mathf.Clamp01(Charged + (Combo == 2 ? 0.45f : 0f)) };
        /// <summary>It is the round that hits, and not what they throw their weight behind.</summary>
        public bool Shoots => grip == Grip.Rifle && Drill is Drill.None or Drill.Burst or Drill.Hold;

        /// <summary>How far they leap at most, and how wide the ring is that they land with.</summary>
        public const float Springs = 9f, Stamps = 4.6f;
        const float Off = 0.14f, Down_ = 0.60f, Runs_ = 0.10f, Stops_ = 0.80f, Fast = 10.5f, Shuts = 0.40f, Opens = 0.43f;

        static readonly float[] Once_ = { Hit }, Four_ = { 0.36f, 0.48f, 0.60f, 0.72f }, Down1_ = { Down_ }, Six_ = { 0.520f, 0.584f, 0.648f, 0.712f, 0.776f, 0.840f }, Ram_ = { 0.20f, 0.36f, 0.52f, 0.68f }, Never_ = { };
        static float[] Beats_(Drill d) => d switch { Drill.Burst => Four_, Drill.Hold => Six_, Drill.Leap => Down1_, Drill.Charge => Ram_, Drill.Lob => Never_, _ => Once_ };
        static float Ends_(Drill d) => d == Drill.Leap ? Down_ : Stops_;
        /// <summary>Seconds.</summary>
        float Length_ => drill switch { Drill.Burst => 0.95f, Drill.Butt => 0.56f, Drill.Lob => 0.72f, Drill.Leap => 1.05f, Drill.Charge => 0.95f, Drill.Hold => 2.5f, _ => !Bare ? Lasts(grip, attack) : flash ? 0.44f : technique.length };
        /// <summary>From when on the next one may follow.</summary>
        float Free_ => drill switch { Drill.None => !Bare ? 0.56f : technique.grabs ? 0.84f : heavy_ || technique.turns != 0f ? 0.72f : 0.50f, Drill.Butt => 0.62f, Drill.Leap => 0.76f, Drill.Lob => 0.70f, Drill.Hold => 0.92f, _ => 0.82f };
        /// <summary>Out of a leap or a charge nobody rolls away.</summary>
        bool Bound_ => attack >= 0 && drill is Drill.Leap or Drill.Charge && attackTime < Ends_(drill);

        float Rushing => drill == Drill.Leap ? attackTime > Off && attackTime < Down_ ? leapFar / ((Down_ - Off) * Length_) * haste : 0f
            : attackTime > Runs_ && attackTime < Stops_ ? Fast * Mathf.SmoothStep(0.35f, 1f, Mathf.InverseLerp(Runs_, 0.22f, attackTime)) : 0f;

        /// <summary>One of them by itself: the butt, a grenade, or the shoulder.</summary>
        public bool Drills(Drill what)
        {
            if (grip != Grip.Rifle || !Attack()) return false;
            // The next plain shot is a first one again
            combo = attack = 0;
            drill = what;
            return true;
        }

        /// <summary>The trigger was held back, and there is somebody to land on.</summary>
        void Springs_()
        {
            Cut(0.13f);
            drill = Drill.Leap;
            // To where they stand, less an arm's length
            leapFar = Mathf.Clamp(spring.Value - 0.9f, 0.2f, Springs);
            attackTime = 0f; beat = 0; combo = 0;
            Blows++;
        }

        /// <summary>It is done with a rifle at the shoulder, like any other shot.</summary>
        bool Levelled => drill is Drill.None or Drill.Burst || drill == Drill.Hold && attackTime >= Opens;
        /// <summary>When the last round went, for the kick of it, and from when on the rifle comes down.</summary>
        float Went => beat > 0 && drill == Drill.Burst ? Four_[beat - 1] : beat > 0 && drill == Drill.Hold ? Six_[beat - 1] : Hit;
        float Lowers => drill == Drill.Burst ? 0.84f : drill == Drill.Hold ? 0.90f : 0.68f;

        /// <summary>What the body does, laid over the pose.</summary>
        /// <returns>How much of it there is.</returns>
        float Performs(float u, ref float lift)
        {
            float Part(float from, float to) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, u));
            both = 1f; second = 0.36f;
            switch (drill)
            {
                case Drill.Butt:
                {
                    // Back over the shoulder, and then the stock goes first
                    float back = Part(0f, 0.22f), on = Part(0.24f, Hit), t = -0.35f * back * (1f - on) + on;
                    float M(float a, float b) => Mathf.LerpUnclamped(a, b, t);
                    Lay(Hips, M(3f, 10f), M(20f, -26f)); Lay(Chest, M(0f, 15f), M(28f, -36f)); Lay(Head_, -7f, M(-36f, 46f));
                    Lay(ArmR, M(-30f, -84f), 0f, M(24f, -14f)); Lay(ForearmR, M(-112f, -52f));
                    Lay(ArmL, M(-66f, -38f), 0f, M(16f, -6f)); Lay(ForearmL, M(-50f, -94f));
                    Lay(ThighL, M(-18f, -42f), 0f, -3f); Lay(ShinL, M(28f, 44f)); Lay(FootL, M(-6f, 0f));
                    Lay(ThighR, M(6f, 25f), 0f, 4f); Lay(ShinR, M(26f, 16f)); Lay(FootR, M(-20f, -24f));
                    struck = Pointing(Vector3.Slerp(new Vector3(-0.30f, 0.34f, 0.89f), new Vector3(0.52f, 0.34f, -0.78f), Mathf.Clamp01(on)).normalized);
                    second = Mathf.Lerp(0.36f, 0.14f, on);
                    return Part(0f, 0.14f) * (1f - Part(0.62f, 1f));
                }
                case Drill.Lob:
                {
                    // Overhand with the left, and the rifle stays in the other hand
                    float back = Part(0f, 0.26f), on = Part(0.27f, 0.46f), t = on;
                    float M(float a, float b) => Mathf.LerpUnclamped(a, b, t);
                    both = 0f;
                    Lay(Hips, M(-3f, 12f), M(-22f, 24f)); Lay(Chest, M(-14f, 22f), M(-34f, 32f)); Lay(Head_, M(4f, -14f), M(40f, -40f));
                    Lay(ArmL, M(-150f, -58f), 0f, M(-30f, 14f)); Lay(ForearmL, M(-84f, -8f));
                    Lay(ArmR, M(-6f, 16f), 0f, 20f); Lay(ForearmR, -64f, -20f);
                    Lay(ThighR, M(-10f, -34f)); Lay(ShinR, M(22f, 40f)); Lay(FootR, -4f);
                    Lay(ThighL, M(10f, 22f)); Lay(ShinL, M(30f, 16f)); Lay(FootL, M(-14f, -22f));
                    struck = Pointing(new Vector3(-0.50f, -0.30f, 0.81f).normalized);
                    return back * (1f - Part(0.62f, 1f));
                }
                case Drill.Leap:
                {
                    // Down, up with the knees drawn in, and down on one knee with a fist to the ground
                    float dips = Part(0f, 0.10f) * (1f - Part(0.12f, 0.20f)), up = Part(Off, 0.26f) * (1f - Part(0.48f, Down_)), lands = Part(0.50f, Down_);
                    float k = Mathf.Clamp01(Mathf.InverseLerp(Off, Down_, u)), high = Mathf.Clamp(headroom - 0.1f, 0.3f, 1.1f + 0.10f * leapFar);
                    lift += high * 4f * k * (1f - k);
                    float A(float ready, float air, float down) => ready * dips + air * up + down * lands;
                    Lay(Hips, A(20f, 8f, 24f)); Lay(Chest, A(24f, -6f, 32f)); Lay(Head_, A(-26f, 6f, -34f));
                    Lay(ThighL, A(-62f, -74f, -92f), 0f, -6f); Lay(ShinL, A(96f, 88f, 104f)); Lay(FootL, A(-32f, 16f, -12f));
                    Lay(ThighR, A(-58f, -30f, -14f), 0f, 6f); Lay(ShinR, A(94f, 82f, 98f)); Lay(FootR, A(-34f, 26f, 22f));
                    Lay(ArmR, A(-30f, -150f, -40f), 0f, A(14f, 12f, 30f)); Lay(ForearmR, A(-70f, -40f, -50f));
                    Lay(ArmL, A(-40f, -62f, -52f), 0f, A(0f, -44f, 6f)); Lay(ForearmL, A(-60f, -34f, -14f));
                    both = 0f;
                    struck = Pointing(Vector3.Slerp(new Vector3(-0.40f, 0.10f, 0.91f), new Vector3(0.62f, 0.20f, 0.76f), lands).normalized);
                    return Part(0f, 0.06f) * (1f - Part(0.74f, 1f));
                }
                case Drill.Hold:
                {
                    // Arms crossed, chin up, and as if there were all the time in the world
                    float hum = Mathf.Sin(Clock * 31f) * 0.8f * Part(0.10f, Shuts);
                    both = 0f;
                    Lay(Hips, -2f); Lay(Chest, -5f + hum); Lay(Head_, -7f);
                    Lay(ArmL, -36f, 16f, 0f); Lay(ForearmL, -80f, 30f, 0f);
                    Lay(ArmR, -32f, -16f, 0f); Lay(ForearmR, -84f, -30f, 0f);
                    Lay(ThighL, -4f, 0f, -7f); Lay(ShinL, 5f); Lay(FootL, 0f); Lay(ThighR, -2f, 0f, 7f); Lay(ShinR, 5f); Lay(FootR, 0f);
                    struck = Pointing(new Vector3(-0.50f, 0.60f, 0.62f).normalized);
                    return Part(0f, 0.09f);
                }
                default:
                {
                    // The left shoulder first, the rifle held against the chest, and everything behind it
                    float w = Part(0f, 0.12f) * (1f - Part(Stops_, 1f)), jolt = Mathf.Sin(u * 40f) * 2f;
                    Lay(Hips, 14f, 26f); Lay(Chest, 30f + jolt, 30f, 6f); Lay(Head_, -30f, -52f);
                    Lay(ArmL, -44f, 0f, 26f); Lay(ForearmL, -104f);
                    Lay(ArmR, -8f, 0f, 14f); Lay(ForearmR, -92f, -10f);
                    Lay(ThighL, -30f); Lay(ShinL, 38f); Lay(FootL, -6f); Lay(ThighR, 22f); Lay(ShinR, 26f); Lay(FootR, -22f);
                    struck = Pointing(new Vector3(-0.72f, 0.60f, 0.34f).normalized);
                    return w;
                }
            }
        }
    }
}
