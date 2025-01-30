using System;
using UnityEngine;

public class DashDistanceAbility : MonoBehaviour
{
    private PlayerMovementController _playerMovement;
    private PlayerAttackingController _playerAttacking;

    private float _percents;
    private void OnEnable()
    {
        _playerMovement = GetComponent<PlayerMovementController>();
        _playerAttacking = GetComponent<PlayerAttackingController>();
    }

    public float PowerUpDashing()
    {
        if (_playerAttacking.GetCurrentWeapon() == PlayerAttackingController.WeaponType.Axe)
        {
            return _playerMovement.movementModel.rollingForce * (_percents / 100);
        }
        else
        {
            return 0;
        }
    }
    
    public void SetPercents(float value)
    {
        _percents = value;
    }
}
