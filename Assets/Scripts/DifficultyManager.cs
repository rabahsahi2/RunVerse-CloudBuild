using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance;

    public GameManager gameManager;

    public float baseSpawnInterval = 1.2f;
    public float minSpawnInterval = 0.45f;
    public float spawnIntervalRampDistance = 5000f;

    public float baseObstacleSpeedMultiplier = 1f;
    public float maxObstacleSpeedMultiplier = 2.5f;
    public float speedRampDistance = 6000f;

    public float baseCoinDensity = 1f;
    public float maxCoinDensity = 2.5f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public float CurrentSpawnInterval()
    {
        if (gameManager == null) return baseSpawnInterval;
        float progress = Mathf.Clamp01(gameManager.distanceTravelled / spawnIntervalRampDistance);
        return Mathf.Lerp(baseSpawnInterval, minSpawnInterval, progress);
    }

    public float CurrentObstacleSpeedMultiplier()
    {
        if (gameManager == null) return baseObstacleSpeedMultiplier;
        float progress = Mathf.Clamp01(gameManager.distanceTravelled / speedRampDistance);
        return Mathf.Lerp(baseObstacleSpeedMultiplier, maxObstacleSpeedMultiplier, progress);
    }

    public float CurrentCoinDensity()
    {
        if (gameManager == null) return baseCoinDensity;
        float progress = Mathf.Clamp01(gameManager.distanceTravelled / spawnIntervalRampDistance);
        return Mathf.Lerp(baseCoinDensity, maxCoinDensity, progress);
    }
}
