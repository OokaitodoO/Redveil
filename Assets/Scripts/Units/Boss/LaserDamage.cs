using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class LaserDamage : MonoBehaviour
{
    public Boss boss;
    public LaserEye laser;

    [Range(0, 10)] 
    public float hitBoxSize;
    public LayerMask playerLayer;

    private bool _isDamaged;
    
    private void Start()
    {
        if (!boss)
            boss = FindObjectOfType<Boss>();
    }

    public void Update()
    {
        switch (boss._bossState)
        {
            case Boss.BossState.LaserEye:
                if (laser.LaserReady && laser.AbleDamage)
                {
                    Debug.Log($"In update laser");
                    DamageLaser(); 
                }
                break;
            default:
                break;
        }
    }

    private void DamageLaser()
    {
        if (!_isDamaged)
        {
            Debug.Log($"In Damage laser");
            //player take damage
            var hitBox = Physics.OverlapSphere(transform.position, hitBoxSize, playerLayer);
            foreach (var collider in hitBox)
            {
                if (collider.CompareTag("Player"))
                {
                    var playerObj = collider.gameObject;
                    if (playerObj.TryGetComponent(out PlayerMovementController player))
                    {
                        /*if (player.IsAbleDamage)
                        {
                            Debug.Log($"Player took damage");
                            player.TakeDamage(boss.Stats.laserDamage);
                            ForcePlayer(playerObj);
                            _isDamaged = true;
                            StartCoroutine(ResetDamage());    
                        }*/
                    }    
                }
            }

            Debug.Log($"Hitbox member : {hitBox.Length}");
        }
    }

    private void ForcePlayer(GameObject player)
    {
        var direction =  player.transform.position - transform.position;
        var rb = player.GetComponent<Rigidbody>();
        rb.AddForce(direction * 5, ForceMode.Impulse);
        /*if (player.TryGetComponent(out PlayerUpdateAnimation playerAnimation))
        {
            playerAnimation.Knocking();
        }*/
    }

    private IEnumerator ResetDamage()
    {
        yield return new WaitForSeconds(0.5f);
        _isDamaged = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, hitBoxSize);
    }
}
