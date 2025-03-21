using UnityEngine;
using UnityEngine.Events;

public class PlayerKnockController : MonoBehaviour
{
    [SerializeField] private UnityEvent onKnocking;
    
    private int _knockingCount;
    private readonly int _maxCount = 6;
    
    public void IncreaseCount(int value)
    {
        int possible = _knockingCount + value;
        if (possible < _maxCount)
        {
            _knockingCount = possible;
        }
        else
        {
            //Trigger knocking here
            onKnocking?.Invoke();
            _knockingCount = 0;
        }
    }
}
