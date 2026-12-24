Shader "Nostravector/Held World"
{
    // The Earth in a villain's hands: black seas, land on fire, and cracks that open when they squeeze it.
    Properties
    {
        [NoScaleOffset] _Day ("Day side", 2D) = "black" {}
        [NoScaleOffset] _Detail ("Detail (R cloud, G city lights, B height)", 2D) = "black" {}
        [HDR] _Fire ("Fire", Color) = (5.5, 0.75, 0.10, 1)
        _Crush ("How hard it is being squeezed", Range(0, 1)) = 0
        _Beat ("Heartbeat", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            TEXTURE2D(_Day); SAMPLER(sampler_Day);
            TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
            CBUFFER_START(UnityPerMaterial)
                half4 _Fire; float _Crush, _Beat;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float3 ws : TEXCOORD2; };
            V vert(A i)
            {
                V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws);
                o.at = i.pos.xyz; o.n = TransformObjectToWorldNormal(i.n); return o;
            }

            half4 frag(V i) : SV_Target
            {
                float3 s = normalize(i.at), n = normalize(i.n), v = normalize(_WorldSpaceCameraPos - i.ws);
                float2 uv = float2(atan2(s.x, -s.z) / 6.2831853 + 0.5, asin(clamp(s.y, -1.0, 1.0)) / 3.1415927 + 0.5);
                half3 day = SAMPLE_TEXTURE2D_LOD(_Day, sampler_Day, uv, 0.0).rgb;
                half3 detail = SAMPLE_TEXTURE2D_LOD(_Detail, sampler_Detail, uv, 0.0).rgb;
                float t = _Time.y;
                half land = smoothstep(0.02, 0.09, dot(day, half3(0.55, 0.45, -0.55)));
                float a = NVFbm(s * 7.0 + float3(20.0, 20.0 + t * 0.05, 20.0), 4), b = NVFbm(s * 21.0 + 50.0 + t * 0.11, 3);
                half3 c = lerp(half3(0.030, 0.0015, 0.001), dot(day, half3(0.3, 0.5, 0.2)).xxx * half3(0.30, 0.13, 0.09), land);
                // Whole countries smoulder. Along the edges they burn, and the cities burn brightest.
                float front = a - 0.47 + 0.07 * sin(t * 0.21);
                float edge = exp(-front * front * 900.0) * land, inside = smoothstep(0.0, 0.10, front) * land;
                float flicker = 0.75 + 0.25 * sin(t * 7.0 + b * 30.0);
                c += _Fire.rgb * (edge * (0.35 + 1.3 * b) + inside * b * b * 0.30 + detail.g * 0.9 * flicker) * (0.85 + 0.3 * _Beat);
                float deep = abs(NVFbm(s * 3.4 + 14.0, 5) - 0.48);
                float crack = exp(-deep * deep * lerp(42000.0, 5200.0, _Crush)) * smoothstep(0.02, 0.4, _Crush + 0.10 + 0.06 * _Beat);
                c += _Fire.rgb * crack * (0.35 + 2.2 * _Crush);
                half smoke = smoothstep(0.25, 0.85, detail.r) * 0.75;
                c = lerp(c, half3(0.035, 0.010, 0.008), smoke * (1.0 - 0.6 * crack));
                float rim = 1.0 - saturate(dot(n, v));
                c += half3(1.0, 0.055, 0.02) * (pow(rim, 3.0) * (1.1 + 0.6 * _Beat) + rim * 0.05);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
