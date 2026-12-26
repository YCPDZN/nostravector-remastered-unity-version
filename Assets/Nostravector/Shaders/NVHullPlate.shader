Shader "Nostravector/Hull Plate"
{
    // What stations and rocks in space are made of. Vertex colour is the colour. Stations are laid out in plates of their own size, with
    // seams, wear and dirt; rocks (_Rock 1) are rough, pitted, and have dust lying in their hollows. Lit by the star and by every lamp near it.
    Properties
    {
        _Plate ("Metres from seam to seam", Float) = 6
        _Grime ("Dirt", Range(0, 1)) = 0.35
        _Metal ("Metal", Range(0, 1)) = 0.55
        _Smooth ("Smoothness", Range(0, 1)) = 0.5
        _Rock ("It is a rock", Range(0, 1)) = 0
        _Fine ("How much finer its grain is", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Plate, _Grime, _Metal, _Smooth, _Rock, _Fine;
        CBUFFER_END
        ENDHLSL
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float3 os : TEXCOORD2; float3 on : TEXCOORD3; half4 c : COLOR; };
            V vert(A i)
            {
                V o;
                o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                o.os = i.pos.xyz; o.on = i.n;
                o.c = half4(pow(max(i.c.rgb, 0.0), 2.2), 1);
                return o;
            }

            // How deep the seams are at this place, x along and y across, and a number for every plate. Every other row is shifted, and some plates are cut in half.
            float2 Seams(float2 p, float size, float px, out float plate)
            {
                float2 q = p / size;
                float row = floor(q.y);
                q.x += frac(row * 0.37) * 0.7;
                float2 id = float2(floor(q.x), row), f = frac(q);
                float2 edge = min(f, 1.0 - f);
                plate = NVHash(float3(id, 3.7));
                if (plate > 0.55) { edge.x = min(edge.x, abs(f.x - 0.5)); plate = frac(plate * 7.3 + step(0.5, f.x) * 0.41); }
                float wide = 0.010 + 0.7 * px / size;
                return smoothstep(wide * 1.8, wide * 0.5, edge) * saturate(0.06 * size / max(px, 1e-4));
            }

            half4 frag(V i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                float3 N = normalize(i.n), n = normalize(i.on), an = abs(n), c = i.c.rgb;
                float px = length(fwidth(i.os)), metal = _Metal, smooth_ = _Smooth;
                if (_Rock > 0.5)
                {
                    float3 q = i.os * (5.0 * _Fine);
                    const float e = 0.09;
                    #define HIGH(v) (NVFbm(v, 4) - 0.55 * smoothstep(0.60, 0.78, NVNoise((v) * 0.62 + 9.0)))
                    float h = HIGH(q);
                    float3 g = float3(HIGH(q + float3(e, 0, 0)), HIGH(q + float3(0, e, 0)), HIGH(q + float3(0, 0, e))) - h;
                    g -= n * dot(g, n);
                    N = normalize(N - TransformObjectToWorldDir(g, false) / max(length(TransformObjectToWorldDir(n, false)), 1e-5) * (0.85 / e));
                    c *= 0.42 + 1.05 * smoothstep(0.15, 0.75, h) ;
                    c = lerp(c, dot(c, 0.33) * float3(1.12, 1.02, 0.92), 0.35 * smoothstep(0.35, 0.7, NVNoise(q * 0.7 + 3.0)));
                    metal = 0.0; smooth_ = 0.16;
                }
                else
                {
                    float2 p = an.x > an.y && an.x > an.z ? i.os.zy : (an.y > an.z ? i.os.xz : i.os.xy);
                    float big, small;
                    float2 s = Seams(p, _Plate, px, big), s2 = Seams(p * 1.0 + 1.7, _Plate * 0.27, px, small) * step(0.62, big) * 0.6;
                    float seam = max(max(s.x, s.y), max(s2.x, s2.y));
                    c *= (0.84 + 0.30 * big) * (1.0 - 0.62 * seam);
                    c = lerp(c, c * float3(1.07, 0.99, 0.90), step(0.80, frac(big * 5.3)));
                    // Dirt runs down from the seams and gathers in broad patches
                    float dirt = NVFbm(i.os * (0.9 / _Plate) + 5.0, 4), run = NVNoise(float3(p.x * 6.0 / _Plate, p.y * 0.7 / _Plate, big * 9.0));
                    float much = saturate((smoothstep(0.38, 0.75, dirt) * 0.8 + run * run * 0.5) * _Grime);
                    c = lerp(c, c * float3(0.34, 0.29, 0.25), much);
                    smooth_ = saturate(_Smooth + (small - 0.5) * 0.16 + (big - 0.5) * 0.18 - 0.40 * much - 0.3 * seam);
                    metal *= 1.0 - 0.6 * much;
                }
                N *= IS_FRONT_VFACE(face, 1.0, -1.0);

                SurfaceData d = (SurfaceData)0;
                d.albedo = saturate(c); d.metallic = metal; d.smoothness = smooth_; d.normalTS = half3(0, 0, 1); d.occlusion = 1; d.alpha = 1;
                InputData x = (InputData)0;
                x.positionWS = i.ws; x.positionCS = i.cs; x.normalWS = N;
                x.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                x.shadowCoord = TransformWorldToShadowCoord(i.ws);
                x.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
                x.bakedGI = SampleSH(N);
                x.shadowMask = half4(1, 1, 1, 1);
                return half4(UniversalFragmentPBR(x, d).rgb, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 vert(float4 pos : POSITION, float3 n : NORMAL) : SV_POSITION
            {
                float4 cs = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(pos.xyz), TransformObjectToWorldNormal(n), _LightDirection));
                #if UNITY_REVERSED_Z
                    cs.z = min(cs.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    cs.z = max(cs.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return cs;
            }
            half4 frag() : SV_Target { return 0; }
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
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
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
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformObjectToHClip(i.pos.xyz); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
