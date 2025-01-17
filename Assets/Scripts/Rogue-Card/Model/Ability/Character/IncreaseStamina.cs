using UnityEngine;

namespace PowerUp.Character
{
    [CreateAssetMenu(fileName = "IncreaseStamina", menuName = "Scriptable Objects/Rogue-Card/Character/IncreaseStamina")]
    public class IncreaseStamina : RogueCardAbility
    {
        [SerializeField] [Range(1, 50)] private float increaseStamina;
        public override void PowerUp()
        {
            Debug.Log($"Increase player stamina");
        }
    }
}
