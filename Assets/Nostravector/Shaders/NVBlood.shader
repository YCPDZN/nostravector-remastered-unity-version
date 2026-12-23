Shader "Nostravector/Blood"
{
    // A pool or a splash that lies on something. The quad gives where it may be, the noise its edge.
    Properties
    {
        _Grow ("How far it has spread", Range(0, 1)) = 1
        _Seed ("Which shape", Float) = 0
        _Wet ("How wet it is", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+62" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off Offset -2, -2
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Grow, _Seed, _Wet;
            CBUFFER_END
            struct A { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.uv = i.uv * 2.0 - 1.0; return o; }
            float Edge(float a)
            {
                float s = _Seed * 1.7;
                return 0.70 + 0.12 * sin(a * 2.0 + s) + 0.09 * sin(a * 3.0 - s * 2.3) + 0.055 * sin(a * 7.0 + s * 5.1) + 0.03 * sin(a * 13.0 - s * 3.7);
            }
            half4 frag(V i) : SV_Target
            {
                float r = length(i.uv), rim = Edge(atan2(i.uv.y, i.uv.x)) * max(_Grow, 0.001);
                float a = smoothstep(rim, rim - 0.05 - 0.05 * _Grow, r);
                // A few drops that did not reach the pool.
                for (int k = 0; k < 5; k++)
                {
                    float w = _Seed * 2.1 + k * 1.9, far = (0.80 + 0.13 * sin(w * 3.3)) * _Grow;
                    a = max(a, smoothstep(0.055, 0.03, length(i.uv - far * float2(cos(w), sin(w)))));
                }
                if (a < 0.01) discard;
                Light sun = GetMainLight();
                float3 v = normalize(_WorldSpaceCameraPos - i.ws), n = float3(0, 1, 0);
                float deep = saturate((rim - r) * 5.0);
                half3 col = lerp(half3(0.17, 0.008, 0.009), half3(0.062, 0.003, 0.004), deep);
                half3 lit = col * (SampleSH(n) + sun.color * saturate(sun.direction.y));
                lit += sun.color * pow(saturate(dot(n, normalize(v + sun.direction))), 90.0) * 0.55 * _Wet + SampleSH(reflect(-v, n)) * 0.05 * _Wet;
                return half4(lit, a * 0.95);
            }
            ENDHLSL
        }
    }
}
