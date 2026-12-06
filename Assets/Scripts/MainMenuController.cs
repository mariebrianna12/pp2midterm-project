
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

    // Start the game
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainLevel");
    }

    // Open the Options menu
    public void OpenOptions()
    {
        if (mainMenuElements != null)
            mainMenuElements.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(true);
    }

    // Return from Options to the Main Menu
    public void CloseOptions()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (mainMenuElements != null)
            mainMenuElements.SetActive(true);
    }

    // Quit the game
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
