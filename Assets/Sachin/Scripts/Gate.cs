using UnityEngine;
using System.Collections;

public class Gate : MonoBehaviour
{
    public ParticleSystem idleEffect;
    public ParticleSystem openBurst;
    public SoundCue openSound;
    public float burstDelay = 1.5f;   // wait so the burst can be seen
    public float shrinkTime = 1f;

    bool opened;

    public void Open()
    {
        if (opened) return;
        opened = true;
        Debug.Log(name + " opened");
        StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        if (idleEffect) idleEffect.Stop();
        if (openBurst) openBurst.Play();
        if (openSound) openSound.Play();

        var col = GetComponent<Collider>();
        if (col) col.enabled = false;            // player can walk through now

        yield return new WaitForSeconds(burstDelay);

        // hide only the cube, so the particles are never scaled down
        var rend = GetComponent<MeshRenderer>();
        if (rend) rend.enabled = false;
    }
}