public class PanelRateUs : UICanvas
{
	public void YesBtn()
	{
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.OnRateUsYes();
		}
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelRateUs>();
	}

	public void NoBtn()
	{
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.OnRateUsNo();
		}
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelRateUs>();
	}
}
