Shader "Nostravector/Star"
{
    // The face of a star: grains that boil, darker spots, and an edge that is redder than its middle.
    Properties
    {
        [HDR] _Hot ("Middle", Color) = (1, 0.9, 0.7, 1)
        [HDR] _Cool ("Edge", Color) = (1, 0.4, 0.1, 1)
        _Power ("Brightness", Float) = 6
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Hot, _Cool; float _Power;
            CBUFFER_END
            struct V { float4 cs : SV_POSITION; float3 os : TEXCOORD0; float3 ws : TEXCOORD1; float3 n : TEXCOORD2; };
            V vert(float4 pos : POSITION) { V o; o.ws = TransformObjectToWorld(pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.os = normalize(pos.xyz); o.n = TransformObjectToWorldDir(pos.xyz); return o; }
            half4 frag(V i) : SV_Target
            {
                float3 p = normalize(i.os), t = float3(0.0, _Time.y * 0.035, 0.0);
                float w = NVFbm(p * 4.0 + t, 3), grain = NVFbm(p * 21.0 + w * 3.0 + t * 3.0, 4), spot = smoothstep(0.62, 0.74, NVFbm(p * 3.1 + 11.0 - t * 0.3, 3));
                float face = saturate(dot(normalize(i.n), normalize(_WorldSpaceCameraPos - i.ws))), k = saturate(grain * 1.5 - 0.35);
                float3 c = lerp(_Cool.rgb, _Hot.rgb, saturate(face * 0.9 + 0.35 * k)) * (0.45 + 0.55 * sqrt(face)) * (0.62 + 0.85 * k);
                return half4(c * (1.0 - 0.72 * spot) * _Power, 1);
            }
            ENDHLSL
        }
    }
}
