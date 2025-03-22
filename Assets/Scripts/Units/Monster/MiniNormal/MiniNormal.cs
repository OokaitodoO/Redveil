using System.Collections.Generic;
using UnityEngine;

public class MiniNormal : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private Transform MonsterPos;
    [SerializeField] private Transform PlayerPos;
    private Transform LastPlayerPos;
    [SerializeField] private UnityEngine.AI.NavMeshAgent navMeshAgent;
    [SerializeField] private Animator Animator;
    [SerializeField] private Transform SeeAreaPos;
    [SerializeField] private Vector3 CubeHalf = new Vector3(2,2,2);
    [SerializeField] private int MonsterSpeed = 3;
    public DestroyUnitTester destroy;
    public LayerMask playerLayer;
    public MonsterHealthController Controller;
    
    [Header("FlockingAI")]
    public FlockingAI flocking;
    
    //prepare
    private TimerSO Preparetimer;
    private bool FinishPrepare;
    private int[] RotateDirectionArray = {-1,1};
    private int RotateDirection;
    //delay
    private TimerSO Delaytimer;
    private bool FinishDelay;
    //Idle
    private TimerSO Idletimer;
    //Attack
    private TimerSO Attacktimer;
    private bool Attacked;
    //Die
    private TimerSO Dietimer;
    private bool Died;
    
    [Header("State")]
    public MonsterState monsterState;

    [Header("Sound")] 
    [SerializeField] private AudioSource Audio;
    public AudioResourceList AudioList;
    
    [Header("Particle")] 
    [SerializeField] private ParticleSystem ParticleSystem;
    
    public enum MonsterState
    {
        Idle = 0,
        Chasing = 1,
        Attack = 2,
        Delay = 3,
        Prepare = 4,
        Die = 5,
    }
    void Start()
    {
        PlayerPos = GameObject.FindWithTag("Player").transform;
        Transition(MonsterState.Chasing);
        SetSpeed();
        Preparetimer = new TimerSO(2f);
        Preparetimer.Register(Finishprepare);
        Delaytimer = new TimerSO(2f);
        Delaytimer.Register(Finishdelay);
        Idletimer = new TimerSO(2f);
        Idletimer.Register(Finishidle);
        Attacktimer = new TimerSO(1f);
        Attacktimer.Register(FinishAttack);
        Dietimer = new TimerSO(1f);
        Dietimer.Register(FinishDie);
        Animator.GetComponent<Animator>();
    }
    
    void FixedUpdate()
    {
        if (monsterState == MonsterState.Chasing)
        {
            navMeshAgent.destination = PlayerPos.position + flocking.GetFlockingForce();
        }
        else
        {
            flocking.ApplyMovement(flocking.GetFlockingForce());
        }
        Collider[] Player = Physics.OverlapBox(SeeAreaPos.position, CubeHalf, Quaternion.identity ,playerLayer);
        Preparetimer.UpdateTimer(Time.deltaTime);
        Delaytimer.UpdateTimer(Time.deltaTime);
        Idletimer.UpdateTimer(Time.deltaTime);
        Attacktimer.UpdateTimer(Time.deltaTime);
        Dietimer.UpdateTimer(Time.deltaTime);
        if (Controller.GetCurrentHealth() <= 0 && !Died)
        {
            Transition(MonsterState.Die);
            Died = true;
        }
        switch (monsterState)
        {
            case MonsterState.Idle:
                Idle(Player);
                break;
            case MonsterState.Chasing:
                Chasing(Player);
                break;
            case MonsterState.Attack:
                Attack();
                break;
            case MonsterState.Delay:
                Delay();
                break;
            case MonsterState.Prepare:
                Prepare();
                break;
            case MonsterState.Die:
                Die();
                break;
        }
        
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(SeeAreaPos.position,CubeHalf * 2);
    }

    public void Idle(Collider[] player)
    {
        SetSpeed();
    }
    public void Chasing(Collider[] player)
    {   
        SetSpeed();
        if (player.Length != 0)
        {
            Transition(MonsterState.Prepare);
        }
    }

    public void Prepare()
    {
        SetSpeed();
        if (!FinishPrepare && !Died)
        {
            MonsterPos.RotateAround(LastPlayerPos.position,MonsterPos.up,RotateDirection);
            MonsterPos.LookAt(PlayerPos);
        }
        else if (FinishPrepare)
        {
            Transition(MonsterState.Attack);
            FinishPrepare = false;
        }
        
    }
    public void Attack()
    {
        if (Attacked)
        {
            Transition(MonsterState.Delay);
            Audio.PlayOneShot(AudioList.GetAudioClip("Normal"));
            Attacked = false;
        }
    }
    
    public void Delay()
    {
        if (!FinishDelay)
        {
            MonsterPos.position += MonsterPos.forward * -1f * Time.deltaTime;
        }
        else if (FinishDelay)
        {
            Transition(MonsterState.Idle);
            FinishDelay = false;
        }
    }
    public void Die()
    {
        SetSpeed();
    }
    

    public void SetSpeed()
    {
        navMeshAgent.speed = MonsterSpeed;
        if (monsterState == MonsterState.Chasing)
        {
            MonsterSpeed = 3;
        }
        else if (monsterState == MonsterState.Idle)
        {
            MonsterSpeed = 0;
        }
        else if (monsterState == MonsterState.Prepare)
        {
            MonsterSpeed = 0;
        }
        else if (monsterState == MonsterState.Die)
        {
            MonsterSpeed = 0;
        }
    }
    
    public void Finishprepare()
    {
        FinishPrepare = true;
    }

    public void Finishdelay()
    {
        FinishDelay = true;
    }

    public void Finishidle()
    {
        Transition(MonsterState.Chasing);
    }

    public void FinishAttack()
    {
        Attacked = true;
    }
    
    
    public void FinishDie()
    {
        destroy.AnimationEnd();
    }

    public void StartTimeDie()
    {
        Dietimer.StartTime();
    }

    public void AnimateNormalAtk()
    {
        ParticleSystem.Play();
    }

    public void Transition(MonsterState NewState)
    {
        switch (NewState)
        {
            case MonsterState.Chasing:
                Animator.SetBool("Chasing" , true);
                break;
            case MonsterState.Prepare:
                Preparetimer.SetTimeToAction(Random.Range(0, 4));
                Preparetimer.StartTime();
                RotateDirection = RotateDirectionArray[Random.Range((int)0, (int)2)];
                Animator.SetBool("Chasing" , false);
                if (RotateDirection == -1)
                {
                    Animator.SetTrigger("WalkL");
                }
                else if (RotateDirection == 1)
                {
                    Animator.SetTrigger("WalkR");
                }
                LastPlayerPos = PlayerPos;
                break;
            case MonsterState.Delay:
                Animator.SetTrigger("Delay");
                MonsterPos.LookAt(PlayerPos);
                Delaytimer.StartTime();
                break;
            case MonsterState.Idle:
                Idletimer.StartTime();
                break;
            case MonsterState.Attack:
                Animator.SetTrigger("Attack");
                Attacktimer.StartTime();
                break;
            case MonsterState.Die:
                Animator.SetTrigger("Die");
                Audio.PlayOneShot(AudioList.GetAudioClip("Die"));
                break;
            
        }
        monsterState = NewState;
    }
}
