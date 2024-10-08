using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAudio : MonoBehaviour
{
    [Header("Audio")]
    public AudioObject AudioData;
    public AudioSource source;
    public GameObject SFXPrefab;
    
    private Boss _boss;
    
    void Start()
    {
        AudioData.InitAudioDict();

        if (!_boss)
            if(gameObject.CompareTag("Boss"))
                _boss = GetComponent<Boss>();
        if (!source)
            source = gameObject.AddComponent<AudioSource>();
    }

    private void Update()
    {
        
    }

    public void NormalAttackAnimEvent(string audioName)
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, AudioData.audioDict[audioName]);
    }

    public void SpinAttackAnimEvent()
    {
        
    }

    public void StartDigAnimEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, AudioData.audioDict["DigStart"]);
    }

    public void DiggingAnimEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, AudioData.audioDict["Digging"]);
    }

    public void EndDigAnimEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, AudioData.audioDict["DigFinish"]);
    }
    
    
    
    
}
