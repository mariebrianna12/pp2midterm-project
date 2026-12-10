
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreenController : MonoBehaviour
{
    public GameObject gameOverPanel;

    [Header("Game Over Audio")]
    [SerializeField] private AudioSource gameOverAudioSource;
    [SerializeField] private AudioClip gameOverSound;

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        else
            Debug.LogError("Game Over Panel is not assigned!");

        Time.timeScale = 1f;
    }

    public void ShowGameOverScreen()
    {
        if (gameOverPanel == null)
        {
            Debug.LogError("Game Over Panel is not assigned!");
            return;
        }

        gameOverPanel.SetActive(true);

        if (gameOverAudioSource != null && gameOverSound != null)
        {
            gameOverAudioSource.PlayOneShot(gameOverSound);
        }

        Time.timeScale = 0f;
        Debug.Log("Game Over Screen displayed!");
    }

    public void TryAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
            ShowGameOverScreen();
    }
}
