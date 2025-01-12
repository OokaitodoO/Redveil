using UnityEditor.UI;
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
    [SerializeField] private bool ArmorOn;
    public LayerMask playerLayer;
    [SerializeField] private GameObject ArmorPrefab;
    [SerializeField] private Vector3 CubeHalf = new Vector3(2,2,2);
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
        PlayerPos = GameObject.FindWithTag("Player").transform;
        monsterState = MonsterState.Chasing;
        SetSpeed();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        navMeshAgent.destination = PlayerPos.position;
        Collider[] Player = Physics.OverlapBox(SeeAreaPos.position, CubeHalf, Quaternion.identity ,playerLayer);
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
            Transition(MonsterState.Armor);
        }
    }
    public void Attack()
    {
        SetSpeed();
        Transition(MonsterState.Delay);
    }

    public void Armor()
    {
        if (!ArmorOn)
        {
            Instantiate(ArmorPrefab, ArmorPos.position, ArmorPos.rotation,transform);
            ArmorOn = true;
            Transition(MonsterState.Attack);
        }
    }
    public void Delay()
    {
        SetSpeed();
    }

    public void Transition(MonsterState NewState)
    {
        switch (NewState)
        {
            case MonsterState.Attack:
                ArmorOn = false;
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
    
}
