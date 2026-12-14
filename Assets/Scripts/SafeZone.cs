using UnityEngine;

public class SafeZone : MonoBehaviour
{

    //New lantern reference
    private LanternChargeUI lanternCharge;

    // Called once when the game starts
    private void Start()
    {
        // Find the existing lantern charge UI in the scene
        lanternCharge = FindAnyObjectByType<LanternChargeUI>();

        // Warn if the lantern system cannot be found
        if (lanternCharge == null)
        {
            Debug.LogWarning(
                "SafeZone: LanternChargeUI was not found."
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player entered the Safe Zone
        PlayerMovement player =
            other.GetComponent<PlayerMovement>();

        if (player != null)
        {
            // Mark the player as safe
            player.isSafe = true;

            //Being refueling
            if (lanternCharge != null)
            {
                lanternCharge.SetRefueling(true);
            }

            // Testing message
            Debug.Log("Player entered Safe Zone");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Check if the player left the Safe Zone
        PlayerMovement player =
            other.GetComponent<PlayerMovement>();

        if (player != null)
        {
            // Player is no longer safe
            player.isSafe = false;

            //stop refueling 
            if (lanternCharge != null)
            {
                lanternCharge.SetRefueling(false);
            }

            // Testing message
            Debug.Log("Player exited Safe Zone");
        }
    }
}
