Shader "Nostravector/Galaxy"
{
    // Drawn on a cube around the camera; the galaxy is wherever the object is, scaled to its radius.
    Properties
    {
        [NoScaleOffset] _Map ("Map (RGB light, A dust)", 2D) = "black" {}
        _Gain ("Brightness", Range(0, 4)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent-100" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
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
            TEXTURE2D(_Map); SAMPLER(sampler_Map);
            CBUFFER_START(UnityPerMaterial)
                float _Gain;
            CBUFFER_END
            #define NV_GALAXY
            #include "NVPrologue.hlsl"
            struct V { float4 cs : SV_POSITION; float3 ray : TEXCOORD0; };
            V vert(float4 pos : POSITION)
            {
                V o; o.ray = pos.xyz * 20.0; o.cs = TransformWorldToHClip(_WorldSpaceCameraPos + o.ray); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float3 ro = TransformWorldToObject(_WorldSpaceCameraPos), rd = normalize(mul((float3x3)unity_WorldToObject, i.ray));
                return NVGalaxyMarch(ro, rd, NVDither(i.cs.xy), _Gain);
            }
            ENDHLSL
        }
    }
}
