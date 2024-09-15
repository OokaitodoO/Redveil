using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "AudioStorage",
    menuName = "MyScripts/AudioStorage")]
public class AudioObject : ScriptableObject
{
    public List<AudioData> AudioList;
    
    [Serializable]
    public class AudioData
    {
        public string _name;
        public AudioClip _audio;
    }
}
