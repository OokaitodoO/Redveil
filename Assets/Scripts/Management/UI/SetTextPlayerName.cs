using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SetTextPlayerName : MonoBehaviour
{
    private TextMeshProUGUI _label;
    // Start is called before the first frame update
    void Start()
    {
        _label = GetComponent<TextMeshProUGUI>();
        
        if(_label)
            _label.SetText($"Name : {GameManager.Instance.playerName}");
    }
}
