using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "PlayerInputMapping", menuName = "Scriptable Objects/Player/PlayerInputMapping")]
public class PlayerInputModel : ScriptableObject
{
    private void OnValidate()
    {
        EnableInput();
    }

    [SerializeField] private bool _enableInput;
    public bool enableInput {
        get
        { return _enableInput; }
        private set { _enableInput = value; }
    }
    [Header("Character control")]
    public  InputActionReference actionMoveControl;
    public  InputActionReference actionRolling;
    public  InputActionReference actionRunning;
    public  InputActionReference actionJumping;
    public  InputActionReference actionChangeWeapon;
    public  InputActionReference actionLightAtk;
    public  InputActionReference actionHeavyAtk;
    public  InputActionReference actionHealing;
    public  InputActionReference actionTapAndHold;
    public  InputActionReference actionShoot;
    public  InputActionReference actionAim;
    public  InputActionReference actionLockTarget;

    public void EnableInput()
    {
        enableInput = true;
    }

    public void DisableInput()
    {
        enableInput = false;
    }

    public void ToggleInput()
    {
        _enableInput = !_enableInput;
    }
}
