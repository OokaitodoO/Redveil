using UnityEngine;

namespace PowerUp.Axe
{
    [CreateAssetMenu(fileName = "DashDistance", menuName = "Scriptable Objects/Rogue-Card/Axe/DashDistance")]
    public class DashDistance : RogueCardAbility
    {
        [SerializeField] [Range(1,100)] private float perccents;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player");
            var ability = player.AddComponent<DashDistanceAbility>();
            ability.SetPercents(perccents);
        }
    }
}
