using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>How far somebody was when a companion came along. The companion has grown by as much as they have since.</summary>
    [Serializable]
    public class Since
    {
        public string who = "";
        public int level = 1;
    }

    /// <summary>What one wanderer has learnt. Kept in the save, for each wanderer by themselves.</summary>
    [Serializable]
    public class Growth
    {
        public int experience;
        /// <summary>The parts of the story that have counted already, and how many places and continents.</summary>
        public List<string> told = new List<string>();
        public int places, continents;
        /// <summary>The most pieces that stood in their world when they built one. Putting the same wall up twice teaches nobody anything.</summary>
        public int built;
        public List<Since> company = new List<Since>();

        public int Level => Levels.Of(experience).level;
    }

    /// <summary>
    /// Levels and experience, with the numbers of the browser game: what everything is worth, how much each level takes and what it
    /// gives. Whatever hands out experience asks here, and the difficulty has its say in Growing().
    /// </summary>
    public static class Levels
    {
        public const int Top = 100, TopCompanion = 110;

        // What work is worth. A companion's work counts half.
        public const int Rock = 12, Bush = 4, Tree = 14, Crate = 15, Piece = 4, Craft = 20, Gear = 30, Sight = 40, Region = 25, Spot = 15, Continent = 100;
        /// <summary>Metres on foot for one point.</summary>
        public const float Walk = 40f;

        /// <summary>What a level takes, from there to the next.</summary>
        public static int Need(int level) => (int)Math.Round(45.0 * Math.Pow(level, 1.6) + 155.0);

        /// <summary>The level, how much of the next one is done, and how much that takes. Nothing is left to do at the top.</summary>
        public static (int level, int into, int need) Of(int experience)
        {
            int level = 1, left = Math.Max(0, experience);
            for (; level < Top; level++)
            {
                int need = Need(level);
                if (left < need) return (level, left, need);
                left -= need;
            }
            return (Top, 0, 0);
        }

        // ------------------------------------------------------------ what a level gives

        public static float Health(int level) => 100f + 2f * (Math.Max(1, level) - 1);
        /// <summary>How much harder somebody strikes, by the levels they have gained.</summary>
        public static float Might(int gained) => 1f + 0.01f * Math.Max(0, gained);
        /// <summary>Extra force in every blow at ore, and one blow less for a tree each time.</summary>
        public static int Mining(int level) => level >= 80 ? 3 : level >= 50 ? 2 : level >= 20 ? 1 : 0;

        /// <summary>What a new level brings, in a few words.</summary>
        public static string Brings(int before, int now) =>
            now >= Top ? "MAXIMUM LEVEL" : $"{(Mining(now) > Mining(before) ? "MINING POWER UP  \u00b7  " : "")}MAX HEALTH {Health(now):0}";

        // ------------------------------------------------------------ companions

        /// <summary>They come with a level of their own and rise with the wanderer from the day they met.</summary>
        public static int Gained(Growth growth, string who)
        {
            var since = growth.company.Find(s => s.who == who);
            return since == null ? 0 : Math.Max(0, growth.Level - since.level);
        }

        public static int Companion(Growth growth, CompanionFile file) => Math.Min(TopCompanion, file.level + Gained(growth, file.id));

        /// <summary>The day they met. Nothing happens to those who are known already.</summary>
        public static void Meet(Growth growth, string who)
        {
            if (!growth.company.Exists(s => s.who == who)) growth.company.Add(new Since { who = who, level = growth.Level });
        }

        // ------------------------------------------------------------ where experience comes from

        /// <summary>The steps of the story, and what each is worth.</summary>
        static readonly (string id, int worth, Func<StationProgress, bool> done)[] Story =
        {
            ("talked", 50, p => p.talked), ("slept", 100, p => p.slept), ("left", 50, p => p.left),
            ("sawMeeting", 100, p => p.sawMeeting), ("found", 400, p => p.found),
            ("table", 60, p => p.table), ("linked", 120, p => p.linked), ("sheltered", 150, p => p.sheltered), ("weathered", 150, p => p.weathered), ("dreamt", 100, p => p.dreamt),
            ("rover", 60, p => p.rover), ("terminal", 60, p => p.terminal), ("escaped", 400, p => p.escaped), ("landed", 200, p => p.landed),
            ("joined", 250, p => p.joined), ("farm", 60, p => p.farm), ("lions", 300, p => p.lions), ("nico", 500, p => p.nico),
            ("town", 40, p => p.town), ("clue", 80, p => p.clue), ("daniel", 350, p => p.daniel), ("arrested", 60, p => p.arrested), ("hawthorne", 100, p => p.hawthorne), ("summoned", 250, p => p.summoned), ("vision", 100, p => p.vision),
            ("khazglar", 1200, p => p.khazglar), ("charonMet", 200, p => p.charonMet), ("nyrexia", 300, p => p.nyrexia),
            ("james.beaten", 900, p => p.jamesBeaten), ("charonBack", 250, p => p.charonBack), ("hakMet", 300, p => p.hakMet),
            ("cygnus.fake", 300, p => p.cygnusFake), ("cygnus", 1200, p => p.cygnusTaken), ("hakBack", 300, p => p.hakPrayed), ("siege", 1500, p => p.siegeWon), ("nox", 700, p => p.noxAllied), ("robots", 400, p => p.robotsAlong), ("eris.free", 1300, p => p.erisFree), ("war", 2000, p => p.solFree),
            ("mascar.foot", 900, p => p.mascar.phase > 1), ("mascar.frame", 1200, p => p.mascar.phase > 2), ("mascar", 5000, p => p.mascar.dead),
            ("josiah.met", 150, p => p.josiahMet), ("josiah", 300, p => p.josiahLight),
            ("irie", 100, p => p.irieMet), ("browns", 400, p => p.danielDone), ("irie.back", 50, p => p.irieBack), ("malia.knows", 200, p => p.maliaKnows),
            ("plan.tigris", 200, p => p.tigrisTold), ("plan.silas", 200, p => p.silasTold), ("plan.faces", 200, p => p.faces >= StationProgress.NewFaces)
        };

        /// <summary>
        /// Everything in the story that has happened since this was last asked, before the difficulty has its say. It also counts what
        /// somebody did in an older save, from before there were levels.
        /// </summary>
        public static int Lived(Growth growth, StationProgress progress)
        {
            int raw = 0;
            foreach (var (id, worth, done) in Story)
                if (done(progress) && !growth.told.Contains(id)) { growth.told.Add(id); raw += worth; }
            for (; growth.places < progress.seen.Count; growth.places++)
            {
                string place = progress.seen[growth.places];
                // Cities, wonders and camps go by a short name of their own; mountains and deserts by the one on the map.
                raw += !place.StartsWith("at.") ? Spot : Array.Exists(Sights.All, s => "at." + s.id == place) ? Sight : Region;
            }
            // Nobody has to discover the one they wake up on.
            for (; growth.continents < progress.continents.Count; growth.continents++)
                if (progress.continents[growth.continents] != "Antarctica") raw += Continent;
            return raw;
        }

        /// <summary>Won or lost, somebody who is better teaches more.</summary>
        public static float Bout(int own, int other, bool won) => (won ? 40f + 2f * other : 10f) * Gap(other - own);

        /// <summary>4 in a hundred for every level between them, up to twice as much and down to a third.</summary>
        static float Gap(int above) => Mathf.Clamp(1f + 0.04f * above, 0.3f, 2f);

        /// <summary>What broke, going by what lay in it.</summary>
        public static int Broken(string item, int count) => item switch
        {
            // Pebbles are worth less than boulders.
            "wood" => Tree, "cloth" => Bush, "stone" => Math.Min(Rock, 4 * count), "scrap" => Crate,
            "coal" => 12, "iron" => 16, "crystal" => 18, "obsidian" => 22, "gold" => 24, "lapis" => 24,
            "emerald" => 28, "ruby" => 28, "sapphire" => 28, "sunstone" => 28, "diamond" => 34, "lunar" => 40, "bedrock" => 40, "carax" => 60,
            _ => Rock
        };
    }
}
