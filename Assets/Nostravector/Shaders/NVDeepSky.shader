Shader "Nostravector/Deep Sky"
{
    // Space between the worlds of one system: stars all around, the Milky Way as a band, and clouds of gas in the two colours of this system.
    // The sky of the menu of Chapter III (NVQuietSky.shader) with more to it.
    Properties
    {
        [HDR] _Dark ("Space", Color) = (0.0028, 0.0042, 0.0085, 1)
        [HDR] _GasA ("Gas", Color) = (0.010, 0.060, 0.080, 1)
        [HDR] _GasB ("Other gas", Color) = (0.050, 0.018, 0.060, 1)
        _Where ("Which way the thickest gas is (xyz), and how much there is", Vector) = (0.4, 0.2, 0.8, 1)
        _Stars ("Star brightness", Range(0, 4)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Dark, _GasA, _GasB; float4 _Where; float _Stars;
            CBUFFER_END
            struct A { float4 pos : POSITION; };
            struct V { float4 cs : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(A i)
            {
                V o; o.cs = TransformObjectToHClip(i.pos.xyz); o.dir = i.pos.xyz; return o;
            }

            // The stars of the ridge (NVSky.shader), so the sky is still the same one.
            half3 Stars(float3 rd, float n, float size, float keep)
            {
                float3 id = floor(rd * n);
                float h = NVHash(id + n);
                if (h > keep) return 0;
                float3 o = float3(NVHash(id + 11.3), NVHash(id + 27.7), NVHash(id + 41.9)) * 0.5 + 0.25;
                float d = length(rd - normalize(id + o)), px = max(size, 0.00042), m = h / keep;
                float twinkle = 0.88 + 0.12 * sin(_Time.y * (0.6 + 1.6 * o.x) + 40.0 * o.y);
                half3 tint = m < 0.10 ? half3(1.0, 0.72, 0.48) : (m < 0.30 ? half3(0.60, 0.78, 1.0) : half3(0.86, 0.90, 1.0));
                return tint * exp(-d * d / (px * px)) * twinkle * (0.10 + 20.0 * pow(abs(o.z - 0.25), 4.0)) * (size * size) / (px * px);
            }

            half4 frag(V i) : SV_Target
            {
                float3 rd = normalize(i.dir);
                float across = dot(rd, normalize(float3(0.46, 0.80, -0.38))) * 3.1, band = exp(-across * across);
                float3 q = rd * 2.3 + _Where.xyz * 5.0;
                #ifdef NV_PHONE
                float a = NVFbm(q, 3), b = NVFbm(q * 1.7 + 9.0, 2), cloud = b;
                #else
                float a = NVFbm(q, 5), b = NVFbm(q * 1.7 + 9.0, 4), cloud = NVFbm(rd * 5.0 + 3.0, 5);
                #endif
                // Thick on one side of the sky, and torn into wisps
                float side = 0.30 + 0.70 * saturate(dot(rd, normalize(_Where.xyz)) * 0.5 + 0.5);
                float ga = smoothstep(0.40, 0.86, a) * side * side, gb = smoothstep(0.46, 0.90, b) * side;
                half3 c = _Dark.rgb * (1.0 + 7.0 * band * cloud * cloud) + (_GasA.rgb * (ga + 0.22 * side) + _GasB.rgb * gb * (0.35 + a)) * _Where.w;
                c += (Stars(rd, 46.0, 0.00074, 0.045) * 2.6 + Stars(rd, 90.0, 0.00054, 0.10 + 0.22 * band) + Stars(rd, 170.0, 0.00042, 0.09 + 0.45 * band) * 0.6) * _Stars;
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
