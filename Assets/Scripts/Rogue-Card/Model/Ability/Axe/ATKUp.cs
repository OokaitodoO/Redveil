using UnityEngine;

namespace PowerUp.Axe
{
    [CreateAssetMenu(fileName = "ATKUp", menuName = "Scriptable Objects/Rogue-Card/Axe/ATKUp")]
    public class ATKUp : RogueCardAbility
    {
        [SerializeField] [Range(1,50)] private float damage;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerAttackingController>();
            player.IncreaseDamage("axe", damage);
        }
    }
}
