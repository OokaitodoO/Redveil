using UnityEngine;

namespace PowerUp.Axe
{
    [CreateAssetMenu(fileName = "BreakArmor", menuName = "Scriptable Objects/Rogue-Card/Axe/BreakArmor")]
    public class BreakArmor : RogueCardAbility
    {
        [SerializeField] [Range(1, 100)] private float percents;
        public override void PowerUp()
        {
            GameObject player = GameObject.FindWithTag("Player");
            BreakAromorAbility ability = player.AddComponent<BreakAromorAbility>();
            ability.SetPercents(percents);
        }
    }
}
