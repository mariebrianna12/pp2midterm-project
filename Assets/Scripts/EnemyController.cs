using UnityEngine;

public class EnemyController : MonoBehaviour
{
    // Public Variables 

    // Controls how fast the Shadow Creature moves 
    public float speed = 2f;

    // Distance the Shadow Creature notices the player
    public float detectionRange = 5f;

    // Patrol points set in the Unity Inspector 
    public Transform patrolPointA;
    public Transform patrolPointB;

    // Reference to the player's transform
    private Transform player;

    // Track which patrol point the enemy is moving toward
    private Transform currentPatrolTarget;

    // Private variables
    private Rigidbody2D rigidbody2d;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();

        // Find the player using the player tag
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        // If a player exists, store its Transform
        if 
            (playerObject != null )
        {
            player = playerObject.transform;
        }

        // Begin Patrolling toward Point A
        currentPatrolTarget = patrolPointA;
    }




    // FixedUpdate has the same call rate as the physics system
    void FixedUpdate()
    {
        // Stop if player reference cannot be found
        if (player == null)
        {
            return;
        }

        // Get the PlayerMovement script
        PlayerMovement playerScript =
            player.GetComponent<PlayerMovement>();

        // If the player is inside a SafeZone stop
        
        if (playerScript != null && playerScript.isSafe)
        {
            Patrol();
            return;
        }

        // Calculate distance between enemy and player
        float distance =
            Vector2.Distance(transform.position, player.position);

        // Only chase when player is inside detection range
        if (distance < detectionRange)
        {
            ChasePlayer();
        }
        else
        {
            // Otherwise continue patrolling
            Patrol();
        }
    }

    void ChasePlayer()
    {
        // Determine direction toward the player
        Vector2 direction =
            ((Vector2)player.position - rigidbody2d.position)
            .normalized;

        // Move toward the player
        rigidbody2d.MovePosition(
            rigidbody2d.position +
            direction * speed * Time.fixedDeltaTime
        );
    }

    void Patrol()
    {
        // Ensure a patrol target exists
        if (currentPatrolTarget == null)
        {
            return;
        }

        // Calculate direction to patrol point
        Vector2 direction =
            ((Vector2)currentPatrolTarget.position -
             rigidbody2d.position).normalized;

        // Move toward current patrol point
        rigidbody2d.MovePosition(
            rigidbody2d.position +
            direction * speed * Time.fixedDeltaTime
        );

        // If close enough to the patrol point,
        // switch to the other point
        if (Vector2.Distance(
            transform.position,
            currentPatrolTarget.position) < 0.2f)
        {
            if (currentPatrolTarget == patrolPointA)
            {
                currentPatrolTarget = patrolPointB;
            }
            else
            {
                currentPatrolTarget = patrolPointA;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object touching the enemy
        // has the PlayerMovement script attached
        PlayerMovement playerScript =
            other.GetComponent<PlayerMovement>();

        // Damage the player if found
        if (playerScript != null && !playerScript.isSafe)
        {
            playerScript.ChangeHealth(-1);
        }



    }

}
