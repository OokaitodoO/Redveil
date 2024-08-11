using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerNarration : MonoBehaviour, IObserver
{
    [SerializeField] private Observers _playerObserver;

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
    }
}
