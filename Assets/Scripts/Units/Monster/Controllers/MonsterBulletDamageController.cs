using System;
using UnityEngine;

public class MonsterBulletDamageController : MonoBehaviour
{
    [Header("Monster type")] 
    [SerializeField] private MonsterType type = MonsterType.MiniMage;
    
    [Header("Models")] 
    [SerializeField] private MonsterAttackModel model;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<PlayerHealthController>();
            if (player.GetCanDamage() && player.isActiveAndEnabled)
            {
                var damageAble = other.GetComponent<IDamagable>();
                damageAble.TakeDamage(model.GetDamage());
                if (other.TryGetComponent(out PlayerKnockController playerKnock))
                {
                    MonsterMeleeAttackController.CheckTypeToKnockPlayer(type, playerKnock);
                }
                Destroy(gameObject);    
            }
        }
    }
}
