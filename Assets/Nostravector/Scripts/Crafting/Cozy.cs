using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What a piece hangs on, for those that do not stand on the ground.</summary>
    public enum Hang { No, Wall, Ceiling, Roof }

    /// <summary>One of the colours, pictures or plants a piece comes in.</summary>
    public class Tint
    {
        public string id, name;
        public Color colour;
        /// <summary>For flowers: every colour there is among them.</summary>
        public int[] mixed;
    }

    /// <summary>One step of something large. What it takes is paid when it begins.</summary>
    public class BuildStage
    {
        public string name;
        public (string item, int count)[] needs;
    }

    /// <summary>A light that something throws: where, in the frame of its site, in what colour, how strong and how far.</summary>
    public struct Glow
    {
        public Vector3 at;
        public Color colour;
        public float power, range;
        public bool flickers;
    }

    /// <summary>
    /// Everything that makes a shelter a home: sloping roofs and glass, furniture, lamps, the garden, and the two big ones that go up in
    /// stages. All of it is built right out of the bag, without a crafting table, and gives everything back. How it looks is in CozyShapes.cs.
    /// </summary>
    public static class Cozy
    {
        static Color H(int rgb) => Items.Hex(rgb);
        static (string, int)[] Of(params (string, int)[] needs) => needs;

        // ------------------------------------------------------------ what it comes in

        static readonly Tint[] Fabrics =
        {
            new Tint { id = "teal", name = "teal", colour = H(0x2F6F73) }, new Tint { id = "rust", name = "rust", colour = H(0xA9684C) }, new Tint { id = "mustard", name = "mustard", colour = H(0xD2A03C) },
            new Tint { id = "plum", name = "plum", colour = H(0x6B3F63) }, new Tint { id = "forest", name = "forest green", colour = H(0x3F6B46) }, new Tint { id = "navy", name = "navy", colour = H(0x2C3F63) },
            new Tint { id = "linen", name = "linen", colour = H(0xD9CFBC) }, new Tint { id = "rose", name = "rose", colour = H(0xC07C86) }
        };
        static readonly Tint[] Planks = { new Tint { id = "honey", name = "honey oak", colour = H(0xA9794A) }, new Tint { id = "white", name = "white", colour = H(0xE2DACA) }, new Tint { id = "walnut", name = "walnut", colour = H(0x5E4029) }, new Tint { id = "sage", name = "sage green", colour = H(0x7C9070) }, new Tint { id = "sky", name = "sky blue", colour = H(0x6F93AE) } };
        /// <summary>Fences are white before they are anything else.</summary>
        static readonly Tint[] Pickets = { Planks[1], Planks[0], Planks[2], Planks[3], Planks[4] };
        static readonly Tint[] Blooms =
        {
            new Tint { id = "meadow", name = "meadow flowers", colour = H(0xE8506A), mixed = new[] { 0xE8506A, 0xF4E3EC, 0xE68A2E, 0x8C6BD1, 0xF2C14E, 0x5A83E0 } },
            new Tint { id = "red", name = "poppies", colour = H(0xD8382E), mixed = new[] { 0xD8382E, 0xE8506A, 0xC22A3E } },
            new Tint { id = "blue", name = "cornflowers", colour = H(0x5A83E0), mixed = new[] { 0x5A83E0, 0x8C6BD1, 0xB9C8F4 } },
            new Tint { id = "white", name = "daisies", colour = H(0xF4EEE6), mixed = new[] { 0xF7F3EA, 0xF4E3EC, 0xFBF6DC } },
            new Tint { id = "gold", name = "marigolds", colour = H(0xF2A93C), mixed = new[] { 0xF2C14E, 0xE68A2E, 0xF0D060 } }
        };
        static readonly Tint[] Crops = { new Tint { id = "lettuce", name = "lettuce", colour = H(0x6FA03C) }, new Tint { id = "tomato", name = "tomatoes", colour = H(0xD23A2C) }, new Tint { id = "pumpkin", name = "pumpkins", colour = H(0xDE7A22) } };
        static readonly Tint[] Pictures = { new Tint { id = "carax", name = "a ringed world" }, new Tint { id = "valley", name = "a desert valley" }, new Tint { id = "coast", name = "a green coast" }, new Tint { id = "night", name = "the southern lights" } };
        static readonly Tint[] Stones = { new Tint { id = "flag", name = "sandstone", colour = H(0xA39C8E) }, new Tint { id = "slate", name = "slate", colour = H(0x666E7A) }, new Tint { id = "brick", name = "brick", colour = H(0x96604A) } };

        public const string House = "House", Inside = "Inside", Light = "Light", Garden = "Garden", Big = "Big builds", Yours = "From your bag";
        /// <summary>The order in which they come up while building.</summary>
        public static readonly string[] Groups = { House, Inside, Light, Garden, Big, Yours };

        // ------------------------------------------------------------ the pieces

        public static readonly PieceKind[] Kinds =
        {
            new PieceKind { id = "gable", name = "Sloping roof", cost = 3, snap = Snap.Cell, pitched = true, about = "Every row of them becomes one roof by itself, with its ridge in the middle and a gable at each end. Turn one to have the ridge run the other way. It may also go on top of a flat roof." },
            new PieceKind { id = "pane", name = "Glass wall", cost = 2, snap = Snap.Edge, closes = true, about = "Glass from the floor to the roof, in a frame of whatever you build with." },
            new PieceKind { id = "glassroof", name = "Glass roof", cost = 2, snap = Snap.Cell, pitched = true, glass = true, about = "Slopes like the other one. What grows under it is ready in half the time." },
            new PieceKind { id = "chimney", name = "Chimney", snap = Snap.Free, hang = Hang.Roof, square = true, room = new Vector2(0.62f, 0.55f), high = 1.4f, needs = Of(("stone", 6)), about = "Goes on any roof, and is always a little higher than the ridge." },
            new PieceKind { id = "flowerbox", name = "Flower box", snap = Snap.Free, hang = Hang.Wall, room = new Vector2(0.85f, 0.15f), high = 0.5f, needs = Of(("wood", 2)), tints = Blooms, about = "Hangs under a window, on a wall or on a railing." },

            new PieceKind { id = "sofa", name = "Sofa", group = Inside, snap = Snap.Free, against = true, room = new Vector2(1.15f, 0.48f), high = 0.95f, needs = Of(("wood", 4), ("cloth", 5)), tints = Fabrics, seats = Row(3, 0.63f, 0f, 0.52f), about = "Room for three." },
            new PieceKind { id = "armchair", name = "Armchair", group = Inside, snap = Snap.Free, against = true, room = new Vector2(0.53f, 0.48f), high = 0.95f, needs = Of(("wood", 2), ("cloth", 3)), tints = Fabrics, seats = Row(1, 0f, 0f, 0.52f), about = "The best seat in the house, next to a fire." },
            new PieceKind { id = "hearth", name = "Fireplace", group = Inside, snap = Snap.Free, against = true, room = new Vector2(1.15f, 0.4f), high = 2.78f, needs = Of(("stone", 12), ("coal", 1)), burns = true, about = "Lights the room, warms your suit, and people gather round it. Put it out or light it with E." },
            new PieceKind { id = "rug", name = "Rug", group = Inside, snap = Snap.Free, flat = true, room = new Vector2(1.5f, 1.05f), high = 0.03f, needs = Of(("cloth", 4)), tints = Fabrics, about = "Furniture can stand on it." },
            new PieceKind { id = "bookshelf", name = "Bookshelf", group = Inside, snap = Snap.Free, against = true, room = new Vector2(0.78f, 0.19f), high = 2.35f, needs = Of(("wood", 5), ("cloth", 1)), tints = Planks, about = "Somebody has read all of these. Perhaps." },
            new PieceKind { id = "coffeetable", name = "Coffee table", group = Inside, snap = Snap.Free, room = new Vector2(0.5f, 0.5f), high = 0.44f, needs = Of(("wood", 2)), tints = Planks, about = "For books and for feet." },
            new PieceKind { id = "diningtable", name = "Dining table", group = Inside, snap = Snap.Free, room = new Vector2(1f, 0.5f), high = 0.8f, needs = Of(("wood", 4), ("cloth", 1)), tints = Planks, about = "Laid for four." },
            new PieceKind { id = "chair", name = "Chair", group = Inside, snap = Snap.Free, room = new Vector2(0.24f, 0.24f), high = 0.96f, needs = Of(("wood", 2)), tints = Fabrics, seats = Row(1, 0f, 0.02f, 0.51f), about = "Goes to a dining table by itself." },
            new PieceKind { id = "kitchen", name = "Kitchen", group = Inside, snap = Snap.Free, against = true, room = new Vector2(1.38f, 0.33f), high = 1f, needs = Of(("wood", 5), ("stone", 4), ("plate", 1)), tints = new[] { Fabrics[0], Fabrics[6], Fabrics[4], Fabrics[5], Fabrics[1] }, about = "A sink, a stove and room to work. Cook what the garden gives." },
            new PieceKind { id = "picture", name = "Picture", group = Inside, snap = Snap.Free, hang = Hang.Wall, room = new Vector2(0.52f, 0.04f), high = 0.8f, needs = Of(("wood", 1), ("cloth", 1)), tints = Pictures, about = "Hangs on any wall, as high as you look." },
            new PieceKind { id = "plant", name = "Pot plant", group = Inside, snap = Snap.Free, room = new Vector2(0.24f, 0.24f), high = 0.5f, needs = Of(("stone", 1), ("cloth", 1)), tints = new[] { Fabrics[1], Fabrics[6], Fabrics[0], Fabrics[5] }, about = "Green all year, whatever it is like outside." },

            new PieceKind { id = "hanging", name = "Hanging lamp", group = Light, snap = Snap.Free, hang = Hang.Ceiling, lamp = true, room = new Vector2(0.25f, 0.25f), high = 0.9f, needs = Of(("scrap", 1), ("cloth", 1), ("coal", 1)), tints = Fabrics, about = "Hangs from the roof above you, over the spot you look at." },
            new PieceKind { id = "streetlamp", name = "Street lamp", group = Light, snap = Snap.Free, lamp = true, room = new Vector2(0.2f, 0.2f), high = 3.1f, needs = Of(("scrap", 3), ("coal", 1)), about = "For a path, a square or the way home." },
            new PieceKind { id = "strings", name = "String lights", group = Light, snap = Snap.Edge, layer = 1, lamp = true, needs = Of(("scrap", 1), ("cloth", 1)), about = "Little bulbs along the edge of a roof, in front of a wall or a porch." },
            new PieceKind { id = "festoon", name = "Lights on poles", group = Light, snap = Snap.Free, lamp = true, joins = 4f, room = new Vector2(2f, 0.08f), high = 2.6f, needs = Of(("wood", 2), ("scrap", 1)), about = "The same bulbs between two poles of their own. The next ones join on." },

            new PieceKind { id = "fence", name = "Fence", group = Garden, snap = Snap.Free, joins = 3f, room = new Vector2(1.5f, 0.06f), high = 1.1f, needs = Of(("wood", 2)), tints = Pickets, about = "The next one joins on, straight or round the corner." },
            new PieceKind { id = "gate", name = "Garden gate", group = Garden, snap = Snap.Free, joins = 1.5f, room = new Vector2(0.75f, 0.06f), high = 2.3f, needs = Of(("wood", 2)), tints = Pickets, about = "A way through the fence, under an arch." },
            new PieceKind { id = "hedge", name = "Hedge", group = Garden, snap = Snap.Free, joins = 3f, room = new Vector2(1.5f, 0.34f), high = 1f, needs = Of(("cloth", 2)), about = "Joins on like a fence, and is softer to fall into." },
            new PieceKind { id = "flowerbed", name = "Flower bed", group = Garden, snap = Snap.Free, joins = 2.4f, raised = true, room = new Vector2(1.2f, 0.5f), high = 0.3f, needs = Of(("stone", 2)), tints = Blooms, about = "In a ring of stones. They flower everywhere, even in the snow." },
            new PieceKind { id = "vegetables", name = "Vegetable bed", group = Garden, snap = Snap.Free, raised = true, room = new Vector2(0.9f, 1.25f), high = 0.34f, needs = Of(("wood", 3)), tints = Crops, grows = true, about = "Ready to pick about twenty minutes after you plant it, and again after that. Under a glass roof it takes ten. They go on growing while you are away." },
            new PieceKind { id = "path", name = "Garden path", group = Garden, snap = Snap.Free, joins = 1.5f, flat = true, room = new Vector2(0.75f, 0.7f), high = 0.03f, needs = Of(("stone", 1)), tints = Stones, about = "Joins on to itself, one step at a time." },
            new PieceKind { id = "pond", name = "Pond", group = Garden, snap = Snap.Free, flat = true, raised = true, room = new Vector2(3.1f, 3.1f), high = 0.06f, needs = Of(("stone", 8)), about = "With water lilies. It is not deep." },
            new PieceKind { id = "bridge", name = "Garden bridge", group = Garden, snap = Snap.Free, square = true, raised = true, over = true, room = new Vector2(3.6f, 0.65f), high = 1f, needs = Of(("wood", 6)), tints = new[] { new Tint { id = "red", name = "red", colour = H(0x8C5240) }, Planks[1], Planks[2], Planks[3] }, about = "Just long enough for the pond, and for the picture." },
            new PieceKind { id = "campfire", name = "Campfire", group = Garden, snap = Snap.Free, burns = true, room = new Vector2(0.8f, 0.8f), high = 0.62f, needs = Of(("stone", 3), ("wood", 2)), about = "Everybody who lives with you comes and sits down by it. Warms your suit, and you can cook on it." },
            new PieceKind { id = "gardenchair", name = "Garden chair", group = Garden, snap = Snap.Free, faces = true, room = new Vector2(0.42f, 0.4f), high = 1f, needs = Of(("wood", 2)), tints = Fabrics, seats = Row(1, 0f, -0.02f, 0.46f), about = "Turns to the fire when there is one." },
            new PieceKind { id = "bench", name = "Bench", group = Garden, snap = Snap.Free, against = true, faces = true, room = new Vector2(0.86f, 0.33f), high = 1f, needs = Of(("wood", 3)), tints = Planks, seats = Row(2, 0.8f, 0f, 0.48f), about = "For two, on a porch or by a fire." },

            new PieceKind
            {
                id = "spheres", name = "Planet fountain", group = Big, snap = Snap.Free, lamp = true, raised = true, room = new Vector2(2.5f, 2.5f), high = 0.8f, about = "A fountain under a model of the planets that turns by itself, round a light that floats. It goes up in four stages.",
                stages = new[] { new BuildStage { name = "the basin", needs = Of(("stone", 20)) }, new BuildStage { name = "the plinth and the water", needs = Of(("stone", 14), ("crystal", 3)) }, new BuildStage { name = "the rings", needs = Of(("plate", 10)) }, new BuildStage { name = "the light and its planets", needs = Of(("crystal", 5), ("obsidian", 3), ("coal", 4)) } }
            },
            new PieceKind
            {
                id = "moongate", name = "Moon gate", group = Big, snap = Snap.Free, square = true, raised = true, room = new Vector2(3.5f, 0.35f), high = 4f, about = "A round gate of cut stone, large enough to walk through. It goes up in three stages.",
                stages = new[] { new BuildStage { name = "the foundations", needs = Of(("stone", 12)) }, new BuildStage { name = "the ring", needs = Of(("stone", 20)) }, new BuildStage { name = "the roses on it", needs = Of(("cloth", 8), ("wood", 2)) } }
            }
        };

        static Vector3[] Row(int count, float apart, float z, float high)
        {
            var row = new Vector3[count];
            for (int i = 0; i < count; i++) row[i] = new Vector3((i - (count - 1) * 0.5f) * apart, high, z);
            return row;
        }

        // ------------------------------------------------------------ what it takes

        /// <summary>What goes into the next stage of something large, or null when it is finished.</summary>
        public static BuildStage Next(Placed p) => Pieces.Get(p.kind)?.stages is BuildStage[] all && p.stage + 1 < all.Length ? all[p.stage + 1] : null;

        /// <summary>Everything that has gone into a piece so far.</summary>
        public static IEnumerable<(string item, int count)> Spent(Placed p)
        {
            var kind = Pieces.Get(p.kind);
            if (kind == null) yield break;
            if (kind.Building) yield return (Items.Wall(p.matter).item, kind.cost);
            if (kind.needs != null) foreach (var n in kind.needs) yield return n;
            if (kind.stages != null) for (int i = 0; i <= p.stage && i < kind.stages.Length; i++) foreach (var n in kind.stages[i].needs) yield return n;
        }

        public static Tint TintOf(PieceKind kind, string id) => kind?.tints == null ? null : Array.Find(kind.tints, t => t.id == id) ?? kind.tints[0];
        public static Tint TintOf(Placed p) => TintOf(Pieces.Get(p.kind), p.matter);

        // ------------------------------------------------------------ what grows

        /// <summary>Minutes until a bed is ready, by the real clock.</summary>
        const double Ripens = 20.0;
        public const int Ripe = 3;

        /// <summary>0 for just planted, 1 for ready.</summary>
        public static float Grown(Placed p, DateTime utc, bool glass)
        {
            if (p.since <= 0) return 0f;
            double minutes = (utc.Ticks - p.since) / (double)TimeSpan.TicksPerMinute;
            return Mathf.Clamp01((float)(minutes / (glass ? Ripens * 0.5 : Ripens)));
        }

        public static int MinutesLeft(Placed p, DateTime utc, bool glass) => Mathf.Max(1, Mathf.CeilToInt((float)((glass ? Ripens * 0.5 : Ripens) * (1f - Grown(p, utc, glass)))));

        /// <summary>How many a bed gives, and of what.</summary>
        public static (string item, int count) Crop(Placed p) => TintOf(p).id switch { "tomato" => ("tomato", 6), "pumpkin" => ("pumpkin", 2), _ => ("lettuce", 4) };

        // ------------------------------------------------------------ what shines

        static readonly Color Bulb = H(0xFFB45A), Fire = H(0xFF8034), Lamp = new Color(1f, 0.66f, 0.34f), Coals = new Color(1f, 0.50f, 0.20f);

        /// <summary>The light a piece throws, in the frame of its site, or null for none.</summary>
        public static Glow? Shines(Placed p)
        {
            if (p.off) return null;
            float a = p.turn * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            Glow At(float y, float z, Color colour, float power, float range, bool flickers = false) =>
                new Glow { at = new Vector3(p.x + s * z, p.y + y, p.z + c * z), colour = colour, power = power, range = range, flickers = flickers };
            switch (p.kind)
            {
                case "lantern": return At(0.35f, 0f, Lamp, 2.1f, 9f, true);
                case "furnace": return At(0.6f, -0.7f, Coals, 2.6f, 9f, true);
                case "hearth": return At(0.8f, -0.75f, Fire, 4.2f, 10f, true);
                case "campfire": return At(0.95f, 0f, Fire, 4.4f, 12f, true);
                case "hanging": return At(-0.75f, 0f, Bulb, 2.8f, 8f);
                case "streetlamp": return At(2.75f, 0f, Bulb, 3.2f, 11f);
                case "strings": return At(2.35f, -0.35f, Bulb, 1.3f, 6f);
                case "festoon": return At(2.1f, 0f, Bulb, 1.5f, 7f);
                case "spheres": return p.stage >= 3 ? At(3.35f, 0f, H(0xFFC46B), 4.6f, 14f) : p.stage >= 1 ? At(0.7f, 0f, Pieces.Cyan, 1.2f, 5f) : (Glow?)null;
                default: return null;
            }
        }

        /// <summary>A fire that is lit: people gather round it, and it warms a suit.</summary>
        public static bool Warm(Placed p) => !p.off && (p.kind == "hearth" || p.kind == "campfire" || p.kind == "furnace");
        /// <summary>It can be put out and lit again.</summary>
        public static bool Switches(PieceKind kind) => kind != null && (kind.burns || kind.lamp && kind.stages == null) || kind?.id == "lantern";

        // ------------------------------------------------------------ how solid it is

        /// <summary>The blocks of one piece. Add turns them by quarters, Square makes one of the whole piece at whatever angle it stands.</summary>
        public static bool Blocks(Placed p, PieceKind kind, Action<float, float, float, float, float, float, int> add, Action<float, float> row)
        {
            if (kind.pitched) { p.pitch.Blocks(add); return true; }
            switch (p.kind)
            {
                case "pane": add(-1.5f, 1.5f, 0f, 2.8f, -0.06f, 0.06f, 0); return true;
                case "strings": case "picture": case "flowerbox": case "hanging": return true;
                case "chimney": add(-0.55f, 0.55f, -0.2f, p.pitch.top, -0.5f, 0.5f, 0); return true;
                case "festoon": row(0.1f, 2f); return true;
                case "gate": row(0.1f, 0.68f); return true;
                case "bridge":
                    for (int i = 0; i < 4; i++)
                    {
                        float x0 = -3.5f + i * 0.875f, x1 = x0 + 0.875f, y0 = CozyShapes.Arch(x0), y1 = CozyShapes.Arch(x1);
                        add(x0, x1, y0, y1, -0.6f, 0.6f, 2);
                        add(-x1, -x0, y0, y1, -0.6f, 0.6f, 4);
                        foreach (float s in new[] { -0.6f, 0.6f }) { add(x0, x1, y0, y1 + 0.75f, s - 0.04f, s + 0.04f, 0); add(-x1, -x0, y0, y1 + 0.75f, s - 0.04f, s + 0.04f, 0); }
                    }
                    return true;
                case "spheres":
                    // A disc out of three boxes, and what stands in the middle of it
                    add(-2.4f, 2.4f, -0.6f, 0.66f, -0.95f, 0.95f, 0); add(-0.95f, 0.95f, -0.6f, 0.66f, -2.4f, 2.4f, 0); add(-1.78f, 1.78f, -0.6f, 0.66f, -1.78f, 1.78f, 0);
                    if (p.stage >= 1) add(-0.8f, 0.8f, 0.6f, p.stage >= 2 ? 4.6f : 1.8f, -0.8f, 0.8f, 0);
                    return true;
                case "moongate":
                    foreach (float s in new[] { -1f, 1f })
                    {
                        void Side(float near, float far, float y0, float y1) => add(s < 0f ? -far : near, s < 0f ? -near : far, y0, y1, -0.3f, 0.3f, 0);
                        if (p.stage == 0) { Side(1.3f, 3.5f, -0.5f, 0.62f); continue; }
                        Side(1.3f, 3.5f, -0.5f, 0.9f); Side(1.8f, 2.9f, 0.9f, 2.2f);
                    }
                    if (p.stage >= 1) add(-1.8f, 1.8f, 3.2f, 3.8f, -0.3f, 0.3f, 0);
                    return true;
            }
            return kind.flat;
        }

        /// <summary>For whatever nobody can bump into: what to point at so that it can be taken down.</summary>
        public static Block Outline(Placed p, PieceKind kind)
        {
            float a = p.turn * Mathf.Deg2Rad, c = Mathf.Abs(Mathf.Cos(a)), s = Mathf.Abs(Mathf.Sin(a)), low = p.y, high = p.y + Mathf.Max(kind.high, 0.06f);
            var room = kind.room;
            if (p.kind == "strings") { room = new Vector2(1.5f, 0.14f); low = p.y + 2.45f; high = p.y + 2.8f; }
            else if (p.kind == "hanging") { low = p.y - kind.high; high = p.y; }
            else if (p.kind == "picture") { low = p.y - 0.4f; high = p.y + 0.4f; }
            else if (p.kind == "lantern") { room = new Vector2(0.15f, 0.15f); high = p.y + 0.45f; }
            float w = room.x * c + room.y * s, d = room.x * s + room.y * c;
            return new Block { x0 = p.x - w, x1 = p.x + w, y0 = low, y1 = high, z0 = p.z - d, z1 = p.z + d };
        }
    }
}
