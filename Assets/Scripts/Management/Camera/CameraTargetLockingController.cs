using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class CameraTargetLockingController : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private PlayerInputModel inputModel;
    
    [Header("Settings")]
    [SerializeField] private LayerMask enemyLayer;        
    [SerializeField] private float detectionRadius = 10f;
    [SerializeField] private float fieldOfView = 60f;    
    [SerializeField] private Transform lockedTarget; 
    private Camera _playerCamera;         
    
    [Header("Camera")] 
    public CameraStateController cameraStateController;
    private CinemachineCamera _VCamera;

    [Header("UI")] 
    [SerializeField] private GameObject uiTarget;

    private void OnValidate()
    {
        _playerCamera = Camera.main;
        lockedTarget = null;
    }

    private void Start()
    {
        _playerCamera = Camera.main;
        _VCamera = GetComponent<CinemachineCamera>();
        uiTarget.SetActive(false);
    }

    void Update()
    {
        if (inputModel.actionLockTarget.action.WasPressedThisFrame())
        {
            if (lockedTarget == null)
            {
                FindTarget();
            }
            else
            {
                ResetLockTarget();
            }
        }

        if (lockedTarget != null)
        {
            uiTarget.transform.position = lockedTarget.position;
            var enemy = lockedTarget.GetComponent<MonsterHealthController>();
            if (!enemy.IsAlive())
            {
                ResetLockTarget();
            }
        }
    }

    private void ResetLockTarget()
    {
        lockedTarget = null;
        uiTarget.transform.position = Vector3.zero;
        uiTarget.SetActive(false);
        cameraStateController.ChangeState("lockTarget", false);
    }

    void FindTarget()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, detectionRadius, enemyLayer);
        List<Transform> validTargets = new List<Transform>();

        foreach (Collider enemy in enemies)
        {
            Transform enemyTransform = enemy.transform;
            Vector3 directionToEnemy = (enemyTransform.position - transform.position).normalized;

            float angle = Vector3.Angle(_playerCamera.transform.forward, directionToEnemy);
            if (angle < fieldOfView / 2)
            {
                var rc = Physics.Raycast(transform.position, directionToEnemy, out RaycastHit hit, detectionRadius, enemyLayer);
                if (rc)
                {
                    validTargets.Add(enemyTransform);
                }
            }
        }

        if (validTargets.Count > 0)
        {
            lockedTarget = validTargets.OrderBy(enemy => Vector3.Distance(transform.position, enemy.position)).First();
            _VCamera.LookAt = lockedTarget;
            cameraStateController.ChangeState("lockTarget", true);
            //uiTarget.SetActive(true);
            Debug.Log("Locked on: " + lockedTarget.name);
        }
    }

    void LockOnTarget()
    {
        Vector3 direction = (lockedTarget.position - _playerCamera.transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        _playerCamera.transform.rotation = Quaternion.Lerp(_playerCamera.transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    public GameObject GetLockingTarget()
    {
        return lockedTarget.gameObject;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Vector3 forward = _playerCamera.transform.forward * detectionRadius;
        Vector3 leftBoundary = Quaternion.Euler(0, -fieldOfView / 2, 0) * forward;
        Vector3 rightBoundary = Quaternion.Euler(0, fieldOfView / 2, 0) * forward;

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary);

        if (lockedTarget != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, lockedTarget.position);
        }
    }
}


