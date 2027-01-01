// sim3.dll cozy <folder>: a plain house (house) and one with everything that a home can have (cozy), both put up piece by piece by the
// game's own rules and drawn with its own pen. Each goes into <folder> as points, colours, lights and lamps, and cozy.js draws them.
// The home itself is Scripts/Crafting/ShowHome.cs, which the editor shows as well. What one can do in it is tried in Garden3.cs.
using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Globalization;using System.Reflection;
using UnityEngine;using Nostravector;
static class Cozy3
{
    static Color H(int c) => Items.Hex(c);
    static Color S(Color c, float by) => Pen.Shade(c, by);
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
    static readonly Color Warm = H(0xFF9A3C);

    static readonly List<(Vector3 at, Color c, float power, float range)> lamps = new List<(Vector3, Color, float, float)>();
    static Pen pen; static Site site; static SiteView view; static int refused;

    static void Lamp(float x, float y, float z, Color c, float power = 1f, float range = 9f) => lamps.Add((V(x, y, z), c, power, range));

    // ------------------------------------------------------------ today: every piece has to pass Builder's rules

    static void Put(Placed p)
    {
        string kind = p.kind;
        // Only what lines up with the grid has cells and edges to itself
        string why = (Pieces.Get(kind).snap == Snap.Free ? null : (string)typeof(Builder).GetMethod("Taken", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { site, p })) ?? Builder.Stands(view, p);
        if (why != null) { Console.WriteLine($"  REFUSED {kind} at {p.x} {p.y} {p.z}: {why}"); refused++; return; }
        site.pieces.Add(p); view.Changed();
    }
    static void Goods(string kind, float x, float level, float z, float turn = 0f, string text = "")
    {
        Put(new Placed { kind = kind, x = x, y = level * Pieces.Storey, z = z, turn = turn, text = text });
        if (kind == "lantern") Lamp(x, level * 3f + 0.35f, z, Warm, 1f);
    }

    static void Today()
    {
        ShowHome.Build(Put, false);
        void Floor(int i, int k) => Put(new Placed { kind = "floor", matter = "stone", x = i * 3f, z = k * 3f });
        for (int k = -2; k >= -6; k--) Floor(1, k);
        foreach (int i in new[] { 0, -1, 2, 3 }) Floor(i, -4);
        Goods("sign", 0.1f, 0, -8.2f, 25f, "HOME SWEET HOME");
        foreach (float z in new[] { -16f, -10.4f, -7f }) { Goods("lantern", 1.75f, 0, z); Goods("lantern", 4.25f, 0, z); }
        foreach (float x in new[] { -1f, 1.6f, 4.4f, 9.9f }) Goods("lantern", x, 0, -4.05f);
        Goods("lantern", 0.6f, 0, 6.6f); Goods("lantern", 6f, 0, 1.4f); Goods("lantern", 9.6f, 0, 0f); Goods("lantern", 12f, 0, 7f); Goods("lantern", 15.9f, 0, 2f);
        Goods("lantern", 4f, 1, 0.2f); Goods("lantern", 8.8f, 1, 0.4f); Goods("lantern", 3.4f, 1, 6.6f); Goods("lantern", -1f, 1, -4f); Goods("lantern", 9.9f, 1, -4f);
        Goods("table", 4.2f, 0, 6.5f); Goods("furnace", 7.2f, 0, 6.6f); Goods("chest", 0f, 0, 6.8f); Goods("chest", 9.7f, 0, 6.8f); Goods("mannequin", 0f, 0, 0f, 315f);
        Goods("bed", 4f, 1, 5.4f); Goods("rover", 20f, 0, 0f, 215f); Goods("teleporter", 9f, 0, -12f);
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

    static IEnumerable<(string item, int count)> Spent(Placed p) => Pieces.Get(p.kind) is var k && k.Building ? new[] { (Items.Wall(p.matter).item, k.cost) } : k.Bagged ? new (string, int)[0] : Cozy.Spent(p);

    static void Write(string path)
    {
        using var w = new StreamWriter(path + ".json"); using var b = new BinaryWriter(File.Create(path + ".bin"));
        string F(float v) => v.ToString("0.####", CultureInfo.InvariantCulture); int at = 0; var parts = new List<string>();
        void Part(Pen.Layer l, string glow, bool clear = false) { foreach (var p in l.points) { b.Write(p.x); b.Write(p.y); b.Write(-p.z); } foreach (var n in l.normals) { b.Write(n.x); b.Write(n.y); b.Write(-n.z); } foreach (var c in l.colours) { b.Write(c.r); b.Write(c.g); b.Write(c.b); b.Write((byte)255); } for (int i = 0; i < l.triangles.Count; i += 3) { b.Write(l.triangles[i]); b.Write(l.triangles[i + 2]); b.Write(l.triangles[i + 1]); } parts.Add($"{{\"at\":{at},\"n\":{l.points.Count},\"t\":{l.triangles.Count},\"glow\":{glow},\"clear\":{(clear ? 1 : 0)}}}"); at += l.points.Count * 28 + l.triangles.Count * 4; }
        Part(pen.solid, "null"); if (!pen.glass.Empty) Part(pen.glass, "null", true); foreach (var g in pen.glows) if (!g.Value.Empty) Part(g.Value, $"[{g.Key.r},{g.Key.g},{g.Key.b}]");
        w.Write($"{{\"parts\":[{string.Join(",", parts)}],\"lamps\":[{string.Join(",", lamps.Select(l => $"[{F(l.at.x)},{F(l.at.y)},{F(-l.at.z)},{F(l.c.r)},{F(l.c.g)},{F(l.c.b)},{F(l.power)},{F(l.range)}]"))}]}}");
    }

    public static void Run(string[] a)
    {
        Directory.CreateDirectory(a[1]); bool bad = false;
        foreach (bool cozy in new[] { false, true })
        {
            pen = new Pen(); site = new Site(); view = new SiteView(site, new GameObject("Here").transform); lamps.Clear(); refused = 0;
            if (cozy) ShowHome.Build(Put); else Today();
            foreach (var p in site.pieces) { view.Fit(p); if (p.kind != "lantern" && Cozy.Shines(p) is Glow g) lamps.Add((g.at, g.colour, g.power / 2f, g.range)); }
            foreach (var p in site.pieces)
            {
                // A window in the game is a hole with bars, and a door stands open once somebody is near
                Pieces.Draw(pen, p, true); if (p.kind != "door") continue;
                float t = p.turn * Mathf.Deg2Rad; pen.At(V(p.x, p.y, p.z) + V(Mathf.Cos(t), 0, -Mathf.Sin(t)) * -0.54f, p.turn); Pieces.Leaf(pen, Items.Wall(p.matter));
            }
            var cost = site.pieces.SelectMany(Spent).GroupBy(n => n.item).OrderByDescending(g => g.Sum(n => n.count)).Select(g => $"{g.Sum(n => n.count)} {g.Key}");
            Wood(cozy); Write(a[1] + (cozy ? "/cozy" : "/house")); bad |= refused > 0;
            Console.WriteLine($"{(cozy ? "cozy" : "house")}: {site.pieces.Count} pieces of the game, {refused} refused, {string.Join(", ", cost)}; {lamps.Count} lamps, {pen.solid.triangles.Count / 3} triangles");
        }
        if (bad) Environment.Exit(1);
    }
}
