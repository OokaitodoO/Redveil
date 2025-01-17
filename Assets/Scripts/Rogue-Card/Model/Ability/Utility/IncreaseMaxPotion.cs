using UnityEngine;

namespace PowerUp.Utility
{
    [CreateAssetMenu(fileName = "IncreaseMaxPotion", menuName = "Scriptable Objects/Rogue-Card/Utility/IncreaseMaxPotion")]
    public class IncreaseMaxPotion : RogueCardAbility
    {
        [SerializeField] [Range(1, 3)] private int maxPotion;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();
            player.IncreaseMaxPotion(maxPotion);
        }
    }
}
