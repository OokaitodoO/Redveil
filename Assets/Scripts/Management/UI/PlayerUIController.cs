using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerUIController : MonoBehaviour
{
    private PlayerStats _player;

    [Header("UI")]
    public UIHealthBar healthBar;
    public UIStaminaBar staminaBar;
    public UIPotion potion;
    // Start is called before the first frame update
    void Start()
    {
        _player = GameObject.FindWithTag("Player").GetComponent<PlayerStats>();

        healthBar.Init(_player);
        staminaBar.Init(_player);
        potion.Init(_player);
    }
}
