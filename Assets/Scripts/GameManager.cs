using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles game state,
/// level completion,
/// restart and game over.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;

    private int totalLuggage;
    private int deliveredLuggage;

    private bool gameEnded;

    private void Awake()
    {
        Instance = this;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    public void RegisterLuggage()
    {
        totalLuggage++;
    }

    public void LuggageDelivered()
    {
        if (gameEnded)
            return;

        deliveredLuggage++;

        if (deliveredLuggage >= totalLuggage)
        {
            LevelComplete();
        }
    }

    public void GameOver()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        Time.timeScale = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    private void LevelComplete()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        Invoke(nameof(LoadNextLevel), 2f);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    private void LoadNextLevel()
    {
        Time.timeScale = 1f;

        int nextScene =
            SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}