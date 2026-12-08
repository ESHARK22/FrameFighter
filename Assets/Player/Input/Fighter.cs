using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteAnimator), typeof(PlayerInput))]
public class Fighter : MonoBehaviour
{
    [BoxGroup("Components")] [Required] [SerializeField]
    protected Rigidbody2D rigidBody;

    [BoxGroup("Components")] [Required] [SerializeField]
    protected SpriteAnimator spriteAnimator;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float moveSpeed = 4f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float jumpForce = 12f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float runSpeed = 7f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float fastFallMultiplier = 1.5f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float terminalVelocity = 20f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float baseGravity = 4f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float fallMultiplier = 2.5f;

    [BoxGroup("Movement Settings")] [SerializeField]
    private float groundFriction = 10f;

    [BoxGroup("Ground Check")] [SerializeField]
    private LayerMask groundLayer;

    [BoxGroup("Debug")] [ReadOnly] [SerializeField]
    protected bool isGrounded;

    [BoxGroup("Debug")] [ReadOnly] [SerializeField]
    private bool isRunning;

    [BoxGroup("Debug")] [ReadOnly] [SerializeField]
    protected Vector2 moveInput;

    [BoxGroup("Fighter Stats")] [SerializeField]
    protected int stocks = 3;

    [BoxGroup("Fighter Stats")] [SerializeField]
    protected float weightMultiplier = 1f;

    [BoxGroup("Fighter Stats")] [SerializeField]
    protected float baseAttackForce = 10f;

    [BoxGroup("Fighter Stats")] [SerializeField]
    protected float abilityCooldown = 3f;

    private float _lastAbilityTime = -999f;

    public int Stocks => stocks;
    public float WeightMultiplier => weightMultiplier;
    public float BaseAttackForce => baseAttackForce;
    
    protected virtual void Awake()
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
            if (isGrounded && !spriteAnimator.IsLocked)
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
        if (value.isPressed && !spriteAnimator.IsLocked)
        {
            if (isGrounded)
            {
                if (isRunning && Mathf.Abs(moveInput.x) > 0.01f)
                {
                    var dashSpeed = runSpeed * 1.5f;
                    rigidBody.linearVelocity =
                        new Vector2(Mathf.Sign(moveInput.x) * dashSpeed, rigidBody.linearVelocity.y);
                }
                else
                {
                    rigidBody.linearVelocity =
                        new Vector2(rigidBody.linearVelocity.x * 0.25f, rigidBody.linearVelocity.y);
                }
            }

            spriteAnimator.PlayOneShot(CharacterAction.Slash,
                () => { spriteAnimator.Play(isGrounded ? CharacterAction.Idle : CharacterAction.Jump); });
        }
    }
    
    private void OnAbility(InputValue value)
    {
        if (!value.isPressed) return;

        if (Time.time < _lastAbilityTime + abilityCooldown)
        {
            Debug.Log($"[{gameObject.name}] Ability on cooldown!");
            return;
        }

        _lastAbilityTime = Time.time;
        UseAbility();
    }
    
    public virtual void UseAbility()
    {
        Debug.Log($"[{gameObject.name}] Base UseAbility() triggered!");
    }

    protected virtual void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.2f, groundLayer);
        isGrounded = hit.collider;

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

    protected virtual void FixedUpdate()
    {
        if (spriteAnimator.IsLocked)
        {
            if (isGrounded)
            {
                var slideX = Mathf.Lerp(rigidBody.linearVelocity.x, 0f, groundFriction * Time.fixedDeltaTime);
                if (Mathf.Abs(slideX) < 0.05f) slideX = 0f;

                rigidBody.linearVelocity = new Vector2(slideX, rigidBody.linearVelocity.y);
            }
        }
        else
        {
            var speed = isRunning ? runSpeed : moveSpeed;
            rigidBody.linearVelocity = new Vector2(moveInput.x * speed, rigidBody.linearVelocity.y);
        }

        // Gravity + Fast Fall Action
        var isFastFalling = !isGrounded && moveInput.y < -0.5f;

        if (rigidBody.linearVelocity.y < 0f)
        {
            var gravity = baseGravity * fallMultiplier;
            if (isFastFalling) gravity *= fastFallMultiplier;
            rigidBody.gravityScale = gravity;
        }
        else
        {
            rigidBody.gravityScale = isFastFalling ? baseGravity * fastFallMultiplier : baseGravity;
        }

        // Clamp Terminal Velocity 
        if (rigidBody.linearVelocity.y < -terminalVelocity)
        {
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, -terminalVelocity);
        }
    }
}