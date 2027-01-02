using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What people do who are turnt up (ResidentCrowd.cs): a dance low in the knees, and the tricks nobody asked for, which are a flip
    /// backwards, a handstand that ends in a roll, and a spin on the back. They play like the falls of Martial.cs, on any ground.
    /// </summary>
    public partial class PrologueActor
    {
        /// <summary>Hands on the knees and everything behind them going up and down, 0 to 1.</summary>
        [NonSerialized] public float twerk;

        /// <summary>A flip, a handstand or a spin, by number. False while they are busy, or for a body without the joints for it.</summary>
        public bool Trick(int which)
        {
            if (!Rigged || stunt != Stunt.None || Attacking || guarding || airborne || swimming) return false;
            var what = (Stunt)((int)Stunt.Flip + (which % 3 + 3) % 3);
            Begin(what, what == Stunt.Flip ? 1.05f : what == Stunt.Handstand ? 3.4f : 2.8f);
            return true;
        }
        public bool Tricks => stunt >= Stunt.Flip;

        /// <summary>At the pace of Sounds.Club: 124 beats a minute, and two bounces to each of them.</summary>
        void Twerks()
        {
            if (twerk <= 0f) return;
            float t = Clock, bounce = Mathf.Sin(t * Mathf.PI * 2f * (248f / 60f)), low = 0.5f + 0.5f * Mathf.Sin(t * 1.35f), look = Mathf.Sin(t * 0.8f);
            // For a few bars one arm goes up, and then it is back on the knee
            float up = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.5f, Mathf.Sin(t * 0.9f + 1f))), wave = Mathf.Sin(t * Mathf.PI * 2f * (62f / 60f)) * 14f;
            float hips = 24f + 13f * bounce, chest = 14f - 9f * bounce, thigh = -56f - 16f * low - 5f * bounce, shin = 32f + 8f * low + 4f * bounce;
            Clear();
            Lay(Hips, hips, 7f * look, 3f * look); Lay(Chest, chest, -10f * look); Lay(Head_, -34f + 5f * bounce, 26f * look);
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                Lay(ThighL + side, thigh - hips, 0f, s * 14f); Lay(ShinL + side, shin - thigh); Lay(FootL + side, -shin, 0f, -s * 10f);
            }
            Lay(ArmL, -52f - chest * 0.6f, 0f, -12f); Lay(ForearmL, -6f);
            layer[ArmR] = Vector3.Lerp(new Vector3(-52f - chest * 0.6f, 0f, 12f), new Vector3(-176f, 0f, 20f + wave), up);
            layer[ForearmR] = Vector3.Lerp(new Vector3(-6f, 0f, 0f), new Vector3(-30f, 0f, wave), up);
            Blend(Mathf.SmoothStep(0f, 1f, twerk));
        }

        /// <summary>How far round the body has gone in a trick, in degrees. Backwards is less than nothing.</summary>
        float Wild(float u)
        {
            float Part(float from, float to) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, u));
            void Legs(float thigh, float shin, float foot, float apart = 6f)
            {
                Lay(ThighL, thigh, 0f, -apart); Lay(ThighR, thigh, 0f, apart); Lay(ShinL, shin); Lay(ShinR, shin); Lay(FootL, foot); Lay(FootR, foot);
            }
            void Arms_(float x, float z, float fore) { Lay(ArmL, x, 0f, -z); Lay(ArmR, x, 0f, z); Lay(ForearmL, fore); Lay(ForearmR, fore); }
            switch (stunt)
            {
                case Stunt.Flip:
                {
                    // Down, off the ground with the arms, a ball in the air, and down again
                    float crouch = Part(0f, 0.16f) * (1f - Part(0.20f, 0.28f)) + Part(0.72f, 0.79f) * (1f - Part(0.84f, 1f)), ball = Part(0.27f, 0.42f) * (1f - Part(0.60f, 0.72f));
                    high_ = 0.95f * Mathf.Sin(Mathf.InverseLerp(0.24f, 0.74f, u) * Mathf.PI);
                    float free = Mathf.Max(crouch, ball);
                    Lay(Hips, 14f * crouch); Lay(Chest, 30f * crouch + 34f * ball); Lay(Head_, -22f * crouch + 20f * ball);
                    Legs(-78f * crouch - 112f * ball, 96f * crouch + 122f * ball, -24f * crouch + 20f * ball);
                    Arms_(Mathf.Lerp(Mathf.Lerp(-168f, 46f, crouch), -52f, ball), Mathf.Lerp(16f, 8f, free), Mathf.Lerp(-8f, -62f, ball));
                    Blend(Part(0f, 0.08f) * (1f - Part(0.88f, 1f)));
                    return -360f * Part(0.24f, 0.75f);
                }
                case Stunt.Handstand:
                {
                    // Up on the hands, the legs all over the place, and out of it over the shoulders
                    float up = Part(0.02f, 0.20f), over = Part(0.74f, 0.92f), ball = Part(0.72f, 0.80f) * (1f - Part(0.90f, 1f)), kick = Mathf.Sin(u * 30f) * up * (1f - ball), sway = Mathf.Sin(u * 17f) * up * (1f - ball), fold = Mathf.Sin(up * Mathf.PI);
                    Lay(Hips, 30f * ball, 0f, 4f * sway); Lay(Chest, 50f * ball - 6f * up + 20f * fold, 0f, -5f * sway); Lay(Head_, Mathf.Lerp(-30f, 34f, ball));
                    Legs(-110f * ball - 8f - 74f * fold, 122f * ball + 26f * (1f - ball), 16f, 12f);
                    layer[ThighL].x += 34f * kick; layer[ThighR].x -= 34f * kick;
                    Arms_(Mathf.Lerp(-174f, -56f, ball), 9f, Mathf.Lerp(-4f, -84f, ball));
                    Blend(Part(0f, 0.07f) * (1f - Part(0.93f, 1f)));
                    return 180f * up + 180f * over;
                }
                default:
                {
                    // On the back, three times round with the knees at the chest, and up again
                    float down = Part(0.02f, 0.16f) * (1f - Part(0.82f, 0.96f)), open = Part(0.58f, 0.74f) * (1f - Part(0.80f, 0.90f)), turning = Mathf.InverseLerp(0.12f, 0.84f, u);
                    whirl = 1080f * turning * (2f - turning);
                    Lay(Hips, 22f * down); Lay(Chest, 30f * down); Lay(Head_, 26f * down);
                    Legs(Mathf.Lerp(-122f, -74f, open) * down, Mathf.Lerp(118f, 16f, open) * down, 14f * down, Mathf.Lerp(6f, 38f, open));
                    Arms_(Mathf.Lerp(-20f, -58f, down), Mathf.Lerp(20f, 12f, down), -74f * down);
                    Blend(Part(0f, 0.08f) * (1f - Part(0.92f, 1f)));
                    return -90f * down;
                }
            }
        }
    }
}
