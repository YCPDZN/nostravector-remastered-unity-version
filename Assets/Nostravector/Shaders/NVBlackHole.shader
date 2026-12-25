Shader "Nostravector/Black Hole"
{
    // The black hole over Carax, on one square that faces the camera: the shadow, the disc in front of it, and the far side of the disc
    // bent up and over by its weight. The square is five shadows wide to each side.
    Properties
    {
        [HDR] _Hot ("Nearest the hole", Color) = (3.4, 2.5, 1.5, 1)
        [HDR] _Warm ("The middle", Color) = (1.9, 0.62, 0.14, 1)
        [HDR] _Far ("The edge", Color) = (0.42, 0.055, 0.012, 1)
        _Tilt ("How open the disc lies, 0 edge on", Range(0.05, 1)) = 0.20
        _Speed ("How fast it turns", Range(0, 2)) = 0.35
    }
    SubShader
    {
        Tags { "Queue"="Transparent-100" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Hot, _Warm, _Far; float _Tilt, _Speed;
            CBUFFER_END
            struct A { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; float2 at : TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformObjectToHClip(i.pos.xyz); o.at = (i.uv * 2.0 - 1.0) * 5.0; return o; }

            // r from the middle in shadows, a the angle around it. The inner gas goes round faster.
            half3 Gas(float r, float a, float from, float to)
            {
                float t = saturate((r - from) / (to - from)), way = a - _Time.y * _Speed * 2.6 / (r * sqrt(r));
                float2 round = float2(cos(way), sin(way));
                float streak = 0.55 + 0.75 * NVNoise(float3(round * (1.5 + r * 0.4), r * 5.0)) * (0.6 + 0.6 * NVNoise(float3(round * 4.0, r * 13.0)));
                half3 c = t < 0.35 ? lerp(_Hot.rgb, _Warm.rgb, t / 0.35) : lerp(_Warm.rgb, _Far.rgb, (t - 0.35) / 0.65);
                return c * (streak * smoothstep(0.0, 0.05, t) * (1.0 - t) * (1.0 - t));
            }

            half4 frag(V i) : SV_Target
            {
                float2 p = i.at;
                float r = length(p), px = max(fwidth(r), 1e-4);
                // One side comes towards us, and shines brighter.
                float side = 1.0 - 0.45 * p.x / max(r, 1e-3);
                float shadow = saturate((1.0 - r) / px + 0.5);
                // The far side of the disc, seen over the top of the hole and, thinner, under it.
                float over = smoothstep(-0.5, 0.7, p.y / max(r, 1e-3)), bent = 1.12 + 1.25 * over;
                half3 c = Gas(r, atan2(p.x, p.y), 1.04, bent) * (0.30 + 0.80 * over) * side;
                c += _Hot.rgb * exp(-abs(r - 1.05) * 46.0) * 0.55 * side;
                c *= 1.0 - shadow;
                float solid = shadow;
                // The disc itself. Its near half passes in front of the shadow; the far half is what was bent.
                float2 q = float2(p.x, p.y / _Tilt);
                float flat_ = length(q);
                float near = max(step(p.y, 0.0), smoothstep(1.0, 1.9, r));
                half3 disc = Gas(flat_, atan2(q.x, q.y), 1.55, 4.7) * near * side * 1.25;
                float cover = saturate(max(disc.r, max(disc.g, disc.b)) * 1.6);
                c = c * (1.0 - cover) + disc;
                solid = max(solid, cover * 0.85);
                // A last breath of light around everything.
                c += _Warm.rgb * 0.020 * exp(-max(r - 1.0, 0.0) * 1.1) * (1.0 - shadow) * saturate(5.0 - r);
                return half4(c, solid);
            }
            ENDHLSL
        }
    }
}
