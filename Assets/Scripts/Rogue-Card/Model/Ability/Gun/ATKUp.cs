using System.Net;
using UnityEngine;
using UnityEngine.Serialization;

namespace PowerUp.Gun
{
    [CreateAssetMenu(fileName = "ATKUp", menuName = "Scriptable Objects/Rogue-Card/Gun/ATKUp")]
    public class ATKUp : RogueCardAbility
    {
        [SerializeField] [Range(1, 100)] private float percent;

        public override void PowerUp()
        {
            var gun = GameObject.FindWithTag("Player").GetComponent<PlayerGunController>();
            gun.ATKUp(percent);
        }
    }
}
