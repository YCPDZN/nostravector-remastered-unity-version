Shader "Nostravector/Polar Sky"
{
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
            #define NV_POLAR_SKY
            #include "NVPrologue.hlsl"
            struct V { float4 cs : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(float4 pos : POSITION) { V o; o.cs = TransformObjectToHClip(pos.xyz); o.dir = pos.xyz; return o; }
            half4 frag(V i) : SV_Target
            {
                float3 rd = normalize(i.dir);
                return half4(NVApplyFog(NVPolarSky(rd, NVDither(i.cs.xy)), _WorldSpaceCameraPos + rd * 5000.0), 1);
            }
            ENDHLSL
        }
    }
}
