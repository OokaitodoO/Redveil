using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class BossPart : MonoBehaviour, IDamagable
{
    private enum PartState
    {
        Normal,
        Broken
    }
    
    [Header("Models")] 
    [SerializeField] private MonsterHealthModel healthModel;
    [SerializeField] private MonsterHealthController mainController;
    private float _currentHealth;

    [Header("State")] 
    [SerializeField] private bool isHead = false;
    [SerializeField] private PartState myState = PartState.Normal;
    [SerializeField] private Material brokenMat;
    [SerializeField] private SkinnedMeshRenderer[] meshRenderer;
    [SerializeField] private Material[] originMat;

    [Header("Events")] 
    [SerializeField] [Tooltip("Times to add more damage when this part was broken.")] [Range(1.1f, 3)] private float additionalDamage = 1.5f;
    [SerializeField] private float timeToRecover = 20f;
    private TimerSO _timerRecovery;
    private bool _isRecovering;
    
    private void Start()
    {
        _currentHealth = healthModel.GetMaxHealth();
        myState = PartState.Normal;

        _timerRecovery = new TimerSO(timeToRecover);
        _timerRecovery.Register(Recovery);

        if (meshRenderer.Length > 0)
        {
            originMat = new Material[meshRenderer.Length];
            for (int i=0; i<meshRenderer.Length; i++)
            {
                originMat[i] = meshRenderer[i].sharedMaterial;
            }    
        }
        
    }

    private void FixedUpdate()
    {
        _timerRecovery.UpdateTimer(Time.deltaTime);
    }

    public void TakeDamage(float damage)
    {
        //Decrease part health
        if (!isHead)
        {
            float possible = _currentHealth - damage;
            if (possible <= 0 && !_isRecovering)
            {
                //Change part state to broken part.
                myState = PartState.Broken;
                //Start recovery
                _timerRecovery.StartTime();
                //Change part materials
                ChangeMaterials(PartState.Broken);
                _isRecovering = true;
            }
            else
            {
                _currentHealth = possible;
            }
        }
        
        //Decrease main health
        switch (myState)
        {
            case PartState.Normal:
                mainController.TakeDamage(damage);
                break;
            case PartState.Broken:
                mainController.TakeDamage(damage * additionalDamage);
                break;
        }
    }

    private void Recovery()
    {
        //Recovery health
        _currentHealth = healthModel.GetMaxHealth();
        //Change state back to normal
        myState = PartState.Normal;
        //Change part materials
        ChangeMaterials(PartState.Normal);
        //Back to default
        _isRecovering = false;
    }


    private void ChangeMaterials(PartState state)
    {
        switch (state)
        {
            case PartState.Normal:
                for (int i=0; i<meshRenderer.Length; i++)
                {
                    meshRenderer[i].material = originMat[i];
                }
                break;
            case PartState.Broken:
                for (int i=0; i<meshRenderer.Length; i++)
                {
                    meshRenderer[i].material = brokenMat;
                }
                break;
        }
        
    }
}