#ifndef NV_ORB_INCLUDED
#define NV_ORB_INCLUDED
// A world one can fly round and land on: its air, its clouds and the light on it. Heavens.cs fills in the numbers. Shared by the ground
// (NVWorldGround.shader), the air around it (NVWorldAir.shader) and what grows on it (NVWorldGrowth.shader).
// Everything about air is measured in the world's own radius, so it is the same however far away it is drawn.

CBUFFER_START(UnityPerMaterial)
    float4 _Centre;     // where its middle is in the scene, w: its radius there
    float4 _Sun;        // toward its star, w: how strong that is
    float4 _SunColour;
    float4 _Zenith;     // the air: overhead, w: how much air there is
    float4 _Horizon;    // along the horizon, w: how much of it lies between here and the hills
    float4 _Clouds;     // their colour, w: how much of the sky they cover
    float4 _Where;      // what makes its noise different from that of every other world
    float4 _Shape;      // x: metres to its highest peaks, y: radius in metres, z: 1 for a giant of gas, w: 1 if there is a sea
    float4 _Climate;    // x: height of the snow at the equator, y: how much lower it lies at the poles, z: lit cities, w: glowing fissures
    float4 _Low, _Mid, _Forest, _Rock, _Snow, _Sand;
    float4 _Sea;        // w: how much it glows
    float _Bend;        // growth: how far the wind moves it
CBUFFER_END
float4 _NVTorch;        // a lamp the wanderer or the ship carries: where it is, w: its reach
float4 _NVTorchColour;

#define NV_TOP 0.13     // where the air ends
#define NV_THIN 0.030   // the height at which there is a third of it left
#define NV_CLOUDS 0.040 // how high the clouds are

#ifdef NV_PHONE
#define NV_AIR_STEPS 5
#define NV_HAZE_STEPS 2
#define NV_CLOUD_OCTAVES 3
#else
#define NV_AIR_STEPS 8
#define NV_HAZE_STEPS 4
#define NV_CLOUD_OCTAVES 5
#endif

// From o along d, between two lengths. rgb: light the air sends, a: how much comes through it.
float4 NVAirBetween(float3 o, float3 d, float from, float to, int steps, float much)
{
    float dt = max(to - from, 0.0) / steps, depth = 0.0, lit = 0.0, low = 0.0;
    for (int i = 0; i < steps; i++)
    {
        float3 p = o + d * (from + (i + 0.5) * dt);
        float r = length(p), up = r - 1.0, dens = exp(-max(up, 0.0) / NV_THIN) * saturate((NV_TOP - up) * 22.0), mu = dot(p, _Sun.xyz) / r;
        depth += dens; lit += dens * smoothstep(-0.30, 0.20, mu); low += dens * smoothstep(0.40, -0.10, mu);
    }
    float q = max(depth, 1e-6);
    lit /= q; low /= q;
    depth *= dt / NV_THIN * _Zenith.w * much;
    float thick = 1.0 - exp(-depth * 1.5);
    float3 c = lerp(_Zenith.rgb, _Horizon.rgb, 1.0 - exp(-depth * 0.50));
    // Low light has a long way through it: red at the edge of the night
    float s = saturate(dot(d, _Sun.xyz)), s2 = s * s, s8 = s2 * s2 * s2 * s2;
    float3 dusk = c * float3(1.35, 0.62, 0.40) + _SunColour.rgb * float3(0.60, 0.17, 0.04) * (0.18 + 0.82 * s2 * s2);
    c = lerp(c, dusk, low * 0.80) + _SunColour.rgb * lerp(float3(1.0, 0.92, 0.80), float3(1.0, 0.45, 0.18), low) * (0.10 * s8 + 0.34 * s8 * s8 * s8);
    return float4(c * (lit * thick * _Sun.w), 1.0 - thick * (0.12 + 0.88 * lit));
}

// How much cloud there is over a place on a ball of radius 1, and how bright it is.
float2 NVCloudAt(float3 p)
{
    if (_Clouds.w <= 0.001) return 0;
    float3 q = p * 3.3 + _Where.xyz + float3(_Time.y * 0.0016, 0.0, _Time.y * 0.0011);
    float w = NVFbm(q * 0.8 + 7.0, 2);
    q += float3(w, w * 0.4, -w) * 1.5;
    float n = NVFbm(q * 1.6, NV_CLOUD_OCTAVES), edge = lerp(0.66, 0.31, _Clouds.w);
    float a = smoothstep(edge, edge + 0.17, n);
    if (a <= 0.0) return 0;
    // Darker where more of it stands between here and the light
    float n2 = NVFbm((q + _Sun.xyz * 0.11) * 1.6, 3);
    return float2(a * 0.94, saturate(0.74 + (n - n2) * 2.6 + (1.0 - a) * 0.25));
}
float3 NVCloudColour(float3 p, float shade)
{
    float mu = dot(p, _Sun.xyz), day = smoothstep(-0.16, 0.24, mu);
    float3 sun = _SunColour.rgb * lerp(float3(1.0, 0.42, 0.20), 1.0, smoothstep(-0.02, 0.32, mu)) * _Sun.w;
    return _Clouds.rgb * (sun * day * shade * 0.95 + lerp(_Zenith.rgb, _Horizon.rgb, 0.5) * day * 0.30 + 0.004);
}
// Where a line meets a ball of that radius around the middle. No meeting: x > y.
float2 NVMeet(float3 o, float3 d, float r)
{
    float b = dot(o, d), c = dot(o, o) - r * r, h = b * b - c;
    if (h < 0.0) return float2(1.0, -1.0);
    h = sqrt(h);
    return float2(-b - h, -b + h);
}

#include "NVLamps.hlsl"
float3 NVTorchLight(float3 ws, float3 n)
{
    float3 l = _NVTorch.xyz - ws;
    float d2 = dot(l, l) + 0.6, reach = saturate(1.0 - d2 / max(_NVTorch.w * _NVTorch.w, 0.01));
    return _NVTorchColour.rgb * (saturate(dot(n, l) / sqrt(d2) + 0.25) * reach * reach / d2) + NVBuiltLamps(ws, n, 0.12);
}

// The light at one place. up: away from the middle; mu: how high the star stands; shade: clouds and shadows.
float3 NVDaylight(float3 n, float3 up, float mu, float shade, float wrap)
{
    float day = smoothstep(-0.14, 0.24, mu), clear = _Zenith.w > 0.0 ? 1.0 : 0.0;
    float3 warm = lerp(1.0, lerp(float3(1.0, 0.36, 0.13), 1.0, smoothstep(-0.03, 0.34, mu)), clear);
    // Without air it is day or night, and nothing between.
    float seen = lerp(smoothstep(-0.015, 0.03, mu), smoothstep(-0.10, 0.10, mu), clear);
    float3 sun = _SunColour.rgb * warm * (saturate((dot(n, _Sun.xyz) + wrap) / (1.0 + wrap)) * seen * shade * _Sun.w * lerp(1.7, 1.0, clear));
    float3 sky = lerp(_Horizon.rgb, _Zenith.rgb, saturate(dot(n, up) * 0.5 + 0.5)) * (day * saturate(_Zenith.w * 3.0) * 0.90);
    return sun + sky + float3(0.012, 0.014, 0.021) + _SunColour.rgb * (lerp(0.13, 0.05, clear) * day);
}

// Air, and clouds that lie between, over a surface that is so far away.
float3 NVThroughAir(float3 c, float3 ws)
{
    if (_Zenith.w <= 0.0) return c;
    float3 eye = (_WorldSpaceCameraPos - _Centre.xyz) / _Centre.w, to = (ws - _Centre.xyz) / _Centre.w, d = to - eye;
    float far = length(d);
    d /= far;
    if (_Clouds.w > 0.001 && dot(eye, eye) > (1.0 + NV_CLOUDS) * (1.0 + NV_CLOUDS))
    {
        // Only seen from above here. From below they are part of the sky.
        float2 m = NVMeet(eye, d, 1.0 + NV_CLOUDS);
        if (m.x < m.y && m.x < far)
        {
            float3 p = normalize(eye + d * m.x);
            float2 k = NVCloudAt(TransformWorldToObjectDir(p));
            c = lerp(c, NVCloudColour(p, k.y), k.x * saturate(m.x * 60.0));
        }
    }
    float2 top = NVMeet(eye, d, 1.0 + NV_TOP);
    float4 air = NVAirBetween(eye, d, max(top.x, 0.0), far, NV_HAZE_STEPS, _Horizon.w);
    return c * air.a + air.rgb;
}
#endif
