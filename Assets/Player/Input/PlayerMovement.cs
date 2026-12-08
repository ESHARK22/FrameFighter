using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteAnimator), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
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

    [BoxGroup("Movement Settings")] [SerializeField]
    private float baseGravity = 4f;
    [BoxGroup("Movement Settings")] [SerializeField]
    private float fallMultiplier = 2.5f;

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
        rigidBody.gravityScale = baseGravity;
        rigidBody.freezeRotation = true;
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnSprint(InputValue value)
    {
        isRunning = value.isPressed;
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if (isGrounded)
            {
                rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, jumpForce);
            }
        }
        else
        {
            // Variable Jump Height: cut velocity if button released early!
            if (rigidBody.linearVelocity.y > 0f)
            {
                rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, rigidBody.linearVelocity.y * 0.5f);
            }
        }
    }

    private void OnAttack(InputValue value)
    {
        // Only attack on button-down, if grounded, and not already attacking
        if (value.isPressed && !spriteAnimator.IsLocked && isGrounded)
        {
            rigidBody.linearVelocity = new Vector2(0f, rigidBody.linearVelocity.y);

            spriteAnimator.PlayOneShot(CharacterAction.Slash, () => { spriteAnimator.Play(CharacterAction.Idle); });
        }
    }

    private void Update()
    {
        if (spriteAnimator.IsLocked) return;

        // Horizontal Direction
        switch (moveInput.x)
        {
            case > 0.01f:
                spriteAnimator.SetDirection(FacingDirection.Right);
                break;
            case < -0.01f:
                spriteAnimator.SetDirection(FacingDirection.Left);
                break;
        }
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.2f, groundLayer);
        isGrounded = hit.collider;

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
    }

    private void FixedUpdate()
    {
        if (spriteAnimator.IsLocked)
        {
            rigidBody.linearVelocity = new Vector2(0f, rigidBody.linearVelocity.y);
            return;
        }

        // Horizontal Movement
        var speed = isRunning ? runSpeed : moveSpeed;
        rigidBody.linearVelocity = new Vector2(moveInput.x * speed, rigidBody.linearVelocity.y);

        // Fast Fall
        if (rigidBody.linearVelocity.y < 0f)
        {
            rigidBody.gravityScale = baseGravity * fallMultiplier;
        }
        else
        {
            rigidBody.gravityScale = baseGravity;
        }
    }
}