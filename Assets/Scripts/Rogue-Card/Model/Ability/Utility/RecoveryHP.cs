using UnityEngine;

namespace PowerUp.Utility
{
    [CreateAssetMenu(fileName = "RecoveryHP", menuName = "Scriptable Objects/Rogue-Card/Utility/RecoveryHP")]
    public class RecoveryHP : RogueCardAbility
    {
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();
            player.Recovery();
        }
    }
}
