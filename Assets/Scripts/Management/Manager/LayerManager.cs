using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LayerManager : MonoBehaviour
{
    public static LayerManager instance;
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
