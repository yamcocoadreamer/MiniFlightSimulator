using UnityEngine;
using TMPro;

namespace MiniFlightSimulator.Core
{
    /// <summary>
    /// Displays real-time FPS, frame time, and memory usage.
    /// Toggle with F3. Essential for profiling during development.
    /// </summary>
    public class PerformanceMonitor : MonoBehaviour
    {
        [Header("Display")]
        [SerializeField] private TMP_Text _displayText;
        [SerializeField] private KeyCode _toggleKey = KeyCode.F3;

        [Header("Sampling")]
        [SerializeField] private float _updateInterval = 0.25f; // Seconds between refresh

        private float _elapsed;
        private int _frameCount;
        private float _fps;
        private float _frameTimeMs;
        private bool _isVisible = true;

        private void Update()
        {
            _frameCount++;
            _elapsed += Time.unscaledDeltaTime;

            if (_elapsed >= _updateInterval)
            {
                _fps = _frameCount / _elapsed;
                _frameTimeMs = (_elapsed / _frameCount) * 1000f;
                _frameCount = 0;
                _elapsed = 0f;

                if (_isVisible) RefreshDisplay();
            }

            if (Input.GetKeyDown(_toggleKey))
                ToggleVisibility();
        }

        private void RefreshDisplay()
        {
            if (_displayText == null) return;

            float memoryMB = UnityEngine.Profiling.Profiler
                                .GetTotalAllocatedMemoryLong() / (1024f * 1024f);

            string color = _fps >= 60f ? "#00FF64"
                         : _fps >= 30f ? "#FFD700"
                         : "#FF3232";

            _displayText.text =
                $"<color={color}>{_fps:F0} FPS</color>  " +
                $"{_frameTimeMs:F1} ms\n" +
                $"MEM  {memoryMB:F0} MB";
        }

        private void ToggleVisibility()
        {
            _isVisible = !_isVisible;
            if (_displayText != null)
            {
                _displayText.gameObject.SetActive(_isVisible);
            }
        }
    }
}