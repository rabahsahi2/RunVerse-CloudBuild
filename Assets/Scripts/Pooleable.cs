using UnityEngine;

public class Pooleable : MonoBehaviour
{
    [HideInInspector] public string poolId;
    public float autoReturnAfter = 0f;
    private float lifeTimer = 0f;

    public void SetPoolId(string id) => poolId = id;

    void OnEnable()
    {
        lifeTimer = 0f;
    }

    void Update()
    {
        if (autoReturnAfter > 0f)
        {
            lifeTimer += Time.deltaTime;
            if (lifeTimer >= autoReturnAfter)
            {
                if (ObjectPooler.Instance != null) ObjectPooler.Instance.ReturnToPool(gameObject);
            }
        }
    }
}
