
using UnityEngine;

public class SecondOrbCollectible : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        if (OrbCollectionManager.Instance == null)
        {
            Debug.LogError("OrbCollectionManager not found!");
            return;
        }

        if (OrbCollectionManager.Instance.TryCollectOrb())
        {
            collected = true;
            Debug.Log("Second Orb collected!");

            Destroy(gameObject);
        }
    }
}
