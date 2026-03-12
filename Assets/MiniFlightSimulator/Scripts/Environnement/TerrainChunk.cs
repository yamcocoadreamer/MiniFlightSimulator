using UnityEngine;
using UnityEditor;

namespace MiniFlightSimulator.Environment
{
    /// <summary>
    /// A single terrain chunk. Generates its own mesh via Perlin Noise.
    /// Owned and recycled by TerrainManager.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
    public class TerrainChunk : MonoBehaviour
    {
        [Header("Chunk Settings")]
        [SerializeField] private int _resolution = 64;   // Vertices per side
        [SerializeField] private float _size = 500f; // World units per chunk
        [SerializeField] private float _heightScale = 80f;
        [SerializeField] private float _noiseScale = 0.003f;

        private MeshFilter _meshFilter;
        private MeshCollider _meshCollider;
        private Vector2 _chunkOffset; // Position in chunk grid

        private void Awake()
        {
            _meshFilter = GetComponent<MeshFilter>();
            _meshCollider = GetComponent<MeshCollider>();
        }

        /// <summary>
        /// Initializes and generates the chunk at the given grid coordinate.
        /// </summary>
        public void Initialize(Vector2Int chunkCoord, int resolution,
                               float size, float heightScale, float noiseScale,
                               Material material)
        {
            _resolution = resolution;
            _size = size;
            _heightScale = heightScale;
            _noiseScale = noiseScale;

            _chunkOffset = new Vector2(chunkCoord.x * size, chunkCoord.y * size);

            transform.position = new Vector3(_chunkOffset.x, 0f, _chunkOffset.y);
            gameObject.name = $"Chunk_{chunkCoord.x}_{chunkCoord.y}";

            GetComponent<MeshRenderer>().material = material;

            GenerateMesh();
        }

        private void GenerateMesh()
        {
            Mesh mesh = new Mesh();
            mesh.name = "TerrainMesh";

            int vertCount = _resolution + 1;
            Vector3[] vertices = new Vector3[vertCount * vertCount];
            Vector2[] uvs = new Vector2[vertCount * vertCount];
            int[] triangles = new int[_resolution * _resolution * 6];

            float step = _size / _resolution;

            // Generate vertices
            for (int z = 0; z <= _resolution; z++)
            {
                for (int x = 0; x <= _resolution; x++)
                {
                    int idx = z * (vertCount) + x;

                    float worldX = _chunkOffset.x + x * step;
                    float worldZ = _chunkOffset.y + z * step;
                    float y = SampleHeight(worldX, worldZ);

                    vertices[idx] = new Vector3(x * step, y, z * step);
                    uvs[idx] = new Vector2((float)x / _resolution,
                                               (float)z / _resolution);
                }
            }

            // Generate triangles
            int triIdx = 0;
            for (int z = 0; z < _resolution; z++)
            {
                for (int x = 0; x < _resolution; x++)
                {
                    int a = z * vertCount + x;
                    int b = a + 1;
                    int c = a + vertCount;
                    int d = c + 1;

                    // Two triangles per quad (CCW winding)
                    triangles[triIdx++] = a;
                    triangles[triIdx++] = c;
                    triangles[triIdx++] = b;
                    triangles[triIdx++] = b;
                    triangles[triIdx++] = c;
                    triangles[triIdx++] = d;
                }
            }

            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            // Optimize mesh for static geometry
            #if UNITY_EDITOR
                MeshUtility.Optimize(mesh);
            #endif

            _meshFilter.mesh = mesh;
            _meshCollider.sharedMesh = mesh;
        }

        private float SampleHeight(float worldX, float worldZ)
        {
            // Octave Perlin Noise — multiple layers for natural-looking terrain
            float height = 0f;
            height += Mathf.PerlinNoise(worldX * _noiseScale,
                                        worldZ * _noiseScale) * 1.00f;
            height += Mathf.PerlinNoise(worldX * _noiseScale * 2f + 100f,
                                        worldZ * _noiseScale * 2f + 100f) * 0.50f;
            height += Mathf.PerlinNoise(worldX * _noiseScale * 4f + 200f,
                                        worldZ * _noiseScale * 4f + 200f) * 0.25f;

            // Normalize octaves (sum = 1.75) then scale
            return (height / 1.75f) * _heightScale;
        }
    }
}