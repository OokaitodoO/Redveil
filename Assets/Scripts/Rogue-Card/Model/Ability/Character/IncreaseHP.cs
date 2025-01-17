using UnityEngine;

namespace PowerUp.Character
{
    [CreateAssetMenu(fileName = "IncreaseHP", menuName = "Scriptable Objects/Rogue-Card/Character/IncreaseHP")]
    public class IncreaseHP : RogueCardAbility
    {
        [SerializeField] [Range(1, 50)] private float increaseHP;
        public override void PowerUp()
        {
            Debug.Log($"Increase player HP");
        }
    }
}
