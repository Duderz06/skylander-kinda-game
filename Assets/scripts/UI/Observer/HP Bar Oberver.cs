using UnityEngine;
using UnityEngine.UI;

public class HPBarOberver : MonoBehaviour
{

    private Image HPBar;
    public PlayerHealthHandler PHH;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        HPBar = GetComponent<Image>();
        PHH = FindAnyObjectByType<PlayerHealthHandler>();

        PHH.OnHealthChanged += UpdateHPBar;

        UpdateHPBar(PHH.Hp, PHH.MaxHp);

    }

    private void OnDestroy()
    {
        PHH.OnHealthChanged -= UpdateHPBar;
    }

    private void UpdateHPBar(float CurrentHP, float MaxHP)
    {
        HPBar.fillAmount = CurrentHP / MaxHP;
    }


}
