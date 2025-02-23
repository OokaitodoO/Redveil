using System;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.XR;

public class MonsterHealthController : MonoBehaviour, IDamagable
{
    [Header("Models")] [SerializeField] private MonsterHealthModel model;
    [Header("Views")] [SerializeField] private MonsterHealthView view;

    [Header("Individual")] 
    [SerializeField] private float currentHealth;
    [SerializeField, ContextMenuItem("Can damage", nameof(SetCanDamage))] private bool _canDamage; 

    private GameplayManager _gameplayManager;
    private DumbHealingMonster _dumbHeal;
    
    private void Awake()
    {
        _gameplayManager = GameObject.Find("GameplayManager").GetComponent<GameplayManager>();
        _canDamage = true;
    }

    private void Start()
    {
        currentHealth = model.GetMaxHealth();
        _gameplayManager.AddMonsterRemaining(1);

        _dumbHeal = GetComponent<DumbHealingMonster>();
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
        if (model.IsAlive(currentHealth) && _canDamage)
        {
            currentHealth -= damage;
            if (_dumbHeal)
            {
                _dumbHeal.StartHealing();
            }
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

    /// <summary>
    /// Use for set monster can take damage or not.
    /// </summary>
    /// <param name="value">Ture, can take damage. False, can not take damage</param>
    public void SetCanDamage(bool value)
    {
        _canDamage = value;
        Debug.Log("Can damage set");
    }

    public void SetCurrentHealth(float amount)
    {
        currentHealth = amount;
    }

    public MonsterHealthModel GetModel()
    {
        return model;
    }

    public bool IsAlive()
    {
        return model.IsAlive(currentHealth);
    }

    private bool GetCanDamage()
    {
        return _canDamage;
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }
}
