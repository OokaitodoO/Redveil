using UnityEngine;

namespace PowerUp.Gun
{
    [CreateAssetMenu(fileName = "DoubleShot", menuName = "Scriptable Objects/Rogue-Card/Gun/DoubleShot")]
    public class DoubleShot : RogueCardAbility
    {
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player");
            player.AddComponent<DoubleShotAbility>();
        }
    }
}
