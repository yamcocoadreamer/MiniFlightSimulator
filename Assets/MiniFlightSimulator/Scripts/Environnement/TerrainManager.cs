using System.Collections.Generic;
using UnityEngine;

namespace MiniFlightSimulator.Environment
{
    /// <summary>
    /// Manages dynamic chunk loading/unloading around the tracked target (aircraft).
    /// Keeps only visible chunks alive — core optimization for open-world simulators.
    /// </summary>
    public class TerrainManager : MonoBehaviour
    {
        [Header("Chunk Settings")]
        [SerializeField] private int _chunkResolution = 64;
        [SerializeField] private float _chunkSize = 500f;
        [SerializeField] private float _heightScale = 80f;
        [SerializeField] private float _noiseScale = 0.003f;

        [Header("Streaming")]
        [SerializeField] private int _viewDistance = 3; // Chunks in each direction

        [Header("References")]
        [SerializeField] private Transform _target;         // The aircraft
        [SerializeField] private Material _terrainMaterial;

        // Active chunks indexed by grid coordinate
        private Dictionary<Vector2Int, TerrainChunk> _activeChunks
            = new Dictionary<Vector2Int, TerrainChunk>();

        // Pool of inactive chunks ready for reuse
        private Queue<TerrainChunk> _chunkPool = new Queue<TerrainChunk>();

        private Vector2Int _lastPlayerChunk = new Vector2Int(int.MaxValue, 0);

        private void Start()
        {
            if (_target == null)
            {
                Debug.LogError("[TerrainManager] No target assigned.");
                return;
            }
            UpdateVisibleChunks();
        }

        private void Update()
        {
            Vector2Int currentChunk = WorldToChunkCoord(_target.position);

            // Only update when player crosses a chunk boundary
            if (currentChunk != _lastPlayerChunk)
            {
                _lastPlayerChunk = currentChunk;
                UpdateVisibleChunks();
            }
        }

        private void UpdateVisibleChunks()
        {
            Vector2Int playerChunk = WorldToChunkCoord(_target.position);

            // Mark all current chunks for potential removal
            HashSet<Vector2Int> chunksToKeep = new HashSet<Vector2Int>();

            for (int x = -_viewDistance; x <= _viewDistance; x++)
            {
                for (int z = -_viewDistance; z <= _viewDistance; z++)
                {
                    Vector2Int coord = new Vector2Int(
                        playerChunk.x + x,
                        playerChunk.y + z);

                    chunksToKeep.Add(coord);

                    if (!_activeChunks.ContainsKey(coord))
                        LoadChunk(coord);
                }
            }

            // Recycle chunks outside view distance
            List<Vector2Int> toRemove = new List<Vector2Int>();
            foreach (var kvp in _activeChunks)
            {
                if (!chunksToKeep.Contains(kvp.Key))
                    toRemove.Add(kvp.Key);
            }

            foreach (var coord in toRemove)
                UnloadChunk(coord);
        }

        private void LoadChunk(Vector2Int coord)
        {
            TerrainChunk chunk = GetOrCreateChunk();
            chunk.gameObject.SetActive(true);
            chunk.Initialize(coord, _chunkResolution, _chunkSize,
                             _heightScale, _noiseScale, _terrainMaterial);
            _activeChunks[coord] = chunk;
        }

        private void UnloadChunk(Vector2Int coord)
        {
            if (!_activeChunks.TryGetValue(coord, out TerrainChunk chunk)) return;

            chunk.gameObject.SetActive(false);
            _chunkPool.Enqueue(chunk);
            _activeChunks.Remove(coord);
        }

        private TerrainChunk GetOrCreateChunk()
        {
            if (_chunkPool.Count > 0)
                return _chunkPool.Dequeue();

            // Create new chunk GameObject
            GameObject go = new GameObject("Chunk");
            go.transform.SetParent(transform);
            go.AddComponent<MeshFilter>();
            go.AddComponent<MeshRenderer>();
            go.AddComponent<MeshCollider>();
            return go.AddComponent<TerrainChunk>();
        }

        private Vector2Int WorldToChunkCoord(Vector3 worldPos)
        {
            return new Vector2Int(
                Mathf.FloorToInt(worldPos.x / _chunkSize),
                Mathf.FloorToInt(worldPos.z / _chunkSize)
            );
        }
    }
}