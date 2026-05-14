using System.Collections;
using UnityEngine;

public class UIBoot : MonoBehaviour
{
	private IEnumerator Start()
	{
		if (Singleton<GameManager>.Instance != null && !Singleton<GameManager>.Instance.IsBootTutorialDone())
		{
			Singleton<GameManager>.Instance.SetLoading(true);
			Singleton<GameManager>.Instance.SetBootTutorial(true);
			Singleton<LevelManager>.Instance.LoadBootLevel0();
			yield return null;
			yield return null;
			Canvas.ForceUpdateCanvases();
			yield break;
		}
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.InitNormalProgressOnly();
		}
		Singleton<UIManager>.Instance.OpenUI<PanelHome>();
		Singleton<UIManager>.Instance.OpenUI<PanelCalendar>();
		Singleton<UIManager>.Instance.OpenUI<PanelLock>();
		Singleton<UIManager>.Instance.OpenUI<FooterTabBar>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelCalendar>();
		yield return null;
		yield return null;
		Canvas.ForceUpdateCanvases();
	}
}
