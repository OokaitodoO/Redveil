using System;
using UnityEngine;

public class PlayerStaminaController : ViewRegister
{
    [Header("Models")] 
    public PlayerStaminaModel model;

    private void Awake()
    {
        model.Init();
    }

    private void Update()
    {
        model.UpdateStamina(Time.deltaTime);
        NotifyObserver();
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
}
