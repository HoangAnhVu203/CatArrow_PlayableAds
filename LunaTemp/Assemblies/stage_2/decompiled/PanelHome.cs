using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelHome : UICanvas
{
	[Header("Scroll")]
	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private HomeLevelItemUI itemPrefab;

	[Header("Buttons")]
	[SerializeField]
	private Button playButton;

	[Header("Config")]
	[SerializeField]
	private int showNextCount = 4;

	private readonly List<HomeLevelItemUI> items = new List<HomeLevelItemUI>();

	private Coroutine buildCo;

	private void OnEnable()
	{
		if (playButton != null)
		{
			playButton.onClick.RemoveAllListeners();
			playButton.onClick.AddListener(OnPlayClick);
		}
		if (buildCo != null)
		{
			StopCoroutine(buildCo);
		}
		buildCo = StartCoroutine(BuildWhenReady());
	}

	private void OnDisable()
	{
		if (buildCo != null)
		{
			StopCoroutine(buildCo);
			buildCo = null;
		}
		if (playButton != null)
		{
			playButton.onClick.RemoveAllListeners();
		}
	}

	private IEnumerator BuildWhenReady()
	{
		yield return null;
		int waited = 0;
		while ((Singleton<LevelManager>.Instance == null || Singleton<LevelManager>.Instance.GetNormalTotalLevels() <= 0) && waited < 60)
		{
			waited++;
			yield return null;
		}
		BuildLevels();
	}

	private void BuildLevels()
	{
		Clear();
		if (!(Singleton<LevelManager>.Instance == null) && !(itemPrefab == null) && !(content == null))
		{
			int total = Singleton<LevelManager>.Instance.GetNormalTotalLevels();
			int cur = Mathf.Clamp(Singleton<LevelManager>.Instance.GetSavedNormalLevelNumber(), 1, total);
			int maxShow = Mathf.Min(cur + showNextCount, total);
			for (int lv = cur; lv <= maxShow; lv++)
			{
				HomeLevelItemUI it = Object.Instantiate(itemPrefab, content);
				it.name = $"HomeLevel_{lv:000}";
				it.Setup(lv, cur);
				items.Add(it);
				it.transform.SetAsFirstSibling();
			}
			StartCoroutine(FixScrollToBottomNextFrame());
		}
	}

	private IEnumerator FixScrollToBottomNextFrame()
	{
		yield return null;
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		Vector2 p = content.anchoredPosition;
		p.y = 0f;
		content.anchoredPosition = p;
		ScrollRect sr = content.GetComponentInParent<ScrollRect>();
		if ((bool)sr)
		{
			sr.StopMovement();
			sr.verticalNormalizedPosition = 0f;
		}
	}

	private void OnPlayClick()
	{
		Singleton<AudioManager>.Instance.PlayButton();
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.LoadSavedLevel();
		}
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelHome>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelCalendar>();
		Singleton<UIManager>.Instance.CloseUIDirectly<FooterTabBar>();
		Singleton<UIManager>.Instance.OpenUI<PanelGamePlay>();
	}

	private void Clear()
	{
		for (int i = 0; i < items.Count; i++)
		{
			if ((bool)items[i])
			{
				Object.Destroy(items[i].gameObject);
			}
		}
		items.Clear();
	}

	public void SettingBTN()
	{
		Singleton<UIManager>.Instance.OpenUI<PanelSetting>();
		Singleton<AudioManager>.Instance.PlayButton();
	}

	private IEnumerator OffPanel()
	{
		yield return new WaitForSeconds(2f);
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelLoading>();
	}

	public void OpenPanelAds()
	{
		Singleton<AudioManager>.Instance.PlayButton();
		Singleton<UIManager>.Instance.OpenUI<PanelAds>();
	}
}
