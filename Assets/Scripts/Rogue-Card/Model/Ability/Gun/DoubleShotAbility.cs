using System;
using System.Collections;
using UnityEngine;

public class DoubleShotAbility : MonoBehaviour
{
    private PlayerGunController playerGun;
    private void OnEnable()
    {
        playerGun = GetComponent<PlayerGunController>();
    }

    public IEnumerator Double(float delay)
    {
        yield return new WaitForSeconds(delay);
        Perform();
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
