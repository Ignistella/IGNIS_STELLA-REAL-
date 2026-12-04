using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleHUD : MonoBehaviour
{


    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI LifeBarText;
    public Slider hpSlider;
    public Slider mpSlider;

    private int maxHP;

    public void SetHUD(Unit unit)
    {
        nameText.text = unit.unitname;
        levelText.text = "Lvl " + unit.unitlevel;

        maxHP = unit.maxHP;

        if (LifeBarText != null)
        {
            LifeBarText.text = unit.currentHP + "/" + maxHP;
        }

        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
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

        if (LifeBarText != null)
            LifeBarText.text = hp + "/" + maxHP;
    }


    public void SetMP(int mp)
    {
        if (mpSlider != null)
            mpSlider.value = mp;
    }
}
