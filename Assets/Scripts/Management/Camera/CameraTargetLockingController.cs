using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class CameraTargetLockingController : MonoBehaviour
{
    [FormerlySerializedAs("player")] 
    [SerializeField] 
    private GameObject playerObj;
    public bool isLocking;
    [HideInInspector] public UnityEvent triggerPlayerEvent;
   
    [Header("Lock On")] 
    [SerializeField] private CinemachineVirtualCamera secCamera;
    [SerializeField] private float lockOnDistance = 20;
    [SerializeField] private float maximumLockOnDistance = 20;
    [SerializeField] private float minimumViewAngle = -50;
    [SerializeField] private float maximumViewAngle = 50;
    
    [FormerlySerializedAs("LockEnemy")]
    [Header("Input")]
    [SerializeField] private InputActionReference InputLockEnemy;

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
        triggerPlayerEvent.AddListener(TriggerPlayerLockingTarget);
    }

    private void OnDisable()
    {
        triggerPlayerEvent.RemoveListener(TriggerPlayerLockingTarget);
    }

    private void Awake()
    {
        if (playerObj == null)
        {
            playerObj = GameObject.FindWithTag("Player");
        }
    }
    
    //++++Remind++++
    //Fix decision to get target (OverlapSphere -> Ray cast with fixed angle value)
    //Do change target while locking mechanic (move controller's right analog)
    //Check if target die cancel locking
    
    

    // Start is called before the first frame update
    void Start()
    {
        originLookat = secCamera.LookAt;
        player = playerObj.GetComponent<PlayerController>();
    }
    

    // Update is called once per frame
    void Update()
    {
        //Get enemies in overlap sphere shape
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
        
        //Check have enemy?
        if (sortEnemies.Length != 0)
        {
            if (InputLockEnemy.action.triggered && !isLocking)
            {
                LockOnTarget();
            }
            else if (InputLockEnemy.action.triggered && isLocking)
            {
                ResetCam();
            }

            if (isLocking)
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
            triggerPlayerEvent.Invoke();
            UIcanvas.SetActive(true);
            lockingTarget = sortEnemies[0].targetTransform.gameObject;
            targetLocator.target = lockingTarget.transform;
            secCamera.LookAt = lockingTarget.transform;
            isLocking = true;
            player.TriggerCamState();
        }
        
    }
    
    private void ResetCam()
    {
        //reset cam when cancel lock on mode
        triggerPlayerEvent.Invoke();
        UIcanvas.SetActive(false);
        lockingTarget = null;
        targetLocator.target = null;
        secCamera.LookAt = originLookat;
        isLocking = false;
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

    public void TriggerPlayerLockingTarget()
    {
        Debug.Log($"did event");
        if (!isLocking)
        {
            player.moveState = PlayerMoveState.FocusMove;
        }
        else if(isLocking)
        {
            player.moveState = PlayerMoveState.NorMove;
        }
    }
}


