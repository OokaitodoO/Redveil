using UnityEngine;

namespace PowerUp.Sword
{
    [CreateAssetMenu(fileName = "ATKSPD", menuName = "Scriptable Objects/Rogue-Card/Sword/ATKSPD")]
    public class ATKSPD : RogueCardAbility
    {
        public override void PowerUp()
        {
            Debug.Log($"Sword ATKSPD");
        }
    }
}
