using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteAnimator))]
public class PlayerMovement : MonoBehaviour
{
    [BoxGroup("Components")] [Required] [SerializeField]
    private InputActionReference moveAction;

    [BoxGroup("Components")] [Required] [SerializeField]
    private InputActionReference jumpAction;

    [BoxGroup("Components")] [Required] [SerializeField]
    private InputActionReference sprintAction;
    
    [BoxGroup("Components")] [Required] [SerializeField]
    private Rigidbody2D rigidBody;

    [BoxGroup("Components")] [Required] [SerializeField]
    private SpriteAnimator spriteAnimator;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float moveSpeed = 4f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float jumpForce = 12f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float runSpeed = 7f;

    [BoxGroup("Ground Check")] [SerializeField]
    private LayerMask groundLayer;

    [BoxGroup("Debug")] [ReadOnly] [SerializeField]
    private bool isGrounded;

    [BoxGroup("Debug")] [ReadOnly] [SerializeField]
    private bool isRunning;
    
    [BoxGroup("Debug")] [ReadOnly] [SerializeField]
    private Vector2 moveInput;

    private void Awake()
    {
        rigidBody.gravityScale = 3f;
        rigidBody.freezeRotation = true;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
        sprintAction.action.Enable();

        jumpAction.action.started += OnJumpStarted;
        jumpAction.action.canceled += OnJumpCanceled;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
        sprintAction.action.Disable();

        jumpAction.action.started -= OnJumpStarted;
        jumpAction.action.canceled -= OnJumpCanceled;
    }

    private void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();
        isRunning = sprintAction.action.IsPressed();
        
        // Horizontal Movement
        switch (moveInput.x)
        {
            case > 0.01f:
                spriteAnimator.SetDirection(FacingDirection.Right);
                break;
            case < -0.01f:
                spriteAnimator.SetDirection(FacingDirection.Left);
                break;
        }

        // Animation Priority: Air > Walk/Run > Idle
        if (!isGrounded)
        {
            spriteAnimator.Play(CharacterAction.Jump);
        }
        else if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            spriteAnimator.Play(isRunning ? CharacterAction.Run : CharacterAction.Walk);
        }
        else
        {
            spriteAnimator.Play(CharacterAction.Idle);
        }

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.2f, groundLayer);
        isGrounded = hit.collider != null;

        // Debug.DrawRay(transform.position, Vector2.down * 1.2f, isGrounded ? Color.green : Color.red);
    }

    private void FixedUpdate()
    {
        float speed = isRunning ? runSpeed : moveSpeed;
        rigidBody.linearVelocity = new Vector2(moveInput.x * speed, rigidBody.linearVelocity.y);
    }

    private void OnJumpStarted(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, jumpForce);
        }
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        // Variable Jump Height
        // If the player lets go of the button while still rising, cut upward momentum in half!
        if (rigidBody.linearVelocity.y > 0f)
        {
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, rigidBody.linearVelocity.y * 0.5f);
        }
    }

    private void UpdateFacingDirection(Vector2 input)
    {
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            spriteAnimator.SetDirection(input.x > 0 ? FacingDirection.Right : FacingDirection.Left);
        }
        else
        {
            spriteAnimator.SetDirection(input.y > 0 ? FacingDirection.Up : FacingDirection.Down);
        }
    }
}