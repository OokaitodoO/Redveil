using System;
using TMPro;
using UnityEngine;
using UnityEngine.Animations.Rigging;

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
    public int MAXAMMO;
    private int originMaxAmmo;
    public int ammo;
    public LayerMask enemyLayer;
    
    [Header("Character rig")] 
    public MultiAimConstraint MultiAimConstraint;

    private Animator _animator;
    private PlayerMovementController _movement;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _movement = GetComponent<PlayerMovementController>();

        //Init ammo
        ammo = MAXAMMO;
        ammoText.SetText(ammo.ToString());

        //Rogue-Card init
        originGunDamage = gunDamage;
        originMaxAmmo = MAXAMMO;
    }

    // Update is called once per frame
    void Update()
    {
        if (input.enableInput)
        {
            //Gun shooting
            if (input.actionAim.action.IsPressed() && !_animator.GetBool("isHealing") 
                                                   && !_animator.GetBool("isKnocking")
                                                   && !cameraStateController.GetComponent<Animator>().GetBool("lockTarget"))
            {
                //Aim
                cameraStateController.ChangeState("aimGun", true);
                _animator.SetBool("isAiming", true);
                _movement.RotateFollowCamera();
                MultiAimConstraint.weight = 1;
                //Shoot
                if (input.actionShoot.action.WasPressedThisFrame())
                {
                    //Perform
                    if (ammo > 0)
                    {
                        //Vibrate gamepad
                        VibrateController vibrator = new VibrateController(1f, 1f, 0.1f);
                        vibrator.Vibrate();
                        GunShooting();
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
    
    private void GunShooting()
    {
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
            }
        }
    }

    private void ReloadAmmo()
    {
        //Reload ammo logic
    }

    private void DecreaseAmmo()
    {
        if (ammo > 0)
        {
            ammo--;
        }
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
            cameraStateController.ChangeState("aimGun", false);
            _animator.SetBool("isAiming", false);
            MultiAimConstraint.weight = 0;    
        }
    }

    public void ATKUp(float value)
    {
        gunDamage += gunDamage * (value/100);
    }

    public void MaxAmmoUp(int value)
    {
        MAXAMMO += value;
    }

    public void ResetPowerUp()
    {
        gunDamage = originGunDamage;
        MAXAMMO = originMaxAmmo;
        Destroy(GetComponent<DoubleShotAbility>());
    }
}
