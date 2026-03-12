using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MiniFlightSimulator.Aircraft;

namespace MiniFlightSimulator.UI
{
    /// <summary>
    /// Reads aircraft state and updates HUD display every frame.
    /// Uses TextMeshPro for crisp, scalable text rendering.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Aircraft Reference")]
        [SerializeField] private AircraftController _aircraft;
        [SerializeField] private CameraController _cameraController;

        [Header("HUD Elements")]
        [SerializeField] private TMP_Text _speedText;
        [SerializeField] private TMP_Text _altitudeText;
        [SerializeField] private TMP_Text _throttleText;
        [SerializeField] private TMP_Text _cameraModeText;
        [SerializeField] private TMP_Text _warningText;
        [SerializeField] private Slider _throttleSlider;

        [Header("Warning Thresholds")]
        [SerializeField] private float _stallSpeedKmh = 180f;
        [SerializeField] private float _lowAltitudeLimit = 50f;

        private void Update()
        {
            if (_aircraft == null) return;

            UpdateSpeedDisplay();
            UpdateAltitudeDisplay();
            UpdateThrottleDisplay();
            UpdateCameraModeDisplay();
            UpdateWarnings();
        }

        private void UpdateSpeedDisplay()
        {
            if (_speedText == null) return;
            _speedText.text = $"SPD  {_aircraft.CurrentSpeedKmh:F0} km/h";
        }

        private void UpdateAltitudeDisplay()
        {
            if (_altitudeText == null) return;
            _altitudeText.text = $"ALT  {_aircraft.AltitudeMeters:F0} m";
        }

        private void UpdateThrottleDisplay()
        {
            float pct = _aircraft.ThrottlePercent * 100f;

            if (_throttleText != null)
                _throttleText.text = $"THR  {pct:F0}%";

            if (_throttleSlider != null)
                _throttleSlider.value = _aircraft.ThrottlePercent;
        }

        private void UpdateCameraModeDisplay()
        {
            if (_cameraModeText == null || _cameraController == null) return;
            _cameraModeText.text = $"CAM  {_cameraController.CurrentMode}";
        }

        private void UpdateWarnings()
        {
            if (_warningText == null) return;

            if (_aircraft.CurrentSpeedKmh < _stallSpeedKmh &&
                _aircraft.ThrottlePercent > 0.1f)
            {
                _warningText.text = "⚠ STALL";
                _warningText.color = Color.red;
            }
            else if (_aircraft.AltitudeMeters < _lowAltitudeLimit)
            {
                _warningText.text = "⚠ PULL UP";
                _warningText.color = Color.yellow;
            }
            else
            {
                _warningText.text = string.Empty;
            }
        }
    }
}