using UnityEngine;

namespace MiniFlightSimulator.Rendering
{
    /// <summary>
    /// Manually culls terrain chunks outside camera frustum.
    /// Supplements Unity's built-in culling for large open-world meshes.
    /// Runs every N frames to amortize cost.
    /// </summary>
    public class CameraFrustumCuller : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Camera _camera;
        [SerializeField] private string _chunkTag = "TerrainChunk";
        [SerializeField] private int _framesInterval = 5; // Cull every N frames

        private Plane[] _frustumPlanes = new Plane[6];
        private int _frameCounter;
        private GameObject[] _chunks;

        private void Start()
        {
            if (_camera == null)
                _camera = Camera.main;

            RefreshChunkList();
        }

        private void Update()
        {
            _frameCounter++;
            if (_frameCounter < _framesInterval) return;
            _frameCounter = 0;

            GeometryUtility.CalculateFrustumPlanes(_camera, _frustumPlanes);
            CullChunks();
        }

        private void CullChunks()
        {
            if (_chunks == null) return;

            foreach (var chunk in _chunks)
            {
                if (chunk == null) continue;

                MeshRenderer mr = chunk.GetComponent<MeshRenderer>();
                if (mr == null) continue;

                bool inFrustum = GeometryUtility.TestPlanesAABB(
                    _frustumPlanes, mr.bounds);

                mr.enabled = inFrustum;
            }
        }

        /// <summary>Call this after terrain chunks are regenerated.</summary>
        public void RefreshChunkList()
        {
            _chunks = GameObject.FindGameObjectsWithTag(_chunkTag);
        }
    }
}