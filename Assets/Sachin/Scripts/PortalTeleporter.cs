using UnityEngine;
using System.Collections;

public class PortalTeleporter : MonoBehaviour
{
    public Transform playerRoot;   // your XR Origin
    public Transform destination;  // the Spawn_ object to land on
    public bool startUnlocked = false;
    public GameObject lockedMessage;

    bool unlocked;
    Coroutine hideRoutine;

    void Start() { unlocked = startUnlocked; }

    public void Unlock()
    {
        unlocked = true;
        Debug.Log("Unlocked: " + name);
    }

    bool IsPlayer(Collider other)
    {
        return other.transform == playerRoot || other.transform.IsChildOf(playerRoot);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;
        if (!unlocked) { ShowLocked(); return; }
        Teleport();
    }

    // Catches a player who is already inside when the portal unlocks
    void OnTriggerStay(Collider other)
    {
        if (!unlocked || !IsPlayer(other)) return;
        Teleport();
    }

    void Teleport()
    {
        var cc = playerRoot.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        playerRoot.SetPositionAndRotation(destination.position, destination.rotation);
        if (cc != null) cc.enabled = true;
    }

    void ShowLocked()
    {
        if (lockedMessage == null) return;
        lockedMessage.SetActive(true);
        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        lockedMessage.SetActive(false);
    }
}