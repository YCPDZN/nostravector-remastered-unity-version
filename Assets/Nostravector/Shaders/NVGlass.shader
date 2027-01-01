Shader "Nostravector/Glass"
{
    // Panes of windows and greenhouses: nearly nothing from the front, sky from the side, and the sun where it is caught.
    Properties
    {
        _BaseColor ("Colour", Color) = (0.62, 0.80, 0.82, 0.10)
    }
    SubShader
    {
        Tags { "Queue"="Transparent-10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            #include "NVPrologue.hlsl"
            #include "NVWorld.hlsl"
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target
            {
                float3 view = normalize(_WorldSpaceCameraPos - i.ws), N = normalize(i.n);
                N *= dot(N, view) < 0.0 ? -1.0 : 1.0;
                half rim = pow(1.0 - saturate(dot(N, view)), 5.0), sheen = 0.04 + 0.96 * rim;
                Light sun = GetMainLight();
                half3 col = SampleSH(reflect(-view, N)) * sheen + sun.color * pow(saturate(dot(N, normalize(sun.direction + view))), 420.0) * 2.0;
                half a = _BaseColor.a;
                col += NVOutdoors(_BaseColor.rgb, N, i.ws, 1.0, 0.8) * a;
                return half4(col, saturate(a + 0.6 * rim));
            }
            ENDHLSL
        }
    }
}
