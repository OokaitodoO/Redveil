using System;
using UnityEngine;
using UnityEngine.XR;

public class MonsterHealthController : MonoBehaviour, IDamagable
{
    [Header("Models")] [SerializeField] private MonsterHealthModel model;
    [Header("Views")] [SerializeField] private MonsterHealthView view;

    [Header("Individual")] 
    [SerializeField] private float currentHealth;

    private void Start()
    {
        currentHealth = model.GetMaxHealth();
    }

    private void Update()
    {
        if (!model.IsAlive(currentHealth))
        {
            //
        }
    }

    public void TakeDamage(float damage)
    {
        if (model.IsAlive(currentHealth))
        {
            currentHealth -= damage;
        }
    }

    /// <summary>
    /// Use to get current health value.
    /// </summary>
    /// <returns>Current monster health</returns>
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}
