#ifndef SWF_COMMON_INCLUDED
#define SWF_COMMON_INCLUDED
float SWFHash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
float SWFNoise(float2 p)
{
    float2 cell = floor(p), f = frac(p);
    float2 u = f*f*(3.0-2.0*f);
    return lerp(lerp(SWFHash(cell), SWFHash(cell+float2(1,0)),u.x),
        lerp(SWFHash(cell+float2(0,1)),SWFHash(cell+1),u.x),u.y);
}
float3 SWFSky(float3 dir)
{
    float up = saturate(dir.y);
    float3 sky = lerp(float3(0.65,0.87,0.94), float3(0.12,0.45,0.80), pow(up,0.45));
    float2 cloudUV = dir.xz / max(dir.y + 0.18, 0.08) * 2.8;
    float cloud = SWFNoise(cloudUV)*.5+SWFNoise(cloudUV*2.07+8.1)*.27
        +SWFNoise(cloudUV*4.13+19.2)*.15+SWFNoise(cloudUV*8.2)*.08;
    float density=smoothstep(.57,.7,cloud)*smoothstep(.015,.16,up);
    float3 cloudColor=lerp(float3(.76,.84,.91),float3(.99,.99,1),smoothstep(.56,.72,cloud));
    return lerp(sky,cloudColor,density*.9);
}
void SWFWave(float2 p, float amplitude, float wavelength, float speed, float2 direction,
    out float height, out float2 slope)
{
    direction = dot(direction,direction)>0.0001 ? normalize(direction) : float2(1,0);
    float2 perpendicular = float2(-direction.y,direction.x);
    float4 phases = float4(dot(p,direction),dot(p,direction*.35+perpendicular*.93675)*1.37,
        dot(p,-direction*.78+perpendicular*.62578)*.73,dot(p,direction*.88-perpendicular*.47497)*2.11);
    float k = 6.2831853/max(wavelength,.5);
    phases = phases*k + _Time.y*speed*float4(1,-.81,.57,-1.13)+float4(0,1.7,4.2,2.6);
    float4 weights = float4(.6,.4,.28,.17)*amplitude;
    height = dot(sin(phases),weights);
    float4 derivatives = cos(phases)*weights*k*float4(1,1.37,.73,2.11);
    slope = direction*derivatives.x+(direction*.35+perpendicular*.93675)*derivatives.y
        +(-direction*.78+perpendicular*.62578)*derivatives.z+(direction*.88-perpendicular*.47497)*derivatives.w;
}
#endif
