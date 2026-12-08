using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class LeverPuzzle : MonoBehaviour
{
    public XRGrabInteractable lever;   // the handle
    public UnityEvent onSolved;        // what happens when pulled

    private bool solved = false;

    void OnEnable()
    {
        lever.selectEntered.AddListener(OnGrabbed);
    }

    void OnDisable()
    {
        lever.selectEntered.RemoveListener(OnGrabbed);
    }

    void OnGrabbed(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
    {
        if (solved) return;            // only count once
        solved = true;
        Debug.Log("Games challenge complete!");
        onSolved.Invoke();
    }
}