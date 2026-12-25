using TacticalDrill.Core;
using UnityEngine;

namespace TacticalDrill.World
{
    public class ChunkManager : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private GameObject treePrefab;
        [SerializeField] private GameObject rockPrefab;
        [SerializeField] private Transform player;

        private void Start()
        {
            if (config == null) return;
            int chunksX = Mathf.CeilToInt(config.mapSizeMeters.x / config.chunkSizeMeters);
            int chunksZ = Mathf.CeilToInt(config.mapSizeMeters.y / config.chunkSizeMeters);

            for (int x = 0; x < chunksX; x++)
            {
                for (int z = 0; z < chunksZ; z++)
                {
                    SpawnChunk(x, z);
                }
            }
        }

        private void SpawnChunk(int x, int z)
        {
            float centerX = x * config.chunkSizeMeters + config.chunkSizeMeters * 0.5f;
            float centerZ = z * config.chunkSizeMeters + config.chunkSizeMeters * 0.5f;

            for (int i = 0; i < config.treeDensityPerChunk; i++)
            {
                if (treePrefab == null) continue;
                Vector3 pos = RandomPoint(centerX, centerZ);
                Instantiate(treePrefab, pos, Quaternion.Euler(0f, Random.value * 360f, 0f), transform);
            }

            for (int i = 0; i < config.rockCountPerChunk; i++)
            {
                if (rockPrefab == null) continue;
                Vector3 pos = RandomPoint(centerX, centerZ);
                Instantiate(rockPrefab, pos, Quaternion.Euler(0f, Random.value * 360f, 0f), transform);
            }
        }

        private Vector3 RandomPoint(float centerX, float centerZ)
        {
            float half = config.chunkSizeMeters * 0.5f;
            return new Vector3(
                centerX + Random.Range(-half, half),
                0f,
                centerZ + Random.Range(-half, half));
        }
    }
}
