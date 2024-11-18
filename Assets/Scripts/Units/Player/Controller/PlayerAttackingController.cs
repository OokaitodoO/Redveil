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
    private int _comboCount;
    
    [Header("Hitbox")] 
    public Transform attackPointTransform;
    public float radius;

    [Header("Weapon")] 
    public Animator weaponAnimator;
    public float pushCharacterForce;
    public float timeToResetCombo;
    public float gunDamage;
    public float gunShootRange;

    [Header("Camera")] 
    public CameraStateController cameraStateController;

    [Header("Character rig")] 
    public MultiAimConstraint MultiAimConstraint;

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
        
        weaponAnimator.SetBool("isSword", true);
        _currentWeapon = WeaponType.Sword;
        _comboCount = swordCombo.Count;

        _timer = new TimerSO(timeToResetCombo);
        _timer.Register(ResetCombo);

        _canDamange = true;
    }

    private void Update()
    {
        //Perform attack
        if (input.actionLightAtk.action.WasPressedThisFrame() && !_animator.GetBool("isAttacking"))
        {
            _timer.StopTime();
            _animator.SetBool("isAttacking", true);
            _movement.PushCharacter(pushCharacterForce);
            switch (_currentWeapon)
            {
                case WeaponType.Sword:
                    _animator.runtimeAnimatorController = swordCombo[_comboCounter].animation;
                    break;
                case WeaponType.Axe:
                    _animator.runtimeAnimatorController = axeCombo[_comboCounter].animation;
                    break;
            }
        }
        
        //Apply damage
        if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            switch (_currentWeapon)
            {
                case WeaponType.Sword:
                    ApplyDamage(swordCombo[_comboCounter].damage, swordCombo[_comboCounter].timeToDamage);
                    break;
                case WeaponType.Axe:
                    ApplyDamage(axeCombo[_comboCounter].damage, axeCombo[_comboCounter].timeToDamage);
                    break;
            }
        }
        
        //Change weapon
        if (input.actionChangeWeapon.action.WasPressedThisFrame())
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
        
        //Gun shooting
        if (input.actionAim.action.IsPressed())
        {
            //Aim
            cameraStateController.ChangeState("aimGun", true);
            _animator.SetBool("isAimming", true);
            _movement.RotateFollowCamera();
            MultiAimConstraint.weight = 1;
            Debug.Log($"is preform");
            //Shoot
            if (input.actionShoot.action.WasPressedThisFrame())
            {
                GunShooting();
            }
        }
        else if(input.actionAim.action.WasReleasedThisFrame())
        {
            //Cancel aim
            cameraStateController.ChangeState("aimGun", false);
            _animator.SetBool("isAimming", false);
            MultiAimConstraint.weight = 0;
        }
        
        _timer.UpdateTimer(Time.deltaTime);
        _movement.canMove = !_animator.GetBool("isAttacking");
    }

    private void ApplyDamage(float damage, float timeToDamage)
    {
        if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= timeToDamage)
        {
            var enemies = Physics.OverlapSphere(attackPointTransform.position, radius);
            foreach (var enemy in enemies)
            {
                if (enemy.GetComponent<IDamagable>() != null && _canDamange)
                {
                    enemy.GetComponent<IDamagable>().TakeDamage(damage);
                    _canDamange = false;
                }
            } 
            
        }
    }

    private void GunShooting()
    {
        var cameraTransform = Camera.main.transform;
        RaycastHit hit;
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, gunShootRange))
        {
            if (hit.transform.GetComponent<IDamagable>() != null)
            {
                var monster = hit.transform.GetComponent<IDamagable>();
                monster.TakeDamage(gunDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPointTransform.position, radius);
        
        var cameraTransform = Camera.main.transform;
        Debug.DrawRay(cameraTransform.position, cameraTransform.forward * gunShootRange, Color.red);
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

#if UNITY_EDITOR
    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 500, 20), $"Nor time : {_animator.GetCurrentAnimatorStateInfo(0).normalizedTime}");
        GUI.Label(new Rect(10, 40, 500, 20), $"Nor time : {_animator.GetCurrentAnimatorStateInfo(0).IsName("Attack")}");
    }

#endif
    
}
