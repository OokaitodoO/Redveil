using System;
using UnityEngine;

public class SkillController : MonoBehaviour
{
    [Header("Model")] 
    [SerializeField] private SkillModel model;

    private SkillView _view;

    private void Awake()
    {
        _view = GetComponent<SkillView>();
    }

    public void UnlockSkill()
    {
        model.UnLock();
        _view.UpdateBtnStatus();
    }

    public SkillModel GetModel()
    {
        return model;
    }
}
