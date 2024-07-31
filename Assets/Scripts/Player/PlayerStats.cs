using System.Collections;
using System.Collections.Generic;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour, IApplyDamage
{
    [SerializeField]protected PlayerStatsPreset _stats;
    
    //Attributes
    protected float CurrentHealth;
    public float SetCurrentHealth
    {
        get
        {
            return CurrentHealth;
        }
        set
        {
            CurrentHealth = value;
        }
    }
    protected float CurrentStamina;
    protected bool IsAlive;
    
    //UI 
    [SerializeField] protected Image HpBar;
    [SerializeField] protected Image StaminaBar;
    // Start is called before the first frame update
    protected virtual void Start()
    {
        CurrentHealth = _stats.MAXHEALTH;
        CurrentStamina = _stats.MAXSTAMINA;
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
    protected virtual void Update()
    {
        if (CurrentHealth <= 0)
        {
            IsAlive = false;
        }
        else if(CurrentHealth > 0)
        {
            IsAlive = true;
        }

        if (gameObject.CompareTag("Player"))
        {
            if (CurrentStamina >= 100)
            {
                CurrentStamina = 100;
            }
            else if(CurrentStamina < 100)
            {
                CurrentStamina += _stats.StaminaRegenRate * Time.deltaTime;
            }    
        }

        UpdateUI();
    }
    
    public void Revive()
    {
        CurrentHealth = _stats.MAXHEALTH;
    }
    
    private void UpdateUI()
    {
        HpBar.fillAmount = CurrentHealth /  _stats.MAXHEALTH;
        StaminaBar.fillAmount = CurrentStamina /  _stats.MAXSTAMINA;
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
    }
}
