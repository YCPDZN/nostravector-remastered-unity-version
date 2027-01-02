using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    public enum Alignment { Hero, Neutral, Villain }

    /// <summary>Somebody the player made.</summary>
    [Serializable]
    public class Person
    {
        public string id = "";
        public WandererLook look = new WandererLook();
        /// <summary>How far their own story got.</summary>
        public int chapter;

        public static string NewId() => Guid.NewGuid().ToString("N").Substring(0, 12);
    }

    /// <summary>One the player can still play.</summary>
    [Serializable]
    public class Wanderer : Person
    {
        public string location = "Landing ridge";
        public StationProgress station = new StationProgress();
        public Place place = new Place();
        public Belongings belongings = new Belongings();
        public Standing standing = new Standing();
        public Growth growth = new Growth();
        public Handset phone = new Handset();
        public SpaceSave space = new SpaceSave();
    }

    /// <summary>One who was sent into the world. They live there for good and can never be played again.</summary>
    [Serializable]
    public class Resident : Person
    {
        public Alignment alignment = Alignment.Neutral;
        /// <summary>Who they are, in the player's own words. Empty is fine: everybody has a temperament.</summary>
        public string personality = "";
        public long sentAtUtcTicks;
        /// <summary>The level they had when they were sent.</summary>
        public int level = 1;
        /// <summary>The armour they had on when they were sent.</summary>
        public List<string> worn = new List<string>();
        /// <summary>The weapon or pickaxe they were sent with. Empty for whatever suits them.</summary>
        public string held = "";
        /// <summary>How many pieces of their house the player put up, and how many odd jobs they did there.</summary>
        public int helped, jobs;
        /// <summary>The last stretch of time in which the player did one. See Homes.cs.</summary>
        public long jobAt;
        /// <summary>The player has said that they will help with the house. That is enough to become roommates.</summary>
        public bool promised;
    }

    /// <summary>
    /// What everybody knows about residents. How they spend their time while nobody is looking is in ResidentLives.
    /// </summary>
    public static class Residents
    {
        public const int Most = 500, MostWanderers = 500;
        public const string Antarctica = "Antarctica";
        public const double LevelMinutes = 30;

        /// <summary>Somebody made in the middle of the game, who goes into the world at once.</summary>
        public static Resident Made(string id, WandererLook look, Alignment alignment, string personality, DateTime utc) =>
            new Resident { id = id, look = look, alignment = alignment, personality = personality ?? "", sentAtUtcTicks = utc.Ticks };

        /// <summary>
        /// An older save of the same game is loaded. Whoever was sent into the world after it was made comes along, instead of being gone for good.
        /// Whoever can still be played there stays playable. Returns how many came along, and none when the two are different games.
        /// </summary>
        public static int Follow(IEnumerable<Person> playableNow, IReadOnlyList<Resident> now, IEnumerable<Person> playableThen, List<Resident> then)
        {
            var known = new HashSet<string>();
            foreach (var p in playableThen) known.Add(p.id);
            foreach (var r in then) known.Add(r.id);
            bool same = false;
            foreach (var p in playableNow) same |= known.Contains(p.id);
            foreach (var r in now) same |= known.Contains(r.id);
            if (!same) return 0;
            int came = 0;
            foreach (var r in now)
            {
                if (then.Count >= Most || !known.Add(r.id)) continue;
                then.Add(r);
                came++;
            }
            return came;
        }

        /// <summary>The level of the wanderer who is being played.</summary>
        public static int PlayerLevel { get; set; } = 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => PlayerLevel = 1;

        /// <summary>
        /// They gain about a level every half hour, whether or not the game is running, until they are as far as the player. From there they
        /// rise together. Whoever was sent with more than that keeps it, and waits for the player to catch up.
        /// </summary>
        public static int Level(Resident r, DateTime utc)
        {
            int sent = Math.Max(1, r.level);
            return Math.Min(sent + (int)(Math.Max(0, Away(r, utc).TotalMinutes) / LevelMinutes), Math.Max(sent, PlayerLevel));
        }

        public static TimeSpan Away(Resident r, DateTime utc) => utc - new DateTime(r.sentAtUtcTicks, DateTimeKind.Utc);

        public static string Homeworld(Species species) => species switch
        {
            Species.Erisian => "Eris",
            Species.Chompy => "Aridaxx",
            Species.Grek => "Malana",
            Species.Taredesiban => "Timpur Prime",
            Species.Oilkoumene => "Tamez Prime",
            Species.Hamadalian => "Mars",
            Species.Minotaurus => "Mintropolis",
            Species.Grob => "Steca",
            Species.Conqrix => "Steca",
            _ => "Earth"
        };

        public static Color Colour(Alignment alignment) =>
            alignment == Alignment.Hero ? Palette.Signal : alignment == Alignment.Villain ? Palette.Rival : Palette.Silver;

        /// <summary>The same text always gives the same number, 0 to 1. FNV-1a, as in the browser game.</summary>
        public static float Hash(string text)
        {
            uint h = 2166136261;
            foreach (char c in text) h = unchecked((h ^ c) * 16777619u);
            return (float)(h / 4294967296.0);
        }
    }
}
