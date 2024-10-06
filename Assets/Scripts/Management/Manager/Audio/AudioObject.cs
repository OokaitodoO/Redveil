using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "AudioStorage",
    menuName = "MyScripts/AudioStorage")]
public class AudioObject : ScriptableObject
{
    public List<AudioData> AudioList;
    public AudioMixerGroup MixerGroup;
    public Dictionary<string, AudioClip> audioDict = new Dictionary<string, AudioClip>();

    // public AudioObject()
    // {
    //     Debug.Log($"from constructor");
    //     foreach (var data in AudioList)
    //     {
    //         audioDict.TryAdd(data._name, data._audio);
    //     }
    // }
    //
    // private void Awake()
    // {
    //     Debug.Log($"from audio object");
    //     foreach (var data in AudioList)
    //     {
    //         audioDict.TryAdd(data._name, data._audio);
    //     }
    // }

    [Serializable]
    public class AudioData
    {
        public string _name;
        public AudioClip _audio;
    }
}
