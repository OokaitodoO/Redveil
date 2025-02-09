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
    [SerializeField] private Vector3 CubeHalf = new Vector3(2,2,2);
    public LayerMask playerLayer;
    [Header("Armor")]
    [SerializeField] private GameObject ArmorPrefab;
    [SerializeField] private bool ArmorOn;
    [SerializeField] private float HpArmor;
    private Armor ArmorScript;
    [Header("Attack")]
    [SerializeField] private GameObject AtkWave;
    private Vector3 scale = new Vector3(0.5f,0.5f,0.5f);
    private bool stop;
    private float timer;
    [Header("Timer")]
    //Delay
    private TimerSO Delaytimer;
    private bool FinishDelay;
    //Armorbreak
    private TimerSO DelayArmor;
    private bool FinishDelayArmor;
    [Header("State")]
    public MonsterState monsterState;
    public enum MonsterState
    {
        Idle = 0,
        Chasing = 1,
        Attack = 2,
        Armor = 3,
        Delay = 4,
    }
    void Start()
    {
        FinishDelayArmor = true;
        PlayerPos = GameObject.FindWithTag("Player").transform;
        monsterState = MonsterState.Chasing;
        SetSpeed();
        Delaytimer = new TimerSO(4f);
        Delaytimer.Register(Finishdelay);
        DelayArmor = new TimerSO(10f);
        DelayArmor.Register(FinishdelayArmor);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        navMeshAgent.destination = PlayerPos.position;
        Collider[] Player = Physics.OverlapBox(SeeAreaPos.position, CubeHalf, Quaternion.identity ,playerLayer);
        Delaytimer.UpdateTimer(Time.deltaTime);
        DelayArmor.UpdateTimer(Time.deltaTime);
        if (ArmorOn && ArmorScript != null)
        {
            HpArmor = ArmorScript.GetArmorHP();
            if (HpArmor <= 0)
            {
                ArmorOn = false;
                DelayArmor.StartTime();
            }
        }
        switch (monsterState)
        {
            case MonsterState.Idle:
                Idle();
                break;
            case MonsterState.Chasing:
                Chasing(Player);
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
        }
    }

    public void Idle()
    {
        
    }

    public void Chasing(Collider[] player)
    {
        SetSpeed();
        if (player.Length != 0)
        {
            if (!ArmorOn && FinishDelayArmor)
            {
                Transition(MonsterState.Armor);
                FinishDelayArmor = false;
            }
            else 
            {
                Transition(MonsterState.Attack);
            }
        }
    }
    public void Attack()
    {
        SetSpeed();
        if (!stop)
        {
            timer += Time.deltaTime * 0.5f;
            if (timer <= 0.2f)
            {
                AtkWave.transform.localScale += scale;
            }
            else if(timer > 0.2f && timer <= 0.4f)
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
            Transition(MonsterState.Chasing);
            FinishDelay = false;
        }
    }

    public void Transition(MonsterState NewState)
    {
        switch (NewState)
        {
            case MonsterState.Attack:
                break;
            case MonsterState.Delay:
                Delaytimer.StartTime();
                stop = false;
                timer = 0;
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
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(SeeAreaPos.position,CubeHalf * 2);
    }
    public void Finishdelay()
    {
        FinishDelay = true;
    }

    public void FinishdelayArmor()
    {
        FinishDelayArmor = true;
    }
}
