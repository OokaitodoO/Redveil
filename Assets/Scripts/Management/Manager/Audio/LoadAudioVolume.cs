using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadAudioVolume : MonoBehaviour
{
    public AudioSetting audioSettingData;
    
    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    private void OnEnable()
    {
        masterSlider.value = audioSettingData.GetMasterVolume();
        bgmSlider.value = audioSettingData.GetBGMVolume();
        sfxSlider.value = audioSettingData.GetSFXVolume();
    }

    private void Start()
    {
        masterSlider.value = audioSettingData.GetMasterVolume();
        bgmSlider.value = audioSettingData.GetBGMVolume();
        sfxSlider.value = audioSettingData.GetSFXVolume();
    }
}
