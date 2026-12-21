using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private GameManager gameManager;

    private bool isPaused;

    private void Start()
    {
        gameManager = GetComponent<GameManager>();
        pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (gameManager == null || gameManager.IsGameFinished) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        Cursor.visible = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        isPaused = false;
        Cursor.visible = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
