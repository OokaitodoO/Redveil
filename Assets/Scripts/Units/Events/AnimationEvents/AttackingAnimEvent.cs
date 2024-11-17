using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class AttackingAnimEvent : MonoBehaviour
{
    /*[SerializeField][Tooltip("Attach all attack point transform")]
    private Transform[] attackPoints;
    [SerializeField][Tooltip("Select opponents layer")]
    private LayerMask opponentLayer;
    [SerializeField][Tooltip("size of hit box to damaging")][Range(1f, 50f)]
    private float hitBoxSize;
    public float HitBoxSize
    {
        get { return hitBoxSize; }
    }
    
    private enum objectType
    {
        Player,
        Boss
    }
    [SerializeField] private objectType type;


    [Header("Damage checker")] 
    [HideInInspector] public bool ableToGiveDamage;
    private bool _damaged;
    private bool _damageResetting;

    private void Update()
    {
        switch (type)
        {
            case  objectType.Boss:
                //Spin atk
                if (ableToGiveDamage)
                {
                    var boss = GetComponent<Boss>();
                    if (boss._bossState == Boss.BossState.NormalAtk)
                    {
                        var animator = GetComponent<Animator>();
                        if (animator.GetFloat("Action") == 4)
                        {
                            if (!_damaged)
                            {
                                Attacking();
                            }
                        }
                        else if (animator.GetFloat("Action") == 5)
                        {
                            if (!_damaged)
                            {
                                Attacking();
                            }
                        }
                    }
                    //time trigger damage
                    if (_damaged && !_damageResetting)
                    {
                        StartCoroutine(ResetDamage());
                    }
                }
                break;
            default:
                break;
        }
    }

    private IEnumerator ResetDamage()
    {
        _damageResetting = true;
        yield return new WaitForSeconds(0.5f);
        _damaged = false;
        _damageResetting = false;
    }

    public void Attacking()
    {
        switch (type)
        {
            case objectType.Player:
                PlayerAttackingAnimEvent();
                break;
            case objectType.Boss:
                BossAttackingAnimEvent();
                break;
            default:
                break;
        }
    }
    
    private void PlayerAttackingAnimEvent()
    {
        var player = GetComponent<PlayerController>();
        for (int i = 0; i < attackPoints.Length; i++)
        {
            var enemies = Physics.OverlapSphere(attackPoints[i].position, hitBoxSize, opponentLayer);
            if (enemies.Length != 0)
            {
                foreach (var enemy in enemies)
                {
                    GameObject enemyGameObject = enemy.gameObject;
                    if (enemyGameObject.CompareTag("Boss") || enemyGameObject.CompareTag("Monster"))
                    {
                        if (enemyGameObject.TryGetComponent(out IApplyDamage bossPart))
                        {
                            //apply damage here
                            switch (player.CurrentWeapon)
                            {
                                case PlayerWeapons.Sword:
                                    // PlayerController.OnSwordAttack?.Invoke();
                                    bossPart.TakeDamage(player.stats.swordLightAtkDamage);
                                    player.ReloadCount(1);
                                    break;
                                case PlayerWeapons.Axe:
                                    PlayerController.OnAxeAttack?.Invoke();
                                    bossPart.TakeDamage(player.stats.axeLightAtkDamage);
                                    player.ReloadCount(3);
                                    break;
                            }
                        }
                    }
                }    
            }
            else if (enemies.Length == 0)
            {
                PlayerController.OnAxeAttack?.Invoke();
            }
            
        }
        
        var rb = GetComponent<Rigidbody>();
        if(rb)
            rb.AddForce(transform.forward * 2.5f, ForceMode.Impulse);
    }

    private void BossAttackingAnimEvent()
    {
        for (int i = 0; i < attackPoints.Length; i++)
        { 
            var players = Physics.OverlapSphere(attackPoints[i].position, hitBoxSize, opponentLayer);
            foreach (var player in players)
            {
                var playerObject = player.gameObject;
                if (playerObject.CompareTag("Player"))
                {
                    var bossStats = GetComponent<Boss>().Stats;
                    if (playerObject.TryGetComponent(out PlayerController playerCtrl))
                    {
                        playerCtrl.TakeDamage(bossStats.normalAttackDamage);
                        _damaged = true;
                    }
                }
            }
            HandExplosion(i);
        }
    }

    public void HandExplosion(int index)
    {
        var players = Physics.OverlapSphere(attackPoints[index].position, hitBoxSize, opponentLayer);
        foreach (var player in players)
        {
            var playerObj = player.gameObject;
            var direction =  playerObj.transform.position - transform.position;
            if (playerObj.TryGetComponent(out PlayerController playerCtrl))
            {
                if (playerCtrl.IsAbleDamage)
                {
                    if (playerObj.TryGetComponent(out Rigidbody rb))
                    {
                        rb.AddForce(direction * 5, ForceMode.Impulse);
                        if (playerObj.TryGetComponent(out PlayerUpdateAnimation playerAnimation))
                        {
                            playerAnimation.Knocking();
                        }
                    }
                }    
            }
            
        }
    }
    
    public void HandExplosion(Transform point)
    {
        var players = Physics.OverlapSphere(point.position, hitBoxSize, opponentLayer);
        foreach (var player in players)
        {
            var playerObj = player.gameObject;
            var direction =  playerObj.transform.position - transform.position;
            if (playerObj.TryGetComponent(out PlayerController playerCtrl))
            {
                if (playerCtrl.IsAbleDamage)
                {
                    if (playerObj.TryGetComponent(out Rigidbody rb))
                    {
                        rb.AddForce(direction, ForceMode.Impulse);
                        if (playerObj.TryGetComponent(out PlayerUpdateAnimation playerAnimation))
                        {
                            playerAnimation.Knocking();
                        }
                    }
                }    
            }
            
        }
    }

    public void BossJumpATK(float size)
    {
        var boss = FindObjectOfType<Boss>().gameObject.transform;
        var hits = Physics.OverlapSphere(boss.position, size, opponentLayer);
            
        foreach (var hit in hits)
        {
            var player = hit.gameObject;
            var direction = player.transform.position - transform.position;
            if (hit.TryGetComponent(out PlayerController playerCtrl))
            {
                if (playerCtrl.IsAbleDamage)
                {
                    var bossStats = (Boss)FindObjectOfType(typeof(Boss));
                    playerCtrl.TakeDamage(bossStats.Stats.jumpAttackDamage);
                    if (player.TryGetComponent(out Rigidbody rb))
                    {
                        rb.AddForce(direction * 5, ForceMode.Impulse);
                        if (player.TryGetComponent(out PlayerUpdateAnimation playerAnimation))
                        {
                            playerAnimation.Knocking();
                        }
                    }
                }
            }
        }
    }

    public void BossLaser()
    {
        for (int i = 0; i < attackPoints.Length; i++)
        { 
            var players = Physics.OverlapSphere(attackPoints[i].position, hitBoxSize, opponentLayer);
            foreach (var player in players)
            {
                var playerObject = player.gameObject;
                if (playerObject.CompareTag("Player"))
                {
                    var bossStats = GetComponent<Boss>().Stats;
                    if (playerObject.TryGetComponent(out PlayerController playerCtrl))
                    {
                        playerCtrl.TakeDamage(bossStats.laserDamage);
                    }
                }
            }
            HandExplosion(i);
        }
    }

    [Tooltip("Add in boss anim event at spin movement for able give damage to player")]
    public void AbleDamage()
    {
        ableToGiveDamage = true;
    }

    [Tooltip("Add in boss anim event at spin movement for disable give damage to player")]
    public void DisableDamage()
    {
        ableToGiveDamage = false;
        _damaged = false;
        _damageResetting = false;
    }

    private void OnDrawGizmos()
    {
        for (int a = 0; a < attackPoints.Length; a++)
        {
            if(attackPoints[a])
                Gizmos.DrawWireSphere(attackPoints[a].position, hitBoxSize);
        }

        if (type == objectType.Boss)
        {
            var boss = FindObjectOfType<Boss>().gameObject.transform;
            Gizmos.DrawWireSphere(boss.position, 8);
        }
            
    }*/
}
