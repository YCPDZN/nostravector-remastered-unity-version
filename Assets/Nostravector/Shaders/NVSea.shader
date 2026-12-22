Shader "Nostravector/Sea"
{
    // A disc that travels with the camera and bends with the planet.
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+50" }
        Cull Off
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            #include "NVPrologue.hlsl"
            #include "NVWorld.hlsl"
            float4 _NVSeaAt;      // xz: how far the scene has travelled, so waves stay where they are; w: the planet's radius
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; };
            V vert(float4 pos : POSITION)
            {
                V o;
                float2 p = pos.xz + round(_WorldSpaceCameraPos.xz * 0.125) * 8.0;
                float r2 = dot(p, p), R = _NVSeaAt.w;
                float near = saturate(1.0 - length(p - _WorldSpaceCameraPos.xz) / 160.0);
                float2 q = p + _NVSeaAt.xz;
                float swell = sin(q.x * 0.22 + _Time.y * 1.1) * 0.10 + sin(q.y * 0.31 + q.x * 0.12 - _Time.y * 1.4) * 0.07;
                o.ws = float3(p.x, -r2 / (R + sqrt(max(R * R - r2, 0.0))) + swell * near - 0.05, p.y);
                o.cs = TransformWorldToHClip(o.ws);
                return o;
            }
            #ifdef NV_PHONE
            // Height, and its slope in x and z. The noise picture knows its own slope, so the water is looked up once instead of three times.
            float3 Swell(float2 q, float near)
            {
                float t = _Time.y;
                float2 turned = float2(q.x * 0.8 - q.y * 0.6, q.x * 0.6 + q.y * 0.8) * 0.43 - float2(t * 0.42, -t * 0.3);
                float4 a = NVTileFar(q * 0.16 + float2(t * 0.32, t * 0.21)), b = NVTileFar(turned), c = NVTileFar(q * 1.3 + t * 0.7), d = NVTileFar(q.yx * 3.1 - t * 0.9);
                float2 slope = a.zw * (0.16 * 0.55) + float2(b.z * 0.8 + b.w * 0.6, b.w * 0.8 - b.z * 0.6) * (0.43 * 0.22) + (c.zw * (1.3 * 0.075) + d.wz * (3.1 * 0.028)) * near;
                return float3(a.y * 0.55 + b.y * 0.22 + (c.y * 0.075 + d.y * 0.028) * near, slope);
            }
            #endif
            float Waves(float2 q, float near)
            {
                float t = _Time.y;
                float h = NVValue(q * 0.16 + float2(t * 0.32, t * 0.21)) * 0.55 + NVValue(float2(q.x * 0.8 - q.y * 0.6, q.x * 0.6 + q.y * 0.8) * 0.43 - float2(t * 0.42, -t * 0.3)) * 0.22;
                return h + (NVValue(q * 1.3 + t * 0.7) * 0.075 + NVValue(q.yx * 3.1 - t * 0.9) * 0.028) * near;
            }
            half4 frag(V i) : SV_Target
            {
                float3 v = _WorldSpaceCameraPos - i.ws;
                float dist = length(v);
                v /= dist;
                float2 q = i.ws.xz + _NVSeaAt.xz;
                float near = saturate(1.0 - dist / 90.0), calm = 1.0 / (1.0 + dist * 0.012), e = 0.05 + dist * 0.004;
                #ifdef NV_PHONE
                float3 wave = Swell(q, near);
                float h = wave.x;
                float3 N = normalize(float3(-wave.y, 1.0 / max(calm, 0.02) * 0.9, -wave.z));
                #else
                float h = Waves(q, near);
                float3 N = normalize(float3((h - Waves(q + float2(e, 0.0), near)) / e, 1.0 / max(calm, 0.02) * 0.9, (h - Waves(q + float2(0.0, e), near)) / e));
                #endif
                Light sun = GetMainLight();
                float shine = 0.02 + 0.98 * pow(1.0 - saturate(dot(N, v)), 5.0);
                float3 r = reflect(-v, N);
                r.y = abs(r.y);
                float3 sky = lerp(_NVHorizon.rgb, _NVZenith.rgb, pow(saturate(r.y), 0.45));
                sky += float3(0.02, 0.11, 0.07) * _NVDay.z * saturate(r.y * 1.5);
                float3 deep = float3(0.006, 0.040, 0.062), body = deep + float3(0.010, 0.085, 0.080) * saturate(h * 1.4 - 0.2);
                float3 light = sun.color * saturate(sun.direction.y + 0.15) + SampleSH(float3(0, 1, 0));
                float3 col = lerp(body * light * 1.6, sky, shine);
                float glint = pow(saturate(dot(N, normalize(sun.direction + v))), 420.0) * step(0.0, sun.direction.y);
                col += sun.color * glint * 5.0 + NVLampLight(i.ws, N, 0.2) * 0.12;
                float foam = smoothstep(0.66, 0.80, h + NVValue(q * 2.7) * 0.16) * near;
                col = lerp(col, light * 0.75, foam * 0.55);
                return half4(NVHaze(col, i.ws), 1);
            }
            ENDHLSL
        }
    }
}
