using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The shape of a world as a function: seas, plains, mountains, dunes and craters made up from noise, the same for everybody who lands
    /// there. From it come the picture that the world wears from far away and the ground somebody walks on, so both agree. It touches
    /// nothing of Unity's, so it can work on any thread. Directions are unit vectors from the middle of the world.
    /// </summary>
    public sealed class WorldRelief
    {
        public readonly StarWorld world;
        /// <summary>Metres: to its sea or its plains, and from there to its highest peaks.</summary>
        public readonly float radius, high;
        public readonly bool wet, air, gas;
        /// <summary>lush, ocean, arid, lava, toxic, frozen or barren, also for the worlds that have a story and were never sorted.</summary>
        public readonly string sort;
        /// <summary>Mars has a mountain that is no accident.</summary>
        readonly bool mons, basin, rim;
        /// <summary>A base that is fought in under the open sky.</summary>
        readonly Bastion base_;
        readonly Metropolis metro;
        /// <summary>And on Eris the Citadel stands on level ground.</summary>
        readonly bool court;
        /// <summary>The level ground of Karribassa is on this one.</summary>
        readonly bool capital;
        /// <summary>The Earth is not made up: HomeWorld.cs knows it.</summary>
        readonly bool home;
        readonly uint seed;
        readonly float level, craters, dunes, steps, peaks, hills;
        readonly Vector3 dune;

        public WorldRelief(StarWorld world, float radius)
        {
            this.world = world;
            this.radius = radius;
            home = world.id == "earth";
            // This much of it is done on the main thread
            if (home) HomeWorld.Wake();
            mons = world.id == "mars";
            basin = world.id == Caloris.World;
            rim = world.id == Tamez.World;
            court = world.id == "eris";
            capital = world.id == Karribassa.World;
            base_ = capital ? null : Bastion.On(world.id);
            metro = Metropolis.On(world.id);
            seed = unchecked((uint)world.seed * 2654435761u) | 1u;
            gas = world.kind == "gas";
            air = world.atmosphere.Length > 0 || gas;
            wet = world.sea.Length > 0 && !gas && world.kind != "ice";
            sort = Sort(world);
            high = Mathf.Clamp(radius * 0.030f, radius * 0.012f, 230f) + Mathf.Min(radius * 0.02f, 12f);
            level = wet ? Mathf.Clamp(-world.land * 1.5f, -0.10f, 0.24f) + (sort == "lava" ? 0.10f : -0.03f) : -0.12f;
            craters = air ? sort == "lava" ? 0.25f : 0f : 1f;
            dunes = sort == "arid" ? 1f : 0f;
            steps = sort switch { "arid" => 0.75f, "toxic" => 0.5f, "lush" => (seed >> 9) % 3 == 0 ? 0.45f : 0f, _ => 0f };
            peaks = sort switch { "ocean" => 0.55f, "barren" => 0.55f, "arid" => 0.70f, "lava" => 1.05f, _ => 0.95f };
            hills = sort switch { "frozen" => 0.7f, "arid" => 0.6f, _ => 1f };
            float a = (seed >> 5) % 628 * 0.01f;
            dune = new Vector3(Mathf.Cos(a), 0.35f, Mathf.Sin(a)).normalized;
        }

        static string Sort(StarWorld w)
        {
            if (w.sort.Length > 0) return w.sort;
            bool Is(params string[] words) => System.Array.Exists(words, q => w.type.Contains(q));
            if (w.seaGlow || Is("Volcanic", "Molten")) return "lava";
            if (Is("Frozen", "Icy", "Glacial")) return "frozen";
            if (Is("Ocean")) return "ocean";
            return w.kind switch { "earth" => "lush", "desert" => "arid", "venus" => "toxic", "ice" => "frozen", _ => "barren" };
        }

        // ------------------------------------------------------------ noise

        /// <summary>Smooth noise from about -1 to 1, one bump per unit.</summary>
        static float Noise(float x, float y, float z, uint seed)
        {
            int ix = (int)x, iy = (int)y, iz = (int)z;
            if (x < ix) ix--;
            if (y < iy) iy--;
            if (z < iz) iz--;
            float fx = x - ix, fy = y - iy, fz = z - iz;
            float u = fx * fx * fx * (fx * (fx * 6f - 15f) + 10f), v = fy * fy * fy * (fy * (fy * 6f - 15f) + 10f), w = fz * fz * fz * (fz * (fz * 6f - 15f) + 10f);
            unchecked
            {
                uint a = (uint)ix * 374761393u + seed, b = (uint)iy * 668265263u, c = (uint)iz * 2147483647u, A = a + 374761393u, B = b + 668265263u, C = c + 2147483647u;
                float p = Slope(a + b + c, fx, fy, fz), q = Slope(A + b + c, fx - 1f, fy, fz), r = Slope(a + B + c, fx, fy - 1f, fz), s = Slope(A + B + c, fx - 1f, fy - 1f, fz);
                float P = Slope(a + b + C, fx, fy, fz - 1f), Q = Slope(A + b + C, fx - 1f, fy, fz - 1f), R = Slope(a + B + C, fx, fy - 1f, fz - 1f), S = Slope(A + B + C, fx - 1f, fy - 1f, fz - 1f);
                p += (q - p) * u; r += (s - r) * u; P += (Q - P) * u; R += (S - R) * u;
                p += (r - p) * v; P += (R - P) * v;
                return p + (P - p) * w;
            }
        }

        static float Slope(uint h, float x, float y, float z)
        {
            unchecked { h = (h ^ (h >> 13)) * 1274126177u; h = (h ^ (h >> 15)) * 2246822519u; h ^= h >> 16; }
            h &= 15u;
            float u = h < 8u ? x : y, v = h < 4u ? y : h == 12u || h == 14u ? x : z;
            return ((h & 1u) == 0u ? u : -u) + ((h & 2u) == 0u ? v : -v);
        }

        static float Rough(Vector3 p, uint seed, int octaves)
        {
            float sum = 0f, much = 0.5f;
            for (int i = 0; i < octaves; i++) { sum += Noise(p.x, p.y, p.z, seed + (uint)i * 7919u) * much; p *= 2.03f; much *= 0.5f; }
            return sum;
        }

        /// <summary>Crests with valleys between them, 0 to 1. Each finer one sits on the shoulders of the one before.</summary>
        static float Crests(Vector3 p, uint seed, int octaves)
        {
            float sum = 0f, much = 0.5f, on = 1f;
            for (int i = 0; i < octaves; i++)
            {
                float n = 1f - Mathf.Abs(Noise(p.x, p.y, p.z, seed + (uint)i * 6151u)) * 1.35f;
                n = n < 0f ? 0f : n * n;
                sum += n * much * on;
                on = Mathf.Clamp01(n * 1.6f);
                p *= 2.07f; much *= 0.5f;
            }
            return sum;
        }

        /// <summary>Holes that something has knocked into it, with a rim around each.</summary>
        static float Holes(Vector3 p, uint seed)
        {
            int cx = Mathf.FloorToInt(p.x), cy = Mathf.FloorToInt(p.y), cz = Mathf.FloorToInt(p.z);
            float sum = 0f;
            for (int k = 0; k < 27; k++)
            {
                int x = cx + k % 3 - 1, y = cy + k / 3 % 3 - 1, z = cz + k / 9 - 1;
                uint h;
                unchecked { h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)z * 2147483647u + seed; h = (h ^ (h >> 13)) * 1274126177u; h = (h ^ (h >> 15)) * 2246822519u; h ^= h >> 16; }
                if ((h & 3u) == 0u) continue;
                float dx = x + 0.2f + 0.6f * ((h >> 2) & 255u) / 255f - p.x, dy = y + 0.2f + 0.6f * ((h >> 10) & 255u) / 255f - p.y, dz = z + 0.2f + 0.6f * ((h >> 18) & 255u) / 255f - p.z;
                float wide = 0.22f + 0.42f * ((h >> 26) & 63u) / 63f, r = Mathf.Sqrt(dx * dx + dy * dy + dz * dz) / wide;
                if (r > 1.5f) continue;
                float bowl = r < 1f ? r * r * 1.25f - 1f : 0.25f * (1.5f - r) * (1.5f - r) * 4f;
                sum += bowl * wide;
            }
            return sum;
        }

        static float Step(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }

        // ------------------------------------------------------------ what it is like there

        /// <summary>Metres above the sea, or above the plains of a world that has none.</summary>
        /// <param name="finest">Waves shorter than this, in metres, are left out. 0 for all of them.</param>
        public float Height(Vector3 p, float finest = 0f)
        {
            int All(float first, int most)
            {
                if (finest <= 0f) return most;
                int n = 1;
                for (float wave = radius / first; n < most && wave > finest * 2f; wave *= 0.49f) n++;
                return n;
            }
            if (home) return Real(p, finest);
            var warp = new Vector3(Noise(p.x * 1.3f, p.y * 1.3f, p.z * 1.3f, seed + 11u), Noise(p.x * 1.3f + 5f, p.y * 1.3f, p.z * 1.3f, seed + 12u), Noise(p.x * 1.3f, p.y * 1.3f + 5f, p.z * 1.3f, seed + 13u));
            var q = p + warp * 0.22f;
            float land = Rough(q * 1.75f, seed + 100u, All(1.75f, 6)) - level;
            float h = land > 0f ? land * 0.55f : land * 0.95f;
            if (!wet) h = land * 0.42f;
            float range = Step(-0.02f, 0.30f, Rough(q * 2.6f, seed + 200u, 3) + land * 0.35f);
            if (range > 0.001f)
            {
                float m = Crests(q * 5.5f, seed + 300u, All(5.5f, 8)) * range * peaks;
                if (steps > 0f)
                {
                    // Tables with steep sides
                    float k = m * 7f, whole = Mathf.Floor(k), rest = k - whole;
                    m = Mathf.Lerp(m, (whole + Step(0.45f, 0.95f, rest)) / 7f, steps);
                }
                h += wet ? m * Step(-0.03f, 0.08f, land) : m;
            }
            float flat = 1f - range;
            h += Rough(p * (radius / 420f), seed + 400u, All(radius / 420f, 3)) * (0.045f + 0.06f * range) * hills;
            if (dunes > 0f)
            {
                float bend = Noise(p.x * radius / 700f, p.y * radius / 700f, p.z * radius / 700f, seed + 500u);
                float s = Mathf.Sin((p.x * dune.x + p.y * dune.y + p.z * dune.z) * radius / 26f + bend * 7f);
                float crest = 1f - Mathf.Abs(s);
                h += crest * crest * (0.6f + 0.4f * bend) * flat * flat * 11f / high;
            }
            if (craters > 0f)
            {
                h += Holes(p * 3.4f, seed + 600u) * 0.55f * craters;
                h += Holes(p * 9.7f, seed + 700u) * 0.22f * craters;
                if (finest < 60f) h += Holes(p * (radius / 95f), seed + 800u) * (15f / high) * craters;
            }
            float metres = h * high;
            if (finest < 40f)
            {
                // What one stumbles over
                float near = Rough(p * (radius / 46f), seed + 900u, All(radius / 46f, 4));
                metres += near * (1.7f + 2.6f * range) * (wet ? Step(-2f, 6f, metres) : 1f);
            }
            if (base_ != null) metres = base_.Raise(p, metres);
            if (basin) metres = Caloris.Raise(p, metres);
            if (rim) metres = Tamez.Raise(p, metres);
            if (metro != null) metres = metro.Raise(p, metres);
            return mons ? Olympus.Raise(p, metres) : court ? Erisconos.Raise(p, metres) : capital ? Siege.Raise(p, Karribassa.Raise(p, metres)) : metres;
        }

        float Real(Vector3 p, float finest)
        {
            float metres = HomeWorld.Height(p, finest * (float)(Terra.Radius / radius));
            if (finest < 40f) metres += Rough(p * (radius / 46f), seed + 900u, 3) * 1.9f * Step(-2f, 8f, metres);
            return Mathf.Min(metres, high * 1.4f);
        }

        /// <summary>0 dry to 1 wet: where things grow.</summary>
        public float Moist(Vector3 p) => home ? HomeWorld.Green(p) : Mathf.Clamp01(0.5f + Rough(p * 3.7f + new Vector3(3f, 1f, 2f), seed + 1000u, 4) * 1.25f);

        /// <summary>Which way the ground looks there.</summary>
        public Vector3 Normal(Vector3 p, float across = 3f)
        {
            var a = Vector3.Cross(p, Mathf.Abs(p.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            var b = Vector3.Cross(a, p);
            float e = across / radius, h = Height(p), ha = Height((p + a * e).normalized), hb = Height((p + b * e).normalized);
            return (p - a * ((ha - h) / across) - b * ((hb - h) / across)).normalized;
        }

        public bool Drowned(Vector3 p) => wet && Height(p) < 0.4f;

        // ------------------------------------------------------------ the picture

        public class Picture { public int wide, tall; public ushort[] halves; }

        /// <summary>Height as a part of the highest, moisture, and the slope to the east and to the north, for every place. Takes a while.</summary>
        public Picture Paint(int wide, System.Threading.CancellationToken stop = default)
        {
            int tall = wide / 2;
            var heights = new float[wide * tall];
            var picture = new Picture { wide = wide, tall = tall, halves = new ushort[wide * tall * 4] };
            float texel = 2f * Mathf.PI * radius / wide;
            Vector3 At(int x, int y)
            {
                float up = ((y + 0.5f) / tall - 0.5f) * Mathf.PI, round = ((x + 0.5f) / wide - 0.5f) * Mathf.PI * 2f, c = Mathf.Cos(up);
                return new Vector3(c * Mathf.Cos(round), Mathf.Sin(up), c * Mathf.Sin(round));
            }
            Quietly.Rows(tall, stop, y => { for (int x = 0; x < wide; x++) heights[y * wide + x] = Height(At(x, y), texel * 0.8f); });
            Quietly.Rows(tall, stop, y =>
            {
                float c = Mathf.Max(0.02f, Mathf.Cos(((y + 0.5f) / tall - 0.5f) * Mathf.PI));
                for (int x = 0; x < wide; x++)
                {
                    float h = heights[y * wide + x], e = heights[y * wide + (x + 1) % wide], w = heights[y * wide + (x + wide - 1) % wide], n = heights[Mathf.Min(y + 1, tall - 1) * wide + x], s = heights[Mathf.Max(y - 1, 0) * wide + x];
                    int i = (y * wide + x) * 4;
                    picture.halves[i] = (ushort)math.f32tof16(h / high);
                    picture.halves[i + 1] = (ushort)math.f32tof16(Moist(At(x, y)));
                    picture.halves[i + 2] = (ushort)math.f32tof16(Mathf.Clamp((e - w) / (2f * texel * c), -3f, 3f));
                    picture.halves[i + 3] = (ushort)math.f32tof16(Mathf.Clamp((n - s) / (2f * texel), -3f, 3f));
                }
            });
            return picture;
        }

        public static Texture2D Shown(Picture p, string name)
        {
            var t = new Texture2D(p.wide, p.tall, TextureFormat.RGBAHalf, true, true) { name = name, wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 2 };
            t.SetPixelData(p.halves, 0);
            t.Apply(true, true);
            return t;
        }
    }
}
