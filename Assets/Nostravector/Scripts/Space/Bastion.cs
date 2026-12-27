using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The four bases of Chapter III that are fought in under the open sky: Terra Imperia's on Janira Prime (Siege.cs), Alexia Erisconos's on
    /// Eris, Thomas Hawthorne's on Mercury, and that of Nox Imperia on Venus. Where each stands, what shape it gives the ground, and what it
    /// looks like. Nothing here touches the scene, so it can be asked from any thread. How they are taken is in SpaceWar.cs and SpaceSol.cs.
    /// </summary>
    public class Bastion
    {
        public string id, world, name, place, mark;
        public int floor;
        /// <summary>From the middle of the world to the middle of the base, and how many degrees east of north its gate is turned.</summary>
        public Vector3 way;
        public float turn;
        /// <summary>That of the world, and how high the level ground lies.</summary>
        public float radius, ground;
        public Olympus.Storey look;
        /// <summary>Where many have walked, how light it is where no lamp reaches, and the light over the wall.</summary>
        public Color worn, light;
        public Vector3 rest, from;
        public float strong;
        public int level;
        public float tough = 1.85f, fierce = 1.42f;
        /// <summary>Black and cold blue, and somebody else's sign over his.</summary>
        public bool nox;

        const float Flat = 58f, Slope = 70f;
        /// <summary>How far in front of the gate a ship is set down.</summary>
        public const float Pad = Siege.Ring + 54f;

        /// <summary>So many metres before its gate, and to the side.</summary>
        public Vector3 At(float ahead, float aside = 0f)
        {
            float a = turn * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            Vector3 up = way, n = Vector3.ProjectOnPlane(Vector3.up, up).normalized, e = Vector3.Cross(up, n);
            float north = ahead * c - aside * s, east = ahead * s + aside * c;
            return (up + n * (north / radius) + e * (east / radius)).normalized;
        }

        /// <summary>The ground of its world, level where it stands and where the ships come down.</summary>
        public float Raise(Vector3 p, float metres)
        {
            if (this == Janira) return Siege.Raise(p, metres);
            const float Out = Flat + 34f;
            float d = (p - way).sqrMagnitude, edge = (Out + Slope) / radius;
            if (d > edge * edge) return metres;
            float u = Mathf.Clamp01((Mathf.Sqrt(d) * radius - Out) / Slope);
            return Mathf.Lerp(ground, metres, u * u * (3f - 2f * u));
        }
        public bool Covers(Vector3 p) => (p - way).magnitude * radius < Flat + Slope + 40f;

        static Vector3 Turned(double latitude, double longitude)
        {
            var d = Terra.Direction(latitude, longitude);
            return new Vector3((float)d.x, (float)d.y, (float)d.z).normalized;
        }
        /// <summary>Which way somebody else lies from there, in degrees east of north.</summary>
        static float Towards(Vector3 way, Vector3 to)
        {
            Vector3 n = Vector3.ProjectOnPlane(Vector3.up, way).normalized, e = Vector3.Cross(way, n);
            return Mathf.Atan2(Vector3.Dot(to, e), Vector3.Dot(to, n)) * Mathf.Rad2Deg;
        }
        static Color C(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        static Olympus.Storey Look(string name, int rock, int floor, int vein, int lamp, int dark) => new Olympus.Storey
        {
            name = name, warden = "The generals", rock = C(rock), floor = C(floor), vein = C(vein), lamp = C(lamp), dark = C(dark), growth = C(0x5C2F86), gloss = 0.35f, light = 0.9f, lives = new string[0]
        };

        public static readonly Bastion Janira = new Bastion
        {
            id = "janira", world = Karribassa.World, name = Siege.Name, place = "Janira Prime  \u00b7  a kilometre from Karribassa", mark = "Terra Imperia\u2019s base", floor = Siege.Floor, way = Siege.Way, turn = Siege.Turn,
            radius = 7200f, ground = Karribassa.Level, look = Siege.Look, worn = new Color(0.38f, 0.33f, 0.38f), light = new Color(1f, 0.72f, 0.60f), rest = new Vector3(0.92f, 0.74f, 0.86f), from = new Vector3(34f, 205f, 0f), strong = 1.7f,
            level = Siege.Level, tough = Siege.Tough, fierce = Siege.Fierce
        };
        public static readonly Bastion Eris = new Bastion
        {
            id = "eris", world = "eris", name = "Alexia\u2019s base", place = "Eris  \u00b7  in sight of the Citadel el Erisconos", mark = "Alexia\u2019s base", floor = Siege.Floor + 1, way = Turned(30, 3), turn = Towards(Turned(30, 3), Erisconos.Way),
            radius = 2460f, ground = 8.6f, look = Look("The Usurper\u2019s Post", 0x3A3C50, 0x9AA0BC, 0xFF6FC4, 0xF2C8FF, 0x0C0A16), worn = new Color(0.52f, 0.52f, 0.62f), light = new Color(0.86f, 0.84f, 1f),
            rest = new Vector3(0.62f, 0.62f, 0.88f), from = new Vector3(30f, 150f, 0f), strong = 1.8f, level = 23, tough = 1.95f, fierce = 1.45f
        };
        public static readonly Bastion Mercury = new Bastion
        {
            id = "mercury", world = "mercury", name = "Hawthorne\u2019s base", place = "Mercury  \u00b7  his last stand", mark = "Hawthorne\u2019s base", floor = Siege.Floor + 2, way = Turned(36, -111), turn = Towards(Turned(36, -111), new Vector3(-0.82f, -0.06f, -0.56f)),
            radius = 2700f, ground = 0.2f, look = Look("The Last Command", 0x3A3430, 0x8A7A6C, 0xFF2A1C, 0xFFB882, 0x0A0705), worn = new Color(0.46f, 0.40f, 0.35f), light = new Color(1f, 0.86f, 0.68f),
            rest = new Vector3(0.70f, 0.56f, 0.46f), from = new Vector3(22f, 14f, 0f), strong = 2.6f, level = 25, tough = 2.05f, fierce = 1.5f
        };
        public static readonly Bastion Venus = new Bastion
        {
            id = "venus", world = "venus", name = "The base of Nox Imperia", place = "Venus  \u00b7  held by Silas Brennan", mark = "Nox Imperia", floor = Siege.Floor + 3, way = Turned(27, 93), turn = 40f, radius = 6900f, ground = 31.2f,
            look = Look("The Night Banner", 0x4A3420, 0xA87A40, 0x3AB8FF, 0xBFE4FF, 0x120C06), worn = new Color(0.56f, 0.42f, 0.25f), light = new Color(1f, 0.84f, 0.56f), rest = new Vector3(0.92f, 0.70f, 0.42f), from = new Vector3(40f, 160f, 0f), strong = 1.5f,
            level = 22, tough = 1.8f, nox = true
        };
        public static readonly Bastion[] All = { Janira, Eris, Mercury, Venus };

        /// <summary>The one that is a floor of its own (Cavern.cs), or null.</summary>
        public static Bastion Of(int floor) => Array.Find(All, b => b.floor == floor);
        /// <summary>The one on that world, or null.</summary>
        public static Bastion On(string world) => Array.Find(All, b => b.world == world);
    }
}
