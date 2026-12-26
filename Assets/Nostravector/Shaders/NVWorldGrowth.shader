Shader "Nostravector/World Growth"
{
    // Trees, stones and grass on a world of space. Vertex colour is the colour, its alpha how far the wind moves it; the second pair of
    // coordinates says how much it shines by itself.
    Properties { _Bend ("How far the wind bends it", Range(0, 1)) = 0.12 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off
        HLSLINCLUDE
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "NVCommon.hlsl"
        #include "NVOrb.hlsl"
        struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; float4 more : TEXCOORD0; };
        float3 Blown(float3 ws, float3 os, float amount)
        {
            float t = _Time.y;
            float gust = sin(t * 1.1 + os.x * 0.13 + os.z * 0.09) + 0.5 * sin(t * 2.9 + os.x * 0.9 - os.z * 0.7);
            return ws + float3(0.8, -0.1, 0.45) * (gust * _Bend * amount);
        }
        ENDHLSL
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float4 grain : TEXCOORD2; half4 c : COLOR; };
            V vert(A i)
            {
                V o;
                o.ws = Blown(TransformObjectToWorld(i.pos.xyz), i.pos.xyz, i.c.a);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                o.c = half4(pow(max(i.c.rgb, 0.0), 2.2), i.c.a);
                o.grain = float4(i.pos.xyz, i.more.x);
                return o;
            }
            half4 frag(V i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                float3 N = normalize(i.n) * IS_FRONT_VFACE(face, 1.0, -1.0), up = normalize(i.ws - _Centre.xyz);
                float dist = length(i.ws - _WorldSpaceCameraPos), mu = dot(up, _Sun.xyz);
                float3 c = i.c.rgb * (0.74 + 0.52 * NVNoise(i.grain.xyz * 6.0));
                float shade = 1.0;
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                UNITY_BRANCH if (dist < 200.0) shade = lerp(GetMainLight(TransformWorldToShadowCoord(i.ws)).shadowAttenuation, 1.0, saturate((dist - 150.0) / 45.0));
                #endif
                float leaf = saturate(i.c.a * 2.0);
                float3 light = NVDaylight(N, up, mu, shade, 0.10 + 0.40 * leaf) + NVTorchLight(i.ws, N);
                // Leaves let some of the sun through
                light += _SunColour.rgb * (saturate(dot(-N, _Sun.xyz)) * leaf * 0.45 * shade * smoothstep(-0.02, 0.12, mu) * _Sun.w);
                c = c * light;
                return half4(NVThroughAir(c, i.ws) + i.c.rgb * i.grain.w * (0.6 + 0.4 * sin(_Time.y * 1.3 + i.grain.x * 0.3)), 1);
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 vert(A i) : SV_POSITION
            {
                float4 cs = TransformWorldToHClip(ApplyShadowBias(Blown(TransformObjectToWorld(i.pos.xyz), i.pos.xyz, i.c.a), TransformObjectToWorldNormal(i.n), _LightDirection));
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
            float4 vert(A i) : SV_POSITION { return TransformWorldToHClip(Blown(TransformObjectToWorld(i.pos.xyz), i.pos.xyz, i.c.a)); }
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
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; o.cs = TransformWorldToHClip(Blown(TransformObjectToWorld(i.pos.xyz), i.pos.xyz, i.c.a)); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
