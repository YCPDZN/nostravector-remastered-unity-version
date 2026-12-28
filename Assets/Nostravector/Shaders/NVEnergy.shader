Shader "Nostravector/Energy"
{
    // Light without a surface: jet flames (red vertex channel runs from nozzle to tip), streaks behind a blow, and lamps.
    Properties
    {
        [HDR] _Hot ("Core", Color) = (0.7, 0.95, 1, 1)
        [HDR] _Cool ("Tip", Color) = (0.1, 0.35, 1, 1)
        _Kind ("0 flame, 1 streak, 2 lamp", Float) = 0
        _Power ("Power", Range(0, 4)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend One One
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Hot, _Cool; float _Kind, _Power;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; half4 c : COLOR; float2 uv : TEXCOORD2; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); o.c = i.c; o.uv = i.uv; return o; }
            half4 frag(V i) : SV_Target
            {
                if (_Kind > 1.5) return half4(NVCalm(_Hot.rgb * _Power), 0);
                if (_Kind > 0.5)
                {
                    float edge = saturate(1.0 - abs(i.uv.y * 2.0 - 1.0));
                    return half4(NVCalm(lerp(_Cool.rgb, _Hot.rgb, edge * edge) * edge * i.c.a * _Power), 0);
                }
                float t = i.c.r, face = abs(dot(normalize(i.n), normalize(_WorldSpaceCameraPos - i.ws)));
                float flick = 0.65 + 0.7 * NVNoise(float3(i.ws.xz * 22.0, i.ws.y * 9.0 + _Time.y * 34.0));
                float body = pow(face, 1.6) * pow(1.0 - t, 1.5) * flick, core = pow(face, 5.0) * pow(1.0 - t, 3.5) * 2.2;
                return half4(NVCalm((lerp(_Hot.rgb, _Cool.rgb, saturate(t * 1.6)) * body + _Hot.rgb * core) * _Power), 0);
            }
            ENDHLSL
        }
    }
}
