using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

public class BossAudio : MonoBehaviour
{
    [Header("Audio")]
    public AudioObject AudioData;
    public AudioSource source;
    public GameObject SFXPrefab;
    private bool isSoundPlaying;
    
    
    private Boss _boss;
    private Animator _animator;
    
    void Start()
    {
        AudioData.InitAudioDict();

        if (!_boss)
            if(gameObject.CompareTag("Boss"))
                _boss = GetComponent<Boss>();
        if (!source)
            source = gameObject.AddComponent<AudioSource>();
        if (!_animator)
            _animator = GetComponent<Animator>();

    }

    private void Update()
    {
        if(isSoundPlaying) return;
        
        if (_animator.GetFloat("Phase1") == 4)
        {
            source.clip = AudioData.audioDict["SpinATK"];
            source.Play();
            isSoundPlaying = true;
            StartCoroutine(nameof(WaitEndSpin));
        }
    }

    private IEnumerator WaitEndSpin()
    {
        while (_animator.GetFloat("Phase1") == 4)
        {
            yield return null;
        }

        isSoundPlaying = false;
        source.Stop();
        source.clip = null;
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
