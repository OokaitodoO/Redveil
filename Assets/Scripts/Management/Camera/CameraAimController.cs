using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraAimController : MonoBehaviour
{
    [Header("Input")] 
    [SerializeField] 
    private InputActionReference aimingInput;

    private CinemachineVirtualCamera _vCamera;
    private int _oldPriority;

    public bool IsAiming;
    // Start is called before the first frame update
    void Start()
    {
        _vCamera = GetComponent<CinemachineVirtualCamera>();
        _oldPriority = _vCamera.Priority;
    }

    // Update is called once per frame
    void Update()
    {
        if (aimingInput.action.IsInProgress())
        {
            IsAiming = true;
        }
        else if(aimingInput.action.WasReleasedThisFrame())
        {
            _vCamera.Priority = _oldPriority;
            IsAiming = false;
        }
    }

    public void ForceCancelAiming()
    {
        _vCamera.Priority = _oldPriority;
        IsAiming = false;
    }

    public void BackToAiming()
    {
        _vCamera.Priority = 15;
        IsAiming = true;
    }
}
