using UnityEngine;

namespace PowerUp.Character
{
    [CreateAssetMenu(fileName = "MoveSpeed", menuName = "Scriptable Objects/Rogue-Card/Character/MoveSpeed")]
    public class MoveSpeed : RogueCardAbility
    {
        [SerializeField] [Range(1, 50)] private float speed;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerMovementController>();
            player.movementModel.IncreaseMoveSpeedPercents(speed);
        }
    }
}
