
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Controls how fast the player moves
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    // Tracks whether the player is currently inside a safe zone
    public bool isSafe = false;

    // Maximum amount of health the player can have
    public int maxHealth = 3;

    // Current health of the player
    private int currentHealth;

    // Allows other scripts to read the player's current health
    public int CurrentHealth => currentHealth;

    // Player hit sound
    [SerializeField] private AudioSource hitAudioSource;
    [SerializeField] private AudioClip playerHitSound;

    // Respawn point assigned in unity
    public Transform playerSpawn;

    // Reference to Game Over UI
    public GameObject gameOverPanel;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    private void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    // Sends player back to the respawn point
    private void RespawnPlayer()
    {
        if (playerSpawn != null)
        {
            transform.position = playerSpawn.position;

            // Stop any movement after respawning
            rb.linearVelocity = Vector2.zero;
        }
    }
    public void ChangeHealth(int amount)
    {
        int previousHealth = currentHealth;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        // Play sound only when the player actually loses health
        if (currentHealth < previousHealth &&
            hitAudioSource != null &&
            playerHitSound != null)
        {
            hitAudioSource.PlayOneShot(playerHitSound);
        }

        // Respawn player if they were damaged
        // and still have lives remaining
        if (amount < 0 && currentHealth > 0)
        {
            RespawnPlayer();
        }

        //  Game Over condition
        if (currentHealth <= 0)
        {
            currentHealth = 0;

            Debug.Log("Game Over");

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            enabled = false;

        }

        Debug.Log("Health: " + currentHealth + "/" + maxHealth);
    }
}
