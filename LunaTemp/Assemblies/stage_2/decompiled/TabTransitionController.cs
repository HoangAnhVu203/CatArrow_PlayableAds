using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class TabTransitionController : MonoBehaviour
{
	public enum Tab
	{
		Lock,
		Home,
		Calendar
	}

	[Header("Panels")]
	[SerializeField]
	private RectTransform panelContainer;

	[SerializeField]
	private GameObject lockPanelGO;

	[SerializeField]
	private GameObject homePanelGO;

	[SerializeField]
	private GameObject calendarPanelGO;

	[Header("Sliders")]
	[SerializeField]
	private UIPanelSlider lockSlider;

	[SerializeField]
	private UIPanelSlider homeSlider;

	[SerializeField]
	private UIPanelSlider calendarSlider;

	[Header("Start")]
	[SerializeField]
	private Tab startTab = Tab.Home;

	private bool busy;

	private Tab current;

	private bool initialized;

	private float PanelWidth
	{
		get
		{
			float w = ((panelContainer != null) ? panelContainer.rect.width : 0f);
			return (w > 1f) ? w : ((float)Screen.width);
		}
	}

	private bool IsBootTutorialPhase()
	{
		if (Singleton<GameManager>.Instance == null)
		{
			return false;
		}
		if (!Singleton<GameManager>.Instance.IsBootTutorialDone())
		{
			return true;
		}
		if (Singleton<GameManager>.Instance.BootTutorialActive)
		{
			return true;
		}
		return false;
	}

	private void Start()
	{
		TryBindExistingInstancesOnly();
		KeepBasePanelsBehindFooter();
		TryInitIfReady();
	}

	public void RefreshAfterUIOpened()
	{
		EnsureAndBindInstances();
		KeepBasePanelsBehindFooter();
		TryInitIfReady(true);
	}

	public void SwitchToLock()
	{
		StartCoroutine(SwitchRoutine(Tab.Lock));
	}

	public void SwitchToHome()
	{
		StartCoroutine(SwitchRoutine(Tab.Home));
	}

	public void SwitchToCalendar()
	{
		StartCoroutine(SwitchRoutine(Tab.Calendar));
	}

	private IEnumerator SwitchRoutine(Tab target)
	{
		if (busy || !initialized || target == current)
		{
			yield break;
		}
		busy = true;
		EventSystem.current?.SetSelectedGameObject(null);
		float w = PanelWidth;
		EnsureActive(current, true);
		EnsureActive(target, true);
		KeepBasePanelsBehindFooter();
		SnapLayoutForCurrent(current, w);
		int curIndex = TabIndex(current);
		int tarIndex = TabIndex(target);
		int delta = tarIndex - curIndex;
		if (current == Tab.Lock)
		{
			if (lockSlider != null)
			{
				lockSlider.Slide(Vector2.zero, new Vector2((float)(-delta) * w, 0f));
			}
		}
		else if (current == Tab.Home)
		{
			if (homeSlider != null)
			{
				homeSlider.Slide(Vector2.zero, new Vector2((float)(-delta) * w, 0f));
			}
		}
		else if (calendarSlider != null)
		{
			calendarSlider.Slide(Vector2.zero, new Vector2((float)(-delta) * w, 0f));
		}
		switch (target)
		{
		case Tab.Lock:
			if (lockSlider != null)
			{
				lockSlider.Slide(new Vector2((float)delta * w, 0f), Vector2.zero);
			}
			break;
		case Tab.Home:
			if (homeSlider != null)
			{
				homeSlider.Slide(new Vector2((float)delta * w, 0f), Vector2.zero);
			}
			break;
		default:
			if (calendarSlider != null)
			{
				calendarSlider.Slide(new Vector2((float)delta * w, 0f), Vector2.zero);
			}
			break;
		}
		float wait = GetDurationForTarget(target);
		yield return new WaitForSecondsRealtime(wait);
		EnsureActive(Tab.Lock, target == Tab.Lock);
		EnsureActive(Tab.Home, target == Tab.Home);
		EnsureActive(Tab.Calendar, target == Tab.Calendar);
		KeepBasePanelsBehindFooter();
		ApplyStartTabSnap(target, w);
		current = target;
		busy = false;
	}

	private void TryInitIfReady(bool force = false)
	{
		if ((!initialized || force) && !(lockPanelGO == null) && !(homePanelGO == null) && !(calendarPanelGO == null) && !(lockSlider == null) && !(homeSlider == null) && !(calendarSlider == null))
		{
			initialized = true;
			current = startTab;
			if (lockPanelGO != null)
			{
				lockPanelGO.SetActive(current == Tab.Lock);
			}
			if (homePanelGO != null)
			{
				homePanelGO.SetActive(current == Tab.Home);
			}
			if (calendarPanelGO != null)
			{
				calendarPanelGO.SetActive(current == Tab.Calendar);
			}
			float w = PanelWidth;
			ApplyStartTabSnap(current, w);
		}
	}

	private void ApplyStartTabSnap(Tab tab, float w)
	{
		switch (tab)
		{
		case Tab.Home:
			if (homeSlider != null)
			{
				homeSlider.Snap(Vector2.zero);
			}
			if (lockSlider != null)
			{
				lockSlider.Snap(new Vector2(0f - w, 0f));
			}
			if (calendarSlider != null)
			{
				calendarSlider.Snap(new Vector2(w, 0f));
			}
			break;
		case Tab.Lock:
			if (lockSlider != null)
			{
				lockSlider.Snap(Vector2.zero);
			}
			if (homeSlider != null)
			{
				homeSlider.Snap(new Vector2(w, 0f));
			}
			if (calendarSlider != null)
			{
				calendarSlider.Snap(new Vector2(2f * w, 0f));
			}
			break;
		default:
			if (calendarSlider != null)
			{
				calendarSlider.Snap(Vector2.zero);
			}
			if (homeSlider != null)
			{
				homeSlider.Snap(new Vector2(0f - w, 0f));
			}
			if (lockSlider != null)
			{
				lockSlider.Snap(new Vector2(-2f * w, 0f));
			}
			break;
		}
	}

	private void SnapLayoutForCurrent(Tab cur, float w)
	{
		ApplyStartTabSnap(cur, w);
	}

	private void EnsureActive(Tab tab, bool on)
	{
		switch (tab)
		{
		case Tab.Lock:
			if (lockPanelGO != null)
			{
				lockPanelGO.SetActive(on);
			}
			break;
		case Tab.Home:
			if (homePanelGO != null)
			{
				homePanelGO.SetActive(on);
			}
			break;
		case Tab.Calendar:
			if (calendarPanelGO != null)
			{
				calendarPanelGO.SetActive(on);
			}
			break;
		}
	}

	private int TabIndex(Tab t)
	{
		int result;
		switch (t)
		{
		default:
			result = 1;
			break;
		case Tab.Home:
			result = 0;
			break;
		case Tab.Lock:
			result = -1;
			break;
		}
		return result;
	}

	private float GetDurationForTarget(Tab t)
	{
		if (t == Tab.Lock && lockSlider != null)
		{
			return lockSlider.Duration;
		}
		if (t == Tab.Home && homeSlider != null)
		{
			return homeSlider.Duration;
		}
		if (t == Tab.Calendar && calendarSlider != null)
		{
			return calendarSlider.Duration;
		}
		return 0.22f;
	}

	private void TryBindExistingInstancesOnly()
	{
		PanelLock lockUI = Object.FindObjectOfType<PanelLock>();
		PanelHome homeUI = Object.FindObjectOfType<PanelHome>();
		PanelCalendar calUI = Object.FindObjectOfType<PanelCalendar>();
		if (lockUI != null)
		{
			lockPanelGO = lockUI.gameObject;
			lockSlider = lockUI.GetComponent<UIPanelSlider>();
		}
		if (homeUI != null)
		{
			homePanelGO = homeUI.gameObject;
			homeSlider = homeUI.GetComponent<UIPanelSlider>();
		}
		if (calUI != null)
		{
			calendarPanelGO = calUI.gameObject;
			calendarSlider = calUI.GetComponent<UIPanelSlider>();
		}
	}

	private void EnsureAndBindInstances()
	{
		if (IsBootTutorialPhase())
		{
			TryBindExistingInstancesOnly();
			return;
		}
		PanelLock lockUI = Singleton<UIManager>.Instance.GetUI<PanelLock>();
		PanelHome homeUI = Singleton<UIManager>.Instance.GetUI<PanelHome>();
		PanelCalendar calUI = Singleton<UIManager>.Instance.GetUI<PanelCalendar>();
		if (lockUI != null)
		{
			lockPanelGO = lockUI.gameObject;
			lockSlider = lockUI.GetComponent<UIPanelSlider>();
		}
		if (homeUI != null)
		{
			homePanelGO = homeUI.gameObject;
			homeSlider = homeUI.GetComponent<UIPanelSlider>();
		}
		if (calUI != null)
		{
			calendarPanelGO = calUI.gameObject;
			calendarSlider = calUI.GetComponent<UIPanelSlider>();
		}
	}

	private void KeepBasePanelsBehindFooter()
	{
		FooterTabBar footer = null;
		if (Singleton<UIManager>.Instance != null && Singleton<UIManager>.Instance.IsUILoaded<FooterTabBar>())
		{
			footer = Singleton<UIManager>.Instance.GetUI<FooterTabBar>();
		}
		if (footer == null)
		{
			footer = Object.FindObjectOfType<FooterTabBar>();
		}
		if (!(footer == null))
		{
			PushPanelBelowFooter(lockPanelGO, footer.transform);
			PushPanelBelowFooter(homePanelGO, footer.transform);
			PushPanelBelowFooter(calendarPanelGO, footer.transform);
		}
	}

	private void PushPanelBelowFooter(GameObject panelGO, Transform footerTransform)
	{
		if (panelGO == null || footerTransform == null)
		{
			return;
		}
		Transform panelTransform = panelGO.transform;
		if (!(panelTransform == footerTransform) && !(panelTransform.parent != footerTransform.parent))
		{
			int footerIndex = footerTransform.GetSiblingIndex();
			int panelIndex = panelTransform.GetSiblingIndex();
			if (panelIndex > footerIndex)
			{
				panelTransform.SetSiblingIndex(footerIndex);
			}
		}
	}
}
