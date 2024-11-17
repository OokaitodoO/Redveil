using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraStateController : MonoBehaviour
{
    private Animator cameraState;
    private CinemachineStateDrivenCamera cameraDriveState;
    
    [Header("Input")]
    [SerializeField] private InputActionReference aimingButton;
    [SerializeField] private GameObject aimingUI;

    private string aimingState = "Aiming";
    // Start is called before the first frame update
    void Start()
    {
        cameraState = GetComponent<Animator>();
        cameraDriveState = GetComponent<CinemachineStateDrivenCamera>();
        aimingUI.SetActive(false);
        cameraState.SetBool(aimingState, false);
    }

    // Update is called once per frame
    void Update()
    {
        // if (aimingButton.action.inProgress)
        // {
        //     cameraState.SetBool(aimingState, true);
        //     aimingUI.SetActive(true);
        // }
        // else
        // {
        //     cameraState.SetBool(aimingState, false);
        //     aimingUI.SetActive(false);
        // }
    }
}
