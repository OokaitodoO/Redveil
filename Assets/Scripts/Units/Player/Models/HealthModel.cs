using UnityEngine;

[CreateAssetMenu(fileName = "PlayerHealth", menuName = "Scriptable Objects/Player/PlayerHealth")]
public class HealthModel : ScriptableObject
{
    public bool isAlive;
    public float MAXHP;
    public float currentHP;

    public void Init()
    {
        currentHP = MAXHP;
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
        if (possibleHP >= MAXHP)
        {
            currentHP = MAXHP;
        }
        else
        {
            currentHP += value;
        }
    }
}
