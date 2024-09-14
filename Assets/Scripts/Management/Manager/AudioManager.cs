using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private AudioObject audioStorage;
    public Dictionary<string, AudioClip> audioDict;
    
    private AudioSource _audioSource;
    void Start()
    {
        //AddSounds to dictionary
        foreach (var data in audioStorage.AudioList)
        {
            audioDict.TryAdd(data._name, data._audio);
        }

        if (!_audioSource)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.clip = audioDict["Ost1"];
        }
    }
}
