using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Boss : MonsterStats
{
    [Header("Attributes")]
    // Start is called before the first frame update
    [SerializeField] private Transform playerpos;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private Animator Animator;
    [SerializeField] private Transform Hitbox;
    [SerializeField] private Vector3 CubeHalf = new Vector3(2,2,2);
    // [SerializeField] private LayerMask playerLayerMask;
    [SerializeField] private bool attack;
    [SerializeField] private float atkDelay = 0;
    [SerializeField] private int atkcount;
    private Transform playerlastpos;
    private int bossMaxspeed = 6;
    private float delay = 2;
    private bool Firstnormal = false;
    [Header("RandomSkill")]
    [SerializeField] private int bossRandomskill;
    private int bossskill = 2;
    [Header("LaserEye")]
    public LaserEye _laserEye;
    private bool Isaction;
    [Header("RockThrow")] 
    public RockThrow _RockThrow;
    [Header("Rotation")]
    [SerializeField] private float rotatespd = 30f;
    private Quaternion RotationTarget;
    
    
    
    public enum BossState
    {
        Idle = 0,
        Chasing = 1,
        NormalAtk = 2,
        LaserEye = 3,
        Delay = 4,
        RockThrow = 5,
    }

    public BossState _bossState;
    
    [SerializeField] private float cooldown;
    
    
    void Awake()
    {
        navMeshAgent.GetComponent<NavMeshAgent>();
        Animator.GetComponent<Animator>();
        attack = false;
        _bossState = BossState.Chasing;
        atkcount = 0;
    }

    protected override void Start()
    {
        base.Start();

        playerpos = GameObject.FindWithTag("Player").transform;
        CreateUI(GameObject.Find("HUD").transform);
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (IsAlive)
        {
            Debug.Log(Animator.GetBool("IsAttack"));
            navMeshAgent.destination = playerpos.position;
            Collider[] Player = Physics.OverlapBox(Hitbox.position, CubeHalf,Quaternion.identity, _stats.playerLayer);
            if (_bossState == BossState.Delay)
            {
                
            }
            switch (_bossState)
            {
                case BossState.Idle:
                    Idle();
                    break;
                case BossState.Chasing:
                    Chasing(Player);
                    break;
                case BossState.NormalAtk:
                    Normalatk();
                    break;
                case BossState.LaserEye:
                    LaserEye();
                    break;
                case BossState.Delay:
                    StartCoroutine(DelayAtk(Player));
                    break;
                case BossState.RockThrow:
                    RockThrow();
                    break;
                    
            }    
        }
        else
        {
            Idle();
            Destroy(this.gameObject, 3);
            Destroy(UI, 3);
        }
    }
    

    private void OnDrawGizmos()
    {
       Gizmos.DrawCube(Hitbox.position,CubeHalf * 2);
    }

    public void Bosscooldown()
    {
        Animator.SetBool("IsAttack", false);
        _bossState = BossState.Idle;
    }

    public void Idle()
    {
        navMeshAgent.speed = 0;
        _bossState = BossState.Delay;
        bossRandomskill = 0;
    }
    
    public void Chasing(Collider[]player)
    {
        Animator.SetBool("IsRunning",true);
        Animator.SetBool("Delayatk",false);
        if (!Isaction)
        {
            navMeshAgent.speed = bossMaxspeed;
        }
        if (player.Length == 0)
        {
            if (Firstnormal)
            {
                bossRandomskill = Random.Range(1, bossskill);
                if (bossRandomskill == 1)
                {
                    Animator.SetBool("IsLaser",true);
                    _bossState = BossState.LaserEye;
                }
                else if (bossRandomskill == 2)
                {
                    //_bossState = BossState.RockThrow;
                }
            }
        }
        else
        {
                _bossState = BossState.NormalAtk;
        }
    }
    public void Normalatk()
    {
        Animator.SetBool("IsAttack",true);
        Animator.SetBool("IsRunning",false);
        navMeshAgent.speed = 0;
        Firstnormal = true;
    }
    public void LaserEye()
    {
        Isaction = true;
        navMeshAgent.speed = 0;
        _laserEye.LaserState = true;
        Firstnormal = false;
        Animator.SetBool("IsRunning",false);
    }
    public void RockThrow()
    {
        navMeshAgent.speed = 0;
        _RockThrow.RockThrowState = true;
    }
    
    private IEnumerator DelayAtk(Collider[]player)
    {
        Animator.SetBool("Delayatk",true);
        RotationTarget = Quaternion.LookRotation(playerpos.position - this.transform.position);
        this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, RotationTarget, rotatespd * Time.deltaTime);
        yield return new WaitForSeconds(delay);
        Isaction = false;
        if (player.Length == 0)
        {
            _bossState = BossState.Chasing;
        }
        else
        {
            Animator.SetBool("IsAttack",true);
            Animator.SetBool("Delayatk",false);
            _bossState = BossState.NormalAtk;
        }
    }
    

    public void AttackAnimEvent()
    {
        Collider[] Player = Physics.OverlapBox(Hitbox.position,CubeHalf,Quaternion.identity , _stats.playerLayer);
        foreach (Collider player in Player)
        {
            GameObject _player = player.gameObject;
            if (_player.CompareTag("Player"))
            {
                // _player.GetComponent<PlayerStats>().TakeDamage(_stats.normalAttackDamage);
                _player.GetComponent<PlayerStats>().TakeDamage(0);
            }
        }
    }
    
}
