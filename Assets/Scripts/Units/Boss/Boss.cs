using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Boss : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private Transform playerpos;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private LayerMask playerLayerMask;
    [SerializeField] private Animator Animator;
    [SerializeField] private Transform SeeAreaPos;
    [SerializeField] private Vector3 CubeHalf = new Vector3(2,2,2);
    private Transform playerlastpos;
    public int bossspeed = 6;
    [Header("Rotation")]
    public float rotatespd = 200f;
    private Quaternion RotationTarget;
    //NormalAtk
    private bool FinishNormal;
    //delay
    private TimerSO Delaytimer;
    private bool FinishDelay;
    [Header("LaserEye")] 
    public LaserEye Lasereye;
    [Header("RockThrow")] 
    public RockThrow Rockthrow;
    [Header("State")]
    public BossState _bossState;
    //Skill
    private bool SkillEnable;
    private int bossRandomskill;
    private int bossskill = 3;
    private int SkillCount;
    
    public enum BossState
    {
        Idle = 0,
        Chasing = 1,
        NormalAtk = 2,
        LaserEye = 3,
        Delay = 4,
        RockThrow = 5,
        JumpAttack = 6,
        Dig = 7,
        CreateWave = 8,
        Random = 9,
    }

    void Awake()
    {
        navMeshAgent.GetComponent<NavMeshAgent>();
        Animator.GetComponent<Animator>();
        playerpos = GameObject.FindWithTag("Player").transform;
        _bossState = BossState.Chasing;
        Delaytimer = new TimerSO(5f);
        Delaytimer.Register(Finishdelay);
    }

    void FixedUpdate()
    {
        navMeshAgent.destination = playerpos.position;
        Collider[] Player = Physics.OverlapBox(SeeAreaPos.position, CubeHalf,Quaternion.identity, playerLayerMask);
        Delaytimer.UpdateTimer(Time.deltaTime);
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
            case BossState.RockThrow:
                RockThrow();
                break;
            case BossState.JumpAttack:
                JumpAttack();
                break;
            case BossState.Dig:
                Dig();
                break;
            case BossState.CreateWave:
                CreateWave();
                break;
            case BossState.Delay:
                Delay();
                break;
            case BossState.Random:
                RandomSkill();
                break;
                    
        }
        
    }

    public void Idle()
    {
        SetSpeed();
    }

    public void Chasing(Collider[] player)
    {
        Animator.SetBool("Chasing",true);
        SetSpeed();
        if (player.Length != 0)
        {
            Transition(BossState.NormalAtk);
        }
        else if (player.Length == 0 && SkillEnable && SkillCount <= 3)
        {
            Transition(BossState.Random);
        }
    }

    public void Normalatk()
    {
        SetSpeed();
        RotateToPlayer();
        if (FinishNormal)
        {
            Transition(BossState.Delay);
        }
    }

    public void LaserEye()
    {
        if (!Lasereye.LaserState)
        {
            Transition(BossState.Delay);
        }
    }

    public void RockThrow()
    {
        if (!Rockthrow.RockThrowState)
        {
            Transition(BossState.Delay);
        }
    }

    public void JumpAttack()
    {
        
    }

    public void Dig()
    {
        
    }

    public void CreateWave()
    {
        
    }

    public void Delay()
    {
        SetSpeed();
        if (FinishDelay)
        {
            Transition(BossState.Chasing);
            FinishDelay = false;
        }
    }

    public void RandomSkill()
    {
        if (bossRandomskill == 1)
        {
            Transition(BossState.LaserEye);
        }
        else if (bossRandomskill == 2)
        {
            Transition(BossState.RockThrow);
        }
    }
    
    public void Transition(BossState NewState)
    {
        switch (NewState)
        {
            case BossState.NormalAtk:
                Animator.SetTrigger("NormalAtk");
                Animator.SetBool("Chasing",false);
                SkillEnable = true;
                break;
            case BossState.LaserEye:
                Lasereye.LaserState = true;
                Animator.SetTrigger("LaserEye");
                break;
            case BossState.RockThrow:
                Rockthrow.RockThrowState = true;
                Animator.SetTrigger("RockThrow");
                break;
            case BossState.Delay:
                Delaytimer.StartTime();
                break;
            case BossState.Random:
                bossRandomskill = Random.Range(2, bossskill);
                SkillCount++;
                Animator.SetBool("Chasing",false);
                break;
            
        }

        _bossState = NewState;
    }
    
    public void SetSpeed()
    {
        navMeshAgent.speed = bossspeed;
        if (_bossState == BossState.Chasing)
        {
            bossspeed = 3;
        }
        else if (_bossState == BossState.Idle)
        {
            bossspeed = 0;
        }
        else if (_bossState == BossState.NormalAtk)
        {
            bossspeed = 0;
        }
        else if (_bossState == BossState.Delay)
        {
            bossspeed = 0;
        }
    }

    public void FinishNormalAtk()
    {
        FinishNormal = true;
    }

    public void Finishdelay()
    {
        FinishDelay = true;
    }

    public void RotateToPlayer()
    {
        RotationTarget = Quaternion.LookRotation(playerpos.position - transform.position);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, RotationTarget, rotatespd * Time.deltaTime);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawCube(SeeAreaPos.position,CubeHalf * 2);
    }
}
