using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "PlayerInputMapping", menuName = "Scriptable Objects/Player/PlayerInputMapping")]
public class PlayerInputModel : ScriptableObject
{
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
}
