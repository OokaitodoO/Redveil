using System;
using UnityEngine;
using UnityEngine.Serialization;

public class BossAttackingController : MonoBehaviour
{
    [Header("Models")]
    [SerializeField] private MonsterAttackModel spinDamage;
    
    [Header("Properties")] 
    [SerializeField] private float attackRange;
    [SerializeField] private LayerMask playerLayer;
    
    [Header("Transform Ref")]
    [SerializeField] private Transform[] attackPoints = new Transform[2];

    private bool _isDamageOnTime;
    private bool _canDamageFlag;

    private TimerSO _resetCanDamageTimer;
    
    void Start()
    {
        _isDamageOnTime = false;
        _canDamageFlag = true;

        _resetCanDamageTimer = new TimerSO(0.5f);
        _resetCanDamageTimer.Register(ResetCanDamage);
    }

    private void Update()
    {
        _resetCanDamageTimer.UpdateTimer(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if(!_isDamageOnTime) return;

        for (int i=0; i<attackPoints.Length; i++)
        {
            var colliders = Physics.OverlapSphere(attackPoints[i].position, attackRange, playerLayer);
            foreach (var collider in colliders)
            {
                if (collider.CompareTag("Player"))
                {
                    PlayerHealthController playerHealth = collider.GetComponent<PlayerHealthController>();
                    if (playerHealth.isActiveAndEnabled && playerHealth.GetCanDamage())
                    {
                        //Damage to player
                        if (spinDamage && _canDamageFlag)
                        {
                            playerHealth.TakeDamage(spinDamage.GetDamage());
                            KnockPlayer(collider.gameObject);
                            _resetCanDamageTimer.StartTime();
                            _canDamageFlag = false;
                        }
                        else
                        {
                            Debug.LogWarning($"Need MonsterAttackModel to reference!!");
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Enable damage in animation time.
    /// </summary>
    public void StartTimeToDamage()
    {
        _isDamageOnTime = true;
    }

    /// <summary>
    /// Disable damage in animation time.
    /// </summary>
    public void EndTimeToDamage()
    {
        _isDamageOnTime = false;
    }

    /// <summary>
    /// Perform attack with one shot and use damage from MonsterAttackModel.
    /// </summary>
    public void Perform()
    {
        if (attackPoints.Length != 0)
        {
            for (int i=0; i<attackPoints.Length; i++)
            {
                var colliders = Physics.OverlapSphere(attackPoints[i].position, attackRange, playerLayer);
                foreach (var collider in colliders)
                {
                    if (collider.CompareTag("Player"))
                    {
                        PlayerHealthController playerHealth = collider.GetComponent<PlayerHealthController>();
                        if (playerHealth.isActiveAndEnabled && playerHealth.GetCanDamage())
                        {
                            //Damage to player
                            if (spinDamage)
                            {
                                playerHealth.TakeDamage(spinDamage.GetDamage());
                                KnockPlayer(collider.gameObject);
                            }
                            else
                            {
                                Debug.LogWarning($"Need MonsterAttackModel to reference!!");
                            }
                        }
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// More dynamics to determine boss's damage
    /// </summary>
    /// <param name="damage">Damage value</param>
    public void PerformDynamics(MonsterAttackModel damage)
    {
        if (attackPoints.Length != 0)
        {
            for (int i=0; i<attackPoints.Length; i++)
            {
                var colliders = Physics.OverlapSphere(attackPoints[i].position, attackRange, playerLayer);
                foreach (var collider in colliders)
                {
                    if (collider.CompareTag("Player"))
                    {
                        PlayerHealthController playerHealth = collider.GetComponent<PlayerHealthController>();
                        if (playerHealth.isActiveAndEnabled && playerHealth.GetCanDamage())
                        {
                            //Damage to player
                            playerHealth.TakeDamage(damage.GetDamage());
                            KnockPlayer(collider.gameObject);
                        }
                    }
                }
            }
        }
    }

    
    

    /// <summary>
    /// Used to increase player knocking point
    /// </summary>
    /// <param name="player">Gameobject of player</param>
    private void KnockPlayer(GameObject player)
    {
        if (player.TryGetComponent(out PlayerKnockController knockController))
        {
            //Increase knock point by 1
            knockController.IncreaseCount(1);
        }
    }


    private void ResetCanDamage()
    {
        _canDamageFlag = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoints.Length != 0)
        {
            for (int i=0; i<attackPoints.Length; i++)
            {
                Gizmos.DrawWireSphere(attackPoints[i].position, attackRange);
            }
        }
    }
}
