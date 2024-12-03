using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WaveDanage : MonoBehaviour
{
    public BossSettingPreset presetData;
    [Range(1, 10)] 
    public float force;

    private bool _canDamage = true;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Is player tag");
            if (other.GetComponent<PlayerStats>())
            {
                Debug.Log($"Confirm player");
                var player = other.GetComponent<PlayerStats>();
                var playerctrl = other.GetComponent<PlayerMovementController>();
                /*if (playerctrl.IsAbleDamage && _canDamage)
                {
                    Debug.Log($"Player take damage");
                    player.TakeDamage(presetData.waveDamage);

                    var rb = other.GetComponent<Rigidbody>();
                    var anim = other.GetComponent<PlayerUpdateAnimation>();
                    var direction = player.transform.position - transform.position;
                    rb.AddForce(direction*force, ForceMode.Impulse);
                    anim.Knocking();
                    _canDamage = false;
                }*/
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
