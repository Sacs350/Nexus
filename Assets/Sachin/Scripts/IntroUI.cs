using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class IntroUI : MonoBehaviour
{
    public GameObject panel;   // the Panel to hide

    void Update()
    {
        if (!panel.activeSelf) return;

        bool pressed = false;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) pressed = true;
#else
        if (Input.GetKeyDown(KeyCode.E)) pressed = true;
#endif
        if (pressed) panel.SetActive(false);
    }
}
