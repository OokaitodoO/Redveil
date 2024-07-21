using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class ControlFollowCam : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveCam;
    [SerializeField] private Transform player;
    [SerializeField] private Transform mainCam;
    // Start is called before the first frame update
    [SerializeField] private bool nothing;
    // Update is called once per frame

    private CinemachineFreeLook _CMFreelook;
    private bool _IsRecentering;
    private void Start()
    {
        _IsRecentering = false;
        if (!_CMFreelook)
        {
            _CMFreelook = GetComponent<CinemachineFreeLook>();
        }
    }

    public async void Recentre()
    {
        _IsRecentering = true;
        await Recentering();
        Debug.Log($"Un recentering");
    }

    public void UnRecentre()
    {
        _IsRecentering = false;
    }

    public async Task Recentering()
    {
        while (_IsRecentering)
        {
            Vector3 playerWorldTransform = transform.TransformPoint(this.transform.position).normalized;
            float angle = Mathf.Atan2(playerWorldTransform.z, playerWorldTransform.x);
            _CMFreelook.m_XAxis.Value = angle;
        }
    }



    public void Update()
    {
        
    }
}
