using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Builds a minimal touch HUD at runtime: movement joystick, right-side look zone,
/// and jump button. No scene Canvas wiring is required.
/// </summary>
[DefaultExecutionOrder(-100)]
public sealed class MobileControlsHUD : MonoBehaviour
{
    [SerializeField] private bool showInEditor;
    [SerializeField] private bool showJumpButton = true;

    private void Awake()
    {
        if (!Application.isMobilePlatform && !showInEditor)
        {
            MobileInputState.SetControlsAvailable(false);
            return;
        }

        EnsureEventSystem();
        BuildHud();
        MobileInputState.SetControlsAvailable(true);
    }

    private static void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        GameObject eventSystem = new GameObject("Mobile EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    private void BuildHud()
    {
        GameObject canvasObject = new GameObject("Mobile Touch HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        // Right half is a transparent drag surface for first-person camera control.
        Image lookImage = MakeImage("Look Area", canvas.transform, new Color(1f, 1f, 1f, 0.015f));
        RectTransform lookRect = lookImage.rectTransform;
        lookRect.anchorMin = new Vector2(0.42f, 0f);
        lookRect.anchorMax = new Vector2(1f, 1f);
        lookRect.offsetMin = Vector2.zero;
        lookRect.offsetMax = Vector2.zero;
        lookImage.raycastTarget = true;
        lookImage.gameObject.AddComponent<MobileLookArea>();

        // Movement joystick on the lower-left.
        Image stickBase = MakeImage("Movement Joystick", canvas.transform, new Color(0.08f, 0.1f, 0.13f, 0.42f));
        RectTransform baseRect = stickBase.rectTransform;
        baseRect.anchorMin = new Vector2(0f, 0f);
        baseRect.anchorMax = new Vector2(0f, 0f);
        baseRect.pivot = new Vector2(0.5f, 0.5f);
        baseRect.sizeDelta = new Vector2(174f, 174f);
        baseRect.anchoredPosition = new Vector2(150f, 155f);

        Image handle = MakeImage("Joystick Handle", stickBase.transform, new Color(0.75f, 0.82f, 0.9f, 0.68f));
        RectTransform handleRect = handle.rectTransform;
        handleRect.anchorMin = new Vector2(0.5f, 0.5f);
        handleRect.anchorMax = new Vector2(0.5f, 0.5f);
        handleRect.sizeDelta = new Vector2(76f, 76f);
        handleRect.anchoredPosition = Vector2.zero;
        handle.raycastTarget = false;

        MobileJoystick joystick = stickBase.gameObject.AddComponent<MobileJoystick>();
        // Components discover these child transforms through their public setup method.
        joystick.Setup(baseRect, handleRect);

        if (showJumpButton)
            BuildJumpButton(canvas.transform);
    }

    private static void BuildJumpButton(Transform parent)
    {
        Image image = MakeImage("Jump Button", parent, new Color(0.12f, 0.18f, 0.24f, 0.72f));
        RectTransform rect = image.rectTransform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(118f, 118f);
        rect.anchoredPosition = new Vector2(-145f, 150f);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(MobileInputState.PressJump);

        GameObject labelObject = new GameObject("Label");
        labelObject.transform.SetParent(image.transform, false);
        Text label = labelObject.AddComponent<Text>();
        label.text = "JUMP";
        label.alignment = TextAnchor.MiddleCenter;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 25;
        label.color = Color.white;
        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
    }

    private static Image MakeImage(string objectName, Transform parent, Color color)
    {
        GameObject item = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        item.transform.SetParent(parent, false);
        Image image = item.GetComponent<Image>();
        image.color = color;
        return image;
    }
}
