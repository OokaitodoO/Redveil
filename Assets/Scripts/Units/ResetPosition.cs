using UnityEngine;

public class ResetPosition : MonoBehaviour
{
    [Header("Original position")]
    public Transform originPos;

    /// <summary>
    /// Reset gameobject position to original psotion.
    /// </summary>
    public void ResetPos()
    {
        transform.SetPositionAndRotation(originPos.position, originPos.rotation);
    }
}
