using System;
using System.Collections;
using UnityEngine;

public class DoubleShotAbility : MonoBehaviour
{
    private PlayerGunController playerGun;
    private Animator _animator;
    private void OnEnable()
    {
        playerGun = GetComponent<PlayerGunController>();
        _animator = GetComponent<Animator>();
    }

    public IEnumerator Double(float delay)
    {
        VibrateController vibrator = new VibrateController(1f, 1f, 0.1f);
        yield return new WaitForSeconds(delay);
        if (_animator.GetBool("isAiming"))
        {
            // Perform();
            playerGun.StartParticle();
            playerGun.GunShooting();
            vibrator.Vibrate();
        }
    }

    private void Perform()
    {
        var cameraTransform = Camera.main.transform;
        RaycastHit hit;
        //Cast ray to obj
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, playerGun.gunShootRange, playerGun.enemyLayer))
        {
            var go = hit.transform.gameObject;
            if (go.GetComponent<IDamagable>() != null)
            {
                var goDamage = go.GetComponent<IDamagable>();
                goDamage.TakeDamage(playerGun.gunDamage);
            }
        }
    }
}
