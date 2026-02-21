using UnityEngine;
using UnityEngine.UI;

public class FirstGameBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildIfNeeded()
    {
        if (FindFirstObjectByType<GameManager>() != null)
        {
            return;
        }

        var root = new GameObject("FirstGameRoot");
        root.AddComponent<FirstGameBootstrap>();
    }

    private void Awake()
    {
        var gameManager = CreateGameManager();
        var player = CreatePlayer(new Vector3(-7f, -1.5f, 0f));
        CreateLevel();
        EnsureCamera(player.transform);
        CreateUi(gameManager, player);
        gameManager.RegisterPlayer(player);
    }

    private static GameManager CreateGameManager()
    {
        var obj = new GameObject("GameManager");
        return obj.AddComponent<GameManager>();
    }

    private static PlayerController2D CreatePlayer(Vector3 position)
    {
        var obj = new GameObject("Player");
        obj.transform.position = position;
        obj.tag = "Player";

        var renderer = obj.AddComponent<SpriteRenderer>();
        var playerSprite = Resources.Load<Sprite>("Sprites/player");
        renderer.sprite = playerSprite != null ? playerSprite : SpriteFactory.GetSquareSprite();
        renderer.color = Color.white;

        SetSpriteWorldSize(obj.transform, renderer.sprite, new Vector2(0.8f, 1.2f));

        obj.AddComponent<BoxCollider2D>();
        var body = obj.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;

        obj.AddComponent<PlayerSpriteAnimator>();
        return obj.AddComponent<PlayerController2D>();
    }

    private static void SetSpriteWorldSize(Transform target, Sprite sprite, Vector2 worldSize)
    {
        if (sprite == null || sprite.bounds.size.x <= 0f || sprite.bounds.size.y <= 0f)
        {
            target.localScale = new Vector3(worldSize.x, worldSize.y, 1f);
            return;
        }

        float scaleX = worldSize.x / sprite.bounds.size.x;
        float scaleY = worldSize.y / sprite.bounds.size.y;
        target.localScale = new Vector3(scaleX, scaleY, 1f);
    }

    private static void CreateLevel()
    {
        CreateBlock("Ground", new Vector3(0f, -3.5f, 0f), new Vector2(18f, 1f), new Color(0.2f, 0.7f, 0.3f));
        CreateBlock("PlatformA", new Vector3(-2.5f, -1.5f, 0f), new Vector2(3f, 0.5f), new Color(0.35f, 0.65f, 0.95f));
        CreateBlock("PlatformB", new Vector3(1.5f, -0.3f, 0f), new Vector2(3f, 0.5f), new Color(0.35f, 0.65f, 0.95f));
        CreateBlock("PlatformC", new Vector3(5.5f, 1f, 0f), new Vector2(3f, 0.5f), new Color(0.35f, 0.65f, 0.95f));
        CreateBlock("PlatformD", new Vector3(-2.5f, 1f, 0f), new Vector2(3f, 0.5f), new Color(0.35f, 0.65f, 0.95f));
        CreateBlock("PlatformE", new Vector3(0f, 2.2f, 0f), new Vector2(2.5f, 0.5f), new Color(0.35f, 0.65f, 0.95f));
        CreateBlock("PlatformF", new Vector3(3.2f, 3f, 0f), new Vector2(2.2f, 0.5f), new Color(0.35f, 0.65f, 0.95f));
        CreateBlock("PlatformG", new Vector3(6.2f, 3.6f, 0f), new Vector2(2.2f, 0.5f), new Color(0.35f, 0.65f, 0.95f));
        CreateBlock("PlatformH", new Vector3(-5.2f, 0.4f, 0f), new Vector2(2.2f, 0.5f), new Color(0.35f, 0.65f, 0.95f));
        CreateBlock("PlatformI", new Vector3(-6.8f, 4f, 0f), new Vector2(1.8f, 0.5f), new Color(0.35f, 0.65f, 0.95f));

        var goal = CreateBlock("Goal", new Vector3(7.3f, 2f, 0f), new Vector2(0.8f, 2.5f), new Color(1f, 0.85f, 0.15f), true);
        goal.AddComponent<GoalTrigger>();

        var fallZone = new GameObject("FallZone");
        var fallCollider = fallZone.AddComponent<BoxCollider2D>();
        fallCollider.isTrigger = true;
        fallCollider.size = new Vector2(30f, 1f);
        fallZone.transform.position = new Vector3(0f, -7f, 0f);
        fallZone.AddComponent<FallZone>();
    }

    private static GameObject CreateBlock(string name, Vector3 position, Vector2 size, Color color, bool trigger = false)
    {
        var block = new GameObject(name);
        block.transform.position = position;
        block.transform.localScale = new Vector3(size.x, size.y, 1f);

        var renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = SpriteFactory.GetSquareSprite();
        renderer.color = color;

        var collider = block.AddComponent<BoxCollider2D>();
        collider.isTrigger = trigger;
        return block;
    }

    private static void EnsureCamera(Transform player)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            var cameraObj = new GameObject("Main Camera");
            cam = cameraObj.AddComponent<Camera>();
            cameraObj.tag = "MainCamera";
            cameraObj.AddComponent<AudioListener>();
        }

        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.backgroundColor = new Color(0.11f, 0.12f, 0.16f);
        cam.transform.position = new Vector3(0f, 0f, -10f);

        var follow = cam.GetComponent<CameraFollow2D>();
        if (follow == null)
        {
            follow = cam.gameObject.AddComponent<CameraFollow2D>();
        }

        follow.target = player;
    }

    private static void CreateUi(GameManager manager, PlayerController2D player)
    {
        var canvasObj = new GameObject("UI");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();

        var hintText = CreateText("HintText", canvasObj.transform, "Move: A/D or Arrow Keys   Jump: Space");
        hintText.alignment = TextAnchor.UpperLeft;
        var hintRect = hintText.rectTransform;
        hintRect.anchorMin = new Vector2(0f, 1f);
        hintRect.anchorMax = new Vector2(0f, 1f);
        hintRect.pivot = new Vector2(0f, 1f);
        hintRect.anchoredPosition = new Vector2(20f, -20f);
        hintRect.sizeDelta = new Vector2(700f, 40f);

        var statusText = CreateText("StatusText", canvasObj.transform, "");
        statusText.alignment = TextAnchor.MiddleCenter;
        var statusRect = statusText.rectTransform;
        statusRect.anchorMin = new Vector2(0.5f, 0.5f);
        statusRect.anchorMax = new Vector2(0.5f, 0.5f);
        statusRect.pivot = new Vector2(0.5f, 0.5f);
        statusRect.anchoredPosition = new Vector2(0f, 150f);
        statusRect.sizeDelta = new Vector2(800f, 120f);

        manager.SetUi(statusText, hintText);
    }

    private static Text CreateText(string name, Transform parent, string content)
    {
        var textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        var text = textObj.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 28;
        text.color = Color.white;
        text.text = content;
        return text;
    }
}

public static class SpriteFactory
{
    private static Sprite squareSprite;

    public static Sprite GetSquareSprite()
    {
        if (squareSprite != null)
        {
            return squareSprite;
        }

        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        squareSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return squareSprite;
    }
}
