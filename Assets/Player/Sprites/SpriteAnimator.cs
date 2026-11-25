using NaughtyAttributes;
using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    [BoxGroup("Components")] [Required] [SerializeField]
    private SpriteRenderer spriteRenderer;

    [BoxGroup("Frames")]  [SerializeField]
    private Sprite[] frames;

    [BoxGroup("Frames")] [SerializeField]
    private float framesPerSecond = 10f;

    private float _timer;
    private int _currentFrame;

    private void Start()
    {
        Debug.Log($"[SpriteAnimator] Loaded {frames.Length} frames at {framesPerSecond} fps");

        if (frames.Length > 0 && spriteRenderer != null)
        {
            spriteRenderer.sprite = frames[0];
        }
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
            _currentFrame = (_currentFrame + 1) % frames.Length;
            spriteRenderer.sprite = frames[_currentFrame];
        }
    }
}