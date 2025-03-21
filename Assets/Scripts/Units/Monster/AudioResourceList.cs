using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioResourceList", menuName = "Scriptable Objects/Monster/Audio Lists")]
public class AudioResourceList : ScriptableObject
{
    public List<AudioClip> audioClips = new List<AudioClip>();

    public AudioClip GetAudioClip(string name)
    {
        return audioClips.Find(clip => clip.name == name);
    }
}
