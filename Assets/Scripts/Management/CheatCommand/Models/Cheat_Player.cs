using System;
using Unity.Cinemachine;
using UnityEngine;

public class Cheat_Player : CheatCommand
{
    private PlayerHealthController _healthController;
    private PlayerStaminaController _staminaController;
    private PlayerGunController _gunController;

    private CheatCodeController _controller;
    
    public Cheat_Player(CheatCodeController controller)
    {
        _controller = controller;
        if (GameObject.FindWithTag("Player"))
        {
            _healthController = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();    
            _staminaController = GameObject.FindWithTag("Player").GetComponent<PlayerStaminaController>();
            _gunController = GameObject.FindWithTag("Player").GetComponent<PlayerGunController>();
        }
        
    }
    
    public override string CommandName => "player";
    public override void Execute(string param)
    {
        _controller.AddLog($"[X] Missing 2nd param! (Player_{param.ToLower()}_[2nd param])");
    }

    public override void Execute(string param, string param2)
    {
        if (param.ToLower() == "health") //Player health control
        {
            _controller.AddLog($"Cheat player health with {param2}");
            
            if (param2.ToLower() == "reset") //reset health and potion
            {
                _healthController.Recovery();    
                _healthController.ResetCurrentPotion();
            }
            else if (param2.ToLower() == "disable") //disable player's health controller
            {
                _healthController.enabled = false;
            }
            else if (param2.ToLower() == "enable") //enable player's health controller
            {
                _healthController.enabled = true;
            }
        }
        else if (param.ToLower() == "stamina") //Player stamina controller
        {
            _controller.AddLog($"Cheat player stamina with {param2}");
            
            if (param2.ToLower() == "disable") //disable player's stamina controller
            {
                _staminaController.enabled = false;
            }
            else if (param2.ToLower() == "enable") //enable player's health controller
            {
                _staminaController.enabled = true;
            }
        }
        else if (param.ToLower() == $"gun with {param2}") //Player gun controller
        {
            _controller.AddLog($"Cheat player gun with {param2}");

            if (param2.ToLower() == "reset") //Reset ammo amount and reload conter
            {
                _gunController.ResetAmmoAmount();
            }
        }
        else
        {
            _controller.AddLog($"[X] Unknown command!");
        }
    }
}
