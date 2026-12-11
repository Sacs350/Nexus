using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.Events;

public class ColorPuzzle : MonoBehaviour
{
    public XRSocketInteractor socket;      // the socket to watch
    public string correctSwatchName = "Swatch_Blue";
    public UnityEvent onSolved;            // what happens when solved
    public UnityEvent onWrong;

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnSwatchPlaced);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnSwatchPlaced);
    }

    void OnSwatchPlaced(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
    {
        string placedName = args.interactableObject.transform.name;

        if (placedName == correctSwatchName)
        {
            Debug.Log("Complete!");
            onSolved.Invoke();
        }
        else
        {
            Debug.Log("Wrong color, try again.");
            onWrong.Invoke();
        }
    }
}
