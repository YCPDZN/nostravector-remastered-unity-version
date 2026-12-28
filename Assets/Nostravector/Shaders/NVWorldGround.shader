Shader "Nostravector/World Ground"
{
    // The surface of a world, from the far side of its system down to a footstep. A picture of its relief (WorldRelief.cs) says how high the
    // land is; near the ground the tiles of WorldLand.cs know better. Seas, ice, glowing fissures, lit cities, and giants of gas.
    Properties
    {
        [NoScaleOffset] _Relief ("Height, moisture, slope east and north", 2D) = "black" {}
        [NoScaleOffset] _Detail ("Heights: snow, sand, soil, rock", 2D) = "gray" {}
        // Only the Earth has these: its day side, and its clouds, cities and heights
        [NoScaleOffset] _Day ("The Earth by day", 2D) = "black" {}
        [NoScaleOffset] _Cities ("Its cities (G) and heights (B)", 2D) = "black" {}
        _Bend ("(growth only)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" }
        HLSLINCLUDE
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "NVCommon.hlsl"
        // The same noise, but as a loop that stays one. Written out for every octave and every place that asks for it, this shader took the
        // compiler two minutes, and the game stood still for as long.
        float NVTurns(float3 p, int octaves)
        {
            float a = 0.5, s = 0.0;
            [loop] for (int i = 0; i < octaves; i++) { s += a * NVNoise(p); p = p.zxy * 2.03 + 17.1; a *= 0.5; }
            return s;
        }
        #define NVFbm NVTurns
        #include "NVOrb.hlsl"
        struct A { float4 pos : POSITION; float3 n : NORMAL; float4 land : TEXCOORD0; float4 more : TEXCOORD1; };
        // A tile slides into the shape of the coarser one before that takes its place, so nothing jumps. more: metres between its points, how far each has to go, the size of the tile.
        float3 Settled(A i)
        {
            float3 ws = TransformObjectToWorld(i.pos.xyz), up = normalize(ws - _Centre.xyz);
            float scale = _Centre.w / max(_Shape.y, 1.0), near = length(ws - _WorldSpaceCameraPos) / max(scale, 1e-6);
            return ws + up * (i.more.y * scale * saturate((near / max(i.more.z, 1.0) - 2.4) * 1.1));
        }
        ENDHLSL
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            // Giants of gas and the Earth have a shader of their own each, so none has to carry the others (Heavens.cs)
            #pragma multi_compile_local_fragment _ NV_GAS NV_EARTH
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Relief); SAMPLER(sampler_Relief);
            TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
            TEXTURE2D(_Day); SAMPLER(sampler_Day);
            TEXTURE2D(_Cities); SAMPLER(sampler_Cities);
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float4 land : TEXCOORD2; float2 more : TEXCOORD3; };
            V vert(A i)
            {
                V o;
                o.ws = Settled(i);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                o.land = i.land; o.more = i.more.xz;
                return o;
            }

            float2 Place(float3 p) { return float2(atan2(p.z, p.x) * 0.15915494 + 0.5, asin(clamp(p.y, -1.0, 1.0)) * 0.31830989 + 0.5); }

            // Two sizes of the same detail, turned against each other so the repeat does not show.
            float2 Aside(float2 p) { return float2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8) * (1.0 / 40.0); }
            float4 Bumps(float2 p, float near, float4 slope)
            {
                float4 wide = SAMPLE_TEXTURE2D_GRAD(_Detail, sampler_Detail, Aside(p), Aside(slope.xy), Aside(slope.zw));
                float4 fine = SAMPLE_TEXTURE2D_GRAD(_Detail, sampler_Detail, p * 0.25, slope.xy * 0.25, slope.zw * 0.25);
                return lerp(wide, wide * 0.5 + fine * 0.5, near);
            }

            // Bands that lick into each other, and a storm that has been there for as long as anybody has looked.
            float3 Gas(float3 p)
            {
                float t = _Time.y * 0.004, lat = p.y;
                float drift = sin(lat * 17.0 + _Where.x) * 0.5, a = t * (1.0 + drift), ca = cos(a), sa = sin(a);
                float3 q = float3(p.x * ca - p.z * sa, p.y, p.x * sa + p.z * ca);
                float3 w = float3(NVFbm(q * float3(3.0, 9.0, 3.0) + _Where.xyz, 4), NVFbm(q * float3(4.0, 14.0, 4.0) + _Where.zxy, 3), 0.0) - 0.47;
                float spot = 0.0;
                if (_Climate.w > 0.0)
                {
                    float2 g = float2(atan2(q.z, q.x) * cos(-0.36) / 0.30, (lat + 0.36) / 0.115);
                    float r = length(g);
                    spot = smoothstep(1.15, 0.75, r + w.x * 0.5);
                    lat += 0.05 * smoothstep(2.6, 0.9, r) * sign(g.y) * (1.0 - spot);
                    w.x += spot * sin(r * 9.0 - atan2(g.y, g.x) * 2.0) * 0.16;
                }
                float curl = NVFbm(q * float3(7.0, 22.0, 7.0) + w.xyx * 5.0, 4) - 0.47;
                float at = (lat + w.x * 0.11 + curl * 0.035) * 4.6 + _Where.y, k = frac(at) * 4.0;
                float3 c = k < 1.0 ? lerp(_Low.rgb, _Mid.rgb, smoothstep(0.1, 0.9, k)) : k < 2.0 ? lerp(_Mid.rgb, _Sand.rgb, smoothstep(0.1, 0.9, k - 1.0)) : k < 3.0 ? lerp(_Sand.rgb, _Rock.rgb, smoothstep(0.1, 0.9, k - 2.0)) : lerp(_Rock.rgb, _Low.rgb, smoothstep(0.1, 0.9, k - 3.0));
                c *= 0.86 + 0.9 * curl + 0.35 * w.y;
                c = lerp(c, _Forest.rgb * (0.85 + 0.5 * w.x), spot * 0.85);
                return max(lerp(c, dot(c, 0.333), smoothstep(0.80, 1.0, abs(p.y)) * 0.6), 0.0);
            }

            half4 frag(V i) : SV_Target
            {
                float3 up = normalize(i.ws - _Centre.xyz), p = TransformWorldToObjectDir(up), view = _WorldSpaceCameraPos - i.ws;
                float dist = length(view), scale = _Centre.w / max(_Shape.y, 1.0), metres = dist / scale;
                view /= dist;
                float mu = dot(up, _Sun.xyz);
                float px = max(length(fwidth(p)), 1e-7);
                float2 a = i.land.xy;
                float4 slope = float4(ddx(a), ddy(a));
                float3 wx = ddx(i.ws), wy = ddy(i.ws);
                #if defined(NV_EVERY)
                bool gas = _Shape.z > 0.5, earth = _Shape.z < -0.5;
                #elif defined(NV_GAS)
                const bool gas = true, earth = false;
                #elif defined(NV_EARTH)
                const bool gas = false, earth = true;
                #else
                const bool gas = false, earth = false;
                #endif
                if (gas)
                {
                    float3 c = Gas(p) * NVDaylight(up, up, mu, 1.0, 0.18);
                    float rim = 1.0 - saturate(dot(up, view));
                    c = lerp(c, _Horizon.rgb * smoothstep(-0.2, 0.5, mu) * _Sun.w * 0.9, rim * rim * rim * 0.65);
                    return half4(c, 1);
                }

                // The Earth has a picture of its own. Close to the ground its colours lie on real hills, and the sea is water.
                float3 day = 0.0, pictured = 0.0;
                // How the clouds shade this place. The same for the picture and for the ground.
                float cloudy = 0.0;
                UNITY_BRANCH if (_Clouds.w > 0.001) cloudy = NVCloudAt(TransformWorldToObjectDir(normalize(up + _Sun.xyz * (NV_CLOUDS / max(mu, 0.15))))).x * smoothstep(0.0, 0.25, mu);
                float down = 0.0, white_ = 0.0;
                if (earth)
                {
                    float tiled = saturate(1.6 - i.more.x * 0.05);
                    down = tiled * saturate(1.6 - metres / (_Shape.y * 0.19));
                    float mip = max(0.0, log2(px * (2048.0 * 0.15915494)));
                    float2 uv = float2(atan2(p.x, -p.z) * 0.15915494 + 0.5, asin(clamp(p.y, -1.0, 1.0)) * 0.31830989 + 0.5);
                    day = SAMPLE_TEXTURE2D_LOD(_Day, sampler_Day, uv, mip).rgb;
                    float3 more = SAMPLE_TEXTURE2D_LOD(_Cities, sampler_Cities, uv, mip).rgb;
                    float white = smoothstep(0.55, 0.85, min(day.r, day.b)), water = saturate((day.b - day.r * 1.25) * 9.0) * (1.0 - white);
                    float3 E = normalize(float3(-p.z, 0.0, p.x) + 1e-5), NN = cross(E, p);
                    float hx = SAMPLE_TEXTURE2D_LOD(_Cities, sampler_Cities, uv - float2(0.0008, 0.0), mip).b - more.b, hy = SAMPLE_TEXTURE2D_LOD(_Cities, sampler_Cities, uv + float2(0.0, 0.0016), mip).b - more.b;
                    float3 n = normalize(up - TransformObjectToWorldDir(E) * hx * 3.0 - TransformObjectToWorldDir(NN) * hy * 3.0);
                    white_ = white;
                    n = normalize(lerp(lerp(n, i.n, 0.7 * tiled), up, water));
                    float dim = 1.0 - 0.7 * cloudy;
                    float3 grain = 0.86 + 0.28 * NVFbm(p * 60.0, 3);
                    float3 col = day * grain * 1.25 * NVDaylight(n, up, mu, dim, 0.05), H = normalize(_Sun.xyz + view);
                    col += _SunColour.rgb * (pow(saturate(dot(up, H)), 110.0) * water * 0.55 * dim * smoothstep(-0.02, 0.12, mu) * _Sun.w);
                    col += float3(1.0, 0.66, 0.32) * (more.g * more.g * smoothstep(0.05, -0.12, mu) * 2.6);
                    pictured = col;
                }
                float3 shown = pictured, fire = 0.0;
                UNITY_BRANCH if (!earth || down > 0.001)
                {

                // Far away the picture knows more than the tile does, and close by it is the other way round.
                float lod = max(0.0, log2(px * (2048.0 * 0.15915494)));
                float4 map = SAMPLE_TEXTURE2D_LOD(_Relief, sampler_Relief, Place(p), lod);
                float tile = earth ? 1.0 : saturate(1.6 - i.more.x * 0.07);
                float h = lerp(map.r * _Shape.x, i.land.z, tile), moist = lerp(map.g, i.land.w, tile);
                float3 east = normalize(float3(-p.z, 0.0, p.x) + 1e-5), north = cross(east, p);
                float3 N0 = normalize(lerp(TransformObjectToWorldDir(p - (east * map.b + north * map.a) * 1.25), i.n, tile));

                float near = saturate(1.0 - metres / 50.0) * tile, mid = saturate(1.0 - metres / 620.0) * tile;
                float4 d = 0.5;
                UNITY_BRANCH if (mid > 0.0) d = lerp(0.5, Bumps(a, near, slope), mid);
                float broad = NVFbm(p * (_Shape.y / 90.0) + _Where.xyz, 2) / 0.75, vast = NVFbm(p * 23.0 + _Where.zxy, 3) / 0.875;
                broad = lerp(vast, broad, saturate(1.0 - metres / 2600.0) * 0.8);
                float t = h / _Shape.x, lat = abs(p.y), steep = 1.0 - dot(N0, up);

                float3 c = lerp(_Low.rgb, _Forest.rgb, smoothstep(0.40, 0.62, moist + (broad - 0.5) * 0.55 + (d.b - 0.5) * 0.25));
                c = lerp(c, _Mid.rgb, smoothstep(0.24, 0.52, t + (vast - 0.5) * 0.45));
                // Some of the green of the place, and most of what the picture has: deserts, forests, savannas
                if (earth) c = lerp(day * lerp(float3(2.0, 1.85, 1.35), 1.35, white_), c, 0.50 * saturate(moist * 1.8) * (1.0 - white_));
                c *= 0.72 + 0.56 * broad;
                float gloss = 0.03;
                float beach = earth ? smoothstep(0.014, 0.006, t + (broad - 0.5) * 0.010) : _Shape.w * smoothstep(0.050, 0.020, t + (broad - 0.5) * 0.030);
                c = lerp(c, _Sand.rgb * (0.85 + 0.3 * broad), beach);
                float rock = smoothstep(0.13, 0.30, steep + (broad - 0.5) * 0.16 + (d.a - 0.5) * 0.10) * (1.0 - 0.6 * beach);
                float strata = 0.70 + 0.60 * NVNoise(float3(h * 0.16 + broad * 1.4, vast * 5.0, 3.0));
                c = lerp(c, _Rock.rgb * strata, rock);
                // Forests and basalt are painted so dark that a footstep on them would be a step into a hole
                c *= 1.0 + 0.9 * smoothstep(0.11, 0.015, dot(c, float3(0.3, 0.6, 0.1)));
                float line_ = _Climate.x - _Climate.y * lat * lat, white = smoothstep(0.0, 0.11, t - line_ + (broad - 0.5) * 0.20 + (d.r - 0.5) * 0.06) * (1.0 - 0.75 * rock);
                white = max(white, white_ * (1.0 - 0.6 * rock));
                c = lerp(c, _Snow.rgb * (0.92 + 0.12 * vast), white);
                gloss = lerp(gloss, 0.16, white);
                // The grain of whatever lies there
                float4 w = float4(white, (1.0 - white) * beach, (1.0 - white) * (1.0 - beach) * (1.0 - rock), (1.0 - white) * rock);
                c *= lerp(1.0, 0.62 + 0.76 * dot(w, d), mid);

                float3 N = N0;
                UNITY_BRANCH if (mid > 0.01)
                {
                    // From the bumps, in whatever direction the tile's own metres run
                    float e = 0.03 + metres * 0.0017;
                    float4 depth = float4(0.06, 0.08, 0.12, 0.30) * w * (1.0 + 2.0 * (1.0 - near));
                    float b0 = dot(d, depth), bx = dot(Bumps(a + float2(e, 0.0), near, slope), depth), by = dot(Bumps(a + float2(0.0, e), near, slope), depth);
                    float3 dx = wx / scale, dy = wy / scale;
                    float2 ux = slope.xy, uy = slope.zw;
                    float3 q = cross(dy, N0), r = cross(N0, dx);
                    float det = dot(dx, q), s = sign(det) / max(abs(det), 1e-9);
                    N = normalize(N0 - ((q * ux.x + r * uy.x) * (bx - b0) + (q * ux.y + r * uy.y) * (by - b0)) * (s / e * mid));
                }

                float shade = 1.0;
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                UNITY_BRANCH if (dist < 200.0) shade = lerp(GetMainLight(TransformWorldToShadowCoord(i.ws)).shadowAttenuation, 1.0, saturate((dist - 150.0) / 45.0));
                #endif
                shade *= 1.0 - 0.72 * cloudy;

                float3 col, glow = 0.0;
                float depth_ = -h;
                UNITY_BRANCH if (_Shape.w > 0.5 && depth_ > 0.0)
                {
                    // The sea, with the ground showing through where it is shallow
                    float time = _Time.y, calm = saturate(1.0 - metres / 900.0), wave = 0.0;
                    float3 Nw = up;
                    UNITY_BRANCH if (calm * tile > 0.0)
                    {
                        float2 q = a * 0.16;
                        float2 g = float2(NVNoise(float3(q + time * 0.21, time * 0.23)), NVNoise(float3(q.yx - time * 0.17, time * 0.19 + 5.0))) - 0.5;
                        float2 g2 = float2(NVNoise(float3(q * 4.1 - time * 0.4, time * 0.6)), NVNoise(float3(q.yx * 4.3 + time * 0.5, time * 0.5 + 9.0))) - 0.5;
                        wave = g.x + g2.y * 0.5;
                        float3 tx = normalize(cross(up, float3(0.31, 0.83, 0.47))), ty = cross(tx, up);
                        Nw = normalize(up + (tx * (g.x * 0.30 + g2.x * 0.16) + ty * (g.y * 0.30 + g2.y * 0.16)) * calm);
                    }
                    float deep = 1.0 - exp(-depth_ / (0.085 * _Shape.x));
                    UNITY_BRANCH if (!earth && _Sea.w > 0.01)
                    {
                        // It is not water. A crust drifts on it, and breaks.
                        float crust = NVFbm(p * (_Shape.y / 30.0) + float3(time * 0.03, 0.0, time * 0.02), 4), crack = smoothstep(0.40, 0.56, crust);
                        col = _Rock.rgb * 0.5 * NVDaylight(Nw, up, mu, shade, 0.0);
                        // From far away the cracks are too fine to see, and what is left is where it is hot and where it has cooled
                        float seen = smoothstep(0.9, 0.12, px * (_Shape.y / 30.0)), hot = smoothstep(0.34, 0.66, NVFbm(p * 7.0 + _Where.zxy + time * 0.002, 3) / 0.875);
                        glow = _Sea.rgb * _Sea.w * lerp(0.10, 2.6, lerp(0.30, crack * crack, seen)) * lerp(0.22, 1.15, hot);
                    }
                    else
                    {
                        float3 body = lerp(lerp(_Sea.rgb, _Sand.rgb * 0.7, 0.35) * 1.5, _Sea.rgb * 0.55, deep);
                        float foam = smoothstep(0.55, 0.0, depth_ + wave * 1.1) * calm * tile + smoothstep(0.62, 0.80, NVNoise(float3(a * 0.9, time * 0.3)) + wave * 0.4) * 0.10 * calm;
                        float3 light = NVDaylight(Nw, up, mu, shade, 0.1);
                        col = lerp(body, 0.72, saturate(foam)) * light;
                        float fres = 0.02 + 0.98 * pow(1.0 - saturate(dot(Nw, view)), 5.0), day = smoothstep(-0.12, 0.22, mu);
                        float3 r = reflect(-view, Nw);
                        col = lerp(col, lerp(_Horizon.rgb, _Zenith.rgb, saturate(dot(r, up) * 1.6)) * day * _Sun.w * saturate(_Zenith.w * 4.0), fres * 0.85);
                        float3 H = normalize(_Sun.xyz + view);
                        float tight = lerp(90.0, 620.0, calm);
                        col += _SunColour.rgb * (pow(saturate(dot(Nw, H)), tight) * lerp(0.55, 5.0, calm) * shade * smoothstep(-0.02, 0.12, mu) * _Sun.w);
                    }
                }
                else
                {
                    UNITY_BRANCH if (!earth && _Climate.w > 0.0)
                    {
                        // Fissures with fire in them, in the low ground
                        float n = NVFbm(p * (_Shape.y / 210.0) + _Where.xyz, 4), crack = smoothstep(0.030, 0.0, abs(n - 0.47)) * smoothstep(0.42, 0.10, t) * _Climate.w;
                        float open = 0.6;
                        UNITY_BRANCH if (crack > 0.0 && metres < 420.0)
                        {
                            // Close by a skin of rock lies on it, and it only shows between the pieces
                            float skin = abs(NVNoise(float3(a * 0.42, _Time.y * 0.03)) - 0.5) * 0.7 + abs(NVNoise(float3(a * 1.15, 4.0 - _Time.y * 0.04)) - 0.5) * 0.5;
                            open = lerp(0.05 + 1.5 * smoothstep(0.17, 0.03, skin), 0.6, smoothstep(140.0, 420.0, metres));
                        }
                        glow = _Sea.rgb * crack * open * 2.6;
                        c *= 1.0 - 0.6 * crack;
                    }
                    UNITY_BRANCH if (_Climate.z > 0.0)
                    {
                        // Towns, which one only sees when the day has gone
                        float where_ = smoothstep(0.56, 0.72, NVFbm(p * 9.0 + _Where.yzx, 3) / 0.875) * smoothstep(0.30, 0.04, t) * (1.0 - white) * (1.0 - rock);
                        float3 g = p * 260.0;
                        float lamps = smoothstep(0.72, 0.96, NVNoise(g)) + 0.5 * smoothstep(0.66, 0.9, NVNoise(g * 2.7));
                        glow += float3(1.0, 0.62, 0.28) * (where_ * lamps * smoothstep(0.06, -0.12, mu) * 2.2 * _Climate.z * saturate(metres / 1500.0 - 0.2));
                    }
                    col = c * (NVDaylight(N, up, mu, shade, 0.08) + NVTorchLight(i.ws, N));
                    float3 H = normalize(_Sun.xyz + view);
                    col += _SunColour.rgb * (pow(saturate(dot(N, H)), 34.0) * gloss * shade * smoothstep(-0.02, 0.1, mu) * _Sun.w);
                }
                shown = earth ? lerp(pictured, col, down) : col;
                fire = earth ? glow * down : glow;
                }
                return half4(max(NVThroughAir(shown, i.ws) + fire, 0.0), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(A i) : SV_POSITION { return TransformWorldToHClip(Settled(i)); }
            half4 frag(float4 cs : SV_POSITION) : SV_Target { return cs.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformWorldToHClip(Settled(i)); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
