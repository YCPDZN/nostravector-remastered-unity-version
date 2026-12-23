using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Nostravector
{
    /// <summary>One square of one of the six faces of a cube that is blown up into the planet. Level 0 is a whole face; every level halves it.</summary>
    public readonly struct Tile : System.IEquatable<Tile>
    {
        public readonly int face, level, x, y;
        public Tile(int face, int level, int x, int y) { this.face = face; this.level = level; this.x = x; this.y = y; }

        public Tile Child(int i) => new Tile(face, level + 1, x * 2 + (i & 1), y * 2 + (i >> 1));
        /// <summary>About how many metres along one side.</summary>
        public double Size => Terra.Radius * math.PI_DBL * 0.5 / (1 << level);

        static void Axes(int face, out double3 n, out double3 a, out double3 b)
        {
            n = default;
            n[face >> 1] = (face & 1) == 0 ? 1.0 : -1.0;
            a = new double3(n.y, n.z, n.x);
            b = math.cross(a, n);
        }

        /// <summary>u and v run from 0 to 1 over the tile. The tangent keeps squares about the same size everywhere.</summary>
        public double3 Direction(double u, double v)
        {
            Axes(face, out var n, out var a, out var b);
            double span = 2.0 / (1 << level);
            return math.normalize(n + a * math.tan(((x + u) * span - 1.0) * (math.PI_DBL * 0.25)) + b * math.tan(((y + v) * span - 1.0) * (math.PI_DBL * 0.25)));
        }

        /// <summary>The tile of a level that holds a direction.</summary>
        public static Tile Holding(double3 d, int level)
        {
            double3 s = math.abs(d);
            int axis = s.x >= s.y && s.x >= s.z ? 0 : s.y >= s.z ? 1 : 2, face = axis * 2 + (d[axis] < 0.0 ? 1 : 0), n = 1 << level;
            Axes(face, out var f, out var a, out var b);
            double along = math.dot(d, f);
            int Cell(double q) => math.clamp((int)math.floor((math.atan(q / along) / (math.PI_DBL * 0.25) + 1.0) * 0.5 * n), 0, n - 1);
            return new Tile(face, level, Cell(math.dot(d, a)), Cell(math.dot(d, b)));
        }

        public bool Equals(Tile o) => face == o.face && level == o.level && x == o.x && y == o.y;
        public override bool Equals(object o) => o is Tile t && Equals(t);
        public override int GetHashCode() => unchecked((((face * 31 + level) * 486187739) ^ x) * 16777619 ^ (y * 92821));
        public uint Seed => (uint)GetHashCode() * 2654435769u | 1u;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct GroundVertex
    {
        public float3 position, normal;
        /// <summary>Metres across the face (wrapped every 512), height above the sea, how green it is.</summary>
        public float4 across;
        /// <summary>Where it is on the map of the world, dryness, snow.</summary>
        public float4 climate;
    }

    /// <summary>Works out the shape of one tile, with a curtain hanging from its edges so no gap shows where sizes meet.</summary>
    [BurstCompile(FloatPrecision.High, FloatMode.Strict)]      // a hundredth of a millionth is a step on a ball this size
    public struct GroundJob : IJob
    {
        public const int Cells = 32, Side = Cells + 1, Points = Side * Side + Side * 4, Indices = Cells * Cells * 6 + Cells * 4 * 6;
        const int Wide = Side + 2;

        [ReadOnly] public Terra terra;
        public Tile tile;
        public double3 centre;
        public NativeArray<GroundVertex> points;
        /// <summary>Lowest and highest corner, then the lowest and highest ground.</summary>
        public NativeArray<float3> extent;

        public void Execute()
        {
            var place = new NativeArray<float3>(Wide * Wide, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            var soil = new NativeArray<Soil>(Wide * Wide, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            float spacing = (float)(tile.Size / Cells), curtain = spacing * 1.6f + 0.6f;
            for (int j = 0; j < Wide; j++)
                for (int i = 0; i < Wide; i++)
                {
                    double3 d = tile.Direction((i - 1.0) / Cells, (j - 1.0) / Cells);
                    var s = terra.At(d, spacing);
                    soil[j * Wide + i] = s;
                    place[j * Wide + i] = (float3)(d * (Terra.Radius + s.height) - centre);
                }

            double face = Terra.Radius * math.PI_DBL * 0.5;
            double2 start = new double2(tile.x, tile.y) * tile.Size;
            start -= math.floor(start / 512.0) * 512.0;
            double middle = Terra.Place(tile.Direction(0.5, 0.5)).longitude;
            float3 low = float.MaxValue, high = float.MinValue;
            float2 span = new float2(float.MaxValue, float.MinValue);
            for (int j = 0; j < Side; j++)
                for (int i = 0; i < Side; i++)
                {
                    int k = (j + 1) * Wide + i + 1;
                    double3 d = tile.Direction((double)i / Cells, (double)j / Cells);
                    var (latitude, longitude) = Terra.Place(d);
                    longitude = middle + math.fmod(longitude - middle + 540.0, 360.0) - 180.0;    // no jump at the date line inside a tile
                    var s = soil[k];
                    points[j * Side + i] = new GroundVertex
                    {
                        position = place[k],
                        normal = math.normalize(math.cross(place[k + Wide] - place[k - Wide], place[k + 1] - place[k - 1])),
                        across = new float4((float2)(start + new double2(i, j) * tile.Size / Cells), s.height, s.green),
                        climate = new float4((float)(longitude / 360.0 + 0.5), (float)(latitude / 180.0 + 0.5), math.max(s.dry, s.sand), s.snow)
                    };
                    low = math.min(low, place[k]); high = math.max(high, place[k]);
                    span = new float2(math.min(span.x, s.height), math.max(span.y, s.height));
                }
            float3 down = (float3)(-math.normalize(centre)) * curtain;
            for (int e = 0; e < 4; e++)
                for (int i = 0; i < Side; i++)
                {
                    int from = e == 0 ? i : e == 1 ? i * Side + Cells : e == 2 ? Cells * Side + i : i * Side;
                    var p = points[from];
                    p.position += down;
                    points[Side * Side + e * Side + i] = p;
                }
            extent[0] = low - curtain; extent[1] = high + curtain; extent[2] = new float3(span, 0f);
        }

        /// <summary>The triangles are the same for every tile.</summary>
        public static ushort[] Triangles()
        {
            var t = new ushort[Indices];
            int n = 0;
            void Quad(int a, int b, int c, int d) { t[n++] = (ushort)a; t[n++] = (ushort)b; t[n++] = (ushort)c; t[n++] = (ushort)a; t[n++] = (ushort)c; t[n++] = (ushort)d; }
            for (int j = 0; j < Cells; j++)
                for (int i = 0; i < Cells; i++)
                {
                    int k = j * Side + i;
                    Quad(k, k + Side, k + Side + 1, k + 1);
                }
            int hem = Side * Side;
            for (int i = 0; i < Cells; i++)
            {
                Quad(hem + i, i, i + 1, hem + i + 1);
                int right = i * Side + Cells, top = Cells * Side + i, left = i * Side;
                Quad(right, right + Side, hem + Side + i + 1, hem + Side + i);
                Quad(top + 1, top, hem + Side * 2 + i, hem + Side * 2 + i + 1);
                Quad(left + Side, left, hem + Side * 3 + i, hem + Side * 3 + i + 1);
            }
            return t;
        }
    }

    public enum Plant { RockA, RockB, RockC, SnowRockA, SnowRockB, SnowRockC, Pine, SnowPine, Oak, Acacia, Palm, Cactus, Bush, Shrub, Grass, Count }

    public struct Rooted
    {
        /// <summary>From the middle of the cell, in the planet's own axes.</summary>
        public float3 position;
        public float turn, size;
        public int kind;
    }

    /// <summary>How high the ground is under one point of the scene. A job only because compiled code is far quicker; it is run on the spot.</summary>
    [BurstCompile(FloatPrecision.High, FloatMode.Strict)]
    public struct HeightJob : IJob
    {
        [ReadOnly] public Terra terra;
        public double3 up, east, north;
        public double x, z;
        [WriteOnly] public NativeArray<float> height;

        public void Execute()
        {
            double y = -(x * x + z * z) / (2.0 * Terra.Radius) + Terra.HomeLevel;
            for (int i = 0; i < 2; i++)
            {
                double3 p = up * (Terra.Radius + y) + east * x + north * z;
                double r = math.length(p);
                y += Terra.Radius + terra.At(p / r, 1f).height - r;
            }
            height[0] = (float)y;
        }
    }

    /// <summary>Measures the land on a square grid around a place, against its level.</summary>
    [BurstCompile(FloatPrecision.High, FloatMode.Strict)]
    public struct LandJob : IJob
    {
        [ReadOnly] public Terra terra;
        public double3 up, east, north;
        public float level, step;
        public int side;
        [WriteOnly] public NativeArray<float> heights;

        public void Execute()
        {
            for (int j = 0; j < side; j++)
                for (int i = 0; i < side; i++)
                {
                    double x = (i - (side - 1) * 0.5) * step, z = (j - (side - 1) * 0.5) * step;
                    heights[j * side + i] = (float)(terra.At(math.normalize(up * Terra.Radius + east * x + north * z), step).height - level - (x * x + z * z) / (2.0 * Terra.Radius));
                }
        }
    }

    /// <summary>Decides what stands on one cell: trees on large cells, stones and bushes on smaller ones, grass on the smallest.</summary>
    [BurstCompile(FloatPrecision.High, FloatMode.Strict)]
    public struct LifeJob : IJob
    {
        public const int Most = 420;

        [ReadOnly] public Terra terra;
        public Tile tile;
        public double3 centre;
        /// <summary>0 trees, 1 stones and bushes, 2 grass.</summary>
        public int layer;
        public NativeArray<Rooted> found;
        public NativeArray<int> count;

        public void Execute()
        {
            var random = new Random(tile.Seed);
            int side = layer == 0 ? 13 : layer == 1 ? 11 : 20, n = 0;
            for (int j = 0; j < side; j++)
                for (int i = 0; i < side; i++)
                {
                    float2 jitter = random.NextFloat2();
                    float chance = random.NextFloat(), pick = random.NextFloat(), turn = random.NextFloat(0f, 360f), size = random.NextFloat();
                    double3 d = tile.Direction((i + jitter.x) / side, (j + jitter.y) / side), m = d * Terra.Radius;
                    var s = terra.At(d, 1f);
                    if (s.height < 0.7f || n >= Most) continue;
                    double3 east = math.normalize(math.cross(new double3(0.0, 1.0, 1e-4), d)), north = math.cross(d, east);
                    float hx = terra.At(math.normalize(m + east * 1.5), 1f).height - s.height, hz = terra.At(math.normalize(m + north * 1.5), 1f).height - s.height;
                    float steep = math.length(new float2(hx, hz)) / 1.5f;
                    double home = math.length(d - Terra.Direction(Terra.HomeLatitude, Terra.HomeLongitude)) * Terra.Radius;
                    if (home < 34.0) continue;
                    var (latitude, longitude) = Terra.Place(d);
                    float far = math.abs((float)latitude);
                    int kind = -1;
                    float scale = 1f;
                    if (layer == 0)
                    {
                        if (steep > 0.75f) continue;
                        float grove = math.saturate(Terra.Noise(m / 210.0) * 1.3f + 0.35f), wet = s.green * (1f - s.dry);
                        float wood = wet * wet * 1.7f * grove * (1f - math.smoothstep(0.55f, 0.95f, s.snow)) * (1f - s.sand);
                        bool saguaro = s.dry > 0.45f && longitude > -122.0 && longitude < -96.0 && latitude > 18.0 && latitude < 38.0;
                        if (saguaro) { if (chance > 0.10f || s.sand > 0.6f) continue; kind = (int)Plant.Cactus; scale = 0.7f + size * 0.7f; }
                        else if (far < 27f && s.height < 9f && s.snow < 0.1f) { if (chance > 0.10f + 0.35f * s.green) continue; kind = (int)Plant.Palm; scale = 0.8f + size * 0.6f; }
                        else if (far < 27f && s.dry > 0.16f && s.dry < 0.72f) { if (chance > 0.10f * (1f - s.sand)) continue; kind = (int)Plant.Acacia; scale = 0.85f + size * 0.7f; }
                        else
                        {
                            if (chance > wood) continue;
                            float cold = math.smoothstep(38f, 56f, far) + math.smoothstep(140f, 260f, s.height) * 0.7f;
                            kind = pick < cold ? (int)(s.snow > 0.35f ? Plant.SnowPine : Plant.Pine) : far < 24f && pick > 0.8f ? (int)Plant.Palm : (int)Plant.Oak;
                            scale = (0.75f + size * 0.8f) * (far < 14f ? 1.45f : 1f);
                        }
                    }
                    else if (layer == 1)
                    {
                        float stony = 0.05f + math.smoothstep(0.25f, 0.8f, steep) * 0.35f + math.smoothstep(90f, 300f, s.height) * 0.14f - s.sand * 0.04f;
                        if (chance < stony)
                        {
                            kind = (int)(pick * 2.999f) + (s.snow > 0.5f ? 3 : 0);
                            scale = 0.22f + size * size * size * 2.1f;
                        }
                        else if (chance < stony + s.green * 0.55f * (1f - s.snow) + math.max(0f, 0.09f - math.abs(s.dry - 0.45f) * 0.3f) && steep < 0.8f) { kind = (int)Plant.Bush; scale = 0.6f + size * 0.9f; }
                        else if (s.snow > 0.05f && s.snow < 0.75f && chance < stony + 0.22f && far < 74f) { kind = (int)Plant.Shrub; scale = 0.7f + size * 0.8f; }
                    }
                    else
                    {
                        if (chance > s.green * 1.7f * (1f - math.smoothstep(0.15f, 0.5f, s.snow)) * (1f - s.sand) || steep > 0.8f || s.height < 2.2f) continue;
                        kind = (int)Plant.Grass;
                        scale = 0.7f + size * 0.7f;
                    }
                    if (kind < 0) continue;
                    found[n++] = new Rooted { position = (float3)(d * (Terra.Radius + s.height) - centre), turn = turn, size = scale, kind = kind };
                }
            count[0] = n;
        }
    }
}
