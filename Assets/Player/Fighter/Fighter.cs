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

    [BoxGroup("Config")] [Expandable] [Required] [SerializeField]
    protected FighterConfig config;

    [BoxGroup("Ground Check")] [SerializeField]
    private LayerMask groundLayer;

    // Runtime only state
    protected int stocks;
    protected bool isGrounded;
    protected Vector2 moveInput;

    private bool _isRunning;
    private float _lastAbilityTime = -999f;
    private float _hitstunTimer;

    public int Stocks => stocks;
    public float WeightMultiplier => config.weightMultiplier;
    public float BaseAttackForce => config.baseAttackForce;

    public bool IsInHitstun => _hitstunTimer > 0f;
    public event System.Action<Fighter> OnHitLanded;

    protected virtual void Awake()
    {
        stocks = config.startingStocks;
        rigidBody.gravityScale = config.baseGravity;
        rigidBody.freezeRotation = true;
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnSprint(InputValue value)
    {
        _isRunning = value.isPressed;
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if (isGrounded && !spriteAnimator.IsLocked)
            {
                rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, config.jumpForce);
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
                if (_isRunning && Mathf.Abs(moveInput.x) > 0.01f)
                {
                    var dashSpeed = config.runSpeed * 1.5f;
                    rigidBody.linearVelocity =
                        new Vector2(Mathf.Sign(moveInput.x) * dashSpeed, rigidBody.linearVelocity.y);
                }
                else
                {
                    rigidBody.linearVelocity =
                        new Vector2(rigidBody.linearVelocity.x * 0.25f, rigidBody.linearVelocity.y);
                }
            }

            PerformAttack();
            spriteAnimator.PlayOneShot(CharacterAction.Slash,
                () => { spriteAnimator.Play(isGrounded ? CharacterAction.Idle : CharacterAction.Jump); });
        }
    }

    private void PerformAttack()
    {
        var center = GetHitboxCenter();

        // AABB Overlap Check
        var hits = Physics2D.OverlapBoxAll(center, config.hitboxSize, 0f);
        var hit = false;

        foreach (var col in hits)
        {
            if (col.gameObject == gameObject) continue; // Ignore self

            if (!col.TryGetComponent<Fighter>(out var defender)) continue;

            hit = true;

            // Knockback Vector Math
            var direction = (Vector2)defender.transform.position - (Vector2)transform.position;

            // If both fighters overlap on the exact same pixel
            if (direction.sqrMagnitude < 0.001f)
            {
                direction = spriteAnimator.Direction == FacingDirection.Left ? Vector2.left : Vector2.right;
            }

            direction.Normalize();
            direction.y += config.knockbackLift;
            direction.Normalize();


            var knockbackForce = config.baseAttackForce * defender.WeightMultiplier;
            defender.ApplyImpulse(direction * knockbackForce);

            Debug.Log($"[{gameObject.name}] Hit {defender.name} with force {knockbackForce}!");
        }

        if (hit)
        {
            OnHitLanded?.Invoke(this);
        }
        else
        {
            Debug.Log($"[{gameObject.name}] Attack missed (empty space).");
        }
    }

    public virtual void ApplyImpulse(Vector2 impulse)
    {
        _hitstunTimer = config.hitstunDuration;
        rigidBody.AddForce(impulse, ForceMode2D.Impulse);
    }

    private Vector2 GetHitboxCenter()
    {
        var sign = spriteAnimator.Direction == FacingDirection.Left ? -1f : 1f;
        return (Vector2)transform.position + new Vector2(config.hitboxOffset.x * sign, config.hitboxOffset.y);
    }

    private void OnDrawGizmosSelected()
    {
        if (config == null || spriteAnimator == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(GetHitboxCenter(), config.hitboxSize);
    }

    private void OnAbility(InputValue value)
    {
        if (!value.isPressed) return;

        if (Time.time < _lastAbilityTime + config.abilityCooldown)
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
            spriteAnimator.Play(_isRunning ? CharacterAction.Run : CharacterAction.Walk);
        }
        else
        {
            spriteAnimator.Play(CharacterAction.Idle);
        }
    }

    protected virtual void FixedUpdate()
    {
        if (_hitstunTimer > 0f)
        {
            // Pause movement so knockback applies
            _hitstunTimer -= Time.fixedDeltaTime;
        }
        else if (spriteAnimator.IsLocked)
        {
            if (isGrounded)
            {
                var slideX = Mathf.Lerp(rigidBody.linearVelocity.x, 0f, config.groundFriction * Time.fixedDeltaTime);
                if (Mathf.Abs(slideX) < 0.05f) slideX = 0f;

                rigidBody.linearVelocity = new Vector2(slideX, rigidBody.linearVelocity.y);
            }
        }
        else
        {
            var speed = _isRunning ? config.runSpeed : config.moveSpeed;
            if (isGrounded || Mathf.Abs(moveInput.x) > 0.01f)
            {
                rigidBody.linearVelocity = new Vector2(moveInput.x * speed, rigidBody.linearVelocity.y);
            }
        }

        // Gravity + Fast Fall Action
        var isFastFalling = !isGrounded && moveInput.y < -0.5f;

        if (rigidBody.linearVelocity.y < 0f)
        {
            var gravity = config.baseGravity * config.fallMultiplier;
            if (isFastFalling) gravity *= config.fastFallMultiplier;
            rigidBody.gravityScale = gravity;
        }
        else
        {
            rigidBody.gravityScale =
                isFastFalling ? config.baseGravity * config.fastFallMultiplier : config.baseGravity;
        }

        // Clamp Terminal Velocity 
        if (rigidBody.linearVelocity.y < -config.terminalVelocity)
        {
            rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, -config.terminalVelocity);
        }
    }
}