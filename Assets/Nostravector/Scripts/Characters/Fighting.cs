using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What a body can do besides walking and striking.</summary>
    public enum Stunt { None, Roll, Hop, Flinch, Reel }

    /// <summary>
    /// The quick part of a fight: rolling away, hopping back, guarding, holding a blow back for more weight, and what a blow does to
    /// whoever it hits. The numbers serve all six species, as in Locomotion.cs. Who wins is decided in Bout.cs.
    /// </summary>
    public partial class PrologueActor
    {
        /// <summary>Parts of a blow: the arm is drawn back, and it lands.</summary>
        const float Drawn = 0.23f, Hit = 0.40f;
        const float LongestCharge = 1.7f;

        /// <summary>Keeps up a guard for as long as it is set.</summary>
        public bool guarding;
        /// <summary>Holds the next blow back until it is let go. Pickaxes never wait.</summary>
        public bool holding;
        /// <summary>How fast they strike. 1 for the player.</summary>
        public float haste = 1f;
        /// <summary>Degrees between where they look and where they walk, for whoever circles somebody.</summary>
        public float stray;

        Stunt stunt;
        float stuntTime, stuntLength = 1f, guard, guarded, charge, delay, aside, cut;
        bool flash;
        readonly Vector3[] shown = new Vector3[Count], kept = new Vector3[Count];

        // ------------------------------------------------------------ what they are up to

        public bool Dodging => stunt == Stunt.Roll || stunt == Stunt.Hop;
        public bool Rolling => stunt == Stunt.Roll;
        /// <summary>Hurt or off balance, and good for nothing until it is over.</summary>
        public bool Shaken => stunt == Stunt.Flinch || stunt == Stunt.Reel;
        public bool Reeling => stunt == Stunt.Reel;
        /// <summary>The part of a roll or a hop in which nothing touches them.</summary>
        public bool Untouchable => stunt == Stunt.Roll && stuntTime < 0.62f || stunt == Stunt.Hop && stuntTime < 0.60f || flash;
        public bool Flashing => flash;
        /// <summary>The guard is up far enough to catch something.</summary>
        public bool Guarded => guarding && guard > 0.25f && stunt == Stunt.None;
        /// <summary>Seconds since the guard went up.</summary>
        public float GuardedFor => guarded;
        /// <summary>Counts every blow that was begun.</summary>
        public int Blows { get; private set; }
        /// <summary>Which blow of the combination it is, 0 to 2.</summary>
        public int Combo => Mathf.Max(attack, 0);
        /// <summary>How much weight was put behind this blow by holding it back, 0 to 1.</summary>
        public float Charged => Mathf.Clamp01((charge - 0.14f) / 0.75f);
        /// <summary>The arm is drawn back and waits.</summary>
        public bool Charging => attack >= 0 && attackTime < Drawn && charge > 0.10f;
        /// <summary>Seconds until the blow lands that is on its way. Endless for none, and for one that is held back.</summary>
        public float ToHit => attack < 0 || attackTime >= Hit || holding && charge > 0f ? float.PositiveInfinity
            : (Hit - attackTime) * Lasts(grip, attack) / haste + Mathf.Max(0f, delay);

        bool Recovered => stunt == Stunt.None || Dodging && stuntTime > 0.80f;
        /// <summary>Whether they could roll away this very moment: before a blow is on its way and after it has landed.</summary>
        public bool Nimble => Rigged && !airborne && !swimming && (attack < 0 || attackTime < Drawn || attackTime > 0.45f) && !flash
            && (Recovered || stunt == Stunt.Flinch && stuntTime > 0.5f);

        /// <summary>Metres a second that the move itself carries them. Which way is up to whoever moves them.</summary>
        public float Rush => stunt switch
        {
            Stunt.Roll => 6.6f * (1.5f - stuntTime),
            Stunt.Hop => 5.4f * (1.6f - 1.2f * stuntTime),
            Stunt.Flinch => stuntTime < 0.5f ? 1.7f : 0f,
            Stunt.Reel => stuntTime < 0.22f ? 1.8f : 0f,
            _ => attack < 0 || attackTime < Drawn || attackTime > Hit || grip == Grip.Pick ? 0f : 6f * (1f + 0.8f * Charged)
        };

        /// <summary>Seconds that the leap of a flash counter takes.</summary>
        public const float FlashLeap = (0.52f - Drawn) * 0.44f;

        // ------------------------------------------------------------ beginning something

        /// <param name="roll">A roll; otherwise a short hop, for backwards.</param>
        public bool Dodge(bool roll)
        {
            if (!Nimble) return false;
            Begin(roll ? Stunt.Roll : Stunt.Hop, roll ? 0.60f : 0.38f);
            return true;
        }

        /// <summary>A blow got through.</summary>
        public void Flinch() => Begin(Stunt.Flinch, 0.36f);
        /// <summary>Their guard or their blow was knocked aside. They stand open for a while.</summary>
        public void Reel(float seconds) => Begin(Stunt.Reel, seconds);

        /// <summary>The counter that goes through somebody in the moment they strike. It skips drawing back.</summary>
        public void Flash()
        {
            Cut();
            stunt = Stunt.None;
            attack = combo = 1;
            attackTime = Drawn;
            charge = delay = 0f;
            flash = true;
            Blows++;
        }

        /// <summary>For whoever is not played: draws back, and strikes after so many seconds.</summary>
        public bool Attack(float after)
        {
            if (!Attack()) return false;
            delay = after;
            return true;
        }

        /// <summary>Lets go of everything at once.</summary>
        public void Calm() { guarding = holding = false; haste = 1f; stray = 0f; delay = 0f; }

        void Begin(Stunt what, float seconds)
        {
            Cut();
            stunt = what;
            stuntTime = 0f;
            stuntLength = seconds;
            attack = -1;
            sinceAttack = 9f;
            flash = false;
            charge = delay = 0f;
        }

        /// <summary>The next pose takes over from this one within a few frames instead of at once.</summary>
        void Cut()
        {
            Array.Copy(shown, kept, Count);
            cut = 1f;
            carried = held;
        }

        void Smooth(float dt)
        {
            if (cut > 0f)
            {
                cut = Mathf.MoveTowards(cut, 0f, dt / 0.10f);
                float k = Mathf.SmoothStep(0f, 1f, cut);
                for (int i = 0; i < Count; i++) pose[i] = Vector3.Lerp(pose[i], kept[i], k);
            }
            Array.Copy(pose, shown, Count);
        }

        // ------------------------------------------------------------ guarding

        /// <summary>Which way the weapon points while it is held up against a blow: a blade upright, anything with a shaft across the body.</summary>
        Vector3 Ward => grip == Grip.Sword ? new Vector3(-0.50f, 0.80f, 0.34f) : grip == Grip.Axe || grip == Grip.Pick ? new Vector3(-0.72f, 0.62f, 0.30f) : new Vector3(-0.92f, 0.26f, 0.28f);
        /// <summary>Where the left hand has it then, along the shaft from the right one.</summary>
        float Warding => grip == Grip.Sword ? -0.10f : grip == Grip.Axe || grip == Grip.Pick ? 0.28f : 0.44f;

        void Shield(float dt, float onFoot)
        {
            bool up = guarding && attack < 0 && stunt == Stunt.None;
            guard = Mathf.MoveTowards(guard, up ? 1f : 0f, dt / (up ? 0.09f : 0.16f));
            guarded = up ? guarded + dt : 0f;
            if (guard <= 0f) return;
            Clear();
            Lay(Hips, 5f, 12f); Lay(Chest, 9f, -4f); Lay(Head_, -5f, -8f);
            if (arm != null)
            {
                bool long_ = Arms.Long(grip);
                Lay(ArmR, long_ ? -20f : -30f, 0f, long_ ? 10f : 2f); Lay(ForearmR, long_ ? -74f : -80f);
                Lay(ArmL, -48f, 0f, 4f); Lay(ForearmL, -70f);
            }
            else
            {
                Lay(ArmR, -42f, 0f, -24f); Lay(ForearmR, -112f);
                Lay(ArmL, -54f, 0f, 24f); Lay(ForearmL, -100f);
            }
            Lay(ThighL, -30f); Lay(ShinL, 34f); Lay(FootL, -4f);
            Lay(ThighR, 6f); Lay(ShinR, 28f); Lay(FootR, -20f);
            float w = Mathf.SmoothStep(0f, 1f, guard) * onFoot;
            Blend(w, Hips, ThighL);
            Blend(w * (1f - going), ThighL, ArmL);
            Blend(w, ArmL, Count);
        }

        // ------------------------------------------------------------ rolling, hopping, being hit

        /// <summary>Returns how far round a roll has gone, in degrees.</summary>
        float Perform(float dt, float onFoot, ref float lift)
        {
            if (stunt == Stunt.None) return 0f;
            stuntTime += dt / stuntLength;
            if (stuntTime >= 1f) { stunt = Stunt.None; return 0f; }
            float u = stuntTime, spin = 0f, w;
            float Part(float from, float to) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, u));
            Clear();
            switch (stunt)
            {
                case Stunt.Roll:
                    w = Part(0f, 0.20f) * (1f - Part(0.70f, 1f));
                    spin = 360f * Part(0.02f, 0.80f);
                    Lay(Hips, 14f); Lay(Chest, 50f); Lay(Head_, 34f);
                    Lay(ThighL, -108f); Lay(ShinL, 126f); Lay(FootL, 18f);
                    Lay(ThighR, -116f); Lay(ShinR, 122f); Lay(FootR, 14f);
                    Lay(ArmL, -58f, 0f, 6f); Lay(ForearmL, -84f);
                    Lay(ArmR, -50f, 0f, -4f); Lay(ForearmR, -88f);
                    Blend(w);
                    break;
                case Stunt.Hop:
                    w = Part(0f, 0.18f) * (1f - Part(0.62f, 1f));
                    lift += 0.17f * Mathf.Sin(Mathf.Clamp01(u / 0.78f) * Mathf.PI) * onFoot;
                    Lay(Hips, 8f, 8f); Lay(Chest, 16f, -6f); Lay(Head_, -14f);
                    Lay(ThighL, -52f); Lay(ShinL, 50f); Lay(FootL, 12f);
                    Lay(ThighR, -10f); Lay(ShinR, 46f); Lay(FootR, 26f);
                    Lay(ArmL, -30f, 0f, -34f); Lay(ForearmL, -52f);
                    Lay(ArmR, -22f, 0f, 26f); Lay(ForearmR, -46f);
                    Blend(w);
                    break;
                case Stunt.Flinch:
                    w = Part(0f, 0.16f) * (1f - Part(0.45f, 1f));
                    Lay(Hips, -6f, -8f); Lay(Chest, -20f, -18f); Lay(Head_, 18f, 12f);
                    Lay(ThighL, -20f); Lay(ShinL, 26f); Lay(FootL, 0f);
                    Lay(ThighR, 14f); Lay(ShinR, 24f); Lay(FootR, -20f);
                    Lay(ArmL, -26f, 0f, -36f); Lay(ForearmL, -58f);
                    Lay(ArmR, -12f, 0f, 38f); Lay(ForearmR, -44f);
                    Blend(w);
                    break;
                default:
                    w = Part(0f, Mathf.Min(0.5f, 0.12f / stuntLength)) * (1f - Part(Mathf.Max(0.5f, 1f - 0.30f / stuntLength), 1f));
                    float away = 1f - Part(0f, 0.35f), rock = Mathf.Sin(Time.time * 7f) * (1f - away);
                    // First thrown back, then bent over.
                    Lay(Hips, Mathf.Lerp(8f, -10f, away), 0f, rock * 3f); Lay(Chest, Mathf.Lerp(30f, -24f, away), 0f, rock * 5f); Lay(Head_, Mathf.Lerp(18f, 10f, away), rock * 8f);
                    Lay(ThighL, -32f); Lay(ShinL, 46f); Lay(FootL, -10f);
                    Lay(ThighR, 10f); Lay(ShinR, 38f); Lay(FootR, -26f);
                    Lay(ArmL, Mathf.Lerp(-22f, -64f, away), 0f, Mathf.Lerp(-10f, -62f, away)); Lay(ForearmL, -24f);
                    Lay(ArmR, Mathf.Lerp(-18f, -70f, away), 0f, Mathf.Lerp(12f, 66f, away)); Lay(ForearmR, -20f);
                    Blend(w);
                    break;
            }
            return spin;
        }

        /// <summary>Turns the body over about the hips.</summary>
        void Tumble(float spin)
        {
            var turn = transform.rotation;
            var over = turn * Quaternion.Euler(spin, 0f, 0f);
            var middle = new Vector3(0f, leg * 1.08f, 0.05f);
            transform.SetPositionAndRotation(transform.position + turn * middle - over * middle, over);
        }

        /// <summary>The lowest point of a body that lies any way up.</summary>
        float Lying()
        {
            float low = float.MaxValue;
            void Point(Vector3 p, float around) => low = Mathf.Min(low, p.y - around);
            for (int i = 0; i < 4; i++) Point(rig[FootL + i / 2].bone.TransformPoint(soles[i]), 0f);
            Vector3 head = rig[Head_].bone.position, chest = rig[Chest].bone.position;
            Point(head + (head - chest).normalized * 0.13f, 0.11f);
            Point(chest, 0.15f);
            Point(rig[Hips].bone.position, 0.14f);
            for (int i = 0; i < 2; i++)
            {
                Point(rig[ShinL + i].bone.position, 0.06f);
                Point(rig[ArmL + i].bone.position, 0.08f);
                Point(rig[ForearmL + i].bone.position, 0.05f);
                Point(rig[HandL + i].bone.position, 0.06f);
            }
            return low;
        }
    }
}
