using UnityEngine;
using MiniFlightSimulator.Core;

namespace MiniFlightSimulator.Aircraft
{
    /// <summary>
    /// Handles aircraft flight physics using simplified aerodynamic model.
    /// Designed for real-time simulation: predictable, stable, CPU-efficient.
    /// Requires a Rigidbody component.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class AircraftController : MonoBehaviour
    {
        [Header("Engine")]
        [SerializeField] private float _maxThrust = 150f;
        [SerializeField] private float _thrustResponse = 2f;   // Throttle lag (seconds)

        [Header("Aerodynamics")]
        [SerializeField] private float _liftCoefficient = 4f;
        [SerializeField] private float _dragCoefficient = 0.8f;
        [SerializeField] private float _stallAngle = 25f; // Degrees

        [Header("Control Surfaces")]
        [SerializeField] private float _pitchTorque = 18f;
        [SerializeField] private float _rollTorque = 22f;
        [SerializeField] private float _yawTorque = 10f;
        [SerializeField] private float _controlDamping = 2.5f;

        [Header("Speed Limits")]
        [SerializeField] private float _minSpeed = 20f;   // m/s (~72 km/h stall)
        [SerializeField] private float _maxSpeed = 280f;  // m/s (~1000 km/h)

        // Public state — read by HUD, camera, other systems
        public float CurrentSpeedKmh => _rigidbody.linearVelocity.magnitude * 3.6f;
        public float CurrentThrust => _currentThrust;
        public float AltitudeMeters => transform.position.y;
        public float ThrottlePercent => _throttlePercent;
        public Vector3 Velocity => _rigidbody.linearVelocity;

        private Rigidbody _rigidbody;
        private InputReader _input;
        private float _currentThrust;
        private float _throttlePercent;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            ConfigureRigidbody();
        }

        private void Start()
        {
            _input = InputReader.Instance;
            if (_input == null)
                Debug.LogError("[AircraftController] InputReader not found in scene.");
        }

        private void ConfigureRigidbody()
        {
            _rigidbody.mass = 8f;
            _rigidbody.linearDamping = 0.05f;
            _rigidbody.angularDamping = 1.5f;
            _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            // Disable gravity — we handle lift/gravity ourselves
            _rigidbody.useGravity = false;
        }

        private void FixedUpdate()
        {
            if (_input == null) return;

            UpdateThrust();
            ApplyThrust();
            ApplyLift();
            ApplyDrag();
            ApplyGravity();
            ApplyControlSurfaces();
            ClampSpeed();
        }

        private void UpdateThrust()
        {
            _throttlePercent = _input.Throttle;
            float targetThrust = _throttlePercent * _maxThrust;
            // Smooth throttle response — simulates engine spool time
            _currentThrust = Mathf.Lerp(_currentThrust, targetThrust,
                                          _thrustResponse * Time.fixedDeltaTime);
        }

        private void ApplyThrust()
        {
            _rigidbody.AddForce(transform.forward * _currentThrust, ForceMode.Force);
        }

        private void ApplyLift()
        {
            float speed = _rigidbody.linearVelocity.magnitude;

            // Angle of Attack: angle between velocity and aircraft forward axis
            float angleOfAttack = Vector3.Angle(_rigidbody.linearVelocity, transform.forward);

            // Lift falls off beyond stall angle
            float stallFactor = Mathf.Clamp01(1f - (angleOfAttack / _stallAngle));
            float liftForce = _liftCoefficient * speed * stallFactor;

            _rigidbody.AddForce(transform.up * liftForce, ForceMode.Force);
        }

        private void ApplyDrag()
        {
            Vector3 velocity = _rigidbody.linearVelocity;
            float speedSq = velocity.sqrMagnitude;
            Vector3 dragForce = -velocity.normalized * (_dragCoefficient * speedSq * 0.01f);
            _rigidbody.AddForce(dragForce, ForceMode.Force);
        }

        private void ApplyGravity()
        {
            // Manual gravity — allows future override (different planets, low-gravity mode, etc.)
            _rigidbody.AddForce(Vector3.down * 9.81f * _rigidbody.mass, ForceMode.Force);
        }

        private void ApplyControlSurfaces()
        {
            float pitch = -_input.Pitch * _pitchTorque;
            float roll = _input.Roll * _rollTorque;
            float yaw = _input.Yaw * _yawTorque;

            Vector3 torque = new Vector3(pitch, yaw, -roll);

            // Scale control effectiveness with speed (surfaces less effective at low speed)
            float speedFactor = Mathf.Clamp01(_rigidbody.linearVelocity.magnitude / _minSpeed);
            _rigidbody.AddRelativeTorque(torque * speedFactor, ForceMode.Force);
        }

        private void ClampSpeed()
        {
            float speed = _rigidbody.linearVelocity.magnitude;
            if (speed > _maxSpeed)
                _rigidbody.linearVelocity = _rigidbody.linearVelocity.normalized * _maxSpeed;
        }
    }
}