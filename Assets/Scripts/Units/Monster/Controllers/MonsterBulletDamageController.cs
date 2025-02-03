using System;
using UnityEngine;

public class MonsterBulletDamageController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private MonsterAttackModel model;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<IDamagable>();
            player.TakeDamage(model.GetDamage());
            Destroy(gameObject);
        }
    }
}
