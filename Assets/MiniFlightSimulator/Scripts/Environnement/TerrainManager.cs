using System.Collections.Generic;
using UnityEngine;

namespace MiniFlightSimulator.Environment
{
    /// <summary>
    /// Manages dynamic chunk loading/unloading with LOD support.
    /// Chunks close to aircraft use full resolution.
    /// Distant chunks use reduced resolution to save GPU vertex bandwidth.
    /// </summary>
    public class TerrainManager : MonoBehaviour
    {
        [Header("Chunk Settings")]
        [SerializeField] private float _chunkSize = 500f;
        [SerializeField] private float _heightScale = 80f;
        [SerializeField] private float _noiseScale = 0.003f;

        [Header("LOD Resolutions")]
        [SerializeField] private int _lodResolution0 = 64;  // Close   : full detail
        [SerializeField] private int _lodResolution1 = 32;  // Medium  : half detail
        [SerializeField] private int _lodResolution2 = 16;  // Far     : quarter detail

        [Header("Streaming")]
        [SerializeField] private int _viewDistance = 3;

        [Header("References")]
        [SerializeField] private Transform _target;
        [SerializeField] private Material _terrainMaterial;

        private Dictionary<Vector2Int, TerrainChunk> _activeChunks
            = new Dictionary<Vector2Int, TerrainChunk>();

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
            if (currentChunk != _lastPlayerChunk)
            {
                _lastPlayerChunk = currentChunk;
                UpdateVisibleChunks();
            }
        }

        private void UpdateVisibleChunks()
        {
            Vector2Int playerChunk = WorldToChunkCoord(_target.position);
            HashSet<Vector2Int> chunksToKeep = new HashSet<Vector2Int>();

            for (int x = -_viewDistance; x <= _viewDistance; x++)
            {
                for (int z = -_viewDistance; z <= _viewDistance; z++)
                {
                    Vector2Int coord = new Vector2Int(
                        playerChunk.x + x,
                        playerChunk.y + z);

                    chunksToKeep.Add(coord);

                    int distance = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
                    int resolution = GetResolutionForDistance(distance);

                    if (!_activeChunks.ContainsKey(coord))
                        LoadChunk(coord, resolution);
                }
            }

            List<Vector2Int> toRemove = new List<Vector2Int>();
            foreach (var kvp in _activeChunks)
            {
                if (!chunksToKeep.Contains(kvp.Key))
                    toRemove.Add(kvp.Key);
            }

            foreach (var coord in toRemove)
                UnloadChunk(coord);
        }

        private int GetResolutionForDistance(int chunkDistance)
        {
            if (chunkDistance <= 1) return _lodResolution0;
            if (chunkDistance <= 2) return _lodResolution1;
            return _lodResolution2;
        }

        private void LoadChunk(Vector2Int coord, int resolution)
        {
            TerrainChunk chunk = GetOrCreateChunk();
            chunk.gameObject.SetActive(true);
            chunk.Initialize(coord, resolution, _chunkSize,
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

            GameObject go = new GameObject("Chunk");
            go.tag = "TerrainChunk";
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
                Mathf.FloorToInt(worldPos.z / _chunkSize));
        }
    }
}