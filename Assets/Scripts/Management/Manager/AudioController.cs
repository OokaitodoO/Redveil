using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class AudioController : MonoBehaviour
{
    [SerializeField] private AudioObject audioStorage;
    [SerializeField] private AudioSource audioSource;

    private Dictionary<string, AudioClip> audioDict;


    private void AddSounds()
    {
        foreach (var data in audioStorage.AudioList)
        {
            audioDict.TryAdd(data._name, data._audio);
        }
    }
    
    void Start()
    {
        if (audioStorage.AudioList.Count > 0)
        {
            AddSounds();
        }
    }

    public void PlaySound(string soundName)
    {
        audioSource.clip = audioDict[soundName];
    }

}
