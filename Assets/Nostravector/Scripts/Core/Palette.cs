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
        /// <summary>Era.cs sets it: in the red age the cold colours are blood.</summary>
        public static bool Red { get; set; }
        public static Color Void => Red ? RedVoid : ColdVoid;
        public static Color Hull => Red ? RedHull : ColdHull;
        public static Color Slate => Red ? RedSlate : ColdSlate;
        public static Color Silver => Red ? RedSilver : ColdSilver;
        public static Color Frost => Red ? RedFrost : ColdFrost;
        public static Color Signal => Red ? RedSignal : ColdSignal;
        static readonly Color ColdVoid = Hex(0x04050A), ColdHull = Hex(0x0C101A), ColdSlate = Hex(0x7F899C), ColdSilver = Hex(0xCDD2DC), ColdFrost = Hex(0xF1F4FA), ColdSignal = Hex(0x8FB6FF),
            RedVoid = Hex(0x090103), RedHull = Hex(0x1A0506), RedSlate = Hex(0xAC4A43), RedSilver = Hex(0xFF5A4E), RedFrost = Hex(0xFFD0C8), RedSignal = Hex(0xFF3B2F);
        public static readonly Color Ember = Hex(0xFFB27A);
        /// <summary>Residents who turned villain. Nothing else is red.</summary>
        public static readonly Color Rival = Hex(0xEE8078);

        static Color Hex(int rgb) =>
            new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
    }
}
