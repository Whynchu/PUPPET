using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class combatSounds : MonoBehaviour
{
    public AudioClip[] atkAudio;
    public AudioClip[] contactAudio;
    AudioSource source;
    public int SoundtoPlay;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }
    public void playSound()
    {
        if (SoundtoPlay != 0)
        {
            if (SoundtoPlay == 1)
            {
                source.clip = atkAudio[0];
                source.PlayOneShot(source.clip);
                source.Play();
            }

            if (SoundtoPlay == 2)
            {
                source.clip = atkAudio[1];
                source.PlayOneShot(source.clip);
                source.Play();
            }

            if (SoundtoPlay == 3)
            {
                source.clip = atkAudio[2];
                source.PlayOneShot(source.clip);
                source.Play();
            }
        }
        else
        {
            source.clip = null;
        }
    }
}
