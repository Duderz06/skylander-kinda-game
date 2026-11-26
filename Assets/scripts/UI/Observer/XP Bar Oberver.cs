using UnityEngine;
using UnityEngine.UI;

public class XPBarOberver : MonoBehaviour
{

    private Image XPBar;
    public UpgradeHandler UH;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        XPBar = GetComponent<Image>();
        UH = FindAnyObjectByType<UpgradeHandler>();

        UH.OnXPChanged += UpdateXPBar;

        UpdateXPBar(UH.XPGained, UH.EXPNeededPerLevel[UH.Level]);

    }

    private void OnDestroy()
    {
        UH.OnXPChanged -= UpdateXPBar;
    }


    private void UpdateXPBar(float CurrentXP, float NeededXP)
    {
        if (UH.Level != 0)
        {
            XPBar.fillAmount = (CurrentXP - UH.EXPNeededPerLevel[UH.Level - 1]) /(UH.EXPNeededPerLevel[UH.Level] - UH.EXPNeededPerLevel[UH.Level - 1]);
        }

        else
        {
            XPBar.fillAmount = CurrentXP / NeededXP;
        }
    }



}
