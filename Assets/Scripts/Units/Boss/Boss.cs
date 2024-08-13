using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.AI;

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
    public LaserEye _laserEye;
    private bool Isaction;
    
    
    
    public enum BossState
    {
        Idle = 0,
        Chasing = 1,
        NormalAtk = 2,
        LaserEye = 3,
        Delay = 4,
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
            navMeshAgent.destination = playerpos.position;
            Collider[] Player = Physics.OverlapBox(Hitbox.position, CubeHalf,Quaternion.identity, _stats.playerLayer);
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
            }    
        }
        else
        {
            Idle();
            Destroy(this.gameObject, 3);
        }
    }
    

    private void OnDrawGizmos()
    {
       Gizmos.DrawCube(Hitbox.position,CubeHalf * 2);
    }

    public void Bosscooldown()
    {
        _bossState = BossState.Idle;
        Animator.SetBool("IsAttack", false);
    }

    public void Idle()
    {
        navMeshAgent.speed = 0;
        _bossState = BossState.Delay;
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
            Animator.SetBool("IsLaser",false);
            if (Firstnormal)
            {
                _bossState = BossState.LaserEye;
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
        Animator.SetBool("IsLaser",true);
    }
    
    private IEnumerator DelayAtk(Collider[]player)
    {
        Animator.SetBool("Delayatk",true);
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
