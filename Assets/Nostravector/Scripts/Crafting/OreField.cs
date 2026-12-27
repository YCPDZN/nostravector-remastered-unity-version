using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>One kind of thing that can be broken open for what is in it.</summary>
    public class Lode
    {
        public string item, name;
        /// <summary>The least pickaxe it takes, and how many blows with just that one.</summary>
        public int tier, blows, least, most;
        /// <summary>How long until there is some again.</summary>
        public float hours;
    }

    /// <summary>
    /// Ore around the player. Where it lies follows from the place alone: the climate, the height and the country decide what there is,
    /// so gems have to be travelled for. What was taken is noted in the save and comes back in time.
    /// </summary>
    public class OreField : MonoBehaviour
    {
        const int Level = 12, Variants = 3;
        const float Seen = 150f;
        public const string Crate = "crate";

        public static readonly Lode[] Lodes =
        {
            new Lode { item = Crate, name = "Supply crate", tier = 0, blows = 2, hours = 0.25f },
            new Lode { item = "coal", name = "Coal", tier = 0, blows = 3, least = 2, most = 4, hours = 6f },
            new Lode { item = "iron", name = "Iron ore", tier = 1, blows = 3, least = 2, most = 4, hours = 6f },
            new Lode { item = "crystal", name = "Frost crystal", tier = 1, blows = 2, least = 2, most = 3, hours = 6f },
            new Lode { item = "obsidian", name = "Obsidian", tier = 1, blows = 4, least = 2, most = 3, hours = 6f },
            new Lode { item = "lapis", name = "Lapis lazuli", tier = 1, blows = 3, least = 3, most = 6, hours = 12f },
            new Lode { item = "gold", name = "Gold", tier = 2, blows = 3, least = 2, most = 4, hours = 12f },
            new Lode { item = "emerald", name = "Emerald", tier = 2, blows = 4, least = 1, most = 3, hours = 24f },
            new Lode { item = "ruby", name = "Ruby", tier = 2, blows = 4, least = 1, most = 3, hours = 24f },
            new Lode { item = "sapphire", name = "Sapphire", tier = 2, blows = 4, least = 1, most = 3, hours = 24f },
            new Lode { item = "diamond", name = "Diamond", tier = 2, blows = 5, least = 1, most = 3, hours = 24f },
            new Lode { item = "sunstone", name = "Sunstone", tier = 2, blows = 4, least = 2, most = 4, hours = 12f },
            new Lode { item = "lunar", name = "Lunar ore", tier = 3, blows = 4, least = 2, most = 4, hours = 24f },
            new Lode { item = "bedrock", name = "Bedrock", tier = 3, blows = 5, least = 3, most = 6, hours = 12f },
            // Nothing on Earth gives this, only Carax does (Space/WorldGrowth.cs).
            new Lode { item = "carax", name = "Carax ore", tier = 4, blows = 6, least = 1, most = 3, hours = 48f }
        };

        /// <summary>By the station somebody always finds enough to start with. Metres east and north of the lantern.</summary>
        public static readonly (string item, float x, float z)[] ByTheStation =
        {
            (Crate, -24f, -19f), (Crate, 27f, -31f), (Crate, -31f, 13f), (Crate, 31f, 11f), (Crate, -9f, -41f), (Crate, 4f, 37f),
            ("coal", -15f, 38f), ("coal", 41f, -29f), ("iron", -37f, -8f), ("iron", 39f, -13f), ("crystal", -21f, 29f), ("crystal", 36f, 27f), ("crystal", -40f, 27f),
            ("obsidian", 17f, -44f), ("obsidian", -27f, -37f), ("obsidian", 45f, 1f)
        };

        public class Node
        {
            public string id;
            public Lode lode;
            public double3 ball;
            public Vector3 at;
            public float turn, size, left;
            public int variant;
            public Transform shown;
        }

        class Cell { public readonly List<Node> nodes = new List<Node>(); public Vector3 at; public bool near; }

        /// <summary>What came of a blow.</summary>
        public struct Blow
        {
            public Node node;
            public bool broke, tooHard;
            public List<(string item, int count)> found;
        }

        Planet planet;
        PlanetLife life;
        Works works;
        readonly Dictionary<Tile, Cell> cells = new Dictionary<Tile, Cell>();
        readonly List<Tile> gone = new List<Tile>();
        readonly Cell station = new Cell { near = true };
        static readonly Dictionary<(string, int), Pen> drawn = new Dictionary<(string, int), Pen>();
        Vector3 looked = Vector3.one * 1e6f;
        float again;

        public static OreField Begin(Planet planet, PlanetLife life, Works works)
        {
            var o = new GameObject("Ore").AddComponent<OreField>();
            o.planet = planet; o.life = life; o.works = works;
            o.Stock();
            planet.Moved += _ => { foreach (var c in o.Everywhere()) o.Place(c); o.looked = Vector3.one * 1e6f; };
            return o;
        }

        IEnumerable<Cell> Everywhere() { yield return station; foreach (var c in cells.Values) yield return c; }

        /// <summary>For the map: everything that is near and still there.</summary>
        public virtual IEnumerable<Node> Near { get { foreach (var c in Everywhere()) if (c.near) foreach (var n in c.nodes) if (n.shown != null) yield return n; } }

        void Stock()
        {
            foreach (var n in station.nodes) if (n.shown != null) Destroy(n.shown.gameObject);
            station.nodes.Clear();
            var now = DateTime.UtcNow;
            for (int i = 0; i < ByTheStation.Length; i++)
            {
                var (item, x, z) = ByTheStation[i];
                string id = "station." + i;
                if (works.IsMined(id, now)) continue;
                var (latitude, longitude) = planet.HomePlace(x, z);
                var d = Terra.Direction(latitude, longitude);
                var lode = Of(item);
                station.nodes.Add(new Node { id = id, lode = lode, left = lode.blows, turn = i * 77f, size = 1f, variant = i % Variants, ball = d * (Terra.Radius + planet.Terra.At(d, 1f).height) });
            }
            Place(station);
        }

        public static Lode Of(string item) => Array.Find(Lodes, l => l.item == item);

        // ------------------------------------------------------------ what lies where

        /// <summary>How likely each thing is at a spot, in the order of Lodes.</summary>
        public static void Weigh(Soil s, double latitude, double longitude, double home, float[] weights)
        {
            float far = Mathf.Abs((float)latitude), warm = Mathf.InverseLerp(38f, 24f, far), high = Mathf.InverseLerp(120f, 380f, s.height);
            bool heart = latitude > 28 && latitude < 42 && longitude > 58 && longitude < 96, andes = latitude > -42 && latitude < 2 && longitude > -80 && longitude < -62;
            float W(string item) => item switch
            {
                Crate => home < 2500.0 ? 0.5f : 0.05f,
                "coal" => 1f,
                "iron" => 1.1f + 0.4f * high,
                "crystal" => s.snow > 0.6f ? 1.3f : 0f,
                "obsidian" => home < 6000.0 ? 0.7f : high > 0.7f ? 0.35f : 0f,
                "lapis" => heart && s.height > 90f ? 1.5f : andes && s.height > 160f ? 1.1f : 0f,
                "gold" => 0.05f + 0.45f * s.dry * (1f - s.snow) + 0.25f * high,
                "emerald" => s.green > 0.3f ? 0.75f * warm * s.green + (andes ? 0.5f : 0f) : 0f,
                "ruby" => 0.6f * warm * Mathf.Clamp01(s.green * 1.6f) * (1f - s.dry),
                "sapphire" => warm * (s.height < 110f ? 0.38f : 0.06f) * (1f - s.sand),
                "diamond" => latitude < -4 && latitude > -36 ? 0.55f * s.dry : latitude > 56 ? 0.35f : 0f,
                "sunstone" => far < 40f ? 1.6f * Mathf.InverseLerp(0.55f, 0.85f, Mathf.Max(s.dry, s.sand)) : 0f,
                "lunar" => latitude < -60 ? 0.14f : 0f,
                "bedrock" => s.height > 430f ? 0.7f : 0f,
                _ => 0f
            };
            for (int i = 0; i < Lodes.Length; i++) weights[i] = W(Lodes[i].item);
        }

        static readonly float[] weights = new float[Lodes.Length];

        Cell Fill(Tile tile)
        {
            var cell = new Cell();
            var random = new Unity.Mathematics.Random(tile.Seed ^ 0x5bd1e995u | 1u);
            var now = DateTime.UtcNow;
            for (int i = 0; i < 3; i++)
            {
                double u = random.NextDouble(0.08, 0.92), v = random.NextDouble(0.08, 0.92);
                float there = random.NextFloat(), pick = random.NextFloat(), turn = random.NextFloat(0f, 360f), size = random.NextFloat(0.85f, 1.25f);
                int variant = random.NextInt(Variants);
                if (there > 0.36f) continue;
                var d = tile.Direction(u, v);
                var s = planet.Terra.At(d, 1f);
                double home = math.length(d - Terra.Direction(Terra.HomeLatitude, Terra.HomeLongitude)) * Terra.Radius;
                if (s.height < 0.9f || home < 190.0 || Sights.Covers(d)) continue;
                var (latitude, longitude) = Terra.Place(d);
                Weigh(s, latitude, longitude, home, weights);
                float all = 0f;
                foreach (float w in weights) all += w;
                pick *= all;
                int k = 0;
                while (k < weights.Length - 1 && (pick -= weights[k]) > 0f) k++;
                string id = $"{tile.face}.{tile.x}.{tile.y}.{i}";
                if (works.IsMined(id, now)) continue;
                cell.nodes.Add(new Node { id = id, lode = Lodes[k], left = Lodes[k].blows, turn = turn, size = size, variant = variant, ball = d * (Terra.Radius + s.height) });
            }
            Place(cell);
            return cell;
        }

        void Place(Cell c)
        {
            foreach (var n in c.nodes)
            {
                n.at = planet.SceneOf(n.ball);
                if (n.shown == null)
                {
                    n.shown = new GameObject(n.lode.name).transform;
                    n.shown.SetParent(transform, false);
                    n.shown.gameObject.SetActive(false);
                }
                n.shown.SetPositionAndRotation(n.at, Quaternion.Euler(0f, n.turn, 0f));
                n.shown.localScale = Vector3.one * n.size;
            }
        }

        // ------------------------------------------------------------ every frame

        public virtual void Tick(Vector3 player, float dt)
        {
            if ((again -= dt) <= 0f) { again = 60f; if (station.nodes.Count < ByTheStation.Length && planet.FromHome(player) > 60.0) Stock(); Watch(player); }
            else if ((player - looked).sqrMagnitude > 100f) Watch(player);
        }

        void Watch(Vector3 player)
        {
            looked = player;
            foreach (var c in cells.Values) c.near = false;
            const float step = 48f;
            int n = Mathf.CeilToInt(Seen / step);
            for (int j = -n; j <= n; j++)
                for (int i = -n; i <= n; i++)
                {
                    var tile = Tile.Holding(planet.DirectionAt(player + new Vector3(i * step, 0f, j * step)), Level);
                    if (!cells.TryGetValue(tile, out var cell)) cells[tile] = cell = Fill(tile);
                    cell.near = true;
                }
            gone.Clear();
            foreach (var pair in cells) if (!pair.Value.near) gone.Add(pair.Key);
            foreach (var t in gone)
            {
                foreach (var node in cells[t].nodes) if (node.shown != null) Destroy(node.shown.gameObject);
                cells.Remove(t);
            }
            foreach (var c in Everywhere())
                foreach (var node in c.nodes)
                {
                    if (node.shown == null) continue;
                    bool seen = (node.at - player).sqrMagnitude < Seen * Seen;
                    if (seen && node.shown.childCount == 0) Shown.Under(node.shown, Look(node.lode.item, node.variant), node.lode.name);
                    if (node.shown.gameObject.activeSelf != seen) node.shown.gameObject.SetActive(seen);
                }
        }

        static float Girth(Node n) => (n.lode.item == Crate ? 0.62f : 0.72f) * n.size;

        /// <summary>Nobody walks through a boulder. They can be stood on.</summary>
        public virtual Vector3 Around(Vector3 p, float room)
        {
            foreach (var c in Everywhere())
                foreach (var n in c.nodes)
                {
                    if (n.shown == null) continue;
                    float dx = p.x - n.at.x, dz = p.z - n.at.z, close = Girth(n) + room, d2 = dx * dx + dz * dz;
                    if (d2 >= close * close || p.y > n.at.y + 0.9f * n.size || p.y < n.at.y - 4f) continue;
                    float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                    p.x = n.at.x + dx / d * close;
                    p.z = n.at.z + dz / d * close;
                }
            return p;
        }

        /// <summary>What somebody stands in front of, for the prompt.</summary>
        public virtual Node Facing(Vector3 at, float heading)
        {
            float a = heading * Mathf.Deg2Rad, best = 1.35f;
            var ahead = at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.9f;
            Node found = null;
            foreach (var c in Everywhere())
                foreach (var n in c.nodes)
                {
                    if (n.shown == null || Mathf.Abs(n.at.y - at.y) > 2.5f) continue;
                    float d = new Vector2(n.at.x - ahead.x, n.at.z - ahead.z).magnitude;
                    if (d < best) { best = d; found = n; }
                }
            return found;
        }

        /// <summary>One blow with the best pickaxe they have. Null node when there is nothing to hit.</summary>
        public virtual Blow Strike(Vector3 at, float heading, int pick, float force = 0f)
        {
            var n = Facing(at, heading);
            var result = new Blow { node = n };
            if (n == null) return result;
            var middle = n.at + new Vector3(0f, 0.55f * n.size, 0f);
            if (pick < n.lode.tier) { result.tooHard = true; life.Burst(middle, 0.3f, 3); return result; }
            n.left -= 1f + 0.7f * (pick - n.lode.tier) + force;
            life.Burst(middle, 0.7f * n.size, n.left > 0f ? 7 : 22);
            if (n.left > 0f)
            {
                n.shown.localScale = Vector3.one * (n.size * Mathf.Lerp(0.72f, 1f, n.left / n.lode.blows));
                return result;
            }
            result.broke = true;
            result.found = new List<(string, int)>();
            if (n.lode.item == Crate)
            {
                result.found.Add(("wood", UnityEngine.Random.Range(8, 13)));
                result.found.Add(("scrap", UnityEngine.Random.Range(4, 7)));
                result.found.Add(("cloth", UnityEngine.Random.Range(1, 4)));
            }
            else
            {
                result.found.Add((n.lode.item, UnityEngine.Random.Range(n.lode.least, n.lode.most + 1)));
                result.found.Add(("stone", UnityEngine.Random.Range(1, 3)));
            }
            works.Mine(n.id, DateTime.UtcNow, TimeSpan.FromHours(n.lode.hours));
            Destroy(n.shown.gameObject);
            n.shown = null;
            foreach (var c in Everywhere()) c.nodes.Remove(n);
            return result;
        }

        // ------------------------------------------------------------ how it looks

        static Pen Look(string item, int variant)
        {
            if (drawn.TryGetValue((item, variant), out var known)) return known;
            var pen = new Pen();
            Draw(pen, item, variant);
            return drawn[(item, variant)] = pen;
        }

        public static void Draw(Pen pen, string item, int variant)
        {
            pen.At(Vector3.zero, variant * 120f).Seed(item.Length * 131 + item[0] * 17 + variant * 7919 + 3);
            if (item == Crate)
            {
                Color wood = Items.Hex(0x8A6440), band = Items.Hex(0x4C5563);
                for (int i = 0; i < 5; i++)
                {
                    float y = 0.08f + i * 0.175f;
                    pen.Paint(Pen.Shade(wood, 1f + pen.Next(-0.14f, 0.14f))).Box(0f, y, 0f, 1.1f, 0.165f, 0.86f);
                }
                pen.Paint(band);
                foreach (float x in new[] { -0.4f, 0.4f }) pen.Box(x, 0.43f, 0f, 0.08f, 0.91f, 0.91f);
                pen.Box(0f, 0.43f, 0f, 1.13f, 0.07f, 0.89f);
                pen.Paint(Items.Hex(0xC9BFA8)).Box(0.05f, 0.90f, 0.02f, 0.5f, 0.09f, 0.94f).Paint(Items.Hex(0xD0922E)).Box(0f, 0.62f, -0.44f, 0.3f, 0.16f, 0.02f);
                return;
            }
            var ore = Items.Get(item);
            Color rock = item switch { "sunstone" => Items.Hex(0x9A7A52), "bedrock" => Items.Hex(0x2A2B30), "obsidian" => Items.Hex(0x2A2736), "lunar" => Items.Hex(0x8D949E), "carax" => Items.Hex(0x3A2348), _ => Items.Hex(0x6B7078) };
            pen.Paint(rock).Boulder(new Vector3(0f, 0.36f, 0f), new Vector3(1.55f, 1.05f, 1.35f), 0.13f, 0.12f);
            pen.Boulder(new Vector3(pen.Next(0.45f, 0.65f), 0.14f, pen.Next(-0.4f, 0.4f)), new Vector3(0.62f, 0.5f, 0.6f), 0.15f, 0.12f);
            bool gem = ore.shape == Shape.Gem, bright = item == "crystal" || item == "sunstone" || item == "lunar" || item == "carax";
            for (int i = 0; i < (gem ? 9 : 17); i++)
            {
                float a = i * 2.399f + pen.Next(-0.3f, 0.3f), t = gem ? pen.Next(0.25f, 0.95f) : pen.Next(0.05f, 0.95f), c = Mathf.Sqrt(1f - t * t);
                var way = new Vector3(Mathf.Cos(a) * c, t, Mathf.Sin(a) * c);
                var foot = new Vector3(way.x * 0.70f, 0.36f + way.y * 0.44f, way.z * 0.61f);
                pen.Paint(Pen.Shade(ore.colour, pen.Next(0.8f, 1.15f)));
                if (gem) pen.Crystal(foot, way + new Vector3(0f, 0.35f, 0f), pen.Next(0.05f, 0.10f), pen.Next(0.22f, 0.46f));
                else pen.Boulder(foot, Vector3.one * pen.Next(0.16f, 0.30f), 0.12f, 0.08f);
                if (bright && i % 3 == 0) pen.Shine(Pen.Shade(ore.colour, 0.8f)).Crystal(foot, way + new Vector3(0.3f, 0.5f, -0.2f), 0.035f, 0.40f);
            }
        }
    }
}
