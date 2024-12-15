using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "TriggerTransition", menuName = "Scriptable Objects/TriggerTransition")]
public class TriggerTransition : ScriptableObject
{
    [SerializeField] private GameObject transitionPrefab;

    private GameObject _gameObject;
    
    public void StartTransition()
    {
        _gameObject = Instantiate(transitionPrefab);
    }

    public void DestroyObj()
    {
        Destroy(_gameObject);
    }
}
