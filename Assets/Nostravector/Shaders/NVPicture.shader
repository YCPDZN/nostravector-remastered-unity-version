Shader "Nostravector/Picture"
{
    // Something far away in the sky of a nightmare, as it was painted: a galaxy, a world on fire, the last light of an evening. It
    // shines by itself. A world can have air around it, which glows at its edge. Drawn after the stars, which would cover it otherwise.
    Properties
    {
        [NoScaleOffset] _BaseMap ("Picture", 2D) = "white" {}
        [HDR] _Tint ("Tint", Color) = (1, 1, 1, 1)
        [HDR] _Air ("Light at the edge", Color) = (0, 0, 0, 1)
        _Drift ("How fast it turns, in rounds a second", Float) = 0
        [Enum(Solid, 0, Added to the sky, 1)] _Onto ("Drawn", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Hidden side", Float) = 2
    }
    SubShader
    {
        Tags { "Queue"="Transparent-100" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend One [_Onto]
            ZWrite Off Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint, _Air; float _Drift, _Onto, _Cull;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; float3 n : TEXCOORD2; };
            V vert(A i)
            {
                V o;
                o.ws = TransformObjectToWorld(i.pos.xyz);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                o.uv = i.uv + float2(_Time.y * _Drift, 0.0);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half3 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _Tint.rgb;
                half edge = 1.0 - saturate(abs(dot(normalize(i.n), normalize(_WorldSpaceCameraPos - i.ws))));
                return half4(c + _Air.rgb * (edge * edge * edge), 1.0);
            }
            ENDHLSL
        }
    }
}
