using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Reset : MonoBehaviour
{
    private enum Type
    {
        Player,
        Boss
    }
    [SerializeField] private Type mType;

    public Transform ResetTransformPoint;
    
    public void ResetStats()
    {
        switch (mType)
        {
            case Type.Player:
                ResetPlayer();
                break;
            case Type.Boss:
                ResetBoss();
                break;
            default:
                break;
        }
        
        //Reset transform
        transform.position = ResetTransformPoint.position;
        transform.rotation = ResetTransformPoint.rotation;
    }

    private void ResetPlayer()
    {
        PlayerMovementController playerMovement = GetComponent<PlayerMovementController>();
        // playerMovement.Reset();
    }

    private void ResetBoss()
    {
        BossLegacy bossLegacy = GetComponent<BossLegacy>();
        bossLegacy.Reset();
    }
}
