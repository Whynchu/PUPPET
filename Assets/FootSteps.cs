using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootSteps : MonoBehaviour
{

   public AudioClip[] Steps;
    AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }
}
