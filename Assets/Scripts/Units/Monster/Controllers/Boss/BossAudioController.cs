using System;
using UnityEngine;
using UnityEngine.Serialization;

public class BossAudioController : MonoBehaviour
{
    
    [FormerlySerializedAs("walking")]
    [Header("Models")] 
    [SerializeField] private AudioObject Database;
    [SerializeField] private AudioObject MainData;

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
        _audioController.Play3DSound(MainData.audioDict[name], transform.position);
    }
}
