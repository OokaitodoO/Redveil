using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Serialization;

public class PlayerAttackingController : MonoBehaviour
{
    [Header("Models")] 
    public PlayerInputModel input; 
    public List<AttackingData> swordCombo;
    public List<AttackingData> axeCombo;
    private PlayerMovementController _movement;
    private PlayerStaminaController _staminaController;
    private int _comboCount;
    
    [Header("Hitbox")] 
    public Transform attackPointTransform;
    public float radius;

    [Header("Weapon")] 
    public Animator weaponAnimator;
    public float pushCharacterForce;
    public float timeToResetCombo;

    [Header("Power Up")]
    private float _swordDamageIncrease;
    private float _axeDamageIncrease;
    

    private enum WeaponType
    {
        Sword,
        Axe,
        Gun
    }
    private WeaponType _currentWeapon; 
    
    private Animator _animator;
    private int _comboCounter = 0;
    private TimerSO _timer;
    private bool _canDamange;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _movement = GetComponent<PlayerMovementController>();
        _staminaController = GetComponent<PlayerStaminaController>();
        
        weaponAnimator.SetBool("isSword", true);
        _currentWeapon = WeaponType.Sword;
        _comboCount = swordCombo.Count;

        _timer = new TimerSO(timeToResetCombo);
        _timer.Register(ResetCombo);

        _canDamange = true;
    }

    private void Update()
    {
        if (input.enableInput)
        {
            //Perform attack
            if (input.actionLightAtk.action.WasPressedThisFrame() && !_animator.GetBool("isAttacking")
                                                                  && !_animator.GetBool("isAiming")
                                                                  && _animator.GetBool("isGrounded")
                                                                  && !_animator.GetBool("isHealing"))
            {
                switch (_currentWeapon)
                {
                    case WeaponType.Sword:
                        if (_staminaController.GetModel().CheckStaminaEnough(swordCombo[_comboCounter].staminaUsed))
                        {
                            //Set animation
                            _animator.runtimeAnimatorController = swordCombo[_comboCounter].animation;
                            //Decrease stamina
                            _staminaController.DecreaseStamina(swordCombo[_comboCounter].staminaUsed);
                            
                            _animator.SetBool("isAttacking", true);
                            _movement.PushCharacter(pushCharacterForce);
                            
                            //Start timer to check out of combo yet?
                            _timer.StopTime();
                        }
                        break;
                    case WeaponType.Axe:
                        if (_staminaController.GetModel().CheckStaminaEnough(axeCombo[_comboCounter].staminaUsed))
                        {
                            //Set animation
                            _animator.runtimeAnimatorController = axeCombo[_comboCounter].animation;
                            //Decrease stamina
                            _staminaController.DecreaseStamina(axeCombo[_comboCounter].staminaUsed);
                            
                            _animator.SetBool("isAttacking", true);
                            _movement.PushCharacter(pushCharacterForce);
                            
                            //Start timer to check out of combo yet?
                            _timer.StopTime();
                        }
                        break;
                }
            }
        
            //Apply damage
            if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            {
                switch (_currentWeapon)
                {
                    case WeaponType.Sword:
                        ApplyDamage(swordCombo[_comboCounter].damage + _swordDamageIncrease, swordCombo[_comboCounter].timeToDamage);
                        break;
                    case WeaponType.Axe:
                        ApplyDamage(axeCombo[_comboCounter].damage + _axeDamageIncrease, axeCombo[_comboCounter].timeToDamage);
                        break;
                }
            }
        
            //Change weapon
            if (input.actionChangeWeapon.action.WasPressedThisFrame() && !_animator.GetBool("isAiming")
                                                                      && !_animator.GetBool("isHealing")
                                                                      && !_animator.GetBool("isAttacking"))
            {
                _timer.StopTime();
                _comboCounter = 0;
                _animator.SetTrigger("changeWeapon");
                weaponAnimator.SetBool("isSword", !weaponAnimator.GetBool("isSword"));
                switch (_currentWeapon)
                {
                    case WeaponType.Sword:
                        _currentWeapon = WeaponType.Axe;
                        _comboCount = axeCombo.Count;
                        break;
                    case WeaponType.Axe:
                        _currentWeapon = WeaponType.Sword;
                        _comboCount = swordCombo.Count;
                        break;
                }
            }
        
        
        
            _timer.UpdateTimer(Time.deltaTime);
            _movement.canMove = !_animator.GetBool("isAttacking");
        }
    }

    private void ApplyDamage(float damage, float timeToDamage)
    {
        if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= timeToDamage)
        {
            var objs = Physics.OverlapSphere(attackPointTransform.position, radius);
            foreach (var obj in objs)
            {
                if (obj.GetComponent<IDamagable>() != null && _canDamange)
                {
                    if (!obj.CompareTag("Player"))
                    {
                        obj.GetComponent<IDamagable>().TakeDamage(damage);
                    }
                }
            } 
            _canDamange = false;
        }
    }

    

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPointTransform.position, radius);
    }

    private void ResetCombo()
    {
        _comboCounter = 0;
    }

    public void EndAttack()
    {
        _comboCounter++;
        _timer.StartTime();
        _canDamange = true;
        if (_comboCounter >= _comboCount)
        {
            _comboCounter = 0;
        }
    }

    /// <summary>
    /// Use for Rogue-Card system to power up weapon damage.
    /// </summary>
    /// <param name="weaponType">String "sword" or "axe"</param>
    /// <param name="damage">Damage value for increase base damage</param>
    public void IncreaseDamage(string weaponType, float damage)
    {
        switch (weaponType)
        {
            case "sword":
                _swordDamageIncrease = damage;
                break;
            case "axe":
                _axeDamageIncrease = damage;
                break;
        }    
    }

#if UNITY_EDITOR
    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 500, 20), $"Nor time : {_animator.GetCurrentAnimatorStateInfo(0).normalizedTime}");
        GUI.Label(new Rect(10, 40, 500, 20), $"Nor time : {_animator.GetCurrentAnimatorStateInfo(0).IsName("Attack")}");
    }

#endif
    
}
