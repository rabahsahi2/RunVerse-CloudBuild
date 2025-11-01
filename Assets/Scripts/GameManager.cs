using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public float distanceTravelled = 0f;
    public float distanceSpeedFactor = 8f;
    public float triggerDistance = 2000f;
    private bool triggeredWorld = false;

    public int coins = 0;
    public Text coinsText;
    public Text distanceText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        distanceTravelled += Time.deltaTime * distanceSpeedFactor;
        UpdateUI();

        if (!triggeredWorld && distanceTravelled >= triggerDistance)
        {
            triggeredWorld = true;
            SceneManager.LoadScene("World1Scene");
        }
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateUI();
    }

    public void PlayerHit()
    {
        Debug.Log("Player hit obstacle!");
    }

    private void UpdateUI()
    {
        if (coinsText != null) coinsText.text = $"Coins: {coins}";
        if (distanceText != null) distanceText.text = $"Distance: {Mathf.FloorToInt(distanceTravelled)}m";
    }
}
