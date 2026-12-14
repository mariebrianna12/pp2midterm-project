
using UnityEngine;

public class ShrineSequencePuzzle : MonoBehaviour
{
    [Header("Puzzle Symbols")]
    [SerializeField] private SpriteRenderer[] puzzleLights;

    [Header("Second Orb")]
    [SerializeField] private GameObject secondOrb;

    [Header("Puzzle Colors")]
    [SerializeField] private Color inactiveColor = new Color(0.21f, 0.75f, 1f);
    [SerializeField] private Color activatedColor = Color.yellow;

    private int currentStep = 0;

    private readonly int[] correctSequence = { 0, 1, 2 };

    private bool puzzleCompleted = false;

    private void Start()
    {
        if (secondOrb != null)
        {
            secondOrb.SetActive(false);
        }
        else
        {
            Debug.LogError("Second Orb is not assigned!");
        }

        ResetPuzzle();
    }

    public void ActivateSymbol(int symbolIndex)
    {
        if (puzzleCompleted)
            return;

        if (symbolIndex < 0 || symbolIndex >= puzzleLights.Length)
            return;

        if (symbolIndex == correctSequence[currentStep])
        {
            if (puzzleLights[symbolIndex] != null)
            {
                puzzleLights[symbolIndex].color = activatedColor;
            }

            currentStep++;

            Debug.Log("Shrine symbol activated!");

            if (currentStep >= correctSequence.Length)
            {
                puzzleCompleted = true;

                if (secondOrb != null)
                {
                    secondOrb.SetActive(true);
                }

                Debug.Log("SECOND SHRINE PUZZLE COMPLETED!");
                Debug.Log("Second Orb is now available!");
            }
        }
        else
        {
            Debug.Log("Incorrect sequence! Try again.");
            ResetPuzzle();
        }
    }

    private void ResetPuzzle()
    {
        currentStep = 0;

        foreach (SpriteRenderer light in puzzleLights)
        {
            if (light != null)
            {
                light.color = inactiveColor;
            }
        }
    }
}
