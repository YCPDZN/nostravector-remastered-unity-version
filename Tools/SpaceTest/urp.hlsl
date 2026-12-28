// Stands in for the parts of URP that the shaders of space use, so that look.py can draw them without Unity. Same formulas, no shadows.
#ifndef STAND_IN
#define STAND_IN
#define CBUFFER_START(n) cbuffer n {
#define CBUFFER_END };
#define TEXTURE2D(n) Texture2D n
#define SAMPLER(n) SamplerState n
#define SAMPLE_TEXTURE2D(t,s,u) t.Sample(s,u)
#define SAMPLE_TEXTURE2D_LOD(t,s,u,l) t.SampleLevel(s,u,l)
#define SAMPLE_TEXTURE2D_GRAD(t,s,u,x,y) t.SampleGrad(s,u,x,y)
#define UNITY_BRANCH
#define FRONT_FACE_TYPE bool
#define FRONT_FACE_SEMANTIC SV_IsFrontFace
#define IS_FRONT_VFACE(f,a,b) ((f)?(a):(b))
#define half float
#define half2 float2
#define half3 float3
#define half4 float4
#define _ADDITIONAL_LIGHTS
cbuffer Scene { float4x4 sceneModel, sceneBack, sceneView; float4 _Time; float4 sceneEye, sceneSun, sceneSunColour, sceneAbove, sceneAround, sceneBelow, sceneMany; float4 lampAt[16], lampColour[16]; };
#define _WorldSpaceCameraPos sceneEye.xyz
TextureCube sceneMirror; SamplerState sampler_sceneMirror;
float3 TransformObjectToWorld(float3 p) { return mul(sceneModel, float4(p, 1.0)).xyz; }
float3 TransformWorldToObject(float3 p) { return mul(sceneBack, float4(p, 1.0)).xyz; }
float4 TransformWorldToHClip(float3 p) { return mul(sceneView, float4(p, 1.0)); }
float4 TransformObjectToHClip(float3 p) { return TransformWorldToHClip(TransformObjectToWorld(p)); }
float3 TransformObjectToWorldDir(float3 d, bool one = true) { float3 v = mul((float3x3)sceneModel, d); return one ? normalize(v) : v; }
float3 TransformWorldToObjectDir(float3 d, bool one = true) { float3 v = mul((float3x3)sceneBack, d); return one ? normalize(v) : v; }
float3 TransformObjectToWorldNormal(float3 n) { return normalize(mul(n, (float3x3)sceneBack)); }
float3 NormalizeNormalPerPixel(float3 n) { return normalize(n); }
float3 GetWorldSpaceNormalizeViewDir(float3 p) { return normalize(sceneEye.xyz - p); }
float2 GetNormalizedScreenSpaceUV(float4 p) { return p.xy; }
float4 TransformWorldToShadowCoord(float3 p) { return float4(p, 1.0); }
float GetOddNegativeScale() { return 1.0; }
float3 SampleSH(float3 n) { float u = n.y; return u > 0.0 ? lerp(sceneAround.rgb, sceneAbove.rgb, u * u) : lerp(sceneAround.rgb, sceneBelow.rgb, u * u); }
struct Light { float3 direction; float3 color; float distanceAttenuation; float shadowAttenuation; };
Light GetMainLight() { Light l; l.direction = sceneSun.xyz; l.color = sceneSunColour.rgb; l.distanceAttenuation = 1.0; l.shadowAttenuation = 1.0; return l; }
Light GetMainLight(float4 c) { return GetMainLight(); }
struct VertexNormalInputs { float3 tangentWS, bitangentWS, normalWS; };
VertexNormalInputs GetVertexNormalInputs(float3 n, float4 t) { VertexNormalInputs v; v.normalWS = TransformObjectToWorldNormal(n); v.tangentWS = TransformObjectToWorldDir(t.xyz); v.bitangentWS = cross(v.normalWS, v.tangentWS) * t.w; return v; }
float3 UnpackNormalScale(float4 c, float s) { float3 n; n.xy = (c.xy * 2.0 - 1.0) * s; n.z = sqrt(max(1e-6, 1.0 - saturate(dot(c.xy * 2.0 - 1.0, c.xy * 2.0 - 1.0)))); return n; }
struct SurfaceData { float3 albedo, specular; float metallic, smoothness; float3 normalTS, emission; float occlusion, alpha; };
struct InputData { float3 positionWS; float4 positionCS; float3 normalWS, viewDirectionWS; float4 shadowCoord; float2 normalizedScreenSpaceUV; float3 bakedGI; float4 shadowMask; };
SurfaceData NoSurface() { SurfaceData d; d.albedo = 0.0; d.specular = 0.0; d.metallic = 0.0; d.smoothness = 0.0; d.normalTS = 0.0; d.emission = 0.0; d.occlusion = 1.0; d.alpha = 1.0; return d; }
InputData NoInput() { InputData x; x.positionWS = 0.0; x.positionCS = 0.0; x.normalWS = 0.0; x.viewDirectionWS = 0.0; x.shadowCoord = 0.0; x.normalizedScreenSpaceUV = 0.0; x.bakedGI = 0.0; x.shadowMask = 1.0; return x; }
float3 Shone(float3 n, float3 v, float3 l, float3 c, float3 diff, float3 spec, float rough)
{
    float3 h = normalize(l + v); float nh = saturate(dot(n, h)), lh = saturate(dot(l, h)), r2 = rough * rough;
    float d = nh * nh * (r2 - 1.0) + 1.00001;
    float s = r2 / (d * d * max(0.1, lh * lh) * (rough * 4.0 + 2.0));
    return (diff + spec * min(s, 1000.0)) * c * saturate(dot(n, l));
}
float4 UniversalFragmentPBR(InputData x, SurfaceData s)
{
    float one = 0.96 * (1.0 - s.metallic), pr = 1.0 - s.smoothness, rough = max(pr * pr, 0.0078125);
    float3 diff = s.albedo * one, spec = lerp(0.04, s.albedo, s.metallic), n = x.normalWS, v = x.viewDirectionWS;
    float3 r = reflect(-v, n); float f = pow(1.0 - saturate(dot(n, v)), 4.0);
    float3 c = x.bakedGI * diff + sceneMirror.SampleLevel(sampler_sceneMirror, r, pr * (1.7 - 0.7 * pr) * 6.0).rgb * lerp(spec, saturate(s.smoothness + 1.0 - one), f) / (rough * rough + 1.0);
    c = c * s.occlusion + Shone(n, v, sceneSun.xyz, sceneSunColour.rgb, diff, spec, rough);
    for (int i = 0; i < 16; i++)
    {
        if (i >= (int)sceneMany.x) break;
        float3 to = lampAt[i].xyz - x.positionWS; float d2 = max(dot(to, to), 0.0001), k = d2 / (lampAt[i].w * lampAt[i].w), e = saturate(1.0 - k * k);
        c += lampColour[i].w > 0.5 ? Shone(n, v, to / sqrt(d2), lampColour[i].rgb * (e * e / d2), diff, spec, rough) : Shone(n, v, lampAt[i].xyz, lampColour[i].rgb, diff, spec, rough);
    }
    return float4(c + s.emission, s.alpha);
}
#endif
