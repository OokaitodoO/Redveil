using System;
using UnityEngine;
using UnityEngine.Serialization;

public class MonsterTriggerEnterToDamage : MonoBehaviour
{
    [SerializeField] private MonsterDamageInTime monster;

    private float _damage;
    private void Start()
    {
        _damage = monster.GetModel().GetDamage();
        
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"name : {other.name}");
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Trigger player");
            if (other.TryGetComponent(out PlayerHealthController player))
            {
                player.TakeDamage(_damage);
                Debug.Log($"player take a damage");
            }
        }
    }
}
