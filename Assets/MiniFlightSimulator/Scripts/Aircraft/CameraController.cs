using UnityEngine;

namespace MiniFlightSimulator.Aircraft
{
    /// <summary>
    /// Manages multiple camera modes for the aircraft.
    /// Switch with Tab key. Each mode has its own follow behaviour.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public enum CameraMode { Chase, Cockpit, Orbit }

        [Header("Target")]
        [SerializeField] private Transform _aircraft;

        [Header("Chase Camera")]
        [SerializeField] private Vector3 _chaseOffset = new Vector3(0f, 4f, -14f);
        [SerializeField] private float _chaseSmoothing = 5f;

        [Header("Cockpit Camera")]
        [SerializeField] private Vector3 _cockpitOffset = new Vector3(0f, 1.2f, 1.5f);

        [Header("Orbit Camera")]
        [SerializeField] private float _orbitDistance = 20f;
        [SerializeField] private float _orbitSensitivity = 3f;
        [SerializeField] private float _orbitYMin = -20f;
        [SerializeField] private float _orbitYMax = 80f;

        // Public state — read by HUD
        public CameraMode CurrentMode { get; private set; } = CameraMode.Chase;

        private Camera _camera;
        private CameraMode _previousMode;

        // Orbit state
        private float _orbitYaw = 0f;
        private float _orbitPitch = 20f;

        // Chase smoothing
        private Vector3 _smoothPosition;
        private Quaternion _smoothRotation;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (_camera == null)
                _camera = Camera.main;
        }

        private void Start()
        {
            if (_aircraft == null)
            {
                Debug.LogError("[CameraController] No aircraft assigned.");
                return;
            }

            _smoothPosition = transform.position;
            _smoothRotation = transform.rotation;

            ApplyMode(CameraMode.Chase);
        }

        private void LateUpdate()
        {
            if (_aircraft == null) return;

            HandleModeSwitch();

            switch (CurrentMode)
            {
                case CameraMode.Chase: UpdateChaseCamera(); break;
                case CameraMode.Cockpit: UpdateCockpitCamera(); break;
                case CameraMode.Orbit: UpdateOrbitCamera(); break;
            }
        }

        private void HandleModeSwitch()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                CameraMode next = (CameraMode)(((int)CurrentMode + 1) %
                                  System.Enum.GetValues(typeof(CameraMode)).Length);
                ApplyMode(next);
            }
        }

        private void ApplyMode(CameraMode mode)
        {
            CurrentMode = mode;

            // Detach from aircraft when switching to non-cockpit modes
            transform.SetParent(mode == CameraMode.Cockpit ? _aircraft : null);

            if (mode == CameraMode.Cockpit)
            {
                transform.localPosition = _cockpitOffset;
                transform.localRotation = Quaternion.identity;
            }

            Debug.Log($"[CameraController] Mode: {mode}");
        }

        // ── Chase ────────────────────────────────────────────────────────────

        private void UpdateChaseCamera()
        {
            // Target position in world space, offset relative to aircraft orientation
            Vector3 targetPos = _aircraft.TransformPoint(_chaseOffset);
            Quaternion targetRot = Quaternion.LookRotation(
                _aircraft.position - targetPos + Vector3.up * 0.5f);

            // Smooth follow — lag gives a sense of weight and speed
            _smoothPosition = Vector3.Lerp(_smoothPosition, targetPos,
                                           _chaseSmoothing * Time.deltaTime);
            _smoothRotation = Quaternion.Slerp(_smoothRotation, targetRot,
                                               _chaseSmoothing * Time.deltaTime);

            transform.position = _smoothPosition;
            transform.rotation = _smoothRotation;
        }

        // ── Cockpit ──────────────────────────────────────────────────────────

        private void UpdateCockpitCamera()
        {
            // Parented to aircraft — position/rotation handled by transform hierarchy
            // Small head-bob could be added here later
        }

        // ── Orbit ────────────────────────────────────────────────────────────

        private void UpdateOrbitCamera()
        {
            // Right mouse button to orbit
            if (Input.GetMouseButton(1))
            {
                _orbitYaw += Input.GetAxis("Mouse X") * _orbitSensitivity;
                _orbitPitch -= Input.GetAxis("Mouse Y") * _orbitSensitivity;
                _orbitPitch = Mathf.Clamp(_orbitPitch, _orbitYMin, _orbitYMax);
            }

            // Scroll wheel to zoom
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            _orbitDistance = Mathf.Clamp(_orbitDistance - scroll * 10f, 5f, 60f);

            // Compute orbit position around aircraft
            Quaternion rotation = Quaternion.Euler(_orbitPitch, _orbitYaw, 0f);
            Vector3 offset = rotation * new Vector3(0f, 0f, -_orbitDistance);

            transform.position = _aircraft.position + offset;
            transform.LookAt(_aircraft.position + Vector3.up * 2f);
        }
    }
}