using UnityEngine;
using UnityEngine.SceneManagement;

public class World1Controller : MonoBehaviour
{
    public void CompleteWorld1()
    {
        if (GameManager.Instance != null) GameManager.Instance.AddCoins(100);
        SceneManager.LoadScene("RunnerScene");
    }
}
