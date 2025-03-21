using UnityEngine;

public class MidAssasin : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private Transform MonsterPos;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private UnityEngine.AI.NavMeshAgent navMeshAgent;
    [SerializeField] private Transform SeeAreaPos;
    [SerializeField] private Vector3 SeeZone = new Vector3(0,0,0);
    [SerializeField] private Vector3 DashZone = new Vector3(0,0,0);
    [SerializeField] private int MonsterSpeed = 3;
    public LayerMask playerLayer;
    public MonsterHealthController Controller;
    [SerializeField] private Animator Animator;
    [Header("Dash")]
    [SerializeField] private float DashSpeed;
    [SerializeField] private float DashDuration;
    private Vector3 dashDirection;
    private TimerSO Dashtimer;
    private TimerSO DashCooldowntimer;
    [SerializeField] private float DashCooldown;
    private bool FinishDashcooldown;
    private bool DashChange;
    private float DashTime;
    private int RandomDashandAtk;
    [Header("FlockingAI")]
    public FlockingAI flocking;
    [Header("State")]
    public MonsterState monsterState;
    [Header("Particle")] 
    [SerializeField] private GameObject ParticleSystem;
    [Header("Sound")]
    [SerializeField] private AudioSource Audio;
    public AudioResourceList AudioList;
    
    //delay
    private TimerSO Delaytimer;
    private bool FinishDelay;
    //rotate
    private float rotatespd = 200f;
    private Quaternion RotationTarget;
    
    //Die
    private bool Died;


    public enum MonsterState
    {
        Idle = 0,
        Chasing = 1,
        Attack = 2,
        Delay = 3,
        Dash = 4,
        Die = 5,
    }
    void Start()
    {
        PlayerPos = GameObject.FindWithTag("Player").transform;
        monsterState = MonsterState.Chasing;
        SetSpeed();
        Dashtimer = new TimerSO(1f);
        Dashtimer.Register(FinishDashCharge);
        Delaytimer = new TimerSO(4f);
        Delaytimer.Register(Finishdelay);
        DashCooldowntimer = new TimerSO(DashCooldown);
        DashCooldowntimer.Register(FinishDashCooldown);
        Animator.GetComponent<Animator>();
        Animator.SetBool("Chasing",true);
    }
    
    void Update()
    {
        if (monsterState == MonsterState.Chasing)
        {
            navMeshAgent.destination = PlayerPos.position + flocking.GetFlockingForce();
        }
        else
        {
            flocking.ApplyMovement(flocking.GetFlockingForce());
        }
        Collider[] Player = Physics.OverlapBox(SeeAreaPos.position, SeeZone, Quaternion.identity ,playerLayer);
        Collider[] DashBox = Physics.OverlapBox(SeeAreaPos.position, DashZone, Quaternion.identity ,playerLayer);
        Dashtimer.UpdateTimer(Time.deltaTime);
        Delaytimer.UpdateTimer(Time.deltaTime);
        DashCooldowntimer.UpdateTimer(Time.deltaTime);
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
                Chasing(Player,DashBox);
                break;
            case MonsterState.Attack:
                Attack();
                break;
            case MonsterState.Delay:
                Delay();
                break;
            case MonsterState.Dash:
                Dash();
                break;
            case MonsterState.Die:
                Die();
                break;
        }
    }
    public void Idle(Collider[] player)
    {
        SetSpeed();
        Transition(MonsterState.Chasing);
    }
    public void Chasing(Collider[] player , Collider[] DashZone)
    {
        SetSpeed();
        if (player.Length != 0)
        {
            Transition(MonsterState.Attack);
        }
        else if (player.Length == 0 && DashZone.Length != 0)
        {
            if (!FinishDashcooldown)
            {
                Transition(MonsterState.Dash);
            }
            else if (FinishDashcooldown)
            {
                Transition(MonsterState.Chasing);
            }
        }
    }
    public void Attack()
    {
        SetSpeed();
        if (RandomDashandAtk == 0)
        {
            Transition(MonsterState.Delay);
        }
        else if (RandomDashandAtk == 1)
        {
            if (!FinishDashcooldown)
            {
                Transition(MonsterState.Dash);
            }
            else if (FinishDashcooldown)
            {
                Transition(MonsterState.Attack);
            }
        }
    }

    public void Delay()
    {
        SetSpeed();
        RotateToPlayer();
        if (FinishDelay)
        {
            Transition(MonsterState.Idle);
            FinishDelay = false;
        }
    }

    public void Dash()
    {
        SetSpeed();
        if (DashChange)
        {
            if (DashTime < DashDuration)
            {
                DashTime += Time.deltaTime;
                transform.position += dashDirection * DashSpeed * Time.deltaTime;
            }
            else if (DashTime >= DashDuration)
            {
                Transition(MonsterState.Delay);
            }
        }
        else if (!DashChange)
        {
            RotateToPlayer();
            dashDirection = (PlayerPos.position - transform.position).normalized;
        }
    }
    public void Die()
    {
        SetSpeed();
    }
    public void Transition(MonsterState NewState)
    {
        switch (NewState)
        {
            case MonsterState.Chasing:
                Animator.SetBool("Chasing",true);
                break;
            case MonsterState.Attack:
                RandomDashandAtk = Random.Range(0,2);
                Animator.SetBool("Chasing",false);
                Animator.SetTrigger("Attack");
                Audio.PlayOneShot(AudioList.GetAudioClip("Normal"));
                break;
            case MonsterState.Dash:
                Audio.PlayOneShot(AudioList.GetAudioClip("Dash"));
                Dashtimer.StartTime();
                Animator.SetBool("Chasing",false);
                Animator.SetTrigger("Dash");
                ParticleSystem.SetActive(true);
                break;
            case MonsterState.Delay:
                Delaytimer.StartTime();
                if (!FinishDashcooldown)
                {
                    DashCooldowntimer.StartTime();
                    FinishDashcooldown = true;
                    DashTime = 0;
                    DashChange = false;
                    ParticleSystem.SetActive(false);
                }
                break;
            case MonsterState.Die:
                Animator.SetTrigger("Die");
                Audio.PlayOneShot(AudioList.GetAudioClip("Die"));
                break;
        }
        monsterState = NewState;
    }

    public void FinishDashCharge()
    {
        DashChange = true;
    }
    public void Finishdelay()
    {
        FinishDelay = true;
    }

    public void FinishDashCooldown()
    {
        FinishDashcooldown = false;
    }

    public void StopAudio()
    {
        Audio.Stop();
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(SeeAreaPos.position,SeeZone * 2);
        Gizmos.DrawWireCube(SeeAreaPos.position,DashZone * 2);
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
        else if (monsterState == MonsterState.Attack)
        {
            MonsterSpeed = 0;
        }
        else if (monsterState == MonsterState.Delay)
        {
            MonsterSpeed = 0;
        }
        else if (monsterState == MonsterState.Dash)
        {
            MonsterSpeed = 0;
        }
        else if (monsterState == MonsterState.Die)
        {
            MonsterSpeed = 0;
        }
    }
    public void RotateToPlayer()
    {
        RotationTarget = Quaternion.LookRotation(PlayerPos.position - transform.position);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, RotationTarget, rotatespd * Time.deltaTime);
    }
}
