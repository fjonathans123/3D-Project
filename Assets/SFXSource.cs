using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXSource : MonoBehaviour
{
    public AudioClip[] gameplayAudio;
    [SerializeField] private AudioSource asr;
    void Start()
    {
        asr = GetComponent<AudioSource>();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        asr.PlayOneShot(clip);
    }
}
