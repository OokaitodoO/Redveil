using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ApplyDamage : MonoBehaviour
{
    [SerializeField] private float MAXHEALTH;
    [SerializeField] private float _currentHealth;
    public float CurrentHealth
    {
        get
        {
            return _currentHealth;
        }
        set
        {
            _currentHealth = value;
        }
    }

    public float MaxHealth
    {
        get => MAXHEALTH;
    }

    private bool _IsAlive;
    public bool IsAlive
    {
        get
        {
            return _IsAlive;
        }
        private set
        {
            _IsAlive = value;
        }
    }

    private void Awake()
    {
        _currentHealth = MAXHEALTH;
        IsAlive = true;
    }
    
    
    private void Update()
    {
        if (_currentHealth <= 0)
        {
            IsAlive = false;
        }
        else if(_currentHealth > 0)
        {
            IsAlive = true;
        }
    }
    
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        Debug.Log($"Take {damage} damage");
    }

    public void Revive()
    {
        _currentHealth = MAXHEALTH;
    }
}
