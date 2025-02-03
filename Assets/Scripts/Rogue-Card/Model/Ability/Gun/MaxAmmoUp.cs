using UnityEngine;

namespace PowerUp.Gun
{
    [CreateAssetMenu(fileName = "MaxAmmoUp", menuName = "Scriptable Objects/Rogue-Card/Gun/MaxAmmoUp")]
    public class MaxAmmoUp : RogueCardAbility
    {
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerGunController>();
            player.MaxAmmoUp(1);
        }
    }
}
