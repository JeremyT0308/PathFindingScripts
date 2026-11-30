using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace BlueEscape
{
    /// <summary>Compatible tanto con Input System (Unity 6) como con Input Manager antiguo.</summary>
    public static class KeyboardControls
    {
        public static Vector2 ReadMovement()
        {
            float horizontal = 0f;
            float vertical = 0f;
#if ENABLE_INPUT_SYSTEM
            Keyboard keys = Keyboard.current;
            if (keys == null) return Vector2.zero;
            if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) horizontal -= 1f;
            if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) horizontal += 1f;
            if (keys.sKey.isPressed || keys.downArrowKey.isPressed) vertical -= 1f;
            if (keys.wKey.isPressed || keys.upArrowKey.isPressed) vertical += 1f;
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) vertical -= 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) vertical += 1f;
#endif
            return Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        }

        public static bool PathsPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.P);
#else
            return false;
#endif
        }

        public static bool ResetPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.R);
#else
            return false;
#endif
        }
    }
}
