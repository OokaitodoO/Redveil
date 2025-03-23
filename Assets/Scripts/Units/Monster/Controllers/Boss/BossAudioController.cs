using System;
using UnityEngine;
using UnityEngine.Serialization;

public class BossAudioController : MonoBehaviour
{
    private enum Type
    {
        Walking,
        Main
    }

    [SerializeField] private Type myType;
    
    [FormerlySerializedAs("walking")]
    [Header("Models")] 
    [SerializeField] private AudioObject Database;

    private AudioController _audioController;
    
    private void Start()
    {
        _audioController = new AudioController(Database);
    }

    public void PlayWalking()
    {
        _audioController.Play3DSound(_audioController.RandomAudio(Database), transform.position, 0f, true);
    }

    public void PlayWithSoundName(string name)
    {
        _audioController.Play3DSound(Database.audioDict[name], transform.position);
    }
}
