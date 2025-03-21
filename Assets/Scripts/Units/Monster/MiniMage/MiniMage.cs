using UnityEngine;
using System.Collections;

public class MiniMage : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private Transform MonsterPos;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private Animator Animator;
    private TimerSO Delaytimer;
    private TimerSO Spawntimer;
    public MonsterHealthController Controller;
    //Die
    private bool Died;
    //rotate
    private float rotatespd = 200f;
    private Quaternion RotationTarget;
    [Header("Bullet")] 
    [SerializeField] private Transform Spawnpoint;
    [SerializeField] private GameObject BulletPrefab;
    [SerializeField] private float minSpawnTime = 4f;
    [SerializeField] private float maxSpawnTime = 7f;
    private bool finishDelay;
    private bool spawned;
    [Header("Particle")] 
    [SerializeField] private ParticleSystem ParticleSystem;
    private bool Particleactive;
    [Header("State")]
    public MonsterState monsterState;
    [Header("Sound")]
    [SerializeField] private AudioSource Audio;
    public AudioResourceList AudioList;
    public enum MonsterState
    {
        Idle = 0,
        Attack = 1,
        Spawn = 2,
        Delay = 3,
        Die = 4,
    }
    void Start()
    {
        monsterState = MonsterState.Attack;
        PlayerPos = GameObject.FindWithTag("Player").transform;
        Delaytimer = new TimerSO(2f);
        Delaytimer.Register(FinishDelay);
        Spawntimer = new TimerSO(2f);
        Spawntimer.Register(FinishCooldownSpawn);
        Animator.GetComponent<Animator>();
    }
    void FixedUpdate()
    {
        RotateToPlayer();
        Delaytimer.UpdateTimer(Time.deltaTime);
        Spawntimer.UpdateTimer(Time.deltaTime);
        if (Controller.GetCurrentHealth() <= 0 && !Died)
        {
            Transition(MonsterState.Die);
            Died = true;
        }
        switch (monsterState)
        {
            case MonsterState.Idle:
                Idle();
                break;
            case MonsterState.Attack:
                Attack();
                break;
            case MonsterState.Spawn:
                SpawnPrefab();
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
        
    }
    public void Attack()
    {
        Transition(MonsterState.Spawn);
    }
    
    public void SpawnPrefab()
    {
        if (Spawnpoint != null && spawned)
        {
            Animator.SetTrigger("Attack");
            Instantiate(BulletPrefab, Spawnpoint.position, Spawnpoint.rotation);
            Audio.PlayOneShot(AudioList.GetAudioClip("MiniMageAtk"));
            spawned = false;
            Transition(MonsterState.Delay);
        }
    }
    public void Delay()
    {
        if (finishDelay)
        {
            Transition(MonsterState.Attack);
            finishDelay = false;
        }
    }
    public void Die()
    {
        
    }
    private void FinishDelay()
    {
        finishDelay = true;
    }

    private void FinishCooldownSpawn()
    {
        spawned = true;
    }
    public void Transition(MonsterState NewState)
    {
        switch (NewState)
        {
            case MonsterState.Attack:
                break;
            case MonsterState.Delay:
                Delaytimer.StartTime();
                break;
            case MonsterState.Spawn:
                var time = Random.Range(minSpawnTime, maxSpawnTime);
                Spawntimer.SetTimeToAction(time);
                Spawntimer.StartTime();
                ParticleSystem.startLifetime = time;
                ParticleSystem.Play();
                break;
            case MonsterState.Die:
                Animator.SetTrigger("Die");
                Audio.PlayOneShot(AudioList.GetAudioClip("Die"));
                break;
        }
        monsterState = NewState;
    }
    public void RotateToPlayer()
    {
        RotationTarget = Quaternion.LookRotation(PlayerPos.position - transform.position);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, RotationTarget, rotatespd * Time.deltaTime);
    }
    
}
