using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerSpriteAnimator : MonoBehaviour
{
    [SerializeField] private string idleResourcePath = "Sprites/Idle";
    [SerializeField] private float idleFps = 6f;
    [SerializeField] private float idleSpeedThreshold = 0.15f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D body;
    private Sprite[] idleFrames;
    private float frameTimer;
    private int frameIndex;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();
        idleFrames = Resources.LoadAll<Sprite>(idleResourcePath);
    }

    private void Update()
    {
        if (idleFrames == null || idleFrames.Length == 0 || idleFps <= 0f)
        {
            return;
        }

        if (Mathf.Abs(body.linearVelocity.x) > idleSpeedThreshold)
        {
            return;
        }

        frameTimer += Time.deltaTime;
        float frameDuration = 1f / idleFps;
        if (frameTimer < frameDuration)
        {
            return;
        }

        frameTimer -= frameDuration;
        frameIndex = (frameIndex + 1) % idleFrames.Length;
        spriteRenderer.sprite = idleFrames[frameIndex];
    }
}
