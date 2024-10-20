using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPotion : MonoBehaviour
{
    public Slider potionBar;
    public Slider easePotionBar;
    public float maxPotion = 100f;
    public float potion;
    public float lerpSpeed = .05f;

    void Start()
    {
        potion = maxPotion;
    }

    void Update()
    {
        if (potionBar.value != potion)
        {
            potionBar.value = potion;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            potion -= 30;
        }

        if (potionBar.value != easePotionBar.value)
        {
            easePotionBar.value = Mathf.Lerp(easePotionBar.value, potion, lerpSpeed);
        }
    }
}
