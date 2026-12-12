
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenuController : MonoBehaviour
{
    [Header("Menu References")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject mainMenuElements;
    [SerializeField] private GameObject instructionsPanel;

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
    }

    public void CloseOptions()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (mainMenuElements != null)
            mainMenuElements.SetActive(true);
    }

    public void OpenInstructions()
    {
        if (mainMenuElements != null)
            mainMenuElements.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (instructionsPanel != null)
            instructionsPanel.SetActive(true);
    }

    public void CloseInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);

        if (mainMenuElements != null)
            mainMenuElements.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
