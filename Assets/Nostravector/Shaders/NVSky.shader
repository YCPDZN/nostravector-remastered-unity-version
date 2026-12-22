Shader "Nostravector/Sky"
{
    Properties
    {
        [HDR] _Zenith ("Zenith", Color) = (0.0035, 0.0050, 0.0095, 1)
        [HDR] _Horizon ("Horizon", Color) = (0.012, 0.017, 0.028, 1)
        [HDR] _Band ("Galactic band", Color) = (0.030, 0.036, 0.052, 1)
        _Stars ("Star brightness", Range(0, 4)) = 1.6
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Zenith, _Horizon, _Band; float _Stars;
            CBUFFER_END
            struct A { float4 pos : POSITION; };
            struct V { float4 cs : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(A i)
            {
                V o; o.cs = TransformObjectToHClip(i.pos.xyz); o.dir = i.pos.xyz; return o;
            }

            half3 StarLayer(float3 rd, float n, float size, float keep)
            {
                float3 p = rd * n, id = floor(p);
                float h = NVHash(id + n);
                if (h > keep) return 0;
                float3 o = float3(NVHash(id + 11.3), NVHash(id + 27.7), NVHash(id + 41.9)) * 0.5 + 0.25;
                float3 s = normalize(id + o);
                float d = length(rd - s);
                float px = max(size, 0.00042);
                float g = exp(-d * d / (px * px));
                float m = h / keep;
                float tw = 0.82 + 0.18 * sin(_Time.y * (1.0 + 3.0 * o.x) + 40.0 * o.y);
                half3 tint = m < 0.10 ? half3(1.0, 0.72, 0.48) : (m < 0.30 ? half3(0.60, 0.78, 1.0) : half3(0.86, 0.90, 1.0));
                return tint * g * tw * (0.10 + 40.0 * pow(abs(o.z - 0.25), 4.0) * 0.5) * (size * size) / (px * px);
            }

            half4 frag(V i) : SV_Target
            {
                float3 rd = normalize(i.dir);
                half3 c = lerp(_Horizon.rgb, _Zenith.rgb, saturate(rd.y * 2.2));
                float3 axis = normalize(float3(0.46, 0.80, -0.38));
                float band = exp(-pow(dot(rd, axis) * 3.1, 2.0));
                #ifdef NV_PHONE
                float2 flat_ = NVFlatten(rd);
                float cl = NVTile(flat_ * 5.0 + 3.0).x, murk = NVTile(flat_ * 9.0 + 8.0).x;
                #else
                float cl = NVFbm(rd * 5.0 + 3.0, 5), murk = NVFbm(rd * 9.0 + 8.0, 4);
                #endif
                float dust = smoothstep(0.42, 0.72, murk);
                c += _Band.rgb * band * cl * cl * 2.4 * (1.0 - 0.8 * dust);
                half3 st = StarLayer(rd, 46, 0.00074, 0.045) * 2.6
                         + StarLayer(rd, 90, 0.00054, 0.10 + 0.22 * band)
                         + StarLayer(rd, 170, 0.00042, 0.09 + 0.45 * band) * 0.6;
                c += st * _Stars * (1.0 - 0.55 * dust * band);
                return half4(NVApplyFog(c, _WorldSpaceCameraPos + rd * 5000.0), 1);
            }
            ENDHLSL
        }
    }
}
