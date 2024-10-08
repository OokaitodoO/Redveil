using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerFallCheck : MonoBehaviour
{
   private void Start()
   {
      var rb = GetComponent<Rigidbody>();
      if (rb)
         rb.isKinematic = true;
   }

   private void OnTriggerEnter(Collider other)
   {
      if (other.gameObject.CompareTag("Player"))
      {
         Debug.Log($"Hit with player");
         if (other.gameObject.TryGetComponent(out PlayerController player))
         {
            GameManager.OnPlayerRespawn?.Invoke();
            //player.Respawn();
         }
      }
   }

   private void OnCollisionEnter(Collision other)
   {
      if (other.gameObject.CompareTag("Player"))
      {
         Debug.Log($"Hit with player");
         if (other.gameObject.TryGetComponent(out PlayerController player))
         {
            GameManager.OnPlayerRespawn?.Invoke();
            //player.Respawn();
         }
      }
   }
}
