using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Floating-point movement joystick for the Android HUD.</summary>
public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.38f;

    public void Setup(RectTransform stickBackground, RectTransform stickHandle)
    {
        background = stickBackground;
        handle = stickHandle;
    }

    private void Awake()
    {
        if (background == null) background = transform as RectTransform;
    }

    public void OnPointerDown(PointerEventData eventData) => UpdateStick(eventData);
    public void OnDrag(PointerEventData eventData) => UpdateStick(eventData);

    public void OnPointerUp(PointerEventData eventData)
    {
        MobileInputState.Move = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
    }

    private void UpdateStick(PointerEventData eventData)
    {
        if (background == null || handle == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out Vector2 local))
            return;

        Vector2 half = background.rect.size * 0.5f;
        Vector2 normalized = new Vector2(
            half.x > 0f ? local.x / half.x : 0f,
            half.y > 0f ? local.y / half.y : 0f);
        normalized = Vector2.ClampMagnitude(normalized, 1f);
        handle.anchoredPosition = normalized * Mathf.Min(half.x, half.y) * handleRange;
        MobileInputState.Move = normalized;
    }
}
