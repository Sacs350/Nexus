using UnityEngine;

public class PortalTeleporter : MonoBehaviour
{
    public Transform playerRoot;   // your XR Origin
    public Transform destination;  // the Spawn_ object to land on
    public bool startUnlocked = false;
    public GameObject lockedMessage;
    public float radius = 2.5f;    // how close you need to be

    bool unlocked;
    bool wasInside;
    static float lastTeleportTime = -10f;

    void Start() { if (startUnlocked) unlocked = true; }

    public void Unlock()
    {
        unlocked = true;
        Debug.Log("Unlocked: " + name);
    }

    void Update()
    {
        if (playerRoot == null || destination == null) return;

        // Use the head position, flattened to the floor plane
        Transform head = Camera.main != null ? Camera.main.transform : playerRoot;
        Vector3 a = head.position; a.y = 0;
        Vector3 b = transform.position; b.y = 0;
        bool inside = Vector3.Distance(a, b) <= radius;

        if (inside && !wasInside)
        {
            if (!unlocked) ShowLocked();
            else Teleport();
        }
        else if (inside && unlocked) Teleport();   // already standing here when it unlocks

        wasInside = inside;
    }

    void Teleport()
    {
        if (Time.time - lastTeleportTime < 1f) return;
        lastTeleportTime = Time.time;

        var cc = playerRoot.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        playerRoot.SetPositionAndRotation(destination.position, destination.rotation);
        Physics.SyncTransforms();
        if (cc != null) cc.enabled = true;

        Debug.Log(name + " teleported to " + destination.name);
    }

    void ShowLocked()
    {
        if (lockedMessage == null) return;
        lockedMessage.SetActive(true);
        CancelInvoke(nameof(HideLocked));
        Invoke(nameof(HideLocked), 2f);
    }

    void HideLocked() { if (lockedMessage != null) lockedMessage.SetActive(false); }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}