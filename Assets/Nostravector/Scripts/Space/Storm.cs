using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What heat and cold do to a suit.</summary>
    public static class Exposed
    {
        /// <summary>Degrees between which nobody needs a suit.</summary>
        public const float Cold = -20f, Hot = 42f;
        /// <summary>What it loses in a second at this temperature: nothing where it is bearable, and more the further away from that.</summary>
        public static float Drain(float degrees)
        {
            float over = degrees > Hot ? degrees - Hot : degrees < Cold ? Cold - degrees : 0f;
            return over <= 0f ? 0f : Mathf.Clamp(0.3f + over / 50f, 0.3f, 4.2f);
        }
        public static string Says(float degrees) => degrees < -100f ? "EXTREME COLD" : degrees < Cold ? "FREEZING" : degrees > 120f ? "EXTREME HEAT" : degrees > Hot ? "SCORCHING" : null;
    }

    /// <summary>
    /// The weather of a world, by the rules of the browser game: calm, a warning, the storm, and calm again. Which kind a world has and how
    /// strong it gets comes with the galaxy (StarWorld.storm and power). Nothing here knows about the scene; SpaceStorms.cs shows it.
    /// </summary>
    public sealed class Storm
    {
        public sealed class Kind
        {
            public string name = "", tint = "#ffffff", haze = "#4e5c6a", flash = "#eef4ff";
            /// <summary>Metres a second: how fast it falls (less than nothing is up), and how hard it blows.</summary>
            public float falls, wind;
            /// <summary>How wide one piece of it is, how much it is drawn out by its own speed, and how much of what is behind it one hides.</summary>
            public float size, streak, cover;
            /// <summary>How much of it there is, 0 to 1, and how much its haze shines of itself.</summary>
            public float amount = 1f, lit = 1f;
            /// <summary>Metres one can see at its strongest.</summary>
            public float sight = 60f;
            /// <summary>What it takes from the suit in a second, and how many degrees it adds to the air.</summary>
            public float hazard, heat;
            /// <summary>It glows of itself; there is lightning in it; and the worst of all, with rocks out of the sky.</summary>
            public bool glows, bolts, dire;
            /// <summary>Seconds of warning, how long it blows, how long it is calm, and the first calm after somebody lands. Long enough to build something in between; only rain, which harms nobody, comes more often.</summary>
            public float warns = 10f;
            public Vector2 lasts = new Vector2(45f, 75f), calm = new Vector2(360f, 600f), first = new Vector2(200f, 360f);
        }

        public static readonly Dictionary<string, Kind> Kinds = new Dictionary<string, Kind>
        {
            ["rain"] = new Kind { name = "Rainstorm", tint = "#a8bccc", haze = "#4e5c6a", falls = 18f, wind = 4f, size = 0.007f, streak = 0.030f, cover = 0.42f, sight = 190f, heat = -6f, calm = new Vector2(90f, 180f), first = new Vector2(70f, 150f) },
            ["super"] = new Kind { name = "Flash superstorm", tint = "#c8dcea", haze = "#2a3440", falls = 26f, wind = 15f, size = 0.008f, streak = 0.032f, cover = 0.50f, sight = 75f, hazard = 1.6f, heat = -12f, bolts = true },
            ["dust"] = new Kind { name = "Dust storm", tint = "", haze = "", falls = 0.8f, wind = 20f, size = 0.016f, streak = 0.012f, cover = 0.40f, amount = 0.75f, sight = 34f, hazard = 0.7f, heat = 22f },
            ["snow"] = new Kind { name = "Blizzard", tint = "#ffffff", haze = "#b9c6d3", falls = 2.4f, wind = 16f, size = 0.013f, streak = 0.010f, cover = 0.80f, sight = 30f, hazard = 1f, heat = -48f },
            ["ash"] = new Kind { name = "Ash storm", tint = "#4a4440", haze = "#3a2e28", falls = 1.6f, wind = 11f, size = 0.017f, streak = 0.006f, cover = 0.75f, amount = 0.7f, sight = 42f, hazard = 0.9f, heat = 28f },
            ["ember"] = new Kind { name = "Firestorm", tint = "#ff8a3a", haze = "#6a2a14", falls = -1.2f, wind = 13f, size = 0.009f, streak = 0.012f, cover = 0.90f, amount = 0.42f, lit = 2.2f, sight = 44f, hazard = 1.5f, heat = 75f, glows = true },
            ["toxic"] = new Kind { name = "Toxic storm", tint = "#c8f070", haze = "#6a7a30", falls = 12f, wind = 7f, size = 0.008f, streak = 0.030f, cover = 0.50f, sight = 62f, hazard = 1.2f, heat = 14f },
            ["methane"] = new Kind { name = "Methane rainstorm", tint = "#d8a050", haze = "#7a5420", falls = 11f, wind = 5f, size = 0.008f, streak = 0.030f, cover = 0.48f, sight = 85f, hazard = 0.25f, heat = -8f },
            // Carax, in the glare of Sagittarius A*: the disc flares and rains radiation and burning debris on the fortress world
            ["singularity"] = new Kind
            {
                name = "Singularity storm", tint = "#ffb070", haze = "#3a0e06", flash = "#ff9a5a", falls = -2.5f, wind = 27f, size = 0.011f, streak = 0.014f, cover = 0.90f, amount = 0.38f, lit = 5f, sight = 34f, hazard = 3.4f, heat = 110f,
                glows = true, bolts = true, dire = true, warns = 18f, lasts = new Vector2(70f, 100f), calm = new Vector2(480f, 780f), first = new Vector2(270f, 420f)
            }
        };

        public enum Phase { Calm, Warns, Blows }

        public readonly Kind kind;
        public readonly float power;
        /// <summary>A world that looks like paradise until the weather turns.</summary>
        public readonly bool faux;
        public Phase phase;
        /// <summary>Seconds until the next thing happens.</summary>
        public float left;
        /// <summary>0 for none of it, up to how strong it gets here.</summary>
        public float Strength { get; private set; }
        public bool Dangerous => phase == Phase.Blows && kind.hazard > 0f;

        Storm(Kind kind, StarWorld w)
        {
            this.kind = kind;
            power = w.power > 0f ? Mathf.Clamp01(w.power) : 0.5f;
            faux = w.faux;
            // In a paradise that is none it does not take as long
            left = faux ? Random.Range(90f, 150f) : Random.Range(kind.first.x, kind.first.y);
        }

        /// <summary>The weather of that world. Null where there is none.</summary>
        public static Storm Of(StarWorld w) => w != null && !string.IsNullOrEmpty(w.storm) && Kinds.TryGetValue(w.storm, out var kind) ? new Storm(kind, w) : null;

        /// <summary>One step. Says whether something new has begun.</summary>
        public bool Tick(float dt)
        {
            left -= dt;
            var was = phase;
            if (phase == Phase.Calm && left <= kind.warns) phase = Phase.Warns;
            else if (phase == Phase.Warns && left <= 0f) { phase = Phase.Blows; left = Random.Range(kind.lasts.x, kind.lasts.y); }
            else if (phase == Phase.Blows && left <= 0f) { phase = Phase.Calm; left = Random.Range(kind.calm.x, kind.calm.y); }
            bool blows = phase == Phase.Blows;
            Strength = Mathf.MoveTowards(Strength, blows ? power : 0f, dt / (blows ? 8f : 12f));
            return phase != was;
        }

        public string Says => phase == Phase.Warns ? $"{kind.name} incoming" : phase == Phase.Blows ? $"{kind.name}  \u00b7  {Mathf.Max(0, Mathf.CeilToInt(left))} s" : "Calm for now";

        /// <summary>How many degrees it adds to the air. A cool world's dust barely warms it.</summary>
        public float Heat(StarWorld w) => kind.heat * (w.storm == "dust" && w.day < 30f ? 0.4f : 1f) * Strength;

        public Color Tint(StarWorld w) => kind.tint.Length > 0 ? Galaxy.Colour(kind.tint, Color.white) : Galaxy.Colour(w.mid, new Color(0.78f, 0.63f, 0.44f));
        public Color Haze(StarWorld w) => kind.haze.Length > 0 ? Galaxy.Colour(kind.haze, Color.gray) : Galaxy.Colour(w.mid, new Color(0.78f, 0.63f, 0.44f)) * 0.6f;
    }
}
