using UnityEngine;

namespace TacticalDrill.Player
{
    public static class MobileInput
    {
        public static Vector2 MoveAxis;
        public static bool SprintPressed;
        public static bool AimPressed;
        public static bool FireHeld;
        public static bool ReloadPressed;

        public static void ResetFrame()
        {
            ReloadPressed = false;
        }

        public static void SetMoveAxis(Vector2 value) => MoveAxis = value;
        public static void SetSprint(bool value) => SprintPressed = value;
        public static void SetAim(bool value) => AimPressed = value;
        public static void SetFire(bool value) => FireHeld = value;
        public static void PressReload() => ReloadPressed = true;
    }
}
