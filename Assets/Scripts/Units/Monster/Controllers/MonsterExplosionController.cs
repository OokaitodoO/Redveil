using System;
using UnityEngine;

public class MonsterExplosionController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private MonsterAttackModel model;

    [Header("Force")] 
    [SerializeField] private float impulseForce;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //Get player game object
            var player = other.gameObject;
            //Get player damage able to take damage
            var playerDamageable = player.GetComponent<PlayerHealthController>();
            if (playerDamageable.isActiveAndEnabled)
            {
                if (playerDamageable.GetCanDamage())
                {
                    //Damage player
                    playerDamageable.TakeDamage(model.GetDamage());
                    //Knock back player
                    playerDamageable.TriggerKnocking();
                    //Get player Rigidbody 
                    var playerRb = player.GetComponent<Rigidbody>();
                    playerRb.linearVelocity = Vector3.zero;
                    //Find direction to push player back from center of wave attack
                    var direction = player.transform.position - transform.position;
                    //Add force to push player
                    playerRb.AddForce(direction * impulseForce, ForceMode.Impulse);
                }
            }
            
        }
    }
}
