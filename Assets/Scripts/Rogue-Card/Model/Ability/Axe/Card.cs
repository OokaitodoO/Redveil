using UnityEngine;

namespace PowerUp.Axe
{
    [CreateAssetMenu(fileName = "Card", menuName = "Scriptable Objects/Rogue-Card/Axe/Card")]
    public class Card : RogueCardAbility
    {
        public override void PowerUp()
        {
            Debug.Log($"3rd card power up");
        }
    }
}
