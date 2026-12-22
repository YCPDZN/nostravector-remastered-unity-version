Shader "Nostravector/Footprints"
{
    // Darkens the snow or sand under it. Vertex alpha fades old prints.
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+60" }
        Pass
        {
            Blend DstColor Zero
            ZWrite Off Cull Off Offset -1, -1
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 pos : POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half a : TEXCOORD1; };
            V vert(A i)
            {
                V o;
                float3 ws = TransformObjectToWorld(i.pos.xyz);
                o.cs = TransformWorldToHClip(ws); o.uv = i.uv;
                o.a = i.c.a * saturate(2.2 - length(ws - _WorldSpaceCameraPos) / 40.0);
                return o;
            }
            float Boot(float2 p)
            {
                float2 toe = (p - float2(0.0, 0.30)) / float2(0.62, 0.62), heel = (p + float2(0.0, 0.58)) / float2(0.50, 0.34);
                return max(smoothstep(1.12, 0.72, length(toe)), smoothstep(1.15, 0.70, length(heel)));
            }
            half4 frag(V i) : SV_Target
            {
                float d = Boot(i.uv), rim = Boot(i.uv * 0.80) - d;
                float shade = 1.0 - (0.52 * d + 0.10 * Boot(i.uv + float2(0.22, 0.14)) * d) * i.a + rim * 0.22 * i.a;
                return half4(shade.xxx, 1);
            }
            ENDHLSL
        }
    }
}
