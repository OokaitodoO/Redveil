using UnityEngine;

[CreateAssetMenu(fileName = "PlayerHealth", menuName = "Scriptable Objects/Player/PlayerHealth")]
public class PlayerHealthModel : ScriptableObject
{
    public bool isAlive;
    public float MAXHP;
    public float currentHP;
    public int MAXHEALPOTION;
    public int healPotionAmount;

    public void Init()
    {
        currentHP = MAXHP;
        isAlive = true;
        healPotionAmount = MAXHEALPOTION;
    }

    public void DecreasePotion(int value)
    {
        if (healPotionAmount > 0)
        {
            healPotionAmount -= value;
        }
    }
    
    public void DecreaseHP(float value)
    {
        var possibleHP = currentHP - value;
        if (possibleHP <= 0)
        {
            isAlive = false;
        }
    }

    public void IncreaseHP(float value)
    {
        var possibleHP = currentHP + value; 
        if (possibleHP >= MAXHP)
        {
            currentHP = MAXHP;
        }
    }
}
