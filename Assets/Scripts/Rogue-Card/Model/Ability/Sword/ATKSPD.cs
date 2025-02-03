using UnityEngine;

namespace PowerUp.Sword
{
    [CreateAssetMenu(fileName = "ATKSPD", menuName = "Scriptable Objects/Rogue-Card/Sword/ATKSPD")]
    public class ATKSPD : RogueCardAbility
    {
        [SerializeField] [Range(1,100)] private float percents;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerAttackingController>();
            player.ATKSPDUp(percents);
        }
    }
}
