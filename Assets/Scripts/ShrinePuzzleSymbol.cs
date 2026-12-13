
using UnityEngine;

public class ShrinePuzzleSymbol : MonoBehaviour
{
    [SerializeField] private ShrineSequencePuzzle puzzle;
    [SerializeField] private int symbolIndex;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (puzzle != null)
        {
            puzzle.ActivateSymbol(symbolIndex);
        }
    }
}
