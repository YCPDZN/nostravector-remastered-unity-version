Shader "Nostravector/Mote"
{
    Properties { [HDR] _Color ("Color", Color) = (0.6, 0.68, 0.8, 1) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Color; CBUFFER_END
            struct A { float4 pos : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            V vert(A i)
            {
                V o; float3 ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(ws);
                float3 v = ws - _WorldSpaceCameraPos; float d = length(v);
                float s = pow(saturate(dot(v / d, _NVSunDir.xyz)), 3.0);
                o.c = i.c * _Color * (0.25 + 1.6 * s) * saturate((d - 0.6) * 0.8); o.uv = i.uv * 2.0 - 1.0; return o;
            }
            half4 frag(V i) : SV_Target
            {
                half g = saturate(1.0 - dot(i.uv, i.uv)); return half4(i.c.rgb * i.c.a * g * g, 0);
            }
            ENDHLSL
        }
    }
}
