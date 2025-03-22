using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputMenu : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] private InputActionReference inputCancel;
    [SerializeField] private InputActionReference inputConfirm;
    
    [Header("Events")]
    [SerializeField] private UnityEvent onCancel;
    [SerializeField] private UnityEvent onConfirm;

    private void FixedUpdate()
    {
        if (inputCancel != null && inputCancel.action.IsPressed())
        {
            Debug.Log($"Negative pressed");
            onCancel?.Invoke();
        }
        else if (inputConfirm != null && inputConfirm.action.WasPressedThisFrame())
        {
            Debug.Log($"Positive pressed");
            onConfirm?.Invoke();
        }
    }
}
