using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(CharacterStats))]
public class ApplyDamage : MonoBehaviour
{
    
    private CharacterStats _stats;
    private void Start()
    {
        _stats = GetComponent<CharacterStats>();
    }
    
    
    public void TakeDamage(float damage)
    {
        _stats.CurrentHealth -= damage;
        Debug.Log($"Take {damage} damage");
    }
}
