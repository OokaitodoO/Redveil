using TMPro;
using UnityEngine;

public class SetText : MonoBehaviour
{
    [Header("Models")]
    [SerializeField] private LevelsModel level;
    
    private TextMeshProUGUI _text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (level)
        {
            _text.SetText($"Current floor : {level.GetCurrentFloor()}");
        }    
    }
}
