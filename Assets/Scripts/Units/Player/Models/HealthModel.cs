using UnityEngine;

[CreateAssetMenu(fileName = "PlayerHealth", menuName = "Scriptable Objects/Player/PlayerHealth")]
public class HealthModel : ScriptableObject
{
    public bool isAlive;
    public float MAXHP;
    public float currentHP;

    private float _increaseMaxHP;
    private float _maxHP;

    public void Init()
    {
        _maxHP = MAXHP + _increaseMaxHP;
        currentHP = _maxHP;
        isAlive = true;
    }
    
    public void DecreaseHP(float value)
    {
        var possibleHP = currentHP - value;
        if (possibleHP <= 0)
        {
            isAlive = false;
            currentHP = 0;
        }
        else
        {
            currentHP -= value;
        }
    }

    public void IncreaseHP(float value)
    {
        var possibleHP = currentHP + value; 
        if (possibleHP >= _maxHP)
        {
            currentHP = _maxHP;
        }
        else
        {
            currentHP += value;
        }
    }

    public float GetExtendMaxHP()
    {
        return _increaseMaxHP;
    }

    public float GetMaxHP()
    {
        return _maxHP;
    }

    public void SetIncreaseMaxHP(float value)
    {
        _increaseMaxHP = value;
        UpdateMaxHP();
    }

    private void UpdateMaxHP()
    {
        _maxHP = MAXHP + _increaseMaxHP;
    }
}
