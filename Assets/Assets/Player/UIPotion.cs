using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPotion : MonoBehaviour, IView
{
    public Slider potionBar;
    public Slider easePotionBar;
    public float lerpSpeed = .05f;

    private float maxPotion = 100f;
    private PlayerHealthController _controller;
    
    void Start()
    {
        _controller = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();
        _controller.Register(this);

        //Set max value
        potionBar.maxValue = _controller.MaxPotion;
        easePotionBar.maxValue = _controller.MaxPotion;
        
        //Set value
        potionBar.value = _controller.potionAmount;
    }

    void Update()
    {
        easePotionBar.value = Mathf.Lerp(easePotionBar.value, potionBar.value, lerpSpeed);
    }

    public void Notify()
    {
        potionBar.value = _controller.potionAmount;
        
        //Set max value
        potionBar.maxValue = _controller.MaxPotion;
        easePotionBar.maxValue = _controller.MaxPotion;
        
        //Set value
        potionBar.value = _controller.potionAmount;
    }
}
