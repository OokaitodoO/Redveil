using System;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthView : MonoBehaviour, IView
{
    [Header("Health bar")]
    public Image hpBar;
    public Image hpBarParticle;
    public float smoothTime;
    
    private PlayerHealthModel _model;
    private float _hpBarValue;

    private void Start()
    {
        _model = GameObject.FindWithTag("Player").GetComponent<PlayerHealthModel>();
        
        _hpBarValue = _model.currentHP;
        hpBarParticle.fillAmount = _model.currentHP / _model.MAXHP; 
        hpBar.fillAmount = _model.currentHP / _model.MAXHP;
    }

    public void Notify()
    {
        hpBarParticle.fillAmount = _model.currentHP / _model.MAXHP;
        _hpBarValue = Mathf.Lerp(_hpBarValue, _model.currentHP, smoothTime);
    }
    
    
}
