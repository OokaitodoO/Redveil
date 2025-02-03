using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStaminaView : MonoBehaviour, IView
{
    [Header("Stamina bar")] 
    public Image staminaBar;
    public Image staminaParticle;
    [Range(0, 1)] public float smoothTime;

    [Header("Model")] 
    private PlayerStaminaModel _model;
    private float _normalSP;

    private void Start()
    {
        //Get model
        _model = GameObject.FindWithTag("Player").GetComponent<PlayerStaminaController>().GetModel();
        
        //Register to controller
        var viewRegister = GameObject.FindWithTag("Player").GetComponent<PlayerStaminaController>();
        viewRegister.Register(this);

        _normalSP = _model.currentStamina / _model.GetMaxStamina();
        staminaBar.fillAmount = _normalSP;
        staminaParticle.fillAmount = _normalSP;
    }

    private void Update()
    {
        staminaBar.fillAmount = _normalSP;
        staminaParticle.fillAmount = Mathf.Lerp(staminaParticle.fillAmount, _normalSP, smoothTime);
    }

    public void Notify()
    {
        _normalSP = _model.currentStamina / _model.GetMaxStamina();
    }
}
