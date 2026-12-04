// #define ENABLE_SPRITE_ANIMATOR_LOG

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

public class SpriteAnimator : MonoBehaviour
{
    [BoxGroup("Components")] [Required] [SerializeField]
    private SpriteRenderer spriteRenderer;

    [BoxGroup("FrameSettings")] [SerializeField]
    private FacingDirection direction = FacingDirection.Down;
 
    [BoxGroup("FrameSettings")] [SerializeField]
    private float framesPerSecond = 10f;
    
    [BoxGroup("FrameSettings")]  [SerializeField]
    private Sprite[] frames;
    
    private float _timer;
    private int _currentFrame;
    private int _columns;

    private void Start()
    {
        CalculateColumns();
        UpdateSprite();
    }
    
    private void Update()
    {
        if (frames is null || frames.Length == 0 || spriteRenderer is null)
        {
            Log("Update: Frames and SpriteRenderer have not been set in the editor!");
            return;
        }

        _timer += Time.deltaTime;
        var frameDuration = 1f / framesPerSecond;

        if (_timer >= frameDuration)
        {
            _timer -= frameDuration;
            _currentFrame = (_currentFrame + 1) % _columns;
            UpdateSprite();
        }
    }

    public void SetDirection(FacingDirection newDirection)
    {
        if (direction == newDirection) return;
        
        direction = newDirection;
        UpdateSprite(); // Force an instant update
    }
    
    private void CalculateColumns()
    {
        if (frames != null && frames.Length >= 4)
        {
            _columns = frames.Length / 4;
            Log($"Calculated {_columns} columns for {frames[0].name}");
        }
        else
        {
            _columns = 0;
            Log("Could not calculate columns!?!");
        }
    }
    
    private void UpdateSprite()
    {
        if (frames is null || frames.Length == 0 || spriteRenderer is null)
        {
            Log("Frames and SpriteRenderer have not been set in the editor!");
            return;
        }
        
        // Row offset: (0, 1, 2, or 3) * columns + current frame in row
        int spriteIndex = ((int)direction * _columns) + _currentFrame;

        if (spriteIndex >= 0 && spriteIndex < frames.Length)
        {
            spriteRenderer.sprite = frames[spriteIndex];
        }
    }
    
    // ReSharper disable Unity.PerformanceAnalysis
    [Conditional("ENABLE_SPRITE_ANIMATOR_LOG")]
    private static void Log(string message)
    {
        Debug.Log("[SpriteAnimator] " + message);
    }
}