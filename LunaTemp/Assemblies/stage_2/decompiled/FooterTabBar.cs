using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FooterTabBar : UICanvas
{
	[Serializable]
	public class Tab
	{
		public Button button;

		public RectTransform root;

		public RectTransform icon;

		public GameObject labelGO;
	}

	[Header("Refs")]
	[SerializeField]
	private RectTransform selection;

	[SerializeField]
	private RectTransform selectionParent;

	[SerializeField]
	private List<Tab> tabs = new List<Tab>();

	[Header("Anim")]
	[SerializeField]
	private float slideDuration = 0.18f;

	[SerializeField]
	private float scaleUp = 1.12f;

	[SerializeField]
	private float scaleDuration = 0.12f;

	[Header("Selection Size")]
	[SerializeField]
	private bool matchTabWidth = true;

	[SerializeField]
	private float selectionWidthPadding = 20f;

	[SerializeField]
	private int defaultIndex = 1;

	[Header("Icon Motion")]
	[SerializeField]
	private float iconMoveUp = 18f;

	[SerializeField]
	private float iconAnimDuration = 0.12f;

	[SerializeField]
	private float iconBaseY = 0f;

	[SerializeField]
	private TabTransitionController tabTransition;

	private int currentIndex = -1;

	private Coroutine slideCo;

	private void Awake()
	{
		for (int i = 0; i < tabs.Count; i++)
		{
			Button b = tabs[i].button;
			if (b != null)
			{
				Navigation navigation = default(Navigation);
				navigation.mode = Navigation.Mode.None;
				Navigation nav = (b.navigation = navigation);
				int idx = i;
				b.onClick.RemoveAllListeners();
				b.onClick.AddListener(delegate
				{
					Select(idx, true);
				});
			}
		}
		AutoBind();
	}

	private void OnEnable()
	{
		AutoBind();
		StartCoroutine(ResetDefaultNextFrame());
	}

	private IEnumerator ResetDefaultNextFrame()
	{
		yield return null;
		Select(defaultIndex, false);
	}

	private void Start()
	{
	}

	public void SelectHome(bool animate)
	{
		Select(1, animate);
	}

	public void Select(int index, bool animate)
	{
		if (tabs == null || tabs.Count == 0)
		{
			return;
		}
		index = Mathf.Clamp(index, 0, tabs.Count - 1);
		if (index == currentIndex)
		{
			return;
		}
		for (int i = 0; i < tabs.Count; i++)
		{
			bool active = i == index;
			if (tabs[i].labelGO != null)
			{
				tabs[i].labelGO.SetActive(active);
			}
			if (tabs[i].icon != null)
			{
				StartCoroutine(AnimateIcon(tabs[i].icon, active));
			}
		}
		Vector2 targetPos = GetSelectionTargetAnchoredPos(tabs[index].root);
		if (matchTabWidth && tabs[index].root != null)
		{
			float w = tabs[index].root.rect.width + selectionWidthPadding;
			Vector2 size = selection.sizeDelta;
			size.x = w;
			selection.sizeDelta = size;
		}
		if (slideCo != null)
		{
			StopCoroutine(slideCo);
		}
		slideCo = StartCoroutine(animate ? SlideTo(targetPos) : SnapTo(targetPos));
		currentIndex = index;
		NotifySwitch(index);
	}

	private Vector2 GetSelectionTargetAnchoredPos(RectTransform tabRoot)
	{
		Vector3 world = tabRoot.TransformPoint(tabRoot.rect.center);
		return new Vector2(selectionParent.InverseTransformPoint(world).x, selection.anchoredPosition.y);
	}

	private IEnumerator SnapTo(Vector2 target)
	{
		selection.anchoredPosition = target;
		yield break;
	}

	private IEnumerator SlideTo(Vector2 target)
	{
		Vector2 start = selection.anchoredPosition;
		float t = 0f;
		while (t < 1f)
		{
			t += Time.unscaledDeltaTime / Mathf.Max(0.0001f, slideDuration);
			float i = EaseOutCubic(t);
			selection.anchoredPosition = Vector2.LerpUnclamped(start, target, i);
			yield return null;
		}
		selection.anchoredPosition = target;
	}

	private float EaseOutCubic(float x)
	{
		x = Mathf.Clamp01(x);
		float a = 1f - x;
		return 1f - a * a * a;
	}

	private IEnumerator AnimateIcon(RectTransform icon, bool active)
	{
		Vector3 startScale = icon.localScale;
		Vector3 targetScale = (active ? (Vector3.one * scaleUp) : Vector3.one);
		Vector2 startPos = icon.anchoredPosition;
		float targetY = (active ? (iconBaseY + iconMoveUp) : iconBaseY);
		Vector2 targetPos = new Vector2(startPos.x, targetY);
		float t = 0f;
		while (t < 1f)
		{
			t += Time.unscaledDeltaTime / Mathf.Max(0.0001f, iconAnimDuration);
			float i = EaseOutCubic(t);
			icon.localScale = Vector3.LerpUnclamped(startScale, targetScale, i);
			icon.anchoredPosition = Vector2.LerpUnclamped(startPos, targetPos, i);
			yield return null;
		}
		icon.localScale = targetScale;
		icon.anchoredPosition = targetPos;
	}

	private void AutoBind()
	{
		if (!(tabTransition != null))
		{
			tabTransition = UnityEngine.Object.FindObjectOfType<TabTransitionController>();
			if (tabTransition == null)
			{
				tabTransition = UnityEngine.Object.FindObjectOfType<TabTransitionController>();
			}
		}
	}

	private void NotifySwitch(int index)
	{
		if (!(tabTransition == null))
		{
			switch (index)
			{
			case 0:
				tabTransition.SwitchToLock();
				break;
			case 1:
				tabTransition.SwitchToHome();
				break;
			case 2:
				tabTransition.SwitchToCalendar();
				break;
			}
		}
	}
}
