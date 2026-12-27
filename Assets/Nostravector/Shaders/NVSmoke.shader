Shader "Nostravector/Smoke"
{
    // Soft puffs that hide what is behind them (NightmareLoss.cs). Every corner is at the middle of its puff; uv2 holds how large it is and which one.
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 pos : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; float2 of : TEXCOORD1; };
            struct V { float4 cs : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; float2 at : TEXCOORD1; };
            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1130)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y);
            }
            V vert(A i)
            {
                V o; float2 q = i.uv * 2.0 - 1.0; float3x3 m = (float3x3)UNITY_MATRIX_V;
                float3 ws = TransformObjectToWorld(i.pos.xyz) + (m[0] * q.x + m[1] * q.y) * i.of.x;
                float turn = i.of.y * 1.7 + _Time.y * 0.10; float2x2 r = float2x2(cos(turn), -sin(turn), sin(turn), cos(turn));
                o.cs = TransformWorldToHClip(ws); o.c = i.c; o.uv = q; o.at = mul(r, q) * 2.1 + i.of.y * 7.3; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float n = Noise(i.at) * 0.55 + Noise(i.at * 2.3 + 5.0) * 0.30 + Noise(i.at * 5.1 + 9.0) * 0.15;
                half g = saturate(1.0 - length(i.uv)); g = smoothstep(0.0, 0.75, g + (n - 0.5) * 0.9 * saturate(g * 4.0));
                // Lit from above, like everything under that sky
                return half4(i.c.rgb * (0.70 + 0.55 * n + 0.18 * i.uv.y), i.c.a * g);
            }
            ENDHLSL
        }
    }
}
