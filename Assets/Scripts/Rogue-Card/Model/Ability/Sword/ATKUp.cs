using UnityEngine;
using UnityEngine.Serialization;

namespace PowerUp.Sword
{
    [CreateAssetMenu(fileName = "ATKUp", menuName = "Scriptable Objects/Rogue-Card/Sword/ATKUp")]
    public class ATKUp : RogueCardAbility
    {
        [SerializeField] [Range(1,100)] private float damageUpPercent;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerAttackingController>();
            player.IncreaseDamage("sword", damageUpPercent);
        }
    }
}
