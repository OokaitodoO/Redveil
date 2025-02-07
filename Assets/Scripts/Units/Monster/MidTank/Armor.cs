using System;
using UnityEngine;

public class Armor : MonoBehaviour
{
    [Header("Models")] 
    [SerializeField] private MonsterShieldModel model;

    [Header("Attributes")] 
    private float _armorHP;
    private GameObject _currentUnit;

    private void OnEnable()
    {
        
    }


    void FixedUpdate()
    {
        if (_armorHP <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            
        }

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.M))
        {
            _armorHP = 0;
        }
#endif
    }

    public float GetArmorHP()
    {
        return model.GetArmorHP();
    }

    public void SetSubject(GameObject self)
    {
        _currentUnit = self;
    }
}
