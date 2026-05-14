using UnityEngine;

public class PanelAds : UICanvas
{
	public void DestroyUI()
	{
		Object.Destroy(base.gameObject);
	}
}
