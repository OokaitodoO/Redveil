using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHealthBar : MonoBehaviour
{
    public Slider healthBar;
    public Slider easeHealthBar;
    public float lerpSpeed = .05f;
    
    private PlayerStats playerStats;
    private float health;
    private float maxHealth = 100f;

    void Start()
    {
        maxHealth = playerStats.stats.MAXHEALTH;
        health = maxHealth;
    }

    public void Init(PlayerStats player)
    {
        playerStats = player;
    }

    void Update()
    {
        health = playerStats.Health;
        
        if(healthBar.value != health)
        {
            healthBar.value = health;
        }
        if(healthBar.value != easeHealthBar.value)
        {
            easeHealthBar.value = Mathf.Lerp(easeHealthBar.value, health, lerpSpeed);
        }
    }
}
