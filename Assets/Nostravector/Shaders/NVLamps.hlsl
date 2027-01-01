#ifndef NV_LAMPS_INCLUDED
#define NV_LAMPS_INCLUDED
// The lamps and fires that somebody has built. Settlement.cs pushes the nearest of them, more than the engine would light anything with.
#define NV_LAMPS 12
float4 _NVLights[NV_LAMPS];        // where each is, w: how far it reaches
float4 _NVLightColours[NV_LAMPS];  // rgb: its colour, as bright as it burns
float _NVLightCount;

half3 NVBuiltLamps(float3 ws, float3 n, float wrap)
{
    half3 sum = 0.0;
    int count = min((int)(_NVLightCount + 0.5), NV_LAMPS);
    for (int i = 0; i < count; i++)
    {
        float3 l = _NVLights[i].xyz - ws;
        float d2 = dot(l, l), reach = saturate(1.0 - d2 * d2 / max(_NVLights[i].w * _NVLights[i].w * _NVLights[i].w * _NVLights[i].w, 0.01));
        float ndl = saturate((dot(n, l) / sqrt(d2 + 0.0001) + wrap) / (1.0 + wrap));
        sum += _NVLightColours[i].rgb * (ndl * reach * reach / (d2 + 1.0));
    }
    return sum;
}
#endif
