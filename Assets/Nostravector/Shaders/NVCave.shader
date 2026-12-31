Shader "Nostravector/Cave"
{
    // The inside of Olympus Mons. The light of the torches and the pools is worked out once, when a floor is built, and lies in the corners of
    // the mesh; its fourth part says how hot the rock is there: up to 1 it glows in its cracks, and at 2 it is molten.
    Properties
    {
        _Vein ("What glows in the cracks", Color) = (1, 0.42, 0.12, 1)
        _Dark ("The dark at the end of a corridor", Color) = (0.03, 0.02, 0.02, 1)
        _Murk ("How soon it is dark", Float) = 0.022
        _Gloss ("How wet the rock shines", Range(0, 1)) = 0.1
        _Plate ("Steel, and no rock at all", Range(0, 1)) = 0
        _Beat ("The mountain is angry", Range(0, 2)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _Vein, _Dark;
            float _Murk, _Gloss, _Beat, _Plate;
        CBUFFER_END
        ENDHLSL
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            #include "NVPrologue.hlsl"
            #include "NVWorld.hlsl"
            struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; float4 lit : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float3 grain : TEXCOORD2; float4 lit : TEXCOORD3; half4 c : COLOR; };
            V vert(A i)
            {
                V o;
                o.ws = TransformObjectToWorld(i.pos.xyz);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                o.grain = i.pos.xyz;
                o.lit = i.lit;
                o.c = half4(pow(max(i.c.rgb, 0.0), 2.2), i.c.a);
                return o;
            }
            float Stone(float3 p) { return NVNoise(p * 0.9 + 21.0) * 0.40 + NVNoise(p * 2.3) * 0.34 + NVNoise(p * 6.1 + 7.0) * 0.26; }
            float3 Spot(float3 c) { return frac(sin(float3(dot(c, float3(127.1, 311.7, 74.7)), dot(c, float3(269.5, 183.3, 246.1)), dot(c, float3(113.5, 271.9, 124.6)))) * 43758.5453); }
            // How far a place is from the edge between two plates of crust, and a number that belongs to the plate
            float2 Plates(float3 p)
            {
                float3 cell = floor(p - 0.5);
                float a = 9.0, b = 9.0, who = 0.0;
                for (int k = 0; k < 8; k++)
                {
                    float3 c = cell + float3(k & 1, (k >> 1) & 1, (k >> 2) & 1), r = Spot(c), d = c + 0.15 + 0.7 * r - p;
                    float q = dot(d, d);
                    if (q < a) { b = a; a = q; who = r.x; } else if (q < b) b = q;
                }
                return float2(sqrt(b) - sqrt(a), who);
            }
            half4 frag(V i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                float3 v = i.ws - _WorldSpaceCameraPos;
                float d = length(v);
                float3 V_ = -v / max(d, 1e-4), N0 = normalize(i.n), p = i.grain;
                N0 *= dot(N0, V_) < 0.0 ? -1.0 : 1.0;
                // Alpha 1: something that was made, which is smoother than the rock
                float rough = (1.0 - 0.7 * i.c.a) * (1.0 - _Plate);
                float h = Stone(p);
                #ifndef NV_PHONE
                const float2 e = float2(0.045, 0.0);
                float3 slope = float3(Stone(p + e.xyy), Stone(p + e.yxy), Stone(p + e.yyx)) - h;
                float3 N = normalize(N0 - slope * (4.6 * rough * saturate(1.4 - d * 0.03)));
                #else
                float3 N = N0;
                #endif
                float crease = lerp(1.0, smoothstep(0.24, 0.70, h) * 0.85 + 0.45, rough) * lerp(1.0, 0.72 + 0.36 * NVNoise(p * 15.0) + 0.24 * NVNoise(p * 37.0), rough);
                half3 albedo = i.c.rgb * crease;
                half shadow = lerp(0.42, 1.0, NVShadow(i.ws));
                // What was worked out for the wall leans a little with every bump in it
                float lean = 1.0 + 0.55 * dot(N - N0, float3(0.25, 0.9, 0.3));
                half3 light = i.lit.rgb * lean * shadow * (1.0 + 0.35 * _Beat);
                half3 lamp = NVLampLight(i.ws, N, 0.25);
                half3 col = albedo * (light + lamp);
                float3 L = _NVLamp.xyz - i.ws;
                float3 H = normalize(normalize(L) + V_);
                float rim = pow(1.0 - saturate(dot(N, V_)), 4.0);
                col += _Gloss * (lamp * pow(saturate(dot(N, H)), 46.0) * 0.45 + i.lit.rgb * (0.05 + 0.75 * rim) * lerp(smoothstep(0.35, 0.8, h), 0.30, _Plate));

                float hot = i.lit.w, t = _Time.y;
                if (hot > 0.02)
                {
                    // Between the plates of the crust it glows, here and there; and what is molten drifts under a crust that tears
                    float3 q = p + 0.35 * (float3(NVNoise(p * 1.9), NVNoise(p * 1.9 + 9.0), NVNoise(p * 1.9 + 17.0)) - 0.5) + 0.10 * (float3(NVNoise(p * 7.0), NVNoise(p * 7.0 + 5.0), NVNoise(p * 7.0 + 11.0)) - 0.5);
                    float some = smoothstep(0.62 - 0.30 * saturate(hot), 0.86 - 0.22 * saturate(hot), NVNoise(p * 0.21 + 2.0) * 0.75 + NVNoise(p * 0.63 + 8.0) * 0.35);
                    float2 plate = Plates(q * 0.85);
                    float wide = 0.012 + 0.050 * some * NVNoise(p * 0.9 + 30.0);
                    float crack = smoothstep(wide, wide * 0.25, plate.x) * some, haze = smoothstep(0.30, 0.0, plate.x) * some;
                    float beat = 0.72 + 0.28 * sin(t * 1.3 + p.x * 0.4 + p.z * 0.3) + 0.9 * _Beat;
                    float3 vein = pow(max(_Vein.rgb, 0.0), 2.2);
                    float cool = saturate(hot);
                    col *= 1.0 - 0.45 * smoothstep(wide * 2.2, 0.0, plate.x) * cool;
                    col += (vein * 3.4 + vein.gbr * 0.15) * crack * cool * beat + vein * albedo * haze * 1.9 * cool * beat;
                    float melt = saturate(hot - 1.0);
                    float3 f = float3(p.x + 0.10 * t, p.z - 0.07 * t, t * 0.05);
                    float crust = NVNoise(f * 0.9 + 1.6 * NVNoise(f * 1.9)) * 0.65 + NVNoise(f * 3.3) * 0.35;
                    float open_ = smoothstep(0.62, 0.34, crust);
                    float3 molten = lerp(albedo * 0.25 + vein * 0.10, lerp(vein * 2.2, vein * 3.0 + float3(1.1, 0.75, 0.30), smoothstep(0.42, 0.24, crust)), open_);
                    col = lerp(col, molten * (0.85 + 0.35 * _Beat), melt);
                }
                float far = 1.0 - exp(-pow(d * _Murk, 1.35));
                return half4(lerp(col, pow(max(_Dark.rgb, 0.0), 2.2) + i.lit.rgb * 0.03, far), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
            half4 frag(float4 cs : SV_POSITION) : SV_Target { return cs.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformObjectToHClip(i.pos.xyz); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
