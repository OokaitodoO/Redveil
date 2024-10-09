using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "AudioData",
    menuName = "MyScripts/Audio/AudioData")]
public class AudioObject : ScriptableObject
{
    public List<AudioData> AudioList;
    public AudioMixerGroup MixerGroup;
    public Dictionary<string, AudioClip> audioDict = new Dictionary<string, AudioClip>();

    public void InitAudioDict()
    {
        foreach (var data in AudioList)
        {
            audioDict.TryAdd(data._name, data._audio);
        }
    }

    [Serializable]
    public class AudioData
    {
        public string _name;
        public AudioClip _audio;
    }
}
