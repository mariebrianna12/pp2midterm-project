
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreenController : MonoBehaviour
{
    [Header("Game Over Panel")]
    public GameObject gameOverPanel;

    [Header("HUD to Hide")]
    [SerializeField] private GameObject[] hudElements;

    [Header("Game Over Audio")]
    [SerializeField] private AudioSource gameOverAudioSource;
    [SerializeField] private AudioClip gameOverSound;

    private bool gameOverShown = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("Game Over Panel is not assigned!");
        }
    }

    public void ShowGameOverScreen()
    {
        if (gameOverShown)
            return;

        if (gameOverPanel == null)
        {
            Debug.LogError("Game Over Panel is not assigned!");
            return;
        }

        gameOverShown = true;

        // Hide all HUD elements.
        if (hudElements != null)
        {
            foreach (GameObject hud in hudElements)
            {
                if (hud != null)
                {
                    hud.SetActive(false);
                }
            }
        }

        // Display the Game Over screen.
        gameOverPanel.SetActive(true);

        // Play Game Over sound.
        if (gameOverAudioSource != null && gameOverSound != null)
        {
            gameOverAudioSource.PlayOneShot(gameOverSound);
        }

        // Stop gameplay.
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
}
