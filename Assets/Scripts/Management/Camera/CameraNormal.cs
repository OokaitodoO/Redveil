using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraNormal : MonoBehaviour
{
    private CinemachinePanTilt _self;

    private void Start()
    {
        _self = GetComponent<CinemachinePanTilt>();
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            Debug.Log($"Recen cam");
            RecenterCamera();
        }
#endif
    }

    public void RecenterCamera()
    {
        StartCoroutine(nameof(ReCentering));
    }

    private IEnumerator ReCentering()
    {
        _self.TiltAxis.TriggerRecentering();
        _self.PanAxis.TriggerRecentering();
        yield return new WaitForSeconds(0.5f);
        _self.PanAxis.CancelRecentering();
        _self.TiltAxis.CancelRecentering();
    }
}
