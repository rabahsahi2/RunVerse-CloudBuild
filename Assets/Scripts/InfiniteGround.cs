using UnityEngine;
using System.Collections.Generic;

public class InfiniteGround : MonoBehaviour
{
    public GameObject groundTilePrefab;
    public int initialTiles = 6;
    public float tileLength = 20f;
    private List<GameObject> activeTiles = new List<GameObject>();
    public Transform playerTransform;

    void Start()
    {
        for (int i = 0; i < initialTiles; i++)
        {
            SpawnTile(i);
        }
    }

    void Update()
    {
        if (activeTiles.Count == 0) return;
        if (playerTransform.position.z - activeTiles[0].transform.position.z > tileLength * 2)
        {
            Destroy(activeTiles[0]);
            activeTiles.RemoveAt(0);
            SpawnTile(activeTiles.Count + initialTiles);
        }
    }

    void SpawnTile(int index)
    {
        Vector3 pos = Vector3.forward * index * tileLength;
        GameObject tile = Instantiate(groundTilePrefab, pos, Quaternion.identity);
        activeTiles.Add(tile);
    }
}
