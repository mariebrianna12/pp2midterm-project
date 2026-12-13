
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreenController : MonoBehaviour
{
    public GameObject victoryPanel;

    [Header("Victory Audio")]
    [SerializeField] private AudioSource victoryAudioSource;
    [SerializeField] private AudioClip victorySound;

    private void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
        else
            Debug.LogError("Victory Panel is not assigned!");

        Time.timeScale = 1f;
    }

    public void ShowVictoryScreen()
    {
        if (victoryPanel == null)
        {
            Debug.LogError("Victory Panel is not assigned!");
            return;
        }

        if (victoryPanel.activeSelf)
            return;

        victoryPanel.SetActive(true);

        if (victoryAudioSource != null && victorySound != null)
            victoryAudioSource.PlayOneShot(victorySound);

        Time.timeScale = 0f;

        Debug.Log("Victory Screen displayed!");
    }

    public void PlayAgain()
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
