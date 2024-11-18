using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "PlayerSettingPreset",
    menuName = "Scriptable Objects/Player/PlayerSettingPreset",
    order = 0)]
public class PlayerStatus : ScriptableObject
{
    [Header("Setting")]
    public readonly float MAXHEALTH;
    public readonly float MAXSTAMINA;
    public readonly float StaminaRegenRate = 0.5f;
    public readonly float swordAtkStaminaUsed = 10f;
    public readonly float axeAtkStaminaUsed = 20f;
    public readonly float runningStaminaUsed = 1.3f;
    public readonly float jumpStaminaUsed = 10f;
    public readonly float rollingStaminaUsed = 20f;
    
    public int healingPotion = 3;
    public bool IsAlive = true;

    [Header("Check collision layer")] 
    public LayerMask groundLayer;
    
    [Header("Combat stats")] 
    public readonly float swordLightAtkDamage = 10f;
    public readonly float axeLightAtkDamage = 35f;
    public readonly float shootingDamage = 20f;
    public readonly int MAXMAGAZINE = 3;
    
    
    //Methods
    
}
