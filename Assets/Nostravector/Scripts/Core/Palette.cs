using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Art bible. "Eclipse light on cold rock": near-black blue, brushed silver, and exactly one warm
    /// source - the star clearing the planet's limb. All code-side colour comes from here;
    /// the UI stylesheet mirrors the same values.
    /// </summary>
    public static class Palette
    {
        public static readonly Color Void = Hex(0x04050A);
        public static readonly Color Hull = Hex(0x0C101A);
        public static readonly Color Slate = Hex(0x7F899C);
        public static readonly Color Silver = Hex(0xCDD2DC);
        public static readonly Color Frost = Hex(0xF1F4FA);
        public static readonly Color Signal = Hex(0x8FB6FF);
        public static readonly Color Ember = Hex(0xFFB27A);
        /// <summary>Residents who turned villain. Nothing else is red.</summary>
        public static readonly Color Rival = Hex(0xEE8078);

        static Color Hex(int rgb) =>
            new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
    }
}
