Shader "Nostravector/Blizzard"
{
    // The whole storm is one mesh from PrologueMeshes.Flakes; the vertex shader keeps it blowing around the camera.
    SubShader
    {
        Tags { "Queue"="Transparent+20" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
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
            #define NV_FLAKES
            #include "NVPrologue.hlsl"
            struct A { float4 seed : POSITION; float4 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            V vert(A i)
            {
                V o; float3 ws;
                NVFlake(float4(i.seed.xyz, i.uv.z), i.uv.xy, _WorldSpaceCameraPos, -UNITY_MATRIX_V[2].xyz, 2.0 / (_ScreenParams.y * abs(UNITY_MATRIX_P._m11)), ws, o.c);
                o.cs = TransformWorldToHClip(ws); o.uv = i.uv.xy; return o;
            }
            half4 frag(V i) : SV_Target
            {
                half g = saturate(1.0 - dot(i.uv, i.uv)); return half4(i.c.rgb, i.c.a * g);
            }
            ENDHLSL
        }
    }
}
