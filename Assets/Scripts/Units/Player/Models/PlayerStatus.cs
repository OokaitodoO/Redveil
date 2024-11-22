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
    
    
    public int healingPotion = 3;
    public bool IsAlive = true;

    [Header("Check collision layer")] 
    public LayerMask groundLayer;
    
    
    
    
    //Methods
    
}
