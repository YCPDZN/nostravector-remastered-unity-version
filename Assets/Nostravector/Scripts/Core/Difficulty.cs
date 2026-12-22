using System;
using UnityEngine;

namespace Nostravector
{
    public enum Difficulty { Narrative, Easy, Normal, Hard, Brutal, Hell }

    /// <summary>What one tier changes. Every number multiplies the game's own.</summary>
    public readonly struct DifficultyRules
    {
        public readonly float enemyDamage, playerDamage, exposure, airUse, experience;
        public readonly string detail;

        public DifficultyRules(float enemyDamage, float playerDamage, float exposure, float airUse, float experience, string detail)
        {
            this.enemyDamage = enemyDamage;
            this.playerDamage = playerDamage;
            this.exposure = exposure;
            this.airUse = airUse;
            this.experience = experience;
            this.detail = detail;
        }
    }

    /// <summary>
    /// The six tiers of Nostravector Remastered, with its multipliers. The tier belongs to the save; SaveSystem keeps Current in step.
    /// Gameplay code passes its raw numbers through here: health -= Difficulties.DamageTaken(12f).
    /// </summary>
    public static class Difficulties
    {
        static readonly DifficultyRules[] Tiers =
        {
            new(1f / 3f, 2.5f,  0.08f,     1f / 5f, 2f,    "For the story. Enemies deal a third of the damage and you deal 2.5×. Storms, heat and cold barely touch you. XP comes twice as fast."),
            new(0.5f,    1.25f, 0.4f / 3f, 1f / 3f, 1.25f, "Enemies deal half the damage and you deal 1.25×. Storms, heat and cold do a third of Normal’s. XP comes a little faster."),
            new(1f,      1f,    0.4f,      1f,      1f,    "The standard game: normal damage and XP, with gentle storms."),
            new(1.25f,   1f,    0.6f,      1f,      0.85f, "Enemies deal 1.25× damage. Storms, heat and cold wear you down 1.5× as fast as on Normal. XP comes a little slower."),
            new(1.75f,   1f,    0.8f,      1f,      0.35f, "Enemies deal 1.75× damage. Storms, heat and cold wear you down twice as fast as on Normal. XP is extremely slow."),
            new(2.5f,    1f,    1f,        1f,      0.5f,  "Extremely difficult. Enemies deal 2.5× damage and storms hit with their full force. XP comes at half speed.")
        };

        public static readonly string[] Names = Enum.GetNames(typeof(Difficulty));

        public static Difficulty Current { get; set; } = Difficulty.Normal;
        public static DifficultyRules Rules => For(Current);

        public static DifficultyRules For(Difficulty tier) =>
            Tiers[(int)tier >= 0 && (int)tier < Tiers.Length ? (int)tier : (int)Difficulty.Normal];

        /// <summary>A hit on the player.</summary>
        public static int DamageTaken(float raw) => AtLeastOne(raw * Rules.enemyDamage);
        /// <summary>A hit by the player.</summary>
        public static int DamageDealt(float raw) => AtLeastOne(raw * Rules.playerDamage);
        /// <summary>Damage from storms, heat and cold.</summary>
        public static float Exposure(float raw) => raw * Rules.exposure;
        public static float AirUsed(float raw) => raw * Rules.airUse;
        public static int Experience(float raw) => AtLeastOne(raw * Rules.experience);

        static int AtLeastOne(float value) => Mathf.Max(1, Mathf.FloorToInt(value + 0.5f));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Current = Difficulty.Normal;
    }
}
