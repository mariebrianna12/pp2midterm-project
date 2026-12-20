
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;

    [Header("Options Menu")]
    [SerializeField] private GameObject optionsPanel;

    [Header("Pause Menu Buttons")]
    [SerializeField] private GameObject[] pauseMenuButtons;

    [Header("Options Menu Controls")]
    [SerializeField] private GameObject firstOptionsControl;
    [SerializeField] private GameObject optionsBackButton;

    [Header("Player Control")]
    [SerializeField] private PlayerMovement playerMovement;

    private bool isPaused;
    private bool optionsOpen;

    private void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;
        optionsOpen = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (optionsOpen)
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

    private void SelectObject(GameObject selected)
    {
        if (selected == null || EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(selected);
    }

    public void PauseGame()
    {
        if (pausePanel == null)
            return;

        pausePanel.SetActive(true);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        Time.timeScale = 0f;
        isPaused = true;
        optionsOpen = false;

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (pauseMenuButtons != null &&
            pauseMenuButtons.Length > 0)
        {
            SelectObject(pauseMenuButtons[0]);
        }
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
        optionsOpen = false;

        if (playerMovement != null)
            playerMovement.enabled = true;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public void OpenOptions()
    {
        if (optionsPanel == null || pausePanel == null)
            return;

        pausePanel.SetActive(false);
        optionsPanel.SetActive(true);

        optionsOpen = true;

        SelectObject(firstOptionsControl);
    }

    public void CloseOptions()
    {
        if (optionsPanel == null || pausePanel == null)
            return;

        optionsPanel.SetActive(false);
        pausePanel.SetActive(true);

        optionsOpen = false;

        if (pauseMenuButtons != null &&
            pauseMenuButtons.Length > 1)
        {
            SelectObject(pauseMenuButtons[1]);
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        optionsOpen = false;

        if (playerMovement != null)
            playerMovement.enabled = true;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        optionsOpen = false;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
