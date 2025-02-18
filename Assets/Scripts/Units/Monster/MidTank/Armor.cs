using System;
using UnityEngine;

public class Armor : MonoBehaviour,IDamagable
{
    [Header("Models")] 
    [SerializeField] private MonsterShieldModel model;

    [Header("Attributes")] 
    private float _armorHP;
    private GameObject _currentUnit;
    private MonsterHealthController _monsterHealth;

    private void OnEnable()
    {
        _armorHP = model.GetArmorHP();
        _currentUnit = transform.parent.gameObject;
    }

    private void Start()
    {
        _monsterHealth = _currentUnit.GetComponent<MonsterHealthController>();
        _monsterHealth.SetCanDamage(false);
    }


    void FixedUpdate()
    {
        if (_armorHP <= 0)
        {
            _monsterHealth.SetCanDamage(true);
            Destroy(gameObject);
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

    public void TakeDamage(float damage)
    {
        _armorHP -= damage;
    }
}
