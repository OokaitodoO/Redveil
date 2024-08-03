using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.AI;
using Task = System.Threading.Tasks.Task;

public class Boss : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Transform BossLaserpoint;
    [SerializeField] private Transform Laserfirstpoint;
    private Transform LaserfirstpointOrigin;
    private Transform playerlastpos;
    [SerializeField] private Transform playerpos;
    private Vector3 Resettransform;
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
    private bool Firstnormal = false;
    [SerializeField] private LineRenderer laser;
    private float timer;

    
    private enum BossState
    {
        Idle = 0,
        Chasing = 1,
        NormalAtk = 2,
        LaserEye = 3,
    }

    [SerializeField] private BossState _bossState;
    
    [SerializeField] private float cooldown;
    
    [Header("Setting Damage")] 
    [SerializeField] private float NorAttack = 20;



    private CharacterStats _stats;
    
    void Awake()
    {
        LaserReset();
        navMeshAgent.GetComponent<NavMeshAgent>();
        Animator.GetComponent<Animator>();
        laser.GetComponent<LineRenderer>();
        laser.positionCount = 2;
        attack = false;
        _bossState = BossState.Chasing;
        atkcount = 0;
        Resettransform = new Vector3(0, 0, 0);
    }

    private void Start()
    {
        //check missing component
        if (_stats == null)
        {
            _stats = gameObject.GetComponent<CharacterStats>();
            if (_stats == null)
            {
                _stats = gameObject.AddComponent<CharacterStats>();
            }
        }
    }
    

    // Update is called once per frame
    void FixedUpdate()
    {
        if (_stats.IsAlive)
        {
            navMeshAgent.destination = playerpos.position;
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
                case BossState.LaserEye:
                    LaserEye();
                    
                    break;
                    
            }    
        }
        else
        {
            Idle();
            Destroy(this.gameObject, 3);
        }
    }

    private void OnDrawGizmos()
    {
       Gizmos.DrawWireSphere(Hitbox.position,radius);
    }

    public void Bosscooldown()
    {
        _bossState = BossState.Idle;
        Animator.SetBool("IsAttack", false);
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
            if (Firstnormal)
            {
                _bossState = BossState.LaserEye;
            }
        }
        else
        {
                _bossState = BossState.NormalAtk;
                Firstnormal = true;
        }
    }
    public void Normalatk()
    {
        Animator.SetBool("IsAttack",true);
        Animator.SetBool("IsRunning",false);
        navMeshAgent.speed = 0;
    }
    public async void LaserEye()
    {
        Animator.SetBool("Islaser",true);
        Animator.SetBool("IsAttack",false);
        Animator.SetBool("IsRunning",false); 
        navMeshAgent.speed = 0;
        await GetPosLaserTime(1);
        await LaserTime(1);
        Laserfirstpoint.localPosition = new Vector3(0,0,5.34f);
        Firstnormal = false;
        //_bossState = BossState.Chasing;
    }

    private async Task GetPosLaserTime(float duration)
    {
        float end = Time.time + duration;
        while (Time.time < end)
        {
            playerlastpos = playerpos;
            await Task.Yield();
        }
    }
    private async Task LaserTime(float duration)
    {
        float end = Time.time + duration;
        Vector3 direction = playerlastpos.position - this.transform.position;
        while (Time.time < end)
        {
            laser.SetPosition(0,BossLaserpoint.position);
            laser.SetPosition(1, Laserfirstpoint.position);
            Laserfirstpoint.position += direction * Time.deltaTime * 2;
            await Task.Yield();
        }
        LaserReset();
    }
    private IEnumerator DelayAtk()
    {
        Animator.SetBool("Delayatk",true);
        yield return new WaitForSeconds(delay);
        _bossState = BossState.Chasing;
    }

    private void LaserReset() //Reset LineRender
    {
        laser.SetPosition(0,Resettransform);
        laser.SetPosition(1,Resettransform);
    }

    public void AttackAnimEvent()
    {
        Collider[] Player = Physics.OverlapSphere(Hitbox.position, radius, playerLayerMask);
        foreach (Collider player in Player)
        {
            if (player.GetComponent<ApplyDamage>())
            {
                player.GetComponent<ApplyDamage>().TakeDamage(NorAttack);
            }
        }
    }
    
}
