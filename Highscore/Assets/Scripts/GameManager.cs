using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private int lives = 3;

    public int CurrentScore { get; private set; }

    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;

        CurrentScore += amount;
        UIManager.Instance.UpdateScore(CurrentScore);
    }

    public void LoseLife()
    {
        if (IsGameOver) return;

        lives--;
        UIManager.Instance.UpdateLives(lives);

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        IsGameOver = true;
        UIManager.Instance.ShowGameOver(CurrentScore);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}