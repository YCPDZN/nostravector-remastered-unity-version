using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    public enum Temper
    {
        /// <summary>Lives in herds and runs from whoever comes near.</summary>
        Shy,
        /// <summary>Lets people come close, looks at them, and walks off.</summary>
        Calm,
        /// <summary>Hunts the shy ones and keeps its distance from people.</summary>
        Hunter,
        /// <summary>Lives with people. Likes to be stroked.</summary>
        Tame
    }

    public enum Moves { Walks, Hops, Waddles, Crawls, Flies, Flutters, Swims, Leaps }

    /// <summary>What a patch of the Earth is like, for deciding what lives there.</summary>
    public struct Habitat
    {
        public double latitude, longitude;
        public string continent, region;
        public Soil soil;
        /// <summary>Water deep enough to swim in, or land with the sea close by.</summary>
        public bool sea, shore;
        public float Far => Mathf.Abs((float)latitude);
        public bool In(double la0, double la1, double lo0, double lo1) => latitude > la0 && latitude < la1 && longitude > lo0 && longitude < lo1;
    }

    public class Kind
    {
        public string id, name;
        public Temper temper = Temper.Shy;
        public Moves moves = Moves.Walks;
        public int least = 1, most = 1;
        /// <summary>Metres a second when it takes its time and when it does not.</summary>
        public float walk = 1f, run = 8f;
        /// <summary>How near people may come, and how thick it is for keeping apart.</summary>
        public float shy = 16f, room = 0.6f;
        /// <summary>For the gait: how long its legs are. For birds, how high they fly.</summary>
        public float leg = 0.6f, high = 0f;
        /// <summary>Animals of one herd differ in size by up to so much.</summary>
        public float varies = 0.12f;
        public Func<bool, Flesh> draw;
        /// <summary>How readily it lives somewhere. 0 for never.</summary>
        public Func<Habitat, float> lives;
    }

    /// <summary>
    /// The animals of the Earth and where they live. Most of them, and who hunts whom, come from the browser game; the others fill the
    /// places it had no animals for.
    /// </summary>
    public static class Fauna
    {
        static Color Hex(int rgb) => Mason.Hex(rgb);

        static Func<bool, Flesh> Quad(Beast b) => plain => Bodies.Quad(b, plain);
        static Func<bool, Flesh> Bird(Bodies.Bird b) => plain => Bodies.Feathered(b, plain);

        // What the country is like, 0 to 1.
        static float Grass(Habitat h) => h.sea ? 0f : Mathf.Clamp01(h.soil.green * 1.8f) * (1f - h.soil.snow);
        static float Desert(Habitat h) => h.sea ? 0f : Mathf.InverseLerp(0.45f, 0.8f, Mathf.Max(h.soil.dry, h.soil.sand)) * (1f - h.soil.snow);
        static float Snow(Habitat h) => h.sea ? 0f : h.soil.snow;
        static float High(Habitat h) => h.sea ? 0f : Mathf.InverseLerp(150f, 320f, h.soil.height);
        static float When(bool yes, float then) => yes ? then : 0f;

        /// <summary>Lives nowhere out in the world. It lives in kitchens, and it has been on NostraTube.</summary>
        public static readonly Kind Rat = new Kind
        {
            id = "rat", name = "Rat", walk = 0.35f, run = 1.6f, room = 0.1f, leg = 0.05f, varies = 0.25f,
            draw = Quad(new Beast
            {
                len = 0.21f, wide = 0.052f, deep = 0.058f, leg = 0.048f, shank = 0.007f, thigh = 1.3f, slope = -0.012f, neck = 0.045f, neckUp = 18f, neckWide = 0.85f, head = 0.095f, headWide = 0.030f, headDown = 16f, snout = 0.42f,
                tail = 0.24f, tailWide = 0.006f, tailDown = 14f, ears = 0.034f, earWide = 0.75f, earOut = 0.7f, paws = true, waist = 0.02f, fur = Hex(0x5E5148), dark = Hex(0x3E342E), belly = Hex(0x948679), points = Hex(0xC08C84)
            }),
            lives = _ => 0f
        };

        public static readonly Kind[] All =
        {
            // ---- Africa
            new Kind { id = "elephant", name = "Elephant", temper = Temper.Calm, least = 3, most = 5, walk = 1.2f, run = 6f, shy = 9f, room = 1.7f, leg = 1.5f, varies = 0.35f,
                draw = Quad(new Beast { len = 2.7f, wide = 0.80f, deep = 0.92f, leg = 1.45f, shank = 0.21f, thigh = 1.05f, neck = 0.45f, neckUp = 20f, neckWide = 0.8f, head = 0.95f, headWide = 0.42f, headDown = 48f, snout = 0.52f, tail = 1.1f, tailWide = 0.05f, tailDown = 84f, ears = 1.0f, earWide = 0.55f, earOut = 0.92f, waist = 0f, trunk = true, tuft = true, fur = Hex(0x77716B), dark = Hex(0x5B5650), belly = Hex(0x6E6862), points = Hex(0x3A3632) }),
                lives = h => When(h.continent == "Africa" && h.latitude < 14, 0.9f * Mathf.Max(Grass(h), 0.4f)) + When(h.In(5, 28, 73, 108), 0.35f * Grass(h)) },
            new Kind { id = "giraffe", name = "Giraffe", least = 2, most = 4, walk = 1.5f, run = 9f, shy = 15f, room = 1.1f, leg = 1.9f, varies = 0.2f,
                draw = Quad(new Beast { len = 1.65f, wide = 0.36f, deep = 0.46f, leg = 1.9f, shank = 0.075f, neck = 2.05f, neckUp = 64f, neckWide = 0.62f, head = 0.62f, headWide = 0.15f, headDown = 32f, snout = 0.55f, slope = 0.55f, tail = 0.9f, tailWide = 0.03f, tailDown = 84f, tuft = true, ears = 0.2f, earOut = 0.85f, horns = "giraffe", horn = 0.17f, coat = "patches", fur = Hex(0xE8D6AE), dark = Hex(0xA8662E), belly = Hex(0xEADFC4), mane = Hex(0x8A5528), maneSize = 0.035f }),
                lives = h => When(h.continent == "Africa" && h.latitude < 12 && h.latitude > -26, 0.8f * Grass(h) + 0.2f) },
            new Kind { id = "zebra", name = "Zebra", least = 5, most = 8, walk = 1.3f, run = 12f, shy = 18f, room = 0.8f, leg = 0.8f,
                draw = Quad(new Beast { len = 1.45f, wide = 0.29f, deep = 0.35f, leg = 0.78f, shank = 0.05f, neck = 0.62f, neckUp = 46f, neckWide = 0.62f, head = 0.50f, headWide = 0.12f, headDown = 38f, snout = 0.6f, tail = 0.6f, tailWide = 0.03f, tailDown = 82f, tuft = true, ears = 0.16f, earOut = 0.25f, coat = "zebra", fur = Hex(0xECE8DE), dark = Hex(0x1B1A1C), belly = Hex(0xEDE9E0), mane = Hex(0x26242A), maneSize = 0.16f }),
                lives = h => When(h.continent == "Africa" && h.latitude < 13 && h.latitude > -34, 1.1f * Grass(h) + 0.25f) },
            new Kind { id = "gazelle", name = "Gazelle", least = 6, most = 9, walk = 1.3f, run = 13f, shy = 19f, room = 0.5f, leg = 0.55f,
                draw = Quad(new Beast { len = 0.88f, wide = 0.145f, deep = 0.19f, leg = 0.56f, shank = 0.019f, neck = 0.40f, neckUp = 58f, neckWide = 0.52f, head = 0.24f, headWide = 0.058f, headDown = 26f, tail = 0.17f, tailWide = 0.018f, tailDown = 70f, bushy = true, ears = 0.12f, earOut = 0.45f, horns = "antelope", horn = 0.32f, fur = Hex(0xC48A4E), dark = Hex(0x5A3A22), belly = Hex(0xF2ECE0) }),
                lives = h => When(h.continent == "Africa", 1.0f * Grass(h) + 0.35f * Desert(h)) + When(h.region == "The Gobi" || h.region == "The Arabian Desert", 0.6f) },
            new Kind { id = "buffalo", name = "Cape buffalo", temper = Temper.Calm, least = 3, most = 6, walk = 1.1f, run = 8f, shy = 8f, room = 1.2f, leg = 0.75f,
                draw = Quad(new Beast { len = 1.95f, wide = 0.45f, deep = 0.52f, leg = 0.74f, shank = 0.085f, neck = 0.42f, neckUp = 14f, neckWide = 0.75f, head = 0.56f, headWide = 0.20f, headDown = 40f, snout = 0.72f, tail = 0.75f, tailWide = 0.03f, tailDown = 84f, tuft = true, ears = 0.26f, earOut = 0.95f, horns = "cow", horn = 0.62f, fur = Hex(0x35302D), dark = Hex(0x1C1918), belly = Hex(0x2A2624) }),
                lives = h => When(h.continent == "Africa" && h.latitude < 13, 0.7f * Grass(h) + 0.1f) },
            new Kind { id = "lion", name = "Lion", temper = Temper.Hunter, least = 2, most = 4, walk = 1.1f, run = 10f, shy = 11f, room = 0.9f, leg = 0.62f,
                draw = Quad(new Beast { len = 1.45f, wide = 0.255f, deep = 0.31f, leg = 0.62f, shank = 0.062f, thigh = 1.15f, neck = 0.36f, neckUp = 30f, neckWide = 0.72f, head = 0.38f, headWide = 0.145f, headDown = 16f, snout = 0.62f, tail = 0.85f, tailWide = 0.028f, tailDown = 58f, tuft = true, ears = 0.10f, earWide = 0.5f, earOut = 0.6f, paws = true, waist = 0.18f, fur = Hex(0xC8954F), dark = Hex(0x8A6030), belly = Hex(0xE0C08C), mane = Hex(0x6A3E1A), maneSize = 1f }),
                lives = h => When(h.continent == "Africa" && h.latitude < 14, 0.55f) },
            new Kind { id = "hyena", name = "Spotted hyena", temper = Temper.Hunter, least = 3, most = 4, walk = 1.3f, run = 9f, shy = 10f, room = 0.6f, leg = 0.52f,
                draw = Quad(new Beast { len = 1.0f, wide = 0.19f, deep = 0.235f, leg = 0.54f, shank = 0.042f, slope = 0.20f, neck = 0.38f, neckUp = 34f, neckWide = 0.72f, head = 0.33f, headWide = 0.11f, headDown = 20f, snout = 0.66f, tail = 0.32f, tailWide = 0.03f, tailDown = 72f, bushy = true, ears = 0.12f, earWide = 0.5f, earOut = 0.35f, paws = true, coat = "spots", fur = Hex(0xA88E68), dark = Hex(0x4A3A2A), belly = Hex(0xB8A582), mane = Hex(0x7A6244), maneSize = 0.12f }),
                lives = h => When(h.continent == "Africa" && h.latitude < 16, 0.45f) },
            new Kind { id = "fennec", name = "Fennec fox", least = 1, most = 3, walk = 1.1f, run = 8f, shy = 14f, room = 0.3f, leg = 0.18f,
                draw = Quad(new Beast { len = 0.36f, wide = 0.068f, deep = 0.080f, leg = 0.17f, shank = 0.013f, neck = 0.12f, neckUp = 44f, neckWide = 0.75f, head = 0.13f, headWide = 0.045f, headDown = 14f, snout = 0.42f, tail = 0.24f, tailWide = 0.026f, tailDown = 32f, bushy = true, ears = 0.15f, earWide = 0.42f, earOut = 0.40f, paws = true, fur = Hex(0xE6CFA0), dark = Hex(0xB89A68), belly = Hex(0xF6EEDC) }),
                lives = h => When(h.region == "The Sahara" || h.region == "The Arabian Desert", 0.7f) },
            new Kind { id = "dromedary", name = "Dromedary", temper = Temper.Calm, least = 3, most = 6, walk = 1.2f, run = 9f, shy = 5f, room = 1.1f, leg = 1.2f, varies = 0.18f, draw = Quad(Camel(1)),
                lives = h => When(h.region == "The Sahara" || h.region == "The Arabian Desert" || h.region == "The Outback", 1.0f) + When(h.continent == "Africa" && h.latitude > 10, 0.5f * Desert(h)) },

            // ---- Europe and the north
            new Kind { id = "deer", name = "Red deer", least = 4, most = 7, walk = 1.2f, run = 12f, shy = 20f, room = 0.7f, leg = 0.75f, varies = 0.2f,
                draw = Quad(new Beast { len = 1.25f, wide = 0.21f, deep = 0.27f, leg = 0.76f, shank = 0.030f, neck = 0.56f, neckUp = 52f, neckWide = 0.62f, head = 0.36f, headWide = 0.085f, headDown = 26f, tail = 0.14f, tailWide = 0.03f, tailDown = 74f, bushy = true, ears = 0.18f, earOut = 0.6f, horns = "deer", horn = 0.68f, fur = Hex(0x9A5E36), dark = Hex(0x6A4226), belly = Hex(0xD8C0A0) }),
                lives = h => When(h.Far < 66 && h.Far > 24 && (h.continent == "Europe" || h.continent == "Asia" || h.continent == "North America"), 0.9f * Grass(h)) },
            new Kind { id = "boar", name = "Wild boar", temper = Temper.Calm, least = 3, most = 5, walk = 1.1f, run = 9f, shy = 9f, room = 0.6f, leg = 0.38f, varies = 0.3f,
                draw = Quad(new Beast { len = 1.05f, wide = 0.20f, deep = 0.265f, leg = 0.40f, shank = 0.030f, slope = 0.08f, neck = 0.24f, neckUp = 4f, neckWide = 0.92f, head = 0.44f, headWide = 0.125f, headDown = 26f, snout = 0.45f, tail = 0.24f, tailWide = 0.012f, tailDown = 70f, tuft = true, ears = 0.13f, earOut = 0.3f, fur = Hex(0x4E3E33), dark = Hex(0x2E241E), belly = Hex(0x44372E), mane = Hex(0x2C221C), maneSize = 0.30f }),
                lives = h => When(h.Far < 58 && (h.continent == "Europe" || h.continent == "Asia"), 0.5f * Grass(h)) },
            new Kind { id = "fox", name = "Red fox", least = 1, most = 2, walk = 1.2f, run = 9f, shy = 16f, room = 0.35f, leg = 0.32f, draw = Quad(Fox(0xB8602A, 0x2A1E18, 0xF0E8DC)),
                lives = h => When(h.latitude > 28 && h.latitude < 64, 0.4f * Grass(h)) },
            new Kind { id = "arcticfox", name = "Arctic fox", least = 1, most = 2, walk = 1.2f, run = 9f, shy = 14f, room = 0.35f, leg = 0.28f, draw = Quad(Fox(0xEEF0F2, 0xC8CED6, 0xF6F6F4)),
                lives = h => When(h.latitude > 62, 0.8f * Snow(h)) },
            new Kind { id = "hare", name = "Hare", moves = Moves.Hops, least = 1, most = 4, walk = 1.4f, run = 11f, shy = 13f, room = 0.25f, leg = 0.2f,
                draw = Quad(new Beast { len = 0.34f, wide = 0.075f, deep = 0.10f, leg = 0.13f, shank = 0.014f, thigh = 1.4f, slope = -0.05f, neck = 0.08f, neckUp = 48f, neckWide = 0.8f, head = 0.13f, headWide = 0.042f, headDown = 22f, snout = 0.6f, tail = 0.05f, tailWide = 0.022f, tailDown = 0f, bushy = true, ears = 0.17f, earWide = 0.18f, earOut = 0.12f, paws = true, fur = Hex(0x9A8262), dark = Hex(0x6A563E), belly = Hex(0xE8DECC), points = Hex(0xE8DECC) }),
                lives = h => When(h.latitude > 30 && h.latitude < 72, 0.45f * Grass(h)) + When(h.continent == "Africa", 0.12f * Grass(h)) },
            new Kind { id = "wolf", name = "Grey wolf", temper = Temper.Hunter, least = 3, most = 5, walk = 1.4f, run = 10f, shy = 15f, room = 0.6f, leg = 0.55f, draw = Quad(Dog(0x7C7A74, 0x4E4C4A, 0xC8C4BC, 1f, true)),
                lives = h => When(h.latitude > 34 && h.latitude < 74, 0.4f) },
            new Kind { id = "bear", name = "Brown bear", temper = Temper.Hunter, least = 1, most = 2, walk = 1.1f, run = 9f, shy = 11f, room = 1.0f, leg = 0.6f, varies = 0.3f, draw = Quad(Bear(0x5E4028, 0x3E2A1A, 0x4A3422)),
                lives = h => When(h.latitude > 42 && h.latitude < 70 && (h.continent == "Europe" || h.continent == "Asia"), 0.35f * Mathf.Max(Grass(h), 0.4f)) },
            new Kind { id = "ibex", name = "Ibex", least = 3, most = 6, walk = 1.0f, run = 9f, shy = 15f, room = 0.6f, leg = 0.55f,
                draw = Quad(Goat(0x8A6E50, 0x4A3828, 0xC8B698, 0.62f, "goat")), lives = h => When(h.region == "The Alps", 1.4f) + When(h.continent == "Europe" || h.region == "The Himalayas" || h.region == "The Gobi", 0.5f * High(h)) },
            new Kind { id = "cow", name = "Cow", temper = Temper.Calm, least = 4, most = 7, walk = 0.8f, run = 5f, shy = 3f, room = 1.1f, leg = 0.72f, draw = Quad(Cow()),
                lives = h => When(h.continent == "Europe", 0.45f * Grass(h) * (1f - High(h))) + When(h.In(6, 30, 68, 90), 0.4f * Grass(h)) + When(h.In(-45, -20, -66, -44), 0.7f * Grass(h)) },
            new Kind { id = "reindeer", name = "Reindeer", least = 5, most = 9, walk = 1.2f, run = 11f, shy = 14f, room = 0.7f, leg = 0.65f, varies = 0.18f,
                draw = Quad(new Beast { len = 1.25f, wide = 0.24f, deep = 0.30f, leg = 0.64f, shank = 0.036f, neck = 0.50f, neckUp = 26f, neckWide = 0.74f, head = 0.38f, headWide = 0.10f, headDown = 26f, snout = 0.7f, tail = 0.14f, tailWide = 0.03f, tailDown = 70f, bushy = true, ears = 0.13f, earOut = 0.7f, horns = "deer", horn = 0.78f, coat = "legs", fur = Hex(0x8A7A68), dark = Hex(0x4E4238), belly = Hex(0xD8D2C6), mane = Hex(0xE4DED0), maneSize = 0.18f }),
                lives = h => When(h.latitude > 58, 1.1f * Mathf.Max(Snow(h), Grass(h))) },
            new Kind { id = "polarbear", name = "Polar bear", temper = Temper.Hunter, least = 1, most = 2, walk = 1.2f, run = 9f, shy = 12f, room = 1.1f, leg = 0.66f, varies = 0.35f, draw = Quad(Bear(0xF0ECDC, 0xD8D0B8, 0xE8E2D0)),
                lives = h => When(h.latitude > 68, 0.6f * Snow(h)) },
            new Kind { id = "walrus", name = "Walrus", temper = Temper.Calm, moves = Moves.Crawls, least = 3, most = 6, walk = 0.5f, run = 1.8f, shy = 5f, room = 1.2f, varies = 0.25f, draw = plain => Bodies.Seal(3.1f, 0.62f, Hex(0x8E6A52), Hex(0x9E7C64), true, plain),
                lives = h => When(h.latitude > 64 && h.shore, 2f) },
            new Kind { id = "seal", name = "Seal", temper = Temper.Calm, moves = Moves.Crawls, least = 3, most = 7, walk = 0.6f, run = 2.4f, shy = 6f, room = 0.8f, varies = 0.25f, draw = plain => Bodies.Seal(2.1f, 0.36f, Hex(0x767C84), Hex(0xB9C0C8), false, plain),
                lives = h => When(h.Far > 48 && h.shore, 1.5f) },

            // ---- Asia
            new Kind { id = "tiger", name = "Tiger", temper = Temper.Hunter, least = 1, most = 2, walk = 1.1f, run = 11f, shy = 12f, room = 0.9f, leg = 0.62f, draw = Quad(Cat(0xD8822E, 0x1A1410, 0xF2E8D8, "stripes", 1f)),
                lives = h => When(h.In(8, 32, 70, 108) || h.In(43, 52, 126, 140), 0.45f * Mathf.Max(Grass(h), 0.25f)) },
            new Kind { id = "snowleopard", name = "Snow leopard", temper = Temper.Hunter, least = 1, most = 1, walk = 1.1f, run = 10f, shy = 14f, room = 0.6f, leg = 0.45f, draw = Quad(Cat(0xC9C5BA, 0x5A5650, 0xF0EEE8, "rosettes", 0.72f, 1.35f)),
                lives = h => When(h.region == "The Himalayas" || h.continent == "Asia" && h.latitude > 28 && h.latitude < 50, 0.8f * High(h)) },
            new Kind { id = "yak", name = "Yak", temper = Temper.Calm, least = 3, most = 6, walk = 0.8f, run = 6f, shy = 5f, room = 1.2f, leg = 0.55f,
                draw = Quad(new Beast { len = 1.85f, wide = 0.44f, deep = 0.58f, leg = 0.52f, shank = 0.080f, neck = 0.36f, neckUp = 6f, neckWide = 0.8f, head = 0.50f, headWide = 0.17f, headDown = 44f, snout = 0.68f, hump = 0.16f, humpAt = 0.78f, tail = 0.75f, tailWide = 0.075f, tailDown = 84f, bushy = true, ears = 0.17f, earOut = 0.95f, horns = "cow", horn = 0.48f, waist = 0f, fur = Hex(0x342B26), dark = Hex(0x1A1614), belly = Hex(0x2A2420) }),
                lives = h => When(h.region == "The Himalayas" || h.In(28, 40, 76, 103), 1.5f * Mathf.Max(High(h), 0.4f)) },
            new Kind { id = "bactrian", name = "Bactrian camel", temper = Temper.Calm, least = 3, most = 6, walk = 1.1f, run = 8f, shy = 5f, room = 1.1f, leg = 1.1f, varies = 0.18f, draw = Quad(Camel(2)),
                lives = h => When(h.region == "The Gobi", 1.6f) + When(h.In(36, 48, 60, 115), 0.7f * Desert(h)) },
            new Kind { id = "wildhorse", name = "Wild horse", least = 4, most = 8, walk = 1.4f, run = 14f, shy = 17f, room = 0.9f, leg = 0.85f, draw = Quad(Horse(0xA87C50, 0x3A281C, 0xD8C0A0)),
                lives = h => When(h.region == "The Gobi" || h.In(42, 52, 85, 118), 1.0f) + When(h.region == "The Great Plains" || h.region == "The Outback", 0.5f) },
            new Kind { id = "panda", name = "Giant panda", temper = Temper.Calm, least = 1, most = 3, walk = 0.7f, run = 4f, shy = 4f, room = 0.8f, leg = 0.42f, varies = 0.35f,
                draw = Quad(new Beast { len = 1.05f, wide = 0.31f, deep = 0.36f, leg = 0.40f, shank = 0.085f, thigh = 1.15f, neck = 0.22f, neckUp = 20f, neckWide = 0.92f, head = 0.36f, headWide = 0.18f, headDown = 22f, snout = 0.48f, tail = 0.10f, tailWide = 0.05f, tailDown = 40f, ears = 0.12f, earWide = 0.6f, earOut = 0.6f, paws = true, waist = 0f, coat = "panda", fur = Hex(0xF0EDE4), dark = Hex(0x17171A), belly = Hex(0xE8E4DA) }),
                lives = h => When(h.In(26, 36, 99, 111), 1.4f * Mathf.Max(Grass(h), 0.4f)) },

            // ---- North America
            new Kind { id = "bison", name = "Bison", temper = Temper.Calm, least = 5, most = 9, walk = 0.9f, run = 11f, shy = 9f, room = 1.4f, leg = 0.7f, varies = 0.25f,
                draw = Quad(new Beast { len = 2.05f, wide = 0.44f, deep = 0.50f, leg = 0.70f, shank = 0.075f, slope = 0.22f, hump = 0.42f, humpAt = 0.78f, humpLong = 0.24f, neck = 0.36f, neckUp = -12f, neckWide = 0.95f, head = 0.56f, headWide = 0.23f, headDown = 52f, snout = 0.62f, tail = 0.5f, tailWide = 0.028f, tailDown = 82f, tuft = true, ears = 0.16f, earOut = 0.95f, horns = "cow", horn = 0.34f, waist = 0.2f, coat = "plain", fur = Hex(0x5A4030), dark = Hex(0x2E2016), belly = Hex(0x3A2A1E), mane = Hex(0x2A1A10), maneSize = 0.95f }),
                lives = h => When(h.region == "The Great Plains", 2f) + When(h.continent == "North America" && h.latitude > 32 && h.latitude < 60, 0.7f * Grass(h) * (1f - High(h) * 0.6f)) },
            new Kind { id = "grizzly", name = "Grizzly bear", temper = Temper.Hunter, least = 1, most = 3, walk = 1.1f, run = 9f, shy = 12f, room = 1.1f, leg = 0.6f, varies = 0.4f, draw = Quad(Bear(0x7E5E3C, 0x5A4228, 0x5E4428)),
                lives = h => When(h.region == "The Rocky Mountains", 1.0f) + When(h.continent == "North America" && h.latitude > 50, 0.45f) },
            new Kind { id = "bighorn", name = "Bighorn sheep", least = 4, most = 7, walk = 1.0f, run = 9f, shy = 14f, room = 0.7f, leg = 0.5f, draw = Quad(Goat(0x9A7A58, 0x5A4430, 0xEDE6D8, 0.34f, "ram")),
                lives = h => When(h.region == "The Rocky Mountains", 1.4f) },
            new Kind { id = "moose", name = "Moose", temper = Temper.Calm, least = 1, most = 2, walk = 1.2f, run = 9f, shy = 11f, room = 1.1f, leg = 1.1f, varies = 0.25f,
                draw = Quad(new Beast { len = 1.85f, wide = 0.34f, deep = 0.44f, leg = 1.12f, shank = 0.052f, slope = 0.14f, hump = 0.14f, humpAt = 0.86f, neck = 0.55f, neckUp = 24f, neckWide = 0.72f, head = 0.66f, headWide = 0.145f, headDown = 36f, snout = 0.92f, tail = 0.12f, tailWide = 0.04f, tailDown = 70f, ears = 0.22f, earOut = 0.5f, horns = "moose", horn = 0.72f, coat = "legs", fur = Hex(0x4C392C), dark = Hex(0x9A8E80), belly = Hex(0x3A2C22) }),
                lives = h => When(h.latitude > (h.continent == "Europe" ? 56 : 46) && h.latitude < 68 && h.continent != "Asia", 0.5f * Mathf.Max(Grass(h), 0.3f)) },
            new Kind { id = "coyote", name = "Coyote", temper = Temper.Hunter, least = 2, most = 4, walk = 1.3f, run = 10f, shy = 13f, room = 0.45f, leg = 0.45f, draw = Quad(Dog(0xA08A6A, 0x5E4C3A, 0xD8CCB4, 0.78f, true)),
                lives = h => When(h.continent == "North America" && h.latitude < 52 && h.latitude > 16, 0.45f) },

            // ---- South America
            new Kind { id = "llama", name = "Llama", temper = Temper.Calm, least = 4, most = 7, walk = 1.0f, run = 8f, shy = 4f, room = 0.7f, leg = 0.65f, varies = 0.18f, draw = Quad(Llama()),
                lives = h => When(h.region == "The Andes", 1.8f) },
            new Kind { id = "capybara", name = "Capybara", temper = Temper.Calm, least = 4, most = 8, walk = 0.8f, run = 6f, shy = 4f, room = 0.6f, leg = 0.25f, varies = 0.35f,
                draw = Quad(new Beast { len = 0.95f, wide = 0.21f, deep = 0.235f, leg = 0.25f, shank = 0.036f, thigh = 1.15f, neck = 0.18f, neckUp = 16f, neckWide = 0.9f, head = 0.32f, headWide = 0.105f, headDown = 6f, snout = 0.92f, tail = 0.03f, tailWide = 0.03f, tailDown = 20f, ears = 0.06f, earWide = 0.55f, earOut = 0.4f, waist = 0f, fur = Hex(0x8E6C46), dark = Hex(0x5E4830), belly = Hex(0x9A7C56) }),
                lives = h => When(h.continent == "South America" && h.latitude > -34, 1.0f * Grass(h) * (1f - High(h))) },
            new Kind { id = "tapir", name = "Tapir", temper = Temper.Calm, least = 1, most = 2, walk = 0.9f, run = 7f, shy = 8f, room = 0.9f, leg = 0.45f,
                draw = Quad(new Beast { len = 1.45f, wide = 0.30f, deep = 0.35f, leg = 0.46f, shank = 0.055f, neck = 0.34f, neckUp = 22f, neckWide = 0.85f, head = 0.50f, headWide = 0.14f, headDown = 28f, snout = 0.40f, tail = 0.06f, tailWide = 0.03f, tailDown = 60f, ears = 0.11f, earWide = 0.5f, earOut = 0.35f, waist = 0f, fur = Hex(0x3C3430), dark = Hex(0x1E1C1A), belly = Hex(0x6A625C) }),
                lives = h => When(h.region == "The Amazon", 0.7f) },
            new Kind { id = "jaguar", name = "Jaguar", temper = Temper.Hunter, least = 1, most = 1, walk = 1.1f, run = 10f, shy = 12f, room = 0.8f, leg = 0.5f, draw = Quad(Cat(0xD8A040, 0x2A1E10, 0xF0E0C0, "rosettes", 0.86f)),
                lives = h => When(h.continent == "South America" && h.latitude > -28 || h.In(8, 22, -100, -78), 0.4f * Grass(h)) },
            new Kind { id = "caiman", name = "Crocodile", temper = Temper.Hunter, moves = Moves.Crawls, least = 1, most = 3, walk = 0.5f, run = 4.5f, shy = 6f, room = 1.0f, leg = 0.22f, varies = 0.35f,
                draw = Quad(new Beast { len = 1.5f, wide = 0.25f, deep = 0.165f, leg = 0.20f, shank = 0.045f, neck = 0.32f, neckUp = 0f, neckWide = 0.85f, head = 0.66f, headWide = 0.15f, headDown = 2f, snout = 0.52f, tail = 1.75f, tailWide = 0.17f, tailDown = 6f, sprawls = true, ears = 0.02f, waist = 0f, coat = "spots", fur = Hex(0x566440), dark = Hex(0x2E3622), belly = Hex(0xC4BC94), points = Hex(0x3A4430) }),
                lives = h => When(h.Far < 26 && h.shore, 0.5f) + When(h.region == "The Amazon", 0.3f) },

            // ---- Australia
            new Kind { id = "kangaroo", name = "Kangaroo", moves = Moves.Hops, least = 4, most = 8, walk = 1.4f, run = 13f, shy = 15f, room = 0.6f, leg = 0.8f, varies = 0.25f, draw = plain => Bodies.Kangaroo(Hex(0xA8623A), Hex(0xE2CDB4), plain),
                lives = h => When(h.continent == "Australia", 1.4f) },
            new Kind { id = "dingo", name = "Dingo", temper = Temper.Hunter, least = 2, most = 4, walk = 1.3f, run = 10f, shy = 11f, room = 0.5f, leg = 0.5f, draw = Quad(Dog(0xD89A52, 0xA8703A, 0xF0E0C8, 0.85f, false)),
                lives = h => When(h.continent == "Australia", 0.5f) },
            new Kind { id = "emu", name = "Emu", least = 2, most = 5, walk = 1.3f, run = 12f, shy = 12f, room = 0.6f, leg = 0.8f, draw = Bird(new Bodies.Bird { len = 0.95f, girth = 0.27f, leg = 0.82f, neck = 0.62f, head = 0.075f, beak = 0.11f, wing = 0.26f, chord = 0.2f, tail = 0.28f, tailWide = 0.18f, tall = true, back = Hex(0x5E5040), belly = Hex(0x6E5E4C), wings = Hex(0x54473A), tips = Hex(0x4A3E32), crown = Hex(0x3C4650), bill = Hex(0x3A3A3E), feet = Hex(0x6A6258) }),
                lives = h => When(h.continent == "Australia", 0.9f) },
            new Kind { id = "ostrich", name = "Ostrich", least = 2, most = 5, walk = 1.4f, run = 15f, shy = 15f, room = 0.8f, leg = 1.1f, draw = Bird(new Bodies.Bird { len = 1.15f, girth = 0.33f, leg = 1.15f, neck = 0.95f, head = 0.085f, beak = 0.12f, wing = 0.55f, chord = 0.42f, tail = 0.34f, tailWide = 0.22f, tall = true, back = Hex(0x1E1C1E), belly = Hex(0x26242A), wings = Hex(0x1E1C1E), tips = Hex(0xF0EEE8), crown = Hex(0xC8A08C), bill = Hex(0xC09070), feet = Hex(0xC09A86) }),
                lives = h => When(h.continent == "Africa" && h.latitude < 20, 0.5f * Grass(h) + 0.3f * Desert(h)) },
            new Kind { id = "flamingo", name = "Flamingo", least = 7, most = 12, walk = 0.6f, run = 5f, shy = 12f, room = 0.4f, leg = 0.7f, draw = Bird(new Bodies.Bird { len = 0.46f, girth = 0.13f, leg = 0.70f, neck = 0.56f, head = 0.052f, beak = 0.11f, wing = 0.34f, chord = 0.2f, tail = 0.10f, tailWide = 0.08f, tall = true, hooked = true, back = Hex(0xF2A0A8), belly = Hex(0xF6B8BC), wings = Hex(0xEE8A96), tips = Hex(0xD8606E), crown = Hex(0xF6B4B8), bill = Hex(0x2A2628), feet = Hex(0xE88C94) }),
                lives = h => When(h.Far < 34 && h.shore, 0.8f) },

            // ---- Antarctica
            new Kind { id = "penguin", name = "Emperor penguin", temper = Temper.Calm, moves = Moves.Waddles, least = 6, most = 12, walk = 0.55f, run = 1.6f, shy = 2.4f, room = 0.45f, leg = 0.1f, draw = Bodies.Penguin,
                lives = h => When(h.latitude < -60, h.shore ? 3f : 0.55f * Mathf.InverseLerp(260f, 60f, h.soil.height)) + When(h.latitude < -45 && h.shore, 1f) },
            new Kind { id = "elephantseal", name = "Elephant seal", temper = Temper.Calm, moves = Moves.Crawls, least = 2, most = 4, walk = 0.5f, run = 2f, shy = 6f, room = 1.5f, varies = 0.35f, draw = plain => Bodies.Seal(3.7f, 0.70f, Hex(0x6E5A4C), Hex(0x84705F), false, plain),
                lives = h => When(h.latitude < -45 && h.shore, 1.2f) },

            // ---- with people
            new Kind { id = "dog", name = "Dog", temper = Temper.Tame, least = 1, most = 2, walk = 1.3f, run = 6f, shy = 0f, room = 0.4f, leg = 0.42f, varies = 0.3f, draw = Quad(Dog(0xC08A50, 0x6A4628, 0xF2E8D8, 0.68f, false)) },
            new Kind { id = "husky", name = "Husky", temper = Temper.Tame, least = 2, most = 4, walk = 1.3f, run = 7f, shy = 0f, room = 0.45f, leg = 0.45f, varies = 0.12f, draw = Quad(Dog(0x5A626E, 0x2E333C, 0xF4F4F2, 0.78f, true)) },
            new Kind { id = "cat", name = "Cat", temper = Temper.Tame, least = 1, most = 2, walk = 0.9f, run = 6f, shy = 0f, room = 0.3f, leg = 0.2f, varies = 0.15f, draw = Quad(House(0xD08A48, 0x8A5226, 0xF6EEE2)) },
            new Kind { id = "blackcat", name = "Cat", temper = Temper.Tame, least = 1, most = 1, walk = 0.9f, run = 6f, shy = 0f, room = 0.3f, leg = 0.2f, varies = 0.15f, draw = Quad(House(0x26262A, 0x16161A, 0x2E2E34)) },
            new Kind { id = "horse", name = "Horse", temper = Temper.Tame, least = 2, most = 4, walk = 1.2f, run = 10f, shy = 0f, room = 0.9f, leg = 0.9f, draw = Quad(Horse(0x6E4A2E, 0x241812, 0x7A5638)) },
            new Kind { id = "goat", name = "Goat", temper = Temper.Tame, least = 2, most = 4, walk = 0.9f, run = 6f, shy = 0f, room = 0.5f, leg = 0.42f, varies = 0.25f, draw = Quad(Goat(0xE8E0D0, 0x7A5C40, 0xF2ECE0, 0.24f, "goat", 0.72f)) },

            // ---- in the air
            new Kind { id = "pigeon", name = "Pigeon", moves = Moves.Flutters, least = 7, most = 13, walk = 0.7f, run = 8f, shy = 3.2f, room = 0.2f, leg = 0.05f, high = 9f, draw = Bird(new Bodies.Bird { len = 0.26f, girth = 0.062f, leg = 0.06f, wing = 0.30f, chord = 0.12f, tail = 0.10f, tailWide = 0.045f, neck = 0.035f, head = 0.026f, beak = 0.022f, back = Hex(0x8A93A2), belly = Hex(0x9AA2B0), wings = Hex(0xA4ACB8), tips = Hex(0x4A505C), crown = Hex(0x4E6470), bill = Hex(0x3A3438), feet = Hex(0xC85A4E) }) },
            new Kind { id = "gull", name = "Gull", moves = Moves.Flutters, least = 4, most = 9, walk = 0.8f, run = 9f, shy = 6f, room = 0.3f, leg = 0.09f, high = 14f, draw = Bird(new Bodies.Bird { len = 0.40f, girth = 0.080f, leg = 0.10f, wing = 0.62f, chord = 0.15f, tail = 0.13f, tailWide = 0.06f, neck = 0.05f, head = 0.040f, beak = 0.05f, back = Hex(0xC4CAD2), belly = Hex(0xF6F6F4), wings = Hex(0xBCC4CE), tips = Hex(0x22242A), crown = Hex(0xF6F6F4), bill = Hex(0xE8B030), feet = Hex(0xE0A070) }),
                lives = h => When(h.Far < 62 && h.shore, 1.6f) },
            new Kind { id = "skua", name = "South polar skua", moves = Moves.Flutters, least = 2, most = 4, walk = 0.8f, run = 9f, shy = 6f, room = 0.3f, leg = 0.09f, high = 16f, draw = Bird(new Bodies.Bird { len = 0.46f, girth = 0.092f, leg = 0.10f, wing = 0.66f, chord = 0.19f, tail = 0.13f, tailWide = 0.07f, neck = 0.05f, head = 0.045f, beak = 0.055f, hooked = true, back = Hex(0x5A4836), belly = Hex(0x8A7660), wings = Hex(0x4E3E30), tips = Hex(0x2E241C), crown = Hex(0x7A6650), bill = Hex(0x201C1A), feet = Hex(0x201C1A) }),
                lives = h => When(h.latitude < -60, h.shore ? 1.6f : 0.35f * Mathf.InverseLerp(220f, 40f, h.soil.height)) },
            new Kind { id = "eagle", name = "Bald eagle", moves = Moves.Flies, least = 1, most = 2, walk = 9f, run = 14f, high = 34f, draw = Bird(Raptor(0x4A3424, 0x2A1E14, 0xF4F2EC, 1f)), lives = h => When(h.continent == "North America" && h.latitude > 25, 0.45f) },
            new Kind { id = "goldeneagle", name = "Golden eagle", moves = Moves.Flies, least = 1, most = 2, walk = 9f, run = 14f, high = 38f, draw = Bird(Raptor(0x5E4228, 0x3A2818, 0xA87C44, 1f)), lives = h => When(h.latitude > 30 && (h.continent == "Europe" || h.continent == "Asia"), 0.2f + 0.5f * High(h)) },
            new Kind { id = "vulture", name = "Vulture", moves = Moves.Flies, least = 3, most = 6, walk = 8f, run = 12f, high = 44f, draw = Bird(Raptor(0x54463A, 0x2A2420, 0xD8C8B4, 1.15f)), lives = h => When(h.continent == "Africa" || h.In(5, 35, 60, 95), 0.4f) },
            new Kind { id = "condor", name = "Andean condor", moves = Moves.Flies, least = 1, most = 3, walk = 9f, run = 14f, high = 48f, draw = Bird(Raptor(0x1E1E22, 0xD8D8DA, 0xB87868, 1.45f)), lives = h => When(h.region == "The Andes", 1.0f) },
            new Kind { id = "macaw", name = "Scarlet macaw", moves = Moves.Flies, least = 3, most = 7, walk = 9f, run = 12f, high = 13f, draw = Bird(new Bodies.Bird { len = 0.38f, girth = 0.075f, wing = 0.52f, chord = 0.17f, tail = 0.50f, tailWide = 0.045f, neck = 0.03f, head = 0.052f, beak = 0.055f, hooked = true, back = Hex(0xD8281E), belly = Hex(0xE0402A), wings = Hex(0xF2B824), tips = Hex(0x1E58B8), crown = Hex(0xE02E22), bill = Hex(0xE8E0CC), feet = Hex(0x4A4A4E) }),
                lives = h => When(h.region == "The Amazon" || h.In(7, 21, -98, -76), 1.0f * Mathf.Max(Grass(h), 0.4f)) },
            new Kind { id = "cockatoo", name = "Cockatoo", moves = Moves.Flies, least = 4, most = 9, walk = 8f, run = 12f, high = 14f, draw = Bird(new Bodies.Bird { len = 0.34f, girth = 0.080f, wing = 0.46f, chord = 0.18f, tail = 0.16f, tailWide = 0.07f, neck = 0.03f, head = 0.05f, beak = 0.045f, hooked = true, back = Hex(0xF4F4F0), belly = Hex(0xF6F2DC), wings = Hex(0xF2F2EE), tips = Hex(0xEDE6A8), crown = Hex(0xF2D640), bill = Hex(0x2E2E32), feet = Hex(0x3A3A3E) }),
                lives = h => When(h.continent == "Australia", 0.7f) },
            new Kind { id = "goose", name = "Wild goose", moves = Moves.Flies, least = 5, most = 9, walk = 11f, run = 14f, high = 52f, draw = Bird(new Bodies.Bird { len = 0.62f, girth = 0.125f, wing = 0.80f, chord = 0.22f, tail = 0.12f, tailWide = 0.09f, neck = 0.30f, head = 0.05f, beak = 0.06f, back = Hex(0x7A6C5C), belly = Hex(0xC8BCA8), wings = Hex(0x6E6254), tips = Hex(0x2E2824), crown = Hex(0x26221E), bill = Hex(0x26221E), feet = Hex(0x26221E) }),
                lives = h => When(h.latitude > 40 && h.latitude < 72, 0.35f) },

            // ---- in the sea
            new Kind { id = "dolphin", name = "Dolphin", temper = Temper.Calm, moves = Moves.Leaps, least = 3, most = 7, walk = 4f, run = 8f, room = 1.2f, draw = plain => Bodies.Swimmer(2.4f, 0.27f, Hex(0x5E6E80), Hex(0xD6DCE2), 0.30f, false, false, false, plain), lives = h => When(h.sea && h.Far < 58, 1.0f) },
            new Kind { id = "orca", name = "Orca", temper = Temper.Calm, moves = Moves.Leaps, least = 2, most = 4, walk = 4f, run = 8f, room = 2.4f, varies = 0.25f, draw = plain => Bodies.Swimmer(6f, 0.78f, Hex(0x14161C), Hex(0xF2F2F0), 1.25f, false, true, true, plain), lives = h => When(h.sea && h.Far > 46, 1.0f) },
            new Kind { id = "shark", name = "Shark", temper = Temper.Hunter, moves = Moves.Swims, least = 1, most = 2, walk = 2f, run = 6f, room = 1.4f, draw = plain => Bodies.Swimmer(3.6f, 0.36f, Hex(0x6A7480), Hex(0xE6E8E8), 0.42f, true, false, false, plain), lives = h => When(h.sea && h.Far < 46, 0.5f) },
            new Kind { id = "whale", name = "Humpback whale", temper = Temper.Calm, moves = Moves.Swims, least = 1, most = 2, walk = 1.8f, run = 3f, room = 6f, varies = 0.25f, draw = plain => Bodies.Swimmer(13f, 1.75f, Hex(0x2E3742), Hex(0x9AA4AE), 0.45f, false, false, true, plain), lives = h => When(h.sea && h.soil.height < -30f, 0.45f) }
        };

        // ------------------------------------------------------------ families

        static Beast Camel(int humps) => new Beast
        {
            len = 1.75f, wide = 0.34f, deep = 0.42f, leg = 1.18f, shank = 0.062f, neck = 1.05f, neckUp = 34f, neckWide = 0.48f, head = 0.48f, headWide = 0.12f, headDown = 10f, snout = 0.68f, hump = 0.42f, humpAt = 0.50f, humps = humps, humpLong = humps == 1 ? 0.24f : 0.15f,
            tail = 0.55f, tailWide = 0.028f, tailDown = 84f, tuft = true, ears = 0.09f, earWide = 0.5f, earOut = 0.4f, waist = 0.22f, paws = true, fur = Hex(humps == 1 ? 0xCFA672 : 0xA87C50), dark = Hex(0x7A5634), belly = Hex(humps == 1 ? 0xDCBE92 : 0x8A6440), mane = Hex(humps == 1 ? 0xB48A56 : 0x6E4A2C), maneSize = 0.07f
        };

        static Beast Horse(int fur, int mane, int belly) => new Beast
        {
            len = 1.55f, wide = 0.29f, deep = 0.36f, leg = 0.92f, shank = 0.048f, neck = 0.78f, neckUp = 47f, neckWide = 0.62f, head = 0.56f, headWide = 0.12f, headDown = 42f, snout = 0.58f, tail = 0.75f, tailWide = 0.055f, tailDown = 80f, bushy = true, ears = 0.14f, earWide = 0.3f, earOut = 0.2f,
            fur = Hex(fur), dark = Hex(mane), belly = Hex(belly), points = Hex(mane), mane = Hex(mane), maneSize = 0.15f
        };

        static Beast Dog(int fur, int dark, int belly, float size, bool thick) => new Beast
        {
            len = 0.92f * size, wide = 0.145f * size * (thick ? 1.12f : 1f), deep = 0.185f * size * (thick ? 1.1f : 1f), leg = 0.56f * size, shank = 0.029f * size, neck = 0.30f * size, neckUp = 40f, neckWide = thick ? 0.85f : 0.68f, head = 0.31f * size, headWide = 0.085f * size, headDown = 14f, snout = 0.48f,
            tail = 0.42f * size, tailWide = (thick ? 0.045f : 0.028f) * size, tailDown = thick ? 62f : 24f, bushy = thick, ears = 0.12f * size, earWide = 0.42f, earOut = thick ? 0.18f : 0.42f, paws = true, waist = 0.2f, fur = Hex(fur), dark = Hex(dark), belly = Hex(belly), points = Hex(0x1E1A18), mane = thick ? Hex(dark) : (Color?)null, maneSize = 0.10f
        };

        static Beast Fox(int fur, int dark, int belly) => new Beast
        {
            len = 0.58f, wide = 0.095f, deep = 0.115f, leg = 0.32f, shank = 0.017f, neck = 0.18f, neckUp = 36f, neckWide = 0.8f, head = 0.22f, headWide = 0.062f, headDown = 14f, snout = 0.36f, tail = 0.40f, tailWide = 0.045f, tailDown = 28f, bushy = true, ears = 0.10f, earWide = 0.42f, earOut = 0.28f, paws = true,
            coat = "legs", fur = Hex(fur), dark = Hex(dark), belly = Hex(belly), points = Hex(fur == 0xB8602A ? 0xF4EEE4 : 0xF6F6F4)
        };

        static Beast Bear(int fur, int dark, int belly) => new Beast
        {
            len = 1.55f, wide = 0.36f, deep = 0.43f, leg = 0.62f, shank = 0.095f, thigh = 1.2f, neck = 0.38f, neckUp = 10f, neckWide = 0.88f, head = 0.46f, headWide = 0.165f, headDown = 16f, snout = 0.50f, hump = 0.08f, humpAt = 0.82f, tail = 0.10f, tailWide = 0.05f, tailDown = 50f, ears = 0.10f, earWide = 0.6f, earOut = 0.45f, paws = true, waist = 0f,
            coat = "legs", fur = Hex(fur), dark = Hex(dark), belly = Hex(belly)
        };

        static Beast Cat(int fur, int dark, int belly, string coat, float size, float tail = 1f) => new Beast
        {
            len = 1.45f * size, wide = 0.23f * size, deep = 0.29f * size, leg = 0.60f * size, shank = 0.060f * size, thigh = 1.18f, neck = 0.32f * size, neckUp = 26f, neckWide = 0.76f, head = 0.35f * size, headWide = 0.135f * size, headDown = 14f, snout = 0.62f, tail = 0.95f * size * tail, tailWide = 0.038f * size * tail, tailDown = 46f, ears = 0.09f * size, earWide = 0.55f, earOut = 0.5f, paws = true, waist = 0.16f,
            coat = coat, fur = Hex(fur), dark = Hex(dark), belly = Hex(belly), points = Hex(0x6A3A32)
        };

        static Beast House(int fur, int dark, int belly) => new Beast
        {
            len = 0.36f, wide = 0.062f, deep = 0.075f, leg = 0.19f, shank = 0.014f, thigh = 1.2f, neck = 0.10f, neckUp = 38f, neckWide = 0.7f, head = 0.105f, headWide = 0.045f, headDown = 10f, snout = 0.55f, tail = 0.30f, tailWide = 0.014f, tailDown = -38f, ears = 0.05f, earWide = 0.6f, earOut = 0.22f, paws = true,
            coat = fur == 0xD08A48 ? "stripes" : "plain", fur = Hex(fur), dark = Hex(dark), belly = Hex(belly), points = Hex(0xC07A70)
        };

        static Beast Goat(int fur, int dark, int belly, float horn, string horns, float size = 1f) => new Beast
        {
            len = 1.08f * size, wide = 0.22f * size, deep = 0.27f * size, leg = 0.55f * size, shank = 0.032f * size, neck = 0.40f * size, neckUp = 44f, neckWide = 0.72f, head = 0.32f * size, headWide = 0.088f * size, headDown = 30f, snout = 0.58f, tail = 0.12f * size, tailWide = 0.026f * size, tailDown = 40f, bushy = true, ears = 0.13f * size, earOut = 0.85f,
            horns = horns, horn = horn, coat = "legs", fur = Hex(fur), dark = Hex(dark), belly = Hex(belly)
        };

        static Beast Cow() => new Beast
        {
            len = 1.75f, wide = 0.37f, deep = 0.45f, leg = 0.72f, shank = 0.062f, neck = 0.46f, neckUp = 16f, neckWide = 0.68f, head = 0.52f, headWide = 0.145f, headDown = 40f, snout = 0.78f, tail = 0.85f, tailWide = 0.025f, tailDown = 86f, tuft = true, ears = 0.21f, earOut = 0.95f, horns = "cow", horn = 0.20f, waist = 0f,
            coat = "blotches", fur = Hex(0xEFEBE2), dark = Hex(0x2A2522), belly = Hex(0xE8DCCC), points = Hex(0xD0A090)
        };

        static Beast Llama() => new Beast
        {
            len = 1.05f, wide = 0.27f, deep = 0.31f, leg = 0.68f, shank = 0.038f, neck = 0.82f, neckUp = 74f, neckWide = 0.56f, head = 0.30f, headWide = 0.088f, headDown = 8f, snout = 0.62f, tail = 0.22f, tailWide = 0.055f, tailDown = 60f, bushy = true, ears = 0.17f, earWide = 0.26f, earOut = 0.12f, waist = 0f, paws = true,
            fur = Hex(0xE8DCC6), dark = Hex(0x8A6A48), belly = Hex(0xF2EBDC), points = Hex(0x4A3A2E)
        };

        static Bodies.Bird Raptor(int back, int tips, int crown, float size) => new Bodies.Bird
        {
            len = 0.62f * size, girth = 0.125f * size, wing = 1.05f * size, chord = 0.36f * size, leg = 0.10f, tail = 0.26f * size, tailWide = 0.14f * size, neck = 0.06f * size, head = 0.065f * size, beak = 0.075f * size, hooked = true, back = Hex(back), belly = Hex(back), wings = Hex(back), tips = Hex(tips), crown = Hex(crown), bill = Hex(0xE8B030)
        };

        // ------------------------------------------------------------ asking

        public static Kind Get(string id) => Array.Find(All, k => k.id == id);

        /// <summary>One kind for a patch of land or sea, or null for none. The two numbers between 0 and 1 decide. Layer 1 are the birds of the air.</summary>
        public static Kind Choose(Habitat h, float there, float which, float[] weights = null, int layer = 0)
        {
            weights ??= new float[All.Length];
            float all = 0f;
            for (int i = 0; i < All.Length; i++) all += weights[i] = All[i].lives == null || (All[i].moves == Moves.Flies ? 1 : 0) != layer ? 0f : Mathf.Max(0f, All[i].lives(h));
            // Where little can live, most patches stay empty.
            if (all <= 0f || there > Mathf.Clamp01(all / (all + 0.8f)) * 0.85f) return null;
            which *= all;
            for (int i = 0; i < All.Length; i++) if ((which -= weights[i]) <= 0f && weights[i] > 0f) return All[i];
            return null;
        }

        /// <summary>Who lives with the people of each place.</summary>
        public static string[] With(string sight) => sight switch
        {
            "london" => new[] { "dog", "pigeon", "cat", "pigeon" }, "paris" => new[] { "pigeon", "blackcat", "dog", "pigeon" }, "kingston" => new[] { "goat", "dog", "gull" }, "adnostra" => new[] { "gull", "dog", "goat", "cat" }, "beijing" => new[] { "cat", "pigeon", "dog" },
            "harbin" => new[] { "husky", "pigeon", "cat" }, "newyork" => new[] { "pigeon", "dog", "pigeon", "gull", "cat" }, "losangeles" => new[] { "dog", "gull", "dog", "cat" }, "tokyo" => new[] { "cat", "blackcat", "pigeon", "dog" },
            "colosseum" => new[] { "cat", "pigeon", "blackcat" }, "taj" => new[] { "pigeon", "cow" }, "petra" => new[] { "dromedary", "goat" }, "rio" => new[] { "macaw" }, "machupicchu" => new[] { "llama" }, "chichen" => new[] { "dog", "macaw" },
            "greatwall" => new[] { "dog" }, "giza" => new[] { "dromedary", "horse" }, "everest" => new[] { "yak" }, "rockies" => new[] { "husky", "horse" }, "oasis" => new[] { "dromedary", "goat" }, "gers" => new[] { "horse", "bactrian", "dog" },
            _ => Array.Empty<string>()
        };
    }
}
