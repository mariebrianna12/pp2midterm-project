
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenuController : MonoBehaviour
{
    [Header("Menu References")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject mainMenuElements;
    [SerializeField] private GameObject instructionsPanel;

    [Header("Keyboard Navigation")]
    [SerializeField] private GameObject startButton;
    [SerializeField] private GameObject optionsBackButton;
    [SerializeField] private GameObject instructionsBackButton;

    private void Start()
    {
        Time.timeScale = 1f;

        ShowMainMenu();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (optionsPanel != null && optionsPanel.activeSelf)
            {
                CloseOptions();
            }
            else if (instructionsPanel != null && instructionsPanel.activeSelf)
            {
                CloseInstructions();
            }
        }
    }

    private void ShowMainMenu()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);

        if (mainMenuElements != null)
            mainMenuElements.SetActive(true);

        SelectButton(startButton);
    }

    private void SelectButton(GameObject button)
    {
        if (button == null || EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainLevel");
    }

    public void OpenOptions()
    {
        if (mainMenuElements != null)
            mainMenuElements.SetActive(false);

        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(true);

        SelectButton(optionsBackButton);
    }

    public void CloseOptions()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);

        if (mainMenuElements != null)
            mainMenuElements.SetActive(true);

        SelectButton(startButton);
    }

    public void OpenInstructions()
    {
        if (mainMenuElements != null)
            mainMenuElements.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (instructionsPanel != null)
            instructionsPanel.SetActive(true);

        SelectButton(instructionsBackButton);
    }

    public void CloseInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (mainMenuElements != null)
            mainMenuElements.SetActive(true);

        SelectButton(startButton);
    }

    public void BackToMainMenu()
    {
        CloseInstructions();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
