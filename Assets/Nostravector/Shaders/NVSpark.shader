Shader "Nostravector/Space Fire"
{
    // Everything in space that is light and not a thing: the plume of an engine, a shield that is struck, the ball of fire where a ship was,
    // and the walls of the way between two stars.
    Properties
    {
        [HDR] _Hot ("Core", Color) = (0.7, 0.95, 1, 1)
        [HDR] _Cool ("Edge", Color) = (0.1, 0.35, 1, 1)
        _Kind ("0 plume, 1 shield, 2 fireball, 3 tunnel", Float) = 0
        _Power ("Power", Range(0, 4)) = 1
        _Age ("Age", Range(0, 1)) = 0
        _Hit ("Where it was struck (in its own space), w: how long ago", Vector) = (0, 0, 1, 1)
        _Seed ("Seed", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" "IgnoreProjector"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha, Zero One
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Hot, _Cool, _Hit; float _Kind, _Power, _Age, _Seed;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float3 os : TEXCOORD2; float2 uv : TEXCOORD3; };
            V vert(A i)
            {
                V o;
                float3 p = i.pos.xyz;
                if (_Kind > 1.5 && _Kind < 2.5) p *= 0.70 + 0.62 * NVFbm(p * 2.3 + _Seed + _Age * 1.4, 3);
                o.os = i.pos.xyz; o.ws = TransformObjectToWorld(p); o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv;
                return o;
            }

            // Distance to the nearest edge of a honeycomb
            float Comb(float2 p)
            {
                const float2 s = float2(1.0, 1.7320508);
                float2 a = fmod(abs(p + 100.0 * s), s) - s * 0.5, b = fmod(abs(p + 100.0 * s + s * 0.5), s) - s * 0.5, g = abs(dot(a, a) < dot(b, b) ? a : b);
                return 0.5 - max(g.x, dot(g, s * 0.5));
            }

            half4 frag(V i, FRONT_FACE_TYPE side : FRONT_FACE_SEMANTIC) : SV_Target
            {
                float3 v = normalize(_WorldSpaceCameraPos - i.ws);
                float face = abs(dot(normalize(i.n), v));
                if (_Kind < 0.5)
                {
                    // uv.y runs from the nozzle to the tip. Diamonds stand in it, and it frays.
                    float t = i.uv.y, a = i.uv.x * 6.2831853;
                    float n = NVNoise(float3(cos(a) * 2.0, sin(a) * 2.0, t * 5.0 - _Time.y * 17.0) + _Seed), n2 = NVNoise(float3(cos(a) * 5.0, sin(a) * 5.0, t * 11.0 - _Time.y * 29.0) + _Seed);
                    float body = pow(face, 1.7) * pow(saturate(1.0 - t), 1.6) * (0.55 + 0.65 * n + 0.35 * n2), core = pow(face, 5.0) * pow(saturate(1.0 - t * 1.25), 2.2);
                    float diamond = pow(saturate(0.5 + 0.5 * cos(t * 26.0)), 6.0) * core * exp(-t * 3.0);
                    float3 c = _Cool.rgb * body * 1.5 + _Hot.rgb * (core * 2.4 + diamond * 3.0);
                    return half4(c * _Power, 0);
                }
                if (_Kind < 1.5)
                {
                    // Only seen while it holds something off: a wave that runs away from where it was struck, through a honeycomb
                    float3 p = normalize(i.os), h = normalize(_Hit.xyz);
                    float far = acos(clamp(dot(p, h), -1.0, 1.0)), age = saturate(_Hit.w), wave = exp(-pow((far - age * 2.6) * 5.0, 2.0)) * (1.0 - age), spot = exp(-far * far * 14.0) * (1.0 - age) * (1.0 - age);
                    float3 q = abs(p);
                    float2 g = (q.x > q.y && q.x > q.z ? p.zy : (q.y > q.z ? p.xz : p.xy)) * 11.0;
                    float line_ = smoothstep(0.10, 0.02, Comb(g)), rim = pow(1.0 - face, 2.5) * (1.0 - age);
                    float3 c = _Cool.rgb * (rim * 0.55 + wave * (0.35 + 1.5 * line_)) + _Hot.rgb * spot * (1.0 + line_);
                    return half4(c * _Power, 0);
                }
                if (_Kind < 2.5)
                {
                    float3 p = normalize(i.os);
                    float n = NVFbm(p * 2.6 + _Seed + float3(0.0, _Age * 1.6, 0.0), 5), heat = saturate((n * 1.9 - 0.32) * (1.15 - _Age * 1.25) + 0.25 * (1.0 - _Age));
                    float hole = smoothstep(_Age * 1.05 - 0.28, _Age * 1.05 + 0.05, n + 0.10), soft = smoothstep(0.0, 0.42, face);
                    float3 c = lerp(float3(0.030, 0.022, 0.020), _Cool.rgb, smoothstep(0.12, 0.45, heat));
                    c = lerp(c, _Hot.rgb, smoothstep(0.42, 0.80, heat));
                    float a = hole * soft * saturate((1.0 - _Age) * 3.0);
                    c *= 0.12 + 3.6 * heat * heat * _Power;
                    return half4(c * a, a * 0.92);
                }
                {
                    float a = i.uv.x, z = i.uv.y;
                    float n = NVNoise(float3(cos(a * 6.2831853) * 7.0, sin(a * 6.2831853) * 7.0, z * 2.2 + _Time.y * 5.5)), n2 = NVNoise(float3(cos(a * 6.2831853) * 26.0, sin(a * 6.2831853) * 26.0, z * 1.1 + _Time.y * 8.0));
                    float s = pow(saturate(n2 * 1.25), 7.0) * 2.2 + pow(saturate(n), 3.0) * 0.55, ends = smoothstep(0.0, 0.18, z) * smoothstep(1.0, 0.72, z);
                    return half4(lerp(_Cool.rgb, _Hot.rgb, saturate(n2 * n2 * 1.3)) * s * ends * _Power, 0);
                }
            }
            ENDHLSL
        }
    }
}
