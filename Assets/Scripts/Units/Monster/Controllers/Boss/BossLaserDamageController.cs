using System;
using UnityEngine;

[RequireComponent(typeof(LaserEye))]
public class BossLaserDamageController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private MonsterAttackModel laserDamage;
    [SerializeField] private LayerMask playerLayer;
    
    private LaserEye _laserEye;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _laserEye = GetComponent<LaserEye>();
    }

    private void FixedUpdate()
    {
        if (!_laserEye.AbleDamage) return;

        var dir = _laserEye.GetFirstPos().position - _laserEye.GetBossEye().position;
        Ray ray = new Ray(_laserEye.GetBossEye().position, dir);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, playerLayer))
        {
            if (hit.transform.CompareTag("Player"))
            {
                var player = hit.transform.gameObject;
                if (player.TryGetComponent(out PlayerHealthController playerHealth) && playerHealth.GetCanDamage())
                {
                    playerHealth.TakeDamage(laserDamage.GetDamage());
                    if (player.TryGetComponent(out PlayerKnockController playerKnock))
                    {
                        playerKnock.IncreaseCount(3);
                    }
                }
            }
        }
    }
}
