using UnityEngine;

namespace PowerUp.Character
{
    [CreateAssetMenu(fileName = "IncreaseHP", menuName = "Scriptable Objects/Rogue-Card/Character/IncreaseHP")]
    public class IncreaseHP : RogueCardAbility
    {
        [SerializeField] [Range(1, 100)] private float percents;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerHealthController>();
            player.IncreaseMaxHP(percents);
        }
    }
}
