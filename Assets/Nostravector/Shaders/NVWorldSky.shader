Shader "Nostravector/World Sky"
{
    // Day, dusk and polar night in one: a blue sky with clouds and a sun, giving way to the stars, the Milky Way and the southern lights.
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            #define NV_POLAR_SKY
            #define NV_WORLD_SKY
            #include "NVPrologue.hlsl"
            #include "NVWorld.hlsl"
            struct V { float4 cs : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(float4 pos : POSITION) { V o; o.cs = TransformObjectToHClip(pos.xyz); o.dir = pos.xyz; return o; }
            half4 frag(V i) : SV_Target
            {
                float3 rd = normalize(i.dir), S = _NVSunDir.xyz;
                float up = max(rd.y, 0.0), mu = dot(rd, S);
                float3 col = float3(0, 0, 0);
                float night = 1.0 - _NVDay.x;
                if (night > 0.01) col = NVPolarSky(rd, NVDither(i.cs.xy)) * night * night;

                float3 blue = lerp(_NVHorizon.rgb, _NVZenith.rgb, 1.0 - exp(-up * 4.2));
                // low sun: the light has crossed a lot of air, so it arrives red and pools along the horizon
                float low = smoothstep(0.34, 0.02, _NVDay.y) * smoothstep(-0.16, -0.01, _NVDay.y);
                float side = saturate(dot(normalize(float3(rd.x, 0.001, rd.z)), normalize(float3(S.x, 0.001, S.z))) * 0.5 + 0.5);
                blue += float3(0.95, 0.36, 0.10) * low * exp(-up * 7.0) * pow(side, 3.0) + float3(0.34, 0.13, 0.20) * low * exp(-up * 3.0) * side * 0.6;
                blue += float3(1.0, 0.86, 0.66) * (0.30 * pow(saturate(mu), 24.0) + 0.10 * pow(saturate(mu), 5.0)) * _NVDay.x;
                col += blue * max(_NVDay.x, low * 0.5);

                if (rd.y > 0.015 && _NVDay.w > 0.0)
                {
                    float2 p = rd.xz / (rd.y + 0.06) * 1.25 + _Time.y * 0.004;
                    float body = NVFbm2(p * 1.3) + 0.35 * NVFbm2(p * 5.2 + 9.0), lit = NVFbm2((p + S.xz * 0.12) * 1.3);
                    float c = smoothstep(0.72 - _NVDay.w * 0.34, 0.98 - _NVDay.w * 0.22, body) * smoothstep(0.015, 0.16, rd.y);
                    float3 white = lerp(_NVHorizon.rgb * 0.75, _MainLightColor.rgb * 0.62 + _NVHorizon.rgb * 0.35, saturate(0.75 + (body - lit) * 1.6));
                    white += float3(1.0, 0.45, 0.22) * low * side * 0.55;
                    col = lerp(col, white * max(_NVDay.x, 0.03) + col * 0.15, c * 0.88);
                }
                col += float3(1.0, 0.93, 0.80) * smoothstep(0.99986, 0.99993, mu) * 26.0 * saturate(_NVDay.y * 12.0 + 0.6);
                return half4(NVHaze(col, _WorldSpaceCameraPos + rd * 5000.0) , 1);
            }
            ENDHLSL
        }
    }
}
