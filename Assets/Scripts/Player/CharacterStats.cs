using System.Collections;
using System.Collections.Generic;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(ApplyDamage))]

public class CharacterStats : MonoBehaviour
{
    private ApplyDamage _applyDamage;
    [Header("Attributes")]
    [SerializeField] private float MAXHEALTH;
    [SerializeField] private float _currentHealth;
    [SerializeField] private float MAXSTAMINA;
    [FormerlySerializedAs("_stamina")] [SerializeField] private float _currentStamina;
    [SerializeField] private float StaminaRegenRate = 0.5f;

    [Header("UI Control")] 
    public Image HpBar;
    public Image StaminaBar;
    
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

    public float CurrentStamina
    {
        get
        {
            return _currentStamina;
        }
        set
        {
            _currentStamina = value;
        }
    }
    
    public void Revive()
    {
        CurrentHealth = MaxHealth;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        _applyDamage = GetComponent<ApplyDamage>();
        
        _currentHealth = MAXHEALTH;
        _currentStamina = MAXSTAMINA;
        IsAlive = true;
        
        
        //check missing ref ui
        if (!gameObject.CompareTag("Player"))
        {
            if (HpBar == null)
            {
                return;
            }
            if (StaminaBar == null)
            {
                return;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_currentHealth <= 0)
        {
            IsAlive = false;
        }
        else if(_currentHealth > 0)
        {
            IsAlive = true;
        }

        if (gameObject.CompareTag("Player"))
        {
            if (_currentStamina >= 100)
            {
                _currentStamina = 100;
            }
            else if(_currentStamina < 100)
            {
                _currentStamina += StaminaRegenRate * Time.deltaTime;
            }    
        }

        if (gameObject.CompareTag("Player"))
        {
            UpdatePlayerUI();
        }
        else if (gameObject.CompareTag("Boss"))
        {
            UpdateBossUI();
        }
    }

    private void UpdatePlayerUI()
    {
        HpBar.fillAmount = _currentHealth / MaxHealth;
        StaminaBar.fillAmount = _currentStamina / MaxHealth;
    }

    private void UpdateBossUI()
    {
        HpBar.fillAmount = _currentHealth / MaxHealth;
    }
}
