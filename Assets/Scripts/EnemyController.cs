
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    // Public Variables 

    // Controls how fast the Shadow Creature moves 
    public float speed = 2f;

    // Distance the Shadow Creature notices the player
    public float detectionRange = 5f;

    // References to the two patrol points in Unity
    public Transform patrolPointA;
    public Transform patrolPointB;

    // How close the enemy must get before switching points
    public float patrolStopDistance = 0.1f;

    // Stores the patrol point positions
    private Vector2 patrolPositionA;
    private Vector2 patrolPositionB;

    // Tracks which patrol point the enemy is moving toward
    private bool movingToPointB = true;

    // Reference to the player's transform
    private Transform player;

    // Private variables
    Rigidbody2D rigidbody2d;

    //Referenc to the Animator
    private Animator animator;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();

        //Get the animator attached to Shadowcreature
        animator = GetComponent<Animator>();

        // Find the player using the player tag
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        // If a player exists, store its Transform
        if 
            (playerObject != null )
        {
            player = playerObject.transform; 
        }


        // Save the starting world positions of both patrol points
        if (patrolPointA != null && patrolPointB != null)
        {
            patrolPositionA = patrolPointA.position;
            patrolPositionB = patrolPointB.position;
        }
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
            return;
        }

        // Calculate distance between enemy and player
        float distance =
            Vector2.Distance(transform.position, player.position);

        // Only chase when player is inside detection range
        if (distance < detectionRange)
        {
            // Create a direction vector toward the player
            Vector2 direction =
                ((Vector2)player.position - rigidbody2d.position).normalized;

            // Move the Shadow Creature toward the player
            rigidbody2d.MovePosition(
                rigidbody2d.position +
                direction * speed * Time.fixedDeltaTime
            );
        }
        else
        {
            // Patrol when the player is outside detection range
            // or inside a Safe Zone
            Patrol();
        }
    }

    private void Patrol()
    {
        // Stop if patrol points have not been assigned
        if (patrolPointA == null || patrolPointB == null)
        {
            return;
        }

        // Choose the current patrol destination
        Vector2 targetPosition =
            movingToPointB ? patrolPositionB : patrolPositionA;

        // Calculate the direction toward the patrol point
        Vector2 direction =
            (targetPosition - rigidbody2d.position).normalized;

        // Move toward the patrol destination
        rigidbody2d.MovePosition(
            rigidbody2d.position +
            direction * speed * Time.fixedDeltaTime
        );

        // Check whether the enemy reached the patrol point
        float distanceToPoint =
            Vector2.Distance(rigidbody2d.position, targetPosition);

        if (distanceToPoint <= patrolStopDistance)
        {
            // Switch to the opposite patrol point
            movingToPointB = !movingToPointB;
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
            //Play the SC attack animation
            if (animator != null)
            {
                animator.SetTrigger("attack");
            }

            //keep the damage system
            playerScript.ChangeHealth(-1);
        }



    }

}
