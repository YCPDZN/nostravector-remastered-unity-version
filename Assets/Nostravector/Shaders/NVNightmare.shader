Shader "Nostravector/Nightmare"
{
    // What is behind a villain on the main menu, in place of the sky: red smoke, people who stand and wait, and eyes.
    // Everything is drawn on the picture ahead (+z). VillainMenu.cs moves it.
    Properties
    {
        [HDR] _Smoke ("Smoke", Color) = (0.20, 0.010, 0.006, 1)
        _Open ("How far the eyes are open", Range(0, 1)) = 1
        _Fear ("All of them awake and staring", Range(0, 1)) = 0
        _Near ("How close the people have come", Range(0, 1)) = 0
        _Beat ("Heartbeat", Range(0, 1)) = 0
        _Cold ("Thomas Hawthorne's: cyan instead of red, and nobody stands there", Range(0, 1)) = 0
        _Look ("What the eyes look at (xy), who stands in front (zw)", Vector) = (0, 0, 0.2, 0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Smoke; float4 _Look; float _Open, _Fear, _Near, _Beat, _Cold;
            CBUFFER_END
            struct A { float4 pos : POSITION; };
            struct V { float4 cs : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(A i)
            {
                V o; o.cs = TransformObjectToHClip(i.pos.xyz); o.dir = i.pos.xyz; return o;
            }

            float Murk(float2 p, float t)
            {
                #ifdef NV_PHONE
                return NVTile(p + float2(t * 0.3, -t)).x;
                #else
                return NVFbm(float3(p + float2(0.0, -t), t * 0.7), 5);
                #endif
            }

            // One size of eyes. Each has a square of the dark to itself; most squares stay empty.
            half3 Eyes(float2 p, float n, float keep, float seed)
            {
                float2 g = p * n, id = floor(g);
                float h = NVHash(float3(id, seed)), k = NVHash(float3(id + 7.7, seed)), m = NVHash(float3(id + 19.1, seed));
                if (h > keep) return 0;
                float r = 0.22 + 0.10 * k, a = (m - 0.5) * 0.7, t = _Time.y;
                float2 q = (g - id - 0.5 - (float2(k, m) - 0.5) * 0.28) / r;
                q = float2(q.x * cos(a) - q.y * sin(a), q.x * sin(a) + q.y * cos(a));
                float arch = 1.0 - q.x * q.x;
                if (arch <= 0.0) return 0;
                // They open for a while and close again, and now and then they blink.
                float up = smoothstep(0.42, 0.60, 0.5 + 0.5 * sin(t * (0.10 + 0.12 * m) + k * 40.0));
                float blink = frac(t * (0.09 + 0.10 * k) + m * 9.0);
                up *= smoothstep(0.0, 0.012, abs(blink - 0.5));
                up = max(up * _Open, _Fear);
                float top = up * arch * 0.62, low = -up * arch * 0.46;
                float inside = saturate(min(top - q.y, q.y - low) * r * 26.0 / n * 5.0);
                float2 c = clamp((_Look.xy - (id + 0.5) / n) * 1.1, -0.34, 0.34) * float2(1.0, 0.6);
                float2 e = q - c;
                float d = length(e), turn = atan2(e.y, e.x), pupil = lerp(0.20, 0.055, _Fear) + 0.012 * _Beat;
                half shade = smoothstep(0.0, 0.42, top - q.y) * smoothstep(0.0, 0.20, q.y - low) * (0.55 + 0.45 * arch);
                half3 white = half3(0.30, 0.21, 0.165) * shade;
                float vein = abs(sin(turn * 7.0 + 6.0 * NVNoise(float3(q * 4.0, h * 90.0)) + 2.5 * NVNoise(float3(q * 13.0, k * 60.0))));
                white = lerp(half3(0.26, 0.012, 0.008) * shade, white, saturate(vein * 4.5 + 0.75 - 0.95 * d));
                half3 iris = lerp(half3(0.62, 0.070, 0.012), half3(0.030, 0.002, 0.001), smoothstep(0.14, 0.38, d)) * (0.60 + 0.40 * sin(turn * 23.0 + 9.0 * NVNoise(float3(e * 14.0, h * 50.0)))) * (0.35 + 0.65 * shade);
                half3 col = lerp(iris, white, smoothstep(0.34, 0.40, d)) * smoothstep(pupil, pupil + 0.05, d);
                float2 s = e - float2(-0.11, 0.13);
                col += half3(0.75, 0.55, 0.45) * smoothstep(0.050, 0.015, length(s));
                return col * inside;
            }

            // People, as far as one can tell. They only move while nobody looks, so nobody ever sees them do it.
            half3 Crowd(half3 col, float2 p, float size, float base, float haze, float seed)
            {
                float2 g = float2(p.x / size + seed, (p.y - base) / size);
                float shape = 1.0, eyes = 0.0;
                for (int i = -1; i <= 1; i++)
                {
                    float id = floor(g.x) + i, h = NVHash(float3(id, seed, 3.1)), k = NVHash(float3(id, seed, 8.4));
                    if (h > 0.80) continue;
                    float was = floor(_Time.y * 0.4 + h * 7.0), lean = NVHash(float3(was, id, seed)) - 0.5;
                    float2 q = g - float2(id + 0.5 + (k - 0.5) * 0.55, (h - 0.4) * 0.75);
                    q.x -= lean * 0.05 * (q.y + 1.5);
                    // The head hangs over one shoulder, on a neck that is too long.
                    float a = lean * 1.5 + (k - 0.5) * 0.7;
                    float2 e = q - float2(sin(a) * 0.11, 0.09 * cos(a));
                    e = float2(e.x * cos(a) - e.y * sin(a), e.x * sin(a) + e.y * cos(a));
                    float head = length(float2(e.x * (1.42 - 0.9 * e.y), e.y * 0.95)) - 0.150;
                    float2 u = q - float2(0.0, -0.10);
                    float neck = max(abs(u.x - sin(a) * 0.10 * saturate((u.y + 0.1) * 5.0)) - 0.042, abs(u.y) - 0.14);
                    float wide = 0.235 * smoothstep(-0.17, -0.36, q.y) + 0.035 - 0.055 * smoothstep(-0.45, -1.1, q.y);
                    float trunk = max(abs(q.x) - wide, q.y + 0.17);
                    float arm = max(abs(abs(q.x) - 0.262 - 0.03 * sin(q.y * 5.0 + h * 9.0)) - 0.036, abs(q.y + 0.98) - 0.62);
                    float d = min(min(head, neck), min(trunk, arm));
                    shape = min(shape, d);
                    float2 o = float2(abs(e.x) - 0.050, e.y - 0.02);
                    eyes += exp(-dot(o, o) * 14000.0) * step(0.55, k) * step(d, 0.0);
                }
                col = lerp(col, col * haze + _Smoke.rgb * 0.02 * haze, smoothstep(0.015, -0.010, shape));
                return col + half3(1.0, 0.52, 0.36) * eyes * (0.35 + 1.2 * _Fear + 0.5 * _Near);
            }

            half4 frag(V i) : SV_Target
            {
                float3 rd = normalize(i.dir);
                float2 p = rd.xy / max(rd.z, 0.2);
                float t = _Time.y * 0.05;
                float murk = Murk(p * 2.3, t * 1.6), far_ = Murk(p * 5.1 + 9.0, t * 2.3);
                                float2 off = (p - _Look.zw) * float2(1.0, 0.85);
                float glow = exp(-dot(off, off) * 9.0), low = exp(-max(p.y + 0.36, 0.0) * 6.5);
                half3 c = _Smoke.rgb * (murk * murk * murk * (0.25 + 2.4 * low) + (0.55 + 0.45 * _Beat) * glow * far_ * far_ * 1.7 + 0.004);
                // The lines of the menu stay readable: nothing looks out from behind them.
                float room = smoothstep(-0.20, -0.05, p.x) * smoothstep(-0.12, 0.02, p.y) * (0.30 + 0.70 * smoothstep(0.30, 0.62, far_));
                half3 eyes = Eyes(p + 3.1, 11.0, 0.34, 5.0) * 0.20;
                half3 mid = Eyes(p + 1.7, 5.6, 0.34, 2.0) * 0.45, large = Eyes(p + 0.11, 2.9, 0.36, 1.0) * 0.75;
                eyes = lerp(eyes, mid, step(0.0001, dot(mid, half3(1, 1, 1))));
                eyes = lerp(eyes, large, step(0.0001, dot(large, half3(1, 1, 1))));
                c += eyes * room * (1.0 + 0.8 * _Fear);
                if (_Cold > 0.5) return half4(c.b * 0.6 + c.r * 0.10, c.g * 0.7 + c.r * 0.50, c.r * 0.72 + c.b * 0.2, 1);
                float come = _Near * _Near;
                c = Crowd(c, p, 0.085, -0.075 + 0.02 * come, 0.42, 11.0);
                c = Crowd(c, p, 0.140 + 0.03 * come, -0.110 + 0.05 * come, 0.20, 23.0);
                c = Crowd(c, p, 0.250 + 0.15 * come, -0.200 + 0.20 * come, 0.05, 41.0);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
