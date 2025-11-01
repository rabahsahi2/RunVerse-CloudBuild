using UnityEngine;
using System.Collections;

public class AdvancedObstacleSpawner : MonoBehaviour
{
    public Transform player;
    public GameObject[] obstaclePrefabs;
    public ObjectPooler pooler;
    public DifficultyManager difficultyManager;

    public float baseSpawnDistanceAhead = 60f;
    public float laneDistance = 3f;
    public int lanes = 3;
    public bool enableClusters = true;
    public float clusterChance = 0.18f;
    public int clusterMinCount = 2;
    public int clusterMaxCount = 4;
    public float clusterSpacing = 2.0f;

    private Coroutine spawnCoroutine;

    void Start()
    {
        if (pooler == null) pooler = ObjectPooler.Instance;
        if (difficultyManager == null) difficultyManager = DifficultyManager.Instance;
        spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(0.5f);

        while (true)
        {
            float interval = difficultyManager != null ? difficultyManager.CurrentSpawnInterval() : 1.2f;
            SpawnTick();
            yield return new WaitForSeconds(interval);
        }
    }

    void SpawnTick()
    {
        bool doCluster = enableClusters && Random.value < clusterChance;

        if (doCluster)
        {
            int count = Random.Range(clusterMinCount, clusterMaxCount + 1);
            float baseZ = player.position.z + baseSpawnDistanceAhead;
            int startLane = Random.Range(0, lanes);

            for (int i = 0; i < count; i++)
            {
                int lane = (startLane + i) % lanes;
                Vector3 pos = LanePosition(lane, baseZ + i * clusterSpacing);
                SpawnObstacleAt(pos);
            }
        }
        else
        {
            int toSpawn = Random.value < 0.12f ? 2 : 1;
            for (int i = 0; i < toSpawn; i++)
            {
                int lane = Random.Range(0, lanes);
                float zOffset = Random.Range(-2f, 2f);
                Vector3 pos = LanePosition(lane, player.position.z + baseSpawnDistanceAhead + zOffset);
                SpawnObstacleAt(pos);
            }
        }
    }

    Vector3 LanePosition(int laneIndex, float z)
    {
        float x = (laneIndex - (lanes - 1) / 2.0f) * laneDistance;
        return new Vector3(x, 0.5f, z);
    }

    void SpawnObstacleAt(Vector3 position)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) return;
        GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        GameObject obj = pooler.SpawnFromPool(prefab, position, Quaternion.identity);

        var mov = obj.GetComponent<PoolObstacle>();
        if (mov != null)
        {
            float speedMult = difficultyManager != null ? difficultyManager.CurrentObstacleSpeedMultiplier() : 1f;
            mov.SetSpeedMultiplier(speedMult);
        }
    }

    private void OnDisable()
    {
        if (spawnCoroutine != null) StopCoroutine(spawnCoroutine);
    }
}
