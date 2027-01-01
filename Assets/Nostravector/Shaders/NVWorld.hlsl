#ifndef NV_WORLD_INCLUDED
#define NV_WORLD_INCLUDED
// Light and air on the planet's surface. PlanetSky.cs pushes the globals.
#include "NVLamps.hlsl"
#ifndef NV_WORLD_SKY
float4 _NVDay;        // x: daylight 0..1, y: the sun's height (sine), z: how strong the aurora is, w: cloud cover
#endif
float4 _NVZenith;     // rgb: overhead
float4 _NVHorizon;    // rgb: along the horizon
float4 _NVSunward;    // rgb: along the horizon under the sun or the moon

// Everything a surface gets besides lamps: sun or moon, the sky above it, and the glow of the ground below.
half3 NVOutdoors(half3 albedo, float3 N, float3 ws, half shadow, half wrap)
{
    Light sun = GetMainLight();
    half ndl = saturate((dot(N, sun.direction) + wrap) / (1.0 + wrap));
    half3 light = sun.color * ndl * shadow + SampleSH(N);
    light += half3(0.010, 0.046, 0.032) * _NVDay.z * saturate(N.y) * (0.7 + 0.3 * sin(_Time.y * 0.35));
    return albedo * (light + NVLampLight(ws, N, 0.3) + NVBuiltLamps(ws, N, 0.12));
}

half NVShadow(float3 ws)
{
    float d = length(ws - _WorldSpaceCameraPos);
    if (d > 42.0) return 1.0;
    half s = GetMainLight(TransformWorldToShadowCoord(ws)).shadowAttenuation;
    return lerp(s, 1.0, saturate((d - 32.0) / 9.0));
}

// Air between the camera and a far surface takes on the colour of the sky behind it.
half3 NVHaze(half3 col, float3 ws)
{
    float3 v = ws - _WorldSpaceCameraPos;
    float3 rd = normalize(v);
    float s = saturate(dot(rd, _NVSunDir.xyz)), s2 = s * s;
    half3 air = lerp(_NVHorizon.rgb, _NVSunward.rgb, 0.55 * s2 * s2 * s2);
    return lerp(col, air, NVFogAmount(v));
}
#endif
