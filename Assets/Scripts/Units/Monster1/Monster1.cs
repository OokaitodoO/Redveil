using UnityEngine;

public class Monster1 : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private UnityEngine.AI.NavMeshAgent navMeshAgent;
    [SerializeField] private Transform SeeAreaPos;
    [SerializeField] private Vector3 CubeHalf = new Vector3(2,2,2);
    [SerializeField] private int MonsterSpeed = 0;
    [SerializeField] private float OutSeeAreaTimer;
    public LayerMask playerLayer;
    public enum MonsterState
    {
        Idle = 0,
        Chasing = 1,
        Attack = 2,
        Delay = 3,
    }
    [Header("State")]
    public MonsterState monsterState;
    void Start()
    {
        monsterState = MonsterState.Idle;
        PlayerPos = GameObject.FindWithTag("Player").transform;
        SetSpeed();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Collider[] Player = Physics.OverlapBox(SeeAreaPos.position, CubeHalf, Quaternion.identity ,playerLayer);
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
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawCube(SeeAreaPos.position,CubeHalf * 2);
    }

    public void Idle(Collider[] player)
    {
        if (player.Length == 0)
        {
            monsterState = MonsterState.Idle;
            SetSpeed();
        }
        else if (player.Length != 0)
        {
            monsterState = MonsterState.Chasing;
        }
    }
    public void Chasing(Collider[] player)
    {
        navMeshAgent.destination = PlayerPos.position;
        SetSpeed();
        if (player.Length == 0)
        {
            OutSeeAreaTimer += Time.deltaTime;
        }

        if (OutSeeAreaTimer >= 3f)
        {
            monsterState = MonsterState.Idle;
            OutSeeAreaTimer = 0;
        }
    }

    public void Attack()
    {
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
    }
}
