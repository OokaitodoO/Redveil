using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    /*[Header("Time recorder")]
    public TMP_Text showTimeRecorded;
    public TriggerStartBossFight _trigger;
    private int _seconds;
    private int _minutes;
    private int _hours;
    private int _timeIndex;
    public float time
    {
        get
        {
            return _trigger.TimeRecord;
        }
    }

    [Header("Player magazine")] 
    public TMP_Text _textMagazine;
    private PlayerController _player;
    
    // Start is called before the first frame update
    void Start()
    {
        showTimeRecorded.text = "0 : 0 : 0";
        
        //Find get Object
        if (!_player)
        {
            _player = FindObjectOfType<PlayerController>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTimeRecord();
        UpdateMagazine();
    }

    public void UpdateTimeRecord()
    {
        if (_trigger.IsTimerStart)
        {
            _timeIndex = (int)_trigger.TimeRecord / 3600;
            _hours = _timeIndex;
            _timeIndex = ((int)_trigger.TimeRecord % 3600) / 60;
            _minutes = _timeIndex;
            _timeIndex = ((int)_trigger.TimeRecord % 3600) % 60;
            _seconds = _timeIndex;
            
            showTimeRecorded.text = $"{_hours} : {_minutes} : {_seconds}";
        }
    }

    public void UpdateMagazine()
    {
        if (_player.IsReloading)
        {
            //Show now is reloading
            _textMagazine.SetText($"Reloading");
            return;
        }
        else
        {
            if (_player.CurrentMagazine > 0)
            {
                //Show ammo left amount
                _textMagazine.SetText($"{_player.CurrentMagazine}");
            }
            else if (_player.CurrentMagazine <= 0)
            {
                //No ammo
                _textMagazine.SetText($"No ammo");
            }    
        }
    }*/
}
