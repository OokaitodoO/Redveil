using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioController
{
    private AudioObject _dataBase;
    private AudioMixerGroup _mixer;
    private MonoBehaviour _monoBehaviour;
    
    public AudioController(AudioObject db)
    {
        _dataBase = db;
        _mixer = db.MixerGroup;
    }

    /// <summary>
    /// Used to create the sound in 3D world space
    /// </summary>
    /// <param name="clip">Audio clip</param>
    /// <param name="position">potion in world space to create sound</param>
    /// <param name="time">Time to destroy object, if time = 0 will destroy object when end of sound</param>
    /// <param name="volume">Volume of audio (default at 1)</param>
    public void Play3DSound(AudioClip clip, Vector3 position, float time = 0, bool canDuplicate = false, float volume = 1f)
    {
        if (!clip) return;
        if(GameObject.Find(clip.name) && !canDuplicate) return;
        //Create new gameobject
        GameObject audio = new GameObject(clip.name);
        audio.transform.position = position;
        //Add Audio source Component & Setup
        AudioSource source = audio.AddComponent<AudioSource>();
        source.clip = clip;
        source.outputAudioMixerGroup = _mixer;
        source.volume = volume;
        source.spatialBlend = 1f; //Set to 3D sound
        source.rolloffMode = AudioRolloffMode.Linear;
        source.maxDistance = 50f;
        source.minDistance = 1f;

        source.Play();
        Debug.Log($"Audio object created");

        if (time != 0)
        {
            GameObject.Destroy(audio, time);
        }
        else
        {
            GameObject.Destroy(audio, clip.length);
        }
    }

    public AudioClip RandomAudio(AudioObject database)
    {
        return database.AudioList[Random.Range(0, database.AudioList.Count)]._audio;
    }
}
