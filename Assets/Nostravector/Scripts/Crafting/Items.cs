using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>How something is drawn in the bag.</summary>
    public enum Shape { Lump, Gem, Plate, Plank, Cloth, Pick, Helmet, Chest, Legs, Boots, Goods, Sword, Axe, Spear, Naginata, Scythe, Rifle }

    /// <summary>Something that can be carried.</summary>
    public class Item
    {
        public string id, name, about;
        /// <summary>The name inside a sentence, for things that have one of their own. Empty for a name in small letters.</summary>
        public string called;
        public Color colour;
        public Shape shape;
    }

    /// <summary>A material: what it is made of, how it looks in a wall and as armour. Colours are as on screen.</summary>
    public class Matter
    {
        /// <summary>The item it takes, and the one word for it in names: "Stone wall", "Ruby helmet".</summary>
        public string id, item, name;
        public Color body, edge;
        /// <summary>What shines in it. Black for nothing.</summary>
        public Color glow;
        /// <summary>For armour: how much of a storm one piece keeps out, and what part of a blow a whole set takes, in percent.</summary>
        public float warmth;
        public int guard;
    }

    public enum Bench { Hands, Table, Furnace, Kitchen }

    public class Recipe
    {
        public string makes, group;
        public int count = 1;
        public Bench bench;
        public (string item, int count)[] needs;
        /// <summary>It takes something this world does not have.</summary>
        public bool elsewhere;
    }

    /// <summary>Everything there is to carry, and everything that can be made of it.</summary>
    public static class Items
    {
        public const int Slots = 4;
        public static readonly string[] SlotNames = { "helmet", "chestplate", "greaves", "boots" };
        static readonly int[] SlotCosts = { 3, 6, 4, 2 };
        static readonly Shape[] SlotShapes = { Shape.Helmet, Shape.Chest, Shape.Legs, Shape.Boots };

        static readonly Dictionary<string, Item> all = new Dictionary<string, Item>();
        public static readonly List<Recipe> Recipes = new List<Recipe>();

        /// <summary>What walls are made of.</summary>
        public static readonly Matter[] Walls =
        {
            new Matter { id = "wood", item = "wood", name = "Wood", body = Hex(0x7A5636), edge = Hex(0x4E3522) },
            new Matter { id = "stone", item = "stone", name = "Stone", body = Hex(0x7C828B), edge = Hex(0x565B64) },
            new Matter { id = "metal", item = "plate", name = "Metal", body = Hex(0x8B95A3), edge = Hex(0x3D4552), glow = Hex(0x3F8FE0) },
            new Matter { id = "solar", item = "sunstone", name = "Solar", body = Hex(0x1C2C52), edge = Hex(0xC79A3E), glow = Hex(0xFFAA3C) },
            new Matter { id = "lunar", item = "lunar", name = "Lunar", body = Hex(0xC9D0DC), edge = Hex(0x7D8AA3), glow = Hex(0x8FD6FF) },
            new Matter { id = "obsidian", item = "obsidian", name = "Obsidian", body = Hex(0x1E1A2C), edge = Hex(0x37304E), glow = Hex(0x8A4DFF) },
            new Matter { id = "bedrock", item = "bedrock", name = "Bedrock", body = Hex(0x33343A), edge = Hex(0x1D1E23), glow = Hex(0xE0451E) }
        };

        /// <summary>What armour is made of, from the plainest to the best.</summary>
        public static readonly Matter[] Armours =
        {
            new Matter { id = "metal", item = "plate", name = "Metal", body = Hex(0x8B95A3), edge = Hex(0x4B5563), warmth = 0.06f, guard = 12 },
            new Matter { id = "gold", item = "gold", name = "Gold", body = Hex(0xE0AE3C), edge = Hex(0x7A5A1C), warmth = 0.08f, guard = 14 },
            new Matter { id = "lapis", item = "lapis", name = "Lapis", body = Hex(0x2447B0), edge = Hex(0xC9A24A), warmth = 0.09f, guard = 17 },
            new Matter { id = "emerald", item = "emerald", name = "Emerald", body = Hex(0x1C9E5A), edge = Hex(0x0E4A2C), glow = Hex(0x37FF93), warmth = 0.11f, guard = 22 },
            new Matter { id = "ruby", item = "ruby", name = "Ruby", body = Hex(0xB01E38), edge = Hex(0x4A0D18), glow = Hex(0xFF3B5C), warmth = 0.12f, guard = 24 },
            new Matter { id = "sapphire", item = "sapphire", name = "Sapphire", body = Hex(0x1F5BC9), edge = Hex(0x0D2558), glow = Hex(0x4C93FF), warmth = 0.12f, guard = 24 },
            new Matter { id = "diamond", item = "diamond", name = "Diamond", body = Hex(0x8FE6EE), edge = Hex(0x3C7F8E), glow = Hex(0x9DF6FF), warmth = 0.14f, guard = 30 },
            new Matter { id = "obsidian", item = "obsidian", name = "Obsidian", body = Hex(0x1E1A2C), edge = Hex(0x4D4270), glow = Hex(0x8A4DFF), warmth = 0.15f, guard = 34 },
            new Matter { id = "solar", item = "sunstone", name = "Solar", body = Hex(0xF08A24), edge = Hex(0x5A2A0A), glow = Hex(0xFFB347), warmth = 0.19f, guard = 32 },
            new Matter { id = "lunar", item = "lunar", name = "Lunar", body = Hex(0xD6DDE8), edge = Hex(0x66738C), glow = Hex(0x8FD6FF), warmth = 0.18f, guard = 38 },
            new Matter { id = "carax", item = "carax", name = "Carax", body = Hex(0x2A0C3C), edge = Hex(0xFF2E88), glow = Hex(0xFF2E88), warmth = 0.24f, guard = 60 }
        };

        /// <summary>What blades and points are made of. Stone will do for a start.</summary>
        public static readonly Matter[] Blades = new[] { new Matter { id = "stone", item = "stone", name = "Stone", body = Hex(0x8E949D), edge = Hex(0x565B64), guard = 8 } }.Concat(Armours).ToArray();

        /// <summary>The weapons, with how much wood and how much of their material each takes.</summary>
        static readonly (Grip grip, Shape shape, string name, string group, int wood, int cost, string about)[] Weapons =
        {
            (Grip.Sword, Shape.Sword, "sword", "Swords", 1, 4, "Quick, and good from either side."),
            (Grip.Axe, Shape.Axe, "battle axe", "Battle axes", 2, 4, "Slow and heavy."),
            (Grip.Spear, Shape.Spear, "spear", "Spears", 3, 2, "Quick thrusts from a long way off, straight ahead."),
            (Grip.Naginata, Shape.Naginata, "naginata", "Naginatas", 3, 3, "A curved blade on a long shaft. Reaches further than anything else, and sweeps to both sides."),
            (Grip.Scythe, Shape.Scythe, "scythe", "Scythes", 3, 4, "Slow, wide and hard to step around.")
        };

        /// <summary>From bare hands up. A better one breaks harder ore, and faster.</summary>
        public static readonly string[] Picks = { null, "pick.stone", "pick.metal", "pick.diamond", "pick.lunar", "pick.carax" };

        static Items()
        {
            void Add(string id, string name, int colour, Shape shape, string about) => all[id] = new Item { id = id, name = name, colour = Hex(colour), shape = shape, about = about };
            void Make(string makes, string group, Bench bench, params (string, int)[] needs) => Recipes.Add(new Recipe { makes = makes, group = group, bench = bench, needs = needs, elsewhere = needs.Any(n => n.Item1 == "carax") });

            Add("wood", "Wood", 0x9A6C42, Shape.Plank, "From trees and from supply crates.");
            Add("stone", "Stone", 0x8E949D, Shape.Lump, "From any rock. Hit it.");
            Add("cloth", "Cloth", 0xC9BFA8, Shape.Cloth, "From bushes and from supply crates.");
            Add("scrap", "Scrap metal", 0x7B8087, Shape.Plate, "From wrecks and supply crates. Three make a metal plate.");
            Add("coal", "Coal", 0x2B2D33, Shape.Lump, "Common in hills nearly everywhere.");
            Add("crystal", "Frost crystal", 0x9FE4FF, Shape.Gem, "Grows wherever it never thaws.");
            Add("iron", "Iron ore", 0xB58A70, Shape.Lump, "Common in rock. A furnace makes two metal plates of it.");
            Add("gold", "Gold", 0xF2C14E, Shape.Lump, "In dry hills and old mountains. Needs a metal pickaxe.");
            Add("lapis", "Lapis lazuli", 0x2C55D6, Shape.Lump, "In the high, dry heart of Asia, and in the Andes.");
            Add("emerald", "Emerald", 0x2BCB74, Shape.Gem, "Under green hills in the warm half of the world. Needs a metal pickaxe.");
            Add("ruby", "Ruby", 0xE02B4C, Shape.Gem, "In hot, green country. Needs a metal pickaxe.");
            Add("sapphire", "Sapphire", 0x3D7DFF, Shape.Gem, "In hot plains and river country. Needs a metal pickaxe.");
            Add("diamond", "Diamond", 0xB9F4FA, Shape.Gem, "In dry southern plains and in the far north. Needs a metal pickaxe.");
            Add("obsidian", "Obsidian", 0x3B3059, Shape.Gem, "Black volcanic glass. Mount Erebus threw plenty of it around the station. Needs a stone pickaxe.");
            Add("sunstone", "Sunstone", 0xFFA63D, Shape.Gem, "Lies in the hottest deserts, full of light. Needs a metal pickaxe. Solar walls and armour are made of it.");
            Add("lunar", "Lunar ore", 0xDCE6F5, Shape.Gem, "Pieces of the Moon that fell on the ice. Needs a diamond pickaxe.");
            Add("bedrock", "Bedrock", 0x44464E, Shape.Lump, "Where the highest mountains wear through. Needs a diamond pickaxe.");
            Add("carax", "Carax ore", 0xFF2E88, Shape.Gem, "The best there is. It is only found on Carax, at the heart of the galaxy, and takes a lunar pickaxe.");
            Add("plate", "Metal plate", 0xA9B4C2, Shape.Plate, "For machines, armour and metal walls.");

            Add("pick.stone", "Stone pickaxe", 0x8E949D, Shape.Pick, "Breaks crystal, iron and obsidian.");
            Add("pick.metal", "Metal pickaxe", 0xA9B4C2, Shape.Pick, "Breaks gold and gems.");
            Add("pick.diamond", "Diamond pickaxe", 0xB9F4FA, Shape.Pick, "Breaks lunar ore and bedrock.");
            Add("pick.lunar", "Lunar pickaxe", 0xDCE6F5, Shape.Pick, "Breaks everything on Earth in a blow or two.");
            Add("pick.carax", "Carax pickaxe", 0xFF2E88, Shape.Pick, "Nothing stands up to it.");

            Add("table", "Crafting table", 0x9A6C42, Shape.Goods, "Most things can only be made beside one.");
            Add("furnace", "Furnace", 0x6D727B, Shape.Goods, "Turns ore into metal.");
            Add("bed", "Bed", 0x9C3B3B, Shape.Goods, "Sleep in it at night, or take a nap by day.");
            Add("chest", "Chest", 0x8A5E34, Shape.Goods, "Keeps what you put into it.");
            Add("mannequin", "Mannequin", 0xB99A72, Shape.Goods, "Wears a set of armour until you want it.");
            Add("sign", "Sign", 0xA87B4B, Shape.Goods, "Says whatever you write on it.");
            Add("lantern", "Lantern", 0xFFB45A, Shape.Goods, "Light for a room or a doorstep.");
            Add("teleporter", "Teleporter", 0x4FC3FF, Shape.Goods, "Step from one to any other, however far away.");
            Add("thermal", "Thermal cell", 0x7FF0E0, Shape.Gem, "Gives your suit back half of its protection, in a storm, in the heat and in the cold.");
            Add("rover", "Rover", 0xD9A13A, Shape.Goods, "Six wheels and a warm cabin with room for two.");

            Add("lettuce", "Lettuce", 0x6FA03C, Shape.Goods, "From the garden. Better in a salad.");
            Add("tomato", "Tomato", 0xD23A2C, Shape.Goods, "From the garden, still warm from the sun.");
            Add("pumpkin", "Pumpkin", 0xDE7A22, Shape.Goods, "From the garden. Nobody eats it like that, but it makes a pie.");
            Add("salad", "Garden salad", 0x8CBF4A, Shape.Goods, "Fresh from your own garden.");
            Add("soup", "Tomato soup", 0xC8402A, Shape.Goods, "Hot, and with a second helping in the pot.");
            Add("pie", "Pumpkin pie", 0xD98A3A, Shape.Goods, "Somebody you know would walk a long way for this.");

            Make("plate", "Materials", Bench.Table, ("scrap", 3));
            Recipes.Add(new Recipe { makes = "plate", count = 2, group = "Materials", bench = Bench.Furnace, needs = new[] { ("iron", 1), ("coal", 1) } });
            Make("pick.stone", "Tools", Bench.Hands, ("wood", 2), ("stone", 3));
            Make("pick.metal", "Tools", Bench.Table, ("wood", 2), ("plate", 3));
            Make("pick.diamond", "Tools", Bench.Table, ("wood", 2), ("diamond", 3));
            Make("pick.lunar", "Tools", Bench.Table, ("plate", 2), ("lunar", 3));
            Make("pick.carax", "Tools", Bench.Table, ("plate", 2), ("carax", 3));
            Make("table", "For the camp", Bench.Hands, ("wood", 4), ("stone", 2), ("scrap", 2));
            Make("furnace", "For the camp", Bench.Table, ("stone", 8), ("scrap", 2));
            Make("teleporter", "For the camp", Bench.Table, ("plate", 4), ("crystal", 3), ("obsidian", 2));
            Make("rover", "For the camp", Bench.Table, ("plate", 12), ("scrap", 6), ("crystal", 4));
            Make("bed", "For the camp", Bench.Table, ("wood", 4), ("cloth", 3));
            Make("chest", "For the camp", Bench.Table, ("wood", 6));
            Make("mannequin", "For the camp", Bench.Table, ("wood", 4), ("cloth", 1));
            Make("sign", "For the camp", Bench.Hands, ("wood", 2));
            Make("lantern", "For the camp", Bench.Hands, ("wood", 1), ("scrap", 1), ("coal", 1));
            Make("thermal", "For the suit", Bench.Hands, ("crystal", 3));
            Make("salad", Kitchen, Bench.Kitchen, ("lettuce", 2), ("tomato", 1));
            Make("soup", Kitchen, Bench.Kitchen, ("tomato", 3));
            Make("pie", Kitchen, Bench.Kitchen, ("pumpkin", 1));
            foreach (var (grip, shape, name, group, wood, cost, about) in Weapons)
                foreach (var m in Blades)
                {
                    string id = Arms.Id(grip, m), trees = grip == Grip.Axe ? $" It fells a tree in {(Arms.Fells(grip, m) == 1 ? "one blow" : "two blows")}." : "";
                    all[id] = new Item { id = id, name = $"{m.name} {name}", colour = m.body, shape = shape, about = $"{about}{trees} Strikes for {Arms.Bite(grip, m)}." };
                    // Stone can be knapped anywhere, the rest takes a table.
                    Make(id, group, m.id == "stone" ? Bench.Hands : Bench.Table, ("wood", wood), (m.item, cost));
                }
            foreach (var (grip, m, name, about) in Arms.Named)
            {
                string id = Arms.Id(grip, m);
                all[id] = new Item { id = id, name = name, called = Arms.Titled.Contains(m.id) ? name : char.ToLowerInvariant(name[0]) + name.Substring(1), colour = m.glow.maxColorComponent > 0f ? m.glow : m.body, shape = grip == Grip.Rifle ? Shape.Rifle : Weapons.First(w => w.grip == grip).shape, about = $"{about} Strikes for {Arms.Bite(grip, m)}. There is only one." };
            }
            foreach (var m in Armours)
                for (int s = 0; s < Slots; s++)
                {
                    string id = Armour(s, m);
                    all[id] = new Item
                    {
                        id = id, name = $"{m.name} {SlotNames[s]}", colour = m.body, shape = SlotShapes[s],
                        about = $"Keeps out {m.warmth * 100f:0}% of a storm. A whole set keeps out {m.warmth * 400f:0}%."
                    };
                    Make(id, m.name + " armour", Bench.Table, (m.item, SlotCosts[s]));
                }
        }

        /// <summary>What is cooked, and how much of a suit's hundred percent each thing gives back to whoever eats it.</summary>
        public const string Kitchen = "From the kitchen";
        public static float Warms(string id) => id switch { "lettuce" => 4f, "tomato" => 6f, "salad" => 25f, "soup" => 40f, "pie" => 70f, _ => 0f };
        /// <summary>What a recipe has to be made at, after "you need".</summary>
        public static string Place(Bench bench) => bench == Bench.Table ? "a crafting table" : bench == Bench.Furnace ? "a furnace" : "a kitchen or a lit campfire";

        public static IEnumerable<Item> All => all.Values;
        public static Item Get(string id) => id != null && all.TryGetValue(id, out var item) ? item : new Item { id = id, name = "Unknown thing", about = "", colour = Color.grey };
        public static bool Exists(string id) => id != null && all.ContainsKey(id);
        public static string Name(string id) => Get(id).name;
        /// <summary>The same inside a sentence: "an iron sword", but "the Lion of Harbin".</summary>
        public static string Called(string id) => Get(id) is var item && !string.IsNullOrEmpty(item.called) ? item.called : item.name.ToLowerInvariant();

        public static string Armour(int slot, Matter of) => $"armour.{of.id}.{slot}";

        /// <summary>Which slot a piece of armour goes on and what it is made of. Slot -1 for anything else.</summary>
        public static (int slot, Matter matter) ArmourOf(string id)
        {
            if (string.IsNullOrEmpty(id) || !id.StartsWith("armour.")) return (-1, null);
            var parts = id.Split('.');
            var matter = parts.Length == 3 ? Array.Find(Armours, m => m.id == parts[1]) : null;
            return matter != null && int.TryParse(parts[2], out int slot) && slot >= 0 && slot < Slots ? (slot, matter) : (-1, null);
        }

        public static Matter Wall(string id) => Array.Find(Walls, m => m.id == id) ?? Walls[0];

        /// <summary>"4 wood, 2 stone".</summary>
        public static string List(IEnumerable<(string item, int count)> things) => string.Join(", ", things.Select(t => $"{t.count} {Called(t.item)}"));

        public static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
    }
}
