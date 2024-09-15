using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PlayerStats : Observers, IApplyDamage, IStatusUI, IReset
{
    [SerializeField] protected PlayerStatsPreset _stats;

    public PlayerStatsPreset stats
    {
        get
        {
            return _stats;
        }
    }
    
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
    [SerializeField]protected int healingPotion;
    protected float CurrentStamina;
    protected bool isAlive;

    public bool IsAlive
    {
        get
        {
            return isAlive;
        }
    }
    protected bool ableTakeDamage;

    private Transform _originTransform;
    
    //Weapon
    [SerializeField] protected PlayerWeapons currentWeapon;

    public int CurrentMagazine
    {
        get;
        protected set;
    }

    public PlayerWeapons CurrentWeapon
    {
        get
        {
            return currentWeapon;
        }
    }
    [Header("Player state")] public PlayerMoveState moveState;

    [HideInInspector]
    public PlayerWeapons Weapon
    {
        get
        {
            return currentWeapon;
        }
    } 
    
    //UI 
    [SerializeField] protected GameObject UI;
    [SerializeField] protected Image HpBar;
    [SerializeField] protected Image StaminaBar;
    // Start is called before the first frame update
    protected virtual void Start()
    {
        CurrentHealth = _stats.MAXHEALTH;
        CurrentStamina = _stats.MAXSTAMINA;
        isAlive = true;
        healingPotion = _stats.healingPotion;
        currentWeapon = PlayerWeapons.Sword;
        CurrentMagazine = _stats.MAXMAGAZINE;
        ableTakeDamage = true;

        _originTransform = this.transform;
        
        //Create UI
        CreateUI(GameObject.Find("HUD").transform);
        
        //check missing ref ui
        // if (!gameObject.CompareTag("Player"))
        // {
        //     if (HpBar == null)
        //     {
        //         return;
        //     }
        //     if (StaminaBar == null)
        //     {
        //         return;
        //     }
        // }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (CurrentHealth <= 0)
        {
            isAlive = false;
            //Death count
            GameManager.Instance.deathCount++;
            //Reset player here
        }
        else if(CurrentHealth > 0)
        {
            isAlive = true;
            if (CurrentHealth >= _stats.MAXHEALTH)
            {
                CurrentHealth = _stats.MAXHEALTH;
            }
        }

        if (CurrentStamina >= 100)
        {
            CurrentStamina = 100;
        }
        else if(CurrentStamina < 100)
        {
            CurrentStamina += _stats.StaminaRegenRate * Time.deltaTime;
        }  

        // UpdateUI();
        UpdateUI();
    }
    
    public void Revive()
    {
        CurrentHealth = _stats.MAXHEALTH;
    }
    
    // private void UpdateUI()
    // {
    //     HpBar.fillAmount = CurrentHealth /  _stats.MAXHEALTH;
    //     StaminaBar.fillAmount = CurrentStamina /  _stats.MAXSTAMINA;
    // }

    public void TakeDamage(float damage)
    {
        if(ableTakeDamage)
            CurrentHealth -= damage;
    }

    public void UpdateUI()
    {
        HpBar.fillAmount = CurrentHealth / _stats.MAXHEALTH;
        StaminaBar.fillAmount = CurrentStamina / _stats.MAXSTAMINA;
    }

    public void CreateUI(Transform parent)
    {
        UI.transform.parent = parent;
        RectTransform rect = UI.GetComponent<RectTransform>();
        rect.offsetMax = Vector2.zero;
        rect.offsetMin = Vector2.zero;
    }

    public void Reset()
    {
        //Reset transform
        transform.position = _originTransform.position;
        transform.rotation = _originTransform.rotation;

        //Reset status
        CurrentHealth = _stats.MAXHEALTH;
        CurrentStamina = _stats.MAXSTAMINA;
        healingPotion = _stats.healingPotion;
        CurrentMagazine = _stats.MAXMAGAZINE;
        
        //Reset state
        moveState = PlayerMoveState.NorMove;
    }
}
