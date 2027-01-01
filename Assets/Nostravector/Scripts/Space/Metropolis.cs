using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The great cities, each in its own style: Alphinos, the capital of the Chompy Empire; Carax round the Bastion; Timpur round its Senate; and the
    /// camp of the Catharsis on Ulmira I. The first three are laid out as in the browser game: towers block by block, highest near the middle, a
    /// plaza, and an avenue that leads north to the spaceport. Karribassa and the Citadel el Erisconos stand already (Karribassa.cs, Citadel.cs) and
    /// are listed for their teleporters and their people. Everything up to Build can be asked from any thread.
    /// </summary>
    public class Metropolis
    {
        public enum Style { Imperial, Grek, Consul, Catharsis, Garden, Crystal }
        public string id, name, system, world, note, people;
        public Style style;
        public Species species;
        /// <summary>Metres: how far it reaches, its plaza, the width of a block and of the avenue, its towers, what stands in the middle, and its world.</summary>
        public float reach, plaza, grid, avenue, tall, spire, radius, level = 14f;
        public int seed;
        public double latitude, longitude;
        /// <summary>It is drawn here, and shapes the ground. Otherwise it stands there already.</summary>
        public bool own = true;
        public Vector3 way;
        /// <summary>Where the teleporter is, and the ship: metres east and north of the middle.</summary>
        public Vector2 gate;
        public float Pad => reach + 62f;
        public Color plate, edge;
        public string[] says, trades;

        const float Apron = 118f, Slope = 150f;
        static Color C(int rgb) => Items.Hex(rgb);

        public static readonly Metropolis[] All = Laid(new[]
        {
            new Metropolis
            {
                id = "alphinos", name = "Alphinos", system = "steca", world = "aridaxx", note = "The capital of the Chompy Empire", people = "The Chompy Empire", style = Style.Imperial, species = Species.Chompy,
                reach = 380f, plaza = 78f, grid = 34f, avenue = 34f, tall = 330f, spire = 540f, radius = 6900f, seed = 71, latitude = 18, longitude = 30, gate = new Vector2(24f, 402f), plate = C(0x5A2A8A), edge = C(0xFFC35A),
                says = new[] { "Welcome to Alphinos! Seven hundred towers, and I have been lost in every one of them.", "That is the Boulevard of Emperors. Bow to the statues. Nobody checks, but bow.", "The palace has six steps for the six wars we won. There were seven. We do not talk about the seventh.", "When the beam over the palace burns, the Emperor is at home. When it flickers, he is at dinner.", "My grandfather laid the gold on that spire. He was very brave and very well paid.", "Hak Chompjak walks here at night without a guard. We all pretend not to see him." },
                trades = new[] { "a silk trader", "a goldsmith", "a keeper of the Boulevard", "a tea merchant" }
            },
            new Metropolis
            {
                id = "carax", name = "Carax", system = "sgra", world = "carax", note = "The fortress city at the heart of the galaxy", people = "The Grek Empire", style = Style.Grek, species = Species.Grek,
                reach = 240f, plaza = 66f, grid = 30f, avenue = 22f, tall = 230f, spire = 150f, radius = 4500f, seed = 91, latitude = 24, longitude = -38, gate = new Vector2(18f, 262f), plate = C(0x3A5A2E), edge = C(0xD8B060),
                says = new[] { "The black sun rises over the Bastion. You get used to it. You do not get used to it.", "They say this city was taken at the word of Archamus. I was there. I heard only the drums.", "Five floors, the Bastion, and a throne at the top. Am-Grek climbs the stairs himself, every morning.", "Everything falls towards the black hole in the end. We build high to be last.", "The ore in these walls sings when the disc is bright. Children sleep well here.", "Peace be with you, traveller. We have had so little of it that we give it away." },
                trades = new[] { "a stonemason", "a seller of prayer lamps", "a beekeeper", "a bell founder" }
            },
            new Metropolis
            {
                id = "timpur", name = "Timpur", system = "g471", world = "g471-1", note = "Capital of the Republic, seat of the First Consul and the Senate", people = "The Republic of Timpur", style = Style.Consul, species = Species.Taredesiban,
                reach = 160f, plaza = 58f, grid = 28f, avenue = 22f, tall = 170f, spire = 104f, radius = 4180.35f, seed = 73, latitude = 31, longitude = 64, gate = new Vector2(18f, 182f), plate = C(0x2A2A6A), edge = C(0x58D8C0),
                says = new[] { "The crown on the Senate\u2019s dome is real. We keep it up there so that nobody can put it on.", "Twelve billion years of light, and still the Senate starts late.", "The First Consul swears to remember whose light it was. We swear to remind them.", "You may speak in the Senate, you know. Anybody may. It is the being heard that takes time.", "Our colonnade has seven gaps, one for each question nobody has answered.", "You have come far. Sit on the steps. That is what they are for." },
                trades = new[] { "a scribe of the Senate", "a lute maker", "an armour engraver", "a seller of old maps" }
            },
            new Metropolis
            {
                id = "ulmira", name = "Ulmira", system = "g28", world = "g28-1", note = "The harbour of the Catharsis", people = "The Catharsis", style = Style.Catharsis, species = Species.Oilkoumene,
                reach = 130f, plaza = 44f, grid = 26f, avenue = 20f, tall = 120f, spire = 165f, radius = 3092.37f, seed = 66, latitude = 14, longitude = -72, gate = new Vector2(17f, 152f), plate = C(0x1A0A10), edge = C(0xE3242F),
                says = new[] { "The fleet leaves from here. It has always left from here. It does not come back.", "Red is not a colour. It is a promise.", "You are not one of us. You are not afraid either. That is interesting.", "We were the Grek\u2019s puppets, they say. Watch the strings, traveller. Watch which way they pull.", "The sand here was white before he came. He looked at it once.", "Do not say his name in the harbour. He likes it, and then he listens." },
                trades = new[] { "a shipwright of the red fleet", "a seller of black glass", "a tattooist", "a whisperer" }
            },
            new Metropolis
            {
                id = "obra", name = "Obra-Spira", system = Galaxies.Spira, world = "obra-spira", note = "The fortress of Cyrannus, first city of the Oilkoumene", people = "Obra-Spira", style = Style.Catharsis, species = Species.Oilkoumene,
                reach = 210f, plaza = 54f, grid = 30f, avenue = 24f, tall = 260f, spire = 330f, radius = 7800f, seed = 138, latitude = 22, longitude = 40, gate = new Vector2(18f, 232f), plate = C(0xA8B4BC), edge = C(0x6FFFB8),
                says = new[] { "An emperor sat at the foot of the great spire once. The chair is still warm, some say. I have never dared to touch it.", "Five galaxies, and you flew it in that? Then you are either very brave or very lost.", "It has not stormed here since before your world had water.", "The gardens hang from the spires because there is no ground left. All of it is city.", "We do not say the Obsidian One’s name. The glass remembers it well enough.", "Tyrotaronus never took a side. He did take the best view." },
                trades = new[] { "a keeper of the hanging gardens", "a glass singer", "a silversmith", "a reader of old thrones" }
            },
            new Metropolis
            {
                id = "karribassa", name = "Karribassa", system = "janira", world = "janira", note = "The capital of Janira Prime", people = "The Chompy Empire", style = Style.Garden, species = Species.Chompy, own = false,
                reach = 146f, radius = 7200f, level = Karribassa.Level, latitude = Karribassa.Latitude, longitude = Karribassa.Longitude, gate = new Vector2(16f, 66f), plate = C(0x1F5A5A), edge = C(0x7FFFE0),
                says = new[] { "Mind the canal. It is deeper than it looks, and the fish are government fish.", "The Hall of Oaths remembers everything that was ever sworn in it. So watch what you say.", "Alphinos has the gold. We have the trees.", "The Emperor was born two streets from here. Everybody says so, about every street." }, trades = new[] { "a gardener", "a boat builder", "a florist" }
            },
            new Metropolis
            {
                id = "citadel", name = "Citadel el Erisconos", system = "sol", world = "eris", note = "The seat of the Matriarch of Eris", people = "Erisian Empire", style = Style.Crystal, species = Species.Erisian, own = false,
                reach = 92f, radius = 2460f, level = 0f, gate = new Vector2(15f, 24f), plate = C(0xB070D8), edge = C(0xFFD8F8),
                says = new[] { "Do not touch the crystal. It is not fragile. You are.", "The great houses have not agreed on anything in four hundred years. It is why we are still here.", "The aurora is late tonight. Somebody will be blamed.", "Hush. The walls carry every word to the Matriarch, and she has excellent hearing." }, trades = new[] { "an ice sculptor", "a house steward", "a scribe of the great houses" }
            }
        });
        static Metropolis[] Laid(Metropolis[] all)
        {
            foreach (var m in all)
            {
                if (m.id == "citadel") m.way = Erisconos.Way;
                else { var d = Terra.Direction(m.latitude, m.longitude); m.way = new Vector3((float)d.x, (float)d.y, (float)d.z).normalized; }
            }
            return all;
        }
        /// <summary>The one on that world that shapes its ground, or null.</summary>
        public static Metropolis On(string world) => Array.Find(All, m => m.own && m.world == world);

        /// <summary>So many metres north of its middle, and east.</summary>
        public Vector3 At(float north, float east = 0f)
        {
            Vector3 up = way, n = Vector3.ProjectOnPlane(Vector3.up, up).normalized, e = Vector3.Cross(up, n);
            return (up + n * (north / radius) + e * (east / radius)).normalized;
        }
        public float Raise(Vector3 p, float metres)
        {
            float d = (p - way).sqrMagnitude, edge_ = (reach + Apron + Slope) / radius;
            if (d > edge_ * edge_) return metres;
            float u = Mathf.Clamp01((Mathf.Sqrt(d) * radius - reach - Apron) / Slope);
            return Mathf.Lerp(level, metres, u * u * (3f - 2f * u));
        }
        public bool Covers(Vector3 p) => (p - way).magnitude * radius < reach + Apron + Slope + 60f;

        // ------------------------------------------------------------ what stands where

        struct Tower { public float x, z, wide, tall; public int kind, tiers; public float luck; }
        List<Tower> towers;
        Dictionary<(int, int), List<Vector4>> cells;
        /// <summary>Where, half as wide as this, and as high as w: x, half, z, top.</summary>
        readonly List<Vector4> big = new List<Vector4>();
        readonly object laying = new object();
        const float Cell = 12f;

        void Block(float x, float z, float half, float top)
        {
            if (half > 9f) { big.Add(new Vector4(x, half, z, top)); return; }
            var key = (Mathf.RoundToInt(x / Cell), Mathf.RoundToInt(z / Cell));
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<Vector4>();
            l.Add(new Vector4(x, half, z, top));
        }

        void Lay() { lock (laying) if (towers == null) Lays(); }
        void Lays()
        {
            var all = new List<Tower>();
            cells = new Dictionary<(int, int), List<Vector4>>();
            big.Clear();
            var luck = new Pen().Seed(seed * 7919 + 1);
            for (float gx = -reach; gx <= reach; gx += grid)
                for (float gz = -reach; gz <= reach; gz += grid)
                {
                    float d = Mathf.Sqrt(gx * gx + gz * gz);
                    if (d > reach || d < plaza + grid * 0.5f || Mathf.Abs(gx) < avenue * 0.5f + grid * 0.5f && gz > 0f) continue;
                    // The ring road of Alphinos
                    if (style == Style.Imperial && Mathf.Abs(d - reach * 0.58f) < grid * 0.45f) continue;
                    int n = luck.Next() < 0.4f ? 2 : 1;
                    for (int i = 0; i < n; i++)
                    {
                        float w = 8f + luck.Next() * (n > 1 ? 5f : 11f), x = gx + (luck.Next() - 0.5f) * (grid - w - 8f), z = gz + (luck.Next() - 0.5f) * (grid - w - 8f);
                        if (i == 1 && Mathf.Abs(x - all[all.Count - 1].x) < (w + all[all.Count - 1].wide) * 0.5f + 1f && Mathf.Abs(z - all[all.Count - 1].z) < (w + all[all.Count - 1].wide) * 0.5f + 1f) continue;
                        float h = 20f + Mathf.Pow(1f - Mathf.Min(1f, d / reach), 1.35f) * tall * (0.45f + luck.Next() * 0.55f) + luck.Next() * 16f;
                        all.Add(new Tower { x = x, z = z, wide = w, tall = h, kind = luck.Next() < 0.62f ? 0 : 1, tiers = h > tall * 0.4f ? 3 : 2, luck = luck.Next() });
                        Block(x, z, w * 0.5f + 0.4f, style == Style.Catharsis ? h * 0.8f : h);
                    }
                }
            foreach (var (x, z, r, top) in Middles()) Block(x, z, r, top);
            foreach (var s in Stalls()) Block(s.x, s.y, 1.75f, 3f);
            towers = all;
        }
        IEnumerable<(float, float, float, float)> Middles()
        {
            float g = reach - 2f, a = avenue * 0.5f;
            switch (style)
            {
                case Style.Imperial:
                    foreach (float s in new[] { -1f, 1f }) { yield return (s * 9.4f, 72.4f, 2.8f, 26f); yield return (s * 6.6f, 80f, 0.6f, 4f); }
                    yield return (0f, 0f, 71f, 76f); yield return (0f, 0f, 36f, spire * 1.24f + 75f);
                    foreach (float s in new[] { -1f, 1f }) { yield return (s * (a + 6f), g, 8.5f, 90f); for (float z = plaza + 22f; z < reach - 10f; z += 32f) { yield return (s * 10f, z, 1.7f, 12f); yield return (s * 13.5f, z + 16f, 0.8f, 4f); } }
                    break;
                case Style.Grek:
                    yield return (0f, 0f, 23f, 104f);
                    foreach (float s in new[] { -1f, 1f }) yield return (s * (a + 6f), g, 3.8f, 38f);
                    for (int k = 0; k < 12; k++) { float t = k / 12f * 6.2832f + 0.26f; if (Mathf.Sin(t) < 0.9f) yield return (Mathf.Cos(t) * (plaza - 3f), Mathf.Sin(t) * (plaza - 3f), 1.6f, 19f); }
                    break;
                case Style.Consul:
                    yield return (0f, 0f, 31f, 46f);
                    for (int k = -3; k <= 3; k++) if (k != 0) yield return (k * (avenue / 6f + 2f), g, 1.6f, 25f);
                    break;
                case Style.Catharsis:
                    yield return (0f, 0f, 18f, spire);
                    foreach (float s in new[] { -1f, 1f }) yield return (s * (a + 6f), g, 4f, 42f);
                    break;
            }
        }
        /// <summary>The market: stalls on both sides of the avenue, not far from its head.</summary>
        public IEnumerable<Vector2> Stalls()
        {
            if (!own) yield break;
            for (int i = 0; i < 3; i++) foreach (float s in new[] { -1f, 1f }) yield return new Vector2(s * (avenue * 0.5f - 2.2f), reach - 26f - i * 13f);
        }

        /// <summary>Out of its houses. In its own terms: +z is north.</summary>
        /// <param name="over">How far above it one has to be to pass.</param>
        public bool Around(ref Vector3 p, float wide, float over = 0f)
        {
            Lay();
            bool moved = false;
            void Out(Vector4 s, ref Vector3 q)
            {
                if (q.y > s.w + over) return;
                float r = s.y + wide, dx = q.x - s.x, dz = q.z - s.z;
                if (Mathf.Abs(dx) >= r - 0.002f || Mathf.Abs(dz) >= r - 0.002f) return;
                if (r - Mathf.Abs(dx) < r - Mathf.Abs(dz)) q.x = s.x + (dx < 0f ? -r : r); else q.z = s.z + (dz < 0f ? -r : r);
                moved = true;
            }
            foreach (var s in big) Out(s, ref p);
            int cx = Mathf.RoundToInt(p.x / Cell), cz = Mathf.RoundToInt(p.z / Cell);
            int near = wide > 6f ? 3 : 1;
            for (int a = -near; a <= near; a++) for (int b = -near; b <= near; b++) if (cells.TryGetValue((cx + a, cz + b), out var l)) foreach (var s in l) Out(s, ref p);
            return moved;
        }

        // ------------------------------------------------------------ what it looks like

        class Look { public Color wall, slab, trim, accent, tip, stone, floor, block, lamp; public Color[] windows; }
        /// <param name="fallen">Carax, once the Catharsis has taken it: red light in its slits.</param>
        Look Of(bool fallen) => style switch
        {
            Style.Grek when fallen => new Look { wall = C(0x4C4440), slab = C(0x241C1C), trim = C(0x8A1A22), accent = C(0xE3242F), tip = C(0xFF3A2A), stone = C(0x66605A), floor = C(0x443E3A), block = C(0x544C48), lamp = C(0xFF5A3A), windows = new[] { C(0xE3242F), C(0xFF7A4A), C(0xA01424), C(0xFFB08A) } },
            Style.Imperial => new Look { wall = C(0x83769C), slab = C(0x4A3E60), trim = C(0xE0A848), accent = C(0x69E0FF), tip = C(0xFF6AD8), stone = C(0x8E84A0), floor = C(0x5A5068), block = C(0x6C6280), lamp = C(0xFFC35A), windows = new[] { C(0xFFD68C), C(0xFFE9C0), C(0xC8A0FF), C(0x8FE0FF) } },
            Style.Grek => new Look { wall = C(0x7E8472), slab = C(0x3E4A3A), trim = C(0xC89E50), accent = C(0x9FFF8A), tip = C(0xFFF0B0), stone = C(0x868C78), floor = C(0x565E4E), block = C(0x687060), lamp = C(0xD8B060), windows = new[] { C(0xD8F0A0), C(0xFFF0B8), C(0x9FE8A0), C(0xFFE28A) } },
            Style.Consul => new Look { wall = C(0x868CAE), slab = C(0x40466E), trim = C(0xC89E50), accent = C(0x58D8C0), tip = C(0x9FF8F0), stone = C(0x9094B0), floor = C(0x585E7C), block = C(0x6A7090), lamp = C(0x58D8C0), windows = new[] { C(0x7FF0E0), C(0xB8C8FF), C(0x58D8C0), C(0xFFE8B0) } },
            // Black glass, hanging gardens and the green light of the Oilkoumene
            _ when id == "obra" => new Look { wall = C(0x201E2E), slab = C(0x14121E), trim = C(0x2FBF86), accent = C(0x6FFFB8), tip = C(0xC8FFE6), stone = C(0x8C9CA2), floor = C(0x3E4A50), block = C(0x2F6A48), lamp = C(0x9FFFE0), windows = new[] { C(0x6FFFB8), C(0xC8FFF0), C(0x9FE8FF), C(0xB8A8FF) } },
            _ => new Look { wall = C(0x2A2026), slab = C(0x140C10), trim = C(0x7A1420), accent = C(0xE3242F), tip = C(0xFF3A2A), stone = C(0x5C4A4A), floor = C(0x443838), block = C(0x524444), lamp = C(0xFF5A3A), windows = new[] { C(0xE3242F), C(0xFF7A4A), C(0xA01424) } }
        };

        /// <summary>How far the ground has fallen away so far from the middle: the world is round.</summary>
        float Drop(float x, float z) => -(x * x + z * z) / (2f * radius);

        /// <summary>A length of something that runs north and follows the ground.</summary>
        void Strip(Pen pen, float x, float wide, float low, float high, float from, float to)
        {
            float a = x - wide * 0.5f, b = x + wide * 0.5f, y0 = Drop(x, from), y1 = Drop(x, to);
            pen.Block(new Vector3(a, y0 + low, from), new Vector3(a, y1 + low, to), new Vector3(b, y1 + low, to), new Vector3(b, y0 + low, from), new Vector3(a, y0 + high, from), new Vector3(a, y1 + high, to), new Vector3(b, y1 + high, to), new Vector3(b, y0 + high, from));
        }

        /// <summary>All of it, on paper: that can be done beside the game, and Stand puts it there.</summary>
        public Pen Draw(bool fallen = false)
        {
            Lay();
            var k = Of(fallen);
            var pen = new Pen().Seed(seed);
            void Stand(float x, float z, float turn = 0f) => pen.At(new Vector3(x, Drop(x, z), z), turn);

            // Streets and blocks, in small plates that follow the ground
            float half = reach + 24f, step = Mathf.Max(10f, grid * 0.5f);
            for (float x = -half; x < half; x += step)
                for (float z = -half; z < half + 54f; z += step)
                {
                    float mx = x + step * 0.5f, mz = z + step * 0.5f, d = Mathf.Sqrt(mx * mx + mz * mz);
                    bool way_ = Mathf.Abs(mx) < avenue * 0.5f + 2f && mz > 0f;
                    if (d > half && !(way_ && mz < half + 54f)) continue;
                    pen.Paint(Pen.Shade(d < plaza || way_ ? k.stone : ((int)(Mathf.Abs(x) / grid) + (int)(Mathf.Abs(z) / grid)) % 2 == 0 ? k.block : k.floor, pen.Next(0.9f, 1.06f)));
                    Vector3 P(float a, float b) => new Vector3(a, Drop(a, b) + 0.06f, b);
                    pen.At(Vector3.zero);
                    pen.Quad(P(x, z), P(x, z + step), P(x + step, z + step), P(x + step, z));
                }
            // Lines of light along the avenue and round the plaza
            pen.At(Vector3.zero).Shine(k.trim);
            for (float z = plaza * 0.9f; z < half + 50f; z += 8f) foreach (float s in new[] { -1f, 1f }) Strip(pen, s * avenue * 0.5f, 0.34f, 0f, 0.12f, z - 3.7f, z + 3.7f);
            for (int i = 0; i < 72; i++) { float a = i / 72f * 6.2832f, b = (i + 1) / 72f * 6.2832f; if (style == Style.Imperial && Mathf.Sin(a) > 0.98f) continue; pen.Tube(new Vector3(Mathf.Cos(a) * plaza, 0.08f, Mathf.Sin(a) * plaza), new Vector3(Mathf.Cos(b) * plaza, 0.08f, Mathf.Sin(b) * plaza), 0.16f, 0.16f, 4, false); }

            foreach (var t in towers) { Stand(t.x, t.z); if (style == Style.Catharsis) Spike(pen, t, k); else Rise(pen, t, k); }
            // Lamps, and the market
            for (float z = plaza + 8f; z < reach + 40f; z += style == Style.Imperial ? 16f : 13f) foreach (float s in new[] { -1f, 1f }) { Stand(s * (avenue * 0.5f + 1.6f), z); Lantern(pen, k); }
            for (int i = 0; i < 28; i++) { float a = i / 28f * 6.2832f, x = Mathf.Cos(a) * (plaza + 3f), z = Mathf.Sin(a) * (plaza + 3f); if (z > 0f && Mathf.Abs(x) < avenue * 0.5f) continue; Stand(x, z); Lantern(pen, k); }
            foreach (var s in Stalls()) { Stand(s.x, s.y, s.x < 0f ? 90f : -90f); Stall(pen, k); }
            // Where the ships come down
            Stand(0f, Pad);
            pen.Paint(k.slab).Tube(new Vector3(0f, -0.6f, 0f), new Vector3(0f, 0.12f, 0f), 27f, 26f, 40).Shine(k.accent).Ring(new Vector3(0f, 0.15f, 0f), 24f, 24.5f, 0.05f, 56).Shine(k.trim).Ring(new Vector3(0f, 0.15f, 0f), 12f, 12.3f, 0.05f, 40);
            pen.At(Vector3.zero);
            switch (style) { case Style.Imperial: Palace(pen, k); break; case Style.Grek: Bastion_(pen, k, fallen); break; case Style.Consul: Senate(pen, k); break; default: Needle(pen, k); break; }
            return pen;
        }

        public Transform Stand(Transform parent, Pen pen)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            Shown.Under(root, pen, name);
            return root;
        }

        /// <summary>What flies round it, in a ring: turn it about its own middle.</summary>
        public Transform Traffic(Transform root, int ring, bool fallen)
        {
            var k = Of(fallen);
            var pen = new Pen().Seed(seed + ring * 31);
            float r = ring == 0 ? plaza + 3f : ring == 1 ? style == Style.Imperial ? reach * 0.58f : reach + 18f : reach + 27f;
            int many = ring == 0 ? 6 : style == Style.Imperial ? 16 : 10;
            for (int i = 0; i < many; i++)
            {
                float a = (i + pen.Next(0f, 0.7f)) / many * 6.2832f, h = 34f + ring * 16f + pen.Next(-9f, 9f);
                pen.At(new Vector3(Mathf.Sin(a) * r, h, Mathf.Cos(a) * r), a * Mathf.Rad2Deg + (ring % 2 == 0 ? 90f : -90f));
                pen.Paint(Pen.Shade(k.slab, 1.4f)).Box(0f, 0f, 0f, 1.8f, 0.8f, 4.2f, 0.7f).Paint(k.trim).Box(0f, 0.55f, -0.3f, 1.2f, 0.5f, 1.8f, 0.7f).Shine(k.lamp).Box(0f, 0f, 2.15f, 1.3f, 0.18f, 0.1f).Shine(k.accent).Box(0f, 0f, -2.15f, 1.4f, 0.2f, 0.1f);
            }
            var o = new GameObject("Traffic").transform;
            o.SetParent(root, false);
            Shown.Under(o, pen, "Traffic", false);
            return o;
        }

        /// <summary>Rows of lit rooms on all four sides, from one height to another.</summary>
        void Windows(Pen pen, float w, float d, float low, float high, Look k, float luck)
        {
            int rows = Mathf.Clamp(Mathf.RoundToInt((high - low) / 6f), 1, 24);
            for (int r = 0; r < rows; r++)
            {
                float y = low + (r + 0.6f) * (high - low) / rows;
                for (int side = 0; side < 4; side++)
                {
                    if (pen.Next() < 0.42f) continue;
                    pen.Shine(Pen.Shade(k.windows[(int)(pen.Next() * k.windows.Length) % k.windows.Length], 0.8f));
                    float wide = (side < 2 ? w : d) * pen.Next(0.25f, 0.8f), off = ((side < 2 ? w : d) * 0.86f - wide) * (pen.Next() - 0.5f), h = 1.05f;
                    float o = (side < 2 ? d : w) * 0.5f + 0.06f;
                    if (side == 0) pen.Quad(new Vector3(off + wide * 0.5f, y - h, o), new Vector3(off + wide * 0.5f, y + h, o), new Vector3(off - wide * 0.5f, y + h, o), new Vector3(off - wide * 0.5f, y - h, o));
                    else if (side == 1) pen.Quad(new Vector3(off - wide * 0.5f, y - h, -o), new Vector3(off - wide * 0.5f, y + h, -o), new Vector3(off + wide * 0.5f, y + h, -o), new Vector3(off + wide * 0.5f, y - h, -o));
                    else if (side == 2) pen.Quad(new Vector3(o, y - h, off - wide * 0.5f), new Vector3(o, y + h, off - wide * 0.5f), new Vector3(o, y + h, off + wide * 0.5f), new Vector3(o, y - h, off + wide * 0.5f));
                    else pen.Quad(new Vector3(-o, y - h, off + wide * 0.5f), new Vector3(-o, y + h, off + wide * 0.5f), new Vector3(-o, y + h, off - wide * 0.5f), new Vector3(-o, y - h, off - wide * 0.5f));
                }
            }
        }

        void Rise(Pen pen, Tower t, Look k)
        {
            Color wall = Pen.Shade(Color.Lerp(k.wall, k.slab, 0.35f * t.luck), pen.Next(0.86f, 1.12f));
            // A step round its foot, and a door towards the avenue
            pen.Paint(k.stone).Box(0f, -0.3f, 0f, t.wide + 1.2f, 1.6f, t.wide + 1.2f);
            float face = t.x > 0f ? -1f : 1f, o = t.wide * 0.5f - (t.kind == 0 ? 0f : 0.25f);
            pen.Paint(k.slab).Box(face * o, 2f, 0f, 0.5f, 3f, 2.6f).Shine(k.lamp).Box(face * (o + 0.3f), 3.7f, 0f, 0.3f, 0.16f, 3f);
            if (t.kind == 0)
            {
                // Setbacks: two or three lengths, each narrower, with a rim of gold
                float y = -1f, w = t.wide;
                for (int i = 0; i < t.tiers; i++)
                {
                    float h = t.tall * (i == 0 ? 0.55f : i == 1 ? t.tiers == 2 ? 0.45f : 0.30f : 0.15f);
                    pen.Paint(wall).Box(0f, y + h * 0.5f, 0f, w, h, w).Paint(k.trim).Box(0f, y + h, 0f, w + 0.6f, 0.5f, w + 0.6f);
                    Windows(pen, w, w, y + (i == 0 ? 4f : 1f), y + h - 1.5f, k, t.luck);
                    y += h; w *= 0.72f;
                }
                if (style == Style.Imperial && t.luck < 0.6f) pen.Paint(k.trim).Tube(new Vector3(0f, y, 0f), new Vector3(0f, y + t.wide, 0f), w * 0.45f, 0f, 8);
                else if (style == Style.Grek) pen.Paint(Pen.Shade(k.wall, 0.7f)).Box(0f, y + 1.4f, 0f, w * 1.1f, 2.8f, w * 1.1f, 0.3f);
            }
            else
            {
                pen.Paint(wall).Tube(new Vector3(0f, -1f, 0f), new Vector3(0f, t.tall, 0f), t.wide * 0.5f, t.wide * 0.46f, 12, false).Paint(k.trim).Tube(new Vector3(0f, t.tall, 0f), new Vector3(0f, t.tall + 0.8f, 0f), t.wide * 0.52f, t.wide * 0.52f, 12);
                Windows(pen, t.wide * 0.78f, t.wide * 0.78f, 4f, t.tall - 2f, k, t.luck);
                float y = t.tall * (0.55f + 0.35f * t.luck);
                pen.Shine(k.accent).Tube(new Vector3(0f, y, 0f), new Vector3(0f, y + 1f, 0f), t.wide * 0.52f, t.wide * 0.52f, 14, false);
                if (style == Style.Consul) pen.Paint(C(0x3E9E90)).Dome(new Vector3(0f, t.tall + 0.6f, 0f), new Vector3(t.wide * 0.45f, t.wide * 0.36f, t.wide * 0.45f), 0f, 1f, 12, 4);
            }
            if (t.tall <= tall * 0.45f) return;
            pen.Paint(k.slab).Tube(new Vector3(0f, t.tall - 1f, 0f), new Vector3(0f, t.tall * 1.22f + 9f, 0f), t.wide * 0.10f, 0.12f, 6).Shine(k.tip).Dome(new Vector3(0f, t.tall * 1.22f + 9.6f, 0f), Vector3.one * 1.1f, -1f, 1f, 8, 5);
        }

        /// <summary>What the Catharsis builds: blades of black stone that lean, with red in the cracks.</summary>
        void Spike(Pen pen, Tower t, Look k)
        {
            float h = t.tall * 0.8f, lean = (t.luck - 0.5f) * 0.24f;
            var up = new Vector3(lean, 1f, (t.luck * 7f % 1f - 0.5f) * 0.24f).normalized;
            Vector3 On(float y) => new Vector3(up.x * y, y - 1f, up.z * y);
            float r = t.wide * 0.5f;
            pen.Paint(Pen.Shade(k.wall, pen.Next(0.7f, 1.2f))).Tube(On(0f), On(h * 0.7f), r, r * 0.62f, 5, false).Tube(On(h * 0.7f), On(h), r * 0.62f, 0f, 5, false);
            for (int i = 0; i < 4; i++) { float y = h * pen.Next(0.06f, 0.62f), a = pen.Next() * 6.283f, q = Mathf.Lerp(r, r * 0.62f, y / (h * 0.7f)) * 0.86f; pen.Shine(k.windows[i % k.windows.Length]).Box(On(y) + new Vector3(Mathf.Cos(a) * q, 0f, Mathf.Sin(a) * q), new Vector3(0.9f, pen.Next(2f, 7f), 0.9f)); }
            for (int i = 0; i < 3; i++) { float a = i * 2.1f + t.luck * 6f; pen.Paint(Pen.Shade(k.wall, 0.8f)).Crystal(new Vector3(Mathf.Cos(a) * r * 0.9f, -0.5f, Mathf.Sin(a) * r * 0.9f), new Vector3(Mathf.Cos(a) * 0.4f, 1f, Mathf.Sin(a) * 0.4f), r * 0.24f, h * 0.22f); }
        }
        static void Lantern(Pen pen, Look k) => pen.Paint(k.slab).Tube(Vector3.zero, new Vector3(0f, 6.4f, 0f), 0.14f, 0.09f, 6).Shine(k.lamp).Box(0f, 6.6f, 0f, 0.9f, 0.4f, 0.9f);
        static void Stall(Pen pen, Look k)
        {
            // Its front is at +z here, towards the avenue
            pen.Paint(k.stone).Box(0f, 0.55f, 0f, 3.4f, 1.1f, 1.1f).Paint(k.slab).Box(0f, 1.14f, 0f, 3.6f, 0.08f, 1.3f);
            foreach (float s in new[] { -1f, 1f }) pen.Paint(k.trim).Tube(new Vector3(s * 1.7f, 0f, -0.9f), new Vector3(s * 1.7f, 3f, -0.9f), 0.06f, 0.06f, 6).Tube(new Vector3(s * 1.7f, 0f, 0.6f), new Vector3(s * 1.7f, 2.6f, 0.6f), 0.06f, 0.06f, 6);
            for (int i = 0; i < 6; i++) { float x = -1.8f + i * 0.72f; pen.Paint(i % 2 == 0 ? k.trim : k.accent).Block(new Vector3(x - 0.36f, 2.94f, -1.2f), new Vector3(x - 0.36f, 2.44f, 1.1f), new Vector3(x + 0.36f, 2.44f, 1.1f), new Vector3(x + 0.36f, 2.94f, -1.2f), new Vector3(x - 0.36f, 3f, -1.2f), new Vector3(x - 0.36f, 2.5f, 1.1f), new Vector3(x + 0.36f, 2.5f, 1.1f), new Vector3(x + 0.36f, 3f, -1.2f)); }
            for (int i = 0; i < 7; i++) pen.Paint(Color.HSVToRGB(pen.Next(), 0.55f, pen.Next(0.5f, 0.9f))).Box(-1.4f + i * 0.46f, 1.3f, pen.Next(-0.3f, 0.3f), 0.3f, pen.Next(0.16f, 0.42f), 0.3f);
            pen.Shine(k.lamp).Dome(new Vector3(0f, 2.3f, 0.2f), Vector3.one * 0.16f, -1f, 1f, 8, 5);
        }

        /// <summary>The Imperial Palace: a stepped hill edged with gold, four minarets, the great spire, and the Boulevard of Emperors before it.</summary>
        void Palace(Pen pen, Look k)
        {
            float y = 0f, w = 140f;
            for (int i = 0; i < 6; i++)
            {
                float h = 15f - i;
                pen.Paint(Pen.Shade(k.wall, 0.92f + 0.05f * i)).Box(0f, y + h * 0.5f, 0f, w, h, w).Paint(k.trim).Box(0f, y + h, 0f, w + 1.2f, 0.9f, w + 1.2f);
                Windows(pen, w, w, y + 2f, y + h, k, 0f); Windows(pen, w, w, y + 2f, y + h, k, 0f);
                y += h; w -= 20f;
            }
            foreach (float a in new[] { -1f, 1f }) foreach (float b in new[] { -1f, 1f }) pen.Paint(k.wall).Tube(new Vector3(a * 64f, 0f, b * 64f), new Vector3(a * 64f, 150f, b * 64f), 4.4f, 3.4f, 12, false).Paint(k.trim).Tube(new Vector3(a * 64f, 150f, b * 64f), new Vector3(a * 64f, 172f, b * 64f), 5f, 0f, 12).Shine(k.tip).Dome(new Vector3(a * 64f, 174f, b * 64f), Vector3.one * 2f, -1f, 1f, 10, 6);
            for (int i = 0; i < 6; i++)
            {
                float u = 1f - i / 6f, h = spire / 6f, r = 30f * u + 5f, y0 = y + h * i;
                pen.Paint(Pen.Shade(k.wall, i % 2 == 0 ? 1.1f : 0.9f)).Tube(new Vector3(0f, y0, 0f), new Vector3(0f, y0 + h, 0f), r, r * 0.82f, 16, false).Paint(k.trim).Tube(new Vector3(0f, y0 + h - 1f, 0f), new Vector3(0f, y0 + h + 1f, 0f), r * 0.95f, r * 0.95f, 16);
                for (int c = 0; c < 26; c++) { float a = pen.Next() * 6.283f, yy = y0 + pen.Next(4f, h - 4f), q = Mathf.Lerp(r, r * 0.82f, (yy - y0) / h); pen.Shine(k.windows[c % 4]).Box(new Vector3(Mathf.Cos(a) * q, yy, Mathf.Sin(a) * q), new Vector3(1.6f, 3.4f, 1.6f)); }
            }
            pen.Paint(k.trim).Tube(new Vector3(0f, y + spire, 0f), new Vector3(0f, y + spire * 1.22f, 0f), 9f, 0f, 10).Shine(C(0xFFD68C)).Dome(new Vector3(0f, y + spire * 1.24f, 0f), Vector3.one * 7f, -1f, 1f, 16, 9);
            // The crest, two rings that cross
            for (int i = 0; i < 48; i++) { float a = i / 48f * 6.2832f, b = (i + 1) / 48f * 6.2832f, cy = y + spire * 0.62f; pen.Shine(k.trim).Tube(new Vector3(Mathf.Cos(a) * 34f, cy + Mathf.Sin(a) * 34f, 0f), new Vector3(Mathf.Cos(b) * 34f, cy + Mathf.Sin(b) * 34f, 0f), 0.8f, 0.8f, 5, false).Shine(k.accent).Tube(new Vector3(Mathf.Cos(a) * 28f, cy, Mathf.Sin(a) * 28f), new Vector3(Mathf.Cos(b) * 28f, cy, Mathf.Sin(b) * 28f), 0.6f, 0.6f, 5, false); }
            // The gate, where the Emperor receives: two pylons, doors of dark metal with light between them, the crest over it, and a carpet down to the water
            pen.At(new Vector3(0f, Drop(0f, 72f), 0f));
            foreach (float s in new[] { -1f, 1f })
            {
                pen.Paint(k.wall).Box(new Vector3(s * 9.4f, 10.6f, 72.4f), new Vector3(5f, 22f, 5f), 0.8f).Paint(k.trim).Box(new Vector3(s * 9.4f, 0.7f, 72.4f), new Vector3(5.6f, 1.6f, 5.6f)).Box(new Vector3(s * 9.4f, 21.8f, 72.4f), new Vector3(4.8f, 0.8f, 4.8f)).Tube(new Vector3(s * 9.4f, 22.2f, 72.4f), new Vector3(s * 9.4f, 26f, 72.4f), 1.5f, 0f, 4).Shine(k.tip).Dome(new Vector3(s * 9.4f, 26.4f, 72.4f), Vector3.one * 0.5f, -1f, 1f, 9, 5);
                // A banner on each
                pen.Paint(C(0x4A1E78)).Box(new Vector3(s * 9.4f, 11f, 75.1f), new Vector3(2.6f, 12f, 0.12f)).Paint(k.trim).Box(new Vector3(s * 9.4f, 17.1f, 75.1f), new Vector3(3f, 0.3f, 0.3f)).Box(new Vector3(s * 9.4f, 5f, 75.1f), new Vector3(2.7f, 0.25f, 0.18f)).Tube(new Vector3(s * 9.4f, 11f, 75.2f), new Vector3(s * 9.4f, 12.4f, 75.2f), 0f, 0.7f, 4).Tube(new Vector3(s * 9.4f, 12.4f, 75.2f), new Vector3(s * 9.4f, 13.8f, 75.2f), 0.7f, 0f, 4);
                pen.Paint(k.slab).Box(new Vector3(s * 2.9f, 6.2f, 70.9f), new Vector3(5.6f, 12.4f, 0.8f)).Paint(k.trim);
                for (int i = 0; i < 4; i++) pen.Box(new Vector3(s * 2.9f, 1.7f + 3f * i, 71.35f), new Vector3(4.6f, 0.22f, 0.14f));
                pen.Tube(new Vector3(s * 0.7f, 4.4f, 71.5f), new Vector3(s * 0.7f, 6.4f, 71.5f), 0.12f, 0.12f, 8);
                // Fires
                pen.Paint(k.trim).Tube(new Vector3(s * 6.6f, 0f, 80f), new Vector3(s * 6.6f, 2.6f, 80f), 0.3f, 0.7f, 10, false).Shine(Pen.Shade(C(0xFF7A20), 0.7f)).Dome(new Vector3(s * 6.6f, 2.7f, 80f), new Vector3(0.6f, 0.95f, 0.6f), -0.2f, 1f, 9, 5);
            }
            pen.Shine(Pen.Shade(C(0xE08A2C), 0.6f)).Box(new Vector3(0f, 6.2f, 71.32f), new Vector3(0.08f, 12.2f, 0.1f)).Paint(k.wall).Box(new Vector3(0f, 14.6f, 72f), new Vector3(15f, 4f, 3.4f)).Paint(k.trim).Box(new Vector3(0f, 12.5f, 72f), new Vector3(14.6f, 0.4f, 3.7f)).Box(new Vector3(0f, 16.8f, 72f), new Vector3(15.4f, 0.5f, 3.8f));
            for (int i = 0; i < 28; i++) { float a = i / 28f * 6.2832f, b = (i + 1) / 28f * 6.2832f; pen.Shine(k.trim).Tube(new Vector3(Mathf.Cos(a) * 2.7f, 20.2f + Mathf.Sin(a) * 2.7f, 72f), new Vector3(Mathf.Cos(b) * 2.7f, 20.2f + Mathf.Sin(b) * 2.7f, 72f), 0.14f, 0.14f, 5, false).Shine(k.accent).Tube(new Vector3(Mathf.Cos(a) * 2.2f, 20.2f, 72f + Mathf.Sin(a) * 2.2f), new Vector3(Mathf.Cos(b) * 2.2f, 20.2f, 72f + Mathf.Sin(b) * 2.2f), 0.11f, 0.11f, 5, false); }
            pen.At(Vector3.zero);
            for (float z = 71f; z < 87f; z += 4f) { pen.Paint(C(0x4A1E78)); Strip(pen, 0f, 4.6f, 0f, 0.09f, z, z + 4f); pen.Paint(k.trim); foreach (float s in new[] { -1f, 1f }) Strip(pen, s * 2.4f, 0.22f, 0f, 0.11f, z, z + 4f); }
            // Water down the middle of the Boulevard, emperors and fires on both sides of it
            for (float z = plaza + 10f; z < reach - 14f; z += 8f) { pen.Paint(C(0x2A6AA8)); Strip(pen, 0f, 8.2f, 0f, 0.2f, z, z + 8f); pen.Paint(k.trim); Strip(pen, 4.4f, 0.7f, 0f, 0.55f, z, z + 8f); Strip(pen, -4.4f, 0.7f, 0f, 0.55f, z, z + 8f); }
            for (float z = plaza + 22f; z < reach - 10f; z += 32f) foreach (float s in new[] { -1f, 1f })
            {
                var f = new Vector3(s * 10f, Drop(0f, z), z);
                pen.Paint(k.stone).Box(f + new Vector3(0f, 2f, 0f), new Vector3(3f, 4f, 3f), 0.9f).Paint(k.trim).Tube(f + new Vector3(0f, 4f, 0f), f + new Vector3(0f, 8f, 0f), 1.1f, 0.5f, 9).Box(f + new Vector3(0f, 7.4f, 0f), new Vector3(2.2f, 0.7f, 0.9f)).Dome(f + new Vector3(0f, 9f, 0f), Vector3.one * 0.7f, -1f, 1f, 10, 6).Tube(f + new Vector3(s * -1.2f, 4f, 0.6f), f + new Vector3(s * -1.2f, 11f, 0.6f), 0.08f, 0.08f, 5);
                var b = new Vector3(s * 13.5f, Drop(0f, z + 16f), z + 16f);
                pen.Paint(k.trim).Tube(b, b + new Vector3(0f, 2.8f, 0f), 0.4f, 0.8f, 9, false).Shine(C(0xFFA040)).Dome(b + new Vector3(0f, 2.9f, 0f), new Vector3(0.7f, 1f, 0.7f), -0.2f, 1f, 9, 5);
            }
            Gate_(pen, k, 72f, 9f, 60f);
        }

        void Gate_(Pen pen, Look k, float high, float thick, float at)
        {
            float z = reach - 2f, y = Drop(0f, z), a = avenue * 0.5f + 6f;
            foreach (float s in new[] { -1f, 1f }) pen.Paint(k.wall).Box(new Vector3(s * a, y + high * 0.5f, z), new Vector3(high * 0.2f, high, high * 0.2f), 0.66f).Paint(k.trim).Tube(new Vector3(s * a, y + high, z), new Vector3(s * a, y + high * 1.24f, z), high * 0.08f, 0f, 4).Shine(k.tip).Dome(new Vector3(s * a, y + high * 1.27f, z), Vector3.one * high * 0.02f, -1f, 1f, 9, 5);
            pen.Paint(Pen.Shade(k.wall, 0.9f)).Box(new Vector3(0f, y + at, z), new Vector3(avenue + 14f, thick, thick)).Paint(k.trim).Box(new Vector3(0f, y + at - thick * 0.55f, z), new Vector3(avenue + 15f, thick * 0.12f, thick * 1.1f)).Box(new Vector3(0f, y + at + thick * 0.55f, z), new Vector3(avenue + 15f, thick * 0.12f, thick * 1.1f));
            var had = pen.Frame;
            pen.Within(new Vector3(0f, y + at, z + thick * 0.5f + 0.1f), 180f).Shine(k.lamp).Write(name, Vector3.zero, Mathf.Min(thick * 0.62f, (avenue + 8f) / name.Length * 1.05f));
            pen.Frame = had;
        }

        /// <summary>The Carax Bastion: a tower of five floors with light in its slits, on a stepped hill of green stone, and the Light Egg over it.</summary>
        void Bastion_(Pen pen, Look k, bool fallen)
        {
            pen.Paint(k.stone).Box(0f, 0.4f, 0f, 62f, 0.8f, 62f).Box(0f, 1.1f, 0f, 52f, 0.8f, 52f).Paint(k.trim).Box(0f, 1.52f, 0f, 52.6f, 0.2f, 52.6f);
            Keep_(pen, k, fallen);
            for (int i = 0; i < 12; i++) { float t = i / 12f * 6.2832f + 0.26f; if (Mathf.Sin(t) > 0.9f) continue; var f = new Vector3(Mathf.Cos(t) * (plaza - 3f), 0f, Mathf.Sin(t) * (plaza - 3f)); pen.Paint(k.stone).Box(f + new Vector3(0f, 8f, 0f), new Vector3(2.6f, 16f, 2.6f), 0.6f).Paint(k.trim).Tube(f + new Vector3(0f, 16f, 0f), f + new Vector3(0f, 19f, 0f), 1.1f, 0f, 4); }
            Gate_(pen, k, 30f, 5f, 26f);
        }
        /// <summary>The same tower at the end of the avenue of the siege (CaraxTower.cs), in red and without its steps. Its door looks to where the pen's +z does.</summary>
        public static void Keep(Pen pen) { var m = Array.Find(All, c => c.id == "carax"); m.Keep_(pen, m.Of(true), true); }
        /// <summary>The door of it: so many metres north of the middle of the city, and how high its sill is.</summary>
        public const float KeepDoor = 20.6f, KeepSill = 1.4f;

        void Keep_(Pen pen, Look k, bool fallen)
        {
            Color stone = fallen ? C(0x1C1618) : C(0xD8D2BC), dark = fallen ? C(0x120E10) : C(0xA89E84), egg = fallen ? C(0xFF2A1C) : C(0xFFE08A);
            for (int i = 0; i < 5; i++)
            {
                float w = 40f - i * 2.2f, y = 1.6f + i * 14f;
                pen.Paint(i % 2 == 0 ? stone : dark).Box(0f, y + 7f, 0f, w, 14f, w, 0.965f).Paint(k.trim).Box(0f, y + 13.8f, 0f, w + 1.4f, 0.8f, w + 1.4f);
                for (int c = 0; c < 9; c++) for (int s = 0; s < 4; s++) { var o = Quaternion.Euler(0f, s * 90f, 0f) * new Vector3((c - 4f) * w / 10f, y + 7f, w * 0.5f - 0.1f); pen.Shine(k.windows[(c + i) % 4]).Box(o, s % 2 == 0 ? new Vector3(0.7f, 7f, 0.4f) : new Vector3(0.4f, 7f, 0.7f)); }
            }
            foreach (float a in new[] { -1f, 1f }) foreach (float b in new[] { -1f, 1f }) pen.Paint(dark).Tube(new Vector3(a * 20f, 0f, b * 20f), new Vector3(a * 18f, 84f, b * 18f), 4.6f, 3.2f, 8, false).Paint(k.trim).Tube(new Vector3(a * 18f, 84f, b * 18f), new Vector3(a * 18f, 100f, b * 18f), 4f, 0f, 8);
            pen.Paint(k.trim).Tube(new Vector3(0f, 71f, 0f), new Vector3(0f, spire - 20f, 0f), 5f, 2f, 8).Shine(egg).Dome(new Vector3(0f, spire, 0f), new Vector3(9f, 12f, 9f), -1f, 1f, 20, 12);
            pen.Paint(C(0x2A2620)).Box(0f, 5.4f, 20.2f, 7f, 8f, 0.8f).Shine(egg).Box(0f, 9.8f, 20.5f, 8f, 0.4f, 0.5f).Box(4f, 5.4f, 20.5f, 0.4f, 8.6f, 0.5f).Box(-4f, 5.4f, 20.5f, 0.4f, 8.6f, 0.5f);
        }

        /// <summary>The Senate: a rotunda in a ring of columns under a dome, with the old crown of the kings of Timpur on top, where nobody can put it on.</summary>
        void Senate(Pen pen, Look k)
        {
            Color ivory = C(0xE8ECFF);
            for (int i = 0; i < 3; i++) pen.Paint(Pen.Shade(ivory, 0.8f + 0.06f * i)).Tube(new Vector3(0f, i * 0.5f, 0f), new Vector3(0f, i * 0.5f + 0.5f, 0f), 34f - i * 1.6f, 34f - i * 1.6f, 48);
            pen.Paint(k.stone).Tube(new Vector3(0f, 1f, 0f), new Vector3(0f, 19f, 0f), 26f, 24f, 36, false);
            for (int i = 0; i < 20; i++) { float a = i / 20f * 6.2832f; var f = new Vector3(Mathf.Cos(a) * 28f, 1.4f, Mathf.Sin(a) * 28f); pen.Paint(ivory).Tube(f, f + new Vector3(0f, 19f, 0f), 1.2f, 1f, 12, false).Shine(k.windows[i % 4]).Box(new Vector3(Mathf.Cos(a + 0.157f) * 25f, 10f, Mathf.Sin(a + 0.157f) * 25f), new Vector3(1.4f, 9f, 1.4f)); }
            pen.Paint(k.trim).Tube(new Vector3(0f, 20.2f, 0f), new Vector3(0f, 21.8f, 0f), 29.4f, 29.4f, 48).Paint(C(0x4CB8A6)).Dome(new Vector3(0f, 21.6f, 0f), new Vector3(25f, 19f, 25f), 0f, 1f, 40, 10);
            for (int i = 0; i < 12; i++) { float a = i / 12f * 6.2832f; Vector3 On(float q) => new Vector3(Mathf.Cos(a) * 25.2f * Mathf.Cos(q), 21.6f + 19.2f * Mathf.Sin(q), Mathf.Sin(a) * 25.2f * Mathf.Cos(q)); for (int q = 0; q < 6; q++) pen.Paint(k.trim).Tube(On(q * 0.24f), On((q + 1) * 0.24f), 0.3f, 0.3f, 5, false); }
            pen.Paint(k.trim).Tube(new Vector3(0f, 40f, 0f), new Vector3(0f, 42.4f, 0f), 7.6f, 7.6f, 30, false).Tube(new Vector3(0f, 42.4f, 0f), new Vector3(0f, 40f, 0f), 6.8f, 6.8f, 30, false);
            for (int i = 0; i < 9; i++) { float a = i / 9f * 6.2832f; var f = new Vector3(Mathf.Cos(a) * 7.2f, 42.2f, Mathf.Sin(a) * 7.2f); pen.Paint(k.trim).Tube(f, f + new Vector3(0f, 5f, 0f), 1f, 0f, 6).Shine(i % 3 == 0 ? C(0xD0343A) : k.accent).Dome(f + new Vector3(0f, 0.2f, 0f), Vector3.one * 0.6f, -1f, 1f, 8, 5); }
            pen.Shine(C(0xFF5A5A)).Dome(new Vector3(0f, 46f, 0f), Vector3.one * 1.6f, -1f, 1f, 14, 8).Paint(k.trim).Tube(new Vector3(0f, 41f, 0f), new Vector3(0f, 41f + spire, 0f), 2.6f, 0.1f, 10);
            pen.Paint(C(0x20244A)).Box(0f, 5.6f, 25.4f, 6f, 9f, 1.4f).Shine(k.accent).Box(0f, 10.4f, 26.2f, 6.8f, 0.4f, 0.4f);
            for (int i = 0; i < 8; i++) { float a = i / 8f * 6.2832f + 0.39f; var f = new Vector3(Mathf.Cos(a) * (plaza - 6f), 0f, Mathf.Sin(a) * (plaza - 6f)); pen.Paint(k.trim).Tube(f, f + new Vector3(0f, 12f, 0f), 0.2f, 0.16f, 6).Paint(C(0x16305A)).Box(f + new Vector3(0f, 8.6f, 0f), new Vector3(2.4f, 5f, 0.12f)).Paint(k.accent).Box(f + new Vector3(0f, 8.8f, 0f), new Vector3(1f, 2.4f, 0.16f)); }
            // A colonnade as a gate
            float z = reach - 2f, y = Drop(0f, z);
            for (int i = -3; i <= 3; i++) if (i != 0) pen.Paint(ivory).Tube(new Vector3(i * (avenue / 6f + 2f), y, z), new Vector3(i * (avenue / 6f + 2f), y + 22f, z), 1.6f, 1.3f, 12, false);
            pen.Paint(k.stone).Box(0f, y + 23.2f, z, avenue + 20f, 2.6f, 5f).Paint(k.trim).Box(0f, y + 24.7f, z, avenue + 21f, 0.4f, 5.6f);
            var had = pen.Frame;
            pen.Within(new Vector3(0f, y + 23.2f, z + 2.6f), 180f).Shine(k.accent).Write(name, Vector3.zero, 1.9f);
            pen.Frame = had;
        }

        /// <summary>Where the red fleet moors: a needle of black glass with a ring of thorns round it, and ships that hang from chains.</summary>
        void Needle(Pen pen, Look k)
        {
            for (int i = 0; i < 9; i++) { float a = i / 9f * 6.2832f, r = 15f; var f = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r); pen.Paint(Pen.Shade(k.wall, 0.8f + 0.4f * (i % 2))).Crystal(f, new Vector3(-Mathf.Cos(a) * 0.16f, 1f, -Mathf.Sin(a) * 0.16f), 3.4f, 46f + 12f * (i % 3)); }
            pen.Paint(C(0x0E070A)).Tube(new Vector3(0f, 0f, 0f), new Vector3(0f, spire * 0.72f, 0f), 9f, 4f, 7, false).Tube(new Vector3(0f, spire * 0.72f, 0f), new Vector3(0f, spire, 0f), 4f, 0f, 7, false);
            for (int i = 0; i < 26; i++) { float y = 6f + i * spire * 0.026f, a = i * 0.9f, r = Mathf.Lerp(9f, 4f, y / (spire * 0.72f)); pen.Shine(k.accent).Box(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), new Vector3(1f, 3f, 1f)); }
            pen.Shine(k.tip).Dome(new Vector3(0f, spire + 2f, 0f), Vector3.one * 2.4f, -1f, 1f, 14, 8);
            foreach (float s in new[] { -1f, 1f })
                for (int i = 0; i < 2; i++)
                {
                    float x = s * (34f + 16f * i), y = 84f + 26f * i, z = -20f + 52f * i;
                    pen.Paint(k.slab).Tube(new Vector3(s * 5f, spire * 0.66f + 8f * i, 0f), new Vector3(x, y + 4f, z), 0.4f, 0.4f, 5, false);
                    Fort.Ship(pen, new Vector3(x, y, z), s * 90f + 20f * i, 1.7f + 0.4f * i);
                }
            Gate_(pen, k, 34f, 4.6f, 22f);
        }
    }
}
