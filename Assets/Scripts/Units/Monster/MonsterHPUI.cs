using UnityEngine;
using UnityEngine.UI;

public class MonsterHPUI : MonoBehaviour
{
    [SerializeField] private Image hpBar;
    [SerializeField] private Image hpEffect;

    [Header("For test")] 
    [SerializeField] private MonsterTest monsterTest;
    

    // Update is called once per frame
    void Update()
    {
        hpBar.fillAmount = monsterTest.Health / 100;
        if (!Mathf.Approximately(hpEffect.fillAmount, hpBar.fillAmount))
        {
            hpEffect.fillAmount = Mathf.Lerp(hpEffect.fillAmount, hpBar.fillAmount, 0.1f);
        }
    }
}
