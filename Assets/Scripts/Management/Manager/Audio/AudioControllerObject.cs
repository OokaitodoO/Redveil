using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "AudioController",
    menuName = "MyScripts/Audio/Controller")]
public class AudioControllerObject : ScriptableObject
{
    public AudioObject audioData;
    
    public void ButtonPositivePressed(AudioSource source)
    {
        audioData.InitAudioDict();
        source.clip = audioData.audioDict["Interaction_Enter"];
        source.Play();
    }
    
    public void ButtonNegativePressed(AudioSource source)
    {
        audioData.InitAudioDict();
        source.clip = audioData.audioDict["Interaction_Back"];
        source.Play();
    }

    public void ButtonSelected()
    {
        
    }
}
