using System;
using UnityEngine;
using UnityEngine.Events;

public class TriggerStartGame : MonoBehaviour
{
    [SerializeField] private UnityEvent OnTriggerCollision;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnTriggerCollision?.Invoke();
        }
    }
}
