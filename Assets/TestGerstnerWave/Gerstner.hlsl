#ifndef GERSTNER_INCLUDED
#define GERSTNER_INCLUDED

void Wave_float(float Time, float3 Position, float2 Direction, float Amplitude, float Steepness, float Frequency, float Noise, out float3 Out)
{
    Out = Position;
    float2 dir = normalize(Direction);
    float phase = Time + dot(dir, Position.xz);
    phase = phase * Frequency;
    Out.y += sin(phase) * Amplitude + Noise;
    Out.xz += dir * cos(phase) * Steepness;
}

#endif