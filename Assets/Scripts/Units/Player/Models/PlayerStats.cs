using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PlayerStats : Observers, IApplyDamage, IStatusUI, IReset
{
    [SerializeField] protected PlayerStatus _stats;

    public PlayerStatus stats
    {
        get
        {
            return _stats;
        }
    }
    
    //Attributes
    protected float CurrentHealth;
    public float Health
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
    public int Potion
    {
        get { return healingPotion; }
    }
    protected float CurrentStamina;
    public float Stamina
    {
        get { return CurrentStamina; }
    }
    protected bool isAlive;

    public bool IsAlive
    {
        get
        {
            return isAlive;
        }
    }
    protected bool ableTakeDamage;
    private bool _isResetting;
    
    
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
    [Header("UI")]
    [SerializeField] protected GameObject UI;
    /*public TextMeshProUGUI name;
    [SerializeField] protected Image HpBar;
    [SerializeField] protected Image StaminaBar;*/


    protected CameraShakeController CameraShaker;
    [Header("Camera Shaker")] 
    [Range(1, 10)]
    public float intensity;
    [Range(0, 1)] 
    public float shakingTime;


    protected virtual void Start()
    {
        //name.SetText(GameManager.Instance.playerName);
        
        CurrentHealth = _stats.MAXHEALTH;
        CurrentStamina = _stats.MAXSTAMINA;
        isAlive = true;
        healingPotion = _stats.healingPotion;
        currentWeapon = PlayerWeapons.Sword;
        // CurrentMagazine = _stats.MAXMAGAZINE;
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

    private void InvokerReset()
    {
        GameManager.Instance.ResetPlay();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (CurrentHealth <= 0)
        {
            isAlive = false;
            if (!_isResetting)
            {
                Invoke(nameof(InvokerReset), 2);
                var transition = GameObject.FindWithTag("Transition").GetComponent<Animator>();
                transition.SetTrigger("Start");
                _isResetting = true;
                Debug.Log($"Reset count");
            }
                
        }
        else if(CurrentHealth > 0)
        {
            isAlive = true;
            _isResetting = false;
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
    
    [Tooltip("Respawn player when falling off the map")]
    public void Respawn()
    {
        //Reset animation
        var animator = GetComponent<Animator>();
        animator.Play("isGrounded?");
        animator.SetBool("isKnock", false);
        
        //Reset physics
        var rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        
        //Reset position
        var resetTransform = GetComponent<Reset>();
        resetTransform.ResetStats();
    }
    
    // private void UpdateUI()
    // {
    //     HpBar.fillAmount = CurrentHealth /  _stats.MAXHEALTH;
    //     StaminaBar.fillAmount = CurrentStamina /  _stats.MAXSTAMINA;
    // }

    public virtual void TakeDamage(float damage)
    {
        if (ableTakeDamage)
        {
            CurrentHealth -= damage;
            // CameraShaker.ShakeCamera(intensity, shakingTime);
        }
    }

    public void UpdateUI()
    {
        /*HpBar.fillAmount = CurrentHealth / _stats.MAXHEALTH;
        StaminaBar.fillAmount = CurrentStamina / _stats.MAXSTAMINA;*/
    }

    public void CreateUI(Transform parent)
    {
        /*UI.transform.parent = parent;
        RectTransform rect = UI.GetComponent<RectTransform>();
        rect.offsetMax = new Vector2(1920f, 150f);
        rect.offsetMin = Vector2.zero;
        
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        
        rect.rotation = Quaternion.identity;
        rect.localScale = Vector3.one;
        
        rect.localPosition = new Vector3(150f, 380f, 0f);*/

        var ui = Instantiate(UI, parent);
    }

    public void Reset()
    {
        Debug.Log($"Player Reset!!");
        
        //Reset physics
        var rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        
        //Reset transform
        // transform.position = _originTransform.position;
        // transform.rotation = _originTransform.rotation;

        //Reset status
        CurrentHealth = _stats.MAXHEALTH;
        CurrentStamina = _stats.MAXSTAMINA;
        healingPotion = _stats.healingPotion;
        // CurrentMagazine = _stats.MAXMAGAZINE;
        
        //Reset state
        moveState = PlayerMoveState.NorMove;
        
        //Reset animation
        var animator = GetComponent<Animator>();
        animator.Play("isGrounded?");
        animator.SetBool("isKnock", false);
    }

    private void Kill()
    {
        CurrentHealth -= stats.MAXHEALTH;
    }

#if UNITY_EDITOR
    private void OnGUI()
    {
        GUI.BeginGroup(new Rect(new Vector2(0, 25), new Vector2(100, 100)));
        if (GUILayout.Button("Kill player"))
        {
            Invoke(nameof(Kill), 0);
        }
        GUI.EndGroup();

        if (GUI.Button(new Rect(new Vector2(0, 50), new Vector2(100, 100)), "TakeDanage"))
        {
            TakeDamage(0);
        }
    }
#endif

    
}
