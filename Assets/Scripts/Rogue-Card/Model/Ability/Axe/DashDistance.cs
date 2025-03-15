using UnityEngine;
using UnityEngine.Serialization;

namespace PowerUp.Axe
{
    [CreateAssetMenu(fileName = "DashDistance", menuName = "Scriptable Objects/Rogue-Card/Axe/DashDistance")]
    public class DashDistance : RogueCardAbility
    {
        [FormerlySerializedAs("perccents")] [SerializeField] [Range(1,100)] private float percents;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player");
            var ability = player.AddComponent<DashDistanceAbility>();
            ability.SetPercents(percents);
        }
    }
}
