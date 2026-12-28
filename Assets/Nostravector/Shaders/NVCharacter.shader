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
        // The living face. Set by FaceMotion.cs while somebody is near, from the measurements in Resources/Faces.json.
        [HideInInspector] _FacePose ("Lids shut, jaw open, mouth wide, w: on", Vector) = (0, 0, 0, 0)
        [HideInInspector] _FaceX ("From the world to the face", Vector) = (0, 0, 0, 0)
        [HideInInspector] _FaceY ("From the world to the face", Vector) = (0, 0, 0, 0)
        [HideInInspector] _FaceZ ("From the world to the face", Vector) = (0, 0, 0, 0)
        [HideInInspector] _EyeA ("Eye: middle xy, half its width, slope", Vector) = (0, 0, 0, 0)
        [HideInInspector] _EyeB ("Eye", Vector) = (0, 0, 0, 0)
        [HideInInspector] _EyeC ("Eye", Vector) = (0, 0, 0, 0)
        [HideInInspector] _EyeD ("Eye", Vector) = (0, 0, 0, 0)
        [HideInInspector] _EyeUp ("How far each eye reaches up", Vector) = (0, 0, 0, 0)
        [HideInInspector] _EyeLow ("How far each eye reaches down", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Lid ("Colour of the lids, w: how much of it is skin to paint", Vector) = (0, 0, 0, 0)
        [HideInInspector] _Mouth ("Mouth: middle xy, half its width, slope", Vector) = (0, 0, 1, 0)
        [HideInInspector] _Jaw ("How far the lips sag, size of the jaw, how far it drops, w: teeth to show", Vector) = (0, 1, 0, 0)
        [HideInInspector] _FaceDepth ("Nearest and furthest feature, the mouth, w: number of eyes", Vector) = (0, 0, 0, 0)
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
            float4 _FacePose, _FaceX, _FaceY, _FaceZ, _EyeA, _EyeB, _EyeC, _EyeD, _EyeUp, _EyeLow, _Lid, _Mouth, _Jaw, _FaceDepth;
        CBUFFER_END
        // A hand modelled against a thigh is joined to it. At rest that is invisible; once the arm swings the join would stretch into a sheet.
        float4 Unweld(float4 cs, half weld) { return _Posed * weld > 0.5 ? float4(0, 0, -2, 1) : cs; }
        float3 Sway(float3 ws, half amount)
        {
            float t = _Time.y;
            float wave = 0.55 + 0.45 * sin(t * 1.3 + ws.x * 2.1 + ws.y * 1.7) + 0.22 * sin(t * 3.1 - ws.x * 4.0 + ws.y * 3.3);
            return ws + (_Wind.xyz * wave + float3(0.35, 0.0, 0.1) * sin(t * 2.2 + ws.y * 5.0 + ws.x * 3.0)) * (_Wind.w * amount) + _Drift.xyz * (amount * amount * (0.86 + 0.14 * sin(t * 9.0 + ws.y * 6.0)));
        }
        // Where the lips meet. The corners lie a little above the middle, or below it.
        float LipLine(float x)
        {
            float q = (x - _Mouth.x) / _Mouth.z;
            return _Mouth.y + _Mouth.w * (x - _Mouth.x) + _Jaw.x * min(q * q, 1.6);
        }
        // The jaw drops and takes the lower lip, the chin and the beard along. face: where the point ends up, as measured on the face.
        float3 Talk(float3 ws, out float3 face)
        {
            face = 0;
            if (_FacePose.w < 0.5) return ws;
            float4 p = float4(ws, 1);
            face = float3(dot(_FaceX, p), dot(_FaceY, p), dot(_FaceZ, p));
            float size = _Jaw.y, wide = _Mouth.z, x = face.x - _Mouth.x, d = LipLine(face.x) - face.y;
            float near = smoothstep(_FaceDepth.z - 3.2 * size, _FaceDepth.z - 1.7 * size, face.z);
            float low = saturate((d + 0.1 * size) / (0.2 * size));
            float across = x / (wide + 1.5 * max(d, 0.0)), lip = x / wide, corner = d / (0.8 * size);
            float down = low * saturate(1.0 - across * across) * (1.0 - smoothstep(1.7 * size, 2.6 * size, d)) * near;
            float up = (1.0 - low) * saturate(1.0 - lip * lip) * smoothstep(-size, 0.0, d) * near * 0.16;
            float drop = _FacePose.y * _Jaw.z;
            float3 move = float3(_FacePose.z * x * exp(-corner * corner) * (1.0 - smoothstep(0.9 * wide, 2.0 * wide, abs(x))) * near, drop * (up - down), -0.22 * drop * down);
            face += move;
            // The rows are as long as the face is small, so this turns and scales the way back.
            return ws + (_FaceX.xyz * move.x + _FaceY.xyz * move.y + _FaceZ.xyz * move.z) / max(dot(_FaceX.xyz, _FaceX.xyz), 1e-6);
        }
        float3 Talk(float3 ws) { float3 face; return Talk(ws, face); }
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
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; half3 n : TEXCOORD2; half4 t : TEXCOORD3; half3 sh : TEXCOORD4; float3 face : TEXCOORD5; };

            V vert(A i)
            {
                V o;
                o.ws = Talk(Sway(TransformObjectToWorld(i.pos.xyz), i.c.r), o.face);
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

            // How much of this spot the lids cover, and how dark the lashes make it there. All four eyes are worked out at once; eyes nobody has are of no width.
            half2 Lids(float3 p, float px)
            {
                float4 wide = max(float4(_EyeA.z, _EyeB.z, _EyeC.z, _EyeD.z), 1e-5), up = max(_EyeUp, 1e-5), low = max(_EyeLow, 1e-5);
                float4 off = p.x - float4(_EyeA.x, _EyeB.x, _EyeC.x, _EyeD.x), x = off / wide;
                float4 y = p.y - float4(_EyeA.y, _EyeB.y, _EyeC.y, _EyeD.y) - float4(_EyeA.w, _EyeB.w, _EyeC.w, _EyeD.w) * off;
                float4 arch = saturate(1.0 - x * x), bow = sqrt(arch), shut = _FacePose.x;
                float4 meet = -0.62 * low * arch, upper = lerp(up * bow, meet, shut), under = lerp(-low * bow, meet, shut);
                float4 soft = smoothstep(0.0, 0.45 * up, up * bow - y) * smoothstep(0.0, 0.5 * low, y + low * bow) * smoothstep(0.0, 0.22, arch);
                float4 lash = (y - upper) / (0.05 * wide);
                lash = exp(-lash * lash) * smoothstep(0.0, 0.35, arch) * saturate(shut * 4.0);
                float4 lid = max(soft * max(saturate((y - upper) / px + 0.5), saturate((under - y) / px + 0.5)), lash * 0.9), has = step(float4(0.5, 1.5, 2.5, 3.5), _FaceDepth.w);
                lid *= has; lash *= has;
                return half2(max(max(lid.x, lid.y), max(lid.z, lid.w)), max(max(lash.x, lash.y), max(lash.z, lash.w)));
            }

            half4 frag(V i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half3 col = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half4 m = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, i.uv);
                half4 s = SAMPLE_TEXTURE2D(_SurfaceMap, sampler_SurfaceMap, i.uv);
                float px = max(length(fwidth(i.face.xy)) * 0.85, 1e-5);
                half lids = 0, gap = 0;
                UNITY_BRANCH if (_FacePose.w > 0.5 && _FacePose.x > 0.02 && i.face.z > _FaceDepth.x - 1.2 * _Jaw.y && i.face.z < _FaceDepth.y + 0.8 * _Jaw.y)
                {
                    half2 lid = Lids(i.face, px);
                    lids = lid.x;
                    col = lerp(col, (half3)_Lid.rgb * (1.0 - 0.72 * lid.y), lids);
                    m = lerp(m, half4(_Lid.w, 0, 0, 0), lids);
                }
                col = _SkinRef.w > 0.0 ? PaintSkin(col, m.r) : Paint(col, _SkinTint, _RefLum.x, m.r, 0.10);
                col = Paint(col, _ArmourTint, _RefLum.y, m.g, 0.06);
                col = Paint(col, _TrimTint, _RefLum.z, m.b, 0.04);
                col = Paint(col, _HairTint, _RefLum.w, m.a, 0.10);
                float open = _FacePose.y * _Jaw.z;
                UNITY_BRANCH if (_FacePose.w > 0.5 && open > 0.0004 && i.face.z > _FaceDepth.z - 1.3 * _Jaw.y && i.face.z < _FaceDepth.z + 0.7 * _Jaw.y)
                {
                    // Between the lips: teeth at the top, the tongue at the bottom, and the dark.
                    float q = (i.face.x - _Mouth.x) / (_Mouth.z * (1.0 + _FacePose.z) * 0.9), bow = saturate(1.0 - q * q);
                    float lip = LipLine(i.face.x), top = lip + 0.16 * open * bow, bottom = lip - open * bow, deep = saturate((top - i.face.y) / max(top - bottom, 1e-5));
                    gap = saturate((top - i.face.y) / px + 0.5) * saturate((i.face.y - bottom) / px + 0.5) * step(1e-4, bow) * saturate(open / 0.0012 - 0.3);
                    half3 within = lerp(half3(0.016, 0.005, 0.005), half3(0.17, 0.045, 0.04), smoothstep(0.55, 0.95, deep) * saturate(1.0 - 1.6 * q * q) * smoothstep(0.45, 0.9, _FacePose.y));
                    half teeth = _Jaw.w * saturate((i.face.y - top + 0.2 * _Mouth.z) / px + 0.5) * (1.0 - 0.85 * saturate(1.25 * q * q)) * smoothstep(0.0, 0.05, deep);
                    within = lerp(within, half3(0.42, 0.37, 0.30) * saturate(0.55 + 0.9 * deep), teeth);
                    col = lerp(col, within, gap);
                    m *= 1.0 - gap;
                }
                half3 lamp = col;
                // Clothes and armour go nearly black. Skin and hair stay as they are, and so does whatever shines.
                col = lerp(col, half3(0.0037, 0.0040, 0.0056), _Dusk * 0.8 * (1.0 - saturate(max(max(m.r, m.a), max(lids, gap)))));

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
                nTS = lerp(nTS, half3(0, 0, 1), saturate(lids + gap));
                half side = IS_FRONT_VFACE(face, 1.0, -1.0);
                half3 N = normalize(i.n) * side, T = i.t.xyz, B = cross(normalize(i.n), T) * i.t.w;

                SurfaceData d = (SurfaceData)0;
                d.albedo = saturate(col);
                half flesh = m.r * (1.0 - _Visor);
                d.metallic = s.r * (1.0 - flesh) * (1.0 - blood) * (1.0 - max(lids, gap));
                d.smoothness = lerp(lerp(lerp(lerp(s.a, min(s.a, 0.46), flesh), 0.40, lids), 0.55, gap), 0.70, blood);
                d.normalTS = nTS;
                d.occlusion = 1;
                d.alpha = 1;
                d.emission = NVCalm(lamp * s.b * _Glow) * (1.0 - blood) * (1.0 - max(lids, gap));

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
                float3 ws = Talk(Sway(TransformObjectToWorld(i.pos.xyz), i.c.r));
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
            float4 vert(A i) : SV_POSITION { return Unweld(TransformWorldToHClip(Talk(Sway(TransformObjectToWorld(i.pos.xyz), i.c.r))), i.c.g); }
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
            V vert(A i) { V o; o.cs = Unweld(TransformWorldToHClip(Talk(Sway(TransformObjectToWorld(i.pos.xyz), i.c.r))), i.c.g); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
