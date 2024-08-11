using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CameraAimController : MonoBehaviour
{
    [Header("Another camera")]
    public CameraTargetLockingController cameraTargetLockingController;
    public Animator cameraState;

    [Header("UI")] 
    public GameObject aimingPoint;
    
    [Header("Input")] 
    [SerializeField] 
    private InputActionReference aimingInput;

    [Header("Player")] 
    public PlayerController player;

    private CinemachineVirtualCamera _vCamera;
    private int _oldPriority;

    public bool IsAiming;

    private string _aimingStateName = "Aiming";
    
    // Start is called before the first frame update
    void Start()
    {
        _vCamera = GetComponent<CinemachineVirtualCamera>();
        aimingPoint.SetActive(false);
        
        _oldPriority = _vCamera.Priority;
    }

    // Update is called once per frame
    void Update()
    {
        if (!cameraTargetLockingController.isLocking)
        {
            if (player.moveState == PlayerMoveState.NorMove || player.moveState == PlayerMoveState.AimMove)
            {
                if (aimingInput.action.IsInProgress())
                {
                    IsAiming = true;
                    cameraState.SetBool(_aimingStateName, true);
                    aimingPoint.SetActive(true);
                    player.moveState = PlayerMoveState.AimMove;
                }
                else if(!aimingInput.action.IsInProgress())
                {
                    IsAiming = false;
                    cameraState.SetBool(_aimingStateName, false);
                    aimingPoint.SetActive(false);
                    player.moveState = PlayerMoveState.NorMove;
                }    
            }
            else
            {
                IsAiming = false;
                cameraState.SetBool(_aimingStateName, false);
                aimingPoint.SetActive(false);
            }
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
