using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class CameraTargetLockingController : MonoBehaviour
{
    public Transform dummy;
    [FormerlySerializedAs("player")] [SerializeField] private GameObject playerObj;
    [Header("Lock On")] 
    [SerializeField] private CinemachineVirtualCamera secCamera;
    [SerializeField] private float lockOnDistance = 20;
    [SerializeField] private float maximumLockOnDistance = 20;
    [SerializeField] private float minimumViewAngle = -50;
    [SerializeField] private float maximumViewAngle = 50;
    
    [Header("Input")]
    [SerializeField] private InputActionReference LockEnemy;

    [Header("UI Locate target")] 
    [SerializeField] private GameObject UIcanvas;
    [SerializeField] private SimpleLockOn targetLocator;

    private Transform originLookat;
    private GameObject[] enemiesSorted;
    private float[] enemiesDistance;
    private EnemyDataFormat[] sortEnemies;

    private GameObject lockingTarget;
    public Transform Target
    {
        get => lockingTarget.transform;
    }
    private PlayerController player;

    private void OnEnable()
    {
        UIcanvas.SetActive(false);
    }

    private void Awake()
    {
        if (playerObj == null)
        {
            playerObj = GameObject.FindWithTag("Player");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        originLookat = secCamera.LookAt;
        player = playerObj.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        Collider[] enemies = Physics.OverlapSphere(playerObj.transform.position, maximumLockOnDistance, LayerManage.instance.GetEnemyLayer());
        if (enemies != null)
        {
            sortEnemies = new EnemyDataFormat[enemies.Length];
            for (int i=0; i<enemies.Length; i++)
            {
                var index = new EnemyDataFormat(enemies[i].gameObject, playerObj);
                sortEnemies[i] = index;
            }
            Array.Sort(sortEnemies);
        }
        
        if (sortEnemies.Length != 0)
        {
            if (LockEnemy.action.triggered && !player.IsLocked)
            {
                LockOnTarget();
            }
            else if (LockEnemy.action.triggered && player.IsLocked)
            {
                ResetCam();
            }

            if (player.IsLocked)
            {
                //out of range
                if (Vector3.Distance(lockingTarget.transform.position, playerObj.transform.position) > maximumLockOnDistance)
                {
                    ResetCam();
                    lockingTarget = null;
                }
            }
        }
        
        //check target die
        // if (lockingTarget != null)
        // {
        //     if (!lockingTarget.transform.parent.GetComponent<MonsterStats>().IsAlive)
        //     {
        //         ResetCam();
        //     }    
        // }
    }

    public void LockOnTarget()
    {
        if (lockingTarget == null)
        {
            UIcanvas.SetActive(true);
            lockingTarget = sortEnemies[0].targetTransform.gameObject;
            targetLocator.target = lockingTarget.transform;
            secCamera.LookAt = lockingTarget.transform;
            player.IsLocked = true;
            player.TriggerCamState();
        }
        
    }
    
    private void ResetCam()
    {
        //reset cam when cancel lock on mode
        UIcanvas.SetActive(false);
        lockingTarget = null;
        targetLocator.target = null;
        secCamera.LookAt = originLookat;
        player.IsLocked = false;
        player.TriggerCamState();
    }
    
    
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(playerObj.transform.position, maximumLockOnDistance);
    }
    
    public class EnemyDataFormat : IComparable<EnemyDataFormat>
    {
        public float distance;
        public string name;
        public Transform targetTransform;
        
        public EnemyDataFormat(GameObject enemy, GameObject player)
        {
            distance = Vector3.Distance(enemy.transform.position, player.transform.position);
            name = enemy.name;
            foreach (Transform child in enemy.transform)
            {
                if (child.CompareTag("LockTarget"))
                {
                    targetTransform = child;
                    break;
                }
            }
        }
        public int CompareTo(EnemyDataFormat other)
        {
            return this.distance.CompareTo(other.distance);
        }
    }
}


