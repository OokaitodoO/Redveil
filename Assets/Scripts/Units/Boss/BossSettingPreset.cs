using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossSettingPerset",
    menuName = "MyScripts/BossSettingPerset",
    order = 1)]
public class BossSettingPreset : ScriptableObject
{
    [Header("Setting")] 
    public float maxHealth;
    public LayerMask playerLayer;
    public int bossMaxSpeed = 6;
    public float normalAttackDamage = 20;
    public float jumpAttackDamage = 35;
}
