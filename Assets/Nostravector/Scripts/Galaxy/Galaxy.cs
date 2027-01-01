using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A planet, a moon or a station of the Milky Way. Lengths are the metres of the browser game, colours are #rrggbb or empty, and
    /// everything that makes it look the way it does is here, for the day somebody lands on it.
    /// </summary>
    [Serializable]
    public class StarWorld
    {
        public string id = "", name = "";
        /// <summary>How it is made: earth, desert, rock, venus, ice, gas or station. And for the uncharted ones what they are like: lush, ocean, arid, lava, toxic, frozen, gas, barren.</summary>
        public string kind = "", sort = "";
        /// <summary>What it circles, if that is not the star.</summary>
        public string parent = "";
        /// <summary>A moon too small to be listed, and a dwarf planet.</summary>
        public bool minor, dwarf;
        /// <summary>Who holds it, from Chapter IV and from Chapter V on where that changes.</summary>
        public string faction = "", faction4 = "", faction5 = "";
        /// <summary>What a scanner says about it.</summary>
        public string type = "", weather = "", storm = "";
        public float power;
        public bool paradise, faux;
        /// <summary>Degrees Celsius, where there is anything to measure.</summary>
        public bool measured;
        public float day, night;
        public float radius, orbit, angle, land;
        public int seed;
        public string sand = "", low = "", mid = "", forest = "", rock = "", snow = "", line = "";
        public string sea = "", atmosphere = "", clouds = "", skyHigh = "", skyLow = "", fog = "";
        public bool seaGlow, rings, spot;
        public float seaHeight, cloudCover;
        public string[] bands = Array.Empty<string>();
        public float[] squash = Array.Empty<float>();

        /// <summary>The flag that flies there now. Native is the one of the story, whatever the player has done since.</summary>
        public string Flag(int chapter) => Galaxy.Flown(this) ?? Native(chapter);
        public string Native(int chapter) => Galaxy.Era(chapter, faction, faction4, faction5);

        /// <summary>The colour it has from far away.</summary>
        public Color Colour => Galaxy.Colour(kind == "gas" && bands.Length > 0 ? bands[0] : sea.Length > 0 && (seaGlow || sort == "ocean") ? sea : low.Length > 0 && kind == "earth" ? low : mid.Length > 0 ? mid : low, Palette.Silver);

        /// <summary>By day and by night, or one number where it hardly matters. Empty for giants and stations.</summary>
        public string Temperature => !measured ? "" : Mathf.Abs(day - night) > 35f ? $"{Degrees(day)} by day, {Degrees(night)} by night" : Degrees((day + night) / 2f);
        /// <summary>How warm it is at a spot. Where there is air it keeps some of the day, and where there is none the ground follows the sun at once.</summary>
        /// <param name="sun">How high the star stands: 1 overhead, 0 on the horizon, less than that at night.</param>
        public float WarmthAt(float sun, bool air) => Mathf.Lerp(night, day, air ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.45f, 0.85f, sun)) : Mathf.Pow(Mathf.Clamp01(sun), 0.3f));
        public static string Whole(float v) { int n = Mathf.RoundToInt(v); return n < 0 ? "\u2212" + -n : n.ToString(); }
        static string Degrees(float c) => (c < 0f ? "\u2212" : "") + Mathf.Abs(c).ToString(Mathf.Abs(c) >= 100f ? "0" : "0.0", System.Globalization.CultureInfo.InvariantCulture) + "\u00b0C";
    }

    [Serializable]
    public class StarSystem
    {
        public string id = "", name = "";
        /// <summary>It has a story of its own. The others are uncharted, or only a name in an empire.</summary>
        public bool charted;
        /// <summary>On the map: the black hole at the heart is 0, 0 and the edge of the disc is 1.</summary>
        public float x, y;
        /// <summary>The world where somebody arrives.</summary>
        public string home = "";
        public string faction = "", faction4 = "", faction5 = "";
        public string about = "", about4 = "", about5 = "";
        public string star = "", starType = "", colour = "", light = "";
        /// <summary>The fire around a black hole, where it is not the one of Sagittarius A*.</summary>
        public string disc = "";
        /// <summary>The galaxy that it is in (Galaxies.cs), and empty for the Milky Way.</summary>
        [NonSerialized] public string galaxy = "";
        public bool hole;
        public float starRadius;
        public StarWorld[] worlds = Array.Empty<StarWorld>();

        public Vector2 At => new Vector2(x, y);
        /// <summary>The flag that flies there now. Native is the one of the story, whatever the player has done since.</summary>
        public string Flag(int chapter) => Galaxy.Flown(this) ?? Native(chapter);
        public string Native(int chapter) => Galaxy.Era(chapter, faction, faction4, faction5);
        public string About(int chapter)
        {
            string text = Galaxy.Era(chapter, about, about4, about5);
            if (Galaxy.UlmiraFallen && id == "g28") return "Ulmira I is yours: you took it from the Catharsis in the siege. The rest of these worlds are still theirs. A red dwarf with three rocky worlds and two moons.";
            return Galaxy.UlmiraFallen ? text.Replace("They rule from Ulmira I.", "They rule from here since Ulmira I has fallen.") : text;
        }
    }

    /// <summary>
    /// The Milky Way: the same 502 star systems as in the browser game, with the same worlds in the same places. They are not made up here.
    /// Tools/galaxy.js takes them out of the browser game and writes them into Resources/Galaxy/MilkyWay.json.
    /// </summary>
    public static class Galaxy
    {
        /// <summary>Light-years from the heart to the edge.</summary>
        const float Radius = 50000f;

        [Serializable] class File { public StarSystem[] systems = Array.Empty<StarSystem>(); }

        static StarSystem[] all;
        static Dictionary<string, StarSystem> byId;

        /// <summary>The Milky Way, read when somebody first asks.</summary>
        public static StarSystem[] Systems => all ??= Read("MilkyWay", "");
        static StarSystem[] Read(string file, string galaxy)
        {
            var systems = JsonUtility.FromJson<File>(Resources.Load<TextAsset>("Galaxy/" + file).text).systems;
            foreach (var s in systems) s.galaxy = galaxy;
            return systems;
        }

        static readonly Dictionary<string, (StarSystem[] all, Dictionary<string, StarSystem> byId)> beyond = new Dictionary<string, (StarSystem[], Dictionary<string, StarSystem>)>();
        static (StarSystem[] all, Dictionary<string, StarSystem> byId) Beyond(Galaxies.Far far)
        {
            if (beyond.TryGetValue(far.id, out var known)) return known;
            var systems = Read(far.file, far.id);
            return beyond[far.id] = (systems, systems.ToDictionary(s => s.id));
        }
        /// <summary>All systems of one galaxy.</summary>
        public static StarSystem[] In(string galaxy) => Galaxies.Get(galaxy) is Galaxies.Far far ? Beyond(far).all : Systems;
        /// <summary>The how many-th of its galaxy it is.</summary>
        public static int Number(StarSystem s) => Mathf.Max(0, Array.IndexOf(In(s.galaxy), s));

        public static StarSystem Get(string id)
        {
            byId ??= Systems.ToDictionary(s => s.id);
            if (id == null) return null;
            if (byId.TryGetValue(id, out var found)) return found;
            return Galaxies.Of(id) is Galaxies.Far far && Beyond(far).byId.TryGetValue(id, out found) ? found : null;
        }

        public static StarSystem Sol => Get("sol");

        /// <summary>In light-years. Between two galaxies it is further than any ship goes.</summary>
        public static int Distance(StarSystem a, StarSystem b) => a.galaxy != b.galaxy ? 2500000 : Mathf.RoundToInt((a.At - b.At).magnitude * Radius);

        public static IEnumerable<StarSystem> Near(StarSystem s, int count) => In(s.galaxy).Where(o => o != s).OrderBy(o => (o.At - s.At).sqrMagnitude).Take(count);

        /// <summary>The flags change in Chapter IV and once more in Chapter V. Empty means that nothing did.</summary>
        internal static string Era(int chapter, string three, string four, string five) => chapter >= 5 && !string.IsNullOrEmpty(five) ? five : chapter >= 4 && !string.IsNullOrEmpty(four) ? four : three;

        // ------------------------------------------------------------ who holds it

        static readonly Dictionary<string, Color32> Realms = new Dictionary<string, Color32>
        {
            ["The Chompy Empire"] = new Color32(154, 92, 255, 255), ["The Republic of Timpur"] = new Color32(46, 230, 255, 255), ["The Grek Empire"] = new Color32(63, 212, 94, 255), ["The Grek"] = new Color32(63, 212, 94, 255),
            ["The Catharsis"] = new Color32(227, 36, 47, 255), ["Former Catharsis space"] = new Color32(122, 74, 82, 255), ["The Order of Archamus"] = new Color32(255, 211, 106, 255),
            ["Human Federation of Sol"] = new Color32(63, 134, 255, 255), ["Terra Imperia"] = new Color32(31, 196, 160, 255), ["The Erisian Empire"] = new Color32(255, 111, 196, 255),
            ["Obra-Spira"] = new Color32(111, 255, 184, 255), ["Oilkoumene exiles"] = new Color32(184, 168, 255, 255), ["The Xonexi\u2013Milky Way Gateway"] = new Color32(143, 227, 255, 255)
        };

        static Dictionary<object, string> flown = new Dictionary<object, string>();
        static Dictionary<string, Color32> dyed = new Dictionary<string, Color32>();
        /// <summary>Flags that have changed hands because of the player, by world and by system, and the colours of realms that the story does not know (Diplomacy.cs).</summary>
        public static void Fly(Dictionary<object, string> flags, Dictionary<string, Color32> colours) { flown = flags; dyed = colours; }
        /// <summary>By which chapter the flags go for whoever is played: 3 until the two years are over, whatever chapter it says (Diplomacy.cs).</summary>
        public static int Now = 3;
        /// <summary>Ulmira I has fallen, and the Catharsis is ruled from Carax.</summary>
        public static bool UlmiraFallen;
        internal static string Flown(object at) => flown.TryGetValue(at, out string flag) ? flag : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { flown = new Dictionary<object, string>(); dyed = new Dictionary<string, Color32>(); Now = 3; UlmiraFallen = false; }

        /// <summary>The name of the realm alone, without what is said about it.</summary>
        public static string Realm(string flag) { int end = flag.IndexOf(" \u00b7 ", StringComparison.Ordinal); return end < 0 ? flag : flag.Substring(0, end); }

        /// <summary>The colour of a realm on the map, or null for space that belongs to nobody.</summary>
        public static Color32? Banner(string flag) => Realms.TryGetValue(Realm(flag), out var c) || dyed.TryGetValue(Realm(flag), out c) ? c : (Color32?)null;

        internal static Color Colour(string hex, Color otherwise) => !string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out var c) ? c : otherwise;
    }
}
