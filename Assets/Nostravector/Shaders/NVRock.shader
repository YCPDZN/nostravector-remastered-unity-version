Shader "Nostravector/Rock"
{
    Properties
    {
        [NoScaleOffset] _RockNormal ("Normal", 2D) = "bump" {}
        [NoScaleOffset] _RockMask ("Mask (R albedo, G smoothness, B cavity, A height)", 2D) = "gray" {}
        _Tint ("Rock", Color) = (0.175, 0.185, 0.210, 1)
        _Dust ("Dust", Color) = (0.34, 0.36, 0.40, 1)
        _Tile ("Tiling (1/m)", Float) = 0.42
        _Bump ("Normal strength", Range(0, 3)) = 1.25
        _DustAmount ("Dust amount", Range(0, 1)) = 0.6
        [HDR] _Fill ("Fill from the camera side", Color) = (0.46, 0.54, 0.68, 1)
        [HDR] _AmbSky ("Ambient above", Color) = (0.15, 0.19, 0.27, 1)
        [HDR] _AmbGround ("Ambient below", Color) = (0.030, 0.036, 0.050, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Tint, _Dust, _AmbSky, _AmbGround, _Fill; float _Tile, _Bump, _DustAmount;
        CBUFFER_END
        ENDHLSL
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
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            TEXTURE2D(_RockNormal); SAMPLER(sampler_RockNormal);
            TEXTURE2D(_RockMask); SAMPLER(sampler_RockMask);
            struct A { float4 pos : POSITION; float3 n : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; };
            V vert(A i)
            {
                UNITY_SETUP_INSTANCE_ID(i);
                V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); return o;
            }
            half3 TriNormal(float3 p, float3 n, float3 w, half s)
            {
                half3 x = UnpackNormalScale(SAMPLE_TEXTURE2D(_RockNormal, sampler_RockNormal, p.zy), s);
                half3 y = UnpackNormalScale(SAMPLE_TEXTURE2D(_RockNormal, sampler_RockNormal, p.xz), s);
                half3 z = UnpackNormalScale(SAMPLE_TEXTURE2D(_RockNormal, sampler_RockNormal, p.xy), s);
                x = half3(x.xy + n.zy, n.x); y = half3(y.xy + n.xz, n.y); z = half3(z.xy + n.xy, n.z);
                return normalize(x.zyx * w.x + y.xzy * w.y + z.xyz * w.z);
            }
            half4 TriMask(float3 p, float3 w)
            {
                return SAMPLE_TEXTURE2D(_RockMask, sampler_RockMask, p.zy) * w.x
                     + SAMPLE_TEXTURE2D(_RockMask, sampler_RockMask, p.xz) * w.y
                     + SAMPLE_TEXTURE2D(_RockMask, sampler_RockMask, p.xy) * w.z;
            }
            half4 frag(V i) : SV_Target
            {
                float3 N0 = normalize(i.n), v = _WorldSpaceCameraPos - i.ws;
                float dist = length(v); float3 V_ = v / dist;
                float3 w = pow(abs(N0), 5.0); w /= w.x + w.y + w.z;
                float3 p = i.ws * _Tile;
                half closeUp = saturate(1.0 - dist / 45.0);
                half3 N = TriNormal(p, N0, w, _Bump);
                half4 m = TriMask(p, w);
                if (closeUp > 0.01)
                {
                    N = TriNormal(p * 4.7, N, w, _Bump * 0.55 * closeUp);
                    #ifndef NV_PHONE
                    m = lerp(m, m * (0.55 + 0.9 * TriMask(p * 4.7, w)), closeUp * 0.8);
                    #endif
                }
                half cav = saturate(m.b * 1.35);
                half dust = smoothstep(0.62, 0.93, N.y + (m.a - 0.5) * 0.35) * _DustAmount;
                half3 alb = lerp(_Tint.rgb * (0.45 + 1.25 * m.r), _Dust.rgb * (0.6 + 0.7 * m.r), dust);
                half gloss = lerp(m.g, 0.18, dust);

                Light L = GetMainLight(TransformWorldToShadowCoord(i.ws));
                half fade = saturate((dist - 40.0) / 10.0);
                half sh = lerp(L.shadowAttenuation, 1.0, fade);
                half ndl = saturate(dot(N, L.direction)) * saturate(dot(N0, L.direction) * 6.0 + 0.6);
                half3 H = normalize(L.direction + V_);
                half rough = max(1.0 - gloss, 0.12); half a2 = rough * rough; a2 *= a2;
                half nh = saturate(dot(N, H)); half dd = nh * nh * (a2 - 1.0) + 1.0;
                half fres = 0.04 + 0.96 * pow(1.0 - saturate(dot(L.direction, H)), 5.0);
                half spec = a2 / max(3.14 * dd * dd, 1e-3) * fres * 0.6;
                half ao = cav;
                #if defined(_SCREEN_SPACE_OCCLUSION)
                    ao *= SampleAmbientOcclusion(GetNormalizedScreenSpaceUV(i.cs));
                #endif
                half3 amb = lerp(_AmbGround.rgb, _AmbSky.rgb, N.y * 0.5 + 0.5) * ao;
                amb += _Fill.rgb * saturate(dot(N, normalize(float3(-0.55, 0.60, -0.60)))) * ao * closeUp;
                half3 col = alb * (L.color * ndl * sh * (0.35 + 0.65 * cav) + amb) + L.color * min(spec, 1.2) * ndl * sh * cav * (0.25 + 0.75 * closeUp);
                return half4(NVApplyFog(col, i.ws), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            float4 vert(A i) : SV_POSITION
            {
                float4 cs = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(i.pos.xyz), TransformObjectToWorldNormal(i.n), _LightDirection));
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
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformObjectToHClip(i.pos.xyz); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
