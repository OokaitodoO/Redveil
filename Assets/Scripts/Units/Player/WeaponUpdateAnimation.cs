using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponUpdateAnimation : MonoBehaviour
{
    public Animator weaponAnimator;
    private string isSwordAnim = "isSword";

    private PlayerController _player;
    // Start is called before the first frame update
    void Start()
    {
        if (!_player)
            _player = GetComponent<PlayerController>();
        
    }

    // Update is called once per frame
    void Update()
    {
        switch (_player.Weapon)
        {
            case PlayerWeapons.Sword:
                weaponAnimator.SetBool(isSwordAnim, true);
                break;
            case PlayerWeapons.Axe:
                weaponAnimator.SetBool(isSwordAnim, false);
                break;
        }
    }
}
