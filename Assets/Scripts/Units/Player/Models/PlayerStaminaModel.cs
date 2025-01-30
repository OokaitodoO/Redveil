using UnityEngine;
using UnityEngine.PlayerLoop;

[CreateAssetMenu(fileName = "PlayerStamina", menuName = "Scriptable Objects/Player/PlayerStamina")]
public class PlayerStaminaModel : ScriptableObject
{
    public float MAXSTAMINA;
    public float currentStamina;
    public float regenRate;
    
    private float _maxStamina;
    private float _powerUpMaxStamina;

    public void Init()
    {
        _powerUpMaxStamina = 0;
        currentStamina = MAXSTAMINA;
        _maxStamina = MAXSTAMINA + _powerUpMaxStamina;
    }

    public void UpdateStamina(float deltaTime)
    {
        if (currentStamina < _maxStamina)
        {
            currentStamina += deltaTime * regenRate;
        }
        else if (currentStamina >= _maxStamina)
        {
            currentStamina = _maxStamina;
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

    public void DecreaseStamina(float value, float deltaTime)
    {
        var possibleSP = currentStamina - value;
        if (possibleSP > 0)
        {
            currentStamina -= value * deltaTime;
        }
    }

    public bool CheckStaminaEnough(float used)
    {
        return currentStamina >= used;
    }

    public void IncreaseMaxStamina(float value)
    {
        _powerUpMaxStamina = value;
        UpdateMaxStamina();
    }

    public float GetMaxStamina()
    {
        return _maxStamina;
    }

    public float GetStaminaExtendValue()
    {
        return _powerUpMaxStamina;
    }

    public void UpdateMaxStamina()
    {
        _maxStamina = MAXSTAMINA + _powerUpMaxStamina;
    }
    
}
