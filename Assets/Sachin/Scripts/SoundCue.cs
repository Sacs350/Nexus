using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundCue : MonoBehaviour
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 1f;   // 3D sound: louder when you're close
    }

    public void Play()
    {
        if (clip) source.PlayOneShot(clip, volume);
    }
}
