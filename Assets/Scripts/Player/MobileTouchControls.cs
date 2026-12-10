using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Creates a simple mobile HUD at runtime: left movement joystick, right-side
/// camera drag area, and jump button. Add this component to any scene object.
/// </summary>
public class MobileTouchControls : MonoBehaviour
{
    public static Vector2 Move { get; private set; }
    public static Vector2 Look { get; private set; }
    public static bool JumpPressed { get; private set; }

    [SerializeField] private float lookSensitivity = 0.12f;
    [SerializeField] private float joystickRadius = 85f;

    private RectTransform knob;
    private Vector2 joystickOrigin;
    private int joystickFinger = -1;
    private int lookFinger = -1;
    private bool lookActive;

    private void Awake()
    {
        CreateHud();
    }

    public static Vector2 ConsumeLook()
    {
        Vector2 value = Look;
        Look = Vector2.zero;
        return value;
    }

    public static bool ConsumeJump()
    {
        bool value = JumpPressed;
        JumpPressed = false;
        return value;
    }

    private void CreateHud()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        GameObject canvasObject = new GameObject("Mobile HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // The right half is a transparent drag surface for camera look.
        Image lookArea = MakePanel("Look Area", canvas.transform, new Vector2(0.5f, 0), new Vector2(1, 1),
            new Vector2(0, 0), new Vector2(0, 0), new Color(1, 1, 1, 0.015f));
        lookArea.raycastTarget = true;
        lookArea.gameObject.AddComponent<LookSurface>().Setup(this);

        // Movement joystick on the lower-left.
        Image baseImage = MakePanel("Move Joystick", canvas.transform, Vector2.zero, Vector2.zero,
            new Vector2(155, 155), new Vector2(210, 210), new Color(0.1f, 0.12f, 0.16f, 0.48f));
        baseImage.rectTransform.anchorMin = new Vector2(0, 0);
        baseImage.rectTransform.anchorMax = new Vector2(0, 0);
        baseImage.rectTransform.anchoredPosition = new Vector2(165, 165);
        Image knobImage = MakePanel("Joystick Knob", baseImage.transform, new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            Vector2.zero, new Vector2(92, 92), new Color(0.75f, 0.82f, 0.92f, 0.8f));
        knobImage.raycastTarget = false;
        knob = knobImage.rectTransform;
        baseImage.gameObject.AddComponent<MoveSurface>().Setup(this, baseImage.rectTransform);

        // Jump button.
        Image jumpImage = MakePanel("Jump", canvas.transform, new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-175, 175), new Vector2(130, 130), new Color(0.2f, 0.55f, 0.9f, 0.7f));
        Button jump = jumpImage.gameObject.AddComponent<Button>();
        jump.targetGraphic = jumpImage;
        jump.onClick.AddListener(() => JumpPressed = true);
        Text label = new GameObject("Label", typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(jumpImage.transform, false);
        label.text = "JUMP";
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.resizeTextForBestFit = true;
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = Vector2.zero;
        label.rectTransform.offsetMax = Vector2.zero;
    }

    private Image MakePanel(string id, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 position, Vector2 size, Color color)
    {
        GameObject go = new GameObject(id, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private void BeginMove(int finger, Vector2 screenPosition, RectTransform area)
    {
        joystickFinger = finger;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPosition, null, out joystickOrigin);
        UpdateMove(screenPosition, area);
    }

    private void UpdateMove(Vector2 screenPosition, RectTransform area)
    {
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPosition, null, out local))
            return;
        Vector2 delta = Vector2.ClampMagnitude(local - joystickOrigin, joystickRadius);
        Move = delta / joystickRadius;
        if (knob != null) knob.anchoredPosition = delta;
    }

    private void EndMove()
    {
        joystickFinger = -1;
        Move = Vector2.zero;
        if (knob != null) knob.anchoredPosition = Vector2.zero;
    }

    private void BeginLook(int finger) { lookFinger = finger; lookActive = true; }
    private void UpdateLook(PointerEventData eventData)
    {
        if (!lookActive || eventData.pointerId != lookFinger) return;
        Look += eventData.delta * lookSensitivity;
    }
    private void EndLook(int finger)
    {
        if (finger == lookFinger) { lookFinger = -1; lookActive = false; }
    }

    private class MoveSurface : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private MobileTouchControls owner;
        private RectTransform area;
        public void Setup(MobileTouchControls value, RectTransform rect) { owner = value; area = rect; }
        public void OnPointerDown(PointerEventData e)
        {
            if (owner.joystickFinger != -1) return;
            owner.BeginMove(e.pointerId, e.position, area);
        }
        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId == owner.joystickFinger) owner.UpdateMove(e.position, area);
        }
        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == owner.joystickFinger) owner.EndMove();
        }
    }

    private class LookSurface : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private MobileTouchControls owner;
        public void Setup(MobileTouchControls value) { owner = value; }
        public void OnPointerDown(PointerEventData e) { owner.BeginLook(e.pointerId); }
        public void OnDrag(PointerEventData e) { owner.UpdateLook(e); }
        public void OnPointerUp(PointerEventData e) { owner.EndLook(e.pointerId); }
    }
}