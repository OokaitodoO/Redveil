using System;
using UnityEngine;

public class PlayerStaminaController : SubjectObserve, IResetPowerUp
{
    [Header("Models")] 
    public PlayerStaminaModel model;

    [Header("Rogue card")] 
    private float _increaseStaminaPercents;

    private void Awake()
    {
        model.Init();
    }

    private void Start()
    {
        ResetPowerUp();
    }

    private void Update()
    {
        model.UpdateStamina(Time.deltaTime);
        NotifyObserver();
        Debug.Log($"Max stamina : {model.GetMaxStamina()} = {model.MAXSTAMINA} + {model.GetStaminaExtendValue()}");
    } 
        

    public PlayerStaminaModel GetModel()
    {
        return model;
    }

    public void DecreaseStamina(float value)
    {
        model.DecreaseStamina(value);
        NotifyObserver();
    }
    
    public void DecreaseStamina(float value,float deltaTime)
    {
        model.DecreaseStamina(value, deltaTime);
        NotifyObserver();
    }

    private float ConvertMaxStaminaPercents(float percents)
    {
        return model.MAXSTAMINA * (percents / 100);
    }
 
    public void PowerUpIncreaseStamina(float percents)
    {
        model.IncreaseMaxStamina(ConvertMaxStaminaPercents(percents));
        NotifyObserver();
    }

    public void ResetPowerUp()
    {
        model.IncreaseMaxStamina(0);
        NotifyObserver();
    }
}
