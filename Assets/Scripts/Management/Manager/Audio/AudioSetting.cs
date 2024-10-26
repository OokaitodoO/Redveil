using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.PlayerLoop;

[CreateAssetMenu(fileName = "AudioSettingData",
    menuName = "MyScripts/Audio/SettingData")]
public class AudioSetting : ScriptableObject
{
    public AudioMixer mixer;

    [Range(-20, 20)]
    public float masterVolume = 0;
    [Range(-20, 20)]
    public float bgmVolume = 0;
    [Range(-20, 20)]
    public float sfxVolume = 0;
    
    public void SetMasterVolume(float volume)
    {
        masterVolume = volume;
        mixer.SetFloat("Master", masterVolume);
    }

    public float GetMasterVolume()
    {
        return masterVolume;
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = volume;
        mixer.SetFloat("BGM", bgmVolume);
    }

    public float GetBGMVolume()
    {
        return bgmVolume;
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
        mixer.SetFloat("SFX", sfxVolume);
    }

    public float GetSFXVolume()
    {
        return sfxVolume;
    }
}
