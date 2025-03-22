using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class PlayerAttackingController : MonoBehaviour, IResetPowerUp
{
    [Header("Models")] 
    public PlayerInputModel input; 
    public List<AttackingData> swordCombo;
    public List<AttackingData> axeCombo;
    private PlayerMovementController _movement;
    private PlayerStaminaController _staminaController;
    private int _comboCount;
    private PlayerGunController _gunController;

    [Header("Camera")] 
    [SerializeField] private Animator cameraStateAnimator;
    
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
    private bool _isSwordSpeedUp;
    private float _swordSpeedUp;

    [FormerlySerializedAs("weaponParticle")]
    [Header("Particle")] 
    [SerializeField] private List<ParticleSystem> weaponParticles;
    [SerializeField] private ParticleSystem hitParticle;

    [Header("Audio")] 
    [SerializeField] private AudioObject audioDatabase;
    [SerializeField] private AudioObject audioHitMonster;
    private AudioController _audioController;
    
    public enum WeaponType
    {
        Sword,
        Axe,
        Gun
    }
    private WeaponType _currentWeapon; 
    
    private Animator _animator;
    private int _comboCounter = 0;
    private TimerSO _timer;
    private bool _canDamage;
    private VibrateController _vibrator;
    

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _movement = GetComponent<PlayerMovementController>();
        _staminaController = GetComponent<PlayerStaminaController>();
        
        weaponAnimator.SetBool("isSword", true);
        _currentWeapon = WeaponType.Sword;
        _comboCount = swordCombo.Count;
        
        StopWeaponParticle();

        _timer = new TimerSO(timeToResetCombo);
        _timer.Register(ResetCombo);

        _canDamage = true;

        _gunController = GetComponent<PlayerGunController>();

        _vibrator = new VibrateController(0.1f, 1f, 0.2f);

        _audioController = new AudioController(audioDatabase);
        
        ResetPowerUp();
    }

    private void Update()
    {
        Debug.Log($"Animator speed : {_animator.speed}");
        if (input.enableInput)
        {
            //Perform attack
            if (input.actionLightAtk.action.WasPressedThisFrame() && !_animator.GetBool("isAttacking")
                                                                  && !_animator.GetBool("isAiming")
                                                                  && _animator.GetBool("isGrounded")
                                                                  && !_animator.GetBool("isHealing")
                                                                  && !_animator.GetBool("isKnocking"))
            {
                //Rotate player to enemy when locking
                if (cameraStateAnimator != null && cameraStateAnimator.GetBool("lockTarget"))
                {
                    var lockingCam = GameObject.FindWithTag("CamLock").GetComponent<CameraTargetLockingController>();
                    var dir = (lockingCam.GetLockingTarget().transform.position - transform.position).normalized;
                    dir.y = 0;
                    transform.rotation = Quaternion.LookRotation(dir);
                }
                
                switch (_currentWeapon)
                {
                    case WeaponType.Sword:
                        if (_staminaController.GetModel().CheckStaminaEnough(swordCombo[_comboCounter].staminaUsed))
                        {
                            //Set animation
                            _animator.runtimeAnimatorController = swordCombo[_comboCounter].animation;
                            //Decrease stamina
                            if (_staminaController.isActiveAndEnabled)
                            {
                                _staminaController.DecreaseStamina(swordCombo[_comboCounter].staminaUsed);
                            }
                            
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
                            if (_staminaController.isActiveAndEnabled)
                            {
                                _staminaController.DecreaseStamina(axeCombo[_comboCounter].staminaUsed);
                            }
                            
                            _animator.SetBool("isAttacking", true);
                            _movement.PushCharacter(pushCharacterForce);
                            
                            //Start timer to check out of combo yet?
                            _timer.StopTime();
                        }
                        break;
                }
               PlayWeaponParticle();
            }
        
            //Apply damage
            if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            {
                switch (_currentWeapon)
                {
                    case WeaponType.Sword:
                        ApplyDamage(swordCombo[_comboCounter].damage + CalculateDamagePercent(swordCombo[_comboCounter].damage,_swordDamageIncrease), swordCombo[_comboCounter].timeToDamage);
                        _animator.speed = _isSwordSpeedUp ? 1 + _swordSpeedUp : 1;
                        break;
                    case WeaponType.Axe:
                        ApplyDamage(axeCombo[_comboCounter].damage + CalculateDamagePercent(axeCombo[_comboCounter].damage,_axeDamageIncrease), axeCombo[_comboCounter].timeToDamage);
                        break;
                }
            }
        
            //Change weapon
            if (input.actionChangeWeapon.action.WasPressedThisFrame() && !_animator.GetBool("isAiming")
                                                                      && !_animator.GetBool("isHealing")
                                                                      && !_animator.GetBool("isAttacking")
                                                                      && !_animator.GetBool("isKnocking"))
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
            _movement.SetCanMove(!_animator.GetBool("isAttacking"));
        }
    }

    private void ApplyDamage(float damage, float timeToDamage)
    {
        if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= timeToDamage)
        {
            //Play audio
            switch (_currentWeapon)
            {
                case WeaponType.Axe:
                    if (_comboCounter == 0)
                        _audioController.Play3DSound(audioDatabase.audioDict["axe1"], transform.position, 2.4f);
                    else if(_comboCounter == 1)
                        _audioController.Play3DSound(audioDatabase.audioDict["axe2"], transform.position, 2.4f);
                    break;
                case WeaponType.Sword:
                    if (_comboCounter == 0)
                        _audioController.Play3DSound(audioDatabase.audioDict["sword1"], transform.position, 1.15f);
                    else if(_comboCounter == 1)
                        _audioController.Play3DSound(audioDatabase.audioDict["sword2"], transform.position, 1.15f);
                    else if(_comboCounter == 2)
                        _audioController.Play3DSound(audioDatabase.audioDict["sword3"], transform.position, 1.15f);
                    break;
            }
            
            var objs = Physics.OverlapSphere(attackPointTransform.position, radius);
            foreach (var obj in objs)
            {
                if (obj.GetComponent<IDamagable>() != null && _canDamage)
                {
                    if (!obj.CompareTag("Player"))
                    {
                        if (_currentWeapon == WeaponType.Sword && TryGetComponent(out LifeStealAbility lifeSteal))
                        {
                            var _currentHealth = obj.GetComponent<MonsterHealthController>().GetCurrentHealth();
                            if (_currentHealth - damage <= 0)
                            {
                                lifeSteal.LifeSteal();
                            }
                        }
                        else if (_currentWeapon == WeaponType.Axe && TryGetComponent(out BreakAromorAbility breakArmor))
                        {
                            obj.GetComponent<IDamagable>().TakeDamage(breakArmor.GetDamage(damage));
                        }
                        //Damaging monster
                        obj.GetComponent<IDamagable>().TakeDamage(damage);
                        //Trigger on hit monster
                        WhenHitMonster();
                        //Play audio when hit monster
                        AudioClip audio = _audioController.RandomAudio(audioHitMonster);
                        _audioController.Play3DSound(audio, obj.transform.position, audio.length, true);
                    }
                }
            } 
            _canDamage = false;
        }
    }

    /// <summary>
    /// Called when player hit monster
    /// </summary>
    private void WhenHitMonster()
    {
        //Play particle
        hitParticle.Play();
        //Vibrate joy controller
        _vibrator.Vibrate();
        switch (_currentWeapon)
        {
            case WeaponType.Sword:
                _gunController.ReloadAmmo(1);
                break;
            case WeaponType.Axe:
                _gunController.ReloadAmmo(3);
                break;
        }
    }

    private float CalculateDamagePercent(float baseDamage, float damageIncreasePercents)
    {
        return baseDamage * (damageIncreasePercents / 100);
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
        _canDamage = true;
        _animator.speed = 1;
        StopWeaponParticle();
        if (_comboCounter >= _comboCount)
        {
            _comboCounter = 0;
        }
    }

    /// <summary>
    /// Use for Rogue-Card system to power up weapon damage.
    /// </summary>
    /// <param name="weaponType">String "sword" or "axe"</param>
    /// <param name="damagePercent">Damage value for increase base damage</param>
    public void IncreaseDamage(string weaponType, float damagePercent)
    {
        switch (weaponType)
        {
            case "sword":
                _swordDamageIncrease = damagePercent;
                break;
            case "axe":
                _axeDamageIncrease = damagePercent;
                break;
        }    
    }

    public void ATKSPDUp(float percents)
    {
        _isSwordSpeedUp = true;
        _swordSpeedUp = percents / 100;
    }
    
    public void ResetPowerUp()
    {
        _swordDamageIncrease = 0;
        _axeDamageIncrease = 0;
        _isSwordSpeedUp = false;
        _swordSpeedUp = 0;
        //Reset sword rogue-card life steal
        if (TryGetComponent(out LifeStealAbility lifeSteal))
        {
            Destroy(lifeSteal);
        }
        //Reset axe rogue-card break armor
        if (TryGetComponent(out BreakAromorAbility breakArmor))
        {
            Destroy(breakArmor);
        }
    }

    public WeaponType GetCurrentWeapon()
    {
        return _currentWeapon;
    }

    private void PlayWeaponParticle()
    {
        foreach (var particle in weaponParticles)
        {
            particle.Play();
        }
    }

    private void StopWeaponParticle()
    {
        foreach (var particle in weaponParticles)
        {
            particle.Stop();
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
