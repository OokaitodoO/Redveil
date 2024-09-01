using System;
using System.Collections;
using UnityEngine;

public class BossPart : MonoBehaviour, IApplyDamage
{
    public Boss Boss { get; private set; }

    public enum PartState
    {
        Normal,
        Brake,
    }
    
    [SerializeField] 
    private float MAXHEALTH = 200f;
    [SerializeField]
    [Tooltip("Use for times damage just simple logic \nEx. get 10 damages, so crit damages equal 10 * 2 = 20 damages")] 
    private float CriticalScale = 2f;
    public PartState _state;
    public float CurrentHP { get; private set; }

    public SkinnedMeshRenderer[] partRenderers;
    [SerializeField]
    private Material[] partsOrginMat;
    public Material brokenPartMat;
    
    private void Start()
    {
        CurrentHP = MAXHEALTH;
        _state = PartState.Normal;

        Boss = (Boss)FindObjectOfType(typeof(Boss));
        
        //Store origin parts
        for (int i=0; i<partRenderers.Length; i++)
        {
            partsOrginMat[i] = partRenderers[i].material;
        }
    }
    
    private void Update()
    {
        //Transition
        switch (_state)
        {
            case PartState.Brake:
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
                    _state = PartState.Brake;
                }
                break;
        }
    }

    public IEnumerator Recovering()
    {
        yield return new WaitForSeconds(10f);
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
        switch (_state)
        {
            case PartState.Brake:
                //Crit damage sent damage to main boss's hp
                Boss.TakeDamage(damage * CriticalScale);
                break;
            case PartState.Normal:
                //normal damage sent damage to main boss's hp
                CurrentHP -= damage;
                Boss.TakeDamage(damage);
                break;
        }
    }
}