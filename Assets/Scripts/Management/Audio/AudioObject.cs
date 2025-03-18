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
    public List<AudioData> AudioList = new List<AudioData>();
    public AudioMixerGroup MixerGroup;
    public Dictionary<string, AudioClip> audioDict;
    
    private void OnEnable()
    {
        audioDict = new Dictionary<string, AudioClip>();
        foreach (var data in AudioList)
        {
            if (!audioDict.ContainsKey(data._name))
                audioDict.Add(data._name, data._audio);
        }
    }

    public AudioClip GetAudioClip(string key)
    {
        return audioDict.ContainsKey(key) ? audioDict[key] : null;
    }

    [Serializable]
    public class AudioData
    {
        public string _name;
        public AudioClip _audio;
    }
}
