using UnityEngine;

[CreateAssetMenu(fileName = "SkillButtonAction", menuName = "Scriptable Objects/SkillButtonAction")]
public class SkillButtonAction : ScriptableObject
{
    public void ToggleInfoPanel(GameObject infoPanel)
    {
        infoPanel.SetActive(!infoPanel.activeSelf);
    }
}
