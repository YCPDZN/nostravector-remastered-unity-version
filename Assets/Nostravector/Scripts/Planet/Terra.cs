using System;
using System.IO;
using System.IO.Compression;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What the ground is like at one spot.</summary>
    public struct Soil
    {
        /// <summary>Metres above the sea.</summary>
        public float height;
        /// <summary>Each 0 to 1.</summary>
        public float green, dry, snow, sand;
    }

    /// <summary>
    /// The whole planet as a function: real continents, relief and climates from a small map, with hills, ridges, dunes, pack ice
    /// and pebbles made up from noise on top, down to a footstep. The same place always looks the same and nothing is stored.
    /// Directions are unit vectors from the centre: x to 90 E, y to the north pole, -z to 0 E. Works inside Burst jobs.
    /// </summary>
    public struct Terra
    {
        const int W = 2048, H = 1024;
        /// <summary>A world 1,000 km around.</summary>
        public const double Radius = 159154.943;
        public const double HomeLatitude = -77.85, HomeLongitude = 166.67;
        /// <summary>Height of the ice around the station, which is levelled for everybody who gathers there.</summary>
        public const float HomeLevel = 46f;

        [ReadOnly] NativeArray<short> relief;
        [ReadOnly] NativeArray<byte> green, dry, snow;
        /// <summary>What towns, rivers and hills do to the ground. The groups come first, so most of the planet is asked only a few numbers.</summary>
        [ReadOnly] NativeArray<Mould> moulds;
        [ReadOnly] NativeArray<MouldGroup> groups;
        double3 home;

        public static double3 Direction(double latitude, double longitude)
        {
            double a = math.radians(latitude), b = math.radians(longitude);
            return new double3(math.cos(a) * math.sin(b), math.sin(a), -math.cos(a) * math.cos(b));
        }

        public static (double latitude, double longitude) Place(double3 d) =>
            (math.degrees(math.asin(math.clamp(d.y, -1.0, 1.0))), math.degrees(math.atan2(d.x, -d.z)));

        public static Terra Load() => Of(Resources.Load<TextAsset>("Planet/Planet_Map").bytes);

        /// <summary>The same for whoever has read the file already. It may be done beside the game.</summary>
        public static Terra Of(byte[] map)
        {
            using var packed = new MemoryStream(map);
            using var open = new DeflateStream(packed, CompressionMode.Decompress);
            using var all = new MemoryStream();
            open.CopyTo(all);
            var bytes = all.ToArray();
            int n = W * H;
            if (BitConverter.ToInt32(bytes, 0) != W || bytes.Length != 8 + n * 5) throw new InvalidDataException("Planet_Map");
            var t = new Terra
            {
                relief = new NativeArray<short>(n, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
                green = new NativeArray<byte>(n, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
                dry = new NativeArray<byte>(n, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
                snow = new NativeArray<byte>(n, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
                home = Direction(HomeLatitude, HomeLongitude),
                moulds = new NativeArray<Mould>(0, Allocator.Persistent),
                groups = new NativeArray<MouldGroup>(0, Allocator.Persistent)
            };
            t.relief.Reinterpret<byte>(2).CopyFrom(new ArraySegment<byte>(bytes, 8, n * 2).ToArray());
            NativeArray<byte>.Copy(bytes, 8 + n * 2, t.green, 0, n);
            NativeArray<byte>.Copy(bytes, 8 + n * 3, t.dry, 0, n);
            NativeArray<byte>.Copy(bytes, 8 + n * 4, t.snow, 0, n);
            t.Shape();
            return t;
        }

        public void Dispose()
        {
            if (!relief.IsCreated) return;
            relief.Dispose(); green.Dispose(); dry.Dispose(); snow.Dispose(); moulds.Dispose(); groups.Dispose();
        }

        /// <summary>Once the land is known: how the places on it change it.</summary>
        void Shape()
        {
            var bare = this;
            var (shapes, places) = Sights.Moulds(d => bare.At(d, 1f).height);
            moulds.Dispose(); groups.Dispose();
            moulds = new NativeArray<Mould>(shapes, Allocator.Persistent);
            groups = new NativeArray<MouldGroup>(places, Allocator.Persistent);
        }

        // ------------------------------------------------------------ noise

        static uint Mix(int3 c)
        {
            uint h = unchecked((uint)c.x * 374761393u + (uint)c.y * 668265263u + (uint)c.z * 2147483647u + 1013904223u);
            h = unchecked((h ^ (h >> 13)) * 1274126177u);
            h = unchecked((h ^ (h >> 15)) * 2246822519u);
            return h ^ (h >> 16);
        }

        static float Slope(int3 cell, float3 p)
        {
            uint h = Mix(cell) & 15u;
            float u = h < 8u ? p.x : p.y, v = h < 4u ? p.y : h == 12u || h == 14u ? p.x : p.z;
            return ((h & 1u) == 0u ? u : -u) + ((h & 2u) == 0u ? v : -v);
        }

        /// <summary>Smooth noise from about -1 to 1, one bump per unit.</summary>
        public static float Noise(double3 p)
        {
            double3 cell = math.floor(p);
            int3 i = (int3)cell;
            float3 f = (float3)(p - cell), s = f * f * f * (f * (f * 6f - 15f) + 10f);
            float a = math.lerp(Slope(i, f), Slope(i + new int3(1, 0, 0), f - new float3(1, 0, 0)), s.x);
            float b = math.lerp(Slope(i + new int3(0, 1, 0), f - new float3(0, 1, 0)), Slope(i + new int3(1, 1, 0), f - new float3(1, 1, 0)), s.x);
            float c = math.lerp(Slope(i + new int3(0, 0, 1), f - new float3(0, 0, 1)), Slope(i + new int3(1, 0, 1), f - new float3(1, 0, 1)), s.x);
            float d = math.lerp(Slope(i + new int3(0, 1, 1), f - new float3(0, 1, 1)), Slope(i + new int3(1, 1, 1), f - new float3(1, 1, 1)), s.x);
            return math.lerp(math.lerp(a, b, s.y), math.lerp(c, d, s.y), s.z);
        }

        /// <summary>Bumps that are too fine for the triangles that would show them are left out.</summary>
        static float Shown(float wave, float spacing) => math.saturate(wave / spacing * 0.5f - 1f);

        static float Hills(double3 m, float wave, int octaves, float spacing)
        {
            float sum = 0f, size = 1f;
            for (int i = 0; i < octaves; i++)
            {
                float w = Shown(wave, spacing);
                if (w <= 0f) break;
                sum += Noise(m / wave + i * 37.7) * size * w;
                size *= 0.48f;
                wave *= 0.47f;
            }
            return sum;
        }

        /// <summary>Sharp crests with quiet valleys, 0 to about 1.</summary>
        static float Ridges(double3 m, float wave, int octaves, float spacing)
        {
            float sum = 0f, size = 0.55f, keep = 1f;
            for (int i = 0; i < octaves; i++)
            {
                float w = Shown(wave, spacing);
                if (w <= 0f) { sum += size * keep * 0.35f; break; }
                float n = 1f - math.abs(Noise(m / wave + i * 19.3) * 1.35f);
                n = math.max(n, 0f);
                n *= n;
                sum += n * size * keep * w;
                keep = math.saturate(n * 1.6f);
                size *= 0.5f;
                wave *= 0.46f;
            }
            return sum;
        }

        // ------------------------------------------------------------ the map

        static float4 Spline(float t)
        {
            float s = 1f - t, t2 = t * t, t3 = t2 * t;
            return new float4(s * s * s, 3f * t3 - 6f * t2 + 4f, -3f * t3 + 3f * t2 + 3f * t + 1f, t3) / 6f;
        }

        float Relief(double3 d)
        {
            double y = (0.5 - math.asin(math.clamp(d.y, -1.0, 1.0)) / math.PI_DBL) * H - 0.5, x = (math.atan2(d.x, -d.z) / (2.0 * math.PI_DBL) + 0.5) * W - 0.5;
            int ix = (int)math.floor(x), iy = (int)math.floor(y);
            float4 wx = Spline((float)(x - ix)), wy = Spline((float)(y - iy));
            float sum = 0f;
            for (int j = 0; j < 4; j++)
            {
                int row = math.clamp(iy + j - 1, 0, H - 1) * W;
                float line = 0f;
                for (int i = 0; i < 4; i++) line += relief[row + ((ix + i - 1 + W) & (W - 1))] * wx[i];
                sum += line * wy[j];
            }
            sum *= 1f / 20f;
            // All longitudes meet at the poles, so the map gives way to one height there.
            float polar = math.smoothstep(0.9981f, 0.99985f, (float)math.abs(d.y));
            return math.lerp(sum, d.y < 0.0 ? 461f : -120f, polar);
        }

        float3 Climate(double3 d)
        {
            double y = (0.5 - math.asin(math.clamp(d.y, -1.0, 1.0)) / math.PI_DBL) * H - 0.5, x = (math.atan2(d.x, -d.z) / (2.0 * math.PI_DBL) + 0.5) * W - 0.5;
            int ix = (int)math.floor(x), iy = (int)math.floor(y);
            float u = (float)(x - ix), v = (float)(y - iy);
            int a = math.clamp(iy, 0, H - 1) * W, b = math.clamp(iy + 1, 0, H - 1) * W, l = (ix + W) & (W - 1), r = (ix + 1 + W) & (W - 1);
            float3 At(ref Terra t, int k) => new float3(t.green[k], t.dry[k], t.snow[k]);
            return math.lerp(math.lerp(At(ref this, a + l), At(ref this, a + r), u), math.lerp(At(ref this, b + l), At(ref this, b + r), u), v) / 255f;
        }

        /// <summary>How green, how dry and how white the map says it is there, each 0 to 1.</summary>
        public float3 Weather(double3 d) => Climate(d);

        // ------------------------------------------------------------ the ground

        /// <param name="d">A unit vector.</param>
        /// <param name="spacing">Metres between the points that will show it; 1 for standing on it.</param>
        public Soil At(double3 d, float spacing)
        {
            double3 m = d * Radius;
            // Coasts and ranges are half a kilometre coarse in the map, so the map is read through a wavy lens.
            double3 lens = new double3(Noise(m / 2600.0), Noise(m / 2600.0 + 91.7), Noise(m / 2600.0 + 47.1)) * 430.0
                         + new double3(Noise(m / 610.0 + 13.1), Noise(m / 610.0 + 71.3), Noise(m / 610.0 + 29.9)) * 105.0;
            double3 at = math.normalize(m + lens);
            float b = Relief(at), latitude = (float)math.degrees(math.asin(math.clamp(d.y, -1.0, 1.0)));
            float3 c = Climate(at);

            // The map is too kind to the Gobi: it is a desert of gravel with dunes in it.
            float east = math.fmod((float)math.degrees(math.atan2(d.x, -d.z)) - 104f, 360f) / 7.5f, up = (latitude - 43.2f) / 2.7f;
            float gobi = 1f - math.smoothstep(0.55f, 1.15f, east * east + up * up + Noise(m / 9000.0) * 0.3f);
            c.y = math.lerp(c.y, 0.70f, gobi); c.x *= 1f - 0.8f * gobi; c.z *= 1f - gobi;

            float land = math.smoothstep(-3f, 9f, b), high = math.smoothstep(75f, 380f, b), region = math.saturate(Noise(m / 8800.0) * 0.9f + 0.5f);
            float h = b + Hills(m, 860f, 5, spacing) * math.lerp(5f, 24f, region) * math.lerp(0.30f, 1f, land) * (1f - 0.35f * high);
            float crest = Ridges(m, 2700f, 7, spacing);
            h += (crest - 0.30f) * (high * 190f + land * region * 34f);

            float sand = math.smoothstep(0.50f, 0.80f, c.y) * (1f - 0.8f * high) * land * math.smoothstep(-0.25f, 0.20f, Noise(m / 5200.0 + 5.5)) * (1f - math.smoothstep(0.2f, 0.5f, c.z));
            if (sand > 0f)
            {
                double3 bent = m + new double3(Noise(m / 330.0), 0.0, Noise(m / 330.0 + 8.8)) * 70.0;
                float big = 1f - math.abs(Noise(bent / 430.0) * 1.5f), small = 1f - math.abs(Noise(bent / 96.0 + 3.3) * 1.5f);
                h += sand * (math.max(big, 0f) * 11f * Shown(430f, spacing) + math.max(small, 0f) * math.max(small, 0f) * 4.6f * Shown(96f, spacing));
            }
            float rough = math.lerp(0.45f, 1.5f, high) * math.lerp(0.4f, 1f, land) * (1f - 0.6f * sand);
            h += rough * (Noise(m / 41.0) * 0.85f * Shown(41f, spacing) + Noise(m / 14.0 + 3.1) * 0.34f * Shown(14f, spacing) + Noise(m / 4.7 + 7.7) * 0.085f * Shown(4.7f, spacing));

            // The sea freezes around both poles, so Antarctica reaches further than its coast.
            float edge = Noise(m / 15000.0) * 2.2f + Noise(m / 1900.0) * 0.5f;
            float frozen = math.max(math.smoothstep(-61.5f, -62.3f, latitude + edge), math.smoothstep(78f, 78.8f, latitude + edge));
            if (frozen > 0f)
            {
                float pressed = math.max(1f - math.abs(Noise(m / 75.0) * 2.3f), 0f);
                float ice = 0.75f + pressed * pressed * pressed * 2.1f * Shown(75f, spacing) + Noise(m / 13.0) * 0.16f * Shown(13f, spacing);
                float floe = math.lerp(-9f, ice, frozen);
                if (floe > h) { h = floe; c.z = 1f; }
            }
            float white = math.max(c.z, math.max(math.smoothstep(-58.5f, -61f, latitude), frozen));
            white = math.saturate(white + math.smoothstep(330f, 560f, h) * 0.8f * math.smoothstep(0.15f, 0.4f, math.abs((float)d.y)) + Noise(m / 170.0) * 0.12f * math.step(0.02f, c.z));

            float away = (float)math.length(d - home) * (float)Radius;
            if (away < 160f)
            {
                float near = 1f - math.smoothstep(26f, 160f, away);
                h = math.lerp(h, HomeLevel + Noise(m / 17.0) * 0.30f + Noise(m / 5.0) * 0.07f, near);
            }
            for (int g = 0; g < groups.Length; g++)
            {
                var group = groups[g];
                double3 gap = d - group.middle;
                if (math.lengthsq(gap) * (Radius * Radius) > group.reach * group.reach) continue;
                for (int i = group.first; i < group.first + group.count; i++)
                {
                    var mould = moulds[i];
                    double3 along = mould.b - mould.a;
                    double t = math.saturate(math.dot(d - mould.a, along) / math.max(math.lengthsq(along), 1e-18));
                    float off = (float)(math.length(d - mould.a - along * t) * Radius);
                    float held = 1f - math.smoothstep(mould.reach, mould.reach + mould.fall, off);
                    if (held <= 0f) continue;
                    float to = math.lerp(h, mould.level, held);
                    h = mould.way == 0 ? to : mould.way == 1 ? math.min(h, to) : math.max(h, to);
                    if (mould.way == 0) { sand *= 1f - held; white *= 1f - held * math.step(white, 0.6f); }
                    if (mould.sand > 0f) { sand = math.max(sand, mould.sand * held); c.x *= 1f - 0.9f * mould.sand * held; }
                }
            }
            return new Soil { height = h, green = c.x, dry = c.y, snow = white, sand = sand };
        }
    }
}
