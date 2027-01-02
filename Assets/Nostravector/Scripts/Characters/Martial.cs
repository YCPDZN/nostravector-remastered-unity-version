using System;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>The body at one moment of a move: where every limb points, as the one who makes it sees it. Right is x, up is y and ahead is z.</summary>
    public class Posture
    {
        const int Hips_ = 0, Chest_ = 1, Head_ = 2, ThighL = 3, ShinL = 5, FootL = 7, ArmL = 9, ForeL = 11, HandL = 13;
        public readonly Vector3[] turns = new Vector3[15];
        Quaternion hips = Quaternion.identity, trunk = Quaternion.identity;
        /// <summary>For each leg: how far the heel is lifted while it stands, and null for a leg in the air.</summary>
        readonly float?[] stands = new float?[2];

        static Quaternion Turned(Vector3 t) => Quaternion.AngleAxis(t.y, Vector3.up) * Quaternion.AngleAxis(t.x, Vector3.right) * Quaternion.AngleAxis(t.z, Vector3.forward);
        /// <summary>The trunk first: everything that hangs on it is turned back by as much, so that a fist goes where it is meant to and not where the shoulders face.</summary>
        public Posture(float hx, float hy, float hz, float cx, float cy, float cz = 0f)
        {
            turns[Hips_] = new Vector3(hx, hy, hz);
            turns[Chest_] = new Vector3(cx, cy, cz);
            hips = Turned(turns[Hips_]);
            trunk = hips * Turned(turns[Chest_]);
            // The eyes stay on the other one
            turns[Head_] = new Vector3(-0.75f * (hx + cx), Mathf.Clamp(-(hy + cy), -75f, 75f), -0.6f * (hz + cz));
            Arm(0, -0.10f, -0.72f, 0.62f, 104f);
            Arm(1, 0.06f, -0.86f, 0.48f, 126f);
            Leg(0, -0.14f, -0.86f, 0.50f, 42f, 0f);
            Leg(1, 0.16f, -0.96f, -0.14f, 34f, 14f);
        }

        /// <summary>How far to swing something that hangs straight down until it points there.</summary>
        static Vector3 Towards(Quaternion from, Vector3 way)
        {
            way = Quaternion.Inverse(from) * way.normalized;
            float flat = Mathf.Sqrt(way.x * way.x + way.z * way.z);
            // Behind the body a limb goes back, and not all the way round
            return way.z < -0.25f * flat ? new Vector3(Mathf.Atan2(flat, -way.y) * Mathf.Rad2Deg, Mathf.Atan2(-way.x, -way.z) * Mathf.Rad2Deg, 0f)
                : new Vector3(-Mathf.Atan2(flat, -way.y) * Mathf.Rad2Deg, flat > 0.05f ? Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg : 0f, 0f);
        }

        /// <param name="side">0 for the left one, 1 for the right one.</param>
        /// <param name="bend">Degrees in the elbow.</param>
        public Posture Arm(int side, float x, float y, float z, float bend) { turns[ArmL + side] = Towards(trunk, new Vector3(x, y, z)); turns[ForeL + side] = new Vector3(-bend, 0f, 0f); return this; }
        /// <summary>The elbow out to the side and the forearm level, for hooks and elbows.</summary>
        /// <param name="ahead">Degrees that the elbow is brought forward from the shoulder.</param>
        public Posture Wide(int side, float ahead, float out_, float bend, float dip = 0f) { float s = side == 0 ? -1f : 1f; turns[ArmL + side] = new Vector3(dip, -s * ahead, s * out_); turns[ForeL + side] = new Vector3(-bend, 0f, 0f); return this; }
        /// <param name="lift">Degrees that the heel is off the ground, or that the toes are stretched.</param>
        /// <param name="level">The foot stands on the ground, whatever the leg does.</param>
        public Posture Leg(int side, float x, float y, float z, float bend, float lift, bool level = true)
        {
            var t = turns[ThighL + side] = Towards(hips, new Vector3(x, y, z));
            turns[ShinL + side] = new Vector3(bend, 0f, 0f);
            stands[side] = level ? lift : (float?)null;
            turns[FootL + side] = new Vector3(level ? Level(side) : lift, 0f, 0f);
            return this;
        }
        float Level(int side) => Mathf.Clamp(stands[side].Value - (turns[Hips_].x + turns[ThighL + side].x + turns[ShinL + side].x), -48f, 48f);

        /// <summary>Metres from the hips down to the toes or the heel of a leg that stands, whichever is lower, for somebody of ordinary size.</summary>
        float Deep(int side)
        {
            var thigh = hips * Turned(turns[ThighL + side]);
            var shin = thigh * Turned(turns[ShinL + side]);
            var foot = shin * Turned(turns[FootL + side]);
            float ankle = (hips * new Vector3(side == 0 ? -0.1f : 0.1f, 0f, 0f)).y + (thigh * Vector3.down).y * 0.44f + (shin * Vector3.down).y * 0.42f;
            return -Mathf.Min(ankle + (foot * new Vector3(0f, -0.08f, -0.06f)).y, ankle + (foot * new Vector3(0f, -0.08f, 0.17f)).y);
        }

        /// <summary>Both feet on the ground, for whoever has both there: the leg that is too long for it bends until the other one reaches.</summary>
        public Posture Grounded()
        {
            if (stands[0] == null || stands[1] == null) return this;
            for (int i = 0; i < 60; i++)
            {
                float more = Deep(0) - Deep(1);
                if (Mathf.Abs(more) < 0.004f) break;
                int side = more > 0f ? 0 : 1, other = 1 - side;
                // First the short one stretches as far as it can
                if (turns[ShinL + other].x > 12f) { turns[ShinL + other].x -= 1.5f; turns[FootL + other].x = Level(other); }
                else { turns[ThighL + side].x -= 0.8f; turns[ShinL + side].x += 1.6f; turns[FootL + side].x = Level(side); }
            }
            return this;
        }
        /// <summary>A leg that comes round from the side: lifted out of the hip, with the knee turned in.</summary>
        public Posture Round(int side, float ahead, float out_, float bend, float stretch) { float s = side == 0 ? -1f : 1f; stands[side] = null; turns[ThighL + side] = new Vector3(-ahead, 0f, s * out_); turns[ShinL + side] = new Vector3(bend, 0f, 0f); turns[FootL + side] = new Vector3(stretch, 0f, 0f); return this; }
        public Posture Hand(int side, float x) { turns[HandL + side] = new Vector3(x, 0f, 0f); return this; }

        /// <summary>The same with left and right changed over.</summary>
        public static Vector3[] Mirrored(Vector3[] of)
        {
            var m = new Vector3[of.Length];
            for (int i = 0; i < m.Length; i++) { var t = of[i < 3 ? i : i % 2 == 1 ? i + 1 : i - 1]; m[i] = new Vector3(t.x, -t.y, -t.z); }
            return m;
        }
    }

    /// <summary>One thing that can be done to somebody without a weapon.</summary>
    public class Technique
    {
        public enum Part { HandL, HandR, FootL, FootR, KneeR, Both }

        public string name;
        /// <summary>Drawn back, landing, and what follows. The last is the first again unless it says otherwise.</summary>
        public Vector3[] wind, hit, after;
        public Part part;
        /// <summary>Seconds from beginning to end, what it is worth in plain blows, and how hard it looks, 0 to 1.</summary>
        public float length = 0.36f, force = 1f, hard;
        /// <summary>Metres it reaches past a fist, metres it carries them forward, and how high they jump.</summary>
        public float reach, step = 0.18f, jump;
        /// <summary>Which way it pushes whoever it hits: 1 to their right.</summary>
        public float slant;
        /// <summary>Turns about themselves: how far they have come when it lands, and in all.</summary>
        public float turned, turns;
        /// <summary>It takes their legs away. And it takes hold of them, which no guard keeps off.</summary>
        public bool fells, grabs;
        /// <summary>Thrown head over heels, and not only onto their back.</summary>
        public bool over;
        /// <summary>Breath.</summary>
        public float Cost => grabs ? 20f : 4f + 6f * force;
        public bool Kicks => part is Part.FootL or Part.FootR or Part.KneeR;

        Technique Flip(string name_)
        {
            var m = (Technique)MemberwiseClone();
            m.name = name_;
            m.wind = Posture.Mirrored(wind); m.hit = Posture.Mirrored(hit); m.after = Posture.Mirrored(after);
            m.part = part switch { Part.HandL => Part.HandR, Part.HandR => Part.HandL, Part.FootL => Part.FootR, Part.FootR => Part.FootL, _ => part };
            m.slant = -slant; m.turned = -turned; m.turns = -turns;
            return m;
        }
        /// <summary>With the hips and legs of another one, for hands that change while the feet stay.</summary>
        Technique Standing(Technique like)
        {
            foreach (var (mine, its) in new[] { (wind, like.wind), (hit, like.hit), (after, like.after) })
                for (int i = 0; i < 9; i++) if (i is 0 or > 2) mine[i] = its[i];
            return this;
        }
        static Technique One(string name, Part part, Posture wind, Posture hit, Posture after = null) =>
            new Technique { name = name, part = part, wind = wind.Grounded().turns, hit = hit.Grounded().turns, after = (after ?? (part >= Part.FootL && part != Part.Both ? wind : Stance)).Grounded().turns };
        Technique With(float length_, float force_, float hard_, float slant_ = 0f, float reach_ = 0f, float step_ = 0.18f) { length = length_; force = force_; hard = hard_; slant = slant_; reach = reach_; step = step_; return this; }

        static Posture Stance => new Posture(7f, 22f, 0f, 10f, 0f);

        // ------------------------------------------------------------ fists

        public static readonly Technique
            Jab = One("Jab", Part.HandL, new Posture(6f, 18f, 0f, 9f, 2f).Arm(0, -0.10f, -0.78f, 0.55f, 116f),
                new Posture(9f, 34f, 0f, 9f, 20f).Arm(0, 0.10f, 0.08f, 1f, 3f).Leg(0, -0.12f, -0.84f, 0.60f, 36f, 0f).Leg(1, 0.14f, -0.92f, -0.34f, 20f, 26f)).With(0.29f, 0.60f, 0f, -0.4f, 0.05f, 0.16f),
            Cross = One("Cross", Part.HandR, new Posture(5f, 32f, 0f, 7f, 14f).Arm(1, 0.16f, -0.84f, 0.30f, 130f),
                new Posture(10f, -26f, 0f, 13f, -32f).Arm(1, -0.10f, 0.07f, 1f, 3f).Arm(0, -0.04f, -0.80f, 0.60f, 124f).Leg(0, -0.12f, -0.84f, 0.58f, 42f, 0f).Leg(1, 0.08f, -0.90f, -0.42f, 22f, 36f)).With(0.33f, 0.90f, 0.12f, 0.6f, 0.05f, 0.20f),
            Hook = One("Hook", Part.HandL, new Posture(7f, -12f, 0f, 8f, -24f, 4f).Wide(0, -18f, 62f, 92f, -8f),
                new Posture(8f, 34f, 0f, 9f, 34f, -5f).Wide(0, 26f, 86f, 84f, -6f).Leg(0, -0.12f, -0.90f, 0.42f, 40f, 24f).Leg(1, 0.16f, -0.95f, -0.18f, 30f, 8f)).With(0.35f, 1.0f, 0.22f, -1f, 0f, 0.14f),
            Uppercut = One("Uppercut", Part.HandR, new Posture(18f, 26f, 0f, 14f, 18f, 7f).Arm(1, 0.14f, -1f, 0.10f, 86f).Leg(0, -0.14f, -0.72f, 0.68f, 72f, 0f).Leg(1, 0.16f, -0.86f, 0.10f, 74f, 20f),
                new Posture(-4f, -22f, 0f, -8f, -28f).Arm(1, -0.10f, -0.52f, 0.86f, 102f).Arm(0, -0.06f, -0.80f, 0.60f, 124f).Leg(0, -0.12f, -0.95f, 0.28f, 16f, 10f).Leg(1, 0.10f, -0.97f, -0.20f, 10f, 34f)).With(0.41f, 1.20f, 0.45f, 0.2f, 0f, 0.14f),
            Ribs = One("Body shot", Part.HandR, new Posture(16f, 26f, 0f, 14f, 14f, 8f).Arm(1, 0.20f, -0.95f, 0f, 104f).Leg(0, -0.14f, -0.72f, 0.66f, 66f, 0f).Leg(1, 0.18f, -0.90f, 0.04f, 62f, 18f),
                new Posture(20f, -26f, 0f, 20f, -26f, 6f).Arm(1, -0.10f, -0.30f, 1f, 24f).Leg(0, -0.14f, -0.70f, 0.70f, 70f, 0f).Leg(1, 0.14f, -0.92f, -0.28f, 46f, 34f)).With(0.37f, 1.0f, 0.2f, 0.4f, 0f, 0.20f),
            Overhand = One("Overhand", Part.HandR, new Posture(-2f, 36f, 0f, -4f, 28f, -8f).Arm(1, 0.55f, 0.50f, -0.55f, 74f).Arm(0, -0.05f, -0.30f, 1f, 50f),
                new Posture(18f, -30f, 0f, 26f, -36f, 10f).Arm(1, -0.08f, -0.08f, 1f, 10f).Arm(0, -0.20f, -0.95f, 0.20f, 110f).Leg(0, -0.12f, -0.74f, 0.72f, 56f, 0f).Leg(1, 0.10f, -0.84f, -0.54f, 20f, 40f), Stance).With(0.52f, 2.0f, 0.9f, 0.7f, 0.1f, 0.40f),
            Straight = One("Reverse punch", Part.HandR, new Posture(3f, 34f, 0f, 2f, 12f).Arm(1, 0.28f, -0.86f, -0.42f, 104f).Arm(0, 0f, -0.06f, 1f, 16f).Leg(0, -0.12f, -0.70f, 0.72f, 58f, 0f).Leg(1, 0.16f, -0.90f, -0.36f, 24f, 4f),
                new Posture(4f, -14f, 0f, 3f, -20f).Arm(1, 0f, 0f, 1f, 2f).Arm(0, -0.28f, -0.86f, -0.42f, 104f).Leg(0, -0.12f, -0.66f, 0.76f, 62f, 0f).Leg(1, 0.14f, -0.86f, -0.52f, 10f, 4f)).With(0.34f, 0.95f, 0.15f, 0.3f, 0.05f, 0.24f),
            Backfist = One("Backfist", Part.HandL, new Posture(4f, -6f, 0f, 5f, -18f).Arm(0, 0.62f, -0.12f, 0.50f, 112f),
                new Posture(4f, 34f, 0f, 3f, 30f).Arm(0, -0.04f, 0.14f, 1f, 14f).Arm(1, 0.28f, -0.88f, -0.34f, 104f)).With(0.31f, 0.65f, 0.05f, 1f, 0.05f, 0.18f),
            ChainL = One("Chain punch", Part.HandL, new Posture(0f, 2f, 0f, 2f, 0f).Arm(0, -0.04f, -0.78f, 0.50f, 112f).Arm(1, 0f, -0.14f, 1f, 24f),
                new Posture(1f, 6f, 0f, 2f, 6f).Arm(0, 0.10f, 0f, 1f, 6f).Arm(1, 0f, -0.70f, 0.60f, 104f)).With(0.20f, 0.42f, 0f, -0.2f, 0f, 0.10f),
            ChainR = ChainL.Flip("Chain punch").Standing(ChainL),
            Palms = One("Double palm", Part.Both, new Posture(8f, 10f, 0f, 4f, 6f).Arm(0, -0.24f, -0.94f, -0.24f, 106f).Arm(1, 0.24f, -0.94f, -0.24f, 106f).Hand(0, -50f).Hand(1, -50f).Leg(0, -0.12f, -0.74f, 0.66f, 64f, 0f).Leg(1, 0.16f, -0.90f, 0f, 56f, 6f),
                new Posture(12f, 0f, 0f, 9f, 0f).Arm(0, 0.02f, -0.02f, 1f, 8f).Arm(1, -0.02f, -0.02f, 1f, 8f).Hand(0, -74f).Hand(1, -74f).Leg(0, -0.12f, -0.68f, 0.74f, 58f, 0f).Leg(1, 0.14f, -0.84f, -0.54f, 10f, 18f)).With(0.40f, 1.25f, 0.45f, 0f, 0.05f, 0.34f),
            Elbow = One("Elbow", Part.HandR, new Posture(5f, 28f, 0f, 6f, 24f).Wide(1, -16f, 66f, 138f),
                new Posture(8f, -28f, 0f, 9f, -44f, -4f).Wide(1, 20f, 92f, 148f, -6f).Arm(0, -0.05f, -0.86f, 0.50f, 122f).Leg(1, 0.10f, -0.92f, -0.34f, 24f, 34f)).With(0.33f, 1.05f, 0.25f, 0.9f, -0.12f, 0.26f);

        // ------------------------------------------------------------ legs

        public static readonly Technique
            FrontKick = One("Front kick", Part.FootR, new Posture(0f, 4f, 0f, 10f, 4f).Leg(1, 0.05f, 0.14f, 1f, 122f, 20f, false).Leg(0, -0.06f, -0.99f, 0.10f, 22f, 4f),
                new Posture(-20f, -14f, 0f, 14f, 2f).Leg(1, 0f, 0.10f, 1f, 3f, -14f, false).Leg(0, -0.04f, -1f, 0.02f, 14f, 10f).Arm(1, 0.30f, -0.90f, 0f, 84f)).With(0.42f, 1.10f, 0.3f, 0f, 0.35f, 0.24f),
            LowKick = One("Low kick", Part.FootR, new Posture(4f, 14f, 0f, 8f, 10f).Leg(1, 0.34f, -0.86f, -0.34f, 78f, 30f, false),
                new Posture(0f, -66f, 14f, 8f, 20f, -4f).Round(1, 10f, 26f, 14f, 34f).Leg(0, -0.05f, -0.98f, 0.14f, 26f, 8f).Arm(1, 0.40f, -0.86f, -0.20f, 50f)).With(0.37f, 0.90f, 0.1f, 1f, 0.15f, 0.18f),
            Roundhouse = One("Roundhouse kick", Part.FootR, new Posture(0f, -34f, 20f, 4f, 10f).Round(1, 24f, 58f, 116f, 34f).Leg(0, -0.05f, -0.99f, 0.08f, 20f, 12f),
                new Posture(-4f, -88f, 30f, 0f, 24f, 10f).Round(1, 4f, 76f, 5f, 42f).Leg(0, 0f, -1f, 0f, 10f, 20f).Arm(1, 0.36f, -0.84f, -0.42f, 30f).Arm(0, -0.10f, -0.66f, 0.66f, 116f)).With(0.47f, 1.45f, 0.55f, 1f, 0.30f, 0.24f),
            Switch = Roundhouse.Flip("Switch kick"),
            SideKick = One("Side kick", Part.FootR, new Posture(0f, -70f, 14f, 2f, 20f).Leg(1, 0.10f, 0.05f, 1f, 128f, -8f, false).Leg(0, -0.04f, -0.99f, 0.05f, 24f, 4f),
                new Posture(0f, -96f, 44f, 0f, 18f, 8f).Round(1, 0f, 50f, 3f, -20f).Leg(0, 0f, -1f, -0.02f, 10f, 4f).Arm(1, 0.10f, -0.40f, 0.90f, 60f).Arm(0, -0.10f, -0.70f, 0.50f, 118f)).With(0.46f, 1.35f, 0.5f, 0f, 0.42f, 0.34f),
            Knee = One("Knee", Part.KneeR, new Posture(6f, 14f, 0f, 8f, 6f).Arm(0, -0.06f, 0.10f, 1f, 28f).Arm(1, 0.06f, 0.10f, 1f, 28f).Leg(1, 0.12f, -0.84f, -0.50f, 44f, 34f),
                new Posture(-14f, -16f, 0f, 24f, 2f).Arm(0, -0.14f, -0.64f, 0.76f, 72f).Arm(1, 0.14f, -0.64f, 0.76f, 72f).Leg(1, 0f, 0.26f, 1f, 128f, 34f, false).Leg(0, -0.02f, -1f, -0.06f, 6f, 28f)).With(0.38f, 1.20f, 0.4f, 0f, -0.10f, 0.28f);

        // ------------------------------------------------------------ with everything behind them

        static Technique Turning(Technique t, float turned, float turns, float jump = 0f, bool fells = true) { t.turned = turned; t.turns = turns; t.jump = jump; t.fells = fells; return t; }
        public static readonly Technique
            BackKick = Turning(One("Spinning back kick", Part.FootR, new Posture(10f, 30f, 0f, 12f, 20f).Leg(1, 0.06f, -0.20f, 0.96f, 118f, 0f, false).Leg(0, -0.05f, -0.98f, 0.12f, 30f, 12f),
                new Posture(52f, 0f, 0f, 6f, 26f).Leg(1, 0f, 0.06f, -1f, 3f, -24f, false).Leg(0, 0f, -1f, 0.04f, 14f, 6f).Arm(0, -0.30f, -0.90f, 0.30f, 90f).Arm(1, 0.20f, -0.90f, 0.20f, 90f), Stance)
                .With(0.64f, 2.1f, 1f, 0f, 0.42f, 0.35f), 180f, 360f),
            AxeKick = Turning(One("Axe kick", Part.FootR, new Posture(-16f, -6f, 0f, 14f, 2f).Leg(1, 0.14f, 0.92f, 0.46f, 6f, -6f, false).Leg(0, -0.04f, -1f, 0.02f, 8f, 26f).Arm(1, 0.44f, -0.88f, -0.10f, 50f).Arm(0, -0.44f, -0.80f, 0.20f, 60f),
                new Posture(12f, -18f, 0f, 18f, 4f).Leg(1, 0f, -0.06f, 1f, 3f, 24f, false).Leg(0, -0.04f, -0.99f, 0.12f, 22f, 4f).Arm(1, 0.50f, -0.70f, -0.40f, 40f), Stance)
                .With(0.58f, 2.0f, 1f, 0f, 0.34f, 0.30f), 0f, 0f),
            FlyingKnee = Turning(One("Flying knee", Part.KneeR, new Posture(16f, 14f, 0f, 18f, 4f).Leg(0, -0.12f, -0.70f, 0.64f, 84f, 10f).Leg(1, 0.14f, -0.86f, -0.10f, 88f, 20f).Arm(0, -0.10f, -0.4f, 0.9f, 60f).Arm(1, 0.10f, -0.4f, 0.9f, 60f),
                new Posture(-16f, -18f, 0f, 20f, 4f).Leg(1, 0f, 0.34f, 1f, 130f, 36f, false).Leg(0, -0.06f, -0.90f, -0.44f, 64f, 40f, false).Arm(0, -0.16f, -0.70f, 0.70f, 70f).Arm(1, 0.20f, -0.90f, -0.20f, 70f), Stance)
                .With(0.60f, 2.0f, 1f, 0f, 0.05f, 1.15f), 0f, 0f, 0.46f),
            Tornado = Turning(One("Tornado kick", Part.FootR, new Posture(4f, -10f, 6f, 8f, 20f).Leg(0, -0.10f, -0.50f, 0.86f, 96f, 20f, false).Leg(1, 0.20f, -0.90f, -0.20f, 70f, 30f, false).Arm(0, -0.80f, -0.40f, 0.40f, 40f).Arm(1, 0.80f, -0.40f, 0.20f, 40f),
                new Posture(-4f, -84f, 32f, 0f, 24f, 8f).Round(1, 4f, 72f, 4f, 42f).Leg(0, 0.05f, -0.90f, 0.20f, 74f, 30f, false).Arm(1, 0.40f, -0.70f, -0.55f, 26f).Arm(0, -0.50f, -0.50f, 0.60f, 60f), Stance)
                .With(0.68f, 2.1f, 1f, 1f, 0.34f, 0.55f), -360f, -360f, 0.42f),
            Sweep = Turning(One("Leg sweep", Part.FootR, new Posture(20f, 30f, 0f, 24f, 20f).Leg(0, -0.16f, -0.30f, 0.92f, 128f, 12f).Leg(1, 0.40f, -0.72f, 0.10f, 88f, 20f).Arm(0, -0.40f, -0.90f, 0.20f, 20f).Arm(1, 0.30f, -0.90f, 0.30f, 30f),
                new Posture(16f, 4f, -4f, 26f, 10f).Leg(0, -0.20f, -0.20f, 0.96f, 138f, 20f).Leg(1, 1f, -0.34f, 0.06f, 4f, 0f, false).Arm(0, -0.30f, -0.94f, 0.20f, 10f).Arm(1, 0.50f, -0.80f, -0.20f, 30f))
                .With(0.60f, 1.3f, 0.6f, 1f, 0.28f, 0.24f), -96f, -360f);

        // ------------------------------------------------------------ taking hold

        static Posture Seize => new Posture(10f, 12f, 0f, 14f, 0f).Arm(0, -0.16f, -0.10f, 1f, 46f).Arm(1, 0.16f, -0.10f, 1f, 46f).Leg(0, -0.12f, -0.80f, 0.60f, 52f, 0f);
        static Posture Holds => new Posture(16f, -4f, 0f, 16f, -6f).Arm(0, -0.05f, 0f, 1f, 22f).Arm(1, 0.05f, 0f, 1f, 22f).Leg(0, -0.12f, -0.72f, 0.70f, 60f, 0f).Leg(1, 0.14f, -0.90f, -0.36f, 30f, 26f);
        static Technique Throwing(string name, Posture after, float turns, bool over) =>
            Turning(One(name, Part.Both, Seize, Holds, after).With(0.92f, 3.0f, 1f, 0f, 0.05f, 0.70f), 0f, turns, 0f).Holding(over);
        Technique Holding(bool over_) { grabs = true; over = over_; return this; }
        public static readonly Technique
            HipThrow = Throwing("Hip throw", new Posture(42f, -20f, 0f, 30f, -30f, 10f).Arm(0, -0.30f, -0.90f, 0.20f, 40f).Arm(1, -0.20f, -0.86f, 0.50f, 30f).Leg(0, -0.20f, -0.84f, 0.50f, 52f, 0f).Leg(1, 0.24f, -0.94f, 0.10f, 40f, 0f), -360f, true),
            Dump = Throwing("Clinch throw", new Posture(20f, 44f, 0f, 16f, 44f, -8f).Arm(0, 0.66f, -0.62f, 0.34f, 30f).Arm(1, 0.84f, -0.40f, 0.20f, 50f).Leg(0, -0.16f, -0.86f, 0.46f, 50f, 0f).Leg(1, 0.20f, -0.94f, -0.06f, 40f, 6f), 0f, true),
            Shove = Throwing("Clinch and shove", new Posture(16f, 0f, 0f, 14f, 0f).Arm(0, -0.06f, 0.06f, 1f, 2f).Arm(1, 0.06f, 0.06f, 1f, 2f).Hand(0, -70f).Hand(1, -70f).Leg(0, -0.12f, -0.66f, 0.76f, 54f, 0f).Leg(1, 0.14f, -0.80f, -0.60f, 6f, 30f), 0f, false),
            Reap = Throwing("Reaping throw", new Posture(34f, 18f, 0f, 20f, 20f).Arm(0, -0.10f, -0.74f, 0.70f, 20f).Arm(1, 0.20f, -0.50f, 0.90f, 20f).Leg(1, 0.05f, -0.50f, -0.90f, 20f, 30f, false).Leg(0, -0.04f, -0.97f, 0.22f, 34f, 0f), 0f, false);
    }

    /// <summary>A way of fighting with nothing in the hands: how they stand, what follows what, and what they do with everything behind it.</summary>
    public class Style
    {
        public string id, name, about;
        /// <summary>One after the other, for as long as the blows follow each other.</summary>
        public Technique[] combination;
        public Technique[] kicks;
        /// <summary>Held back first; with a hand on somebody; and through somebody who is about to strike.</summary>
        public Technique heavy, takes, flash;
        public Vector3[] stance;
        /// <summary>How much they bounce.</summary>
        public float bounce = 1f;

        /// <summary>For those who never learned any: the three blows that everybody knows, and no others. Locomotion.cs has them.</summary>
        public static readonly Style Plain = new Style { id = "", name = "Bare hands", about = "What everybody can do: a right, a left, and both fists from above." };
        /// <summary>Lessons it takes to know one. Beating somebody with it is worth all of them, and losing to them one.</summary>
        public const int Lessons = 3;
        public static readonly Style[] All =
        {
            new Style
            {
                id = "mixed", name = "Mixed martial arts", about = "A bit of everything: fists to get close, shins when they look up, and a spinning back kick for whoever waits too long.",
                combination = new[] { Technique.Jab, Technique.Cross, Technique.LowKick, Technique.Hook, Technique.Roundhouse }, kicks = new[] { Technique.FrontKick, Technique.LowKick, Technique.Roundhouse }, heavy = Technique.BackKick, takes = Technique.HipThrow, flash = Technique.SideKick,
                stance = new Posture(8f, 22f, 0f, 12f, 0f).Grounded().turns
            },
            new Style
            {
                id = "boxing", name = "Boxing", about = "Hands only, and a lot of them. The quickest way through somebody\u2019s guard is to hit it six times.",
                combination = new[] { Technique.Jab, Technique.Jab, Technique.Cross, Technique.Ribs, Technique.Hook, Technique.Uppercut }, kicks = new[] { Technique.Ribs, Technique.Uppercut }, heavy = Technique.Overhand, takes = Technique.Shove, flash = Technique.Cross,
                stance = new Posture(8f, 26f, 0f, 16f, 2f).Arm(0, -0.06f, -0.74f, 0.66f, 122f).Arm(1, 0.02f, -0.82f, 0.54f, 134f).Grounded().turns, bounce = 1.7f
            },
            new Style
            {
                id = "karate", name = "Karate", about = "One clean blow at a time, from low down and a long way off. The heel comes from above.",
                combination = new[] { Technique.Backfist, Technique.Straight, Technique.FrontKick, Technique.Straight, Technique.SideKick }, kicks = new[] { Technique.SideKick, Technique.FrontKick, Technique.Switch }, heavy = Technique.AxeKick, takes = Technique.Reap, flash = Technique.Straight,
                stance = new Posture(2f, 40f, 0f, 2f, 10f).Arm(0, -0.04f, -0.44f, 0.90f, 52f).Arm(1, 0.24f, -0.88f, -0.10f, 96f).Leg(0, -0.12f, -0.72f, 0.70f, 52f, 0f).Leg(1, 0.20f, -0.88f, -0.34f, 42f, 4f).Grounded().turns, bounce = 0.5f
            },
            new Style
            {
                id = "muaythai", name = "Muay Thai", about = "Elbows, knees and shins. It is worst for whoever thinks that close is safe.",
                combination = new[] { Technique.Jab, Technique.Elbow, Technique.LowKick, Technique.Cross, Technique.Knee, Technique.Switch }, kicks = new[] { Technique.Roundhouse, Technique.FrontKick, Technique.Knee }, heavy = Technique.FlyingKnee, takes = Technique.Dump, flash = Technique.Elbow,
                stance = new Posture(2f, 14f, 0f, 8f, 2f).Arm(0, -0.16f, -0.52f, 0.82f, 118f).Arm(1, 0.14f, -0.60f, 0.76f, 124f).Leg(0, -0.12f, -0.94f, 0.30f, 26f, 16f).Leg(1, 0.14f, -0.98f, -0.10f, 22f, 8f).Grounded().turns, bounce = 1.3f
            },
            new Style
            {
                id = "kungfu", name = "Kung fu", about = "Three punches in the time of one, then the whole body round. Nobody sees the leg that takes theirs away.",
                combination = new[] { Technique.ChainL, Technique.ChainR, Technique.ChainL, Technique.Palms, Technique.Roundhouse, Technique.Sweep }, kicks = new[] { Technique.Sweep, Technique.SideKick, Technique.Roundhouse }, heavy = Technique.Tornado, takes = Technique.Reap, flash = Technique.Palms,
                stance = new Posture(4f, 30f, 0f, 0f, 8f).Arm(0, -0.02f, -0.24f, 0.97f, 34f).Hand(0, -58f).Arm(1, 0f, -0.78f, 0.54f, 98f).Hand(1, -50f).Leg(0, -0.08f, -0.74f, 0.66f, 50f, 20f).Leg(1, 0.18f, -0.84f, 0.12f, 64f, 0f).Grounded().turns, bounce = 0.4f
            },
            new Style
            {
                id = "judo", name = "Judo", about = "Two quick hands to be allowed near, and then the ground does the rest.",
                combination = new[] { Technique.Palms, Technique.LowKick, Technique.Elbow, Technique.Knee }, kicks = new[] { Technique.LowKick, Technique.Sweep }, heavy = Technique.Overhand, takes = Technique.HipThrow, flash = Technique.Palms,
                stance = new Posture(12f, 8f, 0f, 14f, 0f).Arm(0, -0.22f, -0.52f, 0.82f, 56f).Hand(0, -20f).Arm(1, 0.22f, -0.58f, 0.78f, 62f).Hand(1, -20f).Leg(0, -0.26f, -0.84f, 0.44f, 48f, 0f).Leg(1, 0.26f, -0.92f, -0.04f, 46f, 4f).Grounded().turns, bounce = 0.7f
            }
        };

        /// <summary>The one of that name, or none at all.</summary>
        public static Style Get(string id)
        {
            foreach (var s in All) if (s.id == id) return s;
            return Plain;
        }

        static readonly (string who, string style)[] Known = { ("orion", "boxing"), ("james", "boxing"), ("nico", "muaythai"), ("malia", "karate"), ("javek", "kungfu"), ("sevirrus", "mixed"), ("thomas", "judo"), ("khazglar", "judo"), ("nyrexia", "kungfu"), ("charon", "judo"), ("spawn", "") };
        /// <summary>The same for somebody who lives there. What hatched in the dark has claws, and no manners.</summary>
        public static Style Of(Resident who, Personality mind) => Reborn.Of(who.look) == Hatchery.Id ? Plain : Of(who.id, mind);
        /// <summary>How the player asks for a bout: with empty hands they see what there is to learn from it.</summary>
        public static string Ask(Belongings bag, Style theirs)
        {
            if (bag.InHand != null || theirs == Plain) return "Care to spar?";
            return bag.Knows(theirs.id) ? $"Care to spar? ({theirs.name})" : $"Care to spar? (learn {theirs.name})";
        }

        /// <summary>How somebody fights. What they are has a say in it, and otherwise it is theirs from birth.</summary>
        public static Style Of(string id, Personality mind = null)
        {
            id ??= "";
            foreach (var (who, style) in Known) if (id == who) return Get(style);
            if (mind != null)
            {
                if (mind.Is("hood") || mind.Is("roadman")) return Get(Residents.Hash(id + "|style") < 0.7f ? "boxing" : "mixed");
                if (mind.Is("police")) return Get("judo");
                if (mind.Is("religious") || mind.Is("laidback")) return Get("kungfu");
            }
            return All[Mathf.Min((int)(Residents.Hash(id + "|style") * All.Length), All.Length - 1)];
        }
    }

    /// <summary>What a body does with them. Locomotion.cs asks for it while nothing is held, and Fighting.cs has the clock that it shares with every other blow.</summary>
    public partial class PrologueActor
    {
        /// <summary>How they fight with empty hands.</summary>
        [NonSerialized] public Style style = Style.Plain;

        Technique technique;
        /// <summary>How far along their combination they are, and which kick is next.</summary>
        int along_ = -1, kick_;
        bool heavy_;

        /// <summary>What their bare hands or feet are doing just now. Null for nothing, and for anything done with a weapon.</summary>
        public Technique Technique => attack >= 0 && grip == Grip.None && drill == Drill.None ? technique : null;
        bool Bare => grip == Grip.None && technique != null;
        /// <summary>What they just did, for whoever wants to say so.</summary>
        public string Did => Technique?.name;

        /// <summary>The next one of the combination.</summary>
        void Follow(bool on)
        {
            if (style == Style.Plain) { technique = null; return; }
            along_ = on ? (along_ + 1) % style.combination.Length : 0;
            Does(style.combination[along_], along_ == style.combination.Length - 1);
        }
        void Does(Technique what, bool last)
        {
            technique = what;
            heavy_ = false;
            // For whoever only counts to three: the last one is the hard one
            attack = last ? 2 : Mathf.Max(along_, 0) % 2;
        }

        bool Instead(Technique what, bool last)
        {
            if (what == null || grip != Grip.None || !Rigged || !Attack()) return false;
            along_ = -1;
            Does(what, last);
            return true;
        }
        /// <summary>A kick by itself. They take turns.</summary>
        public bool Kick() => style.kicks != null && Instead(style.kicks[kick_ % style.kicks.Length], false) && ++kick_ > 0;
        /// <summary>Takes hold of whoever stands right there.</summary>
        public bool Seizes(float after = 0f)
        {
            if (!Instead(style.takes, true)) return false;
            delay = after;
            return true;
        }
        /// <summary>What one blow is worth against a plain one, for everything that is not a bout.</summary>
        public float Weight => Technique != null ? Force : (1f + 1.15f * Charged) * (Combo == 2 ? 1.35f : 1f);
        /// <summary>The one with everything behind it, for whoever is not played. They draw back for so many seconds.</summary>
        public bool Swings(float after)
        {
            if (!Instead(style.heavy, true)) return false;
            heavy_ = true;
            delay = after;
            return true;
        }

        /// <summary>The button is held down, and a plain blow becomes the heavy one.</summary>
        void Gathers()
        {
            if (!Bare || heavy_ || technique.grabs || delay > 0f || charge < 0.18f) return;
            Cut(0.14f);
            // Back a little, or nobody would see them gather for it
            attackTime = 0.10f;
            along_ = -1;
            technique = style.heavy;
            attack = 2;
            heavy_ = true;
        }

        /// <summary>A hand or a foot, whatever does the work.</summary>
        Vector3 Limb => technique.part switch
        {
            Technique.Part.HandL => HandAt("Hand_L"), Technique.Part.FootL => HandAt("Foot_L"), Technique.Part.FootR => HandAt("Foot_R"), Technique.Part.KneeR => rig[ShinR].bone.position,
            Technique.Part.Both => (HandAt("Hand_L") + HandAt("Hand_R")) * 0.5f, _ => HandAt("Hand_R")
        };

        /// <summary>Metres a second that a technique carries them.</summary>
        float Steps_ => attackTime < (technique.jump > 0f ? 0.16f : Drawn) || attackTime > Hit ? 0f : technique.step * (1f + 0.5f * Charged) / ((Hit - (technique.jump > 0f ? 0.16f : Drawn)) * Length_) * haste;

        /// <summary>Degrees that the whole body has turned.</summary>
        float whirl;

        /// <summary>Lays a technique over the pose.</summary>
        /// <returns>How much of it there is.</returns>
        float Fights(float u, ref float lift)
        {
            var t = technique;
            float Part(float from, float to) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, u));
            bool turns = t.turns != 0f || t.grabs;
            for (int i = 0; i < Count; i++)
            {
                // The hips are ahead of the shoulders and those of the hand; a shin is behind its knee, and that is what makes it a whip
                float ahead = i == Hips ? 0.045f : i == Chest || i == ThighL || i == ThighR ? 0.022f : i is ShinL or ShinR ? -0.012f : 0f, v = u + ahead;
                float on = Mathf.Pow(Mathf.InverseLerp(0.24f, Hit, v), 1.7f), past = 0.05f * Mathf.Sin(Mathf.InverseLerp(Hit, 0.54f, v) * Mathf.PI);
                float back = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.46f, t.grabs ? 0.62f : turns ? 0.70f : 0.66f, v));
                if (bounce > 0f && u > Hit) back = Mathf.Max(back, bounce * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Hit, 0.54f, u)));
                layer[i] = Vector3.LerpUnclamped(Vector3.LerpUnclamped(t.wind[i], t.hit[i], on + past), t.after[i], back);
            }
            if (Charging) { layer[Chest].x += 0.9f * Charged * Mathf.Sin(Clock * 47f); layer[Hips].y += 0.6f * Charged * Mathf.Sin(Clock * 39f); }
            if (t.jump > 0f) lift += t.jump * (1f + 0.3f * Charged) * Mathf.Sin(Mathf.InverseLerp(0.20f, 0.62f, u) * Mathf.PI);
            whirl = t.grabs ? t.turns * Part(0.44f, 0.84f) : t.turned * Mathf.Pow(Mathf.InverseLerp(0.11f, Hit - 0.01f, u), 1.35f) + (t.turns - t.turned) * Part(0.45f, 0.72f);
            return (chained ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.Min(u / 0.16f, 1f))) * (1f - Part(turns ? 0.74f : 0.60f, 1f));
        }

        // ------------------------------------------------------------ on the ground

        /// <summary>The part of a fall at which they hit the ground.</summary>
        const float Lands_ = 0.27f;
        bool over_;
        /// <summary>Metres between them and the ground on the way down.</summary>
        float high_;
        public bool Felled => stunt == Stunt.Thrown;
        /// <summary>True for the frame in which their back hits the ground.</summary>
        public bool Slammed { get; private set; }

        /// <summary>Thrown, or their legs taken away: through the air, onto their back, and up again after a moment.</summary>
        public void Toss(bool over)
        {
            if (Unmoved || stunt == Stunt.Thrown) return;
            Begin(Stunt.Thrown, over ? 1.75f : 1.55f);
            over_ = over;
        }

        float Falls(float u, float before)
        {
            float Part(float from, float to) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, u));
            Slammed = before < Lands_ && u >= Lands_;
            float flies = Mathf.Clamp01(u / Lands_), down = Part(Lands_ - 0.06f, Lands_ + 0.02f), up = Part(0.60f, 0.78f), stands = Part(0.78f, 1f);
            high_ = (over_ ? 0.62f : 0.20f) * Mathf.Sin(flies * Mathf.PI) + 0.05f * Mathf.Sin(Mathf.InverseLerp(Lands_, Lands_ + 0.10f, u) * Mathf.PI);
            float slap = 1f - Part(Lands_, Lands_ + 0.16f), kick = Mathf.Sin(u * 38f);
            // In the air, flat on the back, and a crouch on the way up
            float M(float air, float flat, float crouch) => Mathf.Lerp(Mathf.Lerp(air, flat, down), crouch, up);
            Lay(Hips, M(over_ ? 10f : -8f, 0f, 16f)); Lay(Chest, M(over_ ? 26f : -12f, -4f - 10f * slap, 42f)); Lay(Head_, M(over_ ? 20f : 22f, 14f - 24f * slap, -22f));
            Lay(ThighL, M(over_ ? -46f + 10f * kick : -66f, -24f - 30f * slap, -106f), 0f, -8f); Lay(ShinL, M(52f, 44f, 124f)); Lay(FootL, M(18f, 10f, -22f));
            Lay(ThighR, M(over_ ? -16f - 10f * kick : -48f, -6f - 26f * slap, -88f), 0f, 8f); Lay(ShinR, M(34f, 14f, 122f)); Lay(FootR, M(22f, 16f, -24f));
            Lay(ArmL, M(-44f, -8f, -46f), 0f, M(-62f, -58f, -12f)); Lay(ForearmL, M(-36f, -16f, -40f));
            Lay(ArmR, M(-30f, 4f, -38f), 0f, M(66f, 64f, 16f)); Lay(ForearmR, M(-30f, -24f, -46f));
            Blend(Part(0f, 0.07f) * (1f - stands));
            // Head over heels they come down on their back as well: three quarters of the way round, and the rest is getting up
            return over_ ? 270f * Mathf.Pow(Mathf.InverseLerp(0.01f, Lands_, u), 0.85f) + 90f * Part(0.60f, 0.84f) : -90f * Mathf.Pow(Mathf.InverseLerp(0.02f, Lands_, u), 1.2f) + 90f * Part(0.60f, 0.84f);
        }
    }
}
