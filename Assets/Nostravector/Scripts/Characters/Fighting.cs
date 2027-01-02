using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What a body can do besides walking and striking.</summary>
    public enum Stunt { None, Roll, Hop, Flinch, Reel, Thrown, Flip, Handstand, Spin }

    /// <summary>
    /// The quick part of a fight: rolling away, hopping back, guarding, holding a blow back for more weight, and what a blow does to
    /// whoever it hits. The numbers serve every species, as in Locomotion.cs. Who wins is decided in Bout.cs.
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
        /// <summary>Ready for a fight: knees bent, one side turned to the other one, and the weapon between them. For as long as it is set.</summary>
        [NonSerialized] public bool poised;
        /// <summary>Somebody else draws what their blade leaves in the air.</summary>
        [NonSerialized] public bool traceless;

        Stunt stunt;
        float stuntTime, stuntLength = 1f, guard, guarded, charge, delay, aside, cut;
        bool flash, chained;
        /// <summary>How far into the stance they are; how hard their guard was just hit; how much of their own blow was thrown back; and how a blow that got through pushed them.</summary>
        float poise, jar, bounce, pushed, shaken;
        float cutFor = 0.10f;
        Quaternion gone = Quaternion.identity;
        readonly Vector3[] shown = new Vector3[Count], kept = new Vector3[Count];

        // ------------------------------------------------------------ what they are up to

        public bool Dodging => stunt == Stunt.Roll || stunt == Stunt.Hop;
        public bool Rolling => stunt == Stunt.Roll;
        /// <summary>Hurt or off balance, and good for nothing until it is over.</summary>
        public bool Shaken => stunt == Stunt.Flinch || stunt == Stunt.Reel || stunt == Stunt.Thrown;
        public bool Reeling => stunt == Stunt.Reel;
        /// <summary>The part of a roll or a hop in which nothing touches them.</summary>
        public bool Untouchable => stunt == Stunt.Roll && stuntTime < 0.62f || stunt == Stunt.Hop && stuntTime < 0.60f || stunt == Stunt.Thrown || flash || Leaping;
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
            : (Hit - attackTime) * Length_ / haste + Mathf.Max(0f, delay);

        bool Recovered => stunt == Stunt.None || Dodging && stuntTime > 0.80f;
        /// <summary>Whether they could roll away this very moment: before a blow is on its way and after it has landed.</summary>
        public bool Nimble => Rigged && !airborne && !swimming && (attack < 0 || attackTime < Drawn || attackTime > 0.45f) && !flash
            && !Bound_ && (Recovered || stunt == Stunt.Flinch && stuntTime > 0.5f || stunt == Stunt.Thrown && stuntTime > 0.64f);

        /// <summary>Metres a second that the move itself carries them. Which way is up to whoever moves them.</summary>
        public float Rush => stunt switch
        {
            Stunt.Roll => 6.6f * (1.5f - stuntTime),
            Stunt.Hop => 5.4f * (1.6f - 1.2f * stuntTime),
            Stunt.Flinch => stuntTime < 0.5f ? 1.7f + 2.2f * shaken * (1f - 2f * stuntTime) : 0f,
            Stunt.Reel => stuntTime < 0.22f ? 1.8f : 0f,
            Stunt.Thrown => stuntTime < Lands_ ? over_ ? 2.2f : 1.5f : 0f,
            _ when attack >= 0 && Bare => Steps_,
            _ => attack >= 0 && drill is Drill.Leap or Drill.Charge ? Rushing : attack < 0 || attackTime < Drawn || attackTime > Hit || grip is Grip.Pick or Grip.Rifle ? 0f : 6f * (1f + 0.8f * Charged)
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
        /// <param name="side">Which way it pushed them: 1 to their right, -1 to their left, 0 straight down or back.</param>
        /// <param name="hard">0 for a plain one, 1 for the heaviest.</param>
        public void Flinch(float side = 0f, float hard = 0f)
        {
            // Whoever has their arms crossed is not to be moved, nor before the last round is gone
            if (Unmoved) { Jar(0.5f); return; }
            if (stunt == Stunt.Thrown) return;
            Begin(Stunt.Flinch, 0.36f + 0.14f * hard);
            pushed = side;
            shaken = hard;
        }

        /// <summary>Their guard held, and they feel it.</summary>
        public void Jar(float how) => jar = Mathf.Max(jar, how);
        /// <summary>Their blow hit something that did not give way.</summary>
        public void Bounce() => bounce = 1f;
        /// <summary>To which side the blow goes that they strike now, as whoever they face feels it: 1 to that one's right.</summary>
        public float Slant => Technique is Technique t ? t.slant : attack == 0 ? 1f : attack == 1 ? -1f : 0f;
        /// <summary>Their guard or their blow was knocked aside. They stand open for a while.</summary>
        public void Reel(float seconds) { if (stunt != Stunt.Thrown) Begin(Stunt.Reel, seconds); }

        /// <summary>The counter that goes through somebody in the moment they strike. It skips drawing back.</summary>
        public void Flash()
        {
            Cut();
            stunt = Stunt.None;
            attack = combo = 1;
            attackTime = Drawn;
            chained = false;
            bounce = 0f;
            charge = delay = 0f;
            drill = Drill.None; beat = 0;
            technique = style.flash; along_ = -1; heavy_ = false;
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
        public void Calm() { guarding = holding = poised = false; haste = 1f; stray = 0f; delay = 0f; }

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
        void Cut(float seconds = 0.10f)
        {
            Array.Copy(shown, kept, Count);
            cut = 1f;
            cutFor = seconds;
            carried = gone = held;
        }

        void Smooth(float dt)
        {
            if (cut > 0f)
            {
                cut = Mathf.MoveTowards(cut, 0f, dt / cutFor);
                float k = Mathf.SmoothStep(0f, 1f, cut);
                for (int i = 0; i < Count; i++) pose[i] = Vector3.Lerp(pose[i], kept[i], k);
            }
            Array.Copy(pose, shown, Count);
        }

        // ------------------------------------------------------------ ready

        /// <summary>
        /// How far a blow has come, for one part of the body. It creeps back a little further, whips through, goes on past where it was
        /// meant to stop and settles. The hips are ahead of the shoulders and the shoulders of the arm; that is all there is to weight.
        /// </summary>
        /// <param name="ahead">How much earlier than the arm.</param>
        float Whip(float ahead)
        {
            float u = attackTime + ahead;
            float back = -0.09f * Mathf.Sin(Mathf.InverseLerp(0.08f, 0.27f, u) * Mathf.PI) - 0.12f * Charged * (1f - Mathf.InverseLerp(Drawn, 0.30f, attackTime));
            if (Charging) back += 0.012f * Charged * Mathf.Sin(Clock * 47f);
            float through = Mathf.Pow(Mathf.InverseLerp(0.23f, Hit, u), 2.1f);
            float past = u > Hit ? 0.17f * Mathf.Sin(Mathf.InverseLerp(Hit, 0.70f, u) * Mathf.PI) : 0f;
            // Thrown back from a guard it does not get there.
            if (bounce > 0f && u > Hit) { past = 0f; through -= 0.62f * bounce * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Hit, 0.56f, u)); }
            return back + through + past;
        }

        /// <summary>Where a weapon points while they wait for their moment, and where the left hand has it then.</summary>
        Vector3 Aim => grip switch
        {
            Grip.Sword => new Vector3(-0.16f, 0.52f, 0.84f),
            Grip.Spear => new Vector3(-0.16f, 0.10f, 0.98f),
            Grip.Naginata => new Vector3(-0.24f, 0.30f, 0.92f),
            Grip.Rifle => new Vector3(-0.08f, 0.02f, 0.99f),
            Grip.Scythe => new Vector3(-0.62f, 0.62f, 0.48f),
            _ => new Vector3(-0.42f, 0.78f, 0.46f)
        };
        float Aiming => Arms.Long(grip) ? 0.42f : grip == Grip.Sword ? -0.11f : 0.24f;
        /// <summary>Swords are held in one hand while nothing happens; everything heavier in two.</summary>
        bool TwoHanded => arm != null && grip != Grip.Sword;

        /// <summary>The stance of somebody who expects a blow. It never stands quite still.</summary>
        void Ready(float dt, float onFoot)
        {
            poise = Mathf.MoveTowards(poise, poised && stunt != Stunt.Roll ? 1f : 0f, dt / (poised ? 0.22f : 0.35f));
            steady = 0f;
            if (poise <= 0f) return;
            float t = Clock * 3.3f + cycle, sink = Mathf.Sin(t), sway = Mathf.Sin(t * 0.5f), run = Mathf.InverseLerp(4.2f, 6.5f, pace);
            float w = Mathf.SmoothStep(0f, 1f, poise) * onFoot * (1f - Mathf.Clamp01(kneel * 2f)) * (1f - cheer) * (1f - Mathf.Clamp01(collapse * 3f));
            Clear();
            Lay(Hips, 7f, 22f + 2f * sway, 1.5f * sway); Lay(Chest, 11f + 1.6f * sink, -2f - 3f * sway); Lay(Head_, -10f - 1.2f * sink, -18f + sway);
            Lay(ThighL, -31f - 3f * sink, 0f, -5f); Lay(ShinL, 37f + 6f * sink); Lay(FootL, -6f - 3f * sink);
            Lay(ThighR, 9f - 3f * sink, 0f, 7f); Lay(ShinR, 33f + 6f * sink); Lay(FootR, -26f - 2f * sink);
            float lift = 2.2f * sink;
            if (arm == null && style == Style.Plain)
            {
                // Fists up, the left one ahead.
                Lay(ArmL, -58f - lift, 0f, 10f); Lay(ForearmL, -86f + 3f * sway);
                Lay(ArmR, -36f - lift, 0f, -12f); Lay(ForearmR, -118f + 3f * sway);
            }
            else if (arm == null)
            {
                // Everybody as they learned it, some with more spring in their knees than others
                float b = style.bounce;
                Array.Copy(style.stance, layer, Count);
                layer[Hips].y += 2f * sway; layer[Hips].z += 1.5f * sway; layer[Chest].x += 1.6f * sink; layer[Chest].y -= 3f * sway; layer[Head_].x -= 1.2f * sink;
                layer[ThighL].x -= 3f * sink * b; layer[ShinL].x += 6f * sink * b; layer[FootL].x -= 3f * sink * b;
                layer[ThighR].x -= 3f * sink * b; layer[ShinR].x += 6f * sink * b; layer[FootR].x -= 3f * sink * b;
                layer[ArmL].x -= lift; layer[ArmR].x -= lift; layer[ForearmL].x += 3f * sway; layer[ForearmR].x += 3f * sway;
            }
            else if (grip == Grip.Sword)
            {
                Lay(ArmR, -36f - lift, 0f, 6f); Lay(ForearmR, -58f + 2f * sway);
                Lay(ArmL, -8f - lift, 0f, -30f); Lay(ForearmL, -64f);
            }
            else if (Arms.Long(grip))
            {
                bool reaps = grip == Grip.Scythe;
                Lay(ArmR, (reaps ? -26f : -4f) - lift, 0f, 16f); Lay(ForearmR, (reaps ? -72f : -76f) + 2f * sway);
                Lay(ArmL, -54f - lift, 0f, 10f); Lay(ForearmL, -46f);
            }
            else
            {
                Lay(ArmR, -30f - lift, 0f, 6f); Lay(ForearmR, -78f + 2f * sway);
                Lay(ArmL, -44f - lift, 0f, 8f); Lay(ForearmL, -66f);
            }
            float still = 1f - going;
            // On the move the legs walk and only the trunk stays turned; at a run nothing of it is left but the arms.
            Blend(w * Mathf.Lerp(0.75f, 1f, still) * (1f - run), Hips, ThighL);
            Blend(w * still, ThighL, ArmL);
            Blend(w * (1f - 0.75f * run), ArmL, Count);
            steady = w * (1f - run);
        }
        /// <summary>How much of the stance is left in the arms, for the weapon in them.</summary>
        float steady;

        // ------------------------------------------------------------ guarding

        /// <summary>Which way the weapon points while it is held up against a blow: a blade upright, anything with a shaft across the body.</summary>
        Vector3 Ward => grip == Grip.Sword ? new Vector3(-0.50f, 0.80f, 0.34f) : grip == Grip.Axe || grip == Grip.Pick ? new Vector3(-0.72f, 0.62f, 0.30f) : new Vector3(-0.92f, 0.26f, 0.28f);
        /// <summary>Where the left hand has it then, along the shaft from the right one.</summary>
        float Warding => grip == Grip.Sword ? -0.10f : grip == Grip.Axe || grip == Grip.Pick ? 0.28f : 0.44f;

        void Shield(float dt, float onFoot)
        {
            jar = Mathf.MoveTowards(jar, 0f, dt / 0.26f);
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
            if (jar > 0f)
            {
                // The blow goes through the arms into the shoulders and the knees.
                float j = jar * jar;
                layer[Chest] += new Vector3(-17f, 7f, 0f) * j; layer[Hips] += new Vector3(-6f, 4f, 0f) * j; layer[Head_] += new Vector3(12f, 0f, 0f) * j;
                layer[ArmR] += new Vector3(20f, 0f, 6f) * j; layer[ArmL] += new Vector3(20f, 0f, -6f) * j;
                layer[ForearmR].x -= 22f * j; layer[ForearmL].x -= 22f * j;
                layer[ShinL].x += 14f * j; layer[ShinR].x += 16f * j; layer[ThighL].x -= 8f * j; layer[ThighR].x += 7f * j;
            }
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
            if (stunt == Stunt.Thrown) { Clear(); return Falls(stuntTime, stuntTime - dt / stuntLength); }
            if (Tricks) { Clear(); return Wild(stuntTime); }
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
                {
                    // Thrown the way the blow went. The head is flung round first and comes back late, and the arms are left behind.
                    w = Part(0f, 0.13f) * (1f - Part(0.45f, 1f));
                    float p = pushed, f = 1f + 0.45f * shaken, down = 1f - Mathf.Abs(p), fling = 1f - Part(0.10f, 0.55f), after = Part(0.05f, 0.40f);
                    Lay(Hips, Mathf.Lerp(-7f, 10f, down) * f, 16f * p * f, -5f * p); Lay(Chest, Mathf.Lerp(-17f, 24f, down) * f, 30f * p * f, -10f * p * f);
                    Lay(Head_, Mathf.Lerp(12f, 26f, down), Mathf.Lerp(-14f, 42f, fling) * p, Mathf.Lerp(-4f, -20f, fling) * p);
                    Lay(ThighL, -24f - 8f * shaken); Lay(ShinL, 32f + 16f * shaken); Lay(FootL, -4f);
                    Lay(ThighR, 15f + 6f * shaken); Lay(ShinR, 28f + 12f * shaken); Lay(FootR, -22f);
                    Lay(ArmL, Mathf.Lerp(-44f, -20f, after), 0f, (-34f + 16f * p) * f); Lay(ForearmL, -56f);
                    Lay(ArmR, Mathf.Lerp(-36f, -10f, after), 0f, (34f + 16f * p) * f); Lay(ForearmR, -44f);
                    Blend(w);
                    break;
                }
                default:
                    w = Part(0f, Mathf.Min(0.5f, 0.12f / stuntLength)) * (1f - Part(Mathf.Max(0.5f, 1f - 0.30f / stuntLength), 1f));
                    float away = 1f - Part(0f, 0.35f), rock = Mathf.Sin(Clock * 7f) * (1f - away);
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
