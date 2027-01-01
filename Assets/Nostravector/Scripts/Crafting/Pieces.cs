using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Where a piece goes: in the middle of a cell of the grid, on the line between two, on a corner, or anywhere.</summary>
    public enum Snap { Cell, Edge, Corner, Free }

    public class PieceKind
    {
        public string id, name, about;
        public Snap snap;
        /// <summary>How much of its material a piece of building takes. 0 for furniture, which is made at a table first.</summary>
        public int cost;
        /// <summary>Half as wide and half as deep as the room it needs, for furniture.</summary>
        public Vector2 room;
        public float high;
        public bool Building => cost > 0;
        /// <summary>Closes the side of a cell it stands on.</summary>
        public bool closes;

        /// <summary>Under which heading it comes while building.</summary>
        public string group = Cozy.House;
        /// <summary>What it is built from on the spot, without a table. Null for whatever comes out of the bag in one piece.</summary>
        public (string item, int count)[] needs;
        /// <summary>For something large that goes up step by step, in place of needs.</summary>
        public BuildStage[] stages;
        public bool Bagged => cost == 0 && needs == null && stages == null;
        /// <summary>The colours it comes in. The name of the one it has is kept where the others keep their material.</summary>
        public Tint[] tints;
        /// <summary>Hangs on a wall, under a roof or sits on top of one.</summary>
        public Hang hang;
        /// <summary>Two pieces on the same edge do not mind each other when these differ.</summary>
        public int layer;
        /// <summary>A roof that slopes. And one made of glass.</summary>
        public bool pitched, glass;
        /// <summary>Turns by quarters only.</summary>
        public bool square;
        /// <summary>Goes with its back to a wall when there is one.</summary>
        public bool against;
        /// <summary>Turns to a fire when there is one.</summary>
        public bool faces;
        /// <summary>Lies flat: furniture can stand on it, and everybody walks over it.</summary>
        public bool flat;
        /// <summary>Sits on uneven ground without showing what is under it.</summary>
        public bool raised;
        /// <summary>Spans whatever is under it.</summary>
        public bool over;
        /// <summary>How long it is when the next one joins on to its end. 0 when it does not.</summary>
        public float joins;
        /// <summary>A fire, a lamp, and something that grows.</summary>
        public bool burns, lamp, grows;
        /// <summary>Where somebody can sit, how high, in the frame of the piece. They look where its front is.</summary>
        public Vector3[] seats;
    }

    /// <summary>Something solid, in the frame of its site. A ramp rises along one of the four ways.</summary>
    public struct Block
    {
        public float x0, x1, y0, y1, z0, z1;
        /// <summary>0 flat; 1 to 4 rises towards +z, +x, -z, -x.</summary>
        public int ramp;

        public float TopAt(float x, float z)
        {
            if (ramp == 0) return y1;
            float t = ramp == 1 ? (z - z0) / (z1 - z0) : ramp == 2 ? (x - x0) / (x1 - x0) : ramp == 3 ? (z1 - z) / (z1 - z0) : (x1 - x) / (x1 - x0);
            return y0 + (y1 - y0) * Mathf.Clamp01(t);
        }
    }

    /// <summary>Everything that can be put up, how solid it is, and how it looks.</summary>
    public static class Pieces
    {
        /// <summary>The side of a cell and the height of a storey, in metres.</summary>
        public const float Cell = 3f, Storey = 3f;
        const float Thick = 0.2f, Under = 2.8f, Half = Cell * 0.5f;

        static readonly PieceKind[] First =
        {
            new PieceKind { id = "floor", name = "Floor", cost = 3, snap = Snap.Cell, about = "Start with one. Everything else lines up with it." },
            new PieceKind { id = "wall", name = "Wall", cost = 3, snap = Snap.Edge, closes = true, about = "Stands on the edge of a floor." },
            new PieceKind { id = "doorway", name = "Doorway", cost = 2, snap = Snap.Edge, closes = true, about = "An open way in." },
            new PieceKind { id = "door", name = "Door", cost = 3, snap = Snap.Edge, closes = true, about = "Opens by itself when somebody comes up to it." },
            new PieceKind { id = "window", name = "Window", cost = 3, snap = Snap.Edge, closes = true, about = "A wall you can see through." },
            new PieceKind { id = "roof", name = "Roof", cost = 3, snap = Snap.Cell, about = "Lies on the walls. The next storey can stand on it." },
            new PieceKind { id = "stairs", name = "Stairs", cost = 4, snap = Snap.Cell, about = "Up one storey, away from you." },
            new PieceKind { id = "pillar", name = "Pillar", cost = 1, snap = Snap.Corner, about = "Holds up a corner." },
            new PieceKind { id = "railing", name = "Railing", cost = 1, snap = Snap.Edge, about = "For balconies and bridges." },
            new PieceKind { id = "table", name = "Crafting table", group = Cozy.Yours, snap = Snap.Free, against = true, room = new Vector2(0.75f, 0.45f), high = 0.95f },
            new PieceKind { id = "furnace", name = "Furnace", group = Cozy.Yours, snap = Snap.Free, against = true, room = new Vector2(0.55f, 0.5f), high = 1.3f },
            new PieceKind { id = "bed", name = "Bed", group = Cozy.Yours, snap = Snap.Free, against = true, room = new Vector2(0.55f, 1.1f), high = 0.55f },
            new PieceKind { id = "chest", name = "Chest", group = Cozy.Yours, snap = Snap.Free, against = true, room = new Vector2(0.5f, 0.32f), high = 0.65f },
            new PieceKind { id = "mannequin", name = "Mannequin", group = Cozy.Yours, snap = Snap.Free, room = new Vector2(0.34f, 0.3f), high = 1.8f },
            new PieceKind { id = "sign", name = "Sign", group = Cozy.Yours, snap = Snap.Free, room = new Vector2(0.7f, 0.1f), high = 1.7f },
            new PieceKind { id = "lantern", name = "Lantern", group = Cozy.Yours, snap = Snap.Free, room = new Vector2(0.14f, 0.14f), high = 0.45f },
            new PieceKind { id = "teleporter", name = "Teleporter", group = Cozy.Yours, snap = Snap.Free, room = new Vector2(1.25f, 1.25f), high = 0.16f },
            new PieceKind { id = "rover", name = "Rover", group = Cozy.Yours, snap = Snap.Free, room = new Vector2(1.3f, 2.2f), high = 2f }
        };

        /// <summary>All of them, one heading after the other.</summary>
        public static readonly PieceKind[] All = Sorted();

        static PieceKind[] Sorted()
        {
            var all = new List<PieceKind>();
            foreach (string group in Cozy.Groups)
            {
                foreach (var k in First) if (k.group == group) all.Add(k);
                foreach (var k in Cozy.Kinds) if (k.group == group) all.Add(k);
            }
            return all.ToArray();
        }

        static Dictionary<string, PieceKind> known;
        public static PieceKind Get(string id)
        {
            if (known == null) { known = new Dictionary<string, PieceKind>(); foreach (var k in All) known[k.id] = k; }
            return id != null && known.TryGetValue(id, out var kind) ? kind : null;
        }

        // ------------------------------------------------------------ how solid they are

        /// <summary>The blocks of one piece, turned and moved to where it stands in its site.</summary>
        public static void Blocks(Placed p, List<Block> into)
        {
            void Add(float x0, float x1, float y0, float y1, float z0, float z1, int ramp = 0)
            {
                int quarter = Quarter(p.turn);
                Block b;
                if (quarter == 0) b = new Block { x0 = x0, x1 = x1, z0 = z0, z1 = z1 };
                else if (quarter == 1) b = new Block { x0 = z0, x1 = z1, z0 = -x1, z1 = -x0 };
                else if (quarter == 2) b = new Block { x0 = -x1, x1 = -x0, z0 = -z1, z1 = -z0 };
                else b = new Block { x0 = -z1, x1 = -z0, z0 = x0, z1 = x1 };
                b.x0 += p.x; b.x1 += p.x; b.z0 += p.z; b.z1 += p.z;
                b.y0 = y0 + p.y; b.y1 = y1 + p.y;
                b.ramp = ramp == 0 ? 0 : (ramp - 1 + quarter) % 4 + 1;
                into.Add(b);
            }
            var kind = Get(p.kind);
            if (kind == null) return;
            // Two posts at the ends of something, whichever way it stands.
            void Row(float half, float at)
            {
                float r = p.turn * Mathf.Deg2Rad;
                foreach (float s in new[] { -at, at })
                {
                    float x = p.x + Mathf.Cos(r) * s, z = p.z - Mathf.Sin(r) * s;
                    into.Add(new Block { x0 = x - half, x1 = x + half, y0 = p.y - 0.5f, y1 = p.y + kind.high, z0 = z - half, z1 = z + half });
                }
            }
            if (Cozy.Blocks(p, kind, Add, Row)) return;
            const float t = Thick * 0.5f;
            switch (p.kind)
            {
                case "floor": case "roof": Add(-Half, Half, p.kind == "floor" && p.y < 0.5f ? -2.6f : -Thick, 0f, -Half, Half); break;
                case "wall": case "window": Add(-Half, Half, 0f, Under, -t, t); break;
                case "doorway": case "door":
                    Add(-Half, -0.62f, 0f, Under, -t, t);
                    Add(0.62f, Half, 0f, Under, -t, t);
                    Add(-0.62f, 0.62f, 2.25f, Under, -t, t);
                    break;
                case "stairs": Add(-1.3f, 1.3f, 0f, Storey, -Half, Half, 1); break;
                case "pillar": Add(-0.18f, 0.18f, 0f, Under, -0.18f, 0.18f); break;
                case "railing": Add(-Half, Half, 0f, 1f, -0.06f, 0.06f); break;
                case "teleporter": Add(-1.05f, 1.05f, 0f, 0.14f, -1.05f, 1.05f); break;
                case "lantern": case "rover": break;
                default:
                    // Furniture stands at any angle; its block is as large as the turned shape. Something long gets several along its length.
                    float a = p.turn * Mathf.Deg2Rad, c = Mathf.Abs(Mathf.Cos(a)), s = Mathf.Abs(Mathf.Sin(a)), low = p.y - (kind.raised || kind.joins > 0f ? 0.5f : 0f);
                    int parts = Mathf.Min(c, s) < 0.05f || kind.room.x < kind.room.y * 1.9f ? 1 : Mathf.Min(8, Mathf.CeilToInt(kind.room.x / kind.room.y));
                    float half = kind.room.x / parts, w = half * c + kind.room.y * s, d = half * s + kind.room.y * c;
                    for (int i = 0; i < parts; i++)
                    {
                        float u = (2 * i + 1 - parts) * half, x = p.x + Mathf.Cos(a) * u, z = p.z - Mathf.Sin(a) * u;
                        into.Add(new Block { x0 = x - w, x1 = x + w, y0 = low, y1 = p.y + kind.high, z0 = z - d, z1 = z + d });
                    }
                    break;
            }
        }

        public static int Quarter(float turn) => ((Mathf.RoundToInt(turn / 90f) % 4) + 4) % 4;

        // ------------------------------------------------------------ how they look

        struct Style { public float wide, high, gap, grain, relief; public bool bond; }

        static Style Of(string matter) => matter switch
        {
            "wood" => new Style { wide = 0.27f, high = 9f, gap = 0.012f, grain = 0.17f, relief = 0.012f },
            "stone" => new Style { wide = 0.62f, high = 0.34f, gap = 0.022f, grain = 0.15f, relief = 0.022f, bond = true },
            "metal" => new Style { wide = 1f, high = 0.93f, gap = 0.02f, grain = 0.05f, relief = 0.004f },
            "solar" => new Style { wide = 0.5f, high = 0.466f, gap = 0.028f, grain = 0.12f, relief = 0f },
            "lunar" => new Style { wide = 1.5f, high = 0.7f, gap = 0.016f, grain = 0.04f, relief = 0.004f, bond = true },
            "obsidian" => new Style { wide = 0.75f, high = 0.93f, gap = 0.014f, grain = 0.30f, relief = 0.03f, bond = true },
            _ => new Style { wide = 1f, high = 0.7f, gap = 0.03f, grain = 0.20f, relief = 0.045f, bond = true }
        };

        /// <summary>A pane in the x-y plane of the pen: a dark core with rows of planks, stones or panels on both sides.</summary>
        static void Pane(Pen pen, Matter m, float x0, float x1, float y0, float y1, float thick)
        {
            var s = Of(m.id);
            pen.Paint(m.edge).Box((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, 0f, x1 - x0, y1 - y0, thick * 0.72f);
            int rows = Mathf.Max(1, Mathf.RoundToInt((y1 - y0) / s.high));
            float h = (y1 - y0) / rows;
            for (int r = 0; r < rows; r++)
            {
                int across = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / s.wide));
                float w = (x1 - x0) / across, start = x0 - (s.bond && (r & 1) == 1 && across > 1 ? w * 0.5f : 0f);
                for (int c = 0; c <= across; c++)
                {
                    float a = Mathf.Max(start + c * w, x0), b = Mathf.Min(start + (c + 1) * w, x1);
                    if (b - a < 0.03f) continue;
                    pen.Paint(Pen.Shade(m.body, 1f + pen.Next(-s.grain, s.grain)));
                    pen.Box((a + b) * 0.5f, y0 + (r + 0.5f) * h, 0f, b - a - s.gap, h - s.gap, thick + pen.Next(-s.relief, s.relief));
                }
            }
        }

        static void Lit(Pen pen, Matter m, float x0, float x1, float y, float thick)
        {
            if (m.glow.maxColorComponent <= 0f) return;
            pen.Shine(m.glow);
            foreach (float side in new[] { -1f, 1f }) pen.Box((x0 + x1) * 0.5f, y, side * (thick * 0.5f + 0.006f), x1 - x0, 0.022f, 0.012f);
        }

        static void Frame(Pen pen, Matter m, float x0, float x1, float y0, float y1, float wide, float thick)
        {
            pen.Paint(Pen.Shade(m.edge, 1.15f));
            pen.Box(x0 + wide * 0.5f, (y0 + y1) * 0.5f, 0f, wide, y1 - y0, thick);
            pen.Box(x1 - wide * 0.5f, (y0 + y1) * 0.5f, 0f, wide, y1 - y0, thick);
            pen.Box((x0 + x1) * 0.5f, y1 - wide * 0.5f, 0f, x1 - x0, wide, thick * 0.98f);
        }

        /// <summary>Draws a piece where it stands in its site. A door's leaf and what a mannequin wears are left to others.</summary>
        /// <param name="whole">With whatever moves or grows, which the world draws by itself.</param>
        public static void Draw(Pen pen, Placed p, bool whole = false)
        {
            var m = Items.Wall(p.matter);
            pen.At(new Vector3(p.x, p.y, p.z), p.turn).Seed(Mathf.RoundToInt(p.x * 7f) * 73 + Mathf.RoundToInt(p.z * 7f) * 1999 + Mathf.RoundToInt(p.y * 3f) * 31 + p.kind.Length);
            var frame = pen.Frame;
            if (CozyShapes.Draw(pen, p, whole)) return;
            const float w = Half - 0.004f;
            switch (p.kind)
            {
                case "floor": case "roof":
                    // Lying down: what was up now points ahead.
                    pen.Within(new Vector3(0f, -Thick * 0.5f, 0f), Vector3.right, Vector3.forward, Vector3.down);
                    Pane(pen, m, -w, w, -w, w, Thick);
                    pen.Frame = frame;
                    if (p.kind == "floor" && p.y < 0.5f)
                    {
                        // Down to the ground, wherever that is.
                        pen.Paint(Pen.Shade(m.edge, 0.9f)).Box(0f, -1.4f, 0f, Cell - 0.12f, 2.4f, Cell - 0.12f);
                    }
                    else if (p.kind == "roof")
                    {
                        pen.Paint(m.edge);
                        foreach (float s in new[] { -1f, 1f }) { pen.Box(0f, -Thick - 0.05f, s * 0.75f, Cell - 0.02f, 0.1f, 0.12f); }
                    }
                    break;
                case "wall":
                    Pane(pen, m, -w, w, 0f, Under, Thick);
                    Lit(pen, m, -w, w, 2.42f, Thick);
                    if (m.id == "wood") { pen.Paint(m.edge); pen.Box(0f, 0.12f, 0f, Cell - 0.02f, 0.12f, Thick + 0.05f).Box(0f, Under - 0.1f, 0f, Cell - 0.02f, 0.12f, Thick + 0.05f); }
                    break;
                case "window":
                    Pane(pen, m, -w, w, 0f, 1f, Thick);
                    Pane(pen, m, -w, w, 2.15f, Under, Thick);
                    Pane(pen, m, -w, -0.95f, 1f, 2.15f, Thick);
                    Pane(pen, m, 0.95f, w, 1f, 2.15f, Thick);
                    Lit(pen, m, -w, w, 2.42f, Thick);
                    Frame(pen, m, -0.98f, 0.98f, 0.97f, 2.18f, 0.07f, Thick + 0.06f);
                    pen.Box(0f, 0.99f, 0f, 2.06f, 0.07f, Thick + 0.12f).Box(0f, 1.57f, 0f, 0.05f, 1.2f, 0.06f).Box(0f, 1.57f, 0f, 1.9f, 0.05f, 0.06f);
                    break;
                case "doorway": case "door":
                    Pane(pen, m, -w, -0.62f, 0f, Under, Thick);
                    Pane(pen, m, 0.62f, w, 0f, Under, Thick);
                    Pane(pen, m, -0.62f, 0.62f, 2.25f, Under, Thick);
                    Lit(pen, m, -w, w, 2.42f, Thick);
                    Frame(pen, m, -0.68f, 0.68f, 0f, 2.31f, 0.08f, Thick + 0.07f);
                    break;
                case "stairs":
                    for (int i = 0; i < 12; i++)
                    {
                        float y = (i + 1) * 0.25f, z = -Half + (i + 0.5f) * 0.25f;
                        pen.Paint(Pen.Shade(m.body, 1f + pen.Next(-0.08f, 0.08f))).Box(0f, y - 0.05f, z - 0.01f, 2.6f, 0.1f, 0.29f);
                        pen.Paint(m.edge).Box(0f, y - 0.17f, z + 0.1f, 2.5f, 0.16f, 0.05f);
                    }
                    pen.Paint(m.edge);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        float x0 = s * 1.3f - 0.05f, x1 = s * 1.3f + 0.05f;
                        pen.Block(new Vector3(x0, -0.02f, -Half), new Vector3(x0, 2.62f, Half), new Vector3(x1, 2.62f, Half), new Vector3(x1, -0.02f, -Half),
                            new Vector3(x0, 0.30f, -Half), new Vector3(x0, 3.02f, Half), new Vector3(x1, 3.02f, Half), new Vector3(x1, 0.30f, -Half));
                    }
                    break;
                case "pillar":
                    pen.Paint(m.body).Box(0f, Under * 0.5f, 0f, 0.30f, Under, 0.30f);
                    pen.Paint(m.edge).Box(0f, 0.1f, 0f, 0.38f, 0.2f, 0.38f).Box(0f, Under - 0.1f, 0f, 0.38f, 0.2f, 0.38f);
                    if (m.glow.maxColorComponent > 0f) { pen.Shine(m.glow); foreach (float s in new[] { -1f, 1f }) pen.Box(0f, 1.4f, s * 0.153f, 0.03f, 1.8f, 0.01f).Box(s * 0.153f, 1.4f, 0f, 0.01f, 1.8f, 0.03f); }
                    break;
                case "railing":
                    pen.Paint(m.body).Box(0f, 0.97f, 0f, Cell, 0.07f, 0.1f);
                    pen.Paint(m.edge).Box(0f, 0.5f, 0f, Cell, 0.05f, 0.05f);
                    for (int i = 0; i < 5; i++) pen.Box(-1.44f + i * 0.72f, 0.48f, 0f, 0.07f, 0.96f, 0.07f);
                    break;
                default: Furniture(pen, p); break;
            }
        }

        /// <summary>The part of a door that swings, hung on its left edge.</summary>
        public static void Leaf(Pen pen, Matter m)
        {
            pen.Seed(5);
            pen.Within(new Vector3(0.54f, 0f, 0f), 0f);
            Pane(pen, m, -0.53f, 0.53f, 0.02f, 2.22f, 0.07f);
            pen.Paint(m.edge).Box(0f, 0.5f, 0f, 1.04f, 0.1f, 0.1f).Box(0f, 1.75f, 0f, 1.04f, 0.1f, 0.1f);
            pen.Paint(Items.Hex(0xC9A24A)).Box(0.42f, 1.05f, 0f, 0.05f, 0.16f, 0.17f);
            if (m.glow.maxColorComponent > 0f) Lit(pen, m, -0.4f, 0.4f, 1.12f, 0.07f);
        }

        // ------------------------------------------------------------ furniture

        static readonly Color Oak = Items.Hex(0x7A5636), Dark = Items.Hex(0x4A3322), Iron = Items.Hex(0x565E6B), Black = Items.Hex(0x1C2027), Steel = Items.Hex(0x98A3B2), Linen = Items.Hex(0xD9D3C4), Blanket = Items.Hex(0x8E3434), Brass = Items.Hex(0xC9A24A);
        public static readonly Color Warm = Items.Hex(0xFF9A3C), Cyan = Items.Hex(0x46C8FF);

        static void Furniture(Pen pen, Placed p)
        {
            switch (p.kind)
            {
                case "table":
                    for (int i = 0; i < 5; i++) pen.Paint(Pen.Shade(Oak, 1f + pen.Next(-0.13f, 0.13f))).Box(0f, 0.88f, -0.36f + i * 0.18f, 1.5f, 0.08f, 0.172f);
                    pen.Paint(Dark);
                    foreach (float x in new[] { -0.66f, 0.66f }) foreach (float z in new[] { -0.36f, 0.36f }) pen.Box(x, 0.42f, z, 0.1f, 0.84f, 0.1f);
                    pen.Box(0f, 0.78f, 0f, 1.36f, 0.1f, 0.78f).Box(0f, 0.22f, 0f, 1.32f, 0.05f, 0.7f);
                    pen.Paint(Iron).Box(0.52f, 0.99f, 0.18f, 0.24f, 0.14f, 0.2f).Box(0.52f, 1.08f, 0.18f, 0.32f, 0.05f, 0.24f);
                    pen.Paint(Steel).Tube(new Vector3(-0.5f, 0.94f, 0.2f), new Vector3(-0.12f, 0.94f, 0.28f), 0.018f, 0.018f, 6).Box(-0.52f, 0.95f, 0.2f, 0.07f, 0.07f, 0.17f);
                    pen.Paint(Linen).Box(-0.08f, 0.925f, -0.12f, 0.5f, 0.008f, 0.34f);
                    pen.Paint(Items.Hex(0x3C6FA8)).Box(-0.08f, 0.931f, -0.12f, 0.42f, 0.006f, 0.02f).Box(-0.14f, 0.931f, -0.12f, 0.02f, 0.006f, 0.26f);
                    pen.Paint(Oak).Box(0.05f, 0.4f, 0f, 0.36f, 0.3f, 0.36f);
                    break;
                case "furnace":
                    for (int r = 0; r < 4; r++)
                        for (int i = 0; i < 3; i++)
                        {
                            pen.Paint(Pen.Shade(Items.Hex(0x6D727B), 1f + pen.Next(-0.16f, 0.16f)));
                            pen.Box(-0.36f + i * 0.36f, 0.14f + r * 0.28f, 0.40f, 0.34f, 0.26f, 0.16f).Box(-0.45f, 0.14f + r * 0.28f, -0.32f + i * 0.3f, 0.16f, 0.26f, 0.29f).Box(0.45f, 0.14f + r * 0.28f, -0.32f + i * 0.3f, 0.16f, 0.26f, 0.29f);
                            if (r == 0 || r == 3 || i != 1) pen.Box(-0.36f + i * 0.36f, 0.14f + r * 0.28f, -0.40f, 0.34f, 0.26f, 0.16f);
                        }
                    pen.Paint(Items.Hex(0x3E434C)).Box(0f, 1.16f, 0f, 1.08f, 0.1f, 1f).Tube(new Vector3(0f, 1.2f, 0.18f), new Vector3(0f, 1.75f, 0.18f), 0.17f, 0.14f, 10);
                    pen.Paint(Black).Box(0f, 0.55f, 0f, 0.7f, 0.96f, 0.6f);
                    (p.off ? pen.Paint(Dark) : pen.Shine(Warm)).Box(0f, 0.42f, -0.31f, 0.36f, 0.14f, 0.02f);
                    pen.Paint(Iron);
                    for (int i = 0; i < 4; i++) pen.Box(-0.135f + i * 0.09f, 0.56f, -0.44f, 0.022f, 0.52f, 0.022f);
                    break;
                case "bed":
                    pen.Paint(Oak).Box(0f, 0.24f, 0f, 1.06f, 0.16f, 2.14f);
                    pen.Paint(Dark).Box(0f, 0.50f, 1.05f, 1.1f, 0.72f, 0.07f).Box(0f, 0.32f, -1.05f, 1.1f, 0.42f, 0.07f);
                    foreach (float x in new[] { -0.48f, 0.48f }) foreach (float z in new[] { -1f, 1f }) pen.Box(x, 0.12f, z, 0.1f, 0.24f, 0.1f);
                    pen.Paint(Linen).Box(0f, 0.38f, 0f, 0.98f, 0.14f, 2f, 0.97f).Box(0f, 0.49f, 0.74f, 0.7f, 0.12f, 0.36f, 0.86f);
                    pen.Paint(Blanket).Box(0f, 0.42f, -0.28f, 1.03f, 0.13f, 1.46f, 0.98f);
                    pen.Paint(Pen.Shade(Blanket, 1.35f)).Box(0f, 0.432f, 0.36f, 1.04f, 0.13f, 0.14f, 0.98f);
                    break;
                case "chest":
                    for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(Items.Hex(0x8A5E34), 1f + pen.Next(-0.12f, 0.12f))).Box(0f, 0.06f + i * 0.105f, 0f, 0.96f, 0.1f, 0.58f);
                    pen.Paint(Pen.Shade(Items.Hex(0x8A5E34), 1.08f)).Box(0f, 0.53f, 0f, 1f, 0.2f, 0.62f, 0.86f);
                    pen.Paint(Iron);
                    foreach (float x in new[] { -0.36f, 0.36f }) pen.Box(x, 0.22f, 0f, 0.07f, 0.46f, 0.61f).Box(x, 0.54f, 0f, 0.07f, 0.21f, 0.64f, 0.88f);
                    pen.Paint(Brass).Box(0f, 0.42f, -0.31f, 0.12f, 0.15f, 0.05f);
                    break;
                case "mannequin":
                    pen.Paint(Dark).Tube(new Vector3(0f, 0f, 0f), new Vector3(0f, 0.05f, 0f), 0.30f, 0.28f, 16);
                    pen.Paint(Iron).Tube(new Vector3(0f, 0.05f, 0.12f), new Vector3(0f, 0.95f, 0.12f), 0.02f, 0.02f, 8);
                    var wood = Items.Hex(0xB99A72);
                    pen.Paint(wood);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        pen.Tube(Figure.Hip(s), Figure.Knee(s), 0.085f, 0.062f, 10).Tube(Figure.Knee(s), Figure.Ankle(s), 0.062f, 0.045f, 10);
                        pen.Box(Figure.Ankle(s) + new Vector3(0f, -0.045f, -0.05f), new Vector3(0.085f, 0.07f, 0.24f));
                        pen.Tube(Figure.Shoulder(s), Figure.Elbow(s), 0.055f, 0.045f, 10).Tube(Figure.Elbow(s), Figure.Wrist(s), 0.045f, 0.034f, 10).Boulder(Figure.Wrist(s) + new Vector3(0f, -0.06f, 0f), new Vector3(0.07f, 0.13f, 0.08f), 0.04f, 0.05f);
                    }
                    pen.Boulder(new Vector3(0f, 0.95f, 0f), new Vector3(0.33f, 0.26f, 0.23f), 0.03f, 0.04f).Boulder(new Vector3(0f, 1.27f, 0f), new Vector3(0.40f, 0.50f, 0.26f), 0.03f, 0.04f);
                    pen.Tube(new Vector3(0f, 1.45f, 0f), new Vector3(0f, 1.58f, 0f), 0.055f, 0.05f, 10).Boulder(new Vector3(0f, 1.67f, -0.01f), new Vector3(0.19f, 0.25f, 0.22f), 0.03f, 0.04f);
                    break;
                case "sign":
                    pen.Paint(Dark).Box(-0.5f, 0.85f, 0.03f, 0.09f, 1.7f, 0.07f).Box(0.5f, 0.85f, 0.03f, 0.09f, 1.7f, 0.07f);
                    for (int i = 0; i < 4; i++) pen.Paint(Pen.Shade(Items.Hex(0xA87B4B), 1f + pen.Next(-0.1f, 0.1f))).Box(0f, 1.03f + i * 0.178f, -0.03f, 1.38f, 0.172f, 0.05f);
                    var lines = Pen.Wrap(string.IsNullOrEmpty(p.text) ? "..." : p.text, 18, 4);
                    int longest = 1;
                    foreach (string l in lines) longest = Mathf.Max(longest, l.Length);
                    float letter = Mathf.Min(0.15f, 1.26f / longest * 7f / 6f, 0.60f / lines.Count * 0.78f), step = letter * 1.32f, top = 1.297f + (lines.Count - 1) * step * 0.5f;
                    pen.Paint(Items.Hex(0x20160E));
                    for (int i = 0; i < lines.Count; i++) pen.Write(lines[i], new Vector3(0f, top - i * step, -0.058f), letter);
                    break;
                case "lantern":
                    pen.Paint(Black).Tube(new Vector3(0f, 0f, 0f), new Vector3(0f, 0.05f, 0f), 0.12f, 0.12f, 10).Tube(new Vector3(0f, 0.30f, 0f), new Vector3(0f, 0.40f, 0f), 0.13f, 0.05f, 10);
                    for (int i = 0; i < 4; i++) { float a = i * Mathf.PI * 0.5f + 0.785f; pen.Box(Mathf.Cos(a) * 0.1f, 0.17f, Mathf.Sin(a) * 0.1f, 0.018f, 0.28f, 0.018f); }
                    (p.off ? pen.Paint(Steel) : pen.Shine(Warm)).Tube(new Vector3(0f, 0.06f, 0f), new Vector3(0f, 0.28f, 0f), 0.065f, 0.05f, 8);
                    break;
                case "teleporter":
                    Pad(pen);
                    break;
                case "rover":
                    Rover.Body(pen);
                    pen.At(new Vector3(p.x, p.y, p.z), p.turn);
                    var here = pen.Frame;
                    foreach (var at in Rover.Wheels) { pen.Within(at, 0f); Rover.Wheel(pen); pen.Frame = here; }
                    break;
            }
        }

        static void Pad(Pen pen)
        {
            pen.Paint(Items.Hex(0x3A424F)).Tube(new Vector3(0f, 0f, 0f), new Vector3(0f, 0.1f, 0f), 1.22f, 1.12f, 24);
            pen.Paint(Items.Hex(0x232933)).Tube(new Vector3(0f, 0.1f, 0f), new Vector3(0f, 0.13f, 0f), 0.98f, 0.96f, 24);
            pen.Shine(Cyan).Ring(new Vector3(0f, 0.112f, 0f), 1.0f, 1.05f, 0.012f, 40).Ring(new Vector3(0f, 0.136f, 0f), 0.42f, 0.45f, 0.01f, 28);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                pen.Shine(Cyan).Tube(way * 0.5f + new Vector3(0f, 0.136f, 0f), way * 0.92f + new Vector3(0f, 0.136f, 0f), 0.012f, 0.012f, 4);
            }
            for (int i = 0; i < 3; i++)
            {
                // Three fins lean in over the pad, each holding a crystal.
                float a = i * Mathf.PI * 2f / 3f + Mathf.PI * 0.5f;
                Vector3 way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), foot = way * 1.14f, mid = way * 1.26f + new Vector3(0f, 1f, 0f), tip = way * 1.02f + new Vector3(0f, 1.9f, 0f);
                pen.Paint(Steel).Tube(foot, mid, 0.085f, 0.06f, 6).Tube(mid, tip, 0.06f, 0.035f, 6);
                pen.Paint(Items.Hex(0x3B3059)).Boulder(foot + new Vector3(0f, 0.08f, 0f), new Vector3(0.36f, 0.26f, 0.36f), 0.14f);
                pen.Shine(Cyan).Crystal(tip - way * 0.02f, new Vector3(-way.x * 0.25f, 1f, -way.z * 0.25f), 0.05f, 0.26f);
            }
        }
    }

    /// <summary>The wooden figure's joints, metres above its stand. It looks towards -z, like everything else that has a front.</summary>
    public static class Figure
    {
        public static Vector3 Hip(float s) => new Vector3(s * 0.095f, 0.92f, 0f);
        public static Vector3 Knee(float s) => new Vector3(s * 0.11f, 0.52f, -0.015f);
        public static Vector3 Ankle(float s) => new Vector3(s * 0.12f, 0.13f, 0.01f);
        public static Vector3 Shoulder(float s) => new Vector3(s * 0.215f, 1.44f, 0f);
        public static Vector3 Elbow(float s) => new Vector3(s * 0.28f, 1.17f, 0.01f);
        public static Vector3 Wrist(float s) => new Vector3(s * 0.30f, 0.92f, -0.04f);
    }
}
