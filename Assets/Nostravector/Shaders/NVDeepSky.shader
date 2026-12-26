Shader "Nostravector/Deep Sky"
{
    // Space between the worlds of one system: stars all around, the Milky Way as a band with its lanes of dust, and a nebula in the two
    // colours of this system, torn into threads and lit from within where it is thickest.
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
            // The scene is turned when somebody stands in a station or on a world, and the stars have to turn with it.
            float4 _NVSkyX, _NVSkyY, _NVSkyZ;
            struct A { float4 pos : POSITION; };
            struct V { float4 cs : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(A i)
            {
                V o;
                o.cs = TransformObjectToHClip(i.pos.xyz);
                float3 d = i.pos.xyz;
                o.dir = dot(_NVSkyX, _NVSkyX) > 0.5 ? float3(dot(_NVSkyX.xyz, d), dot(_NVSkyY.xyz, d), dot(_NVSkyZ.xyz, d)) : d;
                return o;
            }

            // The stars of the ridge (NVSky.shader), so the sky is still the same one.
            half3 Stars(float3 rd, float n, float size, float keep)
            {
                float3 id = floor(rd * n);
                float h = NVHash(id + n);
                if (h > keep) return 0;
                float3 o = float3(NVHash(id + 11.3), NVHash(id + 27.7), NVHash(id + 41.9)) * 0.5 + 0.25;
                float d = length(rd - normalize(id + o)), px = max(size, 0.00042), m = h / keep;
                float twinkle = 0.90 + 0.10 * sin(_Time.y * (0.6 + 1.6 * o.x) + 40.0 * o.y);
                half3 tint = m < 0.12 ? half3(1.0, 0.66, 0.40) : (m < 0.36 ? half3(0.52, 0.72, 1.0) : half3(0.88, 0.92, 1.0));
                return tint * exp(-d * d / (px * px)) * twinkle * (0.10 + 20.0 * pow(abs(o.z - 0.25), 4.0)) * (size * size) / (px * px);
            }

            half4 frag(V i) : SV_Target
            {
                float3 rd = normalize(i.dir), thick = normalize(_Where.xyz);
                float3 pole = normalize(float3(0.46, 0.80, -0.38));
                float across = dot(rd, pole) * 3.1, band = exp(-across * across);
                float3 q = rd * 1.9 + _Where.xyz * 5.0;
                #ifdef NV_PHONE
                float w = NVFbm(q, 2), a = NVFbm(q * 1.3 + w * 1.6, 3), b = a, lanes = w;
                #else
                float3 w3 = float3(NVFbm(q, 3), NVFbm(q + 4.7, 2), 0.0);
                w3.z = 0.94 - w3.x;
                float w = w3.x, a = NVFbm(q * 1.25 + w3 * 1.9, 5), b = NVFbm(q * 2.1 - w3.yzx * 1.6 + 9.0, 4), lanes = NVFbm(rd * 5.5 + w3 * 1.2 + 3.0, 4);
                #endif
                // Thick on one side of the sky, and torn into threads
                float side = saturate(dot(rd, thick) * 0.5 + 0.5), s2 = side * side;
                float cloud = smoothstep(0.34, 0.80, a) * (0.16 + 0.84 * s2), thread = pow(saturate(1.0 - abs(b * 2.0 - 0.94) * 1.25), 5.0) * cloud;
                float dust = smoothstep(0.62, 0.36, lanes), heart = pow(side, 9.0) * smoothstep(0.30, 0.75, a);
                float3 gas = lerp(_GasA.rgb, _GasB.rgb, smoothstep(0.34, 0.62, b));
                float3 c = _Dark.rgb * (1.0 + band * (3.0 + 9.0 * lanes * lanes) * dust) + float3(0.020, 0.017, 0.015) * band * band * smoothstep(0.42, 0.72, lanes);
                c += (gas * cloud * (0.5 + 1.1 * a) * lerp(0.35, 1.0, dust) + (gas * 1.7 + 0.012) * thread * 0.9 + (gas * 2.0 + float3(0.030, 0.022, 0.024)) * heart * 1.1) * _Where.w;
                float open = 1.0 - 0.55 * saturate(cloud * 1.2);
                c += (Stars(rd, 46.0, 0.00074, 0.045) * 3.0 + (Stars(rd, 90.0, 0.00054, 0.10 + 0.25 * band) * 1.1 + Stars(rd, 170.0, 0.00042, 0.09 + 0.50 * band * dust) * 0.7) * open) * _Stars;
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
