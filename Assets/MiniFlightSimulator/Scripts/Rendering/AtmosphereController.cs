using UnityEngine;
using MiniFlightSimulator.Aircraft;

namespace MiniFlightSimulator.Rendering
{
    /// <summary>
    /// Dynamically adjusts fog density, fog color and ambient light
    /// based on aircraft altitude. Simulates atmospheric layers.
    /// </summary>
    public class AtmosphereController : MonoBehaviour
    {
        [Header("Aircraft Reference")]
        [SerializeField] private AircraftController _aircraft;

        [Header("Altitude Layers")]
        [SerializeField] private float _groundAltitude = 0f;
        [SerializeField] private float _highAltitude = 800f;

        [Header("Fog Settings")]
        [SerializeField] private Color _groundFogColor = new Color(0.7f, 0.8f, 0.9f);
        [SerializeField] private Color _highFogColor = new Color(0.1f, 0.15f, 0.3f);
        [SerializeField] private float _groundFogDensity = 0.003f;
        [SerializeField] private float _highFogDensity = 0.0005f;

        [Header("Sky Settings")]
        [SerializeField] private Color _groundAmbient = new Color(0.4f, 0.5f, 0.6f);
        [SerializeField] private Color _highAmbient = new Color(0.05f, 0.05f, 0.15f);

        [Header("Sun Reference")]
        [SerializeField] private Light _sunLight;
        [SerializeField] private float _groundSunIntensity = 1.2f;
        [SerializeField] private float _highSunIntensity = 2.5f;

        private void Start()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;

            if (_sunLight == null)
                _sunLight = FindFirstObjectByType<Light>();
        }

        private void Update()
        {
            if (_aircraft == null) return;

            float t = Mathf.InverseLerp(_groundAltitude, _highAltitude,
                                         _aircraft.AltitudeMeters);
            t = Mathf.Clamp01(t);

            ApplyFog(t);
            ApplyAmbient(t);
            ApplySunlight(t);
        }

        private void ApplyFog(float t)
        {
            RenderSettings.fogColor = Color.Lerp(_groundFogColor, _highFogColor, t);
            RenderSettings.fogDensity = Mathf.Lerp(_groundFogDensity, _highFogDensity, t);
        }

        private void ApplyAmbient(float t)
        {
            RenderSettings.ambientLight = Color.Lerp(_groundAmbient, _highAmbient, t);
        }

        private void ApplySunlight(float t)
        {
            if (_sunLight == null) return;
            _sunLight.intensity = Mathf.Lerp(_groundSunIntensity, _highSunIntensity, t);
        }
    }
}
