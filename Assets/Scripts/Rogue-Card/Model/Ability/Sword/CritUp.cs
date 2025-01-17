using UnityEngine;

namespace PowerUp.Sword
{
    [CreateAssetMenu(fileName = "CritUp", menuName = "Scriptable Objects/Rogue-Card/Sword/CritUp")]
    public class CritUp : RogueCardAbility
    {
        public override void PowerUp()
        {
            Debug.Log($"Sword critical rate up");
        }
    }
}
