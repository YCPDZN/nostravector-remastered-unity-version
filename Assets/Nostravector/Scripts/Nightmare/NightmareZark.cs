using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The nightmare of Chapter IV, once the ship is theirs again: Lord Zark on the throne of Carax, who has a few things to say and then gets up. "zarkthrone"
    /// is the place (BastionHall.cs draws it). Words and voice are the browser game's; there Thomas Hawthorne stands beside him, who is not to be seen yet.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string ZarkThrone = "zarkthrone";

        static readonly Mood Damned = new Mood
        {
            sky = new Color(0.190f, 0.070f, 0.060f), middle = new Color(0.125f, 0.046f, 0.044f), ground = new Color(0.060f, 0.022f, 0.020f),
            key = new Color(1f, 0.72f, 0.56f), rim = new Color(1f, 0.26f, 0.10f), other = new Color(1f, 0.16f, 0.08f), power = 0.95f, rims = 70f, high = 40f
        };

        static void Reigns(Transform root)
        {
            bool few = PhoneGraphics.Sparing;
            Sky(root, (0f, 0x120303), (0.5f, 0x6A1610), (0.53f, 0x54100E), (0.62f, 0x380A0C), (0.80f, 0x1C0508), (1f, 0x0C0205));
            Hole(root, new Vector3(6f, 31f, -88f), 15f, -18f);
            foreach (var f in BastionHall.Fires) Flicker.Begin(root, f + new Vector3(0f, 0.3f, 0f), new Color(1f, 0.38f, 0.12f), 9f, 13f, 0.22f);
            Flicker.Begin(root, BastionHall.Dais + new Vector3(0f, 2.2f, -1.9f), new Color(1f, 0.14f, 0.06f), 8f, 15f, 0.10f);
            Flicker.Begin(root, BastionHall.Dais + new Vector3(0f, 5.4f, 2.4f), new Color(1f, 0.52f, 0.36f), 9f, 7f, 0.04f);
            Motes.Begin(root, new Color(1f, 0.36f, 0.10f), few ? 90 : 300, "Embers").Drift(few ? 90 : 300, new Bounds(new Vector3(0f, 5f, -4f), new Vector3(26f, 11f, 24f)));
        }
    }

    public partial class NightmareDirector
    {
        /// <summary>Lord Zark on his throne, the first time they are at rest aboard the Jewel again.</summary>
        public const string Zark = "Zark";

        /// <summary>Lower than for a man, whose legs are as long as the model of the game was measured for.</summary>
        const float SatDown = 0.31f, Leg = 0.38f;

        /// <summary>The pose "throne": on a seat with their claws over the ends of its arms, until "stands" gets them up and off it, to x and z on the ground they are on. "risen" is that from the start.</summary>
        void Enthroned(Part p, float dt)
        {
            if (p.place.pose == "risen") { p.stood = 9f; p.standsX = p.place.x; p.standsZ = p.place.z; }
            else if (p.place.pose != "throne") return;
            var a = p.actor;
            float size = a.transform.localScale.y;
            if (p.stood >= 0f) p.stood += dt;
            float up = p.stood < 0f ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(p.stood / 1.9f)), sits = 1f - up, small = Mathf.Sin((Time.time + p.seed) * 1.1f);
            a.seated = sits;
            // Up first, and only then away from it
            var way = Vector3.Lerp(new Vector3(p.place.x, 0f, p.place.z), new Vector3(p.standsX, 0f, p.standsZ), Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((p.stood - 0.7f) / 1.7f)));
            a.ground = new Vector3(way.x, p.place.y - (Leg * size - SatDown) * sits, way.z);
            a.pace = p.stood > 0.8f && p.stood < 2.3f ? 0.9f : 0f;
            // One of the claws taps while he talks
            float taps = p.speaking ? Mathf.Max(0f, Mathf.Sin(Time.time * 5.1f)) * Mathf.Max(0f, Mathf.Sin(Time.time * 0.8f)) * 5f : 0f;
            a.leftArm = (new Vector3(-27f + small, 0f, -13f), new Vector3(-51f - taps, 0f, 0f), sits);
            a.rightArm = (new Vector3(-27f - small, 0f, 13f), new Vector3(-51f, 0f, 0f), sits);
            a.hunch += -5f * sits + (up > 0f && up < 1f ? 14f * Mathf.Sin(up * Mathf.PI) : 0f);
            a.headPitch += 7f * sits;
            if (up >= 1f && p.spreads) { p.spread = Mathf.MoveTowards(p.spread, 1f, dt / 1.2f); float k = Mathf.SmoothStep(0f, 1f, p.spread); a.leftArm = (new Vector3(-20f + 2f * small, 0f, -50f), new Vector3(-34f, 0f, -10f), k); a.rightArm = (new Vector3(-20f - 2f * small, 0f, 50f), new Vector3(-34f, 0f, 10f), k); a.headPitch -= 5f * k; }
        }

        /// <summary>"stands", to x and z; and "arms", when they open them.</summary>
        bool Stands_up(NightmareFile.Act act, Part one)
        {
            if (act.act == "arms") { one.spreads = true; return true; }
            if (act.act != "stands") return false;
            one.stood = 0f; one.standsX = act.x; one.standsZ = act.z;
            Sound(thud, 0.8f); Sound(smash, 0.25f);
            jolt = Mathf.Max(jolt, 0.35f);
            return true;
        }
    }
}
