using UnityEngine;

namespace FFTOcean.Demo
{
    [AddComponentMenu("FFT Ocean/Demo/Ocean Demo Circuit")]
    public class OceanDemoCircuit : MonoBehaviour
    {
        public Vector3 centre = Vector3.zero;
        public float radius = 30f;
        public float speed = 8f;
        public float height = 0f;
        public bool clockwise;

        private float angle;

        private void Start()
        {
            Vector3 offset = transform.position - centre;
            angle = Mathf.Atan2(offset.z, offset.x);
        }

        private void Update()
        {
            float direction = clockwise ? -1f : 1f;
            angle += direction * speed / Mathf.Max(radius, 0.01f) * Time.deltaTime;

            Vector3 position = centre + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            position.y = height;

            Vector3 tangent = new Vector3(-Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * direction;
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(tangent, Vector3.up));
        }
    }
}
