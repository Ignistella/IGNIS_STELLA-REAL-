using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleHUD : MonoBehaviour
{


    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public Slider hpSlider;
    public Slider mpSlider;

    public void SetHUD(Unit unit)
    {
        nameText.text = unit.unitname;
        levelText.text = "Lvl " + unit.unitlevel;

        if (hpSlider != null)
        {
            hpSlider.maxValue = unit.maxHP;
            hpSlider.value = unit.currentHP;
        }

        if (mpSlider != null)
        {
            mpSlider.maxValue = unit.maxMP;
            mpSlider.value = unit.currentMP;
        }
    }

    public void SetHP(int hp)
    {
        if (hpSlider != null)
            hpSlider.value = hp;
    }

    public void SetMP(int mp)
    {
        if (mpSlider != null)
            mpSlider.value = mp;
    }
}
