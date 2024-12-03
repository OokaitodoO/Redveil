using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UI;

public class CameraAimController : MonoBehaviour
{
    /*[Header("Another camera")]
    public CameraTargetLockingController cameraTargetLockingController;
    public Animator cameraState;

    [Header("UI")] 
    public GameObject aimingPoint;
    
    [Header("Input")] 
    [SerializeField] 
    private InputActionReference aimingInput;

    [Header("Player")] 
    public PlayerController player;
    public MultiAimConstraint playerRig;
    private PlayerUpdateAnimation _playerAnimator;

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

        if (!_playerAnimator)
            _playerAnimator = player.gameObject.GetComponent<PlayerUpdateAnimation>();
    }

    // Update is called once per frame
    void Update()
    {
        aimingInput.action.started += context =>
        {
            if (context.interaction is SlowTapInteraction)
            {
                Debug.Log($"perform");
                var playerAudioController = player.gameObject.GetComponent<PlayerAudioControler>();
                playerAudioController.GunAim();
            }
        };

        if (Input.GetKeyDown(KeyCode.P))
        {
            var playerAudioController = player.gameObject.GetComponent<PlayerAudioControler>();
            playerAudioController.GunAim();
        }
        
        
        if (!cameraTargetLockingController.isLocking)
        {
            if (player.moveState == PlayerMoveState.NorMove || player.moveState == PlayerMoveState.AimMove)
            {
                if (player.IsAbleMove)
                {
                    if (aimingInput.action.IsInProgress())
                    {
                        IsAiming = true;
                        cameraState.SetBool(_aimingStateName, true);
                        aimingPoint.SetActive(true);
                        playerRig.weight = 1;
                        player.moveState = PlayerMoveState.AimMove;
                        _playerAnimator.HoldingGun();
                    }
                    else if(!aimingInput.action.IsInProgress())
                    {
                        IsAiming = false;
                        cameraState.SetBool(_aimingStateName, false);
                        aimingPoint.SetActive(false);
                        playerRig.weight = 0;
                        player.moveState = PlayerMoveState.NorMove;
                        _playerAnimator.CancelHoldGun();
                    }    
                }
                else
                {
                    IsAiming = false;
                    cameraState.SetBool(_aimingStateName, false);
                    aimingPoint.SetActive(false);
                    playerRig.weight = 0;
                    player.moveState = PlayerMoveState.NorMove;
                    _playerAnimator.CancelHoldGun();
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
    }*/

    [Header("Camera state controller")] 
    public Animator cameraState;

    [Header("HUD")] 
    public GameObject crossHair;

    private void Start()
    {
        if (crossHair.activeSelf)
        {
            crossHair.SetActive(false);
        }
    }

    public void Update()
    {
        crossHair.SetActive(cameraState.GetBool("aimGun"));
    }
}
