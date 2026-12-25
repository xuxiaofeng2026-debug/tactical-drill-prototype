using TacticalDrill.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TacticalDrill.UI
{
    public class TouchJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 80f;

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (handle == null) return;
            Vector2 delta = eventData.position - (Vector2)transform.position;
            delta = Vector2.ClampMagnitude(delta, radius);
            handle.anchoredPosition = delta;
            MobileInput.SetMoveAxis(delta / radius);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            MobileInput.SetMoveAxis(Vector2.zero);
        }
    }
}
