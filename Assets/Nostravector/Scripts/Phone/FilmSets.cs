using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What stands around people in the films on NostraTube: a kitchen, the same kitchen after the rats moved in, a hole in the ice or a
    /// lake shore, a square with a crowd, a hall, and a building site. All of it is drawn with the pen, like everything else that is
    /// built in the world. x runs to the left of the picture, z towards the camera.
    /// </summary>
    public class FilmSets
    {
        /// <summary>How high the counter and the shelf of the kitchen are.</summary>
        public const float Counter = 0.94f, Shelf = 1.62f;

        static readonly Color Wood = Items.Hex(0x6E4B30), Dark = Items.Hex(0x2B2A2E), Steel = Items.Hex(0x8E959E), Brass = Items.Hex(0xB98A3E), Stone = Items.Hex(0x9C9A94), Paper = Items.Hex(0xDAD3C2),
            Snow = Items.Hex(0xE4ECF4), Ice = Items.Hex(0xA9CBE0), Lamp = new Color(1f, 0.80f, 0.50f), Muck = Items.Hex(0x4C4A2A);

        readonly Pen pen;
        readonly Color suit, second;
        readonly string land;

        FilmSets(Pen pen, Film film) { this.pen = pen; suit = film.suit; second = film.second; land = film.land; }

        /// <summary>The colour behind everything: the sky, or the dark beyond a room.</summary>
        public static Color Sky(Film film) => Indoors(film.scene) ? Items.Hex(0x15161B) : film.land switch
        {
            "desert" => Items.Hex(0xC9B48E), "city" => Items.Hex(0x9FB2C6), "green" => Items.Hex(0x9CC0D8), _ => Items.Hex(0xA9C3DA)
        };
        public static bool Indoors(string scene) => scene == "kitchen" || scene == "inspection" || scene == "hall";

        /// <summary>Everything that stands still in this film.</summary>
        public static void Draw(Pen pen, Film film)
        {
            var s = new FilmSets(pen, film);
            pen.At(Vector3.zero).Seed((int)(Residents.Hash(film.id) * 100000f));
            switch (film.scene)
            {
                case "kitchen": s.Room(false); s.Cooking(); break;
                case "inspection": s.Room(true); s.Filth(); break;
                case "fishing": s.Outside(); s.Water(); break;
                case "square": s.Square(); break;
                case "site": s.Outside(); s.House(); break;
                default: s.Hall(); break;
            }
        }

        static Color Mix(Color a, Color b, float t) => Color.Lerp(a, b, t);
        Pen Paint(Color c) => pen.Paint(c);
        /// <summary>The same colour, a little different every time.</summary>
        Pen Worn(Color c, float by = 0.08f) => pen.Paint(Pen.Shade(c, pen.Next(1f - by, 1f + by)));

        // ------------------------------------------------------------ the kitchen

        /// <param name="grim">Nobody has cleaned here in living memory.</param>
        void Room(bool grim)
        {
            Color wall = Mix(Mix(Paper, suit, 0.28f), Muck, grim ? 0.45f : 0f), tile = Mix(Mix(Items.Hex(0xE3E6E4), second, 0.16f), Muck, grim ? 0.38f : 0f), front = Mix(Mix(Wood, suit, 0.45f), Dark, grim ? 0.35f : 0.1f);
            // The floor is laid in two colours.
            for (int x = -9; x < 9; x++)
                for (int z = -4; z < 6; z++)
                    Worn((x + z & 1) == 0 ? Mix(tile, Dark, 0.18f) : Mix(suit, Dark, grim ? 0.72f : 0.55f), grim ? 0.22f : 0.05f).Box(x * 0.5f + 0.25f, -0.03f, z * 0.5f + 0.25f, 0.49f, 0.06f, 0.49f);
            Paint(wall).Box(0f, 1.6f, -1.86f, 9f, 3.4f, 0.1f);
            for (int side = -1; side <= 1; side += 2) Paint(Pen.Shade(wall, 0.86f)).Box(side * 4.0f, 1.6f, 0.2f, 0.1f, 3.4f, 4.2f);
            Paint(front).Box(0f, 3.02f, -1.78f, 9f, 0.10f, 0.12f);
            // Tiles as high as things splash. In the bad one some have come off.
            for (int x = -12; x < 12; x++)
                for (int y = 0; y < 5; y++)
                {
                    if (grim && pen.Next() < 0.13f) continue;
                    Worn(tile, grim ? 0.20f : 0.06f).Box(x * 0.3f + 0.15f, 0.12f + y * 0.24f + 0.10f, -1.80f, 0.285f, 0.225f, 0.03f);
                }
            for (int side = -1; side <= 1; side += 2) Shelves(side * 1.35f, grim);
            Window(grim);
            // A lamp over the work.
            Paint(Dark).Tube(new Vector3(0.1f, 3.3f, -0.4f), new Vector3(0.1f, 2.62f, -0.4f), 0.008f, 0.008f, 5);
            Paint(Mix(Brass, Dark, grim ? 0.5f : 0f)).Tube(new Vector3(0.1f, 2.48f, -0.4f), new Vector3(0.1f, 2.66f, -0.4f), 0.24f, 0.05f, 16, false);
            pen.Shine(Lamp).Dome(new Vector3(0.1f, 2.50f, -0.4f), new Vector3(0.07f, 0.07f, 0.07f), -1f, 1f, 10, 6);
        }

        void Shelves(float x, bool grim)
        {
            Paint(Mix(Wood, Dark, grim ? 0.4f : 0f)).Box(x, Shelf - 0.02f, -1.62f, 1.7f, 0.04f, 0.34f);
            foreach (int s in new[] { -1, 1 }) pen.Box(x + s * 0.7f, Shelf - 0.14f, -1.70f, 0.05f, 0.22f, 0.18f);
            Color[] jars = { Items.Hex(0xA94B32), Items.Hex(0xC9A24A), Items.Hex(0x5F7F4A), Items.Hex(0xD9D0B8), suit, second };
            for (int i = 0; i < 7; i++)
            {
                float at = x - 0.66f + i * 0.22f, high = pen.Next(0.14f, 0.26f), r = pen.Next(0.055f, 0.08f);
                if (grim && i % 3 == 1) continue;
                var c = jars[(int)(pen.Next() * jars.Length)];
                Worn(grim ? Mix(c, Muck, 0.5f) : c).Tube(new Vector3(at, Shelf, -1.62f), new Vector3(at, Shelf + high, -1.62f), r, r * 0.96f, 12);
                Paint(grim ? Dark : Brass).Tube(new Vector3(at, Shelf + high, -1.62f), new Vector3(at, Shelf + high + 0.03f, -1.62f), r * 0.8f, r * 0.8f, 10);
            }
            // Pans hang below, or did.
            Paint(Steel).Tube(new Vector3(x - 0.75f, 1.42f, -1.68f), new Vector3(x + 0.75f, 1.42f, -1.68f), 0.012f, 0.012f, 6);
            for (int i = 0; i < 4; i++)
            {
                if (grim && i != 1) continue;
                float at = x - 0.54f + i * 0.36f, r = 0.10f + 0.02f * (i % 3);
                Paint(Mix(i % 2 == 0 ? Brass : Steel, Dark, grim ? 0.6f : 0.1f)).Box(at, 1.33f, -1.68f, 0.022f, 0.18f, 0.012f);
                pen.Tube(new Vector3(at, 1.24f - r, -1.70f), new Vector3(at, 1.24f - r, -1.65f), r * 0.86f, r, 18);
            }
        }

        void Window(bool grim)
        {
            Paint(Mix(Wood, Dark, grim ? 0.5f : 0f)).Box(0f, 1.95f, -1.79f, 0.86f, 0.98f, 0.06f);
            pen.Shine(grim ? new Color(0.20f, 0.21f, 0.15f) : new Color(0.42f, 0.56f, 0.72f)).Box(0f, 1.95f, -1.765f, 0.74f, 0.86f, 0.03f);
            Paint(Mix(Wood, Dark, grim ? 0.5f : 0f)).Box(0f, 1.95f, -1.745f, 0.035f, 0.86f, 0.03f);
            pen.Box(0f, 1.95f, -1.745f, 0.74f, 0.035f, 0.03f);
            if (!grim) return;
            // Somebody has mended it with a board.
            pen.Within(new Vector3(0.05f, 1.98f, -1.72f), new Vector3(0.94f, 0.34f, 0f), new Vector3(-0.34f, 0.94f, 0f), Vector3.forward);
            Paint(Wood).Box(0f, 0f, 0f, 1.0f, 0.13f, 0.025f);
            pen.At(Vector3.zero);
        }

        /// <summary>A block to work on, with its front to the camera.</summary>
        void Bench(float z, float wide, bool grim)
        {
            Color front = Mix(Mix(Wood, suit, 0.5f), Dark, grim ? 0.4f : 0.12f);
            Paint(front).Box(0f, 0.44f, z, wide, 0.88f, 0.56f);
            int doors = Mathf.RoundToInt(wide / 0.55f);
            for (int i = 0; i < doors; i++)
            {
                float x = (i - (doors - 1) * 0.5f) * (wide / doors);
                Worn(Mix(front, Paper, 0.12f)).Box(x, 0.45f, z + 0.29f, wide / doors - 0.07f, 0.70f, 0.03f);
                Paint(Brass).Dome(new Vector3(x + 0.17f, 0.62f, z + 0.32f), Vector3.one * 0.022f, -1f, 1f, 8, 4);
            }
            Paint(Mix(Stone, Muck, grim ? 0.45f : 0f)).Box(0f, Counter - 0.03f, z, wide + 0.08f, 0.06f, 0.66f);
        }

        void Cooking()
        {
            const float Z = 0.62f;
            Bench(Z, 2.7f, false);
            // The pot stands where the ladle goes round.
            var pot = new Vector3(0.27f, Counter, 0.55f);
            pen.Shine(new Color(1f, 0.36f, 0.10f)).Ring(pot + new Vector3(0f, 0.012f, 0f), 0.10f, 0.155f, 0.012f, 20);
            Paint(Mix(Steel, Dark, 0.25f)).Tube(pot + new Vector3(0f, 0.03f, 0f), pot + new Vector3(0f, 0.20f, 0f), 0.165f, 0.17f, 24, false);
            pen.Ring(pot + new Vector3(0f, 0.20f, 0f), 0.155f, 0.182f, 0.02f, 24);
            pen.Tube(pot + new Vector3(0f, 0.03f, 0f), pot + new Vector3(0f, 0.04f, 0f), 0.165f, 0.165f, 24);
            Paint(Mix(suit, Items.Hex(0xB2562C), 0.55f)).Tube(pot + new Vector3(0f, 0.15f, 0f), pot + new Vector3(0f, 0.165f, 0f), 0.158f, 0.158f, 24);
            for (int i = 0; i < 7; i++) { float a = i * 0.9f, r = 0.05f + 0.013f * i; Worn(i % 2 == 0 ? Items.Hex(0xD98A3A) : Items.Hex(0x6D9A4A), 0.15f).Dome(pot + new Vector3(Mathf.Cos(a) * r, 0.165f, Mathf.Sin(a) * r), Vector3.one * 0.022f, 0f, 1f, 8, 3); }
            foreach (int s in new[] { -1, 1 }) Paint(Dark).Box(pot.x + s * 0.20f, pot.y + 0.16f, pot.z, 0.07f, 0.025f, 0.05f);
            // Something to chop, and what is left of it.
            Paint(Wood).Box(-0.42f, Counter + 0.015f, Z, 0.52f, 0.03f, 0.32f);
            for (int i = 0; i < 9; i++) Worn(Items.Hex(0xD9702E), 0.12f).Tube(new Vector3(-0.60f + i * 0.036f, Counter + 0.05f, Z + 0.04f), new Vector3(-0.585f + i * 0.036f, Counter + 0.05f, Z + 0.04f), 0.026f, 0.026f, 10);
            for (int i = 0; i < 6; i++) Worn(Items.Hex(0x5E8F45), 0.2f).Boulder(new Vector3(-0.30f + pen.Next(-0.06f, 0.08f), Counter + 0.055f, Z - 0.08f + pen.Next(-0.05f, 0.06f)), Vector3.one * pen.Next(0.05f, 0.08f), 0.2f);
            Paint(Steel).Box(-0.40f, Counter + 0.037f, Z + 0.12f, 0.20f, 0.006f, 0.045f); Paint(Dark).Box(-0.24f, Counter + 0.040f, Z + 0.12f, 0.12f, 0.02f, 0.03f);
            // Bread, a bowl of fruit, and bottles.
            Worn(Items.Hex(0xB9803F)).Dome(new Vector3(1.02f, Counter, Z + 0.02f), new Vector3(0.21f, 0.12f, 0.12f), 0f, 1f, 16, 5);
            Paint(second).Tube(new Vector3(-1.05f, Counter, Z), new Vector3(-1.05f, Counter + 0.09f, Z), 0.08f, 0.16f, 18);
            for (int i = 0; i < 5; i++) Worn(i % 2 == 0 ? Items.Hex(0xB5342C) : Items.Hex(0xC9B13E), 0.1f).Dome(new Vector3(-1.05f + Mathf.Cos(i * 1.26f) * 0.075f, Counter + 0.13f, Z + Mathf.Sin(i * 1.26f) * 0.075f), Vector3.one * 0.05f, -1f, 1f, 12, 6);
            for (int i = 0; i < 3; i++)
            {
                float x = 0.66f + i * 0.10f, z = Z - 0.20f, high = 0.20f + 0.04f * i;
                Paint(i == 0 ? Items.Hex(0x3E5B34) : i == 1 ? Items.Hex(0x7A2E24) : Items.Hex(0xC8A23C)).Tube(new Vector3(x, Counter, z), new Vector3(x, Counter + high, z), 0.036f, 0.034f, 12);
                pen.Tube(new Vector3(x, Counter + high, z), new Vector3(x, Counter + high + 0.08f, z), 0.034f, 0.013f, 12);
            }
        }

        /// <summary>What an inspection finds.</summary>
        void Filth()
        {
            const float Z = -0.74f;
            Bench(Z, 3.4f, true);
            // Plates since the spring.
            float lean = 0f;
            for (int i = 0; i < 11; i++) { lean += pen.Next(-0.018f, 0.024f); Worn(Mix(Paper, Muck, pen.Next(0.1f, 0.55f)), 0.12f).Tube(new Vector3(1.18f + lean, Counter + i * 0.026f, Z - 0.06f), new Vector3(1.18f + lean, Counter + 0.02f + i * 0.026f, Z - 0.06f), 0.09f, 0.15f, 18); }
            // A pot that has boiled over, and something that lives in it.
            var pot = new Vector3(-0.62f, Counter, Z);
            Paint(Mix(Steel, Muck, 0.55f)).Tube(pot, pot + new Vector3(0f, 0.22f, 0f), 0.19f, 0.19f, 22);
            Worn(Items.Hex(0x7C8A2E)).Dome(pot + new Vector3(0f, 0.20f, 0f), new Vector3(0.185f, 0.10f, 0.185f), 0f, 1f, 18, 5);
            for (int i = 0; i < 5; i++) { float a = 1.0f + i * 0.28f; Paint(Items.Hex(0x7C8A2E)).Tube(pot + new Vector3(Mathf.Cos(a) * 0.19f, 0.21f, Mathf.Sin(a) * 0.19f), pot + new Vector3(Mathf.Cos(a) * 0.20f, 0.21f - pen.Next(0.06f, 0.18f), Mathf.Sin(a) * 0.20f), 0.018f, 0.010f, 6); }
            // Cheese. At least the guests are fed.
            Paint(Items.Hex(0xD9B23C)).Block(new Vector3(0.20f, Counter, Z + 0.06f), new Vector3(0.20f, Counter, Z + 0.24f), new Vector3(0.42f, Counter, Z + 0.17f), new Vector3(0.42f, Counter, Z + 0.13f), new Vector3(0.20f, Counter + 0.11f, Z + 0.06f), new Vector3(0.20f, Counter + 0.11f, Z + 0.24f), new Vector3(0.42f, Counter + 0.11f, Z + 0.17f), new Vector3(0.42f, Counter + 0.11f, Z + 0.13f));
            // A fish that has seen better weeks.
            Worn(Items.Hex(0x7F8C7A)).Dome(new Vector3(-0.12f, Counter + 0.03f, Z + 0.10f), new Vector3(0.17f, 0.035f, 0.055f), -1f, 1f, 14, 6);
            pen.Triangle(new Vector3(-0.27f, Counter + 0.035f, Z + 0.10f), new Vector3(-0.36f, Counter + 0.035f, Z + 0.16f), new Vector3(-0.36f, Counter + 0.035f, Z + 0.04f));
            // Splashes on the wall, and on the floor.
            for (int i = 0; i < 16; i++) { float x = pen.Next(-2.4f, 2.4f), y = pen.Next(0.9f, 2.5f), r = pen.Next(0.03f, 0.12f); Worn(i % 3 == 0 ? Items.Hex(0x6A2A1C) : Muck, 0.3f).Tube(new Vector3(x, y, -1.80f), new Vector3(x, y, -1.775f), r, r * 0.9f, 11); pen.Box(x, y - r * 1.6f, -1.78f, r * 0.24f, r * 2.4f, 0.012f); }
            for (int i = 0; i < 9; i++) Worn(i % 2 == 0 ? Muck : Items.Hex(0x5C3A22), 0.3f).Ring(new Vector3(pen.Next(-1.9f, 1.9f), 0.004f, pen.Next(-0.2f, 1.4f)), 0f, pen.Next(0.08f, 0.24f), 0.006f, 13);
            // The bin gave up.
            var bin = new Vector3(-1.62f, 0f, 0.15f);
            Paint(Mix(Steel, Dark, 0.4f)).Tube(bin, bin + new Vector3(0f, 0.62f, 0f), 0.20f, 0.25f, 18);
            for (int i = 0; i < 12; i++)
            {
                bool fell = i > 6;
                var at = fell ? bin + new Vector3(pen.Next(0.15f, 0.65f), 0.05f, pen.Next(0.10f, 0.55f)) : bin + new Vector3(pen.Next(-0.14f, 0.14f), 0.66f + 0.02f * i, pen.Next(-0.14f, 0.14f));
                Worn(i % 4 == 0 ? Items.Hex(0xC9B13E) : i % 4 == 1 ? Paper : i % 4 == 2 ? Items.Hex(0x6B4A2C) : Items.Hex(0x6E7A3A), 0.2f).Boulder(at, Vector3.one * pen.Next(0.09f, 0.17f), 0.25f);
            }
            // A web in the corner, for the look of the thing.
            Paint(Mix(Paper, Stone, 0.4f));
            for (int i = 0; i < 5; i++) { float a = -0.1f - i * 0.35f; pen.Tube(new Vector3(-2.6f, 2.95f, -1.76f), new Vector3(-2.6f + Mathf.Cos(a) * 0.9f, 2.95f + Mathf.Sin(a) * 0.9f, -1.76f), 0.004f, 0.003f, 4, false); }
        }

        // ------------------------------------------------------------ out of doors

        Color Ground => land switch { "desert" => Items.Hex(0xC7A676), "green" => Items.Hex(0x6C8A4C), "city" => Items.Hex(0x9A9890), _ => Snow };

        void Outside()
        {
            // Rings of ground that rise towards the distance, and hills behind them.
            for (int i = 0; i < 26; i++)
                for (int k = 0; k < 9; k++)
                {
                    float x = (i - 13) * 1.5f, z = 3.5f - k * 1.5f;
                    if (z > -1.7f && Mathf.Abs(x) < 3.5f) continue;
                    float Up(float px, float pz) => -0.02f + 0.14f * Mathf.Max(0f, -pz - 2.4f) * (0.55f + 0.45f * Mathf.Sin(px * 0.55f + pz * 0.4f)) * 0.6f;
                    Worn(Ground, 0.03f).Quad(new Vector3(x, Up(x, z), z), new Vector3(x, Up(x, z - 1.5f), z - 1.5f), new Vector3(x + 1.5f, Up(x + 1.5f, z - 1.5f), z - 1.5f), new Vector3(x + 1.5f, Up(x + 1.5f, z), z));
                }
            for (int i = 0; i < 9; i++)
            {
                float x = (i - 4) * 6.5f + pen.Next(-1.5f, 1.5f), high = pen.Next(4f, 9f);
                Color rock = land == "ice" ? Mix(Snow, Items.Hex(0x6E8296), 0.45f) : land == "desert" ? Items.Hex(0xA9784C) : Items.Hex(0x5F7C5C);
                Worn(rock).Boulder(new Vector3(x, 0f, -22f - pen.Next(0f, 6f)), new Vector3(pen.Next(9f, 14f), high * 2f, 8f), 0.16f, 0.10f);
            }
            for (int i = 0; i < 12; i++)
            {
                float x = pen.Next(-9f, 9f), z = pen.Next(-10f, -5f);
                if (land == "green") { Paint(Wood).Tube(new Vector3(x, 0f, z), new Vector3(x, 1.2f, z), 0.12f, 0.09f, 7); for (int k = 0; k < 3; k++) Worn(Items.Hex(0x3F6B3C), 0.12f).Tube(new Vector3(x, 0.8f + k * 0.8f, z), new Vector3(x, 2.1f + k * 0.8f, z), 1.0f - k * 0.24f, 0.05f, 9); }
                else if (land == "ice") Worn(Mix(Ice, Snow, pen.Next()), 0.05f).Boulder(new Vector3(x, 0.1f, z), new Vector3(pen.Next(0.5f, 1.8f), pen.Next(0.5f, 1.5f), pen.Next(0.5f, 1.4f)), 0.22f, 0.08f);
                else Worn(Items.Hex(0xA07A50), 0.1f).Boulder(new Vector3(x, 0.1f, z), Vector3.one * pen.Next(0.4f, 1.4f), 0.2f);
            }
        }

        /// <summary>Flat ground around a hole for the feet to stand beside, and the water in it.</summary>
        void Water()
        {
            bool frozen = land == "ice";
            Vector3 middle = new Vector3(0.95f, 0f, 0.35f);
            const int Sides = 26;
            const float Hole = 0.74f;
            Vector3 Rim(int i, float r, float y) { float a = i * Mathf.PI * 2f / Sides, rough = 1f + 0.07f * Mathf.Sin(i * 2.4f) + 0.04f * Mathf.Sin(i * 5.1f); return middle + new Vector3(Mathf.Cos(a) * r * rough, y, Mathf.Sin(a) * r * rough); }
            for (int i = 0; i < Sides; i++)
            {
                Worn(frozen ? Mix(Snow, Ice, 0.30f) : Mix(Ground, Items.Hex(0x7A6B4A), 0.5f), 0.03f).Quad(Rim(i, Hole, 0f), Rim(i + 1, Hole, 0f), Rim(i + 1, 1.35f, 0f), Rim(i, 1.35f, 0f));
                Worn(Ground, 0.03f).Quad(Rim(i, 1.35f, 0f), Rim(i + 1, 1.35f, 0f), Rim(i + 1, 5.6f, -0.02f), Rim(i, 5.6f, -0.02f));
                Paint(frozen ? Ice : Items.Hex(0x5B4A34)).Quad(Rim(i, Hole, 0f), Rim(i, Hole, -0.22f), Rim(i + 1, Hole, -0.22f), Rim(i + 1, Hole, 0f));
                pen.Quad(Rim(i + 1, Hole, 0f), Rim(i + 1, Hole, -0.22f), Rim(i, Hole, -0.22f), Rim(i, Hole, 0f));
                Paint(frozen ? Items.Hex(0x16374C) : Items.Hex(0x22506A)).Triangle(middle + new Vector3(0f, -0.10f, 0f), Rim(i + 1, Hole * 1.1f, -0.10f), Rim(i, Hole * 1.1f, -0.10f));
                if (i % 2 == 0) Worn(frozen ? Ice : Stone, 0.1f).Boulder(Rim(i, Hole * 1.13f, 0.02f), Vector3.one * pen.Next(0.10f, 0.22f), 0.22f);
            }
            // A box to sit on that nobody sits on, a bucket, and a flag on a pole in the colours of the house.
            Worn(Wood).Box(-1.42f, 0.20f, -0.75f, 0.62f, 0.40f, 0.42f);
            for (int i = 0; i < 3; i++) Worn(Mix(Wood, Paper, 0.2f)).Box(-1.42f, 0.08f + i * 0.13f, -0.53f, 0.64f, 0.10f, 0.02f);
            Paint(Steel).Tube(new Vector3(-1.05f, 0f, 0.55f), new Vector3(-1.05f, 0.28f, 0.55f), 0.12f, 0.16f, 16, false);
            Paint(Items.Hex(0x22506A)).Tube(new Vector3(-1.05f, 0.18f, 0.55f), new Vector3(-1.05f, 0.20f, 0.55f), 0.14f, 0.14f, 16);
            Flag(new Vector3(-2.0f, 0f, -1.3f), 2.7f);
        }

        void Flag(Vector3 at, float high)
        {
            Paint(Wood).Tube(at, at + new Vector3(0f, high, 0f), 0.035f, 0.028f, 8);
            Paint(Brass).Dome(at + new Vector3(0f, high, 0f), Vector3.one * 0.05f, -1f, 1f, 10, 5);
            for (int i = 0; i < 8; i++)
            {
                float x0 = i * 0.11f, x1 = x0 + 0.11f, z0 = 0.05f * Mathf.Sin(i * 0.9f), z1 = 0.05f * Mathf.Sin((i + 1) * 0.9f), top = high - 0.10f;
                Paint(suit).Quad(at + new Vector3(x0, top - 0.40f, z0), at + new Vector3(x0, top, z0), at + new Vector3(x1, top, z1), at + new Vector3(x1, top - 0.40f, z1));
                Paint(second).Quad(at + new Vector3(x0, top - 0.60f, z0), at + new Vector3(x0, top - 0.40f, z0), at + new Vector3(x1, top - 0.40f, z1), at + new Vector3(x1, top - 0.60f, z1));
            }
        }

        // ------------------------------------------------------------ where the people are

        void Square()
        {
            Color paving = Mix(Stone, suit, 0.12f), house = Mix(Items.Hex(0xB5A88E), second, 0.18f);
            for (int x = -11; x < 11; x++)
                for (int z = -7; z < 6; z++)
                    Worn(paving, 0.07f).Box(x * 0.62f + ((z & 1) == 0 ? 0.31f : 0f), -0.05f, z * 0.62f, 0.60f, 0.10f, 0.60f);
            // One step up for whoever speaks.
            Worn(Mix(paving, Paper, 0.2f)).Box(-0.95f, 0.08f, -0.05f, 1.35f, 0.16f, 1.25f);
            Paint(second).Box(-0.95f, 0.162f, -0.05f, 1.05f, 0.008f, 0.95f);
            for (int i = 0; i < 7; i++)
            {
                float x = (i - 3) * 2.15f, high = pen.Next(3.4f, 5.6f), z = -4.9f - pen.Next(0f, 0.7f);
                Worn(house, 0.12f).Box(x, high * 0.5f, z, 2.05f, high, 1.6f);
                Worn(Mix(suit, Dark, 0.35f), 0.1f).Box(x, high + 0.12f, z, 2.2f, 0.24f, 1.8f);
                for (int w = 0; w < 3; w++)
                    for (int f = 0; f < (int)(high / 1.15f); f++)
                    {
                        float wx = x - 0.62f + w * 0.62f, wy = 0.85f + f * 1.1f;
                        Paint(Mix(house, Dark, 0.5f)).Box(wx, wy, z + 0.80f, 0.40f, 0.62f, 0.05f);
                        if (pen.Next() < 0.4f) pen.Shine(new Color(0.62f, 0.44f, 0.20f)); else Paint(Items.Hex(0x3A4854));
                        pen.Box(wx, wy, z + 0.83f, 0.31f, 0.52f, 0.02f);
                    }
            }
            foreach (int s in new[] { -1, 1 })
            {
                Paint(Wood).Tube(new Vector3(s * 2.35f - 0.2f, 0f, -2.0f), new Vector3(s * 2.35f - 0.2f, 3.3f, -2.0f), 0.05f, 0.04f, 10);
                Paint(suit).Box(s * 2.35f - 0.2f, 2.15f, -1.95f, 0.66f, 1.9f, 0.02f);
                Paint(second).Box(s * 2.35f - 0.2f, 1.26f, -1.94f, 0.66f, 0.12f, 0.025f);
                Emblem(new Vector3(s * 2.35f - 0.2f, 2.35f, -1.935f), 0.20f);
            }
            // A stall, because where people stand somebody sells something.
            Worn(Wood).Box(1.55f, 0.42f, -2.5f, 1.5f, 0.84f, 0.6f);
            for (int i = 0; i < 6; i++) Paint(i % 2 == 0 ? Paper : suit).Box(0.92f + i * 0.25f, 2.05f, -2.4f, 0.25f, 0.05f, 1.0f);
            foreach (float x in new[] { 0.84f, 2.26f }) Paint(Wood).Tube(new Vector3(x, 0.8f, -2.2f), new Vector3(x, 2.05f, -2.2f), 0.025f, 0.025f, 6);
            for (int i = 0; i < 10; i++) Worn(i % 3 == 0 ? Items.Hex(0xB5342C) : i % 3 == 1 ? Items.Hex(0xD9A13A) : Items.Hex(0x6D9A4A), 0.1f).Dome(new Vector3(0.98f + i % 5 * 0.28f, 0.90f, -2.40f + i / 5 * 0.2f), Vector3.one * 0.075f, -1f, 1f, 10, 5);
        }

        /// <summary>A star in a ring, which every house has some version of.</summary>
        void Emblem(Vector3 at, float r)
        {
            Paint(Brass);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f, far = i % 2 == 0 ? r : r * 0.55f;
                Vector3 tip = at + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * far, side = new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0f) * (r * 0.16f);
                pen.Triangle(at + side, tip, at - side).Triangle(at - side, tip, at + side);
            }
        }

        void Hall()
        {
            Color floor = Mix(Items.Hex(0x3A3B42), suit, 0.18f), wall = Mix(Items.Hex(0x55565E), suit, 0.30f);
            for (int x = -7; x < 7; x++)
                for (int z = -4; z < 6; z++)
                    Worn((x + z & 1) == 0 ? floor : Mix(floor, Paper, 0.16f), 0.05f).Box(x * 0.8f + 0.4f, -0.05f, z * 0.8f, 0.79f, 0.10f, 0.79f);
            Paint(second).Box(0f, 0.004f, 1.6f, 1.5f, 0.008f, 4.4f);
            Paint(Mix(wall, Paper, 0.12f)).Box(0f, 0.06f, -0.55f, 3.2f, 0.12f, 2.2f);
            Paint(wall).Box(0f, 2.4f, -2.9f, 12f, 5.0f, 0.1f);
            // Pillars, banners between them, and a chair that means it.
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * 1.55f;
                Paint(Mix(Stone, suit, 0.10f)).Tube(new Vector3(x, 0f, -2.35f), new Vector3(x, 4.6f, -2.35f), 0.19f, 0.17f, 18);
                Paint(Brass).Ring(new Vector3(x, 0.24f, -2.35f), 0.10f, 0.25f, 0.12f, 18).Ring(new Vector3(x, 3.1f, -2.35f), 0.10f, 0.22f, 0.07f, 18);
                pen.Shine(Lamp).Dome(new Vector3(x, 2.25f, -2.08f), new Vector3(0.05f, 0.09f, 0.05f), -1f, 1f, 8, 5);
                Paint(Brass).Tube(new Vector3(x, 2.05f, -2.10f), new Vector3(x, 2.16f, -2.08f), 0.02f, 0.06f, 8);
            }
            foreach (int s in new[] { -1, 1 })
            {
                Paint(suit).Box(s * 1.55f, 2.35f, -2.82f, 0.92f, 2.3f, 0.02f);
                Paint(second).Box(s * 1.55f, 1.32f, -2.81f, 0.92f, 0.14f, 0.025f);
                Emblem(new Vector3(s * 1.55f, 2.55f, -2.80f), 0.28f);
            }
            Paint(Mix(suit, Dark, 0.45f)).Box(0f, 0.36f, -1.15f, 0.86f, 0.48f, 0.72f);
            pen.Box(0f, 1.30f, -1.48f, 0.90f, 1.75f, 0.12f, 0.82f);
            Paint(second).Box(0f, 1.22f, -1.41f, 0.62f, 1.10f, 0.03f).Box(0f, 0.63f, -1.12f, 0.70f, 0.08f, 0.62f);
            Paint(Brass).Box(0f, 2.19f, -1.48f, 0.82f, 0.05f, 0.14f);
            foreach (int s in new[] { -1, 1 }) { pen.Box(s * 0.43f, 0.90f, -1.12f, 0.09f, 0.06f, 0.70f); pen.Dome(new Vector3(s * 0.37f, 2.28f, -1.48f), Vector3.one * 0.065f, -1f, 1f, 10, 5); }
        }

        /// <summary>Somebody's house, as far as it has got.</summary>
        void House()
        {
            for (int x = -9; x < 9; x++) for (int z = -4; z < 6; z++) Worn(Ground, 0.03f).Box(x * 0.6f, -0.05f, z * 0.6f, 0.61f, 0.10f, 0.61f);
            // The floor and the back wall stand. The side has just begun.
            Worn(Mix(Wood, Dark, 0.2f)).Box(0.55f, 0.03f, -1.35f, 3.3f, 0.10f, 1.9f);
            for (int i = 0; i < 12; i++) if (i < 9 || i % 2 == 0) Worn(Wood, 0.14f).Box(-0.95f + i * 0.27f, 1.18f, -2.20f, 0.255f, 2.2f, 0.07f);
            for (int i = 0; i < 4; i++) Worn(Wood, 0.12f).Box(-1.02f + i * 1.05f, 1.35f, -0.45f, 0.13f, 2.6f, 0.13f);
            Worn(Wood, 0.1f).Box(0.55f, 2.62f, -0.45f, 3.4f, 0.14f, 0.13f);
            // The board that is being nailed on.
            for (int i = 0; i < 4; i++) Worn(Mix(Wood, Paper, 0.15f), 0.12f).Box(0.02f, 0.32f + i * 0.27f, -0.36f, 1.0f, 0.255f, 0.05f);
            for (int i = 0; i < 5; i++) Worn(Mix(Wood, Paper, 0.15f), 0.12f).Box(1.95f, 0.05f + i * 0.075f, 0.55f, 1.5f, 0.065f, 0.24f);
            Worn(Wood).Box(-1.55f, 0.34f, 0.35f, 0.55f, 0.05f, 0.36f); foreach (int s in new[] { -1, 1 }) pen.Box(-1.55f + s * 0.22f, 0.16f, 0.35f, 0.05f, 0.32f, 0.30f);
            Paint(Steel).Tube(new Vector3(-1.58f, 0.37f, 0.35f), new Vector3(-1.58f, 0.50f, 0.35f), 0.07f, 0.09f, 12);
            Flag(new Vector3(2.15f, 0f, -2.2f), 3.4f);
        }

        // ------------------------------------------------------------ what is in their hands

        /// <summary>From the palm along z.</summary>
        public static void Tool(Pen pen, string tool)
        {
            switch (tool)
            {
                case "ladle":
                    pen.Paint(Steel).Tube(new Vector3(0f, 0f, -0.10f), new Vector3(0f, 0f, 0.26f), 0.011f, 0.009f, 8);
                    pen.Dome(new Vector3(0f, 0.015f, 0.29f), new Vector3(0.045f, 0.045f, 0.045f), -1f, 0.2f, 14, 6);
                    break;
                case "rod":
                    pen.Paint(Wood).Tube(new Vector3(0f, 0f, -0.28f), new Vector3(0f, 0f, 0.20f), 0.019f, 0.017f, 8);
                    pen.Paint(Dark).Tube(new Vector3(0f, 0f, 0.20f), new Vector3(0f, 0f, Rod), 0.012f, 0.004f, 7);
                    pen.Paint(Brass).Tube(new Vector3(-0.03f, -0.05f, 0.10f), new Vector3(0.03f, -0.05f, 0.10f), 0.042f, 0.042f, 14);
                    break;
                case "hammer":
                    pen.Paint(Wood).Tube(new Vector3(0f, 0f, -0.10f), new Vector3(0f, 0f, 0.27f), 0.016f, 0.014f, 8);
                    pen.Paint(Steel).Box(0f, 0.01f, 0.28f, 0.045f, 0.16f, 0.05f);
                    break;
            }
        }
        /// <summary>How far the tip of a fishing rod is from the hand.</summary>
        public const float Rod = 1.55f;

        /// <summary>What comes out of the water, hanging from its mouth at the origin.</summary>
        public static void Catch(Pen pen, string prize)
        {
            if (prize == "boot")
            {
                pen.Paint(Items.Hex(0x4A3626)).Box(0f, -0.17f, 0f, 0.11f, 0.26f, 0.13f).Box(0f, -0.29f, 0.07f, 0.115f, 0.10f, 0.28f);
                pen.Paint(Dark).Box(0f, -0.35f, 0.07f, 0.125f, 0.025f, 0.30f);
                pen.Paint(Paper).Box(0f, -0.05f, 0f, 0.125f, 0.03f, 0.145f);
                return;
            }
            if (prize == "crown")
            {
                pen.Paint(Brass).Tube(new Vector3(0f, -0.22f, 0f), new Vector3(0f, -0.13f, 0f), 0.12f, 0.13f, 18, false);
                for (int i = 0; i < 7; i++) { float a = i * Mathf.PI * 2f / 7f; var at = new Vector3(Mathf.Cos(a) * 0.128f, -0.13f, Mathf.Sin(a) * 0.128f); pen.Tube(at, at + new Vector3(0f, 0.10f, 0f), 0.03f, 0.003f, 5); }
                return;
            }
            // A fish, or a very large one.
            float s = prize == "giant" ? 2.3f : 1f;
            Color back = Items.Hex(0x4E7088), belly = Items.Hex(0xD5DCDA);
            pen.Paint(back).Dome(new Vector3(0f, -0.20f * s, 0f), new Vector3(0.035f, 0.18f, 0.075f) * s, -1f, 1f, 14, 8);
            pen.Paint(belly).Dome(new Vector3(0f, -0.20f * s, 0.018f * s), new Vector3(0.037f, 0.155f, 0.060f) * s, -1f, 1f, 14, 8);
            pen.Paint(back);
            pen.Box(new Vector3(0f, -0.42f * s, 0f), new Vector3(0.012f, 0.10f, 0.05f) * s).Box(new Vector3(0f, -0.48f * s, 0f), new Vector3(0.012f, 0.05f, 0.17f) * s).Box(new Vector3(0f, -0.19f * s, -0.085f * s), new Vector3(0.012f, 0.12f, 0.05f) * s);
            pen.Paint(Dark);
            foreach (int side in new[] { -1, 1 }) pen.Dome(new Vector3(side * 0.024f, -0.075f, 0.012f) * s, Vector3.one * (0.012f * s), -1f, 1f, 8, 4);
        }
    }
}
