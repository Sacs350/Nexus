using UnityEngine;

public class PortalTeleporter : MonoBehaviour
{
    public Transform playerRoot;   // your XR Origin
    public Transform destination;  // the Spawn_ object to land on
    public bool startUnlocked = false;

    bool unlocked;

    void Start() { unlocked = startUnlocked; }

    // We'll call this from each puzzle's completion event
    public void Unlock() { unlocked = true; }

    void OnTriggerEnter(Collider other)
    {
        if (!unlocked) return;
        if (other.transform != playerRoot && !other.transform.IsChildOf(playerRoot)) return;

        var cc = playerRoot.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerRoot.SetPositionAndRotation(destination.position, destination.rotation);

        if (cc != null) cc.enabled = true;
    }
}
