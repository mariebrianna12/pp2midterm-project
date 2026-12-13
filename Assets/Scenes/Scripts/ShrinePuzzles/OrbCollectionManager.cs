
using UnityEngine;
using TMPro;
using UnityEngine.Rendering.Universal;

public class OrbCollectionManager : MonoBehaviour
{
    public static OrbCollectionManager Instance { get; private set; }

    public const int MaxOrbs = 2;

    [Header("Orb Counter UI")]
    [SerializeField] private TMP_Text orbCounterText;

    [Header("Orb Collection Audio")]
    [SerializeField] private AudioSource orbCollectAudioSource;
    [SerializeField] private AudioClip orbCollectSound;

    [Header("Main Shrine Glow")]
    [SerializeField] private Light2D shrineOrbGlow;

    [Header("Second Shrine Glow")]
    [SerializeField] private Light2D secondShrineGlow;

    [Header("Forest Exit")]
    [SerializeField] private ForestExit forestExit;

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

        if (shrineOrbGlow != null)
        {
            shrineOrbGlow.enabled = false;
        }

        if (secondShrineGlow != null)
        {
            secondShrineGlow.enabled = false;
        }

        UpdateCounterUI();
    }

    public bool TryCollectOrb()
    {
        if (CollectedOrbs >= MaxOrbs)
            return false;

        CollectedOrbs++;

        if (orbCollectAudioSource != null && orbCollectSound != null)
        {
            orbCollectAudioSource.PlayOneShot(orbCollectSound);
        }

        UpdateCounterUI();

        Debug.Log("Flowing orbs collected: " +
                  CollectedOrbs + "/" + MaxOrbs);

        if (CollectedOrbs == 1 && shrineOrbGlow != null)
        {
            shrineOrbGlow.enabled = true;
            shrineOrbGlow.intensity = 3f;
        }

        if (CollectedOrbs == 2 && secondShrineGlow != null)
        {
            secondShrineGlow.enabled = true;
            secondShrineGlow.intensity = 5f;
        }

        if (HasAllOrbs)
        {
            if (forestExit != null)
            {
                forestExit.UnlockExit();
                Debug.Log("Forest Exit is now unlocked!");
            }
            else
            {
                Debug.LogError(
                    "Forest Exit is not assigned in OrbCollectionManager!");
            }
        }

        return true;
    }

    private void UpdateCounterUI()
    {
        if (orbCounterText != null)
        {
            orbCounterText.text =
                "Orbs: " + CollectedOrbs + "/" + MaxOrbs;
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
