using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LayerManage : MonoBehaviour
{
    public static LayerManage instance;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask environmentLayer;
    private void Awake()
    {
        instance = this;
    }

    public LayerMask GetEnemyLayer()
    {
        return enemyLayer;
    }

    public LayerMask GetEnvironLayer()
    {
        return environmentLayer;
    }
}
