using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIStaminaBar : MonoBehaviour
{
    public Slider staminaBar;
    public Slider easeStaminaBar;
    public float maxStamina = 100f;
    public float stamina;
    public float lerpSpeed = .05f;

    void Start()
    {
        stamina = maxStamina;
    }

    void Update()
    {
        if(staminaBar.value != stamina)
        {
            staminaBar.value = stamina;
        }

        if(Input.GetKeyDown(KeyCode.E))
        {
            stamina -= 10;
        }

        if(staminaBar.value != easeStaminaBar.value)
        {
            easeStaminaBar.value = Mathf.Lerp(easeStaminaBar.value, stamina, lerpSpeed);
        }
    }
}
