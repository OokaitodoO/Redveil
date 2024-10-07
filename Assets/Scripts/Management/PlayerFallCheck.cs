using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFallCheck : MonoBehaviour
{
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
