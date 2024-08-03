using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStatusUI
{
    public void UpdateUI();
    public void CreateUI(Transform parent);
}
