using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraNormal : MonoBehaviour
{
    /*private CinemachineVirtualCamera _vCam;
    public PlayerController player;

    [Range(60, 100)] 
    public float runningFOV;
    [Range(1, 50)] 
    public float rateZoomFOV = 10;
    private float _normalFOV = 60;
    private float _currentFOV;
    
    private void Start()
    {
        if (!_vCam)
            _vCam = GetComponent<CinemachineVirtualCamera>();
        _currentFOV = _normalFOV;

        _normalFOV = _vCam.m_Lens.FieldOfView;
        
        if (!player)
        {
            player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        }
    }

    private void Update()
    {
        if (player.isRunning)
        {
            if (_currentFOV < runningFOV)
            {
                _currentFOV += Time.deltaTime * rateZoomFOV;
            }
            else
            {
                _currentFOV = runningFOV;
            }
        }
        else
        {
            if (_currentFOV > _normalFOV)
            {
                _currentFOV -= Time.deltaTime * rateZoomFOV;
            }
            else
            {
                _currentFOV = _normalFOV;
            }
        }

        _vCam.m_Lens.FieldOfView = _currentFOV;
    }*/
}
