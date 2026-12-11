using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class PoseMatchPuzzle : MonoBehaviour
{
    public XRSocketInteractor socket;
    public Transform armPivot;             // the Arm_Pivot that rotates
    public string correctPose = "Pose_Out";
    public float targetAngle = 90f;        // arm straight out
    public float rotateTime = 1f;
    public UnityEvent onSolved;
    public UnityEvent onWrong;

    bool solved;

    void OnEnable() { socket.selectEntered.AddListener(OnPlaced); }
    void OnDisable() { socket.selectEntered.RemoveListener(OnPlaced); }

    void OnPlaced(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
    {
        if (solved) return;
        string placed = args.interactableObject.transform.name;
        float angle = 0f;
        if (placed == "Pose_Out") angle = 90f;
        else if (placed == "Pose_Up") angle = 180f;
        StopAllCoroutines();
        StartCoroutine(Rotate(angle, placed));
    }

    System.Collections.IEnumerator Rotate(float angle, string placed)
    {
        Quaternion start = armPivot.localRotation;
        Quaternion end = Quaternion.Euler(0, 0, angle);
        float t = 0;
        while (t < rotateTime)
        {
            t += Time.deltaTime;
            armPivot.localRotation = Quaternion.Slerp(start, end, t / rotateTime);
            yield return null;
        }
        armPivot.localRotation = end;

        if (placed == correctPose)
        {
            solved = true;
            Debug.Log("Animation challenge complete!");
            onSolved.Invoke();
        }
        else
        {
            Debug.Log("That pose doesn't match, try again.");
            onWrong.Invoke();
        }
    }
}
