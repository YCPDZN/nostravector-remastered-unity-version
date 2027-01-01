using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The scenes of the story that can be watched again from the main menu, as in the browser game: only those the wanderer has reached.
    /// Each runs in the place it belongs to, for a copy of the save as it was then, and goes back to the list when it ends. While one is on,
    /// SaveSystem.cs hands out that copy and writes nothing, so no game can change. A new scene gets a line in All, and asks On where it ends.
    /// </summary>
    public static class Cutscenes
    {
        public class Cut
        {
            public string id, chapter, name, about, scene;
            /// <summary>What NightmareDirector.cs shows. Null for the nightmare of their own people, and for scenes that are not its own.</summary>
            public string film;
            public Func<ExpeditionSave, bool> reached;
            /// <summary>Takes the copy back to the moment before it. Null if that makes no difference.</summary>
            public Action<ExpeditionSave> before;
        }

        public const string Menu = "MainMenu", Opening = "opening", Drop = "drop", Dream = "dream", Warning = "warning", Ferry = "ferry", Road = "road", Nightmare = "nightmare";

        /// <summary>In the order of the story.</summary>
        public static readonly Cut[] All =
        {
            new Cut { id = Opening, chapter = "Prologue", name = "THE EXPLORATION DIVISION", about = "The opening", scene = "Prologue", reached = s => s.chapter >= 1 },
            new Cut { id = Drop, chapter = "Chapter I", name = "THE SURVIVOR OF THE DROP", about = "Antarctica  \u00b7  James Brown finds you in the snow", scene = "Prologue", reached = s => s.chapter >= 1 },
            new Cut { id = Dream, chapter = "Chapter I", name = "THE FIRST DREAM", about = "The research station  \u00b7  A voice in your sleep", scene = "Station", reached = s => s.station.slept || s.chapter >= 2, before = s => Inside(s, false) },
            new Cut { id = Warning, chapter = "Chapter I", name = "THE WARNING", about = "Antarctica  \u00b7  The night after the storm", scene = "Station", reached = s => s.station.dreamt || s.chapter >= 2, before = s => Inside(s, true) },
            new Cut { id = Ferry, chapter = "Chapter I", name = "THE FERRY FROM THE SOUTH", about = "The Southern Ocean  \u00b7  The captain keeps you alive", scene = "Antarctica", reached = s => s.station.landed || s.chapter >= 2, before = Aboard },
            new Cut { id = Road, chapter = "Chapter II", name = "THE COLLAPSE ON THE ROAD", about = "Africa  \u00b7  Orion finds you", scene = "Antarctica", reached = s => s.station.landed || s.chapter >= 2, before = Aboard },
            new Cut { id = "trial", chapter = "Chapter II", name = "THE TRIAL", about = "New London  \u00b7  The House of Commons", scene = "Nightmare", film = "Trial", reached = s => s.station.tried || s.chapter >= 3 },
            new Cut { id = Nightmare, chapter = "Chapter III", name = "THE NIGHTMARE", about = "Above the Earth", scene = "Nightmare", reached = s => s.station.nightmare && NightmareFile.Exists(s.look.species) },
            new Cut { id = "sol", chapter = "Chapter III", name = "THE GRAND IMPERARCH COMES TO MARS", about = "Mars  \u00b7  The plain below Olympus Mons", scene = "Nightmare", film = "Sol", reached = s => s.station.imperarch },
            new Cut { id = "rise", chapter = "Chapter III", name = "THE PONTIFEX MAXIMUS", about = "The Southern Ocean  \u00b7  Hawthorne takes back what is his", scene = "Nightmare", film = "Rise", reached = s => s.station.jamesRisen },
            new Cut { id = "coup", chapter = "Chapter III", name = "THE FALL OF ERIS", about = "The Citadel el Erisconos  \u00b7  Alexia comes home", scene = "Nightmare", film = "Coup", reached = s => s.station.erisFallen },
            new Cut { id = "vision", chapter = "Chapter III", name = "TEN MINUTES FROM NOW", about = "Karribassa  \u00b7  What you saw on the bridge", scene = "Nightmare", film = "Vision", reached = s => s.station.karrVision },
            new Cut { id = "grief", chapter = "Chapter III", name = "CLOSE THE CHANNEL", about = "Aboard the Nostra  \u00b7  Orion was listening", scene = "Nightmare", film = "Grief", reached = s => s.station.orionGone },
            new Cut { id = "fracture", chapter = "Chapter III", name = "THE FRACTURE", about = "Mercury  \u00b7  Hawthorne hears what they call themselves", scene = "Nightmare", film = "Fracture", reached = s => s.station.fractured },
            new Cut { id = "sister", chapter = "Chapter III", name = "NO SISTER OF MINE", about = "Eris  \u00b7  Vishara judges Alexia", scene = "Nightmare", film = "Sister", reached = s => s.station.erisFree },
            new Cut { id = "end", chapter = "Chapter III", name = "THE END OF THE GRAND IMPERARCH", about = "Mercury  \u00b7  Hak Chompjak, and Sevirrus, one last time", scene = "Nightmare", film = "End", reached = s => s.station.hawthorneBeaten },
            new Cut { id = "betrayal", chapter = "Chapter III", name = "JUST AS I PLANNED", about = "A black ship  \u00b7  Whose work it was", scene = "Nightmare", film = "Betrayal", reached = s => s.station.betrayed },
            new Cut { id = "landfall", chapter = "Chapter IV", name = "ANOTHER LIGHT FALLS", about = "Where the pod came down  \u00b7  Archamus finds you", scene = "Nightmare", film = "Landfall", reached = s => s.station.landfall },
            new Cut { id = "slept", chapter = "Chapter IV", name = "WHILE YOU SLEPT", about = "The galaxy  \u00b7  Two years, and the Catharsis", scene = "Nightmare", film = "Slept", reached = s => s.station.timeSkip },
            new Cut { id = "zark", chapter = "Chapter IV", name = "THE PRIME EVIL", about = "Carax  \u00b7  Lord Zark dreams of you", scene = "Nightmare", film = "Zark", reached = s => s.station.zarkDream },
            new Cut { id = "taro", chapter = "Chapter IV", name = "A CALL FROM THE RIM", about = "Tamez Prime  \u00b7  Tyrotaronus has something to tell you", scene = "Nightmare", film = "Tamez", reached = s => s.station.taroCall },
            new Cut { id = "taken", chapter = "Chapter IV", name = "THE MIDDLE OF THE NIGHT", about = "Tamez Prime  \u00b7  Somebody comes into the house", scene = "Nightmare", film = "Taken", reached = s => s.station.taken },
            new Cut { id = "ulmira", chapter = "Chapter IV", name = "THE PATH OF NO RETURN", about = "Alphinos, Ulmira I and Earth  \u00b7  Before the siege", scene = "Nightmare", film = "Ulmira", reached = s => s.station.ulmiraSeen },
            new Cut { id = "carax", chapter = "Chapter IV", name = "THE SIEGE OF CARAX", about = "Sagittarius A*  \u00b7  Lord Zark comes out of the black hole", scene = "Nightmare", film = "Carax", reached = s => s.station.caraxSeen },
            new Cut { id = "ending.good", chapter = "Chapter IV", name = "THE CATHARSIS FALLS", about = "Carax  \u00b7  the good ending", scene = "Nightmare", film = "EndingGood", reached = s => s.station.ending == "good" && !s.station.usurper },
            new Cut { id = "ending.dark", chapter = "Chapter IV", name = "THE LIGHTS GO OUT", about = "Carax  \u00b7  the good ending, for a villain", scene = "Nightmare", film = "EndingDark", reached = s => s.station.crown > 0 },
            new Cut { id = "ending.rises", chapter = "Chapter IV", name = "THE LAST ONE STANDING", about = "Carax  \u00b7  they get back up", scene = "Nightmare", film = "EndingRises", reached = s => s.station.crown > 1 },
            new Cut { id = "ending.neutral", chapter = "Chapter IV", name = "THE WAR GOES ON", about = "Carax  \u00b7  the neutral ending", scene = "Nightmare", film = "EndingNeutral", reached = s => s.station.ending == "neutral" }
        };

        /// <summary>The one that is on, from the moment its scene is loaded until the menu is back. Null while the game is only a game.</summary>
        public static Cut Now { get; private set; }
        public static bool On => Now != null;
        public static bool Is(string id) => Now != null && Now.id == id;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Now = null;

        public static bool Reached(Cut cut, ExpeditionSave save) => save != null && save.station != null && cut.reached(save);

        /// <summary>Every people has a nightmare with a name of its own.</summary>
        public static string Title(Cut cut, ExpeditionSave save)
        {
            if (cut.id != Nightmare || NightmareFile.Of(save.look.species) is not NightmareFile file) return cut.name;
            return file.small.EndsWith(" OF") || !file.big.StartsWith("THE ") ? $"{file.small} {file.big}" : file.big;
        }

        /// <summary>Whoever calls it loads the scene next.</summary>
        public static void Begin(Cut cut)
        {
            Now = cut;
            NightmareDirector.Showing = cut.film;
        }

        /// <summary>The menu is back, and saves are saves again. Says what was on, or null.</summary>
        public static string Over()
        {
            string was = Now?.id;
            if (was != null) NightmareDirector.Showing = null;
            Now = null;
            return was;
        }

        /// <summary>SaveSystem.cs has read the game anew: this copy belongs to the scene alone.</summary>
        public static ExpeditionSave Staged(ExpeditionSave copy)
        {
            if (copy != null) Now?.before?.Invoke(copy);
            return copy;
        }

        /// <summary>In the bunk of the station, or in the bed James made.</summary>
        static void Inside(ExpeditionSave save, bool later)
        {
            save.station = new StationProgress { woke = true, talked = true, slept = later, left = later, dreaming = later };
            save.place = new Place();
        }

        /// <summary>Off the pier, with Croxian Mascar behind them.</summary>
        static void Aboard(ExpeditionSave save)
        {
            save.chapter = 1;
            save.place = new Place();
            save.station = new StationProgress
            {
                woke = true, talked = true, slept = true, left = true, sawMeeting = true, found = true, table = true, linked = true, warned = true, sheltered = true,
                weathered = true, bedded = true, dreamt = true, rover = true, terminal = true, pushed = true, escaped = true
            };
        }
    }
}
