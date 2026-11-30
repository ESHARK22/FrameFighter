using NaughtyAttributes;
using UnityEngine;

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
            Debug.LogError("[SpriteAnimator] Frames and SpriteRenderer have not been set in the editor!");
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
        direction = newDirection;
    }
    
    private void CalculateColumns()
    {
        if (frames != null && frames.Length >= 4)
        {
            _columns = frames.Length / 4;
        }
        else
        {
            _columns = 0;
        }
    }
    
    private void UpdateSprite()
    {
        if (frames is null || frames.Length == 0 || spriteRenderer is null)
        {
            Debug.LogError("[SpriteAnimator] Frames and SpriteRenderer have not been set in the editor!");
            return;
        }
        
        // Row offset: (0, 1, 2, or 3) * columns + current frame in row
        int spriteIndex = ((int)direction * _columns) + _currentFrame;

        if (spriteIndex >= 0 && spriteIndex < frames.Length)
        {
            spriteRenderer.sprite = frames[spriteIndex];
        }
    }
}