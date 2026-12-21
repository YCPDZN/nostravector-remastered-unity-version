Shader "Nostravector/Vector Field"
{
    // A swarm of light points around the planet. Every menu entry has its own formation;
    // the field flies between them. Shape ids match FieldShape in VectorField.cs.
    Properties
    {
        [HDR] _Silver ("Silver", Color) = (0.72, 0.77, 0.86, 1)
        [HDR] _Blue ("Blue", Color) = (0.34, 0.60, 1.0, 1)
        [HDR] _Ember ("Ember", Color) = (1.0, 0.56, 0.28, 1)
        _Brightness ("Brightness", Float) = 1
        _Size ("Point size (px at 1080p)", Float) = 1.35
        _Sun ("Star direction", Vector) = (-0.62, 0.40, -0.67, 0)
        _ShapeA ("Shape A", Float) = 0
        _ShapeB ("Shape B", Float) = 0
        _Blend ("Blend", Range(0,1)) = 0
        _Burst ("Burst", Float) = 0
        _Clock ("Clock", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent-80" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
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
                half4 _Silver, _Blue, _Ember; float4 _Sun;
                float _Brightness, _Size, _ShapeA, _ShapeB, _Blend, _Burst, _Clock;
            CBUFFER_END
            struct A { float4 corner : POSITION; float4 h : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half3 col : TEXCOORD1; };

            float3 RotX(float3 p, float a) { float s, c; sincos(a, s, c); return float3(p.x, p.y * c - p.z * s, p.y * s + p.z * c); }
            float3 RotY(float3 p, float a) { float s, c; sincos(a, s, c); return float3(p.x * c + p.z * s, p.y, -p.x * s + p.z * c); }
            float3 RotZ(float3 p, float a) { float s, c; sincos(a, s, c); return float3(p.x * c - p.y * s, p.x * s + p.y * c, p.z); }

            // xyz: position in planet radii, z toward the viewer. w: brightness.
            float4 Shape(int id, float4 h, float t)
            {
                if (id == 1) // route: trails on inclined orbits
                {
                    float k = floor(h.x * 9.0), r = 1.20 + k * 0.145;
                    float dirn = frac(k * 0.5) > 0.25 ? 1.0 : -1.0;
                    float a = 6.28318 * h.y + dirn * t * (0.42 / pow(r, 1.5));
                    float tail = frac(h.y * 2.0 + k * 0.37);
                    float3 p = float3(cos(a) * r, (h.z - 0.5) * 0.008, sin(a) * r);
                    p = RotZ(RotX(p, 1.25 + 0.16 * sin(k * 2.4)), -0.95 + k * 0.23);
                    return float4(p, 0.08 + 1.5 * pow(dirn > 0 ? tail : 1.0 - tail, 7.0));
                }
                if (id == 2) // gate: spiral pouring into the eclipse
                {
                    float x = frac(h.x - t * 0.035);
                    float r = 1.07 + 1.75 * x * x;
                    float arm = floor(h.w * 5.0) * 1.25664;
                    float spread = (h.y - 0.5) * (h.z < 0.55 ? 0.34 : 5.6);
                    float a = arm + 2.5 * log(r) * 2.0 + spread + t * 0.10;
                    float3 p = float3(cos(a) * r, sin(a) * r, (r - 1.0) * 0.55 + (h.z - 0.5) * 0.05);
                    return float4(RotX(p, 0.16), (0.35 + 1.4 * exp(-(r - 1.07) * 5.0)) * smoothstep(0.0, 0.06, x) * smoothstep(1.0, 0.75, x));
                }
                if (id == 3) // lattice: calibration grid
                {
                    float g = 0.62; float3 c = floor(float3(h.x, h.y, frac(h.x * 57.0)) * 7.0) - 3.0;
                    float ax = floor(h.w * 3.0); float s = (h.z * 2.0 - 1.0) * 3.0;
                    s = lerp(s, round(s), 0.35);
                    if (ax < 0.5) c.x = s; else if (ax < 1.5) c.y = s; else c.z = s;
                    float3 p = RotX(RotY(c * g, 0.62 + t * 0.035), 0.42);
                    float node = 1.0 - saturate(abs(s - round(s)) * 9.0);
                    return float4(p, 0.16 + 0.8 * node);
                }
                if (id == 4) // chart: a second, larger sky of meridians
                {
                    float3 p; float R = 1.52, b;
                    if (h.w < 0.5) { float la = (floor(h.x * 11.0) - 5.0) * 0.2618, lo = 6.28318 * h.y; p = float3(cos(la) * cos(lo), sin(la), cos(la) * sin(lo)); b = 0.42; }
                    else if (h.w < 0.8) { float lo = floor(h.x * 24.0) * 0.2618, la = (h.y - 0.5) * 2.88; p = float3(cos(la) * cos(lo), sin(la), cos(la) * sin(lo)); b = 0.42; }
                    else { float y = h.x * 2.0 - 1.0, a = 6.28318 * h.y; p = float3(sqrt(1.0 - y * y) * cos(a), y, sqrt(1.0 - y * y) * sin(a)); b = 1.5 * h.z * h.z; }
                    return float4(RotZ(RotY(p * R, t * 0.03), 0.35), b);
                }
                if (id == 5) // adrift: the field lets go
                {
                    float3 p = float3((h.x - 0.5) * 7.0, (frac(h.y - t * 0.006) - 0.5) * 4.6, (h.z - 0.5) * 3.0 + 0.6);
                    p.xy += 0.12 * float2(sin(t * 0.21 + h.w * 40.0), cos(t * 0.17 + h.x * 40.0));
                    return float4(p, 0.25 + 1.5 * h.w * h.w * h.w);
                }
                // 0 ring
                float q = pow(h.x, 0.78), r0 = 1.34 + 1.10 * q;
                r0 += r0 > 1.80 ? 0.085 : 0.0;
                float a0 = 6.28318 * h.y + t * 0.055 / pow(r0, 1.5);
                float dens = 0.55 + 0.45 * sin(r0 * 61.0) * sin(r0 * 23.0 + 1.7);
                float3 p0 = float3(cos(a0) * r0, (h.z - 0.5) * 0.010, sin(a0) * r0);
                p0 = RotZ(RotX(p0, -0.30), 0.15);
                return float4(p0, 0.22 + 1.0 * dens * dens);
            }

            V vert(A i)
            {
                V o = (V)0;
                float4 h = i.h;
                if (frac(h.w * 91.7 + h.x * 13.3) > _NVDetail.y) { o.cs = float4(2, 2, 2, 1); return o; }
                float3 c = TransformObjectToWorld(float3(0,0,0));
                float R = length(TransformObjectToWorldDir(float3(1,0,0), false));
                float3 r, u, f; NVFacingBasis(c, r, u, f);

                float t = _Clock;
                float4 a = Shape((int)_ShapeA, h, t), b = Shape((int)_ShapeB, h, t);
                float k = saturate(_Blend * 1.7 - 0.7 * frac(h.w * 37.0 + h.z));
                k = k * k * (3.0 - 2.0 * k);
                float4 s = lerp(a, b, k);
                float mid = k * (1.0 - k) * 4.0;
                float3 sw = float3(sin(h.x * 37.0 + t), sin(h.y * 41.0 - t * 1.3), sin(h.z * 43.0 + t * 0.7));
                s.xyz += sw * mid * 0.16 + cross(normalize(s.xyz + 1e-3), float3(0.2, 0.9, 0.3)) * mid * 0.22;
                float bl = length(s.xy);
                s.xy *= 1.0 + _Burst * (0.2 + h.z) ; s.z += _Burst * (1.0 + 3.0 * h.x);

                float3 sun = normalize(_Sun.xyz);
                float hid = smoothstep(0.985, 1.005, length(s.xy)) + step(0.0, s.z) * step(1.0, length(s.xyz));
                float along = dot(s.xyz, -sun);
                float axis = length(s.xyz + sun * along);
                float shade = along > 0.0 ? lerp(0.50, 1.0, smoothstep(0.85, 1.10, axis)) : 1.0;
                float2 sd = normalize(sun.xy);
                float toward = pow(saturate(dot(s.xy / max(bl, 1e-3), sd) * 0.5 + 0.5), 2.0);
                float glow = 0.42 + 1.5 * toward;

                float3 ws = c + (r * s.x + u * s.y + f * s.z) * R;
                float4 cs = TransformWorldToHClip(ws);
                float big = pow(frac(h.y * 113.0 + h.z * 7.0), 14.0);
                float px = _Size * (0.75 + 0.6 * frac(h.x * 71.0) + 1.2 * big) * _ScreenParams.y / 1080.0;
                float grow = max(px, 1.4);
                cs.xy += i.corner.xy * grow * 2.0 / _ScreenParams.xy * cs.w;
                float pick = frac(h.z * 53.0 + h.w * 17.0);
                half3 tint = pick < 0.075 ? _Ember.rgb * 1.5 : (pick < 0.24 ? _Blue.rgb * 1.2 : _Silver.rgb);
                float tw = 0.8 + 0.2 * sin(t * (1.0 + 4.0 * h.x) + 50.0 * h.y);
                float3 v = ws - _WorldSpaceCameraPos;
                float bright = s.w * glow * shade * saturate(hid) * tw * (1.0 + 1.6 * big) * (px * px) / (grow * grow) * (1.0 - NVFogAmount(v));
                o.col = tint * bright * _Brightness * 0.62 * (1.0 + 0.5 * mid);
                o.cs = cs; o.uv = i.corner.xy;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                float d = dot(i.uv, i.uv);
                return half4(i.col * saturate(1.0 - d) * (1.0 + 1.2 * exp(-d * 6.0)), 0);
            }
            ENDHLSL
        }
    }
}
