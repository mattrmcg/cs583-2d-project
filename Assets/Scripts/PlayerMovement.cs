using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    private PlayerInput playerInput;

    public Animator anim;
    private Vector2 lastMoveDirection;

    private PlayerCombat combatScript;

    void Start() {

        combatScript = GetComponent<PlayerCombat>();

        rb = GetComponent<Rigidbody2D>();

        playerInput = GetComponent<PlayerInput>();

        // disable all action maps to avoid the singleton stuff
        playerInput.actions.Disable();

        // enable only the Player map
        playerInput.actions.FindActionMap("Player").Enable();
    }

    // Using new input system
    public void OnMove(InputValue value) {
        moveInput = value.Get<Vector2>();


        if (moveInput != Vector2.zero) {
            // tell animator character is moving
            anim.SetFloat("Horizontal", moveInput.x);
            anim.SetFloat("Vertical", moveInput.y);
            anim.SetFloat("Speed", moveInput.magnitude);

            lastMoveDirection = moveInput;
            combatScript.UpdateDirection(moveInput);
        } else {
            // we're stopped, tell anjmator that we're stopped but keep lastmovedirection
            anim.SetFloat("Speed", 0);
            anim.SetFloat("Horizontal", lastMoveDirection.x);
            anim.SetFloat("Vertical", lastMoveDirection.y);
        }
    }

    // FixedUpdate is good for physics (called at a constant rate)
    void FixedUpdate() {
        // move the rigidbody based on input and speed
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
