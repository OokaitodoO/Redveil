using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Boss : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Transform movePositionTransform;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private Animator Animator;
    [SerializeField] private Transform Hitbox;
    [SerializeField] private float radius;
    [SerializeField] private LayerMask playerLayerMask;
    [SerializeField] private bool attack;
    [SerializeField] private float atkDelay = 0;
    [SerializeField] private int atkcount;
    private int bossMaxspeed = 6;
    private float delay = 2;

    private enum BossState
    {
        Idle = 0,
        Chasing = 1,
        NormalAtk = 2,
    }

    [SerializeField] private BossState _bossState;
    
    
    [SerializeField] private float cooldown;
    void Awake()
    {
        navMeshAgent.GetComponent<NavMeshAgent>();
        Animator.GetComponent<Animator>();
        attack = false;
        _bossState = BossState.Chasing;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        navMeshAgent.destination = movePositionTransform.position;
        Collider[] Player = Physics.OverlapSphere(Hitbox.position, radius, playerLayerMask);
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
                
        }
    }

    private void OnDrawGizmos()
    {
       Gizmos.DrawWireSphere(Hitbox.position,radius);
    }

    public void Bosscooldown()
    {
        _bossState = BossState.Idle;
        Animator.SetBool("IsAttack",false);
        Debug.Log("yamete");
    }

    public void Idle()
    {
        navMeshAgent.speed = 0;
        StartCoroutine(DelayAtk());
    }
    public void Chasing(Collider[]player)
    {
        Animator.SetBool("IsRunning",true);
        Animator.SetBool("Delayatk",false);
        navMeshAgent.speed = bossMaxspeed;
        if (player.Length == 0)
        {
           
        }
        else
        {
            _bossState = BossState.NormalAtk;
        }
    }
    public void Normalatk()
    {
        Animator.SetBool("IsAttack",true);
        Animator.SetBool("IsRunning",false);
        navMeshAgent.speed = 0;
    }

    private IEnumerator DelayAtk()
    {
        Animator.SetBool("Delayatk",true);
        yield return new WaitForSeconds(delay);
        _bossState = BossState.Chasing;
    }

}
