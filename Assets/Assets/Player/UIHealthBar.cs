using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHealthBar : MonoBehaviour
{
    public Slider healthBar;
    public Slider easeHealthBar;
    public float maxHealth = 100f;
    public float health;
    public float lerpSpeed = .05f;

    void Start()
    {
        health = maxHealth;
    }

    void Update()
    {
        if(healthBar.value != health)
        {
            healthBar.value = health;
        }

        if(Input.GetKeyDown(KeyCode.Q))
        {
            health -= 10;
        }

        if(healthBar.value != easeHealthBar.value)
        {
            easeHealthBar.value = Mathf.Lerp(easeHealthBar.value, health, lerpSpeed);
        }
    }
}
