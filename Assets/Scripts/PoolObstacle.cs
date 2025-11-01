using UnityEngine;

[RequireComponent(typeof(Pooleable))]
public class PoolObstacle : MonoBehaviour
{
    public float baseMoveSpeed = 0f;
    private float speedMultiplier = 1f;

    public float lifeTime = 10f;
    private float lifeTimer = 0f;
    private Pooleable pooleable;

    void Awake()
    {
        pooleable = GetComponent<Pooleable>();
    }

    void OnEnable()
    {
        lifeTimer = 0f;
    }

    void Update()
    {
        if (baseMoveSpeed != 0f)
        {
            transform.Translate(Vector3.back * baseMoveSpeed * speedMultiplier * Time.deltaTime, Space.World);
        }

        lifeTimer += Time.deltaTime;
        if (lifeTimer >= lifeTime)
        {
            if (ObjectPooler.Instance != null) ObjectPooler.Instance.ReturnToPool(gameObject);
            else gameObject.SetActive(false);
        }
    }

    public void SetSpeedMultiplier(float m) => speedMultiplier = m;
}
