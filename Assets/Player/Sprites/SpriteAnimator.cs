using System;
using NaughtyAttributes;
using UnityEngine;

public class SpriteAnimator: MonoBehaviour
{
    [BoxGroup("Source")] [SerializeField]
    private Texture2D spriteSheet;

    [BoxGroup("Source")] [SerializeField]
    private int frameWidth = 64;
    
    [BoxGroup("Source")] [SerializeField]
    private int frameHeight = 64;
    
    [BoxGroup("Frames")] [SerializeField]
    private float framesPerSecond = 10f;
    
    [BoxGroup("Debug")] [ShowNonSerializedField]
    private Sprite[] _frames;
    
    private SpriteRenderer _spriteRenderer;
    private float _timer;
    private int _currentFrame;
    
    private void Start()
    {
        Debug.Log($"[SpriteAnimator] Loaded {_frames.Length} frames at {framesPerSecond} fps");
        
    }
}
