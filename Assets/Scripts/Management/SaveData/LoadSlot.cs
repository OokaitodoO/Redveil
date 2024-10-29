using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadSlot : MonoBehaviour
{
    public bool isExist;
    public Button button;
    public TextMeshProUGUI slotName;
    public int slotNumber;

    private void Start()
    {
        if (isExist)
        {
            button.interactable = true;
            //Show player's name on saved slot
            if (PlayerPrefs.HasKey("SavedSlot"+slotNumber+"_Name"))
            {
                slotName.SetText(PlayerPrefs.GetString("SavedSlot"+slotNumber+"_Name"));
            }
        }
        else
        {
            button.interactable = false;
            slotName.SetText($"Empty Slot");
        }
    }
}
