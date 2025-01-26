using UnityEngine;

namespace PowerUp.Sword
{
    [CreateAssetMenu(fileName = "LifeSteal", menuName = "Scriptable Objects/Rogue-Card/Sword/LifeSteal")]
    public class LifeSteal : RogueCardAbility
    {
        [SerializeField] [Range(1, 100)] private float percents;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player");
            var comp = player.AddComponent<LifeStealAbility>();
            comp.SetPercents(percents);
        }
    }
}
