using UnityEngine;
#if FFT_OCEAN_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FFTOcean.Demo
{
    [AddComponentMenu("FFT Ocean/Demo/Ocean Demo Camera")]
    public class OceanDemoCamera : MonoBehaviour
    {
        [Header("Cinematic Orbit")]
        public bool autoOrbit = true;
        public Vector3 orbitCentre = Vector3.zero;
        public float orbitRadius = 60f;
        public float orbitHeight = 14f;
        public float orbitSpeedDegrees = 4f;
        public float lookAheadDistance = 120f;
        public float lookDownDegrees = 6f;

        [Header("Free Fly")]
        public float moveSpeed = 25f;
        public float fastMultiplier = 4f;
        public float lookSensitivity = 0.15f;
        public float minimumHeight = 2f;

        private float orbitAngle;
        private float yaw;
        private float pitch;

        private void Start()
        {
            Vector3 euler = transform.eulerAngles;
            yaw = euler.y;
            pitch = euler.x;
        }

        private void Update()
        {
            if (ReadToggleOrbit())
            {
                autoOrbit = !autoOrbit;
                Vector3 euler = transform.eulerAngles;
                yaw = euler.y;
                pitch = euler.x > 180f ? euler.x - 360f : euler.x;
            }

            if (autoOrbit)
            {
                UpdateOrbit();
            }
            else
            {
                UpdateFreeFly();
            }
        }

        private void UpdateOrbit()
        {
            orbitAngle += orbitSpeedDegrees * Time.deltaTime;
            float radians = orbitAngle * Mathf.Deg2Rad;

            Vector3 offset = new Vector3(Mathf.Cos(radians), 0f, Mathf.Sin(radians)) * orbitRadius;
            Vector3 position = orbitCentre + offset + Vector3.up * orbitHeight;
            Vector3 tangent = new Vector3(-Mathf.Sin(radians), 0f, Mathf.Cos(radians));

            transform.position = position;
            transform.rotation = Quaternion.LookRotation(tangent * lookAheadDistance - offset * 0.35f, Vector3.up)
                * Quaternion.Euler(lookDownDegrees, 0f, 0f);
        }

        private void UpdateFreeFly()
        {
            if (ReadLookHeld())
            {
                Vector2 look = ReadLookDelta();
                yaw += look.x * lookSensitivity;
                pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -85f, 85f);
            }

            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

            Vector3 move = ReadMove();
            float speed = moveSpeed * (ReadFast() ? fastMultiplier : 1f);
            Vector3 position = transform.position + transform.TransformDirection(move) * (speed * Time.deltaTime);
            position.y = Mathf.Max(position.y, minimumHeight);
            transform.position = position;
        }

#if FFT_OCEAN_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        private static bool ReadToggleOrbit()
        {
            return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        }

        private static bool ReadLookHeld()
        {
            return Mouse.current != null && Mouse.current.rightButton.isPressed;
        }

        private static Vector2 ReadLookDelta()
        {
            return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
        }

        private static bool ReadFast()
        {
            return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        }

        private static Vector3 ReadMove()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector3.zero;
            }

            float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float y = (keyboard.eKey.isPressed ? 1f : 0f) - (keyboard.qKey.isPressed ? 1f : 0f);
            float z = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            return new Vector3(x, y, z);
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        private static bool ReadToggleOrbit()
        {
            return Input.GetKeyDown(KeyCode.Space);
        }

        private static bool ReadLookHeld()
        {
            return Input.GetMouseButton(1);
        }

        private static Vector2 ReadLookDelta()
        {
            return new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 10f;
        }

        private static bool ReadFast()
        {
            return Input.GetKey(KeyCode.LeftShift);
        }

        private static Vector3 ReadMove()
        {
            float x = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
            float y = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);
            float z = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
            return new Vector3(x, y, z);
        }
#else
        private static bool ReadToggleOrbit() => false;
        private static bool ReadLookHeld() => false;
        private static Vector2 ReadLookDelta() => Vector2.zero;
        private static bool ReadFast() => false;
        private static Vector3 ReadMove() => Vector3.zero;
#endif
    }
}
