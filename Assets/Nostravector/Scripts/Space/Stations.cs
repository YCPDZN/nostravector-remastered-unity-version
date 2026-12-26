using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Every system has a space station, and none is called like another. What it is called, who keeps it, what it pays and in what light it
    /// lies follows from the system, so nothing of it is saved. Outside it is a long keel with a lit mouth in it and two wheels around it;
    /// inside is one great hall with landing pads, and a terrace at its end.
    /// </summary>
    public class SpaceStation
    {
        static readonly string[] Kinds = { "Reach", "Anchorage", "Halt", "Exchange", "Terminus", "Haven", "Lantern", "Crossing", "Quay", "Moorings", "Watch", "Gallery", "Roads", "Wharf", "Landing", "Beacon" };
        static readonly string[] Trades = { "Mining", "Shipbuilding", "Scientific", "Agrarian", "Trading", "Salvage", "Medical", "Military" };
        static readonly string[] Wealths = { "Struggling", "Modest", "Comfortable", "Wealthy" };
        static readonly string[] Moods = { "Calm", "Watchful", "Uneasy", "Contested" };
        static readonly int[] Lights = { 0xFF7AB8, 0x5AD8FF, 0xFFB45A, 0x8CFF9A, 0xB48CFF, 0xFF6A5A, 0x6AFFE0, 0xFFE27A };

        public readonly StarSystem system;
        public readonly string name, realm, trade, mood;
        /// <summary>0 to 3.</summary>
        public readonly int wealth;
        public string Wealth => Wealths[wealth];
        /// <summary>The colour of its lamps, and a second one beside it.</summary>
        public readonly Color light, other;
        /// <summary>What it gives for goods, and asks for warp cells, as a part of what is usual.</summary>
        public readonly float gives, asks;
        public readonly int seed;

        static readonly Dictionary<string, SpaceStation> known = new Dictionary<string, SpaceStation>();
        public static SpaceStation Of(StarSystem system)
        {
            if (known.TryGetValue(system.id, out var s)) return s;
            return known[system.id] = new SpaceStation(system);
        }

        SpaceStation(StarSystem system)
        {
            this.system = system;
            seed = 31;
            foreach (char c in system.id) seed = unchecked(seed * 131 + c) & 0x7FFFFFF;
            var luck = new System.Random(seed);
            // One of them is in the browser game already.
            var real = Array.Find(system.worlds, w => w.kind == "station");
            name = real != null ? real.name : system.id == "sol" ? "Sol Reach" : $"{system.name} {Kinds[luck.Next(Kinds.Length)]}";
            realm = Galaxy.Realm(system.Flag(3));
            if (realm.Length == 0) realm = "Unclaimed";
            trade = Trades[luck.Next(Trades.Length)];
            wealth = Mathf.Clamp(luck.Next(4) + (Galaxy.Banner(realm).HasValue ? 1 : 0) - (luck.Next(3) == 0 ? 1 : 0), 0, 3);
            mood = Moods[system.id == "sol" ? 3 : luck.Next(4)];
            gives = 0.82f + 0.13f * wealth + 0.10f * (float)luck.NextDouble();
            asks = 1.20f - 0.09f * wealth + 0.08f * (float)luck.NextDouble();
            light = Galaxy.Banner(realm) is Color32 banner ? Color.Lerp(banner, Color.white, 0.18f) : Items.Hex(Lights[luck.Next(Lights.Length)]);
            other = Items.Hex(Lights[luck.Next(Lights.Length)]);
        }

        // ------------------------------------------------------------ what it buys

        /// <summary>What goods are worth where nobody is in a hurry. In the order in which they are listed.</summary>
        public static readonly (string id, int worth)[] Goods =
        {
            ("scrap", 25), ("coal", 30), ("iron", 90), ("crystal", 160), ("lapis", 380), ("gold", 420), ("obsidian", 700), ("emerald", 900), ("ruby", 950), ("sapphire", 950), ("diamond", 2400), ("sunstone", 3200), ("lunar", 3200), ("bedrock", 4000), ("carax", 5000)
        };
        public int Pays(string id) => Mathf.Max(1, Mathf.RoundToInt(Array.Find(Goods, g => g.id == id).worth * gives));
        public int Cell => Mathf.RoundToInt(850f * asks / 10f) * 10;
        public int Repair => 40;

        // ============================================================ outside

        /// <summary>Metres from the middle of it to the mouth, and how big that is.</summary>
        public const float Mouth = 330f, MouthWide = 88f, MouthHigh = 40f;

        /// <summary>The whole of it from outside. The mouth is at +z.</summary>
        public Transform Outside(Transform parent)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(seed);
            Color plate = Color.Lerp(Items.Hex(0x7C848E), light, 0.10f), dark = Items.Hex(0x343A44), deep = Items.Hex(0x14171E);
            float w = MouthWide * 0.5f + 22f, h = MouthHigh * 0.5f + 20f;
            // The keel, in six segments that get thinner towards the stern
            for (int i = 0; i < 6; i++)
            {
                float z1 = Mouth - 12f - i * 108f, z0 = z1 - 104f, a = 1f - i * 0.085f, b = 1f - (i + 1) * 0.085f;
                Hull(pen, z0, z1, w * b, h * b, w * a, h * a, Pen.Shade(plate, 0.92f + 0.12f * pen.Next()));
                Hull(pen, z0 - 4f, z0, w * b * 0.93f, h * b * 0.93f, w * b * 0.93f, h * b * 0.93f, dark);
                // Windows, in rows
                pen.Shine(i % 2 == 0 ? Items.Hex(0xFFE2AE) : light);
                for (int k = 0; k < 16; k++)
                {
                    if (pen.Next() < 0.35f) continue;
                    float z = z0 + 8f + k * 5.6f, t = (z - z0) / (z1 - z0), wide = Mathf.Lerp(b, a, t) * w;
                    foreach (int s in new[] { -1, 1 }) foreach (float y in new[] { -0.32f, 0.02f, 0.34f }) if (pen.Next() < 0.72f) pen.Box(s * (wide + 0.25f), y * h, z, 0.5f, 1.5f, 3.2f);
                }
            }
            // The mouth: a collar around it, and light in it
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(plate).Box(s * (MouthWide * 0.5f + 12f), 0f, Mouth - 4f, 24f, MouthHigh + 48f, 30f);
                pen.Paint(plate).Box(0f, s * (MouthHigh * 0.5f + 12f), Mouth - 4f, MouthWide + 48f, 24f, 30f);
                pen.Shine(light).Box(s * (MouthWide * 0.5f + 1.2f), 0f, Mouth + 11.4f, 2.4f, MouthHigh + 4.8f, 1f).Box(0f, s * (MouthHigh * 0.5f + 1.2f), Mouth + 11.4f, MouthWide + 4.8f, 2.4f, 1f);
                pen.Paint(dark).Box(s * (MouthWide * 0.5f + 20f), 0f, Mouth + 14f, 5f, MouthHigh + 20f, 12f);
                // Lamps that lead in
                pen.Shine(other);
                for (int i = 0; i < 6; i++) pen.Box(s * (MouthWide * 0.5f - 3f), -MouthHigh * 0.5f + 0.6f, Mouth + 26f + i * 22f, 1.4f, 1.4f, 5f);
            }
            pen.Paint(deep).Box(0f, 0f, Mouth - 40f, MouthWide, MouthHigh, 2f);
            pen.Shine(Pen.Shade(light, 0.55f)).Box(0f, 0f, Mouth - 38f, MouthWide * 0.92f, MouthHigh * 0.82f, 1f);
            for (int i = 0; i < 5; i++) pen.Shine(Pen.Shade(light, 0.75f)).Box(0f, -MouthHigh * 0.5f + 0.5f, Mouth - 32f + i * 8f, MouthWide * 0.3f, 0.6f, 1.2f);
            // A tower on its back, and masts at the stern
            pen.Paint(plate).Box(0f, h * 0.8f + 34f, 40f, 34f, 70f, 74f, 0.62f).Paint(dark).Box(0f, h * 0.8f + 74f, 36f, 26f, 14f, 50f, 0.8f);
            pen.Shine(Items.Hex(0xFFE2AE)).Box(0f, h * 0.8f + 75f, 36f, 26.8f, 3f, 50.8f);
            foreach (int s in new[] { -1, 0, 1 }) pen.Paint(dark).Tube(new Vector3(s * 18f, s == 0 ? 14f : 0f, -330f), new Vector3(s * 26f, s == 0 ? 22f : -4f, -430f - 40f * (s == 0 ? 1f : 0f)), 2.2f, 0.5f, 8);
            pen.Shine(Items.Hex(0xFF4030)).Dome(new Vector3(0f, 22f, -472f), Vector3.one * 2.4f, -1f, 1f, 8, 4);
            Shown.Under(root, pen, "Keel");
            // Two wheels that turn around it, one this way and one that
            for (int i = 0; i < 2; i++)
            {
                pen = new Pen().Seed(seed + i * 77);
                float r = i == 0 ? 236f : 172f, thick = i == 0 ? 15f : 11f;
                const int Pieces = 40;
                for (int k = 0; k < Pieces; k++)
                {
                    float a = k / (float)Pieces * Mathf.PI * 2f, b = (k + 1) / (float)Pieces * Mathf.PI * 2f;
                    Vector3 p = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * r, q = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * r;
                    pen.Paint(Pen.Shade(k % 5 == 0 ? dark : plate, 0.9f + 0.2f * pen.Next())).Tube(p, q, thick, thick, 8, false);
                    if (k % 5 != 0) { var m = (p + q) * 0.5f; pen.Shine(k % 2 == 0 ? light : Items.Hex(0xFFE2AE)).Tube(p * (1f - (thick - 0.2f) / r), q * (1f - (thick - 0.2f) / r), 1.1f, 1.1f, 4, false); pen.Shine(light).Tube(m + new Vector3(0f, 0f, thick - 0.4f), m * 1.002f + new Vector3(0f, 0f, thick + 0.8f), 2f, 2f, 6); }
                }
                for (int k = 0; k < 4; k++) { float a = (k + 0.5f) * Mathf.PI * 0.5f; var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f); pen.Paint(dark).Tube(way * 40f, way * r, 5.5f, 4f, 8, false); }
                var wheel = new GameObject("Wheel").transform;
                wheel.SetParent(root, false);
                wheel.localPosition = new Vector3(0f, 0f, i == 0 ? 90f : -120f);
                Shown.Under(wheel, pen, "Wheel");
                wheel.gameObject.AddComponent<Turning>().pace = i == 0 ? 2.2f : -3.1f;
            }
            return root;
        }

        /// <summary>A length of the keel: eight sides, wider than it is high.</summary>
        static void Hull(Pen pen, float z0, float z1, float w0, float h0, float w1, float h1, Color c)
        {
            Vector3 P(int i, float w, float h, float z)
            {
                float cut = 0.42f, x = i is 0 or 1 or 4 or 5 ? 1f - cut : 1f, y = i is 2 or 3 or 6 or 7 ? 1f - cut : 1f;
                int sx = i is 1 or 2 or 3 or 4 ? 1 : -1, sy = i is 0 or 1 or 2 or 7 ? 1 : -1;
                return new Vector3(sx * x * w, sy * y * h, z);
            }
            for (int i = 0; i < 8; i++)
            {
                int j = (i + 1) % 8;
                pen.Paint(Pen.Shade(c, 1f - 0.05f * (i % 3)));
                pen.Quad(P(j, w1, h1, z1), P(j, w0, h0, z0), P(i, w0, h0, z0), P(i, w1, h1, z1));
            }
            pen.Paint(Pen.Shade(c, 0.8f));
            for (int i = 1; i < 7; i++) { pen.Triangle(P(0, w0, h0, z0), P(i, w0, h0, z0), P(i + 1, w0, h0, z0)); pen.Triangle(P(0, w1, h1, z1), P(i + 1, w1, h1, z1), P(i, w1, h1, z1)); }
        }

        // ============================================================ inside

        public const float Half = 46f, Front = 84f, End = -58f, High = 36f, Terrace = 2.4f, Stairs = -30f, Edge = -36f;
        /// <summary>Where the wanderer's own ship comes down.</summary>
        public static readonly Vector3 Own = new Vector3(0f, 0f, -6f);
        /// <summary>The pads of the ships that are for sale, and which way those look.</summary>
        public static (Vector3 at, float turn) Pad(int i) => (new Vector3(i % 2 == 0 ? -27f : 27f, 0f, 62f - i / 2 * 27f), i % 2 == 0 ? 90f : -90f);
        /// <summary>The four desks on the terrace.</summary>
        public static readonly Vector3[] Desks = { new Vector3(-30f, Terrace, -49f), new Vector3(-10f, Terrace, -49f), new Vector3(10f, Terrace, -49f), new Vector3(30f, Terrace, -49f) };
        public static readonly string[] Signs = { "SHIPS", "TRADE", "COURIER", "HANGAR" };

        /// <summary>How high the floor is.</summary>
        public static float Floor(float x, float z) => z <= Edge ? Terrace : z >= Stairs ? 0f : Mathf.Ceil((Stairs - z) / (Stairs - Edge) * 8f) / 8f * Terrace;

        public Transform Inside(Transform parent)
        {
            var root = new GameObject(name + ", inside").transform;
            root.SetParent(parent, false);
            var pen = new Pen().Seed(seed);
            Color wall = Color.Lerp(Items.Hex(0x8A93A0), light, 0.10f), pale = Color.Lerp(Items.Hex(0xC4CAD2), light, 0.08f), dark = Items.Hex(0x343A45), floor = Items.Hex(0x707987), gold = Items.Hex(0xC79A50);
            // The floor, in plates, with a runway down the middle
            for (int x = -6; x < 6; x++) for (int z = 0; z < 15; z++)
            {
                float cx = (x + 0.5f) * 7.67f, cz = Front - 4f - z * 7.6f;
                if (cz < Stairs) continue;
                pen.Paint(Pen.Shade(floor, 0.88f + 0.2f * pen.Next())).Box(cx, -0.25f, cz, 7.6f, 0.5f, 7.53f);
            }
            pen.Paint(dark).Box(0f, -0.6f, 26f, Half * 2f, 0.4f, 116f);
            foreach (int s in new[] { -1, 1 })
            {
                pen.Shine(light).Box(s * 8f, 0.02f, 34f, 0.22f, 0.05f, 96f);
                for (int i = 0; i < 12; i++) pen.Shine(other).Box(s * 1.4f, 0.02f, Front - 6f - i * 7f, 0.5f, 0.05f, 2.4f);
            }
            // The arches: they carry the hall, and the light runs along them
            const int Ribs = 15, Steps = 14;
            Vector3 On(int k, float grow) { float a = k / (float)Steps * Mathf.PI; return new Vector3(-Mathf.Cos(a) * (Half + grow), Mathf.Pow(Mathf.Sin(a), 0.72f) * (High + grow), 0f); }
            for (int i = 0; i < Ribs; i++)
            {
                float z = Front - i * (Front - End) / (Ribs - 1);
                var at = new Vector3(0f, 0f, z);
                for (int k = 0; k < Steps; k++)
                {
                    pen.Paint(i % 2 == 0 ? pale : wall).Tube(On(k, 0.4f) + at, On(k + 1, 0.4f) + at, 1.35f, 1.35f, 6, false);
                    pen.Shine(i % 3 == 0 ? other : light).Tube(On(k, -0.9f) + at, On(k + 1, -0.9f) + at, 0.17f, 0.17f, 4, false);
                }
            }
            for (int i = 0; i < Ribs - 1; i++)
            {
                float z1 = Front - i * (Front - End) / (Ribs - 1), z0 = Front - (i + 1) * (Front - End) / (Ribs - 1);
                for (int k = 0; k < Steps; k++)
                {
                    // Here and there a pane instead of a plate, and the stars behind it
                    if (k is > 4 and < 9 && (i + k) % 3 == 0) { foreach (float u in new[] { 0f, 1f }) pen.Paint(dark).Tube(Vector3.Lerp(On(k, 0.6f), On(k + 1, 0.6f), u) + new Vector3(0f, 0f, z0), Vector3.Lerp(On(k, 0.6f), On(k + 1, 0.6f), u) + new Vector3(0f, 0f, z1), 0.35f, 0.35f, 5, false); continue; }
                    Vector3 a = On(k, 0.6f), b = On(k + 1, 0.6f);
                    pen.Paint(Pen.Shade(wall, 0.62f + 0.22f * pen.Next())).Quad(new Vector3(a.x, a.y, z0), new Vector3(b.x, b.y, z0), new Vector3(b.x, b.y, z1), new Vector3(a.x, a.y, z1));
                    pen.Quad(new Vector3(a.x, a.y, z1), new Vector3(b.x, b.y, z1), new Vector3(b.x, b.y, z0), new Vector3(a.x, a.y, z0));
                }
                // Along the walls: pipes, crates and lit niches
                foreach (int s in new[] { -1, 1 })
                {
                    pen.Paint(dark).Box(s * (Half - 1.2f), 1.3f, (z0 + z1) * 0.5f, 1.6f, 2.6f, 9.2f);
                    pen.Shine(pen.Next() < 0.5f ? light : Items.Hex(0xFFE2AE)).Box(s * (Half - 2.06f), 1.7f, (z0 + z1) * 0.5f, 0.12f, 0.7f, 5.6f);
                    if (z0 > Stairs + 2f && pen.Next() < 0.55f)
                        for (int c = 0; c < 3; c++) pen.Paint(pen.Next() < 0.4f ? gold : pale).Box(s * (Half - 4.2f - c % 2 * 2.1f), 0.8f + (c == 2 ? 1.6f : 0f), z0 + 3f + c % 2 * 0.6f, 1.9f, 1.6f, 1.9f, 0.96f);
                }
            }
            // The stairs and the terrace, with a rail
            for (int i = 0; i < 8; i++) { float z = Stairs - (i + 0.5f) * (Stairs - Edge) / 8f, y = (i + 1) / 8f * Terrace; pen.Paint(Pen.Shade(pale, 0.86f)).Box(0f, y * 0.5f, z, Half * 1.9f, y, (Stairs - Edge) / 8f); pen.Shine(light).Box(0f, y - 0.05f, z + (Stairs - Edge) / 16f + 0.01f, Half * 1.86f, 0.05f, 0.03f); }
            pen.Paint(Pen.Shade(floor, 1.25f)).Box(0f, Terrace - 0.6f, (Edge + End) * 0.5f, Half * 1.94f, 1.2f, Edge - End);
            // The end wall, with a great round window
            pen.Paint(Pen.Shade(wall, 0.8f)).Box(0f, Terrace + 4.2f, End - 0.6f, Half * 1.9f, 8.4f, 1.2f);
            for (int k = 0; k < 36; k++)
            {
                float a = k / 36f * Mathf.PI, b = (k + 1) / 36f * Mathf.PI;
                Vector3 p = new Vector3(Mathf.Cos(a) * 26f, Terrace + 8.4f + Mathf.Sin(a) * 19f, End - 0.4f), q = new Vector3(Mathf.Cos(b) * 26f, Terrace + 8.4f + Mathf.Sin(b) * 19f, End - 0.4f), P = new Vector3(Mathf.Cos(a) * (Half + 2f), Terrace + 8.4f + Mathf.Sin(a) * (High - 6f), End - 0.4f), Q = new Vector3(Mathf.Cos(b) * (Half + 2f), Terrace + 8.4f + Mathf.Sin(b) * (High - 6f), End - 0.4f);
                pen.Paint(Pen.Shade(wall, 0.72f)).Quad(q, Q, P, p).Quad(p, P, Q, q);
                pen.Paint(pale).Tube(p, q, 0.7f, 0.7f, 6, false).Shine(light).Tube(p * 1f + new Vector3(0f, 0f, 0.8f), q + new Vector3(0f, 0f, 0.8f), 0.16f, 0.16f, 4, false);
            }
            foreach (int s in new[] { -2, -1, 0, 1, 2 }) pen.Paint(pale).Tube(new Vector3(s * 8.6f, Terrace + 8.4f, End - 0.4f), new Vector3(s * 8.6f, Terrace + 8.4f + 19f * Mathf.Sqrt(1f - s * s * 8.6f * 8.6f / 676f), End - 0.4f), 0.3f, 0.3f, 6, false);
            // Four desks under their signs
            for (int i = 0; i < Desks.Length; i++)
            {
                var d = Desks[i];
                Color c = i % 2 == 0 ? light : other;
                pen.Paint(dark).Box(d.x, d.y + 0.52f, d.z + 1.5f, 6.4f, 1.04f, 1.1f, 0.94f).Paint(pale).Box(d.x, d.y + 1.08f, d.z + 1.5f, 6.8f, 0.10f, 1.4f);
                pen.Shine(c).Box(d.x, d.y + 0.16f, d.z + 2.06f, 6.0f, 0.08f, 0.04f).Box(d.x - 2.2f, d.y + 1.42f, d.z + 1.35f, 1.2f, 0.62f, 0.04f);
                pen.Paint(dark).Box(d.x, d.y + 3.0f, d.z - 3.6f, 9.4f, 6.0f, 0.5f);
                foreach (int s in new[] { -1, 1 }) pen.Paint(pale).Box(d.x + s * 4.9f, d.y + 3.1f, d.z - 3.2f, 0.5f, 6.2f, 1.2f);
                pen.Paint(Pen.Shade(dark, 0.7f)).Box(d.x, d.y + 5.2f, d.z - 2.9f, 7.6f, 1.5f, 0.3f);
                // Written so that somebody who comes up the stairs can read it
                var frame = pen.Frame;
                pen.At(new Vector3(d.x, d.y + 5.2f, d.z - 2.72f), 180f).Shine(c).Write(Signs[i], Vector3.zero, 0.92f);
                pen.Frame = frame;
                for (int k = 0; k < 4; k++) pen.Shine(Pen.Shade(k % 2 == 0 ? c : Items.Hex(0xFFE2AE), 0.7f)).Box(d.x - 3f + k * 2f, d.y + 2.3f + 0.7f * (k % 2), d.z - 3.3f, 1.4f, 0.9f, 0.06f);
            }
            // Its name over the window
            {
                var frame = pen.Frame;
                pen.At(new Vector3(0f, Terrace + 9.4f, End + 0.55f), 180f).Shine(Items.Hex(0xFFF2D8)).Write(name.ToUpperInvariant(), Vector3.zero, Mathf.Min(1.5f, 44f / name.Length));
                pen.Frame = frame;
            }
            // The pads
            for (int i = -1; i < ShipDesign.Berths; i++)
            {
                var (at, turn) = i < 0 ? (Own, 0f) : Pad(i);
                pen.Paint(Pen.Shade(dark, 1.2f)).Tube(at + new Vector3(0f, -0.1f, 0f), at + new Vector3(0f, 0.14f, 0f), 15.5f, 15f, 40);
                pen.Shine(i < 0 ? Items.Hex(0xFFE2AE) : light).Ring(at + new Vector3(0f, 0.16f, 0f), 14.1f, 14.5f, 0.06f, 48);
                pen.Shine(Pen.Shade(i < 0 ? Items.Hex(0xFFE2AE) : light, 0.6f)).Ring(at + new Vector3(0f, 0.16f, 0f), 6.8f, 7.0f, 0.05f, 36);
                if (i < 0) continue;
                // A post in front of it, with what she costs
                var post = at + Quaternion.Euler(0f, turn, 0f) * new Vector3(7f, 0f, 17.4f);
                pen.Paint(dark).Box(post.x, 0.55f, post.z, 0.35f, 1.1f, 0.9f, 0.9f).Shine(other).Box(post.x, 1.22f, post.z, 0.1f, 0.3f, 0.8f);
            }
            // Out there is nothing, and between it and here is a curtain of light
            foreach (int s in new[] { -1, 1 }) pen.Shine(light).Box(s * (Half - 0.4f), 6f, Front + 0.6f, 0.4f, 12f, 0.4f);
            pen.Shine(light).Box(0f, 0.05f, Front + 0.6f, Half * 2f - 1f, 0.12f, 0.5f);
            Shown.Under(root, pen, "Hall", false);
            // What lights it
            void Lamp(Vector3 at, Color c, float far, float strong)
            {
                var l = new GameObject("Lamp").AddComponent<Light>();
                l.transform.SetParent(root, false);
                l.transform.localPosition = at;
                l.type = LightType.Point; l.range = far; l.intensity = strong; l.color = c; l.shadows = LightShadows.None;
            }
            var warm = new Color(1f, 0.90f, 0.76f);
            Lamp(new Vector3(0f, 22f, 60f), Color.Lerp(light, warm, 0.35f), 90f, 520f);
            Lamp(new Vector3(0f, 22f, 16f), Color.Lerp(light, warm, 0.6f), 90f, 520f);
            Lamp(new Vector3(0f, 17f, -26f), warm, 70f, 360f);
            Lamp(new Vector3(-24f, 8f, -44f), light, 36f, 70f);
            Lamp(new Vector3(24f, 8f, -44f), other, 36f, 70f);
            return root;
        }

        /// <summary>What a ship stands on.</summary>
        public static void Legs(Transform ship, ShipDesign d)
        {
            var pen = new Pen();
            float l = ShipModel.Length;
            foreach (var p in new[] { new Vector3(0f, 0.075f, 0.30f), new Vector3(-0.075f, 0.085f, -0.22f), new Vector3(0.075f, 0.085f, -0.22f) })
            {
                var top = new Vector3(p.x * d.shape.x, p.y * d.shape.y, p.z * d.shape.z) * l;
                var foot = new Vector3(top.x * 1.35f, -Stand, top.z);
                pen.Paint(Items.Hex(0x2E333B)).Tube(top, Vector3.Lerp(top, foot, 0.55f), 0.20f, 0.20f, 8).Paint(Items.Hex(0x8E959E)).Tube(Vector3.Lerp(top, foot, 0.5f), foot + new Vector3(0f, 0.2f, 0f), 0.12f, 0.12f, 8);
                pen.Paint(Items.Hex(0x3A4049)).Box(foot.x, foot.y + 0.12f, foot.z, 1.1f, 0.24f, 1.5f, 0.75f);
            }
            var o = new GameObject("Legs").transform;
            o.SetParent(ship, false);
            Shown.Under(o, pen, "Legs", false);
        }
        /// <summary>How high above the ground they hold her.</summary>
        public const float Stand = 1.5f;
    }

    /// <summary>Goes round and round.</summary>
    public class Turning : MonoBehaviour
    {
        public float pace;
        void Update() => transform.Rotate(0f, 0f, pace * Time.deltaTime, Space.Self);
    }
}
