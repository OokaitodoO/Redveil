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
    // [SerializeField] private InputActionReference _moveCam;
    [SerializeField] private Transform player;
    [SerializeField] private CinemachineVirtualCamera _CV;
    // [SerializeField] private Transform mainCam;
    // Start is called before the first frame update
    [SerializeField] private bool nothing;
    // Update is called once per frame

    private Transform enemyTransform;
    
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
        enemyTransform = _CV.LookAt;
        Debug.Log($"Before recenter : {enemyTransform.name}");
        await Recentering();
        enemyTransform = _CV.LookAt;
        Debug.Log($"After recenter : {enemyTransform.name}");
    }

    public void UnRecentre()
    {
        _IsRecentering = false;
    }

    public async Task Recentering()
    {
        while (_IsRecentering)
        {
            if(CinemachineCore.Instance.IsLive(_CV))
            {
                Vector3 direction = enemyTransform.position - player.position;
                float angle = Mathf.Atan2( -direction.z,direction.x) * Mathf.Rad2Deg +90;
                _CMFreelook.m_XAxis.Value = angle;
            }
            await Task.Yield();
        }
    }



    public void Update()
    {
        
    }
}
