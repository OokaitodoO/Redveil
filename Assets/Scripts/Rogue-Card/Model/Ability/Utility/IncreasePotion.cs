using UnityEngine;
using UnityEngine.Windows;

namespace PowerUp.Utility
{
    [CreateAssetMenu(fileName = "IncreasePotion", menuName = "Scriptable Objects/Rogue-Card/Utility/IncreasePotion")]
    public class IncreasePotion : RogueCardAbility
    {
        [SerializeField] [Range(1, 3)] private int potionAmount;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();
            player.IncreasePotion(potionAmount);
        }
    }
}
