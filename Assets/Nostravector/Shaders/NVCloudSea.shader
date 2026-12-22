Shader "Nostravector/Cloud Sea"
{
    Properties
    {
        [NoScaleOffset] _Noise ("Cloud noise (R billow, G detail, B fbm, A ridge)", 2D) = "gray" {}
        [HDR] _Shade ("Shaded", Color) = (0.018, 0.024, 0.038, 1)
        [HDR] _Lit ("Lit", Color) = (0.34, 0.40, 0.50, 1)
        _Thickness ("Thickness (m)", Float) = 13
        _Scale ("Billow size (m)", Float) = 210
        _Drift ("Drift (m/s xz)", Vector) = (0.9, -0.35, 0, 0)
        _Soft ("Shore softness", Float) = 0.35
    }
    SubShader
    {
        Tags { "Queue"="Transparent-50" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off ZTest Always
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "NVCommon.hlsl"
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
            CBUFFER_START(UnityPerMaterial)
                half4 _Shade, _Lit; float4 _Drift; float _Thickness, _Scale, _Soft;
            CBUFFER_END
            struct A { float4 pos : POSITION; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws); return o; }

            #ifdef NV_PHONE
            // The same clouds with half the looks at the picture: how a ray is bent is decided once, and the light only compares the billows.
            float2 Bend(float2 xz, float lod)
            {
                return SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, (xz + _Drift.xy * _Time.y) / _Scale * 0.31 + 0.37, lod).ba - 0.5;
            }
            float Billow(float2 xz, float2 warp, float lod)
            {
                return SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, (xz + _Drift.xy * _Time.y) / _Scale + warp * 0.10, lod).r * 0.52;
            }
            #endif
            float Surface(float2 xz, float footprint, bool fine)
            {
                float2 d = _Drift.xy * _Time.y;
                float lod = log2(max(footprint * 1024.0 / _Scale, 1.0));
                float2 uv = (xz + d) / _Scale;
                float2 warp = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, uv * 0.31 + 0.37, lod).ba - 0.5;
                float a = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, uv + warp * 0.10, lod).r;
                float b = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, uv * 0.23 - d * 0.0006, max(lod - 1.0, 0.0)).b;
                float h = a * 0.52 + b * 0.55 - 0.04;
                if (fine)
                {
                    float c = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, uv * 3.7 + warp * 0.35 + d * 0.004, lod + 1.9).g;
                    h += (c - 0.5) * 0.24;
                }
                return h;
            }

            half4 frag(V i) : SV_Target
            {
                float3 ro = _WorldSpaceCameraPos, v = i.ws - ro;
                float t0 = length(v); float3 rd = v / t0;
                if (rd.y > -0.0005) discard;
                float2 suv = GetNormalizedScreenSpaceUV(i.cs);
                float raw = SampleSceneDepth(suv);
                float eye = LinearEyeDepth(raw, _ZBufferParams);
                float scene = eye / max(dot(rd, -UNITY_MATRIX_V[2].xyz), 0.05);
                #if UNITY_REVERSED_Z
                    if (raw <= 0.0) scene = 1e6;
                #else
                    if (raw >= 1.0) scene = 1e6;
                #endif
                float top = i.ws.y;
                if (scene < t0) discard;

                #ifdef NV_PHONE
                int steps = 8;
                #else
                int steps = clamp((int)_NVDetail.x, 8, 40);
                #endif
                float span = min(_Thickness / -rd.y, 40.0 + t0 * 0.9);
                float dt = span / steps;
                float slope = lerp(5.0, 2.4, saturate(t0 / 500.0));
                float t = t0, tPrev = t0, fPrev = -1.0, trans = 1.0;
                float dtIn = dt * 0.45;
                bool inside = false;
                half3 acc = 0;
                float2 toSun = normalize(_NVSunDir.xz);
                float sunView = saturate(dot(rd, _NVSunDir.xyz));
                half3 tint = NVFogTint(rd);
                half3 litCol = _Lit.rgb * (0.45 + 1.5 * pow(sunView, 5.0)) + _NVFogSun.rgb * 0.55 * pow(sunView, 14.0);
                float foot = max(t0 * 0.0011, dt * 0.32);
                int count = steps + steps / 2;
                #ifdef NV_PHONE
                count = 13;
                float lod = log2(max(foot * 1024.0 / _Scale, 1.0));
                float2 warp = Bend(i.ws.xz, lod), slide = _Drift.xy * _Time.y;
                #endif
                [loop] for (int s = 0; s < count; s++)
                {
                    if (t > scene || t > t0 + span || trans < 0.015) break;
                    float3 p = ro + rd * t;
                    float y01 = 1.0 - (top - p.y) / _Thickness;
                    #ifdef NV_PHONE
                    float2 uv = (p.xz + slide) / _Scale;
                    float big = Billow(p.xz, warp, lod), base = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, uv * 0.23 - slide * 0.0006, max(lod - 1.0, 0.0)).b * 0.55 - 0.04;
                    float h = big + base;
                    // the small billows only once the ray is in them
                    if (inside) h += (SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, uv * 3.7 + warp * 0.35 + slide * 0.004, lod + 1.9).g - 0.5) * 0.24;
                    #else
                    float h = Surface(p.xz, foot, true);
                    #endif
                    float f = h - y01;
                    if (!inside)
                    {
                        if (f <= 0.0) { tPrev = t; fPrev = f; t += dt; continue; }
                        // step back to where the ray really met the cloud top, so no dithering is needed
                        t = lerp(tPrev, t, fPrev / min(fPrev - f, -1e-4));
                        p = ro + rd * t;
                        y01 = 1.0 - (top - p.y) / _Thickness;
                        #ifdef NV_PHONE
                        uv = (p.xz + slide) / _Scale;
                        big = Billow(p.xz, warp, lod);
                        h = big + base + (SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, uv * 3.7 + warp * 0.35 + slide * 0.004, lod + 1.9).g - 0.5) * 0.24;
                        #else
                        h = Surface(p.xz, foot, true);
                        #endif
                        f = h - y01;
                        inside = true;
                    }
                    #ifdef NV_PHONE
                    float hs = Billow(p.xz + toSun * _Scale * 0.055, warp, lod) + base;
                    #else
                    float hs = Surface(p.xz + toSun * _Scale * 0.055, foot, false);
                    #endif
                    float light = saturate(0.50 + (h - hs) * 2.3) * saturate(0.25 + y01 * 1.1);
                    half3 c = lerp(_Shade.rgb, litCol, light * light);
                    float shore = saturate((scene - t) * _Soft);
                    float a = 1.0 - exp(-saturate(f * slope + 0.02) * dtIn * 0.75 * shore);
                    acc += c * a * trans;
                    trans *= 1.0 - a;
                    if (f < -0.02) { inside = false; tPrev = t; fPrev = f; }
                    t += dtIn;
                }
                float rest = scene > t0 + span ? 1.0 : saturate((scene - t0) / max(span, 1e-3));
                acc += _Shade.rgb * trans * rest;
                float alpha = 1.0 - trans * (1.0 - rest);
                half3 col = acc / max(alpha, 1e-3);
                half f = NVFogAmount(rd * t0);
                col = lerp(col, tint, f);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
