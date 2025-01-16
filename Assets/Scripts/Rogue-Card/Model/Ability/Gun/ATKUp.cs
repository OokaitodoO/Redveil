using System.Net;
using UnityEngine;

namespace PowerUp.Gun
{
    [CreateAssetMenu(fileName = "ATKUp", menuName = "Scriptable Objects/Rogue-Card/Gun/ATKUp")]
    public class ATKUp : RogueCardAbility
    {
        [SerializeField] [Range(1, 50)] private float atk;

        public override void PowerUp()
        {
            var gun = GameObject.FindWithTag("Player").GetComponent<PlayerGunController>();
            gun.ATKUp(atk);
        }
    }
}
