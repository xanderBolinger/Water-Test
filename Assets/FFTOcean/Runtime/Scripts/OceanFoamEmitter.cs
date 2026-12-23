using System.Collections.Generic;
using UnityEngine;

namespace FFTOcean
{
    [DisallowMultipleComponent]
    [AddComponentMenu("FFT Ocean/Ocean Foam Emitter")]
    public class OceanFoamEmitter : MonoBehaviour
    {
        [Tooltip("Radius of the disturbed patch, in metres.")]
        public float radius = 2f;

        [Tooltip("Foam laid down while the object is still at the surface.")]
        [Range(0f, 1f)] public float idleStrength = 0.35f;

        [Tooltip("Extra foam added with movement. This is what draws a wake.")]
        [Range(0f, 1f)] public float speedStrength = 0.15f;

        [Tooltip("Speed, in metres per second, at which Speed Strength is fully applied.")]
        public float maxSpeed = 6f;

        [Tooltip("How far above or below the water level the object still disturbs the surface.")]
        public float verticalRange = 2.5f;

        [Tooltip("Widens the radius with speed, so fast objects leave a wider trail.")]
        [Range(0f, 2f)] public float speedRadiusGain = 0.5f;

        private static readonly List<OceanFoamEmitter> active = new List<OceanFoamEmitter>();

        public static IReadOnlyList<OceanFoamEmitter> Active => active;

        private Vector3 lastPosition;
        private float speed;

        public float CurrentRadius
        {
            get
            {
                float t = Mathf.Clamp01(speed / Mathf.Max(maxSpeed, 1e-3f));
                return radius * (1f + speedRadiusGain * t);
            }
        }

        private void OnEnable()
        {
            lastPosition = transform.position;
            speed = 0f;
            active.Add(this);
        }

        private void OnDisable()
        {
            active.Remove(this);
        }

        private void LateUpdate()
        {
            float deltaTime = Mathf.Max(Time.deltaTime, 1e-5f);
            Vector3 delta = transform.position - lastPosition;
            float instantSpeed = new Vector2(delta.x, delta.z).magnitude / deltaTime;
            speed = Mathf.Lerp(speed, instantSpeed, 1f - Mathf.Exp(-8f * deltaTime));
            lastPosition = transform.position;
        }

        public float CurrentStrength(float waterLevel)
        {
            float verticalDistance = Mathf.Abs(transform.position.y - waterLevel);
            float verticalFade = 1f - Mathf.Clamp01(verticalDistance / Mathf.Max(verticalRange, 1e-3f));
            if (verticalFade <= 0f)
            {
                return 0f;
            }

            float t = Mathf.Clamp01(speed / Mathf.Max(maxSpeed, 1e-3f));
            return Mathf.Clamp01(idleStrength + speedStrength * t * 5f) * verticalFade;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.4f, 0.9f, 1f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, Application.isPlaying ? CurrentRadius : radius);
        }
    }
}
