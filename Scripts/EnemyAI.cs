using UnityEngine;
using UnityEngine.AI;


public class EnemyAI : MonoBehaviour
{
    // Our Finite State Machine
    public enum EnemyState { Patrol, Chase,
        Search
    }
    public EnemyState currentState = EnemyState.Patrol;
    public float visionRange = 15f;
    public float fovAngle = 90f; // Total cone width
    public float eyeHeight = 1.0f; // Height of the enemy's eyes
    public float targetHeight = 0.5f; // Height of the player's chest
    private Vector3 lastKnownPos;
    private float searchTimer;



    // References
    private NavMeshAgent agent;
    public Transform playerTarget;

    // We will use these for our patrol route later
    public Transform[] waypoints;
    private int currentWaypoint = 0;

    void Start()
    {
        // Grab the component automatically when the game starts
        agent = GetComponent<NavMeshAgent>();

        // Start patrolling immediately
        if (waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[0].position);
        }
    }
    bool CanSeePlayer()
    {
        // 1. Are they close enough?
        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);
        Vector3 enemyEyes = transform.position + (Vector3.up * eyeHeight);
        Vector3 playerChest = playerTarget.position + (Vector3.up * targetHeight);

        Vector3 directionToPlayer = playerChest - enemyEyes;

        // Get the angle between where we are looking, and the direction to the player
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

        // If the angle is bigger than half our FOV, they are behind our peripheral vision
        if (angleToPlayer > (fovAngle / 2f))
        {
            return false; // Too far to the side!
        }

        if (distanceToPlayer > visionRange)
        {
            return false; // Too far away! End the check here.
        }

        // We will add more checks below...
        return true;

        RaycastHit hit;

        // DEBUG: Draw a visible laser in the Scene view so we can test our math!
        Debug.DrawRay(enemyEyes, directionToPlayer * visionRange, Color.red);

        // Shoot laser from our eyes, towards player's chest, going as far as visionRange
        if (Physics.Raycast(enemyEyes, directionToPlayer, out hit, visionRange))
        {
            // Did the laser hit an object tagged "Player"?
            if (hit.transform.CompareTag("Player"))
            {
                return true; // All 3 checks passed. I see you!
            }
        }

        return false; // Laser hit a wall instead of the player.
    } // End of CanSeePlayer method

    void PatrolNextPoint()
    {
        // Check if we have arrived (or are very close) to our current destination
        if (agent.remainingDistance < 0.5f)
        {
            // Increment our index to target the next waypoint in the list
            currentWaypoint++;

            // If we have reached the end of our list, loop back to the start!
            if (currentWaypoint >= waypoints.Length)
            {
                currentWaypoint = 0;
            }

            // Tell the NavMeshAgent where to walk next
            agent.SetDestination(waypoints[currentWaypoint].position);
        }
    }

    void Update()
    {
        switch (currentState)
        {
            case EnemyState.Patrol:
                // A. Execute State Action: Call our helper method
                PatrolNextPoint();

                // B. Transition Rule: Spot the player?
                if (CanSeePlayer() == true)
                {
                    currentState = EnemyState.Chase;
                }
                break;

            case EnemyState.Chase:
                agent.SetDestination(playerTarget.position);
                if (CanSeePlayer() == false)
                {
                    // Instead of Patrol, go to Search!
                    currentState = EnemyState.Search;

                    // Remember where we last saw them, and head there
                    lastKnownPos = playerTarget.position;
                    agent.SetDestination(lastKnownPos);

                    // Give them 3 seconds to look around
                    searchTimer = 3f;
                }
                break;

            // 3. ADD the brand new Search state to your switch statement:
            case EnemyState.Search:
                // Did we spot them while searching?
                if (CanSeePlayer() == true)
                {
                    currentState = EnemyState.Chase;
                }

                // Have we reached the last known spot?
                if (agent.remainingDistance < 0.5f)
                {
                    // Rotate 90 degrees every second. 
                    // In 3 seconds, they will carve a 270 degree arc!
                    transform.Rotate(0, 90f * Time.deltaTime, 0);

                    searchTimer -= Time.deltaTime;

                    if (searchTimer <= 0)
                    {
                        // Time's up. Give up and go back to patrol.
                        currentState = EnemyState.Patrol;
                        agent.SetDestination(waypoints[currentWaypoint].position);
                    }
                }
                break;
        }
    }

    private void OnDrawGizmosSelected()
    {
        // 1. Draw a wireframe sphere showing the maximum vision distance
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        // 2. Calculate the Left and Right edges of our FOV Cone
        // Quaternion.Euler(0, angle, 0) rotates our forward direction on the Y (up) axis
        Vector3 rightEdge = Quaternion.Euler(0, fovAngle / 2f, 0) * transform.forward;
        Vector3 leftEdge = Quaternion.Euler(0, -fovAngle / 2f, 0) * transform.forward;

        // 3. Draw lines representing the edges of our peripheral vision
        Vector3 enemyEyes = transform.position + (Vector3.up * eyeHeight);

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(enemyEyes, rightEdge * visionRange);
        Gizmos.DrawRay(enemyEyes, leftEdge * visionRange);
    }
}








