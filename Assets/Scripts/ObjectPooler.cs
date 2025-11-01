using UnityEngine;
using System.Collections.Generic;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance;

    [System.Serializable]
    public class Pool
    {
        public string id;
        public GameObject prefab;
        public int initialSize = 10;
    }

    public Pool[] pools;
    private Dictionary<string, Queue<GameObject>> poolDictionary = new Dictionary<string, Queue<GameObject>>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        foreach (var p in pools)
        {
            CreatePool(p);
        }
    }

    public void CreatePool(Pool pool)
    {
        if (pool.prefab == null) return;
        if (string.IsNullOrEmpty(pool.id)) pool.id = pool.prefab.name;

        if (poolDictionary.ContainsKey(pool.id)) return;

        Queue<GameObject> objectPool = new Queue<GameObject>();
        for (int i = 0; i < Mathf.Max(1, pool.initialSize); i++)
        {
            GameObject obj = Instantiate(pool.prefab);
            obj.SetActive(false);
            obj.transform.SetParent(transform);
            objectPool.Enqueue(obj);
        }
        poolDictionary.Add(pool.id, objectPool);
    }

    public GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        string id = prefab.name;
        if (!poolDictionary.ContainsKey(id))
        {
            CreatePool(new Pool { id = id, prefab = prefab, initialSize = 1 });
        }

        var q = poolDictionary[id];
        GameObject obj = null;
        if (q.Count > 0)
        {
            obj = q.Dequeue();
            if (obj == null)
            {
                obj = Instantiate(prefab);
            }
        }
        else
        {
            obj = Instantiate(prefab);
        }

        obj.SetActive(true);
        obj.transform.position = position;
        obj.transform.rotation = rotation;

        var pooled = obj.GetComponent<Pooleable>();
        if (pooled != null) pooled.SetPoolId(id);

        return obj;
    }

    public void ReturnToPool(GameObject obj)
    {
        if (obj == null) return;
        var pooled = obj.GetComponent<Pooleable>();
        string id = pooled != null && !string.IsNullOrEmpty(pooled.poolId) ? pooled.poolId : obj.name;

        if (!poolDictionary.ContainsKey(id))
        {
            poolDictionary[id] = new Queue<GameObject>();
        }

        obj.SetActive(false);
        obj.transform.SetParent(transform);
        poolDictionary[id].Enqueue(obj);
    }
}
