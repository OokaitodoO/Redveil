using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class VibrateController
{
    private float _duration;
    private float _lowFreq;
    private float _highFreq;

    public VibrateController(float lowFreq, float highFreq, float duration)
    {
        _highFreq = highFreq;
        _lowFreq = lowFreq;
        _duration = duration;
    }
    
    public async void Vibrate()
    {
        if (Gamepad.current != null)
        {
            Gamepad.current.SetMotorSpeeds(_lowFreq, _highFreq);
            await Task.Delay(ConvertSecToMilliSec(_duration));
            StopVibrate();    
        }
    }

    private void StopVibrate()
    {
        Gamepad.current.SetMotorSpeeds(0,0);
    }

    private int ConvertSecToMilliSec(float duration)
    {
        return (int)(duration * 1000);
    }
}
