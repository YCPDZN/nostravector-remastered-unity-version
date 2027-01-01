using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Every system has a great space station, every other world in it a smaller one, and in some systems pirates keep one of their own.
    /// None is called like another. What a station is called, who keeps it, what it pays and in what light it lies follows from the system
    /// and the world, so nothing of it is saved. Outside it is a long keel with a lit mouth in it and two wheels around it;
    /// inside is one great hall with landing pads, and a terrace at its end.
    /// </summary>
    public class SpaceStation
    {
        static readonly string[] Kinds = { "Reach", "Anchorage", "Halt", "Exchange", "Terminus", "Haven", "Lantern", "Crossing", "Quay", "Moorings", "Watch", "Gallery", "Roads", "Wharf", "Landing", "Beacon" };
        static readonly string[] Trades = { "Mining", "Shipbuilding", "Scientific", "Agrarian", "Trading", "Salvage", "Medical", "Military" };
        static readonly string[] Wealths = { "Struggling", "Modest", "Comfortable", "Wealthy" };
        static readonly string[] Moods = { "Calm", "Watchful", "Uneasy", "Contested" };
        static readonly int[] Lights = { 0xFF7AB8, 0x5AD8FF, 0xFFB45A, 0x8CFF9A, 0xB48CFF, 0xFF6A5A, 0x6AFFE0, 0xFFE27A };

        static readonly string[] Small = { "Platform", "Depot", "Relay", "Spindle", "Perch", "Post", "Tether", "Yard", "Stopover", "Lookout", "Mooring", "Span" };
        static readonly string[] Foul = { "Black", "Gutted", "Broken", "Rusted", "Crooked", "Drowned", "Hollow", "Hanged", "Burnt", "Blind", "Red", "Starved", "Splintered", "Nameless", "Bitter", "Severed", "Howling", "Last", "Tarnished", "Salted", "Cold", "Cursed", "Ragged", "Sunken" };
        static readonly string[] Lairs = { "Maw", "Crown", "Anchor", "Tooth", "Gallows", "Lantern", "Nest", "Hook", "Throne", "Knuckle", "Cradle", "Wake", "Coffin", "Bargain", "Eye", "Hand", "Mercy", "Rib", "Chapel", "Spur", "Talon", "Kettle", "Noose", "Fortune" };

        public enum Kind { Great, Outpost, Den }
        public readonly Kind kind;
        /// <summary>Which of the stations of its system it is: empty for the great one, the world it belongs to, or "den".</summary>
        public readonly string id = "";
        public readonly StarWorld world;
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
        /// <summary>Archiostal, which looks like no other.</summary>
        public bool Flower => kind == Kind.Great && system.id == Archiostal.Under;
        /// <summary>How far its mouth is from where it is in every other station, and how far it reaches from its middle.</summary>
        public Vector3 Gate => Flower ? Archiostal.Gate : Vector3.zero;
        public float Reach => Flower ? Archiostal.Reach : 420f;

        static readonly Dictionary<string, SpaceStation> known = new Dictionary<string, SpaceStation>();
        public static SpaceStation Of(StarSystem system) => known.TryGetValue(system.id, out var s) ? s : known[system.id] = new SpaceStation(system, null, Kind.Great);
        /// <summary>The one at a world that is not where the great one is.</summary>
        public static SpaceStation At(StarSystem system, StarWorld world) => known.TryGetValue(system.id + "/" + world.id, out var s) ? s : known[system.id + "/" + world.id] = new SpaceStation(system, world, Kind.Outpost);
        /// <summary>The pirates of that system, or null. They like it where nobody looks after things.</summary>
        public static SpaceStation Den(StarSystem system)
        {
            if (known.TryGetValue(system.id + "/den", out var s)) return s;
            int seed = Of(system).seed;
            bool lives = system.id == "sol" || (seed / 7) % 100 < (Of(system).realm == "Unclaimed" ? 58 : 26);
            return known[system.id + "/den"] = lives ? new SpaceStation(system, null, Kind.Den) : null;
        }

        /// <summary>Some worlds are called like others far away, so all names are given out once, in the same order for everybody.</summary>
        static Dictionary<string, (string name, int number)> names;
        static (string name, int number) Named(StarSystem system, StarWorld world)
        {
            if (names == null)
            {
                names = new Dictionary<string, (string, int)>();
                var used = new HashSet<string>();
                foreach (var y in Galaxy.Systems) used.Add(Of(y).name);
                int number = 0;
                foreach (var y in Galaxy.Systems)
                    foreach (var w in y.worlds)
                    {
                        if (w.kind == "station" || w.minor) continue;
                        int k = w.seed;
                        string name = $"{w.name} {Small[k % Small.Length]}";
                        while (!used.Add(name)) name = $"{w.name} {Small[++k % Small.Length]}";
                        names[y.id + "/" + w.id] = (name, number++);
                    }
            }
            return names.TryGetValue(system.id + "/" + world.id, out var n) ? n : system.galaxy.Length > 0 ? ($"{world.name} {Small[world.seed % Small.Length]}", world.seed % names.Count) : (world.name + " Station", 0);
        }
        /// <summary>The world that outpost hangs over, and how many before it hang over another one of the same name.</summary>
        public static (string name, int before) WorldOf(int outpost)
        {
            if (worlds == null)
            {
                Named(Galaxy.Sol, Galaxy.Sol.worlds[0]);
                worlds = new (string, int)[names.Count];
                var met = new Dictionary<string, int>();
                foreach (var y in Galaxy.Systems)
                    foreach (var w in y.worlds)
                    {
                        if (!names.TryGetValue(y.id + "/" + w.id, out var n)) continue;
                        met.TryGetValue(w.name, out int before);
                        met[w.name] = before + 1;
                        worlds[n.number] = (w.name, before);
                    }
            }
            return worlds[outpost % worlds.Length];
        }
        static (string name, int before)[] worlds;
        /// <summary>For an outpost: the how many-th of all of them it is.</summary>
        public int Number => kind == Kind.Outpost ? Named(system, world).number : 0;
        public static int Outposts { get { Named(Galaxy.Sol, Galaxy.Sol.worlds[0]); return names.Count; } }

        SpaceStation(StarSystem system, StarWorld world, Kind kind)
        {
            this.system = system;
            this.world = world;
            this.kind = kind;
            id = kind == Kind.Den ? "den" : world?.id ?? "";
            seed = 31;
            foreach (char c in system.id + (id.Length > 0 ? "/" + id : "")) seed = unchecked(seed * 131 + c) & 0x7FFFFFF;
            var luck = new System.Random(seed);
            if (kind == Kind.Den)
            {
                // A walk through all pairs of words that comes back to none before it has been to every one.
                int pair = (Galaxy.Number(system) * 139 + 11) % (Foul.Length * Lairs.Length);
                name = $"The {Foul[pair % Foul.Length]} {Lairs[pair / Foul.Length]}";
                realm = "Pirates"; trade = "Black market"; mood = "Lawless";
                wealth = 1 + luck.Next(3);
                // They ask nothing about where it comes from, and warp cells cost what they cost
                gives = 1.34f + 0.12f * (float)luck.NextDouble(); asks = 1.45f + 0.2f * (float)luck.NextDouble();
                light = Items.Hex(0xFF4A32); other = Items.Hex(luck.Next(2) == 0 ? 0xFFA03A : 0x9CFF5A);
                return;
            }
            // One of them is in the browser game already.
            var real = kind == Kind.Great ? Array.Find(system.worlds, w => w.kind == "station") : null;
            name = kind == Kind.Outpost ? Named(system, world).name : real != null ? real.name : system.id == "sol" ? "Sol Reach" : $"{system.name} {Kinds[luck.Next(Kinds.Length)]}";
            realm = Galaxy.Realm(kind == Kind.Outpost ? world.Native(3) : system.Native(3));
            if (realm.Length == 0) realm = "Unclaimed";
            trade = Trades[luck.Next(Trades.Length)];
            wealth = Mathf.Clamp(luck.Next(4) + (Galaxy.Banner(realm).HasValue ? 1 : 0) - (luck.Next(3) == 0 ? 1 : 0) - (kind == Kind.Outpost ? 1 : 0), 0, 3);
            mood = Moods[system.id == "sol" ? 3 : luck.Next(4)];
            gives = 0.82f + 0.13f * wealth + 0.10f * (float)luck.NextDouble();
            asks = 1.20f - 0.09f * wealth + 0.08f * (float)luck.NextDouble();
            light = Galaxy.Banner(realm) is Color32 banner ? Color.Lerp(banner, Color.white, 0.18f) : Items.Hex(Lights[luck.Next(Lights.Length)]);
            other = Items.Hex(Lights[luck.Next(Lights.Length)]);
        }
        /// <summary>Whose it is now. The realm is that of the people who built it.</summary>
        public string Flies => kind == Kind.Den ? realm : Galaxy.Realm(kind == Kind.Outpost ? world.Flag(Galaxy.Now) : system.Flag(Galaxy.Now)) is { Length: > 0 } now ? now : realm;
        /// <summary>0 to 3: how likely it is that somebody jumps on a ship here.</summary>
        public int Danger => kind == Kind.Den ? 3 : Array.IndexOf(Moods, mood);
        /// <summary>The ships on its pads.</summary>
        public int[] Sold => kind == Kind.Great ? ShipDesign.Sold(system) : kind == Kind.Outpost ? ShipDesign.Sold(Number) : Array.Empty<int>();

        // ------------------------------------------------------------ what it buys

        /// <summary>What goods are worth where nobody is in a hurry. In the order in which they are listed.</summary>
        public static readonly (string id, int worth)[] Goods =
        {
            ("scrap", 25), ("coal", 30), ("iron", 90), ("crystal", 160), ("lapis", 380), ("gold", 420), ("obsidian", 700), ("emerald", 900), ("ruby", 950), ("sapphire", 950), ("diamond", 2400), ("sunstone", 3200), ("lunar", 3200), ("bedrock", 4000), ("carax", 5000)
        };
        public int Pays(string id) => Mathf.Max(1, Mathf.RoundToInt(Array.Find(Goods, g => g.id == id).worth * gives));
        public int Cell => Mathf.RoundToInt(850f * asks / 10f) * 10;
        public int Rocket => Mathf.RoundToInt(320f * asks / 10f) * 10;

        // ============================================================ outside

        /// <summary>Metres from the middle of it to the mouth, and how big that is.</summary>
        public const float Mouth = 330f, MouthWide = 88f, MouthHigh = 40f;

        /// <summary>The whole of it from outside. The mouth is at +z.</summary>
        public Transform Outside(Transform parent)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            if (Flower) { Archiostal.Draw(root); return root; }
            var pen = new Pen().Seed(seed);
            bool lair = kind == Kind.Den, small = kind == Kind.Outpost;
            Color plate = lair ? Items.Hex(0x57443A) : Color.Lerp(Items.Hex(0x9AA2AC), light, 0.10f), dark = lair ? Items.Hex(0x2A2220) : Items.Hex(0x3C434E), deep = Items.Hex(0x14171E);
            int lengths = small ? 3 : 6;
            float w = MouthWide * 0.5f + 22f, h = MouthHigh * 0.5f + 20f;
            // The keel, in segments that get thinner towards the stern
            for (int i = 0; i < lengths; i++)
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
            // What a keel gathers on its back and belly in fifty years: boxes, pipes, tanks and dishes
            for (int i = 0; i < lengths * 9; i++)
            {
                float z = Mouth - 40f - pen.Next() * (lengths * 108f - 70f), t = 1f - (Mouth - 12f - z) / 108f * 0.085f, y = pen.Next() < 0.62f ? 1f : -1f, x = (pen.Next() - 0.5f) * w * 1.05f * t, high = pen.Next(2f, 9f);
                pen.Paint(Pen.Shade(pen.Next() < 0.4f ? dark : plate, pen.Next(0.7f, 1.05f))).Box(x, y * (h * t + high * 0.4f), z, pen.Next(5f, 20f), high, pen.Next(8f, 34f), 0.92f);
                if (i % 4 == 0) pen.Paint(dark).Tube(new Vector3(x, y * (h * t + 1.5f), z - 30f), new Vector3(x, y * (h * t + 1.5f), z + 30f), 1.4f, 1.4f, 8);
                if (i % 5 == 0) pen.Shine(lair ? light : Items.Hex(0xFFE2AE)).Box(x, y * (h * t + high * 0.9f + 0.2f), z, 3f, 0.6f, 3f);
            }
            pen.Paint(plate).Box(0f, h * 0.8f + 34f, 40f, 34f, 70f, 74f, 0.62f).Paint(dark).Box(0f, h * 0.8f + 74f, 36f, 26f, 14f, 50f, 0.8f);
            pen.Shine(lair ? light : Items.Hex(0xFFE2AE)).Box(0f, h * 0.8f + 75f, 36f, 26.8f, 3f, 50.8f);
            foreach (int s in new[] { -1, 0, 1 }) pen.Paint(dark).Tube(new Vector3(s * 18f, s == 0 ? 14f : 0f, Stern), new Vector3(s * 26f, s == 0 ? 22f : -4f, Stern - 100f - 40f * (s == 0 ? 1f : 0f)), 2.2f, 0.5f, 8);
            pen.Shine(Items.Hex(0xFF4030)).Dome(new Vector3(0f, 22f, Stern - 142f), Vector3.one * 2.4f, -1f, 1f, 8, 4);
            Shown.Under(root, pen, "Keel");
            if (lair) Lair(root);
            else if (small)
            {
                Wheel(root, 0, 128f, 9f, 170f, 3.4f, plate, dark);
                // Four wings that drink the light
                pen = new Pen().Seed(seed + 3);
                foreach (int s in new[] { -1, 1 })
                    for (int k = 0; k < 2; k++)
                    {
                        float z = 40f - k * 0f, y = (k == 0 ? 1f : -1f) * 34f;
                        pen.Paint(dark).Tube(new Vector3(s * 40f, 0f, z), new Vector3(s * 250f, y * 2.2f, z), 3f, 1.6f, 8);
                        for (int q = 0; q < 6; q++)
                        {
                            float u = 0.24f + q * 0.135f; var c = Vector3.Lerp(new Vector3(s * 40f, 0f, z), new Vector3(s * 250f, y * 2.2f, z), u);
                            pen.Paint(new Color(0.07f, 0.12f, 0.30f)).Box(c.x, c.y + 2.2f, z - 34f, 25f, 0.8f, 58f).Box(c.x, c.y + 2.2f, z + 34f, 25f, 0.8f, 58f);
                            pen.Paint(plate).Box(c.x, c.y + 1.6f, z - 34f, 26.6f, 0.8f, 60f).Box(c.x, c.y + 1.6f, z + 34f, 26.6f, 0.8f, 60f);
                        }
                    }
                Shown.Under(root, pen, "Wings");
            }
            else
            {
                // Two wheels that turn around it, one this way and one that
                Wheel(root, 0, 236f, 15f, 90f, 2.2f, plate, dark);
                Wheel(root, 1, 172f, 11f, -120f, -3.1f, plate, dark);
            }
            SpaceSkins.Plated(root, 9f, lair ? 0.95f : 0.42f, 0.6f, lair ? 0.36f : 0.52f);
            return root;
        }
        /// <summary>Where its keel ends.</summary>
        public float Stern => Mouth - 12f - (kind == Kind.Outpost ? 3 : 6) * 108f;

        void Wheel(Transform root, int i, float r, float thick, float z, float pace, Color plate, Color dark)
        {
            var pen = new Pen().Seed(seed + i * 77);
            const int Pieces = 80;
            for (int k = 0; k < Pieces; k++)
            {
                float a = k / (float)Pieces * Mathf.PI * 2f, b = (k + 1) / (float)Pieces * Mathf.PI * 2f;
                Vector3 p = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * r, q = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * r;
                bool joint = k % 10 == 0;
                pen.Paint(Pen.Shade(joint ? dark : plate, 0.9f + 0.2f * pen.Next())).Tube(p, q, joint ? thick * 1.12f : thick, joint ? thick * 1.12f : thick, 14, false);
                if (joint) continue;
                var m = (p + q) * 0.5f;
                pen.Shine(k % 4 < 2 ? light : Items.Hex(0xFFE2AE)).Tube(p * (1f - (thick - 0.2f) / r), q * (1f - (thick - 0.2f) / r), 0.9f, 0.9f, 4, false);
                foreach (int s in new[] { -1, 1 }) if (pen.Next() < 0.8f) pen.Shine(pen.Next() < 0.7f ? Items.Hex(0xFFE2AE) : light).Box(m + new Vector3(0f, 0f, s * (thick - 0.2f)), new Vector3(2.6f, 2.6f, 1.2f));
            }
            for (int k = 0; k < 6; k++)
            {
                float a = (k + 0.5f) * Mathf.PI / 3f; var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f); var across = new Vector3(-way.y, way.x, 0f) * (thick * 0.45f);
                pen.Paint(dark).Tube(way * 40f + across, way * r + across, thick * 0.22f, thick * 0.18f, 8, false).Tube(way * 40f - across, way * r - across, thick * 0.22f, thick * 0.18f, 8, false);
                for (int q = 1; q < 6; q++) { var c = way * Mathf.Lerp(46f, r, q / 6f); pen.Paint(plate).Tube(c + across, c - across, thick * 0.12f, thick * 0.12f, 6, false); }
            }
            var wheel = new GameObject("Wheel").transform;
            wheel.SetParent(root, false);
            wheel.localPosition = new Vector3(0f, 0f, z);
            Shown.Under(wheel, pen, "Wheel");
            wheel.gameObject.AddComponent<Turning>().pace = pace;
        }

        /// <summary>Where the guns of a den stand.</summary>
        public static readonly Vector3[] Guns = { new Vector3(92f, 74f, 210f), new Vector3(-92f, 74f, 210f), new Vector3(104f, -78f, -40f), new Vector3(-104f, -78f, -40f) };

        /// <summary>What makes a den of it: a hulk grown into a rock, half a wheel that somebody else once turned, spikes and too many red lamps.</summary>
        void Lair(Transform root)
        {
            var luck = new System.Random(seed + 9);
            float Next(float a, float b) => a + (b - a) * (float)luck.NextDouble();
            for (int i = 0; i < 7; i++)
            {
                float a = i * 2.4f, z = Mathf.Lerp(150f, -300f, i / 6f), size = Next(150f, 300f) * (i == 3 ? 1.35f : 1f);
                var o = new GameObject("Rock", typeof(MeshFilter), typeof(MeshRenderer));
                o.transform.SetParent(root, false);
                o.transform.localPosition = new Vector3(Mathf.Cos(a) * (62f + size * 0.30f), Mathf.Sin(a) * (44f + size * 0.26f), z);
                o.transform.localRotation = Quaternion.Euler(Next(0f, 360f), Next(0f, 360f), 0f);
                o.transform.localScale = Vector3.one * size;
                o.GetComponent<MeshFilter>().sharedMesh = SpaceSkins.Lump(seed + i, new Color(0.30f, 0.25f, 0.23f), new Color(0.42f, 0.22f, 0.15f));
                o.GetComponent<MeshRenderer>().sharedMaterial = SpaceSkins.Stone;
                o.AddComponent<Drawn>();
            }
            var pen = new Pen().Seed(seed + 21);
            Color rust = Items.Hex(0x6A4636), dark = Items.Hex(0x2A2220);
            for (int k = 0; k < 46; k++)
            {
                if (k is 9 or 10 or 23 or 24 or 25 or 38) continue;
                float a = k / 80f * Mathf.PI * 2f + 0.4f, b = (k + 1) / 80f * Mathf.PI * 2f + 0.4f;
                Vector3 p = new Vector3(Mathf.Cos(a) * 205f, Mathf.Sin(a) * 205f, 30f), q = new Vector3(Mathf.Cos(b) * 205f, Mathf.Sin(b) * 205f, 30f);
                pen.Paint(Pen.Shade(k % 7 == 0 ? dark : rust, pen.Next(0.7f, 1.15f))).Tube(p, q, 13f, 13f, 10, false);
                if (k % 6 == 0) pen.Paint(dark).Tube(p * 0.18f + new Vector3(0f, 0f, 24f), p, 4f, 3f, 7, false);
                if (k % 5 == 0) pen.Shine(light).Box(p * 0.93f, new Vector3(3f, 3f, 5f));
            }
            for (int i = 0; i < 26; i++)
            {
                float a = pen.Next() * 6.283f, z = pen.Next(-300f, 300f), far = pen.Next(50f, 150f);
                var foot = new Vector3(Mathf.Cos(a) * 58f, Mathf.Sin(a) * 40f, z);
                pen.Paint(Pen.Shade(rust, pen.Next(0.5f, 1f))).Tube(foot, foot + new Vector3(Mathf.Cos(a) * far, Mathf.Sin(a) * far, pen.Next(-30f, 50f)), 3.4f, 0.3f, 6, false);
            }
            foreach (var g in Guns) pen.Paint(dark).Tube(new Vector3(g.x * 0.4f, g.y * 0.4f, g.z), g, 7f, 5f, 8, false).Paint(rust).Tube(g + new Vector3(0f, -4f * Mathf.Sign(g.y), 0f), g + new Vector3(0f, 3f * Mathf.Sign(g.y), 0f), 13f, 11f, 14);
            // A grin over the mouth, in case anybody was still wondering
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 5; i++) pen.Paint(Items.Hex(0xB8A890)).Crystal(new Vector3((i - 2) * 17f, s * (MouthHigh * 0.5f + 2f), Mouth + 12f), new Vector3(0f, -s, 0.25f).normalized, 4.5f, 17f);
            foreach (int s in new[] { -1, 1 }) pen.Shine(light).Dome(new Vector3(s * 27f, MouthHigh * 0.5f + 32f, Mouth + 8f), new Vector3(11f, 7f, 5f), -1f, 1f, 14, 7);
            Shown.Under(root, pen, "Lair");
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
            bool lair = kind == Kind.Den;
            Color wall = lair ? Items.Hex(0x6A5145) : Color.Lerp(Items.Hex(0xA4ACB8), light, 0.10f), pale = lair ? Items.Hex(0x8A7462) : Color.Lerp(Items.Hex(0xD8DDE4), light, 0.06f), dark = lair ? Items.Hex(0x2C2422) : Items.Hex(0x3C434F), floor = lair ? Items.Hex(0x51463F) : Items.Hex(0x868F9D), gold = Items.Hex(0xC79A50);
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
                    if (Flower && k is > 1 and < 12 || k is > 4 and < 9 && (i + k) % 3 == 0) { foreach (float u in new[] { 0f, 1f }) pen.Paint(dark).Tube(Vector3.Lerp(On(k, 0.6f), On(k + 1, 0.6f), u) + new Vector3(0f, 0f, z0), Vector3.Lerp(On(k, 0.6f), On(k + 1, 0.6f), u) + new Vector3(0f, 0f, z1), 0.35f, 0.35f, 5, false); continue; }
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
            // The end wall, with a great round window. Archiostal has none: there the gardens begin
            if (!Flower)
            {
            pen.Paint(Pen.Shade(wall, 0.8f)).Box(0f, Terrace + 4.2f, End - 0.6f, Half * 1.9f, 8.4f, 1.2f);
            for (int k = 0; k < 36; k++)
            {
                float a = k / 36f * Mathf.PI, b = (k + 1) / 36f * Mathf.PI;
                Vector3 p = new Vector3(Mathf.Cos(a) * 26f, Terrace + 8.4f + Mathf.Sin(a) * 19f, End - 0.4f), q = new Vector3(Mathf.Cos(b) * 26f, Terrace + 8.4f + Mathf.Sin(b) * 19f, End - 0.4f), P = new Vector3(Mathf.Cos(a) * (Half + 2f), Terrace + 8.4f + Mathf.Sin(a) * (High - 6f), End - 0.4f), Q = new Vector3(Mathf.Cos(b) * (Half + 2f), Terrace + 8.4f + Mathf.Sin(b) * (High - 6f), End - 0.4f);
                pen.Paint(Pen.Shade(wall, 0.72f)).Quad(q, Q, P, p).Quad(p, P, Q, q);
                pen.Paint(pale).Tube(p, q, 0.7f, 0.7f, 6, false).Shine(light).Tube(p * 1f + new Vector3(0f, 0f, 0.8f), q + new Vector3(0f, 0f, 0.8f), 0.16f, 0.16f, 4, false);
            }
            foreach (int s in new[] { -2, -1, 0, 1, 2 }) pen.Paint(pale).Tube(new Vector3(s * 8.6f, Terrace + 8.4f, End - 0.4f), new Vector3(s * 8.6f, Terrace + 8.4f + 19f * Mathf.Sqrt(1f - s * s * 8.6f * 8.6f / 676f), End - 0.4f), 0.3f, 0.3f, 6, false);
            }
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
            if (!Flower)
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
            SpaceSkins.Plated(root, 3.8f, lair ? 0.95f : 0.30f, 0.5f, lair ? 0.40f : 0.66f);
            if (Flower) Sanctum.Draw(root);
            // What lights it
            void Lamp(Vector3 at, Color c, float far, float strong)
            {
                var l = new GameObject("Lamp").AddComponent<Light>();
                l.transform.SetParent(root, false);
                l.transform.localPosition = at;
                l.type = LightType.Point; l.range = far; l.intensity = strong; l.color = c; l.shadows = LightShadows.None;
            }
            // Lamps in two rows under the arches, and pools of the station's own colour along the walls
            var warm = lair ? new Color(1f, 0.62f, 0.38f) : new Color(1f, 0.93f, 0.82f);
            for (int i = 0; i < 4; i++) Lamp(new Vector3(i % 2 == 0 ? -9f : 9f, 23f, 68f - i * 29f), Color.Lerp(light, warm, 0.72f), 62f, lair ? 380f : 620f);
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) Lamp(new Vector3(s * 39f, 5f, 58f - i * 34f), i % 2 == 0 ? light : other, 30f, 150f);
            Lamp(new Vector3(0f, 15f, -40f), warm, 56f, 420f);
            Lamp(new Vector3(-24f, 6f, -44f), light, 30f, 90f);
            Lamp(new Vector3(24f, 6f, -44f), other, 30f, 90f);
            return root;
        }

        /// <summary>What a ship stands on.</summary>
        public static void Legs(Transform ship, ShipDesign d)
        {
            if (d.number == Decks.Pod) { EscapePod.Legs(ship, Stand); return; }
            var pen = new Pen();
            float l = ShipModel.Length;
            foreach (var p in new[] { new Vector3(0f, 0.075f, 0.30f), new Vector3(-0.075f, 0.085f, -0.22f), new Vector3(0.075f, 0.085f, -0.22f) })
            {
                var top = new Vector3(p.x * d.shape.x, p.y * d.shape.y, p.z * d.shape.z) * l;
                var foot = new Vector3(top.x * 1.35f, -Stand, top.z);
                pen.Paint(Items.Hex(0x2E333B)).Tube(top, Vector3.Lerp(top, foot, 0.55f), 0.20f, 0.20f, 8).Paint(Items.Hex(0x8E959E)).Tube(Vector3.Lerp(top, foot, 0.5f), foot + new Vector3(0f, 0.2f, 0f), 0.12f, 0.12f, 8);
                pen.Paint(Items.Hex(0x3A4049)).Box(foot.x, foot.y + 0.12f, foot.z, 1.1f, 0.24f, 1.5f, 0.75f);
            }
            // The ramp is down, with a light on either side: that is the way aboard
            var foot_ = RampOf(d);
            Vector3 head = new Vector3(0f, 0.062f * d.shape.y * l, foot_.z - 0.115f * l * d.shape.z), wide = new Vector3(0.95f, 0f, 0f), thick = new Vector3(0f, 0.09f, 0f);
            pen.Paint(Items.Hex(0x565D68)).Block(head - wide - thick, head + wide - thick, foot_ + wide, foot_ - wide, head - wide, head + wide, foot_ + wide + thick, foot_ - wide + thick);
            for (int i = 1; i < 12; i++) { var at = Vector3.Lerp(foot_, head, i / 12f) + thick; pen.Paint(Items.Hex(0x2A2E36)).Box(at.x, at.y + 0.02f, at.z, 1.6f, 0.05f, 0.07f); }
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 7; i++) { var at = Vector3.Lerp(foot_, head, (i + 0.5f) / 7f) + wide * s + thick; pen.Shine(Items.Hex(0xFFD9A0)).Box(at.x, at.y + 0.02f, at.z, 0.07f, 0.06f, 0.24f); }
            var o = new GameObject("Legs").transform;
            o.SetParent(ship, false);
            Shown.Under(o, pen, "Legs", false);
        }
        /// <summary>Where the ramp of a ship touches the ground, seen from her middle.</summary>
        public static Vector3 RampOf(ShipDesign d) => new Vector3(0f, -Stand, 0.20f * d.shape.z * ShipModel.Length);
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
