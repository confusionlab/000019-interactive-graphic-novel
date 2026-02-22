using UnityEngine;

public class SimpleImageSequence : MonoBehaviour
{
    [Header("Sprite Settings")]
    [SerializeField] private Sprite[] spriteSequence;
    [SerializeField] private float frameRate = 12f;
    
    [Header("Playback Settings")]
    [SerializeField] private PlaybackMode playbackMode = PlaybackMode.Loop;
    
    public enum PlaybackMode
    {
        Once,
        Loop,
        PingPong
    }
    
    private SpriteRenderer spriteRenderer;
    private float frameTimer;
    private int currentFrameIndex;
    private int direction = 1; // 1 for forward, -1 for backward (ping pong)
    private bool isPlaying = true;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component not found on " + gameObject.name);
            return;
        }
        
        if (spriteSequence == null || spriteSequence.Length == 0)
        {
            Debug.LogWarning("No sprites assigned to the sequence on " + gameObject.name);
            return;
        }
        
        // Set the first sprite
        spriteRenderer.sprite = spriteSequence[0];
        frameTimer = 1f / frameRate;
    }
    
    void Update()
    {
        if (!isPlaying || spriteSequence == null || spriteSequence.Length == 0)
            return;
            
        frameTimer -= Time.deltaTime;
        
        if (frameTimer <= 0f)
        {
            frameTimer = 1f / frameRate;
            NextFrame();
        }
    }
    
    void NextFrame()
    {
        switch (playbackMode)
        {
            case PlaybackMode.Once:
                if (currentFrameIndex < spriteSequence.Length - 1)
                {
                    currentFrameIndex++;
                    spriteRenderer.sprite = spriteSequence[currentFrameIndex];
                }
                else
                {
                    isPlaying = false;
                }
                break;
                
            case PlaybackMode.Loop:
                currentFrameIndex = (currentFrameIndex + 1) % spriteSequence.Length;
                spriteRenderer.sprite = spriteSequence[currentFrameIndex];
                break;
                
            case PlaybackMode.PingPong:
                currentFrameIndex += direction;
                
                if (currentFrameIndex >= spriteSequence.Length - 1)
                {
                    direction = -1;
                    currentFrameIndex = spriteSequence.Length - 1;
                }
                else if (currentFrameIndex <= 0)
                {
                    direction = 1;
                    currentFrameIndex = 0;
                }
                
                spriteRenderer.sprite = spriteSequence[currentFrameIndex];
                break;
        }
    }
    
    // Public methods for control
    public void Play()
    {
        isPlaying = true;
    }
    
    public void Pause()
    {
        isPlaying = false;
    }
    
    public void Stop()
    {
        isPlaying = false;
        currentFrameIndex = 0;
        direction = 1;
        if (spriteSequence != null && spriteSequence.Length > 0)
        {
            spriteRenderer.sprite = spriteSequence[0];
        }
    }
    
    public void SetFrameRate(float newFrameRate)
    {
        frameRate = Mathf.Max(0.1f, newFrameRate);
        frameTimer = 1f / frameRate;
    }
    
    public void SetPlaybackMode(PlaybackMode newMode)
    {
        playbackMode = newMode;
        direction = 1; // Reset direction when changing modes
    }
    
    public bool IsPlaying()
    {
        return isPlaying;
    }
    
    public int GetCurrentFrame()
    {
        return currentFrameIndex;
    }
    
    public int GetTotalFrames()
    {
        return spriteSequence != null ? spriteSequence.Length : 0;
    }
}
