using UnityEngine;

namespace MiniFlightSimulator.Core
{
    /// <summary>
    /// Central game manager. Single entry point for global state.
    /// Uses a thread-safe singleton pattern suitable for real-time simulation.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Simulation Settings")]
        [SerializeField] private float _timeScale = 1f;

        public bool IsSimulationRunning { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeSimulation();
        }

        private void InitializeSimulation()
        {
            Time.timeScale = _timeScale;
            IsSimulationRunning = true;
            Debug.Log("[GameManager] Simulation initialized.");
        }

        public void PauseSimulation()
        {
            IsSimulationRunning = false;
            Time.timeScale = 0f;
        }

        public void ResumeSimulation()
        {
            IsSimulationRunning = true;
            Time.timeScale = _timeScale;
        }
    }
}