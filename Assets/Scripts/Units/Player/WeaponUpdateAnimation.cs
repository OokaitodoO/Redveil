using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponUpdateAnimation : MonoBehaviour
{
    public Animator weaponAnimator;
    private string isSwordAnim = "isSword";

    private PlayerMovementController _playerMovement;
    // Start is called before the first frame update
    void Start()
    {
        if (!_playerMovement)
            _playerMovement = GetComponent<PlayerMovementController>();
        
    }

    // Update is called once per frame
    void Update()
    {
        /*switch (_playerMovement.Weapon)
        {
            case PlayerWeapons.Sword:
                weaponAnimator.SetBool(isSwordAnim, true);
                break;
            case PlayerWeapons.Axe:
                weaponAnimator.SetBool(isSwordAnim, false);
                break;
        }*/
    }
}
