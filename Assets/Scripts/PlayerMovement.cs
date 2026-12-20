
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    public bool isSafe = false;

    public int maxHealth = 3;
    private int currentHealth;

    public int CurrentHealth => currentHealth;

    [SerializeField] private AudioSource hitAudioSource;
    [SerializeField] private AudioClip playerHitSound;

    public Transform playerSpawn;
    public GameObject gameOverPanel;

    public float invulnerabilityDuration = 2f;
    private float invulnerabilityTimer = 0f;

    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private float flashInterval = 0.15f;

    private Color originalColor;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;

        if (playerSprite == null)
        {
            playerSprite = GetComponent<SpriteRenderer>();
        }

        if (playerSprite != null)
        {
            originalColor = playerSprite.color;
        }
    }

    private void Update()
    {
        // Do not read movement input while the game is paused.
        if (Time.timeScale == 0f)
        {
            movement = Vector2.zero;
            return;
        }

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
            UpdateHitFlash();
        }
        else
        {
            invulnerabilityTimer = 0f;
            RestorePlayerColor();
        }
    }

    private void FixedUpdate()
    {
        // Prevent movement while paused.
        if (Time.timeScale == 0f || rb == null)
            return;

        rb.MovePosition(
            rb.position + movement * speed * Time.fixedDeltaTime
        );
    }

    private void RespawnPlayer()
    {
        if (playerSpawn != null)
        {
            transform.position = playerSpawn.position;

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    private void UpdateHitFlash()
    {
        if (playerSprite == null)
            return;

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
        if (amount < 0 &&
            (isSafe || currentHealth <= 0 ||
             invulnerabilityTimer > 0f))
        {
            return;
        }

        int previousHealth = currentHealth;

        currentHealth = Mathf.Clamp(
            currentHealth + amount,
            0,
            maxHealth
        );

        if (currentHealth < previousHealth)
        {
            invulnerabilityTimer = invulnerabilityDuration;

            if (hitAudioSource != null &&
                playerHitSound != null)
            {
                hitAudioSource.PlayOneShot(playerHitSound);
            }
        }

        if (amount < 0 && currentHealth > 0)
        {
            RespawnPlayer();
        }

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
