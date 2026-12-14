
using UnityEngine;

public class ForestExit : MonoBehaviour
{
    [Header("Exit References")]
    [SerializeField] private SpriteRenderer exitRenderer;
    [SerializeField] private VictoryScreenController victoryScreenController;

    private bool unlocked = false;
    private bool gameCompleted = false;

    private void Start()
    {
        if (exitRenderer == null)
        {
            exitRenderer = GetComponent<SpriteRenderer>();
        }

        UpdateAppearance();
    }

    public void UnlockExit()
    {
        if (unlocked) return;

        unlocked = true;
        UpdateAppearance();

        Debug.Log("Forest Exit unlocked!");
    }

    private void UpdateAppearance()
    {
        if (exitRenderer != null)
        {
            exitRenderer.color = unlocked ? Color.green : Color.red;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (!unlocked)
        {
            Debug.Log("Forest Exit is locked.");
            return;
        }

        if (gameCompleted) return;

        if (victoryScreenController == null)
        {
            Debug.LogError("Victory Screen Controller is not assigned!");
            return;
        }

        gameCompleted = true;

        Debug.Log("YOU ESCAPED THE FOREST!");

        victoryScreenController.ShowVictoryScreen();
    }
}
