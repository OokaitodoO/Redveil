using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MonsterHealthController))]
public class DumbHealingMonster : MonoBehaviour
{
    private MonsterHealthController _controller;
    private bool _isDelaying;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _isDelaying = false;
        _controller = GetComponent<MonsterHealthController>();
    }

    public void StartHealing()
    {
        if (!_isDelaying)
        {
            StartCoroutine(nameof(DelayForHealing));
        }
        else
        {
            CancelHealing();
        }
    }

    public void CancelHealing()
    {
        StopCoroutine(nameof(DelayForHealing));
        StartCoroutine(nameof(DelayForHealing));
    }

    private IEnumerator DelayForHealing()
    {
        _isDelaying = true;
        yield return new WaitForSeconds(2.5f);
        _controller.SetCurrentHealth(_controller.GetModel().GetMaxHealth());
        _isDelaying = false;
    }

    public bool GetIsDelay()
    {
        return _isDelaying;
    }
}
