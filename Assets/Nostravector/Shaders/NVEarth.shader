Shader "Nostravector/Earth"
{
    // Drawn on a cube around the camera; the globe is wherever the object is, scaled to its radius and turned by its rotation.
    Properties
    {
        [NoScaleOffset] _Day ("Day side", 2D) = "black" {}
        [NoScaleOffset] _Detail ("Detail (R cloud, G city lights, B height)", 2D) = "black" {}
        _Sun ("Direction toward the sun", Vector) = (0.6, 0.2, -0.7, 0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent-90" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            TEXTURE2D(_Day); SAMPLER(sampler_Day);
            TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
            CBUFFER_START(UnityPerMaterial)
                float4 _Sun;
            CBUFFER_END
            #define NV_EARTH
            #include "NVPrologue.hlsl"
            struct V { float4 cs : SV_POSITION; float3 ray : TEXCOORD0; };
            V vert(float4 pos : POSITION)
            {
                V o; o.ray = pos.xyz * 20.0; o.cs = TransformWorldToHClip(_WorldSpaceCameraPos + o.ray); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float3 ro = TransformWorldToObject(_WorldSpaceCameraPos), rd = normalize(mul((float3x3)unity_WorldToObject, i.ray));
                float3 sun = normalize(mul((float3x3)unity_WorldToObject, _Sun.xyz));
                return NVGlobe(ro, rd, sun, NVDither(i.cs.xy));
            }
            ENDHLSL
        }
    }
}
