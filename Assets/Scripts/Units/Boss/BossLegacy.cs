using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class BossLegacy : MonsterStats
{
    [Header("Attributes")]
    [SerializeField] private Transform playerpos;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private Animator Animator;
    [SerializeField] private Transform Hitbox;
    [SerializeField] private Vector3 CubeHalf = new Vector3(2,2,2);
    // [SerializeField] private LayerMask playerLayerMask;
    [SerializeField] private bool attack;
    [SerializeField] private float atkDelay = 0;
    [SerializeField] private int atkcount;
    private bool FirstWave;
    private Transform playerlastpos;
    public int bossMaxspeed = 6;
    private float delay = 2;
    private bool Firstnormal = false;
    [SerializeField] private bool Isaction;
    public bool Phase2;
    [Header("NormalAttack")] 
    private float NotargetTimer;
    [Header("Chasing")] 
    [SerializeField] private bool chasingDone;
    [Header("Delay")] 
    [SerializeField] private bool DelayDone;
    [Header("RandomSkill")]
    [SerializeField] private int bossRandomskill;
    [SerializeField] private float skillCount;
    private bool Randomskilldone;
    private bool SkillPlus;
    private int bossskill = 5;
    [Header("LaserEye")]
    public LaserEye _laserEye;
    [Header("RockThrow")] 
    public RockThrow _RockThrow;
    [Header("JumpAttack")] 
    public JumpAttack _JumpAttack;
    [Header("Dig")] 
    public Dig _Dig;
    [Header("Spin")] 
    [SerializeField] private List<float> NormalAtkSkillAnim;
    private bool RandomNormalAtk = false;
    private float randomValueNA;
    private bool Phase2active;
    [FormerlySerializedAs("_CreateWave")] [Header("CreateWave")] 
    public Wave wave;
    [Header("Rotation")]
    public float rotatespd = 200f;
    private Quaternion RotationTarget;
    [Header("Particle")] 
    [SerializeField] private ParticleSystem ParticleSystem;
    private bool PlayParticle;
    
    
    
    public enum BossState
    {
        Idle = 0,
        Chasing = 1,
        NormalAtk = 2,
        LaserEye = 3,
        Delay = 4,
        RockThrow = 5,
        JumpAttack = 6,
        Dig = 7,
        CreateWave = 8,
    }
    [Header("State")]
    public BossState _bossState;
    
    [SerializeField] private float cooldown;
    
    
    void Awake()
    {
        navMeshAgent.GetComponent<NavMeshAgent>();
        Animator.GetComponent<Animator>();
        attack = false;
        _bossState = BossState.Chasing;
        atkcount = 0;
        Phase2 = false;
        FirstWave = false;
    }

    protected override void Start()
    {
        base.Start();

        //Idle();
        playerpos = GameObject.FindWithTag("Player").transform;
        CreateUI(GameObject.Find("HUD").transform);
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (IsAlive)
        {
            navMeshAgent.destination = playerpos.position;
            Collider[] Player = Physics.OverlapBox(Hitbox.position, CubeHalf,Quaternion.identity, _stats.playerLayer);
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
                case BossState.Delay:
                    StartCoroutine(DelayAtk(Player));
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
                case BossState.CreateWave:
                    CreateWave();
                    break;
                    
            }    
            if (CurrentHealth <= _stats.maxHealth / 2f) // phase2
            {
                Phase2 = true;
            }

            if (Phase2 && !Phase2active)
            {
                _bossState = BossState.CreateWave;
                CreateWave();
                NormalAtkSkillAnim.Add(5);
                bossskill = 6;
                Phase2active = true;
            }
        }
        else
        {
            if (!LoadingScene)
            {
                //Set animation
                Idle();
                //Destroy
                Destroy(this.gameObject, 0.25f);
                Destroy(UI, 0.25f);
                //Stop time
                var timer = FindObjectOfType<HUDManager>();
                // timer._trigger.IsTimerStart = false;
                //Change scene
                //LevelManager.Instance.LoadScene("OverScene", 3);
                LoadingScene = true;
            }
        }
    }

    private bool LoadingScene;

    private void OnDrawGizmos()
    {
       Gizmos.DrawCube(Hitbox.position,CubeHalf * 2);
    }

    public void Bosscooldown()
    {
        _laserEye.LaserState = false;
        _Dig.DigState = false;
        RandomNormalAtk = false;
        SkillPlus = false;
        Randomskilldone = false;
        chasingDone = false;
        DelayDone = false;
        PlayParticle = false;
        ParticleSystem.Stop();
        _bossState = BossState.Idle;
    }

    public void Idle()
    {
        Animator.SetBool("ActionActive",true);
        Animator.SetFloat("Action",0);
        _bossState = BossState.Delay;
        bossRandomskill = 0;
    }

    public void Chasing(Collider[] player)
    {
        if (!chasingDone)
        {
            Animator.SetBool("ActionActive",false);
            chasingDone = true;
        }
        if (player.Length == 0)
        {
            if (skillCount > 3)
            {
                Firstnormal = false;
                navMeshAgent.speed = bossMaxspeed;
                skillCount = 0;
                Isaction = false;
            }

            if (Firstnormal)
            {
                RandomSkill();
                if (!FirstWave && Phase2)
                {
                    SkillCount();
                    _bossState = BossState.CreateWave;
                    FirstWave = true;
                }
                else if (bossRandomskill == 1)
                {
                    SkillCount();
                    _bossState = BossState.LaserEye;
                }
                else if (bossRandomskill == 2)
                {
                    SkillCount();
                    _bossState = BossState.JumpAttack;
                }
                else if (bossRandomskill == 3)
                {
                    SkillCount();
                    _bossState = BossState.RockThrow;
                }
                else if (bossRandomskill == 4)
                {
                    SkillCount();
                    _bossState = BossState.Dig;
                }
                else if (bossRandomskill == 5)
                {
                    SkillCount();
                    _bossState = BossState.CreateWave;
                }

            }
        }
        else if(player.Length != 0)
        {
            Isaction = true;
            _bossState = BossState.NormalAtk;
            NotargetTimer = 0;
        }
        if (Isaction)
        {
            navMeshAgent.speed = 0;
        }
        else if (!Isaction)
        {
            navMeshAgent.speed = bossMaxspeed;
        }
    }
    public void Normalatk()
    {
        Animator.SetBool("ActionActive",true);
        if (!RandomNormalAtk)
        {
                randomValueNA = NormalAtkSkillAnim[Random.Range(0, NormalAtkSkillAnim.Count)];
                RandomNormalAtk = true;
        }
        else
        {
            Animator.SetFloat("Action",randomValueNA);
        }
        RotateToPlayer();
        Firstnormal = true;
    }
    public void LaserEye()
    {
        Animator.SetBool("ActionActive",true);
        Animator.SetFloat("Action",2);
        navMeshAgent.speed = 0;
        _laserEye.LaserState = true;
    }
    public void RockThrow()
    {
        Animator.SetBool("ActionActive",true);
        Animator.SetFloat("Action",0);
        navMeshAgent.speed = 0;
        _RockThrow.RockThrowState = true;
    }

    public void JumpAttack()
    {
        navMeshAgent.speed = 0;
        Animator.SetBool("ActionActive",true);
        Animator.SetFloat("Action",3);
        _JumpAttack.JumpState = true;
        if (!PlayParticle)
        {
            ParticleSystem.Play();
            PlayParticle = true;
        }
    }

    public void Dig()
    {
        navMeshAgent.speed = 0;
        _Dig.DigState = true;
    }
    public void CreateWave()
    {
        Animator.SetBool("ActionActive",true);
        Animator.SetFloat("Action",6);
        navMeshAgent.speed = 0;
        wave.WaveState = true;
    }
    
    private IEnumerator DelayAtk(Collider[]player)
    {
        Isaction = false;
        yield return new WaitForSeconds(delay);
        RotateToPlayer();
        if (!DelayDone)
        {
            if(player.Length != 0)
            {
                _bossState = BossState.NormalAtk;
                Animator.SetBool("ActionActive",false);
                DelayDone = true;
            }
            else if (player.Length == 0)
            {
                _bossState = BossState.Chasing;
                DelayDone = true;
            } 
        }
    }
    

    public void AttackAnimEvent()
    {
        Collider[] Player = Physics.OverlapBox(Hitbox.position,CubeHalf,Quaternion.identity , _stats.playerLayer);
        foreach (Collider player in Player)
        {
            GameObject _player = player.gameObject;
            if (_player.CompareTag("Player"))
            {
                // _player.GetComponent<PlayerStats>().TakeDamage(_stats.normalAttackDamage);
                _player.GetComponent<PlayerStats>().TakeDamage(0);
            }
        }
    }
    
    public void SkillCount()
    {
        if (!SkillPlus)
        {
            skillCount += 1;
            SkillPlus = true;
        }
    }

    public void RandomSkill()
    {
        if (!Randomskilldone)
        {
            bossRandomskill = Random.Range(1, bossskill);
            Randomskilldone = true;
        }
    }

    public void RotateToPlayer()
    {
        RotationTarget = Quaternion.LookRotation(playerpos.position - transform.position);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, RotationTarget, rotatespd * Time.deltaTime);
    }

    public override void Reset()
    {
        Debug.Log($"Boss Reset!!");
        
        //Reset transform
        // transform.position = _originTransform.position;
        // transform.rotation = _originTransform.rotation;
        Idle();
        
        //Reset status
        _bossState = BossState.Idle;
        Animator.SetFloat("Action", 0);
        var parts = GameObject.FindGameObjectsWithTag("Boss");
        foreach (var part in parts)
        {
            if (part.TryGetComponent(out BossPart bossPart))
            {
                //bossPart.Reset();
            }
        }
        
        //disable script
        this.enabled = false;
        
        //Reset animation
        var animator = GetComponent<Animator>();
        animator.Play("Armature_001_Walk");
        animator.SetFloat("Action", 0);
    }

    private void Kill()
    {
        CurrentHealth -= _stats.maxHealth;
    }

#if UNITY_EDITOR
    private void OnGUI()
    {
        GUI.BeginGroup(new Rect(Vector2.one, new Vector2(100, 100)));
        if (GUILayout.Button("Kill boss"))
        {
            Invoke(nameof(Kill), 0);
        }
        GUI.EndGroup();

        if (GUI.Button(new Rect(new Vector2(100, 50), new Vector2(100, 50)), "Phase2"))
        {
            CurrentHealth = _stats.maxHealth / 2;
        }
        if (GUI.Button(new Rect(new Vector2(100, 100), new Vector2(100, 50)), "BossFullHP"))
        {
            CurrentHealth = _stats.maxHealth;
            Phase2active = false;
        }
    }
#endif
    
}
