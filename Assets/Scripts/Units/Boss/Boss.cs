using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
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
    public float rotatespd = 200f;
    private Quaternion RotationTarget;
    //NormalAtk
    private bool FinishNormal;
    private int RandomNormalAnim;
    private int NormalAnimCount = 3;
    //delay
    private TimerSO Delaytimer;
    private bool FinishDelay;
    [Header("Controller")] 
    public MonsterHealthController HealthController;
    [Header("State")]
    public BossState _bossState;
    [Header("LaserEye")] 
    public LaserEye _Lasereye;
    [Header("RockThrow")] 
    public RockThrow _Rockthrow;
    [Header("JumpAttack")] 
    public JumpAttack _Jumpattack;
    [Header("Dig")] 
    public Dig _Dig;
    [Header("Wave")] 
    public Wave _Wave;
    [Header("Particle")] 
    [SerializeField] private ParticleSystem LightningParticle;
    [SerializeField] private ParticleSystem DigingParticle;
    //Skill
    [Header("Debug State Select")] 
    [SerializeField] private int DebugSkill = 0;
    [TextArea]
    [SerializeField] private string DebugStateTip; 
    private bool SkillEnable;
    private int bossRandomskill;
    private int bossskill = 5;
    private int SkillCount;

    [Header("Audio")] 
    [SerializeField] private AudioObject dataBase;
    private AudioController _audioController;
    
    //Phase2
    private bool Phase2;
    //Died
    private bool Died;
    
    public enum BossState
    {
        Idle = 0,
        Chasing = 1,
        NormalAtk = 2,
        LaserEye = 3,
        RockThrow = 4,
        JumpAttack = 5,
        Dig = 6,
        Wave = 7,
        Delay = 8,
        Random = 9,
        Die = 10,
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

    private void Start()
    {
        _audioController = new AudioController(dataBase);
    }

    void FixedUpdate()
    {
        navMeshAgent.destination = playerpos.position;
        Collider[] Player = Physics.OverlapBox(SeeAreaPos.position, CubeHalf,Quaternion.identity, playerLayerMask);
        Delaytimer.UpdateTimer(Time.deltaTime);
        
        if (HealthController.GetCurrentHealth() <= HealthController.GetModel().GetMaxHealth() / 2 && !Phase2)
        {
            EnablePhase2();
        }

        if (HealthController.GetCurrentHealth() <= 0 && !Died)
        {
            Transition(BossState.Die);
            Died = true;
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
            case BossState.RockThrow:
                RockThrow();
                break;
            case BossState.JumpAttack:
                JumpAttack();
                break;
            case BossState.Dig:
                Dig();
                break;
            case BossState.Wave:
                Wave();
                break;
            case BossState.Delay:
                Delay();
                break;
            case BossState.Random:
                RandomSkill();
                break;
            case BossState.Die:
                Die();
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
        SetSpeed();
        if (!_Lasereye.LaserState)
        {
            Transition(BossState.Delay);
        }
    }

    public void RockThrow()
    {
        SetSpeed();
        if (!_Rockthrow.RockThrowState)
        {
            Transition(BossState.Delay);
        }
    }

    public void JumpAttack()
    {
        SetSpeed();
        if (!_Jumpattack.JumpState)
        {
            Transition(BossState.Delay);
        }
    }

    public void Dig()
    {
        SetSpeed();
        if (!_Dig.DigState)
        {
            Transition(BossState.Delay);
        }
    }

    public void Wave()
    {
        SetSpeed();
        if (!_Wave.WaveState)
        {
            Transition(BossState.Delay);
        }
    }

    public void Delay()
    {
        SetSpeed();
        if (FinishDelay)
        {
            Transition(BossState.Chasing);
            FinishNormal = false;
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
        else if (bossRandomskill == 3)
        {
            Transition(BossState.JumpAttack);
        }
        else if (bossRandomskill == 4)
        {
            Transition(BossState.Dig);
        }
        else if (bossRandomskill == 5)
        {
            Transition(BossState.Wave);
        }
    }

    public void Die()
    {
        SetSpeed();
    }
    
    public void Transition(BossState NewState)
    {
        switch (NewState)
        {
            case BossState.NormalAtk:
                RandomNormalAnim = Random.Range(1, NormalAnimCount);
                if (RandomNormalAnim == 1)
                {
                    Animator.SetTrigger("NormalAtk");
                    //Play sound 
                    _audioController.Play3DSound(dataBase.audioDict["Pre_NorATK"], transform.position);
                }
                else if (RandomNormalAnim == 2)
                {
                    _audioController.Play3DSound(dataBase.audioDict["Scream1"], transform.position);
                    Animator.SetTrigger("Spin");
                }
                else if (RandomNormalAnim == 3)
                {
                    _audioController.Play3DSound(dataBase.audioDict["Scream2"], transform.position);
                    Animator.SetTrigger("Sweep");
                }
                Animator.SetBool("Chasing",false);
                SkillEnable = true;
                break;
            case BossState.LaserEye:
                _audioController.Play3DSound(dataBase.audioDict["Scream2"], transform.position);
                _Lasereye.LaserState = true;
                Animator.SetTrigger("LaserEye");
                break;
            case BossState.RockThrow:
                _audioController.Play3DSound(dataBase.audioDict["Scream2"], transform.position);
                _Rockthrow.RockThrowState = true;
                Animator.SetTrigger("RockThrow");
                break;
            case BossState.JumpAttack:
                _audioController.Play3DSound(dataBase.audioDict["Scream1"], transform.position);
                _Jumpattack.JumpState = true;
                Animator.SetTrigger("JumpAttack");
                break;
            case BossState.Dig:
                _audioController.Play3DSound(dataBase.audioDict["Scream1"], transform.position);
                _Dig.DigState = true;
                Animator.SetTrigger("Dig");
                break;
            case BossState.Wave:
                _audioController.Play3DSound(dataBase.audioDict["Scream3"], transform.position);
                _Wave.WaveState = true;
                Animator.SetTrigger("Wave");
                break;
            case BossState.Delay:
                Delaytimer.StartTime();
                break;
            case BossState.Random:
                if (DebugSkill == 0)
                {
                    bossRandomskill = Random.Range(1, bossskill);
                }
                else if (DebugSkill != 0)
                {
                    bossRandomskill = DebugSkill;
                }
                SkillCount++;
                Animator.SetBool("Chasing",false);
                break;
            case BossState.Die:
                Animator.SetTrigger("Died");
                break;
            
        }

        _bossState = NewState;
    }
    
    public void SetSpeed()
    {
        navMeshAgent.speed = bossspeed;
        switch (_bossState)
        {
            case BossState.Idle:
                bossspeed = 0;
                break;
            case BossState.Chasing:
                bossspeed = 3;
                break;
            case BossState.NormalAtk:
                bossspeed = 0;
                break;
            case BossState.LaserEye:
                bossspeed = 0;
                break;
            case BossState.RockThrow:
                bossspeed = 0;
                break;
            case BossState.JumpAttack:
                bossspeed = 0;
                break;
            case BossState.Dig:
                bossspeed = 0;
                break;
            case BossState.Wave:
                bossspeed = 0;
                break;
            case BossState.Delay:
                bossspeed = 0;
                break;
            case BossState.Random:
                bossspeed = 0;
                break;
            case BossState.Die:
                bossspeed = 0;
                break;
        }
    }

    public void EnablePhase2()
    {
        if (!Phase2)
        {
            bossskill = 6;
            NormalAnimCount = 4;
            Transition(BossState.Wave);
            Phase2 = true;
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

    public void StartParticle()
    {
        switch (_bossState)
        {
            case BossState.Idle:
                break;
            case BossState.Chasing:
                break;
            case BossState.NormalAtk:
                break;
            case BossState.LaserEye:
                break;
            case BossState.RockThrow:
                break;
            case BossState.JumpAttack:
                LightningParticle.Play();
                break;
            case BossState.Dig:
                DigingParticle.Play();
                break;
            case BossState.Wave:
                break;
            case BossState.Delay:
                break;
            case BossState.Random:
                break;
        }
    }

    public void StopParticle()
    {
        switch (_bossState)
        {
            case BossState.Idle:
                break;
            case BossState.Chasing:
                break;
            case BossState.NormalAtk:
                break;
            case BossState.LaserEye:
                break;
            case BossState.RockThrow:
                break;
            case BossState.JumpAttack:
                LightningParticle.Stop();
                break;
            case BossState.Dig:
                DigingParticle.Stop();
                break;
            case BossState.Wave:
                break;
            case BossState.Delay:
                break;
            case BossState.Random:
                break;
        }
    }
    public void RotateToPlayer()
    {
        if (!Died)
        {
            RotationTarget = Quaternion.LookRotation(playerpos.position - transform.position);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, RotationTarget, rotatespd * Time.deltaTime);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawCube(SeeAreaPos.position,CubeHalf * 2);
    }
}
