Shader "Nostravector/Storm Air"
{
    // The haze of a storm, over everything there is and thicker the farther it is. One sheet over the whole picture (PrologueMeshes.Veils).
    Properties
    {
        _Tint ("Colour", Vector) = (0.3, 0.3, 0.3, 1)
        _Offset ("How far the wind has come", Vector) = (0, 0, 0, 0)
        _Thick ("For every metre", Float) = 0.02
    }
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" "IgnoreProjector"="True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha, Zero One
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint, _Offset; float _Thick;
            CBUFFER_END
            float4 vert(float4 pos : POSITION) : SV_POSITION { return float4(pos.xy, UNITY_NEAR_CLIP_VALUE, 1.0); }
            half4 frag(float4 cs : SV_POSITION) : SV_Target
            {
                float2 uv = cs.xy / _ScaledScreenParams.xy;
                float raw = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                raw = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, raw);
                #endif
                float3 v = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP) - _WorldSpaceCameraPos;
                float far = length(v);
                float3 rd = v / max(far, 1e-4);
                far = min(far, 4000.0);
                // It comes in gusts: thick and thin patches drive past at two distances
                float n = NVFbm((_WorldSpaceCameraPos + rd * min(far, 13.0) - _Offset.xyz * 0.8) * 0.085, 3);
                float m = NVFbm((_WorldSpaceCameraPos + rd * min(far, 46.0) - _Offset.xyz * 0.9) * 0.030 + 17.0, 3);
                float k = _Thick * (0.45 + 0.75 * n + 0.65 * m);
                float a = 1.0 - exp(-k * max(far - 0.6, 0.0));
                return half4(_Tint.rgb * (0.70 + 0.35 * n + 0.35 * m), min(a, 0.985));
            }
            ENDHLSL
        }
    }
}
