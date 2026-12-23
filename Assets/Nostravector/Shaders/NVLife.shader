Shader "Nostravector/Life"
{
    // Trees, plants and stones, drawn in crowds. Vertex colour is the colour, its alpha how far the wind moves it.
    Properties
    {
        _Snow ("Snow lying on top", Range(0, 1)) = 0
        _Bend ("How far the wind bends it", Range(0, 1)) = 0.12
        _Bright ("Brightness", Range(0, 3)) = 1
        // Plants differ a little from spot to spot. What moves or was built must not, or it would flicker on its way.
        _Vary ("Differs from place to place", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Snow, _Bend, _Bright, _Vary;
        CBUFFER_END
        float3 Blown(float3 ws, float amount)
        {
            float t = _Time.y;
            float gust = sin(t * 1.1 + ws.x * 0.13 + ws.z * 0.09) + 0.5 * sin(t * 2.9 + ws.x * 0.9 - ws.z * 0.7);
            return ws + float3(0.8, -0.1, 0.45) * (gust * _Bend * amount);
        }
        ENDHLSL
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            #include "NVPrologue.hlsl"
            #include "NVWorld.hlsl"
            struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float3 grain : TEXCOORD2; half4 c : COLOR; };
            V vert(A i)
            {
                UNITY_SETUP_INSTANCE_ID(i);
                V o;
                float3 root = TransformObjectToWorld(float3(0, 0, 0));
                o.ws = Blown(TransformObjectToWorld(i.pos.xyz), i.c.a);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                float vary = NVHash(floor(root * 3.1));
                o.c = half4(pow(max(i.c.rgb, 0.0), 2.2) * _Bright * lerp(1.0, lerp(float3(0.78, 0.84, 0.80), float3(1.24, 1.12, 0.96), vary), _Vary), i.c.a);
                o.grain = lerp(i.pos.xyz, o.ws, step(0.5, _Vary));
                return o;
            }
            half4 frag(V i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                float3 N = normalize(i.n) * IS_FRONT_VFACE(face, 1.0, -1.0);
                #ifdef NV_PHONE
                float speck = NVTileFar(i.grain.xz * 9.0 + i.grain.y * float2(5.3, -7.1)).y;
                #else
                float speck = NVNoise(i.grain * 9.0);
                #endif
                half3 albedo = i.c.rgb * (0.78 + 0.44 * speck);
                albedo = lerp(albedo, half3(0.80, 0.86, 0.94), _Snow * smoothstep(0.25, 0.62, N.y + (speck - 0.5) * 0.5));
                half shadow = NVShadow(i.ws);
                half3 col = NVOutdoors(albedo, N, i.ws, shadow, 0.12 + 0.40 * saturate(i.c.a * 2.0));
                // leaves let some of the sun through
                Light sun = GetMainLight();
                col += albedo * sun.color * shadow * saturate(dot(-N, sun.direction)) * saturate(i.c.a * 2.0) * 0.45;
                return half4(NVHaze(col, i.ws), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(A i) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float4 cs = TransformWorldToHClip(ApplyShadowBias(Blown(TransformObjectToWorld(i.pos.xyz), i.c.a), TransformObjectToWorldNormal(i.n), _LightDirection));
                #if UNITY_REVERSED_Z
                    cs.z = min(cs.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    cs.z = max(cs.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return cs;
            }
            half4 frag() : SV_Target { return 0; }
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
            #pragma multi_compile_instancing
            struct A { float4 pos : POSITION; half4 c : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(A i) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(i); return TransformWorldToHClip(Blown(TransformObjectToWorld(i.pos.xyz), i.c.a)); }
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
            #pragma multi_compile_instancing
            struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { UNITY_SETUP_INSTANCE_ID(i); V o; o.cs = TransformWorldToHClip(Blown(TransformObjectToWorld(i.pos.xyz), i.c.a)); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
