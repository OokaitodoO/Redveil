using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerNarration : MonoBehaviour, IObserver
{
    [SerializeField] private Observers _playerObserver;

    [Header("Camera")] 
    [SerializeField] private CinemachineVirtualCamera _aimCamera;
    [SerializeField] private CinemachineImpulseSource _impulseSource;
    [FormerlySerializedAs("canemraImpulseForce")] public float cameraImpulseForce;

    private void OnEnable()
    {
        _playerObserver.AddObserver(this);
    }

    private void OnDisable()
    {
        _playerObserver.RemoveObserver(this);
    }

    public void OnNotify(PlayerAction action)
    {
        switch (action)
        {
            case PlayerAction.Test:
                Debug.Log($"Hello from player narration.");
                break;
            case PlayerAction.Shooting:
                PlayerShooting();
                break;
            default:
                break;
        }
    }

    private void PlayerShooting()
    {
        //Custom shooting logic here
        //Player sound
        //Impulse force camera
        _impulseSource.GenerateImpulseWithForce(0.25f);
        //Show visual effect
    }
}
