using UnityEngine;

namespace PowerUp.Axe
{
    [CreateAssetMenu(fileName = "BreakArmor", menuName = "Scriptable Objects/Rogue-Card/Axe/BreakArmor")]
    public class BreakArmor : RogueCardAbility
    {
        public override void PowerUp()
        {
            Debug.Log($"Axe break armor increase");
        }
    }
}
