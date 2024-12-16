using System;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class SkillView : MonoBehaviour
{
    [Header("Model")]
    private SkillModel _skillModel;

    [Header("Colors")] 
    [SerializeField] private Color lockColor;
    [SerializeField] private Color unLockColor;
    [SerializeField] private Button backGroundColor;

    private void Awake()
    {
        _skillModel = GetComponent<SkillController>().GetModel();
    }

    private void Start()
    {
        UpdateBtnStatus();
    }

    public void UpdateBtnStatus()
    {
        ColorBlock cb = backGroundColor.colors;
        cb.normalColor = _skillModel.GetIsUnlock() ? unLockColor : lockColor;
        backGroundColor.colors = cb;
    }
}
