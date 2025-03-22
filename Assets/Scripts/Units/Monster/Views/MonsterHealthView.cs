using System;
using UnityEngine;
using UnityEngine.UI;

public class MonsterHealthView : MonoBehaviour
{
    [SerializeField] private Image hpBar;
    [SerializeField] private Image hpEffect;
    [SerializeField] private float timeLerp = 0.1f;

    [Header("Canvas")] 
    [SerializeField] private Canvas canvas;

    // [Header("Models")] 
    // [SerializeField] private MonsterHealthModel model;

    [Header("Controller")] 
    [SerializeField] private MonsterHealthController controller;
    
    [Header("For test")] 
    [SerializeField] private MonsterTest monsterTest;

    private void Start()
    {
        if(canvas)
            canvas.worldCamera = Camera.main;
    }

    void Update()
    {
        hpBar.fillAmount = controller.GetCurrentHealth() / controller.GetModel().GetMaxHealth();
        if (!Mathf.Approximately(hpEffect.fillAmount, hpBar.fillAmount))
        {
            hpEffect.fillAmount = Mathf.Lerp(hpEffect.fillAmount, hpBar.fillAmount, timeLerp);
        }  
        //UpdateTestView();
    }

    private void UpdateView()
    {
        hpBar.fillAmount = controller.GetCurrentHealth() / controller.GetModel().GetMaxHealth();
        if (!Mathf.Approximately(hpEffect.fillAmount, hpBar.fillAmount))
        {
            hpEffect.fillAmount = Mathf.Lerp(hpEffect.fillAmount, hpBar.fillAmount, timeLerp);
        }
    }
}
