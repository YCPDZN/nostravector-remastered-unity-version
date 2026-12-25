Shader "Nostravector/Earth In Hand"
{
    // The Earth between Thomas Hawthorne's hands on the menu of Chapter III, in its own colours: seas, land, ice and drifting clouds, and no side
    // of it dark. The burning one of the villain's menu is NVHeldWorld.shader.
    Properties
    {
        [NoScaleOffset] _Day ("Day side", 2D) = "black" {}
        [NoScaleOffset] _Detail ("Detail (R cloud, G city lights, B height)", 2D) = "black" {}
        _Sun ("Direction toward the light", Vector) = (-0.5, 0.45, -0.74, 0)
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
            TEXTURE2D(_Day); SAMPLER(sampler_Day);
            TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
            CBUFFER_START(UnityPerMaterial)
                float4 _Sun;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float3 ws : TEXCOORD2; };
            V vert(A i)
            {
                V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws);
                o.at = i.pos.xyz; o.n = TransformObjectToWorldNormal(i.n); return o;
            }

            float2 Place(float3 s) { return float2(atan2(s.x, -s.z) * 0.15915494 + 0.5, asin(clamp(s.y, -1.0, 1.0)) * 0.31830989 + 0.5); }

            half4 frag(V i) : SV_Target
            {
                float3 s = normalize(i.at), n = normalize(i.n), v = normalize(_WorldSpaceCameraPos - i.ws), sun = normalize(_Sun.xyz);
                // From the ball and not from the picture: at the date line the picture jumps from one end to the other.
                float lod = max(0.0, log2(length(fwidth(s)) * (2048.0 * 0.15915494)));
                float2 uv = Place(s);
                float3 day = SAMPLE_TEXTURE2D_LOD(_Day, sampler_Day, uv, lod).rgb;
                float high = SAMPLE_TEXTURE2D_LOD(_Detail, sampler_Detail, uv, lod).b;
                // The clouds drift ahead of the ground, once around in ten minutes.
                float a = _Time.y * 0.0105, ca = cos(a), sa = sin(a);
                float cloud = SAMPLE_TEXTURE2D_LOD(_Detail, sampler_Detail, Place(float3(s.x * ca - s.z * sa, s.y, s.x * sa + s.z * ca)), lod).r;
                cloud = smoothstep(0.16, 0.90, cloud) * 0.80;

                float mu = dot(n, sun), light = lerp(0.34, 1.0, smoothstep(-0.45, 0.80, mu));
                float ice = smoothstep(0.55, 0.85, min(day.r, day.b)), water = saturate((day.b - day.r * 1.25) * 9.0) * (1.0 - ice);
                float3 c = day * (1.12 + 0.25 * high * (1.0 - water));
                float glint = pow(saturate(dot(n, normalize(sun + v))), 60.0) * water * (1.0 - cloud);
                c = lerp(c, float3(0.80, 0.84, 0.88), cloud) * light + float3(1.0, 0.94, 0.84) * glint * 0.30;

                // Air: a thin blue veil that thickens toward the edge.
                float rim = 1.0 - saturate(dot(n, v)), air = rim * rim * rim;
                c = lerp(c, float3(0.16, 0.42, 0.95) * (0.45 + 0.85 * light), saturate(air * 0.85 + rim * 0.05));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
