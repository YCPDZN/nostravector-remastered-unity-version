#ifndef NV_PROLOGUE_INCLUDED
#define NV_PROLOGUE_INCLUDED
// The look of the prologue: Milky Way, Earth, polar night, snow and storm.
// PrologueDirector.cs pushes the globals; each shader defines the part it needs before including this.

float4 _NVLamp;        // xyz: James's lantern, w: reach in metres
float4 _NVLampColor;   // rgb
float4 _NVWindOffset;  // xyz: how far the wind has carried the snow
float4 _NVStorm;       // x: storm strength, y: fog on characters, z: snow lying on characters
float4 _NVTrail;       // x: where the footprints begin (z), y: where the wanderer is (z), z: their x, w: 1 when visible
#ifdef NV_WORLD_SKY
float4 _NVDay;
#endif
float4 _NVMoon;        // xyz: direction toward the moon, w: strength

float2 NVHash2(float2 p)
{
    float3 q = frac(float3(p.x, p.y, p.x) * float3(0.1031, 0.1030, 0.0973));
    q += dot(q, q.yzx + 33.33);
    return frac((q.xx + q.yz) * q.zy);
}

// Breaks up banding between raymarch steps.
float NVDither(float2 pixel) { return frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715)))); }

#ifdef NV_PHONE
float NVValue(float2 p) { return NVTile(p).y; }
float NVFbm2(float2 p) { return NVTile(p).x; }
float NVFbm2Far(float2 p) { return NVTileFar(p).x; }
#else
float NVValue(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(NVHash2(i).x, NVHash2(i + float2(1.0, 0.0)).x, f.x),
                lerp(NVHash2(i + float2(0.0, 1.0)).x, NVHash2(i + float2(1.0, 1.0)).x, f.x), f.y);
}

float NVFbm2(float2 p)
{
    float s = 0.5 * NVValue(p);
    p = float2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8) * 2.03 + 17.1;
    s += 0.25 * NVValue(p);
    p = float2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8) * 2.01 + 9.7;
    s += 0.125 * NVValue(p);
    p = float2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8) * 2.02 + 3.3;
    return s + 0.0625 * NVValue(p);
}
#define NVFbm2Far NVFbm2
#endif

half3 NVLampLight(float3 ws, float3 n, float wrap)
{
    float3 l = _NVLamp.xyz - ws;
    float d2 = dot(l, l) + 0.22;
    float reach = saturate(1.0 - d2 / max(_NVLamp.w * _NVLamp.w, 0.01));
    float ndl = saturate((dot(n, l) / sqrt(d2) + wrap) / (1.0 + wrap));
    return _NVLampColor.rgb * ndl * reach * reach / d2;
}

// ------------------------------------------------------------ Milky Way
#ifdef NV_GALAXY
// ro and rd are in the galaxy's own space: the disc lies in y = 0 and ends at radius 1. Returns light and how much of the sky it covers.
half4 NVGalaxyMarch(float3 ro, float3 rd, float jitter, float gain)
{
    const float H = 0.13;
    float iy = 1.0 / (abs(rd.y) < 1e-4 ? 1e-4 : rd.y);
    float y0 = (-H - ro.y) * iy, y1 = (H - ro.y) * iy;
    float ta = min(y0, y1), tb = max(y0, y1);
    float a = max(dot(rd.xz, rd.xz), 1e-6), b = dot(ro.xz, rd.xz), c = dot(ro.xz, ro.xz) - 1.0;
    float disc = b * b - a * c;
    if (disc <= 0.0) return half4(0.0, 0.0, 0.0, 0.0);
    disc = sqrt(disc);
    ta = max(max(ta, (-b - disc) / a), 0.0); tb = min(tb, (-b + disc) / a);
    if (tb <= ta) return half4(0.0, 0.0, 0.0, 0.0);
    float tc = clamp(-ro.y * iy, ta, tb);       // where the ray meets the plane: samples crowd around it

    #ifdef NV_PHONE
    const float N = 24.0;
    #else
    const float N = 52.0;
    #endif
    float3 light = float3(0.0, 0.0, 0.0), seen = float3(1.0, 1.0, 1.0);
    for (float k = 0.0; k < N; k += 1.0)
    {
        float u = (k + jitter) / N * 2.0 - 1.0, au = abs(u);
        float span = u < 0.0 ? tc - ta : tb - tc;
        float t = tc + sign(u) * au * sqrt(au) * span;
        float dt = 1.5 * sqrt(au) * span * 2.0 / N;
        float3 p = ro + rd * t;
        float r = length(p.xz), h = abs(p.y);
        float2 lean = float2(sin(p.x * 90.0 + p.z * 40.0), cos(p.z * 95.0 - p.x * 35.0)) * p.y * 0.9; // so clouds billow instead of standing in columns
        float4 m = SAMPLE_TEXTURE2D_LOD(_Map, sampler_Map, (p.xz + lean) * 0.5 + 0.5, 0.0);
        // up close the map runs out of detail, so the same map carries on at a finer scale
        float near = saturate(1.0 - t * 2.6);
        float4 f = SAMPLE_TEXTURE2D_LOD(_Map, sampler_Map, p.xz * 3.7 + 0.31 + p.y * 2.0, 0.0);
        float lum = dot(m.rgb, float3(0.3, 0.5, 0.2));
        m.rgb *= lerp(1.0, 0.45 + 3.2 * dot(f.rgb, float3(0.3, 0.5, 0.2)) + f.a * 0.5, near);
        m.a = saturate(m.a + near * (f.a - 0.35) * 0.5 * step(0.02, lum));
        float hz = 0.0013 + 0.0026 * saturate(lum * 1.6) + 0.020 * exp(-r * 10.0);
        m.rgb *= smoothstep(1.0, 0.86, r);
        float3 glow = m.rgb * m.rgb * (1.3 - 0.3 * m.rgb) * exp(-h / hz) * (0.62 / hz) * lerp(0.42, 1.0, saturate(abs(rd.y) * 1.9));
        float bulge = exp(-length(p * float3(1.0, 1.55, 1.0)) * 26.0);
        glow += float3(1.0, 0.70, 0.40) * bulge * 30.0;
        float dust = m.a * exp(-h / 0.0020) * 330.0 + 1.6 * exp(-h / 0.02);
        float3 through = exp(-dust * float3(0.62, 0.95, 1.35) * dt);
        light += seen * glow * gain * dt;
        seen *= through;
    }
    return half4(light, 1.0 - seen.g);
}
#endif

// ------------------------------------------------------------ Earth
#ifdef NV_EARTH
float2 NVGlobeUV(float3 n)
{
    return float2(atan2(n.x, -n.z) * 0.15915494 + 0.5, asin(clamp(n.y, -1.0, 1.0)) * 0.31830989 + 0.5);
}

float3 NVSunset(float mu) // sunlight that has crossed the air, by the sun's height there
{
    float3 s = float3(smoothstep(-0.16, 0.10, mu), smoothstep(-0.10, 0.18, mu), smoothstep(-0.06, 0.28, mu));
    return s;
}

// ro, rd and sun are in the globe's own space: radius 1, north up. Returns light and coverage.
half4 NVGlobe(float3 ro, float3 rd, float3 sun, float jitter)
{
    float b = dot(ro, rd), cc = dot(ro, ro);
    float hs = b * b - cc + 1.0, ha = b * b - cc + 1.05 * 1.05;
    if (ha <= 0.0 || (b > 0.0 && cc > 1.1025)) return half4(0.0, 0.0, 0.0, 0.0);
    ha = sqrt(ha);
    float ta = max(-b - ha, 0.0), tb = -b + ha;
    bool ground = hs > 0.0 && b < 0.0;
    float3 col = float3(0.0, 0.0, 0.0);
    if (ground)
    {
        tb = -b - sqrt(hs);
        float3 n = ro + rd * tb;
        float2 uv = NVGlobeUV(n);
        float lod = max(0.0, log2(tb * 0.0011 * 652.0));
        float3 day = SAMPLE_TEXTURE2D_LOD(_Day, sampler_Day, uv, lod).rgb;
        float3 det = SAMPLE_TEXTURE2D_LOD(_Detail, sampler_Detail, uv, lod).rgb;
        float2 e = float2(1.0 / 2048.0, 1.0 / 1024.0);
        float hx = SAMPLE_TEXTURE2D_LOD(_Detail, sampler_Detail, uv + float2(e.x, 0.0), lod).b - det.b;
        float hy = SAMPLE_TEXTURE2D_LOD(_Detail, sampler_Detail, uv + float2(0.0, e.y), lod).b - det.b;
        float3 east = normalize(cross(float3(0.0, 1.0, 0.0), n) + float3(1e-5, 0.0, 0.0)), north = cross(n, east);
        float ice = smoothstep(0.55, 0.85, min(day.r, day.b));
        float south = smoothstep(-0.80, -0.92, n.y);
        float relief = NVFbm(n * 46.0, 4), relief2 = NVFbm(n * 46.0 + sun * 0.35, 4);
        float3 bump = normalize(n - (east * hx * -1.0 + north * hy) * 2.6 * (1.0 - 0.8 * south));
        float mu = dot(n, sun), lit = saturate(dot(bump, sun) * 1.05 + 0.02);
        lit *= 1.0 + ice * clamp((relief2 - relief) * 5.0, -0.6, 0.6);
        float3 sunlight = NVSunset(mu) * 2.5;
        float water = saturate((day.b - day.r * 1.25) * 9.0) * (1.0 - ice);
        col = day * sqrt(day) * lit * sunlight * 0.95;
        float3 hv = normalize(sun - rd);
        col += sunlight * float3(1.0, 0.86, 0.68) * water * pow(saturate(dot(n, hv)), 160.0) * 0.42;
        float cloud = smoothstep(0.10, 0.85, det.r + (relief - 0.45) * 0.35 * (1.0 - south)) * (1.0 - 0.75 * south);
        col = lerp(col, sunlight * float3(0.92, 0.95, 1.0) * saturate(mu * 1.1 + 0.06) * 0.85, cloud * 0.92);
        float night = smoothstep(0.02, -0.16, mu);
        col += float3(1.0, 0.66, 0.32) * det.g * det.g * night * 1.5 * (1.0 - cloud * 0.8) * (1.0 - ice);
        col += day * float3(0.0040, 0.0065, 0.012) * (1.0 + 2.0 * ice);  // moonlit ice
    }
    // air, and the southern lights standing in it
    #ifdef NV_PHONE
    const float N = 13.0;
    #else
    const float N = 22.0;
    #endif
    float dt = (tb - ta) / N, thick = 0.0;
    float3 air = float3(0.0, 0.0, 0.0), aurora = float3(0.0, 0.0, 0.0);
    float3 pole = normalize(float3(0.16, -0.97, -0.18));
    for (float k = 0.0; k < N; k += 1.0)
    {
        float3 p = ro + rd * (ta + (k + jitter) * dt);
        float r = length(p), h = max(r - 1.0, 0.0);
        float3 n = p / r;
        float d = exp(-h * 130.0) * dt, mu = dot(n, sun);
        thick += d;
        air += d * NVSunset(mu) * exp(-thick * float3(4.0, 9.0, 21.0));
        #ifdef NV_PHONE
        if (h > 0.05 || dot(n, pole) < 0.84) continue;      // the lights are nowhere near here
        #endif
        float ang = acos(clamp(dot(n, pole), -1.0, 1.0));
        float wob = NVNoise(n * 9.0 + _Time.y * 0.05) * 0.10 + NVNoise(n * 34.0 + _Time.y * 0.10) * 0.022;
        float ring = exp(-pow((ang - 0.27 - wob) / 0.013, 2.0)) + 0.5 * exp(-pow((ang - 0.33 - wob * 1.3) / 0.008, 2.0));
        ring *= 0.35 + 1.1 * NVNoise(n * 60.0 + float3(0.0, _Time.y * 0.2, 0.0));
        float up = smoothstep(0.006, 0.013, h) * exp(-max(h - 0.013, 0.0) * 95.0);
        aurora += ring * up * dt * lerp(float3(0.10, 1.0, 0.50), float3(0.65, 0.18, 0.85), saturate((h - 0.016) * 48.0)) * smoothstep(0.16, -0.12, mu);
    }
    float cs = dot(rd, sun);
    air *= float3(0.62, 1.55, 3.9) * 2.7 * (0.75 + 0.55 * cs * cs);
    air += float3(1.0, 0.75, 0.5) * thick * pow(saturate(cs), 24.0) * 6.0;
    col = col * exp(-thick * float3(2.0, 4.6, 9.5)) + air + aurora * 21.0;
    return half4(col, ground ? 1.0 : saturate(thick * 14.0));
}
#endif

// ------------------------------------------------------------ polar night
#ifdef NV_POLAR_SKY
half3 NVAurora(float3 rd, float jitter)
{
    if (rd.y < 0.02) return half3(0.0, 0.0, 0.0);
    float3 sum = float3(0.0, 0.0, 0.0);
    #ifdef NV_PHONE
    const float N = 14.0;
    #else
    const float N = 40.0;
    #endif
    for (float k = 0.0; k < N; k += 1.0)
    {
        float s = (k + jitter) / N;
        float2 p = rd.xz / (rd.y + 0.10) * (0.95 + 0.85 * s) * 0.80;
        float t = _Time.y;
        #ifdef NV_PHONE
        float2 w = p + 1.1 * NVTile(p * 0.9 + t * 0.022).yx;
        #else
        float2 w = p + 0.55 * float2(NVValue(p * 0.9 + t * 0.025), NVValue(p * 0.9 + 7.0 - t * 0.02)) * 2.0;
        #endif
        float ribbon = abs(NVValue(w * float2(0.42, 1.05) + float2(t * 0.012, 3.0)) - 0.5) * 2.0;
        #ifdef NV_PHONE
        // Low in the sky the steps lie far apart. Softer curtains there, or one would see the gaps.
        float curtain = pow(saturate(1.0 - ribbon * 1.25), lerp(5.0, 11.0, saturate(rd.y * 2.5))) * lerp(0.6, 1.0, saturate(rd.y * 2.5));
        #else
        float curtain = pow(saturate(1.0 - ribbon * 1.25), 11.0);
        #endif
        #ifdef NV_PHONE
        if (curtain < 0.004) continue;                      // most of the sky is dark
        #endif
        curtain *= 0.35 + 1.0 * NVValue(float2(w.x * 6.0 + t * 0.22, w.y * 2.2));
        float fall = smoothstep(0.0, 0.07, s) * exp(-s * 3.1);
        float3 tint = lerp(float3(0.10, 1.0, 0.52), float3(0.50, 0.20, 0.95), smoothstep(0.12, 0.75, s));
        sum += tint * curtain * fall;
    }
    return sum / N * smoothstep(0.02, 0.20, rd.y);
}

half3 NVPolarSky(float3 rd, float jitter)
{
    float up = saturate(rd.y);
    float3 c = lerp(float3(0.040, 0.064, 0.110), float3(0.0045, 0.0085, 0.022), pow(up, 0.42));
    float west = saturate(dot(normalize(float3(rd.x, 0.0, rd.z) + 1e-5), normalize(float3(0.55, 0.0, -0.85))) * 0.5 + 0.5);
    #ifndef NV_WORLD_SKY
    c += float3(0.30, 0.135, 0.075) * exp(-up * 13.0) * pow(west, 7.0) * 0.55;   // the sun that will not rise until spring
    #endif
    c += float3(0.05, 0.075, 0.12) * exp(-up * 6.0) * pow(west, 3.0);

    float3 axis = normalize(float3(0.80, 0.50, 0.30));
    float across = dot(rd, axis), band = exp(-pow(across * 3.4, 2.0));
    #ifdef NV_PHONE
    float2 flat_ = NVFlatten(rd);
    float cl = NVFbm2(flat_ * 4.2 + 3.0), fine = NVFbm2(flat_ * 11.0 + 8.0), murk = NVFbm2(flat_ * 6.0 + 5.3);
    #else
    float cl = NVFbm(rd * 4.2 + 3.0, 5), fine = NVFbm(rd * 13.0 + 8.0, 4), murk = NVFbm(rd * float3(6.0, 6.0, 6.0) + 21.0, 5);
    #endif
    float dust = smoothstep(0.40, 0.62, murk + 0.16 * exp(-pow(across * 9.0, 2.0)));
    float heart = exp(-pow(across * 5.5, 2.0)) * smoothstep(-0.2, 0.9, dot(rd, normalize(float3(-0.42, 0.62, -0.66))));
    float3 milk = float3(0.120, 0.145, 0.215) * band * cl * cl * 4.2 + float3(0.36, 0.24, 0.155) * heart * (0.25 + fine) * 0.95;
    c += milk * (1.0 - 0.86 * dust * band);

    float veil = 1.0 - 0.7 * dust * band;
    for (float k = 0.0; k < 3.0; k += 1.0)
    {
        float n = 58.0 + 62.0 * k, keep = 0.05 + 0.05 * k + band * 0.30;
        float3 id = floor(rd * n);
        float h = NVHash(id + n);
        float3 o = float3(NVHash(id + 11.3), NVHash(id + 27.7), NVHash(id + 41.9));
        float d = length(rd - normalize(id + o * 0.5 + 0.25));
        float size = 0.00075 - 0.00012 * k;
        float tw = 0.75 + 0.25 * sin(_Time.y * (2.0 + 4.0 * o.x) + 40.0 * o.y);
        float mag = 0.25 + 9.0 * pow(o.z, 14.0);
        float3 tint = lerp(float3(1.0, 0.78, 0.55), float3(0.66, 0.80, 1.0), smoothstep(0.1, 0.5, o.y));
        c += tint * step(h, keep) * exp(-d * d / (size * size)) * tw * mag * veil * smoothstep(0.0, 0.12, rd.y);
    }
    float md = dot(rd, normalize(_NVMoon.xyz));
    c += float3(0.60, 0.72, 0.95) * _NVMoon.w * (0.16 * pow(saturate(md), 90.0) + 0.035 * pow(saturate(md), 9.0));
    #ifdef NV_WORLD_SKY
    if (_NVDay.z > 0.01) c += NVAurora(rd, jitter) * 8.5 * _NVDay.z;     // only near the poles
    #else
    c += NVAurora(rd, jitter) * 8.5;
    #endif
    return c;
}
#endif

// ------------------------------------------------------------ snow and ice
#ifdef NV_SNOW
float NVPrint(float2 q, float2 c) // one boot, 30 cm long
{
    float2 d = (q - c) / float2(0.105, 0.19);
    float l = dot(d, d);
    return -smoothstep(1.25, 0.55, l) + 0.35 * exp(-pow((sqrt(l) - 1.35) * 4.0, 2.0));
}

float NVTracks(float2 p)
{
    float h = 0.0;
    if (_NVTrail.w > 0.0 && abs(p.x - _NVTrail.z) < 1.0 && p.y > _NVTrail.x && p.y < _NVTrail.y + 0.3)
    {
        float2 q = float2(p.x - _NVTrail.z, p.y);
        float cell = floor(q.y / 0.56), side = frac(cell * 0.5) < 0.25 ? -1.0 : 1.0;
        q.x += (NVHash2(float2(cell, 3.0)).x - 0.5) * 0.07;
        float away = saturate((_NVTrail.y - p.y) / 7.0);    // the wind fills them in
        h += NVPrint(q, float2(side * 0.13, (cell + 0.5) * 0.56)) * 0.085 * (1.0 - 0.75 * away);
        h -= 0.022 * exp(-q.x * q.x * 14.0) * (1.0 - away);
    }
    return h;
}

float NVSnowDetail(float2 p, float close)
{
    float2 w = float2(p.x * -0.95 + p.y * 0.31, p.x * 0.31 + p.y * 0.95);
    float drift = NVValue(w * float2(0.55, 2.3) + NVValue(w * 0.7) * 1.6);
    float h = (1.0 - abs(drift * 2.0 - 1.0)) * 0.060;
    h += NVValue(w * float2(2.4, 9.0)) * 0.014 * close + NVValue(p * 34.0) * 0.0035 * close;
    return h + NVTracks(p);
}

#ifdef NV_PHONE
// The slope of NVSnowDetail in x and z. The picture knows its own slope, so one look is enough where the other needs three.
float2 NVSnowSlope(float2 p, float close, float e)
{
    float2 w = float2(p.x * -0.95 + p.y * 0.31, p.x * 0.31 + p.y * 0.95);
    float4 drift = NVTileFar(w * float2(0.55, 2.3) + NVTileFar(w * 0.7).y * 1.6), fine = NVTileFar(w * float2(2.4, 9.0));
    float2 s = drift.zw * float2(0.55, 2.3) * (-0.12 * clamp((drift.y * 2.0 - 1.0) * 8.0, -1.0, 1.0)) + fine.zw * float2(2.4, 9.0) * (0.014 * close);
    s = float2(s.x * -0.95 + s.y * 0.31, s.x * 0.31 + s.y * 0.95);
    if (_NVTrail.w > 0.0 && abs(p.x - _NVTrail.z) < 1.0)
    {
        float h = NVTracks(p);
        s += float2(NVTracks(p + float2(e, 0.0)) - h, NVTracks(p + float2(0.0, e)) - h) / e;
    }
    return s;
}
#endif

half3 NVSnow(float3 ws, float3 N0, float3 cam, float shadow, float rocky)
{
    float3 v = cam - ws;
    float dist = length(v);
    float3 V = v / dist, L = normalize(_NVMoon.xyz);
    float close = saturate(1.0 - dist / 26.0), mid = saturate(1.0 - dist / 160.0);
    float3 N = N0;
    #ifdef NV_PHONE
    float2 slope = NVSnowSlope(ws.xz, close, 0.012 + dist * 0.0016) * (mid * 0.85);
    N = normalize(N0 - float3(slope.x, 0.0, slope.y));
    #else
    if (mid > 0.0)
    {
        float e = 0.012 + dist * 0.0016;
        float h0 = NVSnowDetail(ws.xz, close);
        float hx = NVSnowDetail(ws.xz + float2(e, 0.0), close), hz = NVSnowDetail(ws.xz + float2(0.0, e), close);
        N = normalize(N0 - float3(hx - h0, 0.0, hz - h0) / e * mid * 0.85);
    }
    #endif
    // bare rock where it is too steep for snow to lie
    float grit = NVFbm2Far(ws.xz * 0.021 + ws.y * 0.035), crag = NVFbm2Far(float2(ws.x + ws.z, ws.y * 2.4) * 0.055);
    float bare = rocky * smoothstep(0.56, 0.32, N0.y + (grit - 0.45) * 0.55 + (crag - 0.45) * 0.30);
    N = normalize(lerp(N, N0 + float3(crag - 0.45, (grit - 0.45) * 0.5, 0.45 - crag) * 1.1, rocky * 0.55));
    float3 albedo = lerp(float3(0.80, 0.86, 0.94), float3(0.060, 0.064, 0.075) * (0.5 + 1.6 * crag), bare);

    float ndl = dot(N, L), key = saturate(ndl) * saturate(dot(N0, L) * 5.0 + 0.5) * shadow;
    float under = saturate(ndl * 0.5 + 0.5);
    float3 moon = float3(0.62, 0.76, 1.0) * _NVMoon.w;
    float3 light = moon * key * 1.25 + float3(0.10, 0.20, 0.44) * _NVMoon.w * under * under * 0.22 * (1.0 - bare);
    light += lerp(float3(0.020, 0.034, 0.066), float3(0.055, 0.100, 0.135), N.y * 0.5 + 0.5);
    light += float3(0.008, 0.038, 0.026) * saturate(N.y) * (0.7 + 0.3 * sin(_Time.y * 0.35));       // aurora overhead
    light += NVLampLight(ws, N, 0.30) * 1.05;
    float3 col = albedo * light;

    // ice crystals catching the moon and the lantern
    if (close > 0.0 && bare < 0.5)
    {
        float2 g = ws.xz * 85.0;
        float2 id = floor(g), r = NVHash2(id);
        float3 facet = normalize(float3(r.x * 2.0 - 1.0, 0.9, r.y * 2.0 - 1.0));
        float dotSize = smoothstep(0.42, 0.10, length(frac(g) - 0.5)) * step(0.72, NVHash2(id + 5.7).x);
        float glintMoon = pow(saturate(dot(facet, normalize(L + V))), 340.0) * key;
        float3 toLamp = normalize(_NVLamp.xyz - ws);
        float glintLamp = pow(saturate(dot(facet, normalize(toLamp + V))), 260.0);
        col += (moon * glintMoon * 26.0 + NVLampLight(ws, N, 0.3) * glintLamp * 9.0) * dotSize * close;
    }
    float3 H = normalize(L + V);
    col += moon * pow(saturate(dot(N, H)), 34.0) * key * 0.30 * (1.0 - bare);

    // snow snakes: loose powder racing over the surface
    float2 s = ws.xz - _NVWindOffset.xz;
    float2 sw = float2(s.x * -0.95 + s.y * 0.31, s.x * 0.31 + s.y * 0.95);
    float snake = NVFbm2(sw * float2(0.11, 1.05) + NVFbm2(sw * 0.16) * 2.2);
    snake = smoothstep(0.46, 0.74, snake) * (0.20 + 0.80 * _NVStorm.x) * saturate(1.15 - dist / 240.0) * (1.0 - 0.6 * rocky);
    float3 powder = moon * 0.36 + float3(0.050, 0.085, 0.125) + NVLampLight(ws + float3(0.0, 0.25, 0.0), float3(0.0, 1.0, 0.0), 1.0) * 0.55;
    return lerp(col, powder, snake * 0.62);
}
#endif

// ------------------------------------------------------------ blowing snow
#ifdef NV_FLAKES
// One flake: seed is its place in the box that follows the camera, corner is -1..1 across the quad.
void NVFlake(float4 seed, float2 corner, float3 cam, float3 ahead, float px, out float3 ws, out half4 tint)
{
    float3 box = float3(26.0, 13.0, 26.0);
    float pace = 0.75 + 0.5 * seed.w;
    float3 wind = float3(-15.0, -2.4, 5.0) * (0.25 + 0.75 * _NVStorm.x);
    float3 p = seed.xyz * box + _NVWindOffset.xyz * pace;
    p += 0.35 * float3(sin(_Time.y * 1.9 + seed.w * 60.0), cos(_Time.y * 1.6 + seed.x * 50.0), sin(_Time.y * 1.3 + seed.z * 70.0));
    float3 c = cam + ahead * 9.0;
    p = c + (frac((p - c) / box + 0.5) - 0.5) * box;

    float3 v = p - cam;
    float d = length(v), size = lerp(0.0045, 0.016, seed.w * seed.w);
    float flakeWidth = max(size, d * px * 0.75);                    // never thinner than a pixel; dimmer instead
    float3 along = normalize(wind * pace), across = normalize(cross(along, v));
    ws = p + across * corner.x * flakeWidth + along * corner.y * (flakeWidth + length(wind) * pace * 0.0065);

    float shown = step(frac(seed.w * 7.31 + seed.x * 3.7), 0.12 + 0.88 * _NVStorm.x);
    float a = shown * smoothstep(0.35, 1.3, d) * smoothstep(17.0, 9.0, d) * min(1.0, size * size / (flakeWidth * flakeWidth) * 1.6 + 0.12);
    float3 light = float3(0.20, 0.28, 0.40) * (0.35 + _NVMoon.w) + NVLampLight(p, normalize(cam - p), 1.0) * 1.3;
    tint = half4(light, a);
}
#endif

#ifdef NV_VEIL
// A sheet of blown powder standing across the view. Returns colour and coverage.
half4 NVVeilSheet(float3 ws, float depth, float layer)
{
    float2 p = float2(ws.x * -0.95 + ws.z * 0.31, ws.y) - float2(dot(_NVWindOffset.xz, float2(-0.95, 0.31)), _NVWindOffset.y * 0.3) + layer * 17.0;
    float n = NVFbm2(p * float2(0.10, 0.30) + NVFbm2(p * float2(0.22, 0.5)) * 1.7);
    float gust = smoothstep(0.34, 0.78, n);
    float low = exp(-max(ws.y, 0.0) * 0.20);
    float a = gust * _NVStorm.x * (0.16 + 0.44 * low) * smoothstep(-0.15, 0.9, ws.y + 0.2 * n) * smoothstep(1.0, 4.0, depth);
    float3 light = float3(0.10, 0.145, 0.215) * (0.45 + 1.1 * _NVMoon.w) + NVLampLight(ws, float3(0.0, 1.0, 0.0), 4.0) * 0.62;
    return half4(light, saturate(a));
}
#endif
#endif
