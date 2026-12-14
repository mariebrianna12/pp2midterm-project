
using UnityEngine;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private PlayerMovement player;

    [Header("Heart Images")]
    [SerializeField] private GameObject[] hearts;

    [Header("Game Over")]
    [SerializeField] private GameOverScreenController gameOverController;

    private int lastHealth = -1;
    private bool gameOverTriggered = false;

    private void Update()
    {
        if (player == null || hearts == null)
            return;

        int currentHealth = player.CurrentHealth;

        if (currentHealth != lastHealth)
        {
            UpdateHearts(currentHealth);
            lastHealth = currentHealth;
        }

        if (currentHealth <= 0 && !gameOverTriggered)
        {
            gameOverTriggered = true;

            if (gameOverController != null)
            {
                gameOverController.ShowGameOverScreen();
            }
            else
            {
                Debug.LogError("Game Over Controller is not assigned!");
            }
        }
    }

    private void UpdateHearts(int health)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
            {
                hearts[i].SetActive(i < health);
            }
        }
    }
}
