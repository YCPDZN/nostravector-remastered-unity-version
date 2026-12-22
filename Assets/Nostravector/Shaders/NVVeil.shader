Shader "Nostravector/Snow Veil"
{
    // Sheets of blown powder at set distances from the camera, from PrologueMeshes.Veils (z holds the distance).
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            #define NV_VEIL
            #include "NVPrologue.hlsl"
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float depth : TEXCOORD1; };
            V vert(float4 pos : POSITION)
            {
                V o; o.depth = pos.z;
                float3 view = float3(pos.x / UNITY_MATRIX_P._m00, pos.y / abs(UNITY_MATRIX_P._m11), 1.0) * pos.z * float3(1.25, 1.25, 1.0);
                float3x3 m = (float3x3)UNITY_MATRIX_V;
                o.ws = _WorldSpaceCameraPos + m[0] * view.x + m[1] * view.y - m[2] * view.z;
                o.cs = TransformWorldToHClip(o.ws); return o;
            }
            half4 frag(V i) : SV_Target { return NVVeilSheet(i.ws, i.depth, i.depth * 0.37); }
            ENDHLSL
        }
    }
}
