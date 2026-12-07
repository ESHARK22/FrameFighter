using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteAnimator))]
public class PlayerMovement : MonoBehaviour
{
    [BoxGroup("Components")] [Required] [SerializeField]
    private InputActionReference moveAction;

    [BoxGroup("Components")] [Required] [SerializeField]
    private Rigidbody2D rigidBody;
    
    [BoxGroup("Components")] [Required] [SerializeField]
    private SpriteAnimator spriteAnimator;
    
    [BoxGroup("Movement Settings")] [SerializeField]
    private float moveSpeed = 4f;

    private Vector2 _moveInput;

    private void Awake()
    {
        rigidBody.gravityScale = 0f;
        rigidBody.freezeRotation = true;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
    }

    private void Update()
    {
        _moveInput = moveAction.action.ReadValue<Vector2>();
        
        // Normalize so diagonal movement isn't faster
        if (_moveInput.sqrMagnitude > 1f)
        {
            _moveInput.Normalize();
        }
        
        if (_moveInput.sqrMagnitude > 0.01f)
        {
            UpdateFacingDirection(_moveInput);
            spriteAnimator.Play(CharacterAction.Walk);
        }
        else
        {
            spriteAnimator.Play(CharacterAction.Idle);
        }
    }

    private void FixedUpdate()
    {
        rigidBody.linearVelocity = _moveInput * moveSpeed;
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