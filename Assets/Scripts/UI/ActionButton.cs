using TacticalDrill.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TacticalDrill.UI
{
    public class ActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public enum ActionType { Fire, Aim, Reload, Sprint }
        [SerializeField] private ActionType action;

        public void OnPointerDown(PointerEventData eventData)
        {
            switch (action)
            {
                case ActionType.Fire: MobileInput.SetFire(true); break;
                case ActionType.Aim: MobileInput.SetAim(true); break;
                case ActionType.Reload: MobileInput.PressReload(); break;
                case ActionType.Sprint: MobileInput.SetSprint(true); break;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            switch (action)
            {
                case ActionType.Fire: MobileInput.SetFire(false); break;
                case ActionType.Aim: MobileInput.SetAim(false); break;
                case ActionType.Sprint: MobileInput.SetSprint(false); break;
            }
        }
    }
}
