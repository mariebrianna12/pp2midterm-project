
using UnityEngine;
using System.Collections;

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

    // Wait briefly before respawning after damage
    [SerializeField] private float respawnDelay = 0.75f;

    //Tracks whether the player is waiting to respawn
    private bool isRespawning = false;

    // Reference to Game Over UI
    public GameObject gameOverPanel;

    // How long the player is protected after being hit
    public float invulnerabilityDuration = 2f;

    // Counts down the remaining protection time
    private float invulnerabilityTimer = 0f;

    // Reference to the player's visible sprite
    [SerializeField] private SpriteRenderer playerSprite;

    // Controls how quickly the player flashes
    [SerializeField] private float flashInterval = 0.15f;

    // Stores the player's original sprite color
    private Color originalColor;


    private void Start()
    {
        //Get the player Rigidbody/start with max health 
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;

        // NEW Find the SpriteRenderer if not assigned
        if (playerSprite == null)
        {
            playerSprite = GetComponent<SpriteRenderer>();
        }

        // NEW Remember the original color
        if (playerSprite != null)
        {
            originalColor = playerSprite.color;
        }
    }

    private void Update()
    {
        //Prevent player movement while waiting to respawn
        if (isRespawning)
        {
            movement = Vector2.zero;
        }
        else
        {
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");
            movement = movement.normalized;
        }

        if (invulnerabilityTimer > 0f)
        {
            // Reduce the timer every frame
            invulnerabilityTimer -= Time.deltaTime;

            // Update the player flashing effect
            UpdateHitFlash();
        }
        else
        {
            // Keep timer from becoming negative
            invulnerabilityTimer = 0f;

            // Restore the player's normal appearance
            RestorePlayerColor();
        }
    }

    private void FixedUpdate()
    {
        // Stop player physics movement when the game is paused
        if (Time.timeScale == 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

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


    // Wait briefly so the Shadow Creature's attack
    // animation can be seen before the player respawns
    private IEnumerator DelayedRespawn()
    {
        // Prevent player movement during the delay
        isRespawning = true;

        // Stop the player's current movement
        movement = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        // Wait before returning to PlayerSpawn
        yield return new WaitForSeconds(respawnDelay);

        // Return the player to the spawn location
        RespawnPlayer();

        // Allow player movement again
        isRespawning = false;
    }

    private void UpdateHitFlash()
    {
        if (playerSprite == null)
        {
            return;
        }

        // Alternate between normal and red
        // while the player is temporarily protected
        int flashStep =
            Mathf.FloorToInt(Time.time / flashInterval);

        if (flashStep % 2 == 0)
        {
            playerSprite.color = Color.red;
        }
        else
        {
            playerSprite.color = originalColor;
        }
    }

    private void RestorePlayerColor()
    {
        if (playerSprite != null)
        {
            playerSprite.color = originalColor;
        }
    }
    public void ChangeHealth(int amount)
    {

        // inside a Safe Zone, or already out of lives
        if (amount < 0 &&
            (isSafe || currentHealth <= 0 ||
             invulnerabilityTimer > 0f))
        {
            return;
        }

        int previousHealth = currentHealth;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);



        // Play sound only when the player actually loses health
        if (currentHealth < previousHealth)
        {
            // Begin temporary protection
            invulnerabilityTimer = invulnerabilityDuration;

            // Play the existing player hit sound
            if (hitAudioSource != null &&
                playerHitSound != null)
            {
                hitAudioSource.PlayOneShot(playerHitSound);
            }


        }


        // Respawn player if they were damaged
        // and still have lives remaining
        if (currentHealth < previousHealth &&
    currentHealth > 0)
        {
            StartCoroutine(DelayedRespawn());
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

        
    }
}
