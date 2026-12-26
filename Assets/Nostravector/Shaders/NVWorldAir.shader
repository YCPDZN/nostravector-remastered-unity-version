Shader "Nostravector/World Air"
{
    // The air of a world: the bright edge it has from outside, and the whole sky for whoever is in it. Drawn on the inside of a ball a little
    // bigger than the world, so land and ships hide it as they should.
    Properties { _Bend ("(growth only)", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent-60" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" "IgnoreProjector"="True" }
        Pass
        {
            Blend One SrcAlpha, Zero One
            ZWrite Off Cull Front
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NVCommon.hlsl"
            #include "NVOrb.hlsl"
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; };
            V vert(float4 pos : POSITION) { V o; o.ws = TransformObjectToWorld(pos.xyz); o.cs = TransformWorldToHClip(o.ws); return o; }
            half4 frag(V i) : SV_Target
            {
                float3 eye = (_WorldSpaceCameraPos - _Centre.xyz) / _Centre.w, d = normalize(i.ws - _WorldSpaceCameraPos);
                float2 top = NVMeet(eye, d, 1.0 + NV_TOP);
                if (top.x > top.y || top.y < 0.0) return half4(0, 0, 0, 1);
                float from = max(top.x, 0.0), to = top.y;
                float2 ground = NVMeet(eye, d, 0.998);
                if (ground.x < ground.y && ground.x > 0.0) to = min(to, ground.x);
                float4 air = NVAirBetween(eye, d, from, to, NV_AIR_STEPS, 1.0);
                float3 c = air.rgb;
                float through = air.a;
                if (_Clouds.w > 0.001)
                {
                    // From below, and at the edge of the ball. Whatever lies over the land is drawn with the land.
                    float2 m = NVMeet(eye, d, 1.0 + NV_CLOUDS);
                    bool under = dot(eye, eye) < (1.0 + NV_CLOUDS) * (1.0 + NV_CLOUDS);
                    float at = under ? m.y : m.x;
                    if (m.x < m.y && at > 0.0 && at < to)
                    {
                        float3 p = normalize(eye + d * at);
                        float2 k = NVCloudAt(TransformWorldToObjectDir(p));
                        // Those near the horizon sink into the air, and those around one's head are only fog
                        float4 before = NVAirBetween(eye, d, from, at, 3, 1.0);
                        float a = k.x * saturate(at * 60.0) * saturate(abs(dot(p, d)) * 9.0);
                        c = lerp(c, NVCloudColour(p, under ? 0.55 + 0.45 * k.y : k.y) * before.a + before.rgb, a);
                        through *= 1.0 - a;
                    }
                }
                return half4(max(c, 0.0), through);
            }
            ENDHLSL
        }
    }
}
