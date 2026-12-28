#ifndef NV_COMMON_INCLUDED
#define NV_COMMON_INCLUDED
// Shared atmosphere for every NOSTRAVECTOR shader. Values are pushed by Atmosphere.cs.

float4 _NVSunDir;      // xyz: direction toward the star
half4  _NVFogColor;    // mist away from the star
half4  _NVFogSun;      // mist in front of the star
float4 _NVFogParams;   // x density, y sea level, z height falloff, w start distance
float4 _NVDetail;      // x cloud march steps, y vector-field density

// Phones cannot afford to work out noise for every pixel, so there it comes from a small picture made by NoiseMap.cs.
// Everything between NV_PHONE and #else is only compiled for Android and iOS.
#ifdef SHADER_API_MOBILE
#define NV_PHONE
TEXTURE2D(_NVNoiseMap); SAMPLER(sampler_NVNoiseMap);
// Repeats every 16 units. x: four octaves (NVFbm2), y: one octave (NVValue), zw: the slope of y.
float4 NVUntile(float4 t) { return float4(t.xy, (t.zw - 0.5) * 4.0); }
float4 NVTile(float2 p) { return NVUntile(SAMPLE_TEXTURE2D_LOD(_NVNoiseMap, sampler_NVNoiseMap, p * (1.0 / 16.0), 0.0)); }
// For surfaces that run into the distance. Not inside branches or loops.
float4 NVTileFar(float2 p) { return NVUntile(SAMPLE_TEXTURE2D(_NVNoiseMap, sampler_NVNoiseMap, p * (1.0 / 16.0))); }
// Directions on a flat sheet, without a seam where the sky is seen.
float2 NVFlatten(float3 rd) { return rd.xz * (1.7 / (1.0 + abs(rd.y))); }
#endif

half NVFogAmount(float3 v)
{
    float d = max(length(v) - _NVFogParams.w, 0.0);
    float b = _NVFogParams.z;
    float k = _NVFogParams.x * exp(-max(_WorldSpaceCameraPos.y - _NVFogParams.y, 0.0) * b);
    float dy = clamp(v.y * b, -30.0, 60.0);
    float h = abs(dy) < 1e-3 ? 1.0 : (1.0 - exp(-dy)) / dy;
    return 1.0 - exp(-min(k * d * h, 40.0));
}

half3 NVFogTint(float3 rd)
{
    float s = saturate(dot(rd, _NVSunDir.xyz));
    float s2 = s * s;
    return lerp(_NVFogColor.rgb, _NVFogSun.rgb, saturate(0.55 * s2 * s2 * s2 + 0.45 * pow(s, 60.0)));
}

half3 NVApplyFog(half3 col, float3 posWS)
{
    float3 v = posWS - _WorldSpaceCameraPos;
    return lerp(col, NVFogTint(normalize(v)), NVFogAmount(v));
}

float NVHash(float3 p)
{
    p = frac(p * 0.3183099 + 0.1);
    p *= 17.0;
    return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
}

float NVNoise(float3 x)
{
    float3 i = floor(x), f = frac(x);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(lerp(NVHash(i), NVHash(i + float3(1,0,0)), f.x),
                     lerp(NVHash(i + float3(0,1,0)), NVHash(i + float3(1,1,0)), f.x), f.y),
                lerp(lerp(NVHash(i + float3(0,0,1)), NVHash(i + float3(1,0,1)), f.x),
                     lerp(NVHash(i + float3(0,1,1)), NVHash(i + float3(1,1,1)), f.x), f.y), f.z);
}

float NVFbm(float3 p, int octaves)
{
    float a = 0.5, s = 0.0;
    for (int i = 0; i < octaves; i++)
    {
        s += a * NVNoise(p);
        p = p.zxy * 2.03 + 17.1;
        a *= 0.5;
    }
    return s;
}

// Basis that always faces the camera; z points at the viewer.
void NVFacingBasis(float3 center, out float3 r, out float3 u, out float3 f)
{
    f = normalize(_WorldSpaceCameraPos - center);
    r = normalize(cross(float3(0, 1, 0), -f));
    u = cross(-f, r);
}
// Whatever shines keeps its colour. Without a limit the brightest of it turns white, and the bloom smears that over everything around it.
half3 NVCalm(half3 c)
{
    half most = max(c.r, max(c.g, c.b));
    return most > 0.8 ? c * ((0.8 + (most - 0.8) * 0.12) / most) : c;
}

#endif
