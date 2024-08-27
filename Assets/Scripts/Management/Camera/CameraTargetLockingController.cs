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
   
    [FormerlySerializedAs("secCamera")]
    [Header("Lock On")] 
    [SerializeField] private CinemachineVirtualCamera CemeraTargetLocking;
    [SerializeField] private float rayCastRadius = 10f;
    [SerializeField] private float lockOnDistance = 20;
    [SerializeField] private float maximumLockOnDistance = 20;
    [SerializeField] private float minimumViewAngle = -50;
    [SerializeField] private float maximumViewAngle = 50;
    
    [FormerlySerializedAs("LockEnemy")]
    [Header("Input")]
    [SerializeField] private InputActionReference InputLockEnemy;
    [FormerlySerializedAs("InputLoock")] [SerializeField] private InputActionReference InputLook;
    private bool _changeTargetAble;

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

    // Start is called before the first frame update
    void Start()
    {
        originLookat = CemeraTargetLocking.LookAt;
        player = playerObj.GetComponent<PlayerController>();

        _changeTargetAble = true;
    }
    
    
    //++++Remind++++
    //Fix decision to get target (OverlapSphere -> Ray cast with fixed angle value)
    //Do change target while locking mechanic (move controller's right analog)
    //Check if target die cancel locking
    
    // Update is called once per frame
    void Update()
    {
        //+++Get enemies
        //Get enemies in overlap sphere shape (Overlaps)
        // Collider[] enemies = Physics.OverlapSphere(playerObj.transform.position, maximumLockOnDistance, LayerManage.instance.GetEnemyLayer());
        // if (enemies != null)
        // {
        //     sortEnemies = new EnemyDataFormat[enemies.Length];
        //     for (int i=0; i<enemies.Length; i++)
        //     {
        //         var index = new EnemyDataFormat(enemies[i].gameObject, playerObj);
        //         sortEnemies[i] = index;
        //     }
        //     Array.Sort(sortEnemies);
        // }
        
        
        //Check from ray cast
        RaycastHit[] hits;
        Ray ray = new Ray(Camera.main.transform.position + (Camera.main.transform.forward * rayCastRadius), Camera.main.transform.forward);
        hits = Physics.SphereCastAll(ray, rayCastRadius, maximumLockOnDistance, LayerManager.instance.GetEnemyLayer());

        Debug.Log($"Hits : {hits.Length}");
        
        
        if (InputLockEnemy.action.triggered && !isLocking && hits.Length > 0)
        {
            lockingTarget = GetTargetLocking(hits, ray);
            Debug.Log($"{GetTargetLocking(hits, ray).transform.GetChild(0)}");
            
            CemeraTargetLocking.LookAt = lockingTarget.transform.GetChild(0);
            targetLocator.target = lockingTarget.transform.GetChild(0);
            triggerPlayerEvent.Invoke();
            UIcanvas.SetActive(true);
            isLocking = true;
            player.TriggerCamState();
        }
        else if (InputLockEnemy.action.triggered && isLocking)
        {
            ResetCam();
        }
        
        //Changes target in ray cast
        if (hits.Length > 0 && isLocking)
        {
            // Vector3 direction = lockingTarget.transform.position - transform.position;
            // float angle = Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg;
            // Debug.DrawRay(transform.position, direction, Color.green);
            // Debug.Log($"angle : {Vector3.Angle(direction, transform.forward)}");
            
            Vector2 _lookDirection = InputLook.action.ReadValue<Vector2>();
            RaycastHit _ray;
            if (_lookDirection.x < 0 && _changeTargetAble) //left side
            {
                //Change to left target
                foreach (RaycastHit enemy in hits)
                {
                    //Same target
                    if (enemy.transform.gameObject != lockingTarget)
                    {
                        Vector3 _direction = enemy.transform.position - transform.position;
                        //Enemy left side
                        if (Vector3.SignedAngle(_direction, Vector3.up, player.transform.forward) < 0)
                        {
                            Debug.Log($"Left target : {enemy.transform.name}\nCurrent target : {lockingTarget.name}");
                            lockingTarget = enemy.transform.gameObject;
                            targetLocator.target = lockingTarget.transform.GetChild(0);
                            CemeraTargetLocking.LookAt = lockingTarget.transform.GetChild(0);

                            Debug.Log($"Changed left!!");
                            break;
                        }
                    }
                }
                
                //If doesn't have target just return
                _changeTargetAble = false;
            }
            else if(_lookDirection.x > 0 && _changeTargetAble)
            {
                //Change to right target
                foreach (RaycastHit enemy in hits)
                {
                    //Same target
                    if (enemy.transform.gameObject != lockingTarget)
                    {
                        Vector3 _direction = enemy.transform.position - player.transform.position;
                        //Enemy right side
                        if (Vector3.SignedAngle(_direction, Vector3.up, transform.forward) > 0)
                        {
                            Debug.Log($"Right target : {enemy.transform.name}\nCurrent target : {lockingTarget.name}");
                            lockingTarget = enemy.transform.gameObject;
                            targetLocator.target = lockingTarget.transform.GetChild(0);
                            CemeraTargetLocking.LookAt = lockingTarget.transform.GetChild(0);

                            Debug.Log($"Changed right!!");
                            break;
                        }
                    }
                }
                //If doesn't have target just return
                _changeTargetAble = false;
            }
            else if(_lookDirection == Vector2.zero && !_changeTargetAble)
            {
                _changeTargetAble = true;
            }
        }
        
        //Check have enemy?
        // if (sortEnemies.Length != 0)
        // {
        //     if (InputLockEnemy.action.triggered && !isLocking)
        //     {
        //         LockOnTarget();
        //     }
        //     else if (InputLockEnemy.action.triggered && isLocking)
        //     {
        //         ResetCam();
        //     }
        //
        //     if (isLocking)
        //     {
        //         //out of range
        //         if (Vector3.Distance(lockingTarget.transform.position, playerObj.transform.position) > maximumLockOnDistance)
        //         {
        //             ResetCam();
        //             lockingTarget = null;
        //         }
        //     }
        // }
        
        
        
        if (lockingTarget != null)
        {
            //check target die
            if (lockingTarget.TryGetComponent(out MonsterStats monsterStats))
            {
                if (!monsterStats.IsAlive)
                {
                    ResetCam();
                }
            }  
            else if (lockingTarget.TryGetComponent(out BossPart bossPart))
            {
                if (!bossPart.Boss.IsAlive)
                {
                    ResetCam();
                }
            }
            
            //Check out of range
            if (Vector3.Distance(player.transform.position, lockingTarget.transform.position) > maximumLockOnDistance)
            {
                ResetCam();
            }
        }
    }

    private GameObject FindNearestTarget(RaycastHit[] hits)
    {
        GameObject nearestEnemy = hits[0].transform.gameObject;
        foreach (RaycastHit enemy in hits)
        {
            if (Vector3.Distance(enemy.transform.position, player.transform.position) <
                Vector3.Distance(nearestEnemy.transform.position, player.transform.position))
            {
                nearestEnemy = enemy.transform.gameObject;
            }
        }
        return nearestEnemy;
    }
    
    private GameObject GetTargetLocking(RaycastHit[] hits, Ray ray)
    {
        //ray cast to enemies
        //get enemies who nearest player
        if (hits.Length > 0)
        {
            GameObject nearestEnemy = hits[0].transform.gameObject;
            foreach (RaycastHit enemy in hits)
            {
                GameObject _enemy = enemy.transform.gameObject;
                if (Vector3.Distance(_enemy.transform.position, player.transform.position) 
                    < Vector3.Distance(nearestEnemy.transform.position, player.transform.position))
                {
                    //Get 1st child transform (LockOnTransform)
                    nearestEnemy = _enemy;
                }
            }
            return nearestEnemy;
        }
        else
        {
            return null;
        }
    }

    public void LockOnTarget()
    {
        if (lockingTarget == null)
        {
            triggerPlayerEvent.Invoke();
            UIcanvas.SetActive(true);
            lockingTarget = sortEnemies[0].targetTransform.gameObject;
            targetLocator.target = lockingTarget.transform;
            CemeraTargetLocking.LookAt = lockingTarget.transform;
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
        CemeraTargetLocking.LookAt = originLookat;
        isLocking = false;
        player.TriggerCamState();
    }
    
    
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(Camera.main.transform.position + (Camera.main.transform.forward * rayCastRadius), rayCastRadius);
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


