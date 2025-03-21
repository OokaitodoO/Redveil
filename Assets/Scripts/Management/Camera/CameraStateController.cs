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
    [SerializeField] private GameObject aimingUI;
    
    // Start is called before the first frame update
    void Start()
    {
        cameraState = GetComponent<Animator>();
        cameraDriveState = GetComponent<CinemachineStateDrivenCamera>();
        aimingUI.SetActive(false);
        cameraState.SetBool("aimGun", false);
    }

    public void ChangeState(string name, bool value)
    {
        cameraState.SetBool(name, value);
    }

    public void ResetCameraState()
    {
        aimingUI.SetActive(false);
        cameraState.SetBool("aimGun", false);
    }

    public bool GetState(string name)
    {
        return cameraState.GetBool(name);
    }
    
}
