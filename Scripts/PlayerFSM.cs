using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerFSM : MonoBehaviour
{
    private Vector2 moveInput;
    private float attackTimer = 0f;

    void RunIdleState()
    {
        // Transition Condition: Are we trying to move?
        if (moveInput.magnitude > 0.1f)
        {
            currentState = PlayerState.Moving;
        }
    }

    void RunMovingState()
    {
        // Execute State Action: Convert 2D input to 3D world movement
        Vector3 moveDir = new Vector3(moveInput.x, 0, moveInput.y);
        transform.Translate(moveDir * 5f * Time.deltaTime);

        // Transition Condition: Did we stop pressing movement keys?
        if (moveInput.magnitude <= 0.1f)
        {
            currentState = PlayerState.Idle;
        }
    }

    // This is triggered automatically by the PlayerInput component
    void OnMove(InputValue value)
    {
        // Store the continuous 2D Vector (WASD/Left Stick)
        moveInput = value.Get<Vector2>();
    }
    public enum PlayerState
    {
        Idle,
        Moving,
        Attacking
    }

    // 2. Create a variable to track the *current* state.
    // We usually start in the Idle state.
    public PlayerState currentState = PlayerState.Idle;
    void Update()
    {
        // Route code execution based on the current state
        switch (currentState)
        {
            case PlayerState.Idle:
                RunIdleState();
                break;

            case PlayerState.Moving:
                RunMovingState();
                break;

            case PlayerState.Attacking:
                RunAttackingState();
                break;
        }
    }

    // Empty helper methods ready to be filled
    

  

    void OnAttack()
    {
        // RULE: Only start an attack if we aren't ALREADY attacking
        if (currentState != PlayerState.Attacking)
        {
            currentState = PlayerState.Attacking;
            attackTimer = 1.5f; // Attack locks state for 1.5 seconds
        }
    }

    void RunAttackingState()
    {
        // Notice there is NO movement code here. The player is rooted.

        // Count down the timer
        attackTimer -= Time.deltaTime;

        // When finished, return to Idle
        if (attackTimer <= 0)
        {
            currentState = PlayerState.Idle;
        }
    }






}

