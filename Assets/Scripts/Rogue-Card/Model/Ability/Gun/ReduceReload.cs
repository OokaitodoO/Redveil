using UnityEngine;

namespace PowerUp.Gun
{
    [CreateAssetMenu(fileName = "ReduceReload", menuName = "Scriptable Objects/Rogue-Card/Gun/ReduceReload")]
    public class ReduceReload : RogueCardAbility
    {
        public override void PowerUp()
        {
            Debug.Log($"Reduce reload");       
        }
    }
}
