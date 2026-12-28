Shader "Nostravector/Split World"
{
    // One half of the Earth that Thomas Hawthorne breaks when everybody has left him (HawthorneAlone.cs). In its own colours, like the one he holds at his
    // height (NVEarthInHand.shader), and with everything that glows inside it to be seen. Two of them side by side are a whole one.
    Properties
    {
        [NoScaleOffset] _Day ("Day side", 2D) = "black" {}
        [NoScaleOffset] _Detail ("Detail (R cloud, G city lights, B height)", 2D) = "black" {}
        _Sun ("Direction toward the light", Vector) = (-0.5, 0.45, -0.74, 0)
        _Axis ("Across the break, from one half to the other", Vector) = (1, 0, 0, 0)
        [HDR] _Fire ("Fire", Color) = (5.2, 1.05, 0.12, 1)
        _Side ("Which half: 1 or -1. 2 for a piece of rock", Float) = 1
        _Heat ("How much the break glows", Range(0, 1)) = 0
        _Crush ("How hard it is being squeezed", Range(0, 1)) = 0
        _Beat ("Heartbeat", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            TEXTURE2D(_Day); SAMPLER(sampler_Day);
            TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
            CBUFFER_START(UnityPerMaterial)
                float4 _Sun, _Axis; half4 _Fire; float _Side, _Heat, _Crush, _Beat;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float3 ws : TEXCOORD2; };
            V vert(A i)
            {
                V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws);
                o.at = i.pos.xyz; o.n = TransformObjectToWorldNormal(i.n); return o;
            }

            float2 Place(float3 s) { return float2(atan2(s.x, -s.z) * 0.15915494 + 0.5, asin(clamp(s.y, -1.0, 1.0)) * 0.31830989 + 0.5); }
            // It does not break straight
            float Seam(float3 s) { return dot(s, _Axis.xyz) + 0.34 * (NVFbm(s * 2.6 + 31.0, 3) - 0.47) + 0.10 * (NVFbm(s * 11.0 + 7.0, 3) - 0.47); }

            // How deep a spot is in the picture, from where it is in the ball
            float Depth(float3 p)
            {
                float4 c = TransformWorldToHClip(TransformObjectToWorld(p));
                #if UNITY_REVERSED_Z
                return c.z / c.w;
                #else
                return c.z / c.w * 0.5 + 0.5;
                #endif
            }

            half4 frag(V i, bool front : SV_IsFrontFace, out float depth : SV_Depth) : SV_Target
            {
                depth = i.cs.z;
                float3 s = normalize(i.at), n = normalize(i.n), v = normalize(_WorldSpaceCameraPos - i.ws), sun = normalize(_Sun.xyz);
                float t = _Time.y;
                if (_Side > 1.5)
                {
                    float rough = NVFbm(s * 3.0 + _Axis.xyz * 9.0, 4);
                    half3 r = half3(0.050, 0.042, 0.040) * (0.4 + 1.6 * rough) * (0.35 + 0.65 * saturate(dot(n, sun)));
                    return half4(r + _Fire.rgb * smoothstep(0.52, 0.70, rough) * (0.45 + 0.4 * _Beat), 1);
                }
                float lod = max(0.0, log2(length(fwidth(s)) * (2048.0 * 0.15915494)));
                float seam = Seam(s) * _Side;
                clip(seam);

                if (!front)
                {
                    // Looking in through the break: not the inside of a shell, but the face of what is broken, down to the core.
                    float3 eye = TransformWorldToObject(_WorldSpaceCameraPos), way = normalize(i.at - eye);
                    float across = dot(way, _Axis.xyz), far = -dot(eye, _Axis.xyz) / (abs(across) < 0.0001 ? 0.0001 : across);
                    float3 p = eye + way * far;
                    float r = length(p) * 2.0;
                    // The face lies in front of the shell behind it, and so nothing that is behind the half shows through
                    if (r > 1.0)
                    {
                        // Past the jagged rim: as near as the ball itself, or an arm behind it would show through
                        float mid = -dot(eye, way), in_ = mid - sqrt(max(0.0, mid * mid - dot(eye, eye) + 0.25));
                        float3 skin = eye + way * in_;
                        // Where there is still ground in front of it, that is what is seen
                        if (Seam(normalize(skin)) * _Side < 0.0) depth = Depth(skin + way * 0.03);      // under the other half, while it is whole
                        p = i.at; r = 1.0;
                    }
                    else depth = Depth(p);
                    float veins = NVFbm(p * 13.0 + float3(0.0, t * 0.10, 0.0), 4), fine = NVFbm(p * 34.0 - t * 0.06, 3);
                    r += 0.07 * (veins - 0.47);
                    half3 c = half3(4.2, 2.1, 0.62);
                    c = lerp(c, _Fire.rgb * half3(0.52, 0.62, 0.5), smoothstep(0.20, 0.30, r));
                    c = lerp(c, _Fire.rgb * (0.10 + 0.50 * smoothstep(0.40, 0.66, veins)), smoothstep(0.42, 0.56, r));
                    c = lerp(c, _Fire.rgb * 0.025 + _Fire.rgb * 0.34 * smoothstep(0.55, 0.72, veins) + half3(0.030, 0.012, 0.008), smoothstep(0.74, 0.88, r));
                    c = lerp(c, half3(0.055, 0.042, 0.036) * (0.4 + 1.5 * fine), smoothstep(0.93, 0.965, r));
                    return half4(c * (0.62 + 0.38 * fine) * (0.80 + 0.35 * _Beat), 1);
                }

                float2 uv = Place(s);
                float3 day = SAMPLE_TEXTURE2D_LOD(_Day, sampler_Day, uv, lod).rgb, detail = SAMPLE_TEXTURE2D_LOD(_Detail, sampler_Detail, uv, lod).rgb;
                float cloud = smoothstep(0.16, 0.90, detail.r) * 0.80;
                float mu = dot(n, sun), light = lerp(0.24, 0.95, smoothstep(-0.45, 0.80, mu));
                float ice = smoothstep(0.55, 0.85, min(day.r, day.b)), water = saturate((day.b - day.r * 1.25) * 9.0) * (1.0 - ice);
                float3 c = day * (1.05 + 0.25 * detail.b * (1.0 - water));
                c = lerp(c, float3(0.80, 0.84, 0.88), cloud) * light;
                // Cracks that run out from the break, and further the harder he squeezes
                float deep = abs(NVFbm(s * 3.4 + 14.0, 5) - 0.48), near = exp(-seam * lerp(7.0, 1.6, _Crush));
                float crack = exp(-deep * deep * lerp(36000.0, 6500.0, saturate(_Crush + 0.4 * near))) * saturate(near * _Heat * 1.4 + _Crush);
                float edge = exp(-seam * 26.0) * _Heat, scorch = exp(-seam * 8.0) * _Heat;
                c *= 1.0 - 0.80 * saturate(scorch + 0.7 * crack);
                c += _Fire.rgb * (edge * (0.50 + 0.25 * _Beat) + crack * (0.30 + 0.55 * _Crush));

                float rim = 1.0 - saturate(dot(n, v)), air = rim * rim * rim;
                c = lerp(c, float3(0.16, 0.42, 0.95) * (0.40 + 0.75 * light), saturate(air * 0.85 + rim * 0.05) * (1.0 - 0.7 * scorch));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
