// sim3.dll cozy <folder>: a house built by the game's own rules out of the pieces there are today (house), and the same house with the pieces
// that are only proposed so far (cozy). Each goes into <folder> as points, colours, lights and lamps, and cozy.js draws them.
// Nothing in here is in the game. What is proposed is drawn with the game's pen, so a shape the user likes can move into Pieces.cs as it is.
using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Globalization;using System.Reflection;
using UnityEngine;using Nostravector;
static class Cozy3
{
    static Color H(int c) => Items.Hex(c);
    static Color S(Color c, float by) => Pen.Shade(c, by);
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
    static readonly Color Oak = H(0x7A5636), Honey = H(0xA9794A), Dark = H(0x4A3322), Iron = H(0x3A404A), Black = H(0x1C2027), Linen = H(0xE2DACA), Brass = H(0xC9A24A), Stone = H(0x8A8F97), Pale = H(0xC9C4B8), Warm = H(0xFF9A3C), Cyan = H(0x46C8FF), Leaf = H(0x4F7A3A), Tile = H(0x8C5240), Teal = H(0x2F6F73), Rust = H(0xA9684C), Mustard = H(0xD2A03C), Plum = H(0x6B3F63);

    static readonly List<(Vector3 at, Color c, float power, float range)> lamps = new List<(Vector3, Color, float, float)>();
    static Pen pen; static Site site; static SiteView view; static int refused;

    static void Lamp(float x, float y, float z, Color c, float power = 1f, float range = 9f) => lamps.Add((V(x, y, z), c, power, range));

    // ------------------------------------------------------------ today: every piece has to pass Builder's rules

    static void Put(string kind, string matter, float x, float level, float z, float turn = 0f, string text = "")
    {
        var p = new Placed { kind = kind, matter = matter, x = x, y = level * Pieces.Storey, z = z, turn = turn, text = text };
        string why = (string)typeof(Builder).GetMethod("Taken", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { site, p }) ?? Builder.Stands(view, p);
        if (why != null) { Console.WriteLine($"  REFUSED {kind} at {x} {level} {z}: {why}"); refused++; return; }
        site.pieces.Add(p); view.Changed();
    }
    static void Cell(string kind, string m, int i, int k, int level, float turn = 0f) => Put(kind, m, i * 3f, level, k * 3f, turn);
    /// <summary>A side of a cell: 0 in front (-z), 1 right, 2 behind, 3 left.</summary>
    static void Side(string kind, string m, int i, int k, int side, int level) => Put(kind, m, i * 3f + (side == 1 ? 1.5f : side == 3 ? -1.5f : 0f), level, k * 3f + (side == 2 ? 1.5f : side == 0 ? -1.5f : 0f), side % 2 == 1 ? 90f : 0f);
    static void Post(string m, int i, int k, int level) => Put("pillar", m, i * 3f - 1.5f, level, k * 3f - 1.5f);

    static void House(bool pitched)
    {
        // A stone base: four cells by three, and a porch in front
        for (int k = -1; k <= 2; k++) for (int i = 0; i <= 3; i++) Cell("floor", "wood", i, k, 0);
        for (int k = 1; k <= 2; k++) for (int i = 4; i <= 5; i++) Cell("floor", "stone", i, k, 0);
        string[] front = { "window", "door", "window", "window" }, back = { "window", "wall", "wall", "window" };
        for (int i = 0; i < 4; i++) { Side(front[i], "stone", i, 0, 0, 0); Side(back[i], "stone", i, 2, 2, 0); }
        for (int k = 0; k < 3; k++) { Side(k == 1 ? "window" : "wall", "stone", 0, k, 3, 0); Side(k == 2 ? "door" : k == 1 ? "wall" : "window", "stone", 3, k, 1, 0); }
        // Posts hide the seams where walls meet, and carry the porch
        foreach (int i in new[] { 0, 1, 2, 4 }) Post("wood", i, -1, 0);
        foreach (int i in new[] { 0, 4 }) { Post("wood", i, 0, 0); Post("wood", i, 3, 0); }
        foreach (int i in new[] { 0, 2, 3 }) Side("railing", "wood", i, -1, 0, 0);
        Side("railing", "wood", 0, -1, 3, 0); Side("railing", "wood", 3, -1, 1, 0);
        Cell("stairs", "wood", 3, 1, 0);
        // The storey above steps back: a balcony in front, a terrace on the left
        for (int k = 0; k <= 2; k++) for (int i = 0; i <= 3; i++) if (!(i == 3 && k == 1)) Cell("roof", "wood", i, k, 1);
        for (int i = 0; i <= 3; i++) Cell("roof", "wood", i, -1, 1);
        string[] up = { "", "window", "door", "window" };
        for (int i = 1; i < 4; i++) { Side(up[i], "wood", i, 0, 0, 1); Side("window", "wood", i, 2, 2, 1); }
        for (int k = 0; k < 3; k++) { Side(k == 1 ? "door" : "window", "wood", 1, k, 3, 1); if (k != 1) Side("window", "wood", 3, k, 1, 1); }
        foreach (int i in new[] { 1, 4 }) { Post("wood", i, 0, 1); Post("wood", i, 3, 1); }
        for (int i = 0; i <= 3; i++) Side("railing", "wood", i, -1, 0, 1);
        Side("railing", "wood", 3, -1, 1, 1);
        for (int k = -1; k <= 2; k++) Side("railing", "wood", 0, k, 3, 1);
        Side("railing", "wood", 0, 2, 2, 1);
        if (!pitched)
        {
            for (int k = 0; k <= 2; k++) for (int i = 1; i <= 3; i++) Cell("roof", "bedrock", i, k, 2);
            for (int i = 1; i <= 3; i++) Cell("roof", "bedrock", i, -1, 2);
            foreach (int i in new[] { 1, 4 }) Post("wood", i, -1, 1);
            // A terrace beside the house, under a roof on posts
            foreach (int i in new[] { 5, 6 }) { Post("wood", i, 1, 0); Post("wood", i, 3, 0); }
            for (int k = 1; k <= 2; k++) for (int i = 4; i <= 5; i++) Cell("roof", "bedrock", i, k, 1);
            Side("railing", "wood", 5, 1, 1, 0); Side("railing", "wood", 5, 2, 1, 0); Side("railing", "wood", 4, 2, 2, 0); Side("railing", "wood", 5, 2, 2, 0);
        }
    }

    static void Goods(string kind, float x, float level, float z, float turn = 0f, string text = "")
    {
        Put(kind, "", x, level, z, turn, text);
        if (kind == "lantern") Lamp(x, level * 3f + 0.35f, z, Warm, 1f);
    }

    static void Today()
    {
        House(false);
        for (int k = -2; k >= -6; k--) Cell("floor", "stone", 1, k, 0);
        foreach (int i in new[] { 0, -1, 2, 3 }) Cell("floor", "stone", i, -4, 0);
        Goods("sign", 0.1f, 0, -8.2f, 25f, "HOME SWEET HOME");
        foreach (float z in new[] { -16f, -10.4f, -7f }) { Goods("lantern", 1.75f, 0, z); Goods("lantern", 4.25f, 0, z); }
        foreach (float x in new[] { -1f, 1.6f, 4.4f, 9.9f }) Goods("lantern", x, 0, -4.05f);
        Goods("lantern", 0.6f, 0, 6.6f); Goods("lantern", 6f, 0, 1.4f); Goods("lantern", 9.6f, 0, 0f); Goods("lantern", 12f, 0, 7f); Goods("lantern", 15.9f, 0, 2f);
        Goods("lantern", 4f, 1, 0.2f); Goods("lantern", 8.8f, 1, 0.4f); Goods("lantern", 3.4f, 1, 6.6f); Goods("lantern", -1f, 1, -4f); Goods("lantern", 9.9f, 1, -4f);
        Goods("table", 4.2f, 0, 6.5f); Goods("furnace", 7.2f, 0, 6.6f); Goods("chest", 0f, 0, 6.8f); Goods("chest", 9.7f, 0, 6.8f); Goods("mannequin", 0f, 0, 0f, 315f);
        Goods("bed", 4f, 1, 5.4f); Goods("rover", 20f, 0, 0f, 215f); Goods("teleporter", 9f, 0, -12f);
    }

    // ------------------------------------------------------------ proposed: what the pen can draw with what it has

    static void Here(float x, float y, float z, float turn, Action what) { pen.At(V(x, y, z), turn).Seed((int)(x * 37 + z * 91 + y * 13) + 77); what(); }

    /// <summary>A sloping roof over one row of cells, in rows of tiles. It rises from one edge to the other.</summary>
    static void Slope(float x0, float x1, float za, float ya, float zb, float yb)
    {
        pen.At(Vector3.zero).Seed((int)(za * 31 + zb * 7) + 5);
        Vector3 a = V(0, ya, za), b = V(0, yb, zb), way = (b - a).normalized, n = Vector3.Cross(Vector3.right, way); if (n.y < 0) n = -n;
        float length = (b - a).magnitude; int rows = Mathf.RoundToInt(length / 0.34f), across = Mathf.RoundToInt((x1 - x0) / 0.3f);
        pen.On(V((x0 + x1) / 2, 0, 0) + (a + b) * 0.5f, Vector3.right, n, way).Paint(Dark).Box(0, -0.07f, 0, x1 - x0, 0.14f, length);
        for (int r = 0; r < rows; r++) for (int c = 0; c < across; c++)
        {
            float w = (x1 - x0) / across, at = x0 + (c + 0.5f) * w + ((r & 1) == 1 ? w * 0.25f : -w * 0.25f);
            var q = a + way * ((r + 0.5f) * length / rows) + n * 0.035f;
            var tilt = (way - n * 0.11f).normalized;
            pen.On(V(at, 0, 0) + q, Vector3.right, Vector3.Cross(tilt, Vector3.right) is var u && u.y < 0 ? -u : u, tilt).Paint(S(Tile, pen.Next(0.78f, 1.2f))).Box(0, 0, 0, w - 0.018f, 0.05f, length / rows * 1.14f);
        }
        pen.At(Vector3.zero);
    }

    static void PitchedRoof(float x0, float x1, float z0, float z1, float foot, float high)
    {
        float over = 0.65f, mid = (z0 + z1) / 2, rise = high / (mid - z0);
        Slope(x0 - over, x1 + over, z0 - over, foot - over * rise, mid, foot + high);
        Slope(x0 - over, x1 + over, z1 + over, foot - over * rise, mid, foot + high);
        pen.At(Vector3.zero).Paint(S(Tile, 0.7f)).Tube(V(x0 - over - 0.05f, foot + high + 0.06f, mid), V(x1 + over + 0.05f, foot + high + 0.06f, mid), 0.13f, 0.13f, 8);
        foreach (float x in new[] { x0, x1 })
        {
            // The gable, in upright planks, with a round window in it
            int n = 30; float w = (z1 - z0) / n;
            for (int i = 0; i < n; i++)
            {
                float z = z0 + (i + 0.5f) * w, top = high * (1 - Mathf.Abs(z - mid) / (mid - z0)) - 0.02f; if (top < 0.05f) continue;
                float hole = Mathf.Abs(z - mid) < 0.62f ? Mathf.Sqrt(0.62f * 0.62f - (z - mid) * (z - mid)) : 0;
                pen.Paint(S(Oak, pen.Next(0.84f, 1.16f)));
                if (hole > 0) { pen.Box(x, foot + (1.25f - hole) / 2, z, 0.18f, 1.25f - hole, w - 0.01f); pen.Box(x, foot + (1.25f + hole + top) / 2, z, 0.18f, top - 1.25f - hole, w - 0.01f); }
                else pen.Box(x, foot + top / 2, z, 0.18f, top, w - 0.01f);
            }
            pen.Paint(Dark);
            for (int i = 0; i < 20; i++) { float a = i * Mathf.PI / 10, b = (i + 1) * Mathf.PI / 10; pen.Tube(V(x, foot + 1.25f + Mathf.Sin(a) * 0.64f, mid + Mathf.Cos(a) * 0.64f), V(x, foot + 1.25f + Mathf.Sin(b) * 0.64f, mid + Mathf.Cos(b) * 0.64f), 0.06f, 0.06f, 6); }
            pen.Box(x, foot + 1.25f, mid, 0.06f, 1.24f, 0.05f).Box(x, foot + 1.25f, mid, 0.06f, 0.05f, 1.24f);
            float e = x < (x0 + x1) / 2 ? x - over : x + over;
            foreach (float s in new[] { -1f, 1f }) pen.Tube(V(e, foot - over * rise - 0.1f, mid + s * (mid - z0 + over)), V(e, foot + high - 0.1f, mid), 0.1f, 0.1f, 4);
        }
    }

    static void Chimney(float x, float z, float y0, float y1)
    {
        pen.At(V(x, 0, z)).Seed(91);
        for (float y = y0; y < y1; y += 0.24f) for (int s = 0; s < 4; s++) for (int i = 0; i < 3; i++)
        {
            float u = -0.42f + i * 0.42f + ((int)(y / 0.24f) % 2) * 0.1f - 0.05f; pen.Paint(S(Stone, pen.Next(0.72f, 1.1f)));
            if (s < 2) pen.Box(u, y + 0.12f, s == 0 ? -0.5f : 0.5f, 0.4f, 0.22f, 0.16f); else pen.Box(s == 2 ? -0.55f : 0.55f, y + 0.12f, u, 0.16f, 0.22f, 0.4f);
        }
        pen.Paint(H(0x4B5059)).Box(0, y1 + 0.1f, 0, 1.45f, 0.16f, 1.35f).Paint(Tile).Tube(V(0, y1 + 0.16f, 0), V(0, y1 + 0.62f, 0), 0.24f, 0.2f, 12);
    }

    static void Flowers(float w, float d, int n, float tall, params int[] colours)
    {
        for (int i = 0; i < n; i++)
        {
            float x = pen.Next(-w, w), z = pen.Next(-d, d), h = tall * pen.Next(0.65f, 1.15f); var tip = V(x + pen.Next(-0.05f, 0.05f), h, z + pen.Next(-0.05f, 0.05f));
            pen.Paint(S(Leaf, pen.Next(0.8f, 1.2f))).Tube(V(x, 0, z), tip, 0.012f, 0.009f, 4).Boulder(V(x, h * 0.35f, z), V(0.17f, h * 0.6f, 0.17f), 0.3f);
            var c = H(colours[(int)(pen.Next() * colours.Length) % colours.Length]);
            pen.Paint(c); for (int p = 0; p < 5; p++) { float a = p * 1.2566f; pen.Dome(tip + V(Mathf.Cos(a) * 0.045f, 0, Mathf.Sin(a) * 0.045f), V(0.04f, 0.018f, 0.04f), -0.99f, 0.99f, 6, 2); }
            pen.Paint(Mustard).Dome(tip + V(0, 0.012f, 0), V(0.024f, 0.02f, 0.024f), -0.99f, 0.99f, 6, 2);
        }
    }

    static void FlowerBox() { pen.Paint(Dark).Box(0, 0.12f, 0, 1.7f, 0.24f, 0.3f).Paint(H(0x2E2119)).Box(0, 0.235f, 0, 1.62f, 0.03f, 0.24f); var f = pen.Frame; pen.Within(V(0, 0.22f, 0), 0); Flowers(0.76f, 0.09f, 22, 0.3f, 0xE8506A, 0xF4E3EC, 0xE68A2E); pen.Frame = f; }
    static void FlowerBed(float w, float d) { for (float x = -w; x < w; x += 0.36f) foreach (float s in new[] { -1f, 1f }) pen.Paint(S(Stone, pen.Next(0.75f, 1.1f))).Boulder(V(x + 0.18f, 0.07f, s * d), V(0.36f, 0.24f, 0.26f), 0.18f); for (float z = -d; z < d; z += 0.36f) foreach (float s in new[] { -1f, 1f }) pen.Paint(S(Stone, pen.Next(0.75f, 1.1f))).Boulder(V(s * w, 0.07f, z + 0.18f), V(0.26f, 0.24f, 0.36f), 0.18f); pen.Paint(H(0x3A2A1F)).Box(0, 0.04f, 0, w * 2, 0.12f, d * 2); Flowers(w - 0.15f, d - 0.12f, (int)(w * d * 46), 0.5f, 0xE8506A, 0xF4E3EC, 0xE68A2E, 0x8C6BD1, 0xF2C14E, 0x5A83E0); }
    static void Hedge(float length) { for (float x = -length / 2; x < length / 2; x += 0.42f) for (int r = 0; r < 2; r++) pen.Paint(S(H(0x3C6632), pen.Next(0.8f, 1.15f))).Boulder(V(x + 0.2f, 0.3f + r * 0.4f, pen.Next(-0.05f, 0.05f)), V(0.72f, 0.66f, 0.66f), 0.16f, 0.22f); }
    static void Fence(float length) { int n = Mathf.RoundToInt(length / 1.5f); pen.Paint(Linen); for (int i = 0; i <= n; i++) pen.Box(-length / 2 + i * length / n, 0.55f, 0, 0.11f, 1.1f, 0.11f).Box(-length / 2 + i * length / n, 1.13f, 0, 0.16f, 0.07f, 0.16f, 0.4f); for (float x = -length / 2 + 0.2f; x < length / 2 - 0.1f; x += 0.2f) pen.Paint(S(Linen, pen.Next(0.9f, 1.03f))).Box(x, 0.48f, -0.03f, 0.1f, 0.8f, 0.03f).Box(x, 0.92f, -0.03f, 0.1f, 0.09f, 0.03f, 0.1f); pen.Paint(S(Linen, 0.85f)).Box(0, 0.3f, 0.02f, length, 0.07f, 0.05f).Box(0, 0.72f, 0.02f, length, 0.07f, 0.05f); }
    static void StreetLamp(float x, float z) => Here(x, 0, z, 0, () => { pen.Paint(Black).Tube(V(0, 0, 0), V(0, 0.18f, 0), 0.17f, 0.12f, 12).Tube(V(0, 0.18f, 0), V(0, 2.5f, 0), 0.05f, 0.036f, 10).Tube(V(0, 2.5f, 0), V(0, 2.56f, 0), 0.1f, 0.17f, 10).Tube(V(0, 2.94f, 0), V(0, 3.14f, 0), 0.22f, 0.03f, 10); for (int i = 0; i < 6; i++) { float a = i * 1.0472f; pen.Tube(V(Mathf.Cos(a) * 0.16f, 2.56f, Mathf.Sin(a) * 0.16f), V(Mathf.Cos(a) * 0.19f, 2.95f, Mathf.Sin(a) * 0.19f), 0.012f, 0.012f, 4); } pen.Shine(Warm).Dome(V(0, 2.74f, 0), V(0.1f, 0.13f, 0.1f), -0.99f, 0.99f, 12, 6); Lamp(x, 2.75f, z, Warm, 1.5f, 11); });
    static void Strings(Vector3 a, Vector3 b, float sag, int n) { pen.At(Vector3.zero); Vector3 P(float t) => Vector3.Lerp(a, b, t) - V(0, sag * 4 * t * (1 - t), 0); for (int i = 0; i < n * 2; i++) pen.Paint(Black).Tube(P(i / (2f * n)), P((i + 1) / (2f * n)), 0.009f, 0.009f, 4); for (int i = 0; i < n; i++) { var p = P((i + 0.5f) / n); pen.Paint(Black).Tube(p, p - V(0, 0.06f, 0), 0.02f, 0.024f, 6).Shine(H(0xFFC46B)).Dome(p - V(0, 0.105f, 0), V(0.045f, 0.055f, 0.045f), -0.99f, 0.99f, 8, 4); } var m = P(0.5f); Lamp(m.x, m.y - 0.3f, m.z, H(0xFFB45A), 0.7f, 6); }

    static void Chair(Color cushion) { pen.Paint(Honey); foreach (float x in new[] { -0.2f, 0.2f }) { pen.Box(x, 0.22f, -0.2f, 0.05f, 0.44f, 0.05f).Box(x, 0.48f, 0.2f, 0.05f, 0.96f, 0.05f); } for (int i = 0; i < 3; i++) pen.Box(0, 0.6f + i * 0.14f, 0.2f, 0.4f, 0.07f, 0.03f); pen.Box(0, 0.45f, 0, 0.48f, 0.05f, 0.48f).Paint(cushion).Box(0, 0.49f, 0, 0.42f, 0.05f, 0.42f, 0.9f); }
    static void Soft(float x, float y, float z, float w, float h, float d, Color c) { pen.Paint(c).Box(x, y, z, w, h * 0.7f, d).Box(x, y + h * 0.42f, z, w, h * 0.16f, d, 0.93f).Box(x, y, z, w - 0.05f, h * 0.9f, d - 0.05f); }
    static void Sofa(float wide, Color c) { int n = Mathf.RoundToInt(wide / 0.75f); pen.Paint(Dark); foreach (float x in new[] { -wide / 2 + 0.12f, wide / 2 - 0.12f }) foreach (float z in new[] { -0.36f, 0.36f }) pen.Box(x, 0.06f, z, 0.07f, 0.12f, 0.07f); Soft(0, 0.24f, 0, wide, 0.24f, 0.92f, S(c, 0.85f)); Soft(0, 0.6f, 0.36f, wide, 0.62f, 0.24f, c); foreach (float s in new[] { -1f, 1f }) { Soft(s * (wide / 2 - 0.09f), 0.45f, 0, 0.2f, 0.44f, 0.92f, c); } float w = (wide - 0.4f) / n; for (int i = 0; i < n; i++) { float x = -wide / 2 + 0.2f + (i + 0.5f) * w; Soft(x, 0.43f, -0.06f, w - 0.02f, 0.17f, 0.72f, S(c, 1.12f)); var f = pen.Frame; pen.Within(V(x, 0.68f, 0.19f), V(1, 0, 0), V(0, 0.97f, 0.22f), V(0, -0.22f, 0.97f)); Soft(0, 0, 0, w - 0.05f, 0.4f, 0.15f, S(c, 1.07f)); pen.Frame = f; } }
    static void Cushion(float x, float y, float z, float lean, Color c) { var f = pen.Frame; pen.Within(V(x, y, z), lean); var g = pen.Frame; pen.Within(Vector3.zero, V(0.97f, 0.24f, 0), V(-0.24f, 0.97f, 0), V(0, 0, 1)); pen.Paint(c).Dome(Vector3.zero, V(0.23f, 0.23f, 0.09f), -0.99f, 0.99f, 12, 7); pen.Frame = f; }
    static void Rug(float w, float d, Color a, Color b, Color c) { pen.Paint(a).Box(0, 0.012f, 0, w, 0.024f, d).Paint(b).Box(0, 0.016f, 0, w - 0.24f, 0.024f, d - 0.24f).Paint(a).Box(0, 0.02f, 0, w - 0.4f, 0.024f, d - 0.4f); for (float x = -w / 2 + 0.5f; x < w / 2 - 0.3f; x += 0.5f) for (float z = -d / 2 + 0.5f; z < d / 2 - 0.3f; z += 0.5f) { var f = pen.Frame; pen.Within(V(x, 0.024f, z), 45); pen.Paint(((int)((x + 9) * 2) + (int)((z + 9) * 2)) % 2 == 0 ? b : c).Box(0, 0, 0, 0.22f, 0.024f, 0.22f); pen.Frame = f; } for (float x = -w / 2 + 0.04f; x < w / 2; x += 0.08f) pen.Paint(Linen).Box(x, 0.008f, -d / 2 - 0.06f, 0.02f, 0.012f, 0.12f).Box(x, 0.008f, d / 2 + 0.06f, 0.02f, 0.012f, 0.12f); }
    static void Books(float w, float h) { pen.Paint(S(Oak, 0.95f)).Box(-w / 2, h / 2, 0, 0.05f, h, 0.34f).Box(w / 2, h / 2, 0, 0.05f, h, 0.34f).Box(0, h / 2, 0.16f, w, h, 0.03f).Box(0, h, 0, w + 0.1f, 0.06f, 0.38f); int rows = Mathf.RoundToInt(h / 0.42f); int[] hues = { 0x7B2D2B, 0x2F4F6F, 0x3C6B4A, 0xC79A3E, 0x59406B, 0xD8CDB6, 0x8A4B2A, 0x2A6E78 }; for (int r = 0; r < rows; r++) { float y = 0.05f + r * (h - 0.05f) / rows; pen.Paint(S(Oak, 1.05f)).Box(0, y, 0, w, 0.035f, 0.33f); float x = -w / 2 + 0.06f; while (x < w / 2 - 0.1f) { if (pen.Next() < 0.09f) { float gap = pen.Next(0.16f, 0.3f); if (x + gap < w / 2 - 0.06f) pen.Paint(H(hues[(int)(pen.Next() * 8)])).Tube(V(x + gap / 2, y + 0.02f, -0.02f), V(x + gap / 2, y + 0.17f, -0.02f), 0.05f, 0.035f, 10).Dome(V(x + gap / 2, y + 0.19f, -0.02f), V(0.055f, 0.04f, 0.055f), -0.99f, 0.99f, 8, 4); x += gap; continue; } float t = pen.Next(0.028f, 0.06f), q = pen.Next(0.22f, 0.32f); pen.Paint(S(H(hues[(int)(pen.Next() * 8)]), pen.Next(0.8f, 1.2f))).Box(x + t / 2, y + 0.018f + q / 2, -0.02f + pen.Next(-0.015f, 0.015f), t - 0.004f, q, 0.22f); x += t; } } }
    static void Hearth(float x, float z, float turn)
    {
        Here(x, 0, z, turn, () =>
        {
            for (int r = 0; r < 12; r++) for (int i = 0; i < 7; i++) { float y = 0.12f + r * 0.235f, u = -0.99f + i * 0.33f + (r % 2) * 0.08f - 0.04f; if (r < 5 && r > 0 && i > 1 && i < 5) continue; pen.Paint(S(Stone, pen.Next(0.7f, 1.12f))).Box(u, y, 0.02f + pen.Next(-0.03f, 0.03f), 0.315f, 0.22f, 0.5f); }
            pen.Paint(Black).Box(0, 0.7f, 0.2f, 1.1f, 1.1f, 0.1f).Box(0, 0.2f, 0, 1.02f, 0.05f, 0.5f).Paint(H(0x54585F)).Box(0, 0.06f, -0.42f, 2.5f, 0.12f, 0.6f).Paint(Oak).Box(0, 1.42f, -0.16f, 2.5f, 0.14f, 0.5f).Paint(Dark).Box(0, 1.31f, -0.12f, 2.36f, 0.08f, 0.4f);
            pen.Paint(Dark).Tube(V(-0.34f, 0.3f, -0.02f), V(0.3f, 0.32f, 0.06f), 0.075f, 0.07f, 8).Tube(V(-0.3f, 0.3f, 0.12f), V(0.34f, 0.31f, -0.06f), 0.07f, 0.075f, 8).Tube(V(-0.24f, 0.42f, 0.02f), V(0.26f, 0.44f, 0.06f), 0.06f, 0.06f, 8);
            Flame(0, 0.4f, 0.02f, 1f);
            pen.Paint(Brass).Tube(V(-0.95f, 1.49f, -0.33f), V(-0.95f, 1.53f, -0.33f), 0.07f, 0.05f, 10).Tube(V(-0.95f, 1.53f, -0.33f), V(-0.95f, 1.6f, -0.33f), 0.015f, 0.015f, 6).Paint(Linen).Tube(V(-0.95f, 1.6f, -0.33f), V(-0.95f, 1.78f, -0.33f), 0.025f, 0.025f, 8).Shine(H(0xFFC46B)).Dome(V(-0.95f, 1.82f, -0.33f), V(0.014f, 0.035f, 0.014f), -0.99f, 0.99f, 6, 4);
            pen.Paint(Teal).Tube(V(0.95f, 1.49f, -0.33f), V(0.95f, 1.72f, -0.33f), 0.05f, 0.08f, 10); var f = pen.Frame; pen.Within(V(0.95f, 1.68f, -0.33f), 0); Flowers(0.06f, 0.05f, 7, 0.3f, 0xF4E3EC, 0xE68A2E); pen.Frame = f;
        });
        float a = turn * Mathf.Deg2Rad; Lamp(x - Mathf.Sin(a) * 0.75f, 0.75f, z - Mathf.Cos(a) * 0.75f, H(0xFF7A2A), 3.2f, 10);
    }
    static void Flame(float x, float y, float z, float s) { for (int i = 0; i < 9; i++) { float a = i * 2.4f, r = 0.16f * s * Mathf.Sqrt(i / 9f), h = s * (0.46f - r * 1.3f) * pen.Next(0.75f, 1.2f); pen.Shine(H(i < 3 ? 0xFFD27A : i < 6 ? 0xFF9A3C : 0xFF5A1E)).Tube(V(x + Mathf.Cos(a) * r, y - 0.05f, z + Mathf.Sin(a) * r), V(x + Mathf.Cos(a) * r * 0.6f, y + h * 0.45f, z + Mathf.Sin(a) * r * 0.6f), 0.055f * s, 0.07f * s, 7).Tube(V(x + Mathf.Cos(a) * r * 0.6f, y + h * 0.45f, z + Mathf.Sin(a) * r * 0.6f), V(x + Mathf.Cos(a) * r * 0.9f, y + h, z + Mathf.Sin(a) * r * 0.5f), 0.07f * s, 0.002f, 7); } }
    static void Picture(float w, float h, int what) { pen.Paint(Brass).Box(0, 0, 0, w + 0.12f, h + 0.12f, 0.05f).Paint(H(what == 0 ? 0x16213F : what == 1 ? 0xE2B27A : 0x9FC3D0)).Box(0, 0, -0.02f, w, h, 0.03f); if (what == 0) { pen.Paint(H(0xC9803E)).Dome(V(w * 0.12f, 0, -0.03f), V(h * 0.26f, h * 0.26f, 0.02f), -0.99f, 0.99f, 20, 8); pen.Paint(H(0xE8D3A2)); for (int i = 0; i < 20; i++) { float a = i * Mathf.PI / 10, b = (i + 1) * Mathf.PI / 10; pen.Tube(V(w * 0.12f + Mathf.Cos(a) * h * 0.42f, Mathf.Sin(a) * h * 0.1f + Mathf.Cos(a) * 0.05f, -0.05f), V(w * 0.12f + Mathf.Cos(b) * h * 0.42f, Mathf.Sin(b) * h * 0.1f + Mathf.Cos(b) * 0.05f, -0.05f), 0.012f, 0.012f, 4); } for (int i = 0; i < 40; i++) pen.Box(pen.Next(-w, w) * 0.48f, pen.Next(-h, h) * 0.48f, -0.037f, 0.014f, 0.014f, 0.006f); } else { pen.Paint(H(what == 1 ? 0xA9563A : 0x4D6E5A)); for (int i = 0; i < 4; i++) pen.Triangle(V(-w / 2 + i * w / 4 - 0.02f, -h / 2, -0.038f - i * 0.001f), V(-w / 2 + (i + 0.5f) * w / 4, h * (0.05f + 0.13f * ((i * 3) % 4)) - h * 0.1f, -0.038f - i * 0.001f), V(-w / 2 + (i + 1) * w / 4 + 0.02f, -h / 2, -0.038f - i * 0.001f)); pen.Paint(H(0xF6E6B8)).Dome(V(w * 0.25f, h * 0.25f, -0.034f), V(0.07f, 0.07f, 0.008f), -0.99f, 0.99f, 14, 6); } }
    static void PotPlant(float tall) { pen.Paint(Rust).Tube(V(0, 0, 0), V(0, 0.34f, 0), 0.16f, 0.22f, 14).Tube(V(0, 0.34f, 0), V(0, 0.4f, 0), 0.25f, 0.25f, 14).Paint(H(0x2E2119)).Tube(V(0, 0.4f, 0), V(0, 0.405f, 0), 0.21f, 0.21f, 14); for (int i = 0; i < 13; i++) { float a = i * 2.4f, r = 0.16f + 0.3f * pen.Next(), h = tall * (0.5f + 0.5f * (1 - i / 13f)); Vector3 f = V(0, 0.38f, 0), k = V(Mathf.Cos(a) * r * 0.5f, h, Mathf.Sin(a) * r * 0.5f), t = V(Mathf.Cos(a) * r * 1.9f, h * 0.9f, Mathf.Sin(a) * r * 1.9f); var side = V(-Mathf.Sin(a), 0, Mathf.Cos(a)) * 0.1f; pen.Paint(S(H(0x3F7A3E), pen.Next(0.75f, 1.25f))).Tube(f, k, 0.012f, 0.01f, 4).Triangle(k, k + side + (t - k) * 0.4f, t).Triangle(k, t, k - side + (t - k) * 0.4f); } }
    static void Dining() { for (int i = 0; i < 5; i++) pen.Paint(S(Honey, pen.Next(0.88f, 1.1f))).Box(0, 0.75f, -0.4f + i * 0.2f, 2f, 0.06f, 0.192f); pen.Paint(Oak); foreach (float x in new[] { -0.85f, 0.85f }) foreach (float z in new[] { -0.38f, 0.38f }) pen.Box(x, 0.36f, z, 0.09f, 0.72f, 0.09f); pen.Paint(Linen).Box(0, 0.784f, 0, 2.04f, 0.01f, 0.34f); foreach (float x in new[] { -0.55f, 0.55f }) foreach (float s in new[] { -1f, 1f }) { pen.Paint(H(0xEFEAE0)).Tube(V(x, 0.785f, s * 0.3f), V(x, 0.8f, s * 0.3f), 0.09f, 0.13f, 16).Paint(Teal).Tube(V(x + 0.24f, 0.785f, s * 0.26f), V(x + 0.24f, 0.88f, s * 0.26f), 0.035f, 0.045f, 10); } pen.Paint(Rust).Tube(V(0, 0.785f, 0), V(0, 0.86f, 0), 0.1f, 0.19f, 14); foreach (var q in new[] { (0.06f, 0.03f, 0xC93B32), (-0.06f, 0.05f, 0xE0A32E), (0f, -0.07f, 0x7FA63A) }) pen.Paint(H(q.Item3)).Dome(V(q.Item1, 0.9f, q.Item2), V(0.06f, 0.06f, 0.06f), -0.99f, 0.99f, 10, 6); }
    static void Hanging(float x, float z, float ceiling, float down, Color shade) => Here(x, 0, z, 0, () => { float y = ceiling - down; pen.Paint(Black).Tube(V(0, ceiling, 0), V(0, y + 0.2f, 0), 0.01f, 0.01f, 5).Paint(shade).Tube(V(0, y, 0), V(0, y + 0.22f, 0), 0.25f, 0.06f, 18, false).Shine(H(0xFFC46B)).Dome(V(0, y + 0.03f, 0), V(0.07f, 0.07f, 0.07f), -0.99f, 0.99f, 12, 6); Lamp(x, y - 0.1f, z, H(0xFFB45A), 1.5f, 8); });
    static void Kitchen() { for (int i = 0; i < 3; i++) { float x = -0.9f + i * 0.9f; pen.Paint(S(Teal, 1.1f)).Box(x, 0.44f, 0.02f, 0.88f, 0.84f, 0.56f).Paint(S(Teal, 1.3f)).Box(x, 0.44f, -0.27f, 0.76f, 0.7f, 0.02f).Paint(Brass).Box(x + 0.28f, 0.6f, -0.3f, 0.025f, 0.14f, 0.03f); } pen.Paint(Honey).Box(0, 0.89f, 0, 2.76f, 0.06f, 0.66f).Paint(Black).Box(0.9f, 0.93f, 0, 0.7f, 0.02f, 0.5f).Paint(H(0xB5483A)).Tube(V(0.75f, 0.94f, 0.02f), V(0.75f, 1.12f, 0.02f), 0.14f, 0.14f, 14).Paint(Black).Tube(V(0.75f, 1.14f, 0.02f), V(0.75f, 1.17f, 0.02f), 0.03f, 0.03f, 8).Paint(Stone).Box(-0.1f, 0.925f, 0, 0.6f, 0.012f, 0.4f).Paint(Brass).Tube(V(-0.1f, 0.92f, 0.24f), V(-0.1f, 1.22f, 0.24f), 0.018f, 0.018f, 8).Tube(V(-0.1f, 1.22f, 0.24f), V(-0.1f, 1.2f, 0.02f), 0.018f, 0.014f, 8).Paint(Honey).Box(-0.95f, 0.935f, 0.02f, 0.5f, 0.03f, 0.3f).Paint(H(0xC98F4E)).Dome(V(-0.95f, 1.0f, 0.02f), V(0.19f, 0.09f, 0.1f), -0.9f, 0.99f, 12, 6); }

    /// <summary>Something large, built in stages: a model of the galaxy's rings round a light that floats, on a plinth in a basin.</summary>
    static void Spheres(float x, float z)
    {
        Here(x, 0, z, 0, () =>
        {
            pen.Paint(S(Pale, 0.8f)).Tube(V(0, 0, 0), V(0, 0.22f, 0), 2.5f, 2.42f, 48).Paint(Pale).Ring(V(0, 0.36f, 0), 2.1f, 2.44f, 0.3f, 48).Paint(H(0x2B6E8C)).Tube(V(0, 0.28f, 0), V(0, 0.36f, 0), 2.1f, 2.1f, 48);
            pen.Paint(Pale).Tube(V(0, 0.2f, 0), V(0, 0.8f, 0), 1.0f, 0.82f, 8).Paint(S(Pale, 0.9f)).Tube(V(0, 0.8f, 0), V(0, 0.92f, 0), 0.95f, 0.95f, 8).Paint(Pale).Tube(V(0, 0.92f, 0), V(0, 1.7f, 0), 0.5f, 0.36f, 8).Paint(Brass).Tube(V(0, 1.7f, 0), V(0, 1.8f, 0), 0.46f, 0.5f, 16);
            for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4 + 0.39f; pen.Shine(Cyan).Box(Mathf.Cos(a) * 0.93f, 0.5f, Mathf.Sin(a) * 0.93f, 0.04f, 0.3f, 0.04f); }
            var mid = V(0, 3.35f, 0); var f = pen.Frame;
            void Hoop(float r, float thick, Vector3 up, Color c) { up = up.normalized; var s = Vector3.Cross(up, Mathf.Abs(up.y) > 0.9f ? Vector3.right : Vector3.up).normalized; pen.Within(mid, s, up, Vector3.Cross(s, up)); pen.Paint(c).Ring(Vector3.zero, r - thick, r, thick * 1.6f, 64); pen.Paint(S(c, 0.7f)); for (int i = 0; i < 24; i++) { float a = i * Mathf.PI / 12; pen.Box(Mathf.Cos(a) * (r + 0.015f), 0, Mathf.Sin(a) * (r + 0.015f), 0.05f, thick * 2f, 0.05f); } pen.Frame = f; }
            Hoop(1.5f, 0.09f, V(1, 0, 0.15f), Brass); Hoop(1.36f, 0.075f, V(0.45f, 1, 0.2f), H(0xB07A3E)); Hoop(1.22f, 0.07f, V(-0.6f, 0.8f, 0.35f), Brass); Hoop(1.08f, 0.06f, V(0.2f, 0.5f, 1), H(0xB07A3E));
            pen.Paint(Brass).Tube(V(0, 1.8f, 0), V(0, 1.92f, 0), 0.14f, 0.1f, 12);
            pen.Shine(H(0xFFC46B)).Dome(mid, V(0.36f, 0.36f, 0.36f), -0.999f, 0.999f, 24, 14);
            foreach (var (r, a, y, size, c) in new[] { (0.62f, 0.6f, 0.1f, 0.07f, 0xC97B4A), (0.8f, 2.6f, -0.14f, 0.1f, 0x4A86C9), (0.95f, 4.4f, 0.22f, 0.085f, 0xB84A36), (0.9f, 5.6f, -0.25f, 0.12f, 0xD9B77A) }) pen.Paint(H(c)).Dome(mid + V(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), V(size, size, size), -0.999f, 0.999f, 14, 8);
            // Four thin jets of water
            for (int i = 0; i < 4; i++) { float a = i * Mathf.PI / 2 + 0.785f; for (int k = 0; k < 8; k++) { Vector3 J(float t) => V(Mathf.Cos(a) * (1.95f - t * 0.75f), 0.36f + 4 * 0.62f * t * (1 - t), Mathf.Sin(a) * (1.95f - t * 0.75f)); pen.Paint(H(0xBFE4F2)).Tube(J(k / 8f), J((k + 1) / 8f), 0.022f, 0.022f, 5); } }
        });
        Lamp(x, 3.35f, z, H(0xFFC46B), 2.6f, 13);
    }

    /// <summary>A round gate of cut stone, large enough to walk through.</summary>
    static void MoonGate(float x, float z)
    {
        Here(x, 0, z, 0, () =>
        {
            const float r = 1.75f; const float up = 1.5f;
            for (int i = 0; i < 26; i++) { float a = -0.95f + i * (Mathf.PI + 1.9f) / 25; var w = V(Mathf.Cos(a), Mathf.Sin(a), 0); pen.Within(V(0, up, 0) + w * (r + 0.24f), V(w.y, -w.x, 0), w, V(0, 0, 1)); pen.Paint(S(Pale, pen.Next(0.82f, 1.05f))).Box(0, 0, 0, 0.385f, 0.48f, 0.62f, 1.12f); pen.At(V(x, 0, z)); }
            foreach (float s in new[] { -1f, 1f })
            {
                for (int k = 0; k < 9; k++) for (int c = 0; c < 4; c++)
                {
                    float y = 0.17f + k * 0.34f, x0 = 2.05f + c * 0.42f + (k % 2) * 0.1f, inside = Mathf.Sqrt(Mathf.Max(0, 2.15f * 2.15f - (y - up) * (y - up)));
                    if (x0 - 0.21f < inside - 0.12f || c * 0.34f + k * 0.34f > 3.5f) continue;
                    pen.Paint(S(Stone, pen.Next(0.74f, 1.08f))).Box(s * x0, y, 0, 0.41f, 0.33f, 0.46f);
                }
                pen.Paint(S(H(0x3C6632), 1f)); for (int i = 0; i < 11; i++) { float a = 0.5f + i * 0.13f; pen.Paint(S(H(0x3C6632), pen.Next(0.75f, 1.2f))).Boulder(V(s * Mathf.Cos(a) * 2.3f, up + Mathf.Sin(a) * 2.3f, pen.Next(-0.25f, 0.05f)), V(0.5f, 0.3f, 0.5f), 0.3f); if (i % 2 == 0) { var f = pen.Frame; pen.Within(V(s * Mathf.Cos(a) * 2.3f, up + Mathf.Sin(a) * 2.3f - 0.02f, -0.24f), 0); Flowers(0.2f, 0.04f, 5, 0.16f, 0xF4E3EC, 0xE8506A); pen.Frame = f; } }
            }
        });
    }

    static void Greenhouse(float x0, float x1, float z0, float z1)
    {
        pen.At(Vector3.zero).Seed(3); float mid = (z0 + z1) / 2; var frame = H(0xE9E6DD);
        void Bar(Vector3 a, Vector3 b) => pen.Paint(frame).Tube(a, b, 0.045f, 0.045f, 4);
        for (float x = x0; x <= x1 + 0.01f; x += 1.5f) { foreach (float z in new[] { z0, z1 }) { Bar(V(x, 0, z), V(x, 2.5f, z)); Bar(V(x, 2.5f, z), V(x, 3.9f, mid)); } }
        for (float z = z0; z <= z1 + 0.01f; z += 1.5f) Bar(V(x1, 0, z), V(x1, 2.5f + 1.4f * (1 - Mathf.Abs(z - mid) / (mid - z0)), z));
        foreach (float y in new[] { 0.06f, 0.9f, 2.5f }) { Bar(V(x0, y, z0), V(x1, y, z0)); Bar(V(x0, y, z1), V(x1, y, z1)); Bar(V(x1, y, z0), V(x1, y, z1)); } Bar(V(x0, 3.9f, mid), V(x1, 3.9f, mid));
        foreach (float s in new[] { -1f, 1f }) Bar(V(x0, 3.2f, mid + s * (mid - z0) / 2), V(x1, 3.2f, mid + s * (mid - z0) / 2));
        glass.Add(new[] { V(x0, 0, z0), V(x1, 0, z0), V(x1, 2.5f, z0), V(x0, 2.5f, z0) }); glass.Add(new[] { V(x0, 0, z1), V(x1, 0, z1), V(x1, 2.5f, z1), V(x0, 2.5f, z1) });
        glass.Add(new[] { V(x0, 2.5f, z0), V(x1, 2.5f, z0), V(x1, 3.9f, mid), V(x0, 3.9f, mid) }); glass.Add(new[] { V(x0, 2.5f, z1), V(x1, 2.5f, z1), V(x1, 3.9f, mid), V(x0, 3.9f, mid) });
        glass.Add(new[] { V(x1, 0, z0), V(x1, 0, z1), V(x1, 2.5f, z1), V(x1, 2.5f, z0) }); glass.Add(new[] { V(x1, 2.5f, z0), V(x1, 2.5f, z1), V(x1, 3.9f, mid), V(x1, 3.9f, mid) });
        for (int i = 0; i < 3; i++) Here(x0 + 1.2f + i * 1.8f, 0, z0 + 0.6f, 0, () => { pen.Paint(Oak).Box(0, 0.36f, 0, 1.6f, 0.72f, 0.7f).Paint(H(0x2E2119)).Box(0, 0.72f, 0, 1.5f, 0.04f, 0.6f); var f = pen.Frame; pen.Within(V(0, 0.72f, 0), 0); Flowers(0.7f, 0.25f, 26, 0.55f, 0xC93B32, 0xE8506A, 0xF2C14E); pen.Frame = f; });
        for (int i = 0; i < 4; i++) Here(x0 + 0.8f + i * 1.5f, 0, z1 - 0.7f, i * 50, () => PotPlant(1.5f + (i % 2) * 0.5f));
        Lamp((x0 + x1) / 2, 2.4f, mid, H(0xFFC46B), 1.8f, 9); Here((x0 + x1) / 2, 0, mid, 0, () => pen.Paint(Black).Tube(V(0, 3.9f, 0), V(0, 2.7f, 0), 0.01f, 0.01f, 4).Shine(H(0xFFC46B)).Dome(V(0, 2.58f, 0), V(0.13f, 0.13f, 0.13f), -0.99f, 0.99f, 14, 8));
    }
    static readonly List<Vector3[]> glass = new List<Vector3[]>();

    static void Cozy()
    {
        House(true);
        PitchedRoof(1.5f, 10.5f, -1.5f, 7.5f, 5.86f, 3.5f); Chimney(4.5f, 7.0f, 5.9f, 9.6f); Greenhouse(10.6f, 16.5f, 1.5f, 7.5f);
        // Under the windows, and up on the railings
        foreach (float x in new[] { 0f, 6f, 9f }) Here(x, 0.72f, -1.78f, 0, FlowerBox);
        foreach (float x in new[] { 0f, 3f, 6f, 9f }) Here(x, 3.62f, -4.68f, 0, FlowerBox);
        // The porch: a bench, a little table, rocking in the evening
        Here(8f, 0, -2.3f, 0, () => { pen.Paint(Honey); for (int i = 0; i < 4; i++) pen.Box(0, 0.45f, -0.2f + i * 0.13f, 1.7f, 0.05f, 0.11f).Box(0, 0.58f + i * 0.12f, 0.3f, 1.7f, 0.09f, 0.04f); foreach (float s in new[] { -0.75f, 0.75f }) pen.Box(s, 0.22f, 0, 0.08f, 0.44f, 0.5f).Box(s, 0.72f, 0.33f, 0.07f, 0.6f, 0.05f); Cushion(-0.5f, 0.7f, 0.16f, 10, Mustard); Cushion(0.52f, 0.7f, 0.16f, -12, Teal); });
        Here(0.1f, 0, -2.5f, 20, () => PotPlant(1.2f)); Here(5f, 0, -3.95f, 0, () => PotPlant(0.8f)); Here(1.1f, 0, -3.95f, 70, () => PotPlant(0.8f));
        Strings(V(-1.5f, 2.72f, -4.55f), V(4.5f, 2.72f, -4.55f), 0.22f, 12); Strings(V(4.5f, 2.72f, -4.55f), V(10.5f, 2.72f, -4.55f), 0.22f, 12);
        // The garden
        MoonGate(3f, -20.5f); foreach (float s in new[] { -1f, 1f }) { Here(3f + s * 9.3f, 0, -20.5f, 0, () => Fence(11.4f)); }
        Here(-12f, 0, -12.2f, 90, () => Fence(16.5f)); Here(18f, 0, -12.2f, 90, () => Fence(16.5f));
        pen.At(Vector3.zero).Seed(12);
        void Flag(float x, float z, float s) => pen.Paint(S(H(0xA39C8E), pen.Next(0.76f, 1.08f))).Boulder(V(x, -0.01f, z), V(s, 0.14f, s * pen.Next(0.8f, 1.1f)), 0.1f, 0.05f);
        for (float z = -20.4f; z < -4.8f; z += 0.56f) for (int i = -1; i <= 1; i++) { float x = 3f + i * 0.62f + pen.Next(-0.05f, 0.05f); if (new Vector2(x - 3f, z + 12.5f).magnitude < 2.6f) continue; Flag(x, z, 0.66f); }
        for (int r = 0; r < 3; r++) { float rad = 2.95f + r * 0.62f; int n = (int)(rad * Mathf.PI * 2 / 0.62f); for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n + r; Flag(3f + Mathf.Cos(a) * rad, -12.5f + Mathf.Sin(a) * rad, 0.66f); } }
        Spheres(3f, -12.5f);
        foreach (var (x, z) in new[] { (1.3f, -18.4f), (4.7f, -18.4f), (-1.9f, -12.5f), (7.9f, -12.5f), (1.3f, -6.4f), (4.7f, -6.4f) }) StreetLamp(x, z);
        foreach (float s in new[] { -1f, 1f }) { Here(3f + s * 3.1f, 0, -17f, 90, () => FlowerBed(1.1f, 0.5f)); Here(3f + s * 3f, 0, -7.2f, 90, () => FlowerBed(1.3f, 0.5f)); Here(3f + s * 6.1f, 0, -5.4f, 0, () => Hedge(4f)); }
        // A fire to sit round
        Here(-6.6f, 0, -12.6f, 0, () => { for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; pen.Paint(S(Stone, pen.Next(0.6f, 1f))).Boulder(V(Mathf.Cos(a) * 0.72f, 0.12f, Mathf.Sin(a) * 0.72f), V(0.4f, 0.34f, 0.36f), 0.16f); } pen.Paint(Dark); for (int i = 0; i < 5; i++) { float a = i * 1.257f; pen.Tube(V(Mathf.Cos(a) * 0.45f, 0.08f, Mathf.Sin(a) * 0.45f), V(-Mathf.Cos(a) * 0.05f, 0.5f, -Mathf.Sin(a) * 0.05f), 0.06f, 0.05f, 7); } Flame(0, 0.3f, 0, 1.7f); }); Lamp(-6.6f, 0.95f, -12.6f, H(0xFF7A2A), 3.4f, 12);
        foreach (var (a, c) in new[] { (0.5f, Rust), (1.75f, Teal), (3.0f, Mustard), (4.3f, Plum) }) { float x = -6.6f + Mathf.Cos(a) * 2.25f, z = -12.6f + Mathf.Sin(a) * 2.25f; Here(x, 0, z, 90 - a * Mathf.Rad2Deg, () => { pen.Paint(Honey); for (int i = 0; i < 5; i++) { pen.Box(-0.28f + i * 0.14f, 0.34f, 0, 0.125f, 0.04f, 0.6f).Box(-0.28f + i * 0.14f, 0.72f, 0.34f, 0.125f, 0.72f, 0.04f); } foreach (float s in new[] { -0.38f, 0.38f }) pen.Box(s, 0.27f, -0.25f, 0.06f, 0.54f, 0.08f).Box(s, 0.27f, 0.3f, 0.06f, 0.54f, 0.08f).Box(s, 0.55f, 0.02f, 0.13f, 0.04f, 0.72f); Soft(0, 0.4f, -0.02f, 0.6f, 0.1f, 0.54f, c); }); }
        // Vegetables in rows
        for (int b = 0; b < 3; b++) Here(11.2f + b * 2.3f, 0, -6.6f, 0, () => { pen.Paint(Oak).Box(-0.85f, 0.16f, 0, 0.07f, 0.32f, 3.4f).Box(0.85f, 0.16f, 0, 0.07f, 0.32f, 3.4f).Box(0, 0.16f, 1.7f, 1.76f, 0.32f, 0.07f).Box(0, 0.16f, -1.7f, 1.76f, 0.32f, 0.07f).Paint(H(0x3A2A1F)).Box(0, 0.13f, 0, 1.66f, 0.24f, 3.36f); for (int i = 0; i < 3; i++) for (int k = 0; k < 7; k++) { float x = -0.52f + i * 0.52f, z = -1.4f + k * 0.47f; if (b == 0) { pen.Paint(S(H(0x6FA03C), pen.Next(0.85f, 1.2f))).Boulder(V(x, 0.36f, z), V(0.38f, 0.28f, 0.38f), 0.22f); pen.Paint(H(0xA9CF6B)).Boulder(V(x, 0.43f, z), V(0.2f, 0.18f, 0.2f), 0.15f); } else if (b == 1) { pen.Paint(S(Leaf, pen.Next(0.9f, 1.3f))).Tube(V(x, 0.25f, z), V(x, 1.05f, z), 0.014f, 0.01f, 4).Boulder(V(x, 0.72f, z), V(0.3f, 0.66f, 0.3f), 0.35f); for (int t = 0; t < 4; t++) pen.Paint(H(0xD23A2C)).Dome(V(x + pen.Next(-0.15f, 0.15f), pen.Next(0.5f, 0.95f), z - 0.14f + pen.Next(-0.05f, 0.05f)), V(0.045f, 0.045f, 0.045f), -0.99f, 0.99f, 8, 5); } else if (k % 2 == 0) { pen.Paint(S(Leaf, 1.1f)).Boulder(V(x, 0.3f, z + 0.1f), V(0.5f, 0.16f, 0.5f), 0.35f).Paint(S(H(0xDE7A22), pen.Next(0.9f, 1.1f))).Dome(V(x, 0.37f, z), V(0.17f, 0.13f, 0.17f), -0.95f, 0.95f, 10, 6); } } });
        // A pond with a bridge
        Here(12.6f, 0, -14.4f, 0, () => { pen.Paint(H(0x1F5A70)).Tube(V(0, -0.1f, 0), V(0, 0.03f, 0), 2.9f, 2.9f, 40); for (int i = 0; i < 34; i++) { float a = i * Mathf.PI / 17; if (Mathf.Abs(Mathf.Sin(a)) < 0.22f) continue; pen.Paint(S(Stone, pen.Next(0.65f, 1.05f))).Boulder(V(Mathf.Cos(a) * 3f, 0.06f, Mathf.Sin(a) * 3f), V(0.62f, 0.4f, 0.55f), 0.2f); } for (int i = 0; i < 15; i++) { float x = -3.5f + i * 0.5f; float y(float q) => 0.12f + 0.85f * Mathf.Max(0, 1 - q * q / 12.25f); pen.Paint(S(Honey, pen.Next(0.85f, 1.1f))).Box(x, y(x), 0, 0.46f, 0.07f, 1.2f); if (i < 14) foreach (float s in new[] { -0.58f, 0.58f }) { pen.Paint(Tile).Tube(V(x, y(x) + 0.75f, s), V(x + 0.5f, y(x + 0.5f) + 0.75f, s), 0.045f, 0.045f, 6); if (i % 2 == 0) pen.Tube(V(x, y(x), s), V(x, y(x) + 0.8f, s), 0.045f, 0.045f, 6); } } foreach (var (x, z) in new[] { (-1f, -1.5f), (0.6f, -1.9f), (1.5f, -1.2f), (-0.4f, 1.6f) }) { pen.Paint(H(0x4E8A45)).Tube(V(x, 0.03f, z), V(x, 0.05f, z), 0.26f, 0.26f, 12).Paint(H(0xF1C7DA)); for (int p = 0; p < 7; p++) { float a = p * 0.9f; pen.Tube(V(x, 0.06f, z), V(x + Mathf.Cos(a) * 0.11f, 0.17f, z + Mathf.Sin(a) * 0.11f), 0.035f, 0.004f, 5); } } });
        // Indoors
        Hearth(4.5f, 7.12f, 0);
        Here(4.5f, 0, 4.3f, 0, () => Rug(3.9f, 2.7f, H(0x74413F), H(0xD9C39A), H(0x3C5A62)));
        Here(4.5f, 0, 2.95f, 180, () => { Sofa(2.3f, Teal); Cushion(-0.75f, 0.72f, 0.06f, 15, Mustard); Cushion(0.76f, 0.72f, 0.06f, -15, Rust); pen.Paint(Linen).Box(0.35f, 0.94f, 0.36f, 0.5f, 0.025f, 0.28f).Box(0.35f, 0.74f, 0.215f, 0.5f, 0.42f, 0.02f); });
        Here(2.1f, 0, 4.9f, 262, () => { Sofa(1.05f, Rust); Cushion(0, 0.7f, 0.06f, 0, Linen); }); Here(6.9f, 0, 4.9f, 98, () => { Sofa(1.05f, Rust); Cushion(0, 0.7f, 0.06f, 0, Mustard); });
        Here(4.5f, 0, 4.5f, 0, () => { pen.Paint(Honey).Tube(V(0, 0.36f, 0), V(0, 0.42f, 0), 0.52f, 0.52f, 24).Paint(Oak); for (int i = 0; i < 3; i++) { float a = i * 2.094f; pen.Tube(V(Mathf.Cos(a) * 0.4f, 0, Mathf.Sin(a) * 0.4f), V(Mathf.Cos(a) * 0.25f, 0.36f, Mathf.Sin(a) * 0.25f), 0.03f, 0.035f, 6); } pen.Paint(H(0x2F4F6F)).Box(-0.18f, 0.44f, 0.06f, 0.26f, 0.035f, 0.19f).Paint(H(0xC79A3E)).Box(-0.17f, 0.475f, 0.05f, 0.24f, 0.03f, 0.17f).Paint(Linen).Tube(V(0.2f, 0.42f, -0.1f), V(0.2f, 0.52f, -0.1f), 0.04f, 0.05f, 10).Tube(V(0.1f, 0.42f, 0.24f), V(0.1f, 0.52f, 0.24f), 0.04f, 0.05f, 10); });
        Here(2.35f, 0, 7.12f, 0, () => Books(1.5f, 2.3f)); Here(6.65f, 0, 7.12f, 0, () => Books(1.5f, 2.3f));
        Here(4.5f, 2.12f, 6.84f, 0, () => Picture(1.3f, 0.78f, 0)); Here(-1.36f, 1.75f, 6f, 270, () => Picture(0.9f, 0.65f, 1)); Here(-1.36f, 1.75f, 0f, 270, () => Picture(0.9f, 0.65f, 2));
        Here(0.1f, 0, 6.6f, 30, () => PotPlant(1.5f)); Here(8.1f, 0, 6.9f, 30, () => PotPlant(1.2f));
        Here(0.9f, 0, 2.1f, 90, Dining); foreach (var (x, z, t) in new[] { (0f, 1.6f, 270f), (0f, 2.7f, 270f), (1.8f, 1.6f, 90f), (1.8f, 2.7f, 90f) }) Here(x, 0, z, t, () => Chair(Mustard));
        Here(7.4f, 0, -1.05f, 180, Kitchen);
        Hanging(0.9f, 2.1f, 2.72f, 0.75f, Rust); Hanging(4.5f, 4.3f, 2.72f, 0.4f, Teal); Hanging(7.4f, -0.2f, 2.72f, 0.55f, Rust);
        // Light in the rooms above, so that somebody seems to be at home
        Lamp(6f, 4.9f, 3f, H(0xFFB45A), 3.4f, 11); Lamp(3.2f, 4.9f, 0.6f, H(0xFFB45A), 2.4f, 8); Lamp(8.6f, 4.9f, 0.6f, H(0xFFB45A), 2.4f, 8);
    }

    // ------------------------------------------------------------ what stands round it: scenery for the picture

    static void Wood(bool garden)
    {
        var r = new System.Random(11); float R(float a, float b) => a + (b - a) * (float)r.NextDouble();
        for (int i = 0; i < 230; i++)
        {
            float x = R(-62, 70), z = R(-22, 85); if (x > -15.5f && x < 25 && z < 14) continue; if (z < 0 && x > -17 && x < 24) continue; if (z < -8 && (x < -18 && x > -30)) continue;
            float tall = R(5.5f, 10.5f) * (z > 30 ? 1.25f : 1f); bool fir = r.NextDouble() < 0.55; pen.At(V(x, Ground(x, z) - 0.1f, z), R(0, 360)).Seed(i * 77 + 5);
            pen.Paint(H(0x54402F)).Tube(Vector3.zero, V(0, tall * 0.55f, 0), tall * 0.03f, tall * 0.016f, 7);
            if (fir) for (int k = 0; k < 6; k++) pen.Paint(S(H(0x2F5136), pen.Next(0.75f, 1.2f))).Tube(V(pen.Next(-0.05f, 0.05f), tall * (0.16f + k * 0.13f), 0), V(0, tall * (0.37f + k * 0.13f), 0), tall * (0.22f - k * 0.032f), tall * 0.012f, 9);
            else for (int k = 0; k < 8; k++) { float a = k * 2.4f, q = k == 0 ? 0 : 0.17f; pen.Paint(S(k % 3 == 0 ? H(0x6E8A3A) : H(0x557A3A), pen.Next(0.8f, 1.2f))).Boulder(V(Mathf.Cos(a) * q * tall, tall * (0.55f + 0.045f * k), Mathf.Sin(a) * q * tall), V(0.36f, 0.3f, 0.36f) * tall, 0.16f); }
        }
        for (int i = 0; i < 46; i++) { float x = R(-26, 34), z = R(-26, 20); if (x > -13 && x < 23 && z > -23) continue; pen.At(V(x, Ground(x, z), z), R(0, 360)).Seed(i + 900).Paint(S(H(0x777A7C), R(0.7f, 1.05f))).Boulder(V(0, 0.15f, 0), V(R(0.5f, 1.8f), R(0.4f, 1.1f), R(0.5f, 1.5f)), 0.18f); }
    }
    static float Ground(float x, float z) { float d = Mathf.Max(0, Mathf.Max(Mathf.Max(-13 - x, x - 25), Mathf.Max(-24 - z, z - 11))); float s = Mathf.Clamp01(d / 30); return -0.1f + s * s * (3 - 2 * s) * (5f + 4f * Mathf.Sin(x * 0.05f + 1) + 3f * Mathf.Cos(z * 0.06f)); }

    static void Write(string path)
    {
        using var w = new StreamWriter(path + ".json"); using var b = new BinaryWriter(File.Create(path + ".bin"));
        string F(float v) => v.ToString("0.####", CultureInfo.InvariantCulture); int at = 0; var parts = new List<string>();
        void Part(Pen.Layer l, string glow) { foreach (var p in l.points) { b.Write(p.x); b.Write(p.y); b.Write(-p.z); } foreach (var n in l.normals) { b.Write(n.x); b.Write(n.y); b.Write(-n.z); } foreach (var c in l.colours) { b.Write(c.r); b.Write(c.g); b.Write(c.b); b.Write((byte)255); } for (int i = 0; i < l.triangles.Count; i += 3) { b.Write(l.triangles[i]); b.Write(l.triangles[i + 2]); b.Write(l.triangles[i + 1]); } parts.Add($"{{\"at\":{at},\"n\":{l.points.Count},\"t\":{l.triangles.Count},\"glow\":{glow}}}"); at += l.points.Count * 28 + l.triangles.Count * 4; }
        Part(pen.solid, "null"); foreach (var g in pen.glows) if (!g.Value.Empty) Part(g.Value, $"[{g.Key.r},{g.Key.g},{g.Key.b}]");
        w.Write($"{{\"parts\":[{string.Join(",", parts)}],\"lamps\":[{string.Join(",", lamps.Select(l => $"[{F(l.at.x)},{F(l.at.y)},{F(-l.at.z)},{F(l.c.r)},{F(l.c.g)},{F(l.c.b)},{F(l.power)},{F(l.range)}]"))}],\"glass\":[{string.Join(",", glass.Select(q => "[" + string.Join(",", q.Select(p => $"{F(p.x)},{F(p.y)},{F(-p.z)}")) + "]"))}]}}");
    }

    public static void Run(string[] a)
    {
        Directory.CreateDirectory(a[1]); bool bad = false;
        foreach (bool cozy in new[] { false, true })
        {
            pen = new Pen(); site = new Site(); view = new SiteView(site, new GameObject("Here").transform); lamps.Clear(); glass.Clear(); refused = 0;
            if (cozy) Cozy(); else Today();
            foreach (var p in site.pieces)
            {
                // A window in the game is a hole with bars, and a door stands open once somebody is near
                Pieces.Draw(pen, p); if (p.kind != "door") continue;
                float t = p.turn * Mathf.Deg2Rad; pen.At(V(p.x, p.y, p.z) + V(Mathf.Cos(t), 0, -Mathf.Sin(t)) * -0.54f, p.turn); Pieces.Leaf(pen, Items.Wall(p.matter));
            }
            var cost = site.pieces.Where(p => Pieces.Get(p.kind).Building).GroupBy(p => Items.Wall(p.matter).item).Select(g => $"{g.Sum(p => Pieces.Get(p.kind).cost)} {g.Key}");
            Wood(cozy); Write(a[1] + (cozy ? "/cozy" : "/house")); bad |= refused > 0;
            Console.WriteLine($"{(cozy ? "cozy" : "house")}: {site.pieces.Count} pieces of the game, {refused} refused, {string.Join(", ", cost)}; {lamps.Count} lamps, {pen.solid.triangles.Count / 3} triangles");
        }
        if (bad) Environment.Exit(1);
    }
}
