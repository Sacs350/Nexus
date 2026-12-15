using UnityEngine;

public class PortalDebug : MonoBehaviour
{
    public Transform player;   // XR Origin
    float t;

    void Update()
    {
        t += Time.deltaTime;
        if (t < 1f) return;
        t = 0;

        var col = GetComponent<Collider>();
        if (col == null || player == null) { Debug.Log("PortalDebug: missing collider or player"); return; }

        Vector3 p = player.position + Vector3.up * 0.5f;
        Debug.Log(name + " | active=" + gameObject.activeInHierarchy +
                  " | trigger=" + col.isTrigger +
                  " | playerInside=" + col.bounds.Contains(p) +
                  " | distance=" + Vector3.Distance(col.bounds.center, player.position).ToString("F1"));
    }

    void OnTriggerEnter(Collider o) { Debug.Log(name + " TRIGGER touched by " + o.name); }
}
