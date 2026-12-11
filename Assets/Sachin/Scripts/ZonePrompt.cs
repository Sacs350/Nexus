using UnityEngine;
using UnityEngine.InputSystem;

public class ZonePrompt : MonoBehaviour
{
    public GameObject prompt;         // Design_Prompt
    public GameObject instructions;   // Design_Instructions
    public Key toggleKey = Key.F;     // E is already "up" in the simulator

    bool playerInside;
    bool showing;

    void Update()
    {
        if (!playerInside) return;
        if (Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame)
        {
            showing = !showing;
            instructions.SetActive(showing);
            prompt.SetActive(!showing);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CharacterController>() == null) return;
        playerInside = true;
        showing = false;
        instructions.SetActive(false);
        prompt.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<CharacterController>() == null) return;
        playerInside = false;
        showing = false;
        instructions.SetActive(false);
        prompt.SetActive(false);
    }
}
