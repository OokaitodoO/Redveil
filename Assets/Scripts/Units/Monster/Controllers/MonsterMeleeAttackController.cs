using System;
using UnityEngine;

public class MonsterMeleeAttackController : MonoBehaviour
{
    [Header("Monster type")] 
    [SerializeField] private MonsterType type;
    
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
                    if (obj.TryGetComponent(out PlayerKnockController playerKnock) && player.GetCanDamage())
                    {
                        CheckTypeToKnockPlayer(type, playerKnock);
                    }
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPoint.position, radius);
    }

    public static void CheckTypeToKnockPlayer(MonsterType type, PlayerKnockController playerKnock)
    {
        switch (type)
        {
            case MonsterType.MiniNormal:
                playerKnock.IncreaseCount(1);
                break;
            case MonsterType.MiniTank:
                playerKnock.IncreaseCount(2);
                break;
            case MonsterType.MidTank:
                playerKnock.IncreaseCount(3);
                break;
            case MonsterType.MidAssassin:
                playerKnock.IncreaseCount(1);
                break;
            case MonsterType.BossGolem:
                playerKnock.IncreaseCount(3);
                break;
        }
    }
}
