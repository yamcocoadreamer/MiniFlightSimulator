using UnityEngine;

namespace MiniFlightSimulator.Core
{
    /// <summary>
    /// Centralizes all input reading. Decouples input source from consumers.
    /// Makes keyboard/joystick/replay switching trivial later.
    /// </summary>
    public class InputReader : MonoBehaviour
    {
        public static InputReader Instance { get; private set; }

        // Processed input values — read by any system that needs them
        public float Pitch { get; private set; }  // Nose up/down   (W/S)
        public float Roll { get; private set; }  // Bank left/right (A/D)
        public float Yaw { get; private set; }  // Rudder          (Q/E)
        public float Throttle { get; private set; }  // Engine power    (Shift/Ctrl)

        [Header("Input Settings")]
        [SerializeField, Range(0.01f, 1f)] private float _throttleStep = 0.05f;

        private float _currentThrottle = 0f;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Update()
        {
            Pitch = Input.GetAxis("Vertical");       // W/S or Arrow Up/Down
            Roll = Input.GetAxis("Horizontal");     // A/D or Arrow Left/Right
            Yaw = GetYawInput();
            Throttle = GetThrottleInput();
        }

        private float GetYawInput()
        {
            if (Input.GetKey(KeyCode.Q)) return -1f;
            if (Input.GetKey(KeyCode.E)) return 1f;
            return 0f;
        }

        private float GetThrottleInput()
        {
            if (Input.GetKey(KeyCode.LeftShift))
                _currentThrottle += _throttleStep * Time.deltaTime * 10f;
            if (Input.GetKey(KeyCode.LeftControl))
                _currentThrottle -= _throttleStep * Time.deltaTime * 10f;

            _currentThrottle = Mathf.Clamp01(_currentThrottle);
            return _currentThrottle;
        }
    }
}