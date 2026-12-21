using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject continueButton;

    private void Start()
    {
        if (continueButton != null)
            continueButton.SetActive(SaveSystem.HasSave());
    }

    public void ContinueGame()
    {
        if (!SaveSystem.HasSave())
            return;

        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    public void NewGame()
    {
        SaveSystem.DeleteSave();

        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitGame()
    {
        Debug.Log("Выход из игры");
        Application.Quit();
    }
}