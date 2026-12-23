Shader "Nostravector/Plan"
{
    // Something that is not built yet: a see-through shape, brighter towards its outline, with lines of light running up it.
    Properties
    {
        _BaseColor ("Colour", Color) = (0.35, 0.85, 1, 0.3)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Back
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target
            {
                half facing = saturate(dot(normalize(i.n), normalize(GetCameraPositionWS() - i.ws)));
                half rim = pow(1.0 - facing, 2.0), run = smoothstep(0.90, 1.0, frac(i.ws.y * 1.6 - _Time.y * 0.45));
                return half4(_BaseColor.rgb * (0.65 + 0.9 * rim + 0.5 * run), saturate(_BaseColor.a * (0.8 + 1.4 * rim + 0.7 * run)));
            }
            ENDHLSL
        }
    }
}
