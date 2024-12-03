using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(PlayerMovementController))]
public class PlayerAudioControler : MonoBehaviour
{
    /*private PlayerController _player;

    private void Start()
    {
        _player = GetComponent<PlayerController>();
    }

    public void GunShot()
    {
        AudioManager.Instance.PlaySFX(_player.SFXPrefab, _player.transform.position, _player.audioData.audioDict["GunShot"]);
    }
    
    public void GunNoAmmo()
    {
        AudioManager.Instance.PlaySFX(_player.SFXPrefab, _player.transform.position, _player.audioData.audioDict["GunEmptyAmmo"]);
    }

    public void GetAmmo()
    {
        AudioManager.Instance.PlaySFX(_player.SFXPrefab, _player.transform.position, _player.audioData.audioDict["GunReloadFinished"]);
    }

    public void GunAim()
    {
        AudioManager.Instance.PlaySFX(_player.SFXPrefab, _player.transform.position, _player.audioData.audioDict["GunAim"]);
    }

    public void SetAudioOneTimeAnimEvent(string audioName)
    {
        var source = GetComponent<AudioSource>();
        source.clip = _player.audioData.audioDict[audioName];
        source.Play();
    }

    public void SetDefaultAudioAnimEvent()
    {
        var source = GetComponent<AudioSource>();
        source.clip = null;
        source.loop = false;
    }*/
}
