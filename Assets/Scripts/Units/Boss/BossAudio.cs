using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BossAudio : MonoBehaviour
{
    [Header("Audio")]
    public AudioObject AudioData;
    public AudioObject WalkAudioData;
    public AudioSource source;
    public GameObject SFXPrefab;
    private bool isSoundPlaying;

    private List<AudioClip> _walkSfx = new List<AudioClip>();
    
    private BossLegacy _bossLegacy;
    private Animator _animator;

    private void OnEnable()
    {
        GameManager.OnGamePlayReset += ResetSource;
    }

    private void OnDisable()
    {
        GameManager.OnGamePlayReset -= ResetSource;
    }


    void Start()
    {
        AudioData.InitAudioDict();

        if (!_bossLegacy)
            if(gameObject.CompareTag("Boss"))
                _bossLegacy = GetComponent<BossLegacy>();
        if (!source)
            source = gameObject.AddComponent<AudioSource>();
        if (!_animator)
            _animator = GetComponent<Animator>();

        //initial walk sfx list
        foreach (var data in WalkAudioData.AudioList)
        {
            _walkSfx.Add(data._audio);
        }
        
    }

    private void Update()
    {
        // if(isSoundPlaying) return;

        if (_bossLegacy.IsAlive)
        {
            // if (_animator.GetFloat("Phase1") == 4)
            // {
            //     if (!source.isPlaying)
            //     {
            //         source.clip = AudioData.audioDict["SpinATK"];
            //         source.Play();
            //         isSoundPlaying = true;
            //         StartCoroutine(nameof(WaitEndSpin));
            //     }
            // }
            // else if (_animator.GetFloat("Phase1") == 2)
            // {
            //     if (!source.isPlaying)
            //     {
            //         source.clip = AudioData.audioDict["Laser"];
            //         source.loop = true;
            //         source.Play();
            //         isSoundPlaying = true;
            //         StartCoroutine(nameof(WaitEndLaser));
            //     }
            // }    
        }
        else
        {
            source.clip = AudioData.audioDict["Dead"];
        }
        
    }

    private void ResetSource()
    {
        source.loop = false;
        isSoundPlaying = false;
        source.Stop();
        source.clip = null;
    }

    private IEnumerator WaitEndSpin()
    {
        while (_animator.GetFloat("Phase1") == 4)
        {
            yield return null;
        }

        ResetSource();
    }
    private IEnumerator WaitEndLaser()
    {
        while (_animator.GetFloat("Phase1") == 2)
        {
            yield return null;
        }

        ResetSource();
    }

    private IEnumerator WaitSoundEnd()
    {
        while (source.isPlaying)
        {
            yield return null;
        }
        
        ResetSource();
    }
    
    public void PlayAudioOneTimeAnimEvent(string audioName)
    {
        source.clip = AudioData.audioDict[audioName];
        source.Play();
        StartCoroutine(nameof(WaitSoundEnd));
    }
    
    public void SetPlayLoopAudioAnimEvent(string audioName)
    {
        source.clip = AudioData.audioDict[audioName];
        source.loop = true;
        source.Play();
    }
    
    public void SetStopLoopAudioAnimEvent()
    {
        ResetSource();
    }

    /// <summary>
    /// Put it on animation event to instantiate object to play sound in 3D world space
    /// </summary>
    /// <param name="audioName"></param>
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

    public void WalkAnimEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, _walkSfx[Random.Range(0, _walkSfx.Count)]);
    }
    
    
}
