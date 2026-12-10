using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Converts right-side touch drags into first-person camera look input.</summary>
public sealed class MobileLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    private Vector2 lastPosition;
    private int activePointer = int.MinValue;

    public void OnPointerDown(PointerEventData eventData)
    {
        activePointer = eventData.pointerId;
        lastPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointer) return;
        Vector2 current = eventData.position;
        MobileInputState.AddLookDelta(current - lastPosition);
        lastPosition = current;
    }
}
