using System;
using System.Collections;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthView : MonoBehaviour, IView
{
    [Header("Health bar")]
    public Image hpBar;
    public Image hpBarParticle;
    [Range(0,1)] public float smoothTime;
    
    private HealthModel _model;
    private float _normalHP;

    private void Start()
    {
        _model = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>().GetModel();

        var viewRegister = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();
        viewRegister.Register(this);

        _normalHP = _model.currentHP / _model.GetMaxHP();
        hpBar.fillAmount = _normalHP;
        hpBarParticle.fillAmount = _normalHP; 
    }

    private void Update()
    {
        hpBar.fillAmount = _normalHP;
        hpBarParticle.fillAmount = Mathf.Lerp(hpBarParticle.fillAmount, _normalHP, smoothTime);
    }

    public void Notify()
    {
        _normalHP = _model.currentHP / _model.GetMaxHP();
    }
}
