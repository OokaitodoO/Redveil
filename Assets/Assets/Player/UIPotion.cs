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
        /*potion = maxPotion;*/
    }
    
    public void Init(PlayerStats player)
    {
        _playerStats = player;
    }

    void Update()
    {
        potion = _playerStats.Potion * 25;
        Debug.Log($"PotionUI value : {potion}\nPlayer potion : {_playerStats.Potion}\nPlayer max potion : {_playerStats.stats.healingPotion}");
        
        if (potionBar.value != potion)
        {
            potionBar.value = potion;
        }
        
        if (potionBar.value != easePotionBar.value)
        {
            easePotionBar.value = Mathf.Lerp(easePotionBar.value, potion, lerpSpeed);
        }
    }
}
