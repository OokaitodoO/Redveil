using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Serialization;

public class PlayerGunController : MonoBehaviour, IResetPowerUp
{
    [Header("Model")] 
    public PlayerInputModel input;

    [Header("View")]
    public TextMeshProUGUI ammoText;
    
    [Header("Camera")] 
    public CameraStateController cameraStateController;
    
    [Header("Properties")]
    public float gunDamage;
    private float originGunDamage;
    public float gunShootRange;
    public int MaxAmmo;
    private int originMaxAmmo;
    public int ammo;
    public LayerMask enemyLayer;
    
    [Header("Character rig")] 
    public MultiAimConstraint MultiAimConstraint;
    
    [Header("Particle")] 
    [SerializeField] private List<ParticleSystem> particles;

    [Header("Audio")] 
    [SerializeField] private AudioObject audioDatabase;
    [SerializeField] private AudioObject audioHitMonster;
    private AudioController _audioController;

    private Animator _animator;
    private PlayerMovementController _movement;

    private int _reloadCounter;
    private readonly int _counterReq = 6;

    private void Awake()
    {
        
    }

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _movement = GetComponent<PlayerMovementController>();

        //Init ammo
        ammo = MaxAmmo;
        ammoText.SetText(ammo.ToString());

        //Rogue-Card init
        originGunDamage = gunDamage;
        originMaxAmmo = MaxAmmo;

        _audioController = new AudioController(audioDatabase);
        
        ResetPowerUp();
    }

    public bool IsAiming()
    {
        return cameraStateController.GetState("aimGun");
    }

    // Update is called once per frame
    void Update()
    {
        if (input.enableInput)
        {
            //Gun shooting
            if (input.actionAim.action.IsPressed() && !_animator.GetBool("isHealing") 
                                                   && !_animator.GetBool("isKnocking")
                                                   && !cameraStateController.GetComponent<Animator>().GetBool("lockTarget")
                                                   && !_animator.GetBool("isAttacking")
                                                   && !_animator.GetBool("isRolling"))
            {
                //Aim
                if (!cameraStateController.GetState("aimGun"))
                {
                    //Play sound
                    _audioController.Play3DSound(audioDatabase.audioDict["aim"], transform.position);
                }
                cameraStateController.ChangeState("aimGun", true);
                _animator.SetBool("isAiming", true);
                _movement.RotateFollowCamera();
                MultiAimConstraint.weight = 1;
                
                //Shoot
                if (input.actionShoot.action.WasPressedThisFrame())
                {
                    //Check is exist ammo
                    if (ammo > 0)
                    {
                        //Vibrate gamepad
                        VibrateController vibrator = new VibrateController(1f, 1f, 0.1f);
                        vibrator.Vibrate();
                        //Play VFX
                        StartParticle();
                        //Perform
                        GunShooting();
                        //Check rogue-card ability
                        if (TryGetComponent(out DoubleShotAbility doubleShot))
                        {
                            StartCoroutine(doubleShot.Double(0.5f));
                        }
                    }
                    //Decrease ammo
                    DecreaseAmmo();
                }
            }
            else if(input.actionAim.action.WasReleasedThisFrame())
            {
                //Cancel aim
                CancelAiming();
            }
        }
    }
    
    public void GunShooting()
    {
        //Play sound 
        _audioController.Play3DSound(audioDatabase.audioDict["shot"], transform.position, 0, true);
        var cameraTransform = Camera.main.transform;
        RaycastHit hit;
        //Cast ray to obj
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, gunShootRange, enemyLayer))
        {
            var go = hit.transform.gameObject;
            if (go.GetComponent<IDamagable>() != null)
            {
                var goDamage = go.GetComponent<IDamagable>();
                goDamage.TakeDamage(gunDamage);
                //Player sound when hit monster
                _audioController.Play3DSound(_audioController.RandomAudio(audioHitMonster), go.transform.position);
            }
        }
    }

    /// <summary>
    /// Use to reload ammo with reload counter
    /// </summary>
    /// <param name="increaseCounter">Reload counter amount (Will reload ammo when counter greater or equal 6)</param>
    public void ReloadAmmo(int increaseCounter)
    {
        //Reload ammo logic
        _reloadCounter += increaseCounter;
        if (_reloadCounter >= _counterReq)
        {
            IncreaseAmmo(1);
            _reloadCounter = 0;
        }
    }

    private void DecreaseAmmo()
    {
        if (ammo > 0)
        {
            ammo--;
        }
        UpdateAmmoText();
    }

    private void IncreaseAmmo(int amount)
    {
        var possible = ammo + amount;
        if (possible < MaxAmmo)
        {
            
            ammo += amount;
        }
        else
        {
            ammo = MaxAmmo;
        }
        //Player sound reloaded
        _audioController.Play3DSound(audioDatabase.audioDict["reload"], transform.position);
        UpdateAmmoText();
    }

    private void UpdateAmmoText()
    {
        ammoText.SetText(ammo.ToString());
    }

    private void OnDrawGizmosSelected()
    {
        var cameraTransform = Camera.main.transform;
        Debug.DrawRay(cameraTransform.position, cameraTransform.forward * gunShootRange, Color.red);
    }

    public void CancelAiming()
    {
        if (_animator.GetBool("isAiming"))
        {
            //Play sound
            _audioController.Play3DSound(audioDatabase.audioDict["cancelAim"], transform.position, 0, true);
            cameraStateController.ChangeState("aimGun", false);
            _animator.SetBool("isAiming", false);
            MultiAimConstraint.weight = 0;    
        }
    }

    public void StartParticle()
    {
        foreach (var particle in particles)
        {
            particle.Play();
        }
    }

    public void ATKUp(float value)
    {
        gunDamage += gunDamage * (value/100);
    }

    public void MaxAmmoUp(int value)
    {
        MaxAmmo += value;
    }

    public void ResetPowerUp()
    {
        gunDamage = originGunDamage;
        MaxAmmo = originMaxAmmo;
        Destroy(GetComponent<DoubleShotAbility>());
    }

    public void ResetAmmoAmount()
    {
        ammo = MaxAmmo;
        _reloadCounter = 0;
        UpdateAmmoText();
    }
}
