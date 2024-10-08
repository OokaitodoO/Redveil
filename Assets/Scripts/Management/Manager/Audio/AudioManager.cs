using System;
using System.Collections;
using System.Collections.Generic;
using OpenCover.Framework.Model;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private AudioObject audioStorage;
    // public Dictionary<string, AudioClip> audioDict = new Dictionary<string, AudioClip>();
    
    [SerializeField]private AudioSource _audioSource;

    private void OnEnable()
    {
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
            case "DemoScene":
                break;
            case "MainMenu":
                break;
            default:
                break;
        }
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
}
