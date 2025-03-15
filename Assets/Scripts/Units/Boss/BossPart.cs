using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class BossPart : MonoBehaviour, IApplyDamage, IReset
{
    public BossLegacy BossLegacy { get; private set; }

    public enum PartState
    {
        Normal,
        Broken,
    }

    public bool isHead = false;
    public bool isAbleBreak = true;
    [SerializeField] 
    private float _regenTime = 30f;
    [SerializeField] 
    private float MAXHEALTH = 200f;
    [SerializeField]
    [Tooltip("Use for times damage just simple logic \nEx. get 10 damages, so crit damages equal 10 * 2 = 20 damages")] 
    private float CriticalScale = 2f;
    public PartState _state;

    [SerializeField] private float _currentHP;
    //encapsulation
    public float CurrentHP
    {
        get { return _currentHP;}
        private set { _currentHP = value; }
    }

    public SkinnedMeshRenderer[] partRenderers;
    [SerializeField]
    private Material[] partsOrginMat;
    public Material brokenPartMat;
    
    private void Start()
    {
        CurrentHP = MAXHEALTH;
        _state = PartState.Normal;

        BossLegacy = (BossLegacy)FindObjectOfType(typeof(BossLegacy));
        
        //Store origin parts
        for (int i=0; i<partRenderers.Length; i++)
        {
            partsOrginMat[i] = partRenderers[i].material;
        }
    }
    
    private void Update()
    {
        if (isAbleBreak)
        {
            //Transition
            switch (_state)
            {
                case PartState.Broken:
                    break;
                case PartState.Normal:
                    if (CurrentHP <= 0)
                    {
                        CurrentHP = 0;
                        StartCoroutine(Recovering());
                        //set material to broken skin
                        foreach (var part in partRenderers)
                        {
                            part.material = brokenPartMat;
                        }
                        _state = PartState.Broken;
                    }
                    break;
            }    
        }
    }

    public IEnumerator Recovering()
    {
        yield return new WaitForSeconds(_regenTime);
        CurrentHP = MAXHEALTH;
        for (int i=0; i<partRenderers.Length; i++)
        {
            partRenderers[i].material = partsOrginMat[i];
        }
        _state = PartState.Normal;
    }

    public void Recovery()
    {
        CurrentHP = MAXHEALTH;
    }

    public void TakeDamage(float damage)
    {
        if (isAbleBreak)
        {
            switch (_state)
            {
                case PartState.Broken:
                    //Crit damage sent damage to main boss's hp
                    BossLegacy.TakeDamage(damage * CriticalScale);
                    break;
                case PartState.Normal:
                    //normal damage sent damage to main boss's hp
                    CurrentHP -= damage;
                    BossLegacy.TakeDamage(damage);
                    break;
            }    
        }
        else
        {
            BossLegacy.TakeDamage(damage);
        }
        
    }

    public void Reset()
    {
        _state = PartState.Normal;
        _currentHP = MAXHEALTH;
    }
}