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
    }

    /// <summary>One who was sent into the world. They live there for good and can never be played again.</summary>
    [Serializable]
    public class Resident : Person
    {
        public Alignment alignment = Alignment.Neutral;
        /// <summary>Who they are, in the player's own words. Empty is fine: everybody has a temperament.</summary>
        public string personality = "";
        public long sentAtUtcTicks;
        /// <summary>The armour they had on when they were sent.</summary>
        public List<string> worn = new List<string>();
    }

    /// <summary>
    /// How residents live while nobody is looking. Everything is worked out from the clock and their id,
    /// so the menu and the world always agree and nothing has to run in the background.
    /// </summary>
    public static class Residents
    {
        public const int Most = 500, MostWanderers = 500, TopLevel = 110;
        public const string Antarctica = "Antarctica";
        const double SlotMinutes = 4, LevelMinutes = 30, SettlingMinutes = 15;

        /// <summary>They gain about a level every half hour, whether or not the game is running.</summary>
        public static int Level(Resident r, DateTime utc) =>
            Math.Min(TopLevel, 1 + (int)(Math.Max(0, Away(r, utc).TotalMinutes) / LevelMinutes));

        public static TimeSpan Away(Resident r, DateTime utc) => utc - new DateTime(r.sentAtUtcTicks, DateTimeKind.Utc);

        /// <summary>They come and go every few minutes, like people logging in and out. Somebody who was just sent stays around for a while.</summary>
        public static bool IsHere(Resident r, string place, DateTime utc)
        {
            if (Math.Abs(Away(r, utc).TotalMinutes) < SettlingMinutes) return true;
            long slot = (long)(utc.Ticks / TimeSpan.TicksPerMinute / SlotMinutes);
            return Hash($"{r.id}|{slot}|{place}") < 0.8f;
        }

        public static string Whereabouts(Resident r, DateTime utc) => IsHere(r, Antarctica, utc) ? "In Antarctica" : "Elsewhere on Earth";

        public static string Homeworld(Species species) => species switch
        {
            Species.Erisian => "Eris",
            Species.Chompy => "Aridaxx",
            Species.Grek => "Malana",
            Species.Taredesiban => "Timpur Prime",
            Species.Oilkoumene => "Tamez Prime",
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
