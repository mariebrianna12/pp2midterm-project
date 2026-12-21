
using UnityEngine;

public class LanternLightDirection : MonoBehaviour
{
    [Header("Lantern Settings")]
    [SerializeField] private GameObject lanternLight;
    [SerializeField] private LanternChargeUI chargeUI;
    [SerializeField] private KeyCode toggleKey = KeyCode.F;

    private bool lanternIsOn = true;

    public bool IsLanternOn => lanternIsOn;

    private void Start()
    {
        if (lanternLight == null || chargeUI == null)
        {
            Debug.LogError("Assign the Lantern Light and Charge UI!");
            enabled = false;
            return;
        }

        lanternLight.SetActive(true);
    }

    private void Update()
    {
        // Do not process gameplay controls while paused.
        if (Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(toggleKey))
        {
            ToggleLantern();
        }

        // Read the same movement axes as PlayerMovement
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Create a movement direction
        Vector2 direction = new Vector2(horizontal, vertical);

        // Only rotate when the player is moving
        if (direction.sqrMagnitude > 0.01f)
        {
            // Calculate the direction angle
            float angle = Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;

            // Your existing flashlight points UP
            // when its rotation is zero.
            // Subtract 90 degrees to align the light.
            angle -= 90f;

            // Rotate only the lantern light,
            // not the PlayerCharacter
            lanternLight.transform.localRotation =
                Quaternion.Euler(0f, 0f, angle);
        }
    }


    public void ToggleLantern()
    {
        if (!lanternIsOn && chargeUI.CurrentCharge <= 0f)
        {
            Debug.Log("Cannot turn on lantern: No charge remaining!");
            return;
        }

        lanternIsOn = !lanternIsOn;
        lanternLight.SetActive(lanternIsOn);

        Debug.Log("Lantern is " + (lanternIsOn ? "ON" : "OFF"));
    }

    public void TurnOffLantern()
    {
        lanternIsOn = false;
        lanternLight.SetActive(false);

        Debug.Log("Lantern turned off.");
    }
}
