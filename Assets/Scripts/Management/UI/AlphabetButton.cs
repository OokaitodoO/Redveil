using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AlphabetButton : MonoBehaviour
{
    [Header("Button setting")]
    public string alphabet;
    public TextMeshProUGUI buttonText;
    [Header("InputFiled Reference")] 
    public TMP_InputField inputField;
    
    // Start is called before the first frame update
    void Start()
    {
        buttonText.SetText(alphabet);
    }

    public void AddAlphabet()
    {
        inputField.text += alphabet;
    }
}
