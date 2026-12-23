Shader "Nostravector/Character"
{
    // PBR surface with four paintable regions.
    // Mask:    R skin (or visor), G armour, B trim, A hair / beard / horns
    // Surface: R metal, B glow, A smoothness
    // A tint with alpha 0 leaves that region exactly as it was textured.
    // Vertex colour: R wind, G faces that weld one limb to another (story characters only).
    Properties
    {
        [MainTexture] _BaseMap ("Base colour", 2D) = "white" {}
        [NoScaleOffset] _BumpMap ("Normal", 2D) = "bump" {}
        [NoScaleOffset] _MaskMap ("Mask", 2D) = "black" {}
        [NoScaleOffset] _SurfaceMap ("Surface", 2D) = "gray" {}
        _BumpScale ("Normal strength", Range(0, 2)) = 1.1
        _Glow ("Glow", Range(0, 8)) = 3
        [Toggle] _Visor ("Skin region is a glass visor", Float) = 0
        _RefLum ("Reference luminance (skin, armour, trim, hair)", Vector) = (0.2, 0.2, 0.2, 0.05)
        _SkinRef ("Average skin colour (w: how much of the face's own colouring a skin tone keeps)", Vector) = (0,0,0,0)
        _SkinTint ("Skin", Color) = (1,1,1,0)
        _ArmourTint ("Armour", Color) = (1,1,1,0)
        _TrimTint ("Trim", Color) = (1,1,1,0)
        _HairTint ("Hair", Color) = (1,1,1,0)
        _Wind ("Wind (xyz direction, w metres)", Vector) = (0.5, 0.1, -0.85, 0.11)
        _Drift ("How far loose cloth trails (metres)", Vector) = (0, 0, 0, 0)
        [Toggle] _Posed ("Hide faces between limbs (turn on when the character moves)", Float) = 0
        _Redacted ("Redacted to an outline", Range(0, 1)) = 0
        _Wound ("Where they bleed (xyz in the world, w metres it has spread)", Vector) = (0, 0, 0, 0)
        _Dusk ("How dark a villain's clothes have become", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST, _RefLum, _SkinRef, _Wind, _Drift, _Wound;
            half4 _SkinTint, _ArmourTint, _TrimTint, _HairTint;
            float _BumpScale, _Glow, _Visor, _Posed, _Redacted, _Dusk;
        CBUFFER_END
        // A hand modelled against a thigh is joined to it. At rest that is invisible; once the arm swings the join would stretch into a sheet.
        float4 Unweld(float4 cs, half weld) { return _Posed * weld > 0.5 ? float4(0, 0, -2, 1) : cs; }
        float3 Sway(float3 ws, half amount)
        {
            float t = _Time.y;
            float wave = 0.55 + 0.45 * sin(t * 1.3 + ws.x * 2.1 + ws.y * 1.7) + 0.22 * sin(t * 3.1 - ws.x * 4.0 + ws.y * 3.3);
            return ws + (_Wind.xyz * wave + float3(0.35, 0.0, 0.1) * sin(t * 2.2 + ws.y * 5.0 + ws.x * 3.0)) * (_Wind.w * amount) + _Drift.xyz * (amount * amount * (0.86 + 0.14 * sin(t * 9.0 + ws.y * 6.0)));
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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "NVCommon.hlsl"
            float4 _NVStorm; // y: how much mist covers characters, z: snow lying on them. Both 0 outside the prologue.
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_MaskMap); SAMPLER(sampler_MaskMap);
            TEXTURE2D(_SurfaceMap); SAMPLER(sampler_SurfaceMap);
            struct A { float4 pos : POSITION; float3 n : NORMAL; float4 t : TANGENT; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; half3 n : TEXCOORD2; half4 t : TEXCOORD3; half3 sh : TEXCOORD4; };

            V vert(A i)
            {
                V o;
                o.ws = Sway(TransformObjectToWorld(i.pos.xyz), i.c.r);
                o.cs = Unweld(TransformWorldToHClip(o.ws), i.c.g);
                VertexNormalInputs q = GetVertexNormalInputs(i.n, i.t);
                o.n = q.normalWS; o.t = half4(q.tangentWS, i.t.w * GetOddNegativeScale());
                o.uv = i.uv; o.sh = SampleSH(o.n);
                return o;
            }

            half3 Paint(half3 col, half4 tint, half ref, half region, half keep)
            {
                half lum = dot(col, half3(0.2126, 0.7152, 0.0722));
                half3 painted = tint.rgb * min(lum / max(ref, 0.004), 4.0) * 0.82;
                painted = lerp(painted, painted * (col / max(lum, 0.004)), keep);
                return lerp(col, painted, region * tint.a);
            }

            // Human faces: lips, cheeks and shadows keep their own hue relative to the average, so a new tone still looks like skin.
            half3 PaintSkin(half3 col, half region)
            {
                half lum = dot(col, half3(0.2126, 0.7152, 0.0722));
                half3 relative = lerp((lum / max(_RefLum.x, 0.004)).xxx, col / max((half3)_SkinRef.rgb, 0.004), _SkinRef.w);
                return lerp(col, _SkinTint.rgb * min(relative, 4.0) * 0.82, region * _SkinTint.a);
            }

            half4 frag(V i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half3 col = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half4 m = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, i.uv);
                half4 s = SAMPLE_TEXTURE2D(_SurfaceMap, sampler_SurfaceMap, i.uv);
                col = _SkinRef.w > 0.0 ? PaintSkin(col, m.r) : Paint(col, _SkinTint, _RefLum.x, m.r, 0.10);
                col = Paint(col, _ArmourTint, _RefLum.y, m.g, 0.06);
                col = Paint(col, _TrimTint, _RefLum.z, m.b, 0.04);
                col = Paint(col, _HairTint, _RefLum.w, m.a, 0.10);
                half3 lamp = col;
                // Clothes and armour go nearly black. Skin and hair stay as they are, and so does whatever shines.
                col = lerp(col, half3(0.0037, 0.0040, 0.0056), _Dusk * 0.8 * (1.0 - saturate(max(m.r, m.a))));

                half blood = 0;
                if (_Wound.w > 0.0)
                {
                    // It runs down further than it climbs.
                    float3 gap = i.ws - _Wound.xyz;
                    gap.y *= gap.y < 0.0 ? 0.62 : 1.25;
                    float ragged = sin(i.uv.x * 61.0 + sin(i.uv.y * 47.0) * 2.0) + sin(i.uv.y * 83.0 + i.uv.x * 29.0) + sin(i.ws.y * 90.0 + i.uv.x * 170.0) * 0.5;
                    blood = smoothstep(1.0, 0.70, length(gap) / _Wound.w + ragged * 0.055);
                    col = lerp(col, half3(0.085, 0.004, 0.005), blood * 0.95);
                }

                half3 nTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv), _BumpScale);
                half side = IS_FRONT_VFACE(face, 1.0, -1.0);
                half3 N = normalize(i.n) * side, T = i.t.xyz, B = cross(normalize(i.n), T) * i.t.w;

                SurfaceData d = (SurfaceData)0;
                d.albedo = saturate(col);
                half flesh = m.r * (1.0 - _Visor);
                d.metallic = s.r * (1.0 - flesh) * (1.0 - blood);
                d.smoothness = lerp(lerp(s.a, min(s.a, 0.46), flesh), 0.70, blood);
                d.normalTS = nTS;
                d.occlusion = 1;
                d.alpha = 1;
                d.emission = lamp * s.b * _Glow * (1.0 - blood);

                InputData x = (InputData)0;
                x.positionWS = i.ws;
                x.positionCS = i.cs;
                x.normalWS = normalize(nTS.x * T + nTS.y * B + nTS.z * N);
                x.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                x.shadowCoord = TransformWorldToShadowCoord(i.ws);
                x.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
                x.bakedGI = SampleSH(x.normalWS);
                x.shadowMask = half4(1, 1, 1, 1);
                #ifdef NV_PHONE
                half lying = _NVStorm.z * smoothstep(0.15, 0.80, x.normalWS.y + (NVTileFar(i.ws.xz * 26.0 + i.ws.y * float2(15.0, -21.0)).y - 0.5) * 0.7);
                #else
                half lying = _NVStorm.z * smoothstep(0.15, 0.80, x.normalWS.y + (NVNoise(i.ws * 26.0) - 0.5) * 0.7);
                #endif
                d.albedo = lerp(d.albedo, half3(0.78, 0.85, 0.95), lying);
                d.metallic *= 1.0 - lying;
                d.smoothness = lerp(d.smoothness, 0.25, lying);
                d.emission *= 1.0 - lying;
                half4 lit3 = UniversalFragmentPBR(x, d);

                // light bleeding through ears, brows and jaw
                Light key = GetMainLight(x.shadowCoord);
                half wrap = saturate((dot(x.normalWS, key.direction) + 0.35) / 1.35) - saturate(dot(x.normalWS, key.direction));
                lit3.rgb += d.albedo * half3(1.0, 0.45, 0.35) * wrap * key.color * flesh * 0.16;

                half edge = pow(1.0 - saturate(dot(x.normalWS, x.viewDirectionWS)), 3.0);
                lit3.rgb = lerp(lit3.rgb, half3(0.003, 0.004, 0.007) + half3(0.10, 0.13, 0.19) * edge, _Redacted);
                if (_NVStorm.y > 0.0) lit3.rgb = lerp(lit3.rgb, NVApplyFog(lit3.rgb, i.ws), _NVStorm.y);
                return half4(lit3.rgb, 1);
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
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; };
            float4 vert(A i) : SV_POSITION
            {
                float3 ws = Sway(TransformObjectToWorld(i.pos.xyz), i.c.r);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 l = normalize(_LightPosition - ws);
                #else
                    float3 l = _LightDirection;
                #endif
                float4 cs = TransformWorldToHClip(ApplyShadowBias(ws, TransformObjectToWorldNormal(i.n), l));
                #if UNITY_REVERSED_Z
                    cs.z = min(cs.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    cs.z = max(cs.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return Unweld(cs, i.c.g);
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
            struct A { float4 pos : POSITION; half4 c : COLOR; };
            float4 vert(A i) : SV_POSITION { return Unweld(TransformWorldToHClip(Sway(TransformObjectToWorld(i.pos.xyz), i.c.r)), i.c.g); }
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
            struct A { float4 pos : POSITION; float3 n : NORMAL; half4 c : COLOR; };
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; o.cs = Unweld(TransformWorldToHClip(Sway(TransformObjectToWorld(i.pos.xyz), i.c.r)), i.c.g); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
