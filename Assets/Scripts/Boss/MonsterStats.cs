using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterStats : MonoBehaviour, IApplyDamage
{
    [Header("Setting")]
    [SerializeField] protected BossSettingPreset _stats;

    protected float CurrentHealth;
    protected bool IsAlive;
    
    // Start is called before the first frame update
    protected virtual void Start()
    {
        CurrentHealth = _stats.maxHealth;
        IsAlive = true;
    }

    protected virtual void Update()
    {
        if (CurrentHealth <= 0)
        {
            IsAlive = false;
        }
        else
        {
            IsAlive = true;
        }
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
        Debug.Log($"Take : {damage} damages, HP : {CurrentHealth}");
    }
}
