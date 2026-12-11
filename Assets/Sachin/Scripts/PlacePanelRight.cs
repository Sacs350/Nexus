using UnityEngine;

public class PlacePanelRight : MonoBehaviour
{
    public float distance = 1.5f;   // how far in front
    public float sideOffset = 0.8f; // how far to the right
    public float heightOffset = 0f; // up or down from eye level

    void OnEnable()
    {
        var cam = Camera.main;
        if (cam == null) return;

        // Flatten the forward direction so the panel stays upright
        Vector3 fwd = cam.transform.forward;
        fwd.y = 0f;
        fwd.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, fwd);

        transform.position = cam.transform.position
            + fwd * distance
            + right * sideOffset
            + Vector3.up * heightOffset;

        // Face the player
        Vector3 look = transform.position - cam.transform.position;
        look.y = 0f;
        transform.rotation = Quaternion.LookRotation(look);
    }
}
