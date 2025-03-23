using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WaveDanage : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private MonsterAttackModel damageModel;
    
    public BossSettingPreset presetData;
    [Range(1, 10)] 
    public float force;

    private bool _canDamage = true;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Is player tag");
            if (other.TryGetComponent(out PlayerHealthController playerHealth))
            {
                if (playerHealth.GetCanDamage())
                {
                    playerHealth.TakeDamage(damageModel.GetDamage());
                    _canDamage = false;
                    if (other.TryGetComponent(out Animator playerAnimator))
                    {
                        Vector3 dir = other.transform.position - transform.position;
                        playerAnimator.SetTrigger("knockTrigger");
                        Rigidbody playerRb = other.GetComponent<Rigidbody>();
                        playerRb.AddForce(dir * force, ForceMode.Impulse);
                    }    
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _canDamage = true;
        }    
    }
}
