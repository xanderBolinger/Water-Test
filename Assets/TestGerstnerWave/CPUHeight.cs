using UnityEngine;

public class CPUHeight : MonoBehaviour
{
    [SerializeField] float steepness;
    [SerializeField] Vector2 directionOne;
    [SerializeField] float amplitudeOne;
    [SerializeField] float frequencyOne;
    [SerializeField] Vector2 directionTwo;
    [SerializeField] float amplitudeTwo;
    [SerializeField] float frequencyTwo;
    [SerializeField] int iterations = 3;

    void Update()
    {
        var pos = transform.position;
        pos.y = Height(pos) * 5f;
        transform.position = pos;
    }

    float Height(Vector3 worldPos)
    {
        Vector2 targetXZ = new Vector2(worldPos.x, worldPos.z);
        Vector2 sampleXZ = targetXZ;

        // 1. Iteratively converge on the original undisplaced XZ coordinate
        for (int i = 0; i < iterations; i++)
        {
            Vector3 offset = EvaluateTotalDisplacement(sampleXZ);
            sampleXZ = targetXZ - new Vector2(offset.x, offset.z);
        }

        // 2. Evaluate the final vertical height at the converged rest coordinate
        return EvaluateTotalDisplacement(sampleXZ).y;
    }

    Vector3 EvaluateTotalDisplacement(Vector2 sampleXZ)
    {
        Vector3 totalOffset = Vector3.zero;
        totalOffset += WaveDisplacement(sampleXZ, directionOne, amplitudeOne, steepness, frequencyOne);
        totalOffset += WaveDisplacement(sampleXZ, directionTwo, amplitudeTwo, steepness, frequencyTwo);
        return totalOffset;
    }

    Vector3 WaveDisplacement(Vector2 positionXZ, Vector2 direction, float amplitude, float steepness, float frequency)
    {
        Vector2 dir = direction.normalized;
        float phase = (Time.timeSinceLevelLoad + Vector2.Dot(dir, positionXZ)) * frequency;

        float sinPhase = Mathf.Sin(phase);
        float cosPhase = Mathf.Cos(phase);

        // Standard Gerstner horizontal (XZ) and vertical (Y) offsets
        // Note: Verify whether your shader divides steepness by (frequency * amplitude) or uses steepness directly
        float horizontalScale = steepness * amplitude;

        return new Vector3(
            dir.x * horizontalScale * cosPhase,
            amplitude * sinPhase,
            dir.y * horizontalScale * cosPhase
        );
    }
}
