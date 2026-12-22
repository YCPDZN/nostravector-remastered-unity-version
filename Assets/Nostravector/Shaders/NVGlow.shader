Shader "Nostravector/Glow"
{
    // Soft light. A quad turns to the camera; _Points = 1 draws a mesh of stars instead (PrologueMeshes.Stars), sized in pixels.
    Properties
    {
        [HDR] _Color ("Colour", Color) = (1, 0.8, 0.6, 1)
        _Core ("Bright core", Range(0, 8)) = 2
        [Toggle] _Points ("Star mesh", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("Depth test", Float) = 4
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Blend One One
            ZWrite Off Cull Off ZTest [_ZTest]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color; float _Core, _Points;
            CBUFFER_END
            struct A { float4 pos : POSITION; half4 c : COLOR; float4 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            V vert(A i)
            {
                V o;
                if (_Points > 0.5)
                {
                    // uv.xy: corner, uv.z: size as a fraction of the galaxy's radius
                    float3 ws = TransformObjectToWorld(i.pos.xyz);
                    float R = length(TransformObjectToWorldDir(float3(1, 0, 0), false));
                    float4 cs = TransformWorldToHClip(ws);
                    float px = i.uv.z * R * abs(UNITY_MATRIX_P._m11) * _ScreenParams.y * 0.5 / max(cs.w, 0.01);
                    float shown = clamp(px, 1.1, 26.0);
                    cs.xy += i.uv.xy * shown * 2.0 / _ScreenParams.xy * cs.w;
                    float light = min(px * px / (shown * shown), 3.0);
                    o.cs = cs; o.uv = i.uv.xy;
                    o.c = half4(i.c.rgb * _Color.rgb * light * smoothstep(0.002, 0.02, cs.w / R), 1);
                }
                else
                {
                    float3 c = TransformObjectToWorld(float3(0, 0, 0)), r, u, f;
                    NVFacingBasis(c, r, u, f);
                    float size = length(TransformObjectToWorldDir(float3(1, 0, 0), false));
                    o.uv = i.pos.xy * 2.0;
                    o.cs = TransformWorldToHClip(c + (r * o.uv.x + u * o.uv.y) * size);
                    o.c = _Color;
                }
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half d = saturate(1.0 - length(i.uv));
                half g = d * d * d + _Core * pow(d, 14.0);
                return half4(i.c.rgb * i.c.a * g, 0);
            }
            ENDHLSL
        }
    }
}
