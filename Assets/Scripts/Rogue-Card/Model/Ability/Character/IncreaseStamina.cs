using UnityEngine;
using UnityEngine.Serialization;

namespace PowerUp.Character
{
    [CreateAssetMenu(fileName = "IncreaseStamina", menuName = "Scriptable Objects/Rogue-Card/Character/IncreaseStamina")]
    public class IncreaseStamina : RogueCardAbility
    {
        [SerializeField] [Range(1, 100)] private float percents;
        public override void PowerUp()
        {
            var player = GameObject.FindWithTag("Player").GetComponent<PlayerStaminaController>();
            player.PowerUpIncreaseStamina(percents);
        }
    }
}
