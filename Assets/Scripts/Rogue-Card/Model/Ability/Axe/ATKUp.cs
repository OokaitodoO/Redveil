using UnityEngine;
using UnityEngine.Serialization;

namespace PowerUp.Axe
{
    [CreateAssetMenu(fileName = "ATKUp", menuName = "Scriptable Objects/Rogue-Card/Axe/ATKUp")]
    public class ATKUp : RogueCardAbility
    {
        [SerializeField] [Range(1,100)] private float percents;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerAttackingController>();
            player.IncreaseDamage("axe", percents);
        }
    }
}
