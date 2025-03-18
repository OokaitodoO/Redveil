using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAudioObject : MonoBehaviour
{
    private AudioSource _audio;

    private void Start()
    {
        if (!_audio)
            _audio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!_audio.isPlaying)
        {
            Destroy(gameObject);
        }
    }
}
