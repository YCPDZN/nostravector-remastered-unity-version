Shader "Nostravector/Storm Fall"
{
    // Rain, dust, snow, ash or embers: one mesh from PrologueMeshes.Flakes, which the wind carries around the camera for ever.
    Properties
    {
        _Tint ("Colour, a: how much one hides", Vector) = (1, 1, 1, 0.6)
        _Offset ("How far the wind has come", Vector) = (0, 0, 0, 0)
        _Speed ("Metres a second", Vector) = (1, -1, 0, 0)
        _Shape ("x: width, y: seconds it is drawn out, z: how it sways", Vector) = (0.03, 0.01, 0, 0)
        _Roof ("Where nothing falls, w: how far around", Vector) = (0, 0, 0, 0)
        _Strength ("How much of it", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent+20" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" "IgnoreProjector"="True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha, Zero One
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint, _Offset, _Speed, _Shape, _Roof; float _Strength;
            CBUFFER_END
            struct A { float4 seed : POSITION; float4 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            V vert(A i)
            {
                V o;
                const float3 box = float3(38.0, 20.0, 38.0);
                float3 seed = i.seed.xyz, cam = _WorldSpaceCameraPos, ahead = -UNITY_MATRIX_V[2].xyz;
                float own = i.uv.z, pace = 0.72 + 0.56 * own;
                float3 p = seed * box + _Offset.xyz * pace;
                p += _Shape.z * float3(sin(_Time.y * 1.9 + own * 60.0), cos(_Time.y * 1.6 + seed.x * 50.0), sin(_Time.y * 1.3 + seed.z * 70.0));
                float3 c = cam + ahead * 11.0;
                p = c + (frac((p - c) / box + 0.5) - 0.5) * box;
                float3 v = p - cam;
                float d = length(v), px = 2.0 / (_ScreenParams.y * abs(UNITY_MATRIX_P._m11));
                float size = _Shape.x * (0.55 + 0.9 * frac(own * 7.31 + seed.y)), wide = max(size, d * px * 0.8);     // never thinner than a pixel; dimmer instead
                float3 way = _Speed.xyz * pace, along = normalize(way + float3(0.0, 1e-3, 0.0)), across = cross(along, v / max(d, 1e-3));
                across = normalize(across + float3(1e-4, 0.0, 0.0));
                float3 ws = p + across * i.uv.x * wide + along * i.uv.y * (wide + length(way) * _Shape.y * 0.5);
                float a = _Tint.a * step(frac(own * 5.17 + seed.x * 3.7), _Strength) * smoothstep(1.4, 4.5, d) * smoothstep(23.0, 12.0, d) * min(1.0, size * size / (wide * wide) * 1.5 + 0.16);
                if (_Roof.w > 0.0) a *= smoothstep(_Roof.w - 0.8, _Roof.w + 0.8, length(p.xz - _Roof.xz));
                o.cs = TransformWorldToHClip(ws); o.uv = i.uv.xy; o.c = half4(_Tint.rgb, a);
                return o;
            }
            half4 frag(V i) : SV_Target { half g = saturate(1.0 - dot(i.uv, i.uv)); return half4(i.c.rgb, i.c.a * g); }
            ENDHLSL
        }
    }
}
