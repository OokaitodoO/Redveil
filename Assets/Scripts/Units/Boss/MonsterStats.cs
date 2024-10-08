
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MonsterStats : MonoBehaviour, IApplyDamage, IStatusUI, IReset
{
    [Header("Setting")]
    [SerializeField] protected BossSettingPreset _stats;
    protected Transform _originTransform;

    [Header("Audio")] 
    public AudioObject audio;
    
    public BossSettingPreset Stats
    {
        get
        {
            return _stats;
        }
    }

    [Header("UI")] 
    [SerializeField] protected GameObject UI;
    [SerializeField] protected Image hpBar;
    
    protected float CurrentHealth;
    public bool IsAlive;
    
    
    // Start is called before the first frame update
    protected virtual void Start()
    {
        CurrentHealth = _stats.maxHealth;
        IsAlive = true;

        _originTransform = gameObject.transform;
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
        
        UpdateUI();
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
        Debug.Log($"Take : {damage} damages, HP : {CurrentHealth}");
    }

    public virtual void UpdateUI()
    {
        hpBar.fillAmount = CurrentHealth / _stats.maxHealth;
    }

    public virtual void CreateUI(Transform parent)
    {
        UI.transform.parent = parent;
        RectTransform rect = UI.GetComponent<RectTransform>();
        // rect.offsetMax = Vector2.zero;
        rect.offsetMax = new Vector2(1920f, 175f);
        rect.offsetMin = Vector2.zero;
        
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        
        rect.rotation = Quaternion.identity;
        rect.localScale = Vector3.one;
        
        rect.localPosition = new Vector3(0, -400f, 0f);
        // hpBar.transform.parent.position = new Vector3(0, 80, 0);
    }

    public virtual void Reset() { }
}
