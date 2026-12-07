// #define ENABLE_SPRITE_ANIMATOR_LOG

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
    Slash
}

[System.Serializable]
public class SpriteActionSheet
{
    public CharacterAction action;
    public float framesPerSecond = 10f;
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

    private void Start()
    {
        Play(currentAction);
    }
    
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
            _currentFrame = (_currentFrame + 1) % _columns;
            UpdateSprite();
        }
    }

    public void Play(CharacterAction newAction)
    {
        // Don't restart if already playing this action
        if (_activeSheet != null && currentAction == newAction) return;

        var targetSheet = actionSheets.Find(sheet => sheet.action == newAction);
        if (targetSheet == null)
        {
            Log($"No sheet found configured for action: {newAction}");
            return;
        }
        
        if (targetSheet.framesPerSecond <= 0f)
        {
            Debug.LogError($"[SpriteAnimator] Action '{newAction}' has an FPS must be greater than 0!", this);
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
        if (direction == newDirection) return;
        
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
    
    // ReSharper disable Unity.PerformanceAnalysis
    [Conditional("ENABLE_SPRITE_ANIMATOR_LOG")]
    private static void Log(string message)
    {
        Debug.Log("[SpriteAnimator] " + message);
    }
}