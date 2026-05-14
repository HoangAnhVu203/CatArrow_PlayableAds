using UnityEngine;

public class PanelSetting : UICanvas
{
	public void CloseUI()
	{
		Object.Destroy(base.gameObject);
	}
}
