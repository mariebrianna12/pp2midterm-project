
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;

    [Header("Options Menu")]
    [SerializeField] private GameObject optionsPanel;

    private bool isPaused = false;

    private void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        else
        {
            Debug.LogError("Pause Panel is not assigned!");
        }

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("Options Panel is not assigned!");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (optionsPanel != null && optionsPanel.activeSelf)
            {
                CloseOptions();
            }
            else if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (pausePanel == null) return;

        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        Debug.Log("Game Paused");
    }

    public void ResumeGame()
    {
        if (pausePanel == null) return;

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        Debug.Log("Game Resumed");
    }

    public void OpenOptions()
    {
        if (optionsPanel == null || pausePanel == null) return;

        pausePanel.SetActive(false);
        optionsPanel.SetActive(true);

        Debug.Log("Options Opened");
    }

    public void CloseOptions()
    {
        if (optionsPanel == null || pausePanel == null) return;

        optionsPanel.SetActive(false);
        pausePanel.SetActive(true);

        Debug.Log("Options Closed");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;

        Debug.Log("Returning to Main Menu");

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Debug.Log("QUIT BUTTON CLICKED!");

        Time.timeScale = 1f;
        isPaused = false;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
