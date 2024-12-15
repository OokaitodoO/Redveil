using System;
using UnityEngine;

public class DoorToNextFloor : MonoBehaviour
{
    [SerializeField] private GameplayManager gameplayManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameplayManager.GoNextFloor(1f);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            
        }
    }
}
