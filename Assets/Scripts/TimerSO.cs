using System;
using UnityEngine;

public class TimerSO
{
    private float _timeToAction;
    private float _timer;
    private bool _isTimer;

    private Action _actionHandler;
    
    public TimerSO(float timer)
    {
        _timeToAction = timer;
        _isTimer = false;
    }

    public void UpdateTimer(float deltaTime)
    {
        if(!_isTimer) return;
        
        _timer += deltaTime;
        if (_timer >= _timeToAction)
        {
            Execute();
            Debug.Log("Execute");
        }
    }

    public void Register(Action method)
    {
        _actionHandler += method;
    }

    public void Execute()
    {
        _isTimer = false;
        _timer = 0;
        _actionHandler?.Invoke();
    }

    /// <summary>
    /// Start time countdown but if call this method while time counting will reset counting time.
    /// </summary>
    public void StartTime()
    {
        if (!_isTimer)
        {
            _isTimer = true;
        }
        else
        {
            _timer = 0;
        }
    }

    public void ResetClock()
    {
        _timer = 0;
    }

    public void StopTime()
    {
        _isTimer = false;
        _timer = 0;
    }

    public void SetTimeToAction(float Time)
    {
        _timeToAction = Time;
    }
}
