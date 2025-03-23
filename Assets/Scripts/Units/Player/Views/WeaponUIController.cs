using System;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUIController : MonoBehaviour
{
    private Image _imageRef;
    
    [Header("Sprites store")]
    [SerializeField] private Sprite sword;
    [SerializeField] private Sprite axe;
    [SerializeField] private Sprite gun;

    [Header("Player")] 
    [SerializeField] private PlayerAttackingController attackingController;
    [SerializeField] private PlayerGunController gunController;

    private void Start()
    {
        _imageRef = GetComponentInChildren<Image>();
        if(!_imageRef)
            Debug.LogWarning($"No image ref.");
    }

    private void FixedUpdate()
    {
        if (_imageRef)
        {
            if (gunController.IsAiming())
            {
                _imageRef.sprite = gun;
            }   
            else if (attackingController.GetCurrentWeapon() == PlayerAttackingController.WeaponType.Sword)
            {
                _imageRef.sprite = sword;
            }
            else if (attackingController.GetCurrentWeapon() == PlayerAttackingController.WeaponType.Axe)
            {
                _imageRef.sprite = axe;
            }
        }
    }
}
