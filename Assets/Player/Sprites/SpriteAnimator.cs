#define ENABLE_SPRITE_ANIMATOR_LOG

using System.Collections.Generic;
using System.Diagnostics;
using NaughtyAttributes;
using UnityEngine;
using Debug = UnityEngine.Debug;

public enum FacingDirection
{
    Up = 0,
    Left = 1,
    Down = 2,
    Right = 3
}

public enum CharacterAction
{
    Idle,
    Walk,
    Run,
    Slash,
    Jump
}

[System.Serializable]
public class SpriteActionSheet
{
    public CharacterAction action;
    public float framesPerSecond = 10f;
    public bool loop = true;
    public Sprite[] frames;
}

public class SpriteAnimator : MonoBehaviour
{
    [BoxGroup("Components")] [Required] [SerializeField]
    private SpriteRenderer spriteRenderer;

    [BoxGroup("FrameSettings")] [SerializeField]
    private CharacterAction currentAction = CharacterAction.Idle;

    [BoxGroup("FrameSettings")] [SerializeField]
    private FacingDirection direction = FacingDirection.Down;

    [BoxGroup("FrameSettings")] [SerializeField]
    private List<SpriteActionSheet> actionSheets = new List<SpriteActionSheet>();

    private SpriteActionSheet _activeSheet;
    private float _timer;
    private int _currentFrame;
    private int _columns;

    // Fighter need access
    public bool IsLocked { get; private set; }
    public FacingDirection Direction => direction;
    
    private System.Action _onAnimationComplete;

    private void Start()
    {
        Play(currentAction);
    }

    private void Awake()
    {
        ValidateAllSheets();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        ValidateAllSheets();
    }
#endif

    private void Update()
    {
        if (_activeSheet == null || _activeSheet.frames == null || _columns == 0 || spriteRenderer == null)
        {
            Log("Update: No active sheet or something is up!");
            return;
        }

        _timer += Time.deltaTime;
        
        // Don't allow fps to be infinite
        var fps = Mathf.Max(0.001f, _activeSheet.framesPerSecond);
        var frameDuration = 1f / fps;

        if (_timer >= frameDuration)
        {
            _timer -= frameDuration;
            _currentFrame++;

            if (_currentFrame >= _columns)
            {
                if (_activeSheet.loop)
                {
                    _currentFrame = 0;
                }
                else
                {
                    // Clamp to the last frame and finish
                    _currentFrame = _columns - 1;
                    IsLocked = false;

                    var callback = _onAnimationComplete;
                    _onAnimationComplete = null;
                    callback?.Invoke();
                    return;
                }
            }

            UpdateSprite();
        }
    }

    public void Play(CharacterAction newAction)
    {
        // Don't interrupt one shot actions
        if (IsLocked) return;

        // Don't restart if already playing this action
        if (_activeSheet != null && currentAction == newAction) return;

        var targetSheet = actionSheets.Find(sheet => sheet.action == newAction);
        if (targetSheet == null)
        {
            Log($"No sheet found configured for action: {newAction}");
            return;
        }

        _activeSheet = targetSheet;
        currentAction = newAction;
        _currentFrame = 0;
        _timer = 0f;

        CalculateColumns();
        UpdateSprite();
    }

    public void PlayOneShot(CharacterAction newAction, System.Action onComplete = null)
    {
        IsLocked = true;
        _onAnimationComplete = onComplete;

        var targetSheet = actionSheets.Find(sheet => sheet.action == newAction);
        if (targetSheet == null)
        {
            Log($"No sheet found configured for action: {newAction}");
            IsLocked = false;
            return;
        }

        _activeSheet = targetSheet;
        currentAction = newAction;
        _currentFrame = 0;
        _timer = 0f;

        CalculateColumns();
        UpdateSprite();
    }

    public void SetDirection(FacingDirection newDirection)
    {
        if (IsLocked || direction == newDirection) return;

        direction = newDirection;
        UpdateSprite(); // Force an instant update
    }

    private void CalculateColumns()
    {
        if (_activeSheet?.frames != null && _activeSheet.frames.Length >= 4)
        {
            _columns = _activeSheet.frames.Length / 4;
            Log($"Calculated {_columns} columns for action: {currentAction}");
        }
        else
        {
            _columns = 0;
            Log("Could not calculate columns!");
        }
    }

    private void UpdateSprite()
    {
        if (_activeSheet?.frames == null || _columns == 0 || spriteRenderer == null)
        {
            Log("Frames and SpriteRenderer have not been set in the editor!");
            return;
        }

        // Row offset: (0, 1, 2, or 3) * columns + current frame in row
        int spriteIndex = ((int)direction * _columns) + _currentFrame;

        if (spriteIndex >= 0 && spriteIndex < _activeSheet.frames.Length)
        {
            spriteRenderer.sprite = _activeSheet.frames[spriteIndex];
        }
    }

    private void ValidateAllSheets()
    {
        if (actionSheets == null || actionSheets.Count == 0)
        {
            Debug.LogError($"[SpriteAnimator] No sheets have been defined!");
            return;
        }

        var seenActions = new HashSet<CharacterAction>();
        foreach (var sheet in actionSheets)
        {
            // Check for duplicates
            if (!seenActions.Add(sheet.action))
            {
                Debug.LogWarning($"[SpriteAnimator] Duplicate sheet configured for action '{sheet.action}'!", this);
            }

            // Check for missing frames
            if (sheet.frames == null || sheet.frames.Length == 0)
            {
                Debug.LogError($"[SpriteAnimator] Action '{sheet.action}' has no frames assigned!", this);
                continue;
            }

            // Check for invalid 4-direction frame counts
            if (sheet.frames.Length < 4 || sheet.frames.Length % 4 != 0)
            {
                Debug.LogError(
                    $"[SpriteAnimator] Action '{sheet.action}' has {sheet.frames.Length} frames. Total frames must divide evenly by 4 for LPC sheets!",
                    this);
            }

            // Check for invalid FPS
            if (sheet.framesPerSecond <= 0f)
            {
                Debug.LogError(
                    $"[SpriteAnimator] Action '{sheet.action}' has invalid FPS ({sheet.framesPerSecond}). Must be > 0!",
                    this);
            }
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    [Conditional("ENABLE_SPRITE_ANIMATOR_LOG")]
    private static void Log(string message)
    {
        Debug.Log("[SpriteAnimator] " + message);
    }
}