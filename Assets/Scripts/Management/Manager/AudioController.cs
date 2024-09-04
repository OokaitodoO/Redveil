using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;
    
    [SerializeField] private AudioObject audioStorage;
    [SerializeField] private AudioSource audioSource;

    public Dictionary<string, AudioClip> audioDict = new Dictionary<string, AudioClip>();


    private void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        //AddSounds to dictionary
        foreach (var data in audioStorage.AudioList)
        {
            audioDict.TryAdd(data._name, data._audio);
        }
        
        audioSource.clip = audioDict["Ost1"];
        audioSource.Play();
    }
    

}
