using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPotion : MonoBehaviour
{
    public Slider potionBar;
    public Slider easePotionBar;
    public float lerpSpeed = .05f;

    private float maxPotion = 100f;
    private float potion;
    private PlayerStats _playerStats;
    void Start()
    {
        potion = maxPotion;
    }
    
    public void Init(PlayerStats player)
    {
        _playerStats = player;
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
