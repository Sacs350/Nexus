using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ShotSequencePuzzle : MonoBehaviour
{
    public XRSocketInteractor[] sockets;   // Slot_1, Slot_2, Slot_3 in order
    public string[] correctOrder = { "Shot_Wide", "Shot_Medium", "Shot_CloseUp" };
    public UnityEvent onSolved;
    public UnityEvent onWrong;

    private bool solved = false;

    void OnEnable()
    {
        foreach (var s in sockets)
        {
            s.selectEntered.AddListener(OnPlaced);
            s.selectExited.AddListener(OnRemoved);
        }
    }

    void OnDisable()
    {
        foreach (var s in sockets)
        {
            s.selectEntered.RemoveListener(OnPlaced);
            s.selectExited.RemoveListener(OnRemoved);
        }
    }

    void OnPlaced(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args) { CheckOrder(); }
    void OnRemoved(UnityEngine.XR.Interaction.Toolkit.SelectExitEventArgs args) { }

    void CheckOrder()
    {
        if (solved) return;

        for (int i = 0; i < sockets.Length; i++)
        {
            var item = sockets[i].firstInteractableSelected;
            if (item == null) return;                          // a slot is still empty

            if (item.transform.name != correctOrder[i])
            {
                Debug.Log("Slot " + i + " has '" + item.transform.name + "' but expects '" + correctOrder[i] + "'");
                onWrong.Invoke();   // before return
                return;
            }
        }

        solved = true;
        Debug.Log("Film challenge complete!");
        onSolved.Invoke();
    }
}