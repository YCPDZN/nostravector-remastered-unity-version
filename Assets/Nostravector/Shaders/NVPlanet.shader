Shader "Nostravector/Eclipsed Planet"
{
    Properties
    {
        [HDR] _Ice ("Ice", Color) = (0.62, 0.68, 0.78, 1)
        [HDR] _Rust ("Fractures", Color) = (0.20, 0.17, 0.17, 1)
        [HDR] _Air ("Atmosphere", Color) = (0.36, 0.56, 1.0, 1)
        [HDR] _Star ("Star glint", Color) = (1.0, 0.74, 0.50, 1)
        _Sun ("Star direction (screen xy, toward viewer z)", Vector) = (-0.62, 0.40, -0.67, 0)
        _AirPower ("Atmosphere strength", Range(0, 4)) = 1.0
        _Glint ("Glint strength", Range(0, 4)) = 1.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent-100" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Ice, _Rust, _Air, _Star; float4 _Sun; float _AirPower, _Glint;
            CBUFFER_END
            #define EXTENT 3.0
            // How many octaves the ice gets.
            #ifdef NV_PHONE
            #define FEW 2
            #define MANY 3
            #else
            #define FEW 4
            #define MANY 5
            #endif
            struct A { float4 pos : POSITION; };
            struct V { float4 cs : SV_POSITION; float2 p : TEXCOORD0; float3 ws : TEXCOORD1; };
            V vert(A i)
            {
                V o;
                float3 c = TransformObjectToWorld(float3(0,0,0));
                float R = length(TransformObjectToWorldDir(float3(1,0,0), false));
                float3 r, u, f; NVFacingBasis(c, r, u, f);
                o.p = i.pos.xy * 2.0 * EXTENT;
                o.ws = c + (r * o.p.x + u * o.p.y) * R;
                o.cs = TransformWorldToHClip(o.ws);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                float3 sun = normalize(_Sun.xyz);
                float2 sd = normalize(sun.xy);
                float r = length(i.p);
                float aa = fwidth(r) + 1e-5;
                float disc = 1.0 - smoothstep(1.0 - aa, 1.0 + aa, r);
                float2 dir = i.p / max(r, 1e-4);
                float facing = dot(dir, sd) * 0.5 + 0.5;
                half3 col = 0;

                if (disc > 0.001)
                {
                    float3 n = float3(i.p, sqrt(saturate(1.0 - r * r)));
                    float ndl = dot(n, sun);
                    float sunlit = smoothstep(-0.10, 0.55, ndl);
                    if (ndl > -0.12)
                    {
                        float a = _Time.y * 0.0045, s, co; sincos(a, s, co);
                        float3 q = float3(n.x * co + n.z * s, n.y, -n.x * s + n.z * co);
                        q = q.yxz;
                        float3 w = float3(NVFbm(q * 2.1 + 4.0, FEW), NVFbm(q * 2.1 + 9.0, FEW), NVFbm(q * 2.1 + 14.0, FEW));
                        float base = NVFbm(q * 3.2 + w * 2.4, MANY);
                        float cr = 1.0 - abs(NVFbm(q * 5.5 + w * 3.0 + 21.0, MANY) * 2.0 - 0.97);
                        cr = smoothstep(0.90, 1.0, cr);
                        float cr2 = 1.0 - abs(NVNoise(q * 9.0 + w * 5.0) * 2.0 - 1.0);
                        cr = saturate(cr + 0.5 * smoothstep(0.94, 1.0, cr2));
                        half3 alb = _Ice.rgb * (0.35 + 1.0 * base);
                        alb = lerp(alb, _Rust.rgb, cr * 0.75);
                        // cheap relief: darken by the noise slope along the light
                        float rel = NVFbm((q + sun.yxz * 0.02) * 3.2 + w * 2.4, MANY) - base;
                        col += alb * sunlit * saturate(1.0 - rel * 7.0 * (1.0 - sunlit * 0.6)) * 1.15;
                    }
                    float rim = 1.0 - n.z;
                    col += _Air.rgb * (pow(rim, 5.0) * 0.9 * pow(facing, 2.0) + pow(rim, 2.2) * 0.010) * _AirPower;
                }

                // scattering shell outside the limb
                float h = max(r - 1.0, 0.0);
                float shell = exp(-h * 46.0) * 1.1 + exp(-h * 11.0) * 0.16 + exp(-h * 3.2) * 0.022;
                half3 airCol = lerp(_Air.rgb, half3(0.95, 0.93, 0.95), pow(facing, 14.0) * 0.75);
                half3 outer = airCol * shell * (0.018 + pow(facing, 3.2)) * _AirPower;
                float edge = saturate((EXTENT - r) * 0.8);
                col += outer * (1.0 - disc) * edge * edge;

                // the star, just clearing the limb
                float2 g = i.p - sd * 1.004;
                float gd = length(g);
                float clearLimb = smoothstep(-0.020, 0.012, r - 1.0);
                float breathe = 1.0 + 0.04 * sin(_Time.y * 0.9);
                half3 star = _Star.rgb * (exp(-gd * gd * 1500.0) * 26.0 * clearLimb + exp(-gd * 17.0) * 0.95 + exp(-gd * 4.2) * 0.085);
                star += half3(0.62, 0.78, 1.0) * exp(-abs(g.y) * 240.0) * exp(-abs(g.x) * 2.6) * 0.42;
                col += star * _Glint * breathe * edge;

                float3 v = i.ws - _WorldSpaceCameraPos;
                half f = NVFogAmount(normalize(v) * min(length(v), 5000.0));
                col = col * (1.0 - f) + NVFogTint(normalize(v)) * f * disc;
                return half4(col, disc);
            }
            ENDHLSL
        }
    }
}
