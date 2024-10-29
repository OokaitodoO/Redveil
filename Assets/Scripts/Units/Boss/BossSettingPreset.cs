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
    [Header("Combat")]
    public float normalAttackDamage = 20;
    public float jumpAttackDamage = 35;
    public float spinAttackDamage = 30;
    public float rockDamage = 25;
    public float laserDamage = 25;
    public float waveDamage = 35;
}
