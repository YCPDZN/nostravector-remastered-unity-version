using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The galaxies on the other side of Sagittarius A*, with the systems and the numbers of the browser game: Andromeda, the two Magellanic Clouds, Triangulum, Chimaera and Cyrannus. No warp and no
    /// teleporter reaches them. The way there is its event horizon, in Chapter V after the good or the neutral ending (Space/SpaceHorizon.cs), and the black hole at the heart of each leads home.
    /// The id of a galaxy is the id of that black hole, and the Milky Way is the empty one.
    /// </summary>
    public static class Galaxies
    {
        public class Far
        {
            public string id, file, prefix, name, full, away, from;
            public Color colour, other;
            /// <summary>How far it reaches from its heart, in the measure of the maps, where 1 is the edge of the Milky Way.</summary>
            public float size;
            /// <summary>What its stars look like on the map, from the heart out.</summary>
            public Color old, young;
        }

        static Color C(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        public static readonly Far[] All =
        {
            new Far { id = "m31", file = "Andromeda", prefix = "an", name = "Andromeda", full = "the Andromeda Galaxy", away = "2,500,000 light-years", from = "2.5 million light-years from home", colour = C(0xB89AFF), other = C(0x6AC8FF), size = 1.30f, old = C(0xFFE0B0), young = C(0xA9BEFF) },
            new Far { id = "lmc", file = "LargeCloud", prefix = "lm", name = "Large Magellanic Cloud", full = "the Large Magellanic Cloud", away = "160,000 light-years", from = "160,000 light-years from home", colour = C(0xFF9CCC), other = C(0x9A8CFF), size = 0.46f, old = C(0xFFE6D8), young = C(0xFF9CCC) },
            new Far { id = "smc", file = "SmallCloud", prefix = "sm", name = "Small Magellanic Cloud", full = "the Small Magellanic Cloud", away = "200,000 light-years", from = "200,000 light-years from home", colour = C(0x8AFFD0), other = C(0xFFF08A), size = 0.43f, old = C(0xF0FFE8), young = C(0x8AE8D0) },
            new Far { id = "tri", file = "Triangulum", prefix = "tr", name = "Triangulum", full = "the Triangulum Galaxy", away = "2,700,000 light-years", from = "2.7 million light-years from home", colour = C(0x9AD0FF), other = C(0x9AFFB0), size = 0.80f, old = C(0xFFE4C4), young = C(0xA5C8FF) },
            new Far { id = "chi", file = "Chimaera", prefix = "ch", name = "Chimaera", full = "the Chimaera Galaxy", away = "9,000,000 light-years", from = "9 million light-years from home", colour = C(0xFFCC80), other = C(0xC8A0FF), size = 1.85f, old = C(0xFFD6A0), young = C(0xC8BEFF) },
            new Far { id = "cyr", file = "Cyrannus", prefix = "cy", name = "Cyrannus", full = "the Cyrannus Galaxy", away = "Five galaxies", from = "Five galaxies from home", colour = C(0x6FFFB8), other = C(0xB48CFF), size = 2.10f, old = C(0xFFF0DC), young = C(0xAAFFD2) }
        };

        public static Far Get(string id) => string.IsNullOrEmpty(id) ? null : Array.Find(All, g => g.id == id);
        /// <summary>In which of them a system is, by its id alone, so that no galaxy is read before somebody goes there. Null for the Milky Way.</summary>
        public static Far Of(string system)
        {
            if (string.IsNullOrEmpty(system)) return null;
            if (system == Spira) return Get("cyr");
            return Array.Find(All, g => system == g.id || system.Length > 2 && system.StartsWith(g.prefix, StringComparison.Ordinal) && char.IsDigit(system[2]));
        }
        public const string Spira = "obraspira";
        /// <summary>What the Terran Empire calls them, for as long as it holds Carax and Alt-Zerry (Space/Empires.cs).</summary>
        public static bool Rim, Dranvamus;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Rim = Dranvamus = false;
        public static string Name(string galaxy) => Get(galaxy) is Far far ? far.id == "m31" && Dranvamus ? "Dranvamus" : far.name : Rim ? "Plazith Rim" : "Milky Way";
        /// <summary>The same inside a sentence.</summary>
        public static string Full(string galaxy) => Get(galaxy) is Far far ? far.id == "m31" && Dranvamus ? "the Dranvamus Galaxy" : far.full : Rim ? "the Plazith Rim" : "the Milky Way";
    }
}
