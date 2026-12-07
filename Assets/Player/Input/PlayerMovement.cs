using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteAnimator))]
public class PlayerMovement : MonoBehaviour
{
    [BoxGroup("Components")] [Required] [SerializeField]
    private InputActionReference moveAction;

    [BoxGroup("Components")] [Required] [SerializeField]
    private InputActionReference jumpAction;
    
    [BoxGroup("Components")] [Required] [SerializeField]
    private Rigidbody2D rigidBody;
    
    [BoxGroup("Components")] [Required] [SerializeField]
    private SpriteAnimator spriteAnimator;
    
    [BoxGroup("Movement Settings")] [SerializeField]
    private float moveSpeed = 4f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float jumpForce = 12f;

    [BoxGroup("Ground Check")] [SerializeField]
    private LayerMask groundLayer;
    
    [BoxGroup("Debug")] [ReadOnly] [SerializeField]
    private bool isGrounded;
    
    private Vector2 _moveInput;

    private void Awake()
    {
        rigidBody.gravityScale = 3f;
        rigidBody.freezeRotation = true;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }

    private void Update()
    {
        _moveInput = moveAction.action.ReadValue<Vector2>();

        // Horizontal Movement
        switch (_moveInput.x)
        {
            case > 0.01f:
                spriteAnimator.SetDirection(FacingDirection.Right);
                spriteAnimator.Play(CharacterAction.Walk);
                break;
            case < -0.01f:
                spriteAnimator.SetDirection(FacingDirection.Left);
                spriteAnimator.Play(CharacterAction.Walk);
                break;
            default:
                spriteAnimator.Play(CharacterAction.Idle);
                break;
        }
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.2f, groundLayer);
        isGrounded = hit.collider != null;
        
        Debug.DrawRay(transform.position, Vector2.down * 1.2f, isGrounded ? Color.green : Color.red);
        
        if (jumpAction.action.WasPressedThisFrame() && isGrounded)
        {
            Debug.Log("Jump");
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        rigidBody.linearVelocity = new Vector2(_moveInput.x * moveSpeed, rigidBody.linearVelocity.y);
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