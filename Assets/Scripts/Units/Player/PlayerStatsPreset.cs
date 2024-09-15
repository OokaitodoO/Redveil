using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "PlayerSettingPreset",
    menuName = "MyScripts/PlayerSettingPreset",
    order = 0)]
public class PlayerStatsPreset : ScriptableObject
{
    [Header("Setting")]
    public float MAXHEALTH;
    public float MAXSTAMINA;
    public float StaminaRegenRate = 0.5f;
    public float aimingWalkSpeed = 10f;
    public float swordAtkStaminaUsed = 10f;
    public float axeAtkStaminaUsed = 20f;
    public float walkingSpeed = 20f;
    public float runningSpeed = 35f;
    public float runningStaminaUsed = 1.3f;
    public float jumpingForce = 12f;
    public float jumpStaminaUsed = 10f;
    public float rollingForce = 10f;
    public float rollingStaminaUsed = 20f;
    public float turnSmoothTime = 0.25f;
    public int healingPotion = 3;
    public bool IsAlive = true;

    [Header("Check collision layer")] 
    public LayerMask groundLayer;
    
    [Header("Combat stats")] 
    public float swordLightAtkDamage = 10f;
    public float axeLightAtkDamage = 35f;
    public float shootingDamage = 20f;
    public int MAXMAGAZINE = 3;
    
    [Header("Input")] 
    public InputActionReference actionMoveControl;
    public InputActionReference actionRolling;
    public InputActionReference actionChangeWeapon;
    public InputActionReference actionLightAtk;
    public InputActionReference actionHeavyAtk;
    public InputActionReference actionHealing;
    public InputActionReference actionTapAndHold;
    public InputActionReference actionShoot;

}
