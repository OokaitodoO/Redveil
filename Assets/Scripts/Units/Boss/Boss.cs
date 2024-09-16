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
    [SerializeField] private bool Isaction;
    [Header("RandomSkill")]
    [SerializeField] private int bossRandomskill;
    [SerializeField] private float skillCount;
    private bool Randomskilldone;
    private bool SkillPlus;
    private int bossskill = 4;
    [Header("LaserEye")]
    public LaserEye _laserEye;
    [Header("RockThrow")] 
    public RockThrow _RockThrow;
    [Header("JumpAttack")] 
    public JumpAttack _JumpAttack;
    [Header("Spin")] 
    [SerializeField] private List<float> NormalAtkSkillAnim;
    private bool RandomNormalAtk = false;
    private float randomValueNA;
    [Header("Rotation")]
    public float rotatespd = 200f;
    private Quaternion RotationTarget;
    
    
    
    public enum BossState
    {
        Idle = 0,
        Chasing = 1,
        NormalAtk = 2,
        LaserEye = 3,
        Delay = 4,
        RockThrow = 5,
        JumpAttack = 6,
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
                case BossState.RockThrow:
                    RockThrow();
                    break;
                case BossState.JumpAttack:
                    JumpAttack();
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
        Animator.SetBool("Phase1Active",false);
        _laserEye.LaserState = false;
        RandomNormalAtk = false;
        SkillPlus = false;
        Randomskilldone = false;
        _bossState = BossState.Idle;
    }

    public void Idle()
    {
        Animator.SetBool("Phase1Active",true);
        Animator.SetFloat("Phase1",0);
        _bossState = BossState.Delay;
        bossRandomskill = 0;
    }
    
    public void Chasing(Collider[]player)
    {
        Animator.SetBool("Phase1Active",false);
        if (player.Length == 0)
        {
            if (skillCount > 3)
            {
                Firstnormal = false;
                navMeshAgent.speed = bossMaxspeed;
                skillCount = 0;
                Isaction = false;
            }
            if (Firstnormal)
            {
                RandomSkill();
                if (bossRandomskill == 1)
                {
                    SkillCount();
                    _bossState = BossState.LaserEye;
                }
                else if (bossRandomskill == 2)
                {
                    SkillCount();
                    _bossState = BossState.JumpAttack;
                }
                else if (bossRandomskill == 3)
                {
                    SkillCount();
                    _bossState = BossState.RockThrow;
                }
            }
        }
        else
        {
            Isaction = true;
            _bossState = BossState.NormalAtk;
        }
        if (Isaction)
        {
            navMeshAgent.speed = 0;
        }
        else if (!Isaction)
        {
            navMeshAgent.speed = bossMaxspeed;
        }
    }
    public void Normalatk()
    {
        Animator.SetBool("Phase1Active",true);
        if (!RandomNormalAtk)
        {
            randomValueNA = NormalAtkSkillAnim[Random.Range(0, NormalAtkSkillAnim.Count)];
            RandomNormalAtk = true;
        }
        else
        {
            Animator.SetFloat("Phase1",randomValueNA);
        }
        RotationTarget = Quaternion.LookRotation(playerpos.position - this.transform.position);
        this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, RotationTarget, rotatespd * Time.deltaTime);
        navMeshAgent.speed = 0;
        Firstnormal = true;
    }
    public void LaserEye()
    {
        Animator.SetBool("Phase1Active",true);
        Animator.SetFloat("Phase1",2);
        navMeshAgent.speed = 0;
        _laserEye.LaserState = true;
    }
    public void RockThrow()
    {
        Animator.SetBool("Phase1Active",true);
        Animator.SetFloat("Phase1",0);
        navMeshAgent.speed = 0;
        _RockThrow.RockThrowState = true;
    }

    public void JumpAttack()
    {
        navMeshAgent.speed = 0;
        Animator.SetBool("Phase1Active",true);
        Animator.SetFloat("Phase1",3);
        _JumpAttack.Jumpattack = true;
    }
    
    private IEnumerator DelayAtk(Collider[]player)
    {
        Isaction = false;
        yield return new WaitForSeconds(delay);
        RotationTarget = Quaternion.LookRotation(playerpos.position - this.transform.position);
        this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, RotationTarget, rotatespd * Time.deltaTime);
        if (player.Length == 0)
        {
            _bossState = BossState.Chasing;
        }
        else
        {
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

    public void SkillCount()
    {
        if (!SkillPlus)
        {
            skillCount += 1;
            SkillPlus = true;
        }
    }

    public void RandomSkill()
    {
        if (!Randomskilldone)
        {
            bossRandomskill = Random.Range(1, bossskill);
            Randomskilldone = true;
        }
    }

    public override void Reset()
    {
        //Reset transform
        transform.position = _originTransform.position;
        transform.rotation = _originTransform.rotation;
        
        //Reset status
        var parts = GameObject.FindGameObjectsWithTag("Boss");
        foreach (var part in parts)
        {
            if (part.TryGetComponent(out BossPart bossPart))
            {
                bossPart.Reset();
            }
        }
    }
}
