using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class MonsterTest : MonoBehaviour, IDamagable
{
    public LevelsModel levelModel;
    [SerializeField] private Canvas canvas;

    private float healthPoint = 100;
    public float Health
    {
        get { return healthPoint;}
        set { healthPoint = value; }
    }
    private NavMeshAgent _navMeshAgent;
    private GameplayManager _gameplayManager;

    private bool _ableAttack = true;

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        levelModel.IncreaseEnemyCount();

        _gameplayManager = GameObject.Find("GameplayManager").GetComponent<GameplayManager>();
        
        canvas.worldCamera = Camera.main;
        _navMeshAgent.autoBraking = true;
    }

    private void Update()
    {
        if (healthPoint <= 0)
        {
            levelModel.DecreaseEnemyCount();
            _gameplayManager.DecreaseMonsterRemaining(1);
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        _navMeshAgent.SetDestination(GameObject.FindWithTag("Player").transform.position);
    }

    public void TakeDamage(float damage)
    {
        healthPoint -= damage;
        Debug.Log($"Enemy take damage {damage}");
    }

    /*private void OnCollisionEnter(Collision other)
    {
        if (other.transform.CompareTag("Player"))
        {
            BasicAttack(other);
        }
    }*/

    /*private IEnumerator DelaySwitchWalkable(float time)
    {
        var originSpeed = _navMeshAgent.speed;
        _navMeshAgent.speed = 0;
        yield return new WaitForSeconds(time);
        _navMeshAgent.speed = originSpeed;
    }*/

    private void OnCollisionExit(Collision other)
    {
        /*if (other.transform.CompareTag("Player"))
        {
            _navMeshAgent.isStopped = false;
        }*/
    }

    /*private void BasicAttack(Collision other)
    {
        if (other.transform.CompareTag("Player") && _ableAttack)
        {
            var go = other.gameObject;
            var player = go.GetComponent<IDamagable>();
            player.TakeDamage(10f);
            _ableAttack = false;
            StartCoroutine(DelayAbleAttack(1));
        }
    }

    private IEnumerator DelayAbleAttack(float time)
    {
        yield return new WaitForSeconds(time);
        _ableAttack = true;
    }*/
}
