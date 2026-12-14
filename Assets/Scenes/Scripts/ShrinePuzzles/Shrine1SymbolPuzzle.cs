
using UnityEngine;

public class Shrine1SymbolPuzzle : MonoBehaviour
{
    [SerializeField] private SymbolStoneInteraction[] stones;
    [SerializeField] private GameObject shrineOrb;

    [Header("Orb Appearance")]
    [SerializeField]
    private Color completedOrbColor =
        new Color(0.15f, 0.65f, 1f, 1f);

    private readonly int[] targetPattern = { 1, 2, 0 };

    private bool puzzleCompleted = false;

    private void Update()
    {
        if (puzzleCompleted || stones == null ||
            stones.Length != targetPattern.Length)
        {
            return;
        }

        for (int i = 0; i < stones.Length; i++)
        {
            if (stones[i] == null ||
                stones[i].CurrentSymbol != targetPattern[i])
            {
                return;
            }
        }

        puzzleCompleted = true;

        if (shrineOrb != null)
        {
            shrineOrb.SetActive(true);

            SpriteRenderer orbRenderer =
                shrineOrb.GetComponent<SpriteRenderer>();

            if (orbRenderer != null)
            {
                orbRenderer.color = completedOrbColor;
            }
            else
            {
                Debug.LogWarning(
                    "Shrine Orb is missing a Sprite Renderer!");
            }
        }

        Debug.Log("Shrine 1 puzzle completed! Orb unlocked.");
    }
}
