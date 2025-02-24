using System;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.UIElements;

public class MonsterDamageInTime : MonoBehaviour
{
    [Header("Models")]
    [SerializeField] private MonsterAttackModel model;

    [Header("Reference")] 
    [SerializeField] private GameObject attackTransform;

    [Header("Variable")] 
    private bool _isRunning;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackTransform.SetActive(false);
    }

    public void EnableDamaging()
    {
        attackTransform.SetActive(true);
    }

    public void DisableDamaging()
    {
        attackTransform.SetActive(false);
    }

    public MonsterAttackModel GetModel()
    {
        return model;
    }
}
