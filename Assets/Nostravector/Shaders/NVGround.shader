Shader "Nostravector/Ground"
{
    // The planet's surface. Every tile brings its climate; the satellite map tints it, and four kinds of ground are laid over each other by height.
    Properties
    {
        [NoScaleOffset] _Map ("The world from above", 2D) = "gray" {}
        [NoScaleOffset] _Detail ("Heights: snow, sand, soil, rock", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            #include "NVPrologue.hlsl"
            #include "NVWorld.hlsl"
            TEXTURE2D(_Map); SAMPLER(sampler_Map);
            TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
            struct A { float4 pos : POSITION; float3 n : NORMAL; float4 across : TEXCOORD0; float4 climate : TEXCOORD1; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float4 across : TEXCOORD2; float4 climate : TEXCOORD3; };

            V vert(A i)
            {
                V o;
                o.ws = TransformObjectToWorld(i.pos.xyz);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                o.across = i.across; o.climate = i.climate;
                return o;
            }

            // Two sizes of the same detail, turned against each other so the repeat does not show.
            float4 Bumps(float2 p, float near)
            {
                float4 wide = SAMPLE_TEXTURE2D(_Detail, sampler_Detail, float2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8) * (1.0 / 16.0));
                float4 fine = SAMPLE_TEXTURE2D(_Detail, sampler_Detail, p * 0.25);
                return lerp(wide, wide * 0.55 + fine * 0.45, near);
            }

            half4 frag(V i) : SV_Target
            {
                float3 v = _WorldSpaceCameraPos - i.ws;
                float dist = length(v);
                float3 view = v / dist, N0 = normalize(i.n);
                #ifdef NV_PHONE
                float near = saturate(1.0 - dist / 28.0), mid = saturate(1.0 - dist / 180.0);
                #else
                float near = saturate(1.0 - dist / 45.0), mid = saturate(1.0 - dist / 420.0);
                #endif
                float2 p = i.across.xy;
                float h = i.across.z, green = saturate(i.across.w), dry = saturate(i.climate.z), snow = saturate(i.climate.w);
                float4 d = Bumps(p, near);
                float broad = NVFbm2Far(p * (1.0 / 32.0)), vast = NVFbm2Far(p * (1.0 / 256.0) * 2.0 + 3.7);

                // How much of each there is, decided by climate and slope, then by whose bumps stand higher.
                float up = N0.y + (broad - 0.45) * 0.10;
                float rock = smoothstep(0.86, 0.68, up);
                float white = smoothstep(0.30, 0.62, snow + (broad - 0.45) * 0.5 + (d.a - 0.5) * 0.25) * smoothstep(0.52, 0.76, up + (d.r - 0.5) * 0.12);
                float beach = smoothstep(4.2, 1.6, h + broad * 1.6);
                float sand = saturate(max(beach, smoothstep(0.34, 0.66, dry + (vast - 0.45) * 0.4)));
                float4 w = float4(white, (1.0 - white) * (1.0 - rock) * sand, (1.0 - white) * (1.0 - rock) * (1.0 - sand), (1.0 - white) * rock);
                float4 lifted = w * (0.25 + d);
                float top = max(max(lifted.x, lifted.y), max(lifted.z, lifted.w)) - 0.16;
                w = max(lifted - top, 0.0) * step(0.004, w);
                w /= dot(w, float4(1, 1, 1, 1)) + 1e-5;

                float3 tint = SAMPLE_TEXTURE2D(_Map, sampler_Map, i.climate.xy).rgb;
                float grain = 0.72 + 0.56 * dot(w, d);
                float patches = 0.80 + 0.45 * vast;
                float lum = dot(tint, float3(0.3, 0.6, 0.1));
                float3 grass = lerp(tint * 1.35, float3(0.115, 0.165, 0.045) * (0.6 + lum * 4.0), 0.35 + 0.35 * green) * patches;
                float3 soil = lerp(float3(0.150, 0.110, 0.072), tint * 1.2, 0.5) * patches;
                float3 turf = lerp(soil, grass, smoothstep(0.10, 0.45, green + (d.b - 0.5) * 0.5));
                float3 dunes = lerp(float3(0.46, 0.325, 0.180), tint * 0.98, 0.50 * (1.0 - beach)) * (0.88 + 0.22 * vast);
                dunes *= lerp(1.0, 0.45, smoothstep(0.9, 0.15, h + broad * 0.7));          // wet where the sea reaches
                #ifdef NV_PHONE
                float strata = NVTileFar(float2(h * 0.45 + broad * 3.0, vast * 4.0)).y;
                #else
                float strata = NVValue(float2(h * 0.45 + broad * 3.0, vast * 4.0));
                #endif
                float3 stone = lerp(float3(0.165, 0.155, 0.150), tint * 0.95, 0.38) * (0.62 + 0.62 * strata);
                float3 powder = lerp(float3(0.80, 0.86, 0.94), float3(0.66, 0.70, 0.75), _NVDay.x);
                float3 albedo = powder * (0.90 + 0.10 * d.r) * w.x + (dunes * w.y + turf * w.z + stone * w.w) * grain;

                // Normal from the bumps, in whatever direction the tile's own metres run.
                float3 N = N0;
                if (mid > 0.0)
                {
                    float e = 0.02 + dist * 0.0015;
                    float4 depth = float4(0.060, 0.075, 0.085, 0.22) * w;
                    float b0 = dot(d, depth), bx = dot(Bumps(p + float2(e, 0.0), near), depth), by = dot(Bumps(p + float2(0.0, e), near), depth);
                    float3 dx = ddx(i.ws), dy = ddy(i.ws);
                    float2 ux = ddx(p), uy = ddy(p);
                    if (abs(ux.x) + abs(ux.y) + abs(uy.x) + abs(uy.y) < 60.0)
                    {
                        float3 a = cross(dy, N0), c = cross(N0, dx);
                        float det = dot(dx, a);
                        float3 T = (a * ux.x + c * uy.x), B = (a * ux.y + c * uy.y);
                        float s = 1.0 / max(abs(det), 1e-9) * sign(det);
                        N = normalize(N0 - (T * (bx - b0) + B * (by - b0)) * s / e * mid);
                    }
                }

                half shadow = NVShadow(i.ws);
                half3 col = NVOutdoors(albedo, N, i.ws, shadow, 0.10 + 0.22 * w.x);

                // Snow: a soft sheen, and ice crystals that catch the sun, the moon and the lantern.
                Light sun = GetMainLight();
                float3 H = normalize(sun.direction + view);
                float gloss = w.x * 0.22 + w.y * 0.03 + smoothstep(0.9, 0.15, h + broad * 0.7) * w.y * 0.6;
                col += sun.color * shadow * saturate(dot(N0, sun.direction) * 4.0) * pow(saturate(dot(N, H)), 40.0) * gloss;
                if (near > 0.0 && w.x > 0.3)
                {
                    float2 g = p * 70.0, id = floor(g), r = NVHash2(id);
                    float3 facet = normalize(float3(r.x * 2.0 - 1.0, 0.9, r.y * 2.0 - 1.0));
                    float dotSize = smoothstep(0.42, 0.10, length(frac(g) - 0.5)) * step(0.72, NVHash2(id + 5.7).x);
                    float lamp = pow(saturate(dot(facet, normalize(normalize(_NVLamp.xyz - i.ws) + view))), 260.0);
                    col += (sun.color * pow(saturate(dot(facet, H)), 340.0) * shadow * 7.0 + NVLampLight(i.ws, N, 0.3) * lamp * 9.0) * dotSize * near * w.x;
                    // loose powder racing over the surface
                    float2 q = p - _NVWindOffset.xz, sw = float2(q.x * -0.95 + q.y * 0.31, q.x * 0.31 + q.y * 0.95);
                    float snake = smoothstep(0.48, 0.76, NVFbm2(sw * float2(0.11, 1.05) + NVFbm2(sw * 0.16) * 2.2)) * 0.34 * near;
                    col = lerp(col, NVOutdoors(powder * 0.9, float3(0, 1, 0), i.ws, shadow, 0.6), snake * w.x);
                }
                return half4(NVHaze(col, i.ws), 1);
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 vert(float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformObjectToHClip(i.pos.xyz); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
