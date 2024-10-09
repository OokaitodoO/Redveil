using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineVirtualCamera))]
public class CameraShakeController : MonoBehaviour
{
    [SerializeField]private CinemachineVirtualCamera _vCam;
    [SerializeField]private CinemachineBasicMultiChannelPerlin _noise;

    private void Awake()
    {
        if (!_vCam)
            _vCam = GetComponent<CinemachineVirtualCamera>();
        if (!_noise)
            _noise = _vCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        
        ResetIntensity();
    }

    private void OnEnable()
    {
        PlayerController.OnSwordAttack += ShakeCameraSwordATK;
        PlayerController.OnAxeAttack += ShakeCameraAxeATK;
    }

    private void OnDisable()
    {
        PlayerController.OnSwordAttack -= ShakeCameraSwordATK;
        PlayerController.OnAxeAttack -= ShakeCameraAxeATK;
    }

    public void ShakeCamera(float intensity, float shakeTime)
    {
        _noise.m_AmplitudeGain = intensity;
        StartCoroutine(WaitTime(shakeTime));
    }

    public void ShakeCameraSwordATK()
    {
        _noise.m_AmplitudeGain = 2;
        StartCoroutine(WaitTime(0.25f));
    }

    public void ShakeCameraAxeATK()
    {
        _noise.m_AmplitudeGain = 5;
        _noise.m_FrequencyGain = 1;
        StartCoroutine(WaitTime(0.25f));
    }
    
    IEnumerator WaitTime(float shakeTime)
    {
        yield return new WaitForSeconds(shakeTime);
        ResetIntensity();
    }

    private void ResetIntensity()
    {
        _noise.m_AmplitudeGain = 0;
        _noise.m_FrequencyGain = 1;
    }
}
