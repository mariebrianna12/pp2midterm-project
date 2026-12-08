
using UnityEngine;
using TMPro;

public class OrbCollectionManager : MonoBehaviour
{
    public static OrbCollectionManager Instance { get; private set; }

    public const int MaxOrbs = 5;

    [Header("Orb Counter UI")]
    [SerializeField] private TMP_Text orbCounterText;

    [Header("Orb Collection Audio")]
    [SerializeField] private AudioSource orbCollectAudioSource;
    [SerializeField] private AudioClip orbCollectSound;

    public int CollectedOrbs { get; private set; } = 0;
    public bool HasAllOrbs => CollectedOrbs >= MaxOrbs;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Duplicate OrbCollectionManager detected.");
            enabled = false;
            return;
        }

        Instance = this;
        UpdateCounterUI();
    }

    public bool TryCollectOrb()
    {
        if (CollectedOrbs >= MaxOrbs)
        {
            return false;
        }

        CollectedOrbs++;

        // Play collection sound
        if (orbCollectAudioSource != null && orbCollectSound != null)
        {
            orbCollectAudioSource.PlayOneShot(orbCollectSound);
        }

        UpdateCounterUI();

        Debug.Log("Flowing orbs collected: " + CollectedOrbs + "/" + MaxOrbs);

        return true;
    }

    private void UpdateCounterUI()
    {
        if (orbCounterText != null)
        {
            orbCounterText.text = "Orbs: " + CollectedOrbs + "/" + MaxOrbs;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
