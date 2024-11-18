using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStamina", menuName = "Scriptable Objects/Player/PlayerStamina")]
public class PlayerStamina : ScriptableObject
{
    public float MAXSTAMINA;
    public float currentStamina;
    public float regenRate;

    public void UpdateStamina(float deltaTime)
    {
        if (currentStamina < MAXSTAMINA)
        {
            currentStamina += deltaTime * regenRate;
        }
        else if (currentStamina >= MAXSTAMINA)
        {
            currentStamina = MAXSTAMINA;
        }
    }

    public void DecreaseStamina(float value)
    {
        var possibleSP = currentStamina - value;
        if (possibleSP > 0)
        {
            currentStamina -= value;
        }
    }
}
