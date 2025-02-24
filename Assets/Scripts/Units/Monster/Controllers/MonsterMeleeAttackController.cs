using System;
using UnityEngine;

public class MonsterMeleeAttackController : MonoBehaviour
{
    [Header("Model")]
    [SerializeField] private MonsterAttackModel model;

    [Header("Attack point")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float radius;
    [SerializeField] private LayerMask playerLayer;

    private void PerformAttack()
    {
        // Debug.Log($"Monster normal perform attack");
        var damageAble = Physics.OverlapSphere(attackPoint.position, radius, playerLayer);
        foreach (var obj in damageAble)
        {
            if (obj.CompareTag("Player"))
            {
                var player = obj.GetComponent<PlayerHealthController>();
                if (player.isActiveAndEnabled)
                {
                    player.TakeDamage(model.GetDamage());
                }
            }
        }

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPoint.position, radius);
    }
}
