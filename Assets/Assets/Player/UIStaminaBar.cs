using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIStaminaBar : MonoBehaviour
{
    public Slider staminaBar;
    public Slider easeStaminaBar;
    public float lerpSpeed = .05f;

    private float maxStamina = 100f;
    private float stamina;
    private PlayerStats _playerStats;
    void Start()
    {
        maxStamina = _playerStats.stats.MAXSTAMINA;
        stamina = maxStamina;
    }

    public void Init(PlayerStats player)
    {
        _playerStats = player;
    }

    void Update()
    {
        stamina = _playerStats.Stamina;
        
        if(staminaBar.value != stamina)
        {
            staminaBar.value = stamina;
        }

        /*if(Input.GetKeyDown(KeyCode.E))
        {
            stamina -= 10;
        }*/

        if(staminaBar.value != easeStaminaBar.value)
        {
            easeStaminaBar.value = Mathf.Lerp(easeStaminaBar.value, stamina, lerpSpeed);
        }
    }
}
