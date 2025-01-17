using UnityEngine;

namespace PowerUp.Sword
{
    [CreateAssetMenu(fileName = "ATKUp", menuName = "Scriptable Objects/Rogue-Card/Sword/ATKUp")]
    public class ATKUp : RogueCardAbility
    {
        [SerializeField] [Range(1,50)] private float damageUp;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerAttackingController>();
            player.IncreaseDamage("sword", damageUp);
        }
    }
}
