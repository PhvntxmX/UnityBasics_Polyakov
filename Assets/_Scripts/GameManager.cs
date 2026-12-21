using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool IsGameFinished { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject levelCompletePanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        IsGameFinished = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
            Cursor.visible = true;

        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SaveSystem.DeleteSave();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LevelComplete()
    {
        IsGameFinished = true;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
            Cursor.visible = true;

        Time.timeScale = 0f;
        Debug.Log("LEVEL COMPLETE");
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}