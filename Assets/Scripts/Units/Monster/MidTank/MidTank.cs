using UnityEngine;

public class MidTank : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private Transform MonsterPos;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private UnityEngine.AI.NavMeshAgent navMeshAgent;
    public Transform ArmorPos;
    [SerializeField] private Transform SeeAreaPos;
    [SerializeField] private int MonsterSpeed = 3;
    [SerializeField] private Vector3 WaveAreaSize = new Vector3(2,2,2);
    [SerializeField] private Vector3 NormalAtkSize = new Vector3(2,2,2);
    [SerializeField] private Animator Animator;
    public LayerMask playerLayer;
    public MonsterHealthController Controller;
    [Header("Armor")]
    [SerializeField] private GameObject ArmorPrefab;
    [SerializeField] private bool ArmorOn;
    [SerializeField] private float HpArmor;
    [SerializeField] private float ArmorBreakTime;
    private Armor ArmorScript;
    [Header("Attack")]
    [SerializeField] private GameObject AtkWave;
    private Vector3 scale = new Vector3(0.5f,0.5f,0.5f);
    private bool stop;
    private float timer;
    private bool FinishAnimation;
    //Delay
    private TimerSO Delaytimer;
    private bool FinishDelay;
    //Armorbreak
    private TimerSO DelayArmor;
    private bool FinishDelayArmor;
    //Flocking
    [Header("FlockingAI")]
    public FlockingAI flocking;
    //Audio
    [Header("Audio")] 
    [SerializeField] private AudioSource Audio;
    public AudioResourceList AudioList;
    [Header("State")]
    public MonsterState monsterState;
    //Die
    private bool Died;
    public enum MonsterState
    {
        Idle = 0,
        Chasing = 1,
        Attack = 2,
        Armor = 3,
        Delay = 4,
        Die = 5,
    }
    void Start()
    {
        FinishDelayArmor = true;
        PlayerPos = GameObject.FindWithTag("Player").transform;
        monsterState = MonsterState.Idle;
        SetSpeed();
        Delaytimer = new TimerSO(2.5f);
        Delaytimer.Register(Finishdelay);
        DelayArmor = new TimerSO(ArmorBreakTime);
        DelayArmor.Register(FinishdelayArmor);
        Animator.GetComponent<Animator>();
    }

    // Update is called once per frame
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
        Collider[] WaveArea = Physics.OverlapBox(SeeAreaPos.position, WaveAreaSize, Quaternion.identity ,playerLayer);
        Collider[] AtkArea = Physics.OverlapBox(SeeAreaPos.position, NormalAtkSize, Quaternion.identity ,playerLayer);
        Delaytimer.UpdateTimer(Time.deltaTime);
        DelayArmor.UpdateTimer(Time.deltaTime);
        if (Controller.GetCurrentHealth() <= 0 && !Died)
        {
            Transition(MonsterState.Die);
            Died = true;
        }
        if (ArmorOn && ArmorScript != null)
        {
            HpArmor = ArmorScript.GetArmorHP();
            if (HpArmor <= 0)
            {
                ArmorOn = false;
                Audio.PlayOneShot(AudioList.GetAudioClip("Shield Break"));
                DelayArmor.StartTime();
            }
        }
        switch (monsterState)
        {
            case MonsterState.Idle:
                Idle();
                break;
            case MonsterState.Chasing:
                Chasing(WaveArea , AtkArea);
                break;
            case MonsterState.Attack:
                Attack();
                break;
            case MonsterState.Armor:
                Armor();
                break;
            case MonsterState.Delay:
                Delay();
                break;
            case MonsterState.Die:
                Die();
                break;
        }
    }

    public void Idle()
    {
        Transition(MonsterState.Chasing);
    }

    public void Chasing(Collider[] WaveArea , Collider[]AtkArea)
    {
        SetSpeed();
        if (!ArmorOn && FinishDelayArmor)
        {
            Transition(MonsterState.Armor);
            FinishDelayArmor = false;
        }
        if (WaveArea.Length != 0 && ArmorOn)
        {
            Transition(MonsterState.Attack);
        }
        if (AtkArea.Length != 0 && !ArmorOn)
        {
            Transition(MonsterState.Attack);
        }
    }
    public void Attack()
    {
        SetSpeed();
        if (FinishAnimation)
        {
            if (!stop)
            {
                timer += Time.deltaTime * 0.5f;
                if (timer <= 0.2f)
                {
                    AtkWave.transform.localScale += scale;
                }
                else if (timer > 0.2f && timer <= 0.4f)
                {
                    AtkWave.transform.localScale -= scale;
                }
                else
                {
                    stop = true;
                }
            }
            else if (stop)
            {
                Transition(MonsterState.Delay);
            }
        }

    }

    public void Armor()
    {
        if (!ArmorOn)
        {
            GameObject armorInstance = Instantiate(ArmorPrefab, ArmorPos.position, ArmorPos.rotation,transform);
            ArmorScript = armorInstance.GetComponent<Armor>();
            // var armor = armorInstance.GetComponent<Armor>();
            // armor.SetSubject(gameObject);
            ArmorOn = true;
            Transition(MonsterState.Chasing);
        }
    }
    public void Delay()
    {
        SetSpeed();
        if (FinishDelay)
        {
            Transition(MonsterState.Idle);
            FinishDelay = false;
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
                Animator.SetBool("Chasing" , true);
                break;
            case MonsterState.Armor:
                Audio.PlayOneShot(AudioList.GetAudioClip("Shield up"));
                break;
            case MonsterState.Attack:
                Animator.SetBool("Chasing" , false);
                if (ArmorOn)
                {
                    Animator.SetTrigger("Atkwave");
                }
                else if (!ArmorOn)
                {
                    Animator.SetTrigger("Atknormal");
                }
                break;
            case MonsterState.Delay:
                Delaytimer.StartTime();
                FinishAnimation = false;
                stop = false;
                timer = 0;
                break;
            case MonsterState.Die:
                Animator.SetTrigger("Die");
                Audio.PlayOneShot(AudioList.GetAudioClip("Die"));
                break;
        }
        monsterState = NewState;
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
        else if (monsterState == MonsterState.Die)
        {
            MonsterSpeed = 0;
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(SeeAreaPos.position,WaveAreaSize * 2);
        Gizmos.DrawWireCube(SeeAreaPos.position,NormalAtkSize * 2);
    }
    public void Finishdelay()
    {
        FinishDelay = true;
    }

    public void FinishdelayArmor()
    {
        FinishDelayArmor = true;
    }

    public void FinishAnim()
    {
        FinishAnimation = true;
    }
}
