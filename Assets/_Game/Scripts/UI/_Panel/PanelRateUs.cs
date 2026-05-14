using UnityEngine;

public class PanelRateUs : UICanvas
{
    public void YesBtn()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.OnRateUsYes();

        UIManager.Instance.CloseUIDirectly<PanelRateUs>();
    }

    public void NoBtn()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.OnRateUsNo();

        UIManager.Instance.CloseUIDirectly<PanelRateUs>();
    }
}
