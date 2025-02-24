using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class AudioManager : Singleton<AudioManager>
{
    [Header("Models")]
    [SerializeField] private AudioObject audioStorage;
    [SerializeField] private AudioSetting setting;
    // public Dictionary<string, AudioClip> audioDict = new Dictionary<string, AudioClip>();
    
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioMixer mixer;

    private void OnEnable()
    {
        audioStorage.InitAudioDict();
        SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneManagerOnsceneLoaded;
    }

    private void SceneManagerOnsceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //change the BGM 
        switch (scene.name)
        {
            case "Gameplay":
                _audioSource.clip = audioStorage.audioDict["BGM2"];
                _audioSource.Play();
                break;
            case "DemoScene":
                _audioSource.clip = audioStorage.audioDict["BGM2"];
                _audioSource.Play();
                break;
            case "MainMenu":
                _audioSource.clip = audioStorage.audioDict["BGM1"];
                _audioSource.Play();
                break;
            default:
                break;
        }

        // if (!_audioSource.isPlaying)
        // {
        //     _audioSource.clip = audioStorage.audioDict["BGM1"];
        //     _audioSource.Play();
        // }
    }
    
    
    void Start()
    {
        //AddSounds to dictionary
        // foreach (var data in audioStorage.AudioList)
        // {
        //     audioDict.TryAdd(data._name, data._audio);
        // }
        

        if (!_audioSource) 
            _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.Play();

        mixer.SetFloat("Master", setting.GetMasterVolume());
        mixer.SetFloat("SFX", setting.GetSFXVolume());
        mixer.SetFloat("BGM", setting.GetBGMVolume());

    }

    /// <summary>
    /// Set audio source to play audio clip. You must add audio source in game object then put it on the parameter.
    /// </summary>
    /// <param name="audioSource"></param>
    /// <param name="audio"></param>
    // [Tooltip("Set audio source to play audio clip. You must add audio source in game object then put it on the parameter.")]
    public void PlaySFX(AudioSource audioSource, AudioClip audio)
    {
        audioSource.clip = audio;
        audioSource.loop = false;
        audioSource.Play();
    }
    
    /// <summary>
    /// Spawn audio game object on world space (3D). You must add audio source in game object then put it on the parameter. This transform means position for spawn object
    /// </summary>
    /// <param name="audioPrefab"></param>
    /// <param name="position"></param>
    /// <param name="audio"></param>
    // [Tooltip("Spawn audio game object on world space (3D). You must add audio source in game object then put it on the parameter. This transform means position for spawn object")]
    public void PlaySFX(GameObject audioPrefab, Vector3 position, AudioClip audio)
    {
        var go = Instantiate(audioPrefab, position, Quaternion.identity);
        var source = go.GetComponent<AudioSource>();
        source.clip = audio;
        source.Play();
    }

    public void ButtonPressed(GameObject button)
    {
        var source = button.GetComponent<AudioSource>();
        source.clip = audioStorage.audioDict["Interaction_Enter"];
        source.Play();
    }
}
