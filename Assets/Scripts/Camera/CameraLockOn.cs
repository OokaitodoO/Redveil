using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Cinemachine.Utility;
using UnityEngine;

public class CameraLockOn : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private GameObject camTarget;
    [SerializeField] private CinemachineVirtualCamera _VCam;
    public PlayerController player;

    private void Update()
    {
        if (player.IsLocked)
        {
            
        }
    }
}
