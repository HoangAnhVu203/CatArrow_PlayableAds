using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PanelGamePlay : UICanvas
{
	private const string PREF_FREE_HINT_COUNT = "FREE_HINT_COUNT";

	private const string PREF_POST_FREE_HINT_STEP = "POST_FREE_HINT_STEP";

	private const int DEFAULT_FREE_HINT_COUNT = 3;

	private const string PREF_FREE_ERASE_COUNT = "FREE_ERASE_COUNT";

	private const string PREF_POST_FREE_ERASE_STEP = "POST_FREE_ERASE_STEP";

	private const string PREF_ERASE_TUTORIAL_DONE = "ERASE_TUTORIAL_DONE";

	private const int DEFAULT_FREE_ERASE_COUNT = 1;

	[Header("UI - Level")]
	[SerializeField]
	private Text levelText;

	[Header("UI - Heart")]
	[SerializeField]
	private List<Image> heartIcons;

	[Header("UI - Hint")]
	[SerializeField]
	private Sprite hintDepletedSprite;

	private List<LineRenderer> previewLines = new List<LineRenderer>();

	private GridWavyLineMesh hintedLine;

	private GridWavyLineMesh hintLockedLine;

	private Coroutine hintUnlockCR;

	private LineRenderer hintPathLR;

	private Button hintButton;

	private Image hintButtonIcon;

	private Image hintCountBadgeImage;

	private Text hintCountTextLegacy;

	private TMP_Text hintCountTextTMP;

	private Sprite hintDefaultSprite;

	[Header("UI - Erase")]
	[SerializeField]
	private Sprite eraseDepletedSprite;

	[SerializeField]
	private GameObject eraseTutorialHandPrefab;

	private Button eraseButton;

	private Image eraseButtonIcon;

	private Image eraseCountBadgeImage;

	private Text eraseCountTextLegacy;

	private TMP_Text eraseCountTextTMP;

	private Sprite eraseDefaultSprite;

	private GameObject eraseTutorialHandInstance;

	private Transform eraseTutorialTextRoot;

	private Coroutine cameraMoveCR;

	[Header("Camera Focus")]
	[SerializeField]
	private float cameraFocusDuration = 0.35f;

	[SerializeField]
	private AnimationCurve cameraFocusEase = null;

	private void OnEnable()
	{
		if (Singleton<GameManager>.Instance != null)
		{
			Singleton<GameManager>.Instance.OnHeartChanged += HandleHeartChanged;
			Singleton<GameManager>.Instance.OnShowPathChanged += HandleShowPathChanged;
			Singleton<GameManager>.Instance.OnHintChanged += HandleHintChanged;
			Singleton<GameManager>.Instance.OnHintTargetConsumed += HandleHintTargetConsumed;
			Singleton<GameManager>.Instance.OnEraseChanged += HandleEraseChanged;
			Singleton<GameManager>.Instance.OnEraseConsumed += HandleEraseConsumed;
		}
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.OnLevelLoaded += HandleLevelLoaded;
		}
		RefreshAll();
	}

	private void OnDisable()
	{
		if (Singleton<GameManager>.Instance != null)
		{
			Singleton<GameManager>.Instance.OnHeartChanged -= HandleHeartChanged;
			Singleton<GameManager>.Instance.OnShowPathChanged -= HandleShowPathChanged;
			Singleton<GameManager>.Instance.OnHintChanged -= HandleHintChanged;
			Singleton<GameManager>.Instance.OnHintTargetConsumed -= HandleHintTargetConsumed;
			Singleton<GameManager>.Instance.OnEraseChanged -= HandleEraseChanged;
			Singleton<GameManager>.Instance.OnEraseConsumed -= HandleEraseConsumed;
		}
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.OnLevelLoaded -= HandleLevelLoaded;
		}
		StopHintTracking();
		StopCameraFocus();
		HideEraseTutorialHand();
		SetEraseTutorialTextVisible(false);
		ClearHintVisual();
	}

	private void RefreshAll()
	{
		if (Singleton<GameManager>.Instance != null)
		{
			HandleHeartChanged(Singleton<GameManager>.Instance.CurrentHeart, Singleton<GameManager>.Instance.MaxHeart);
		}
		if (Singleton<LevelManager>.Instance != null)
		{
			HandleLevelLoaded(Singleton<LevelManager>.Instance.CurrentLevelNumber, Singleton<LevelManager>.Instance.TotalLevels);
		}
		RefreshHintUI();
		RefreshEraseUI();
	}

	private void HandleHeartChanged(int current, int max)
	{
		if (heartIcons == null || heartIcons.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < heartIcons.Count; i++)
		{
			if (!(heartIcons[i] == null))
			{
				heartIcons[i].enabled = i < current;
			}
		}
	}

	private void HandleLevelLoaded(int levelNumber, int total)
	{
		if (!(levelText == null))
		{
			levelText.text = $"Level {levelNumber}";
		}
	}

	public void RePlayBTN()
	{
		Singleton<LevelManager>.Instance.ReplayLevel();
		Singleton<AudioManager>.Instance.PlayButton();
		AdService.ShowInterstitial(delegate
		{
			Debug.Log("Ad closed → resume after ad");
		}, delegate
		{
			Debug.Log("No ad → alternate flow");
		});
	}

	public void OpenSetiingUI()
	{
		Singleton<UIManager>.Instance.OpenUI<PanelSetting>();
		Singleton<AudioManager>.Instance.PlayButton();
	}

	public void OnEraseButtonClick()
	{
		if (!CanClickEraseButton())
		{
			return;
		}
		Singleton<AudioManager>.Instance.PlayButton();
		if (Singleton<GameManager>.Instance == null)
		{
			return;
		}
		int freeCount = GetFreeEraseCount();
		if (freeCount > 0)
		{
			if (TryConsumeFreeErase())
			{
				Singleton<GameManager>.Instance.SetEraseMode(true);
			}
			StartCoroutine(ScaleButton(EventSystem.current.currentSelectedGameObject.transform as RectTransform));
			return;
		}
		switch (GetPostFreeEraseStep())
		{
		case PostFreeEraseStep.Idle:
			GrantPostFreeEraseCharge();
			StartCoroutine(ScaleButton(EventSystem.current.currentSelectedGameObject.transform as RectTransform));
			break;
		case PostFreeEraseStep.Armed:
			SetPostFreeEraseStep(PostFreeEraseStep.Idle);
			Singleton<GameManager>.Instance.SetEraseMode(true);
			StartCoroutine(ScaleButton(EventSystem.current.currentSelectedGameObject.transform as RectTransform));
			break;
		}
	}

	public void OnShowPathButtonClick()
	{
		bool next = !Singleton<GameManager>.Instance.ShowPathMode;
		Singleton<GameManager>.Instance.SetShowPathMode(next);
		Singleton<AudioManager>.Instance.PlayButton();
		StartCoroutine(ScaleButton(EventSystem.current.currentSelectedGameObject.transform as RectTransform));
	}

	public void OnHintButtonClick()
	{
		if (!CanClickHintButton())
		{
			return;
		}
		Singleton<AudioManager>.Instance.PlayButton();
		if (Singleton<GameManager>.Instance == null)
		{
			return;
		}
		int freeCount = GetFreeHintCount();
		if (freeCount > 0)
		{
			if (FindHintCandidate() != null && TryConsumeFreeHint())
			{
				ActivateHint();
			}
			StartCoroutine(ScaleButton(EventSystem.current.currentSelectedGameObject.transform as RectTransform));
			return;
		}
		switch (GetPostFreeHintStep())
		{
		case PostFreeHintStep.Idle:
			GrantPostFreeHintCharge();
			StartCoroutine(ScaleButton(EventSystem.current.currentSelectedGameObject.transform as RectTransform));
			break;
		case PostFreeHintStep.Armed:
			if (FindHintCandidate() != null)
			{
				SetPostFreeHintStep(PostFreeHintStep.Idle);
				ActivateHint();
				StartCoroutine(ScaleButton(EventSystem.current.currentSelectedGameObject.transform as RectTransform));
			}
			break;
		}
	}

	private IEnumerator ScaleButton(RectTransform rt)
	{
		if (!(rt == null))
		{
			Vector3 normal = Vector3.one;
			Vector3 big = Vector3.one * 1.08f;
			float t2 = 0f;
			while (t2 < 0.08f)
			{
				t2 += Time.unscaledDeltaTime;
				rt.localScale = Vector3.Lerp(normal, big, t2 / 0.08f);
				yield return null;
			}
			t2 = 0f;
			while (t2 < 0.08f)
			{
				t2 += Time.unscaledDeltaTime;
				rt.localScale = Vector3.Lerp(big, normal, t2 / 0.08f);
				yield return null;
			}
			rt.localScale = normal;
		}
	}

	private void BuildPreviewPaths()
	{
		ClearPreviewPaths();
		GridWavyLineMesh[] lines = Object.FindObjectsOfType<GridWavyLineMesh>();
		if (lines == null || lines.Length == 0)
		{
			return;
		}
		float cellWorldSize = Object.FindObjectOfType<GridManager>().cellSize;
		Material mat = new Material(Shader.Find("Sprites/Default"));
		Color gray = new Color(0.9f, 0.9f, 0.9f, 0.8f);
		GridWavyLineMesh[] array = lines;
		foreach (GridWavyLineMesh j in array)
		{
			if (!(j == null) && j.TryGetPreviewPathWorld(out var ptsW) && ptsW != null && ptsW.Length >= 2)
			{
				ptsW = BuildFixedOutPath(ptsW, cellWorldSize);
				Transform parent = j.transform;
				GameObject go = new GameObject("PathPreview");
				go.transform.SetParent(parent, false);
				LineRenderer lr = go.AddComponent<LineRenderer>();
				lr.material = mat;
				lr.useWorldSpace = false;
				Vector3[] local = new Vector3[ptsW.Length];
				for (int i = 0; i < ptsW.Length; i++)
				{
					local[i] = parent.InverseTransformPoint(ptsW[i]);
				}
				lr.positionCount = local.Length;
				lr.SetPositions(local);
				lr.startWidth = 0.08f;
				lr.endWidth = 0.08f;
				lr.numCapVertices = 4;
				lr.numCornerVertices = 4;
				lr.sortingOrder = -1;
				lr.startColor = gray;
				lr.endColor = gray;
				previewLines.Add(lr);
			}
		}
	}

	private void ClearPreviewPaths()
	{
		foreach (LineRenderer lr in previewLines)
		{
			if ((bool)lr)
			{
				Object.Destroy(lr.gameObject);
			}
		}
		previewLines.Clear();
	}

	private void HandleShowPathChanged(bool on)
	{
		Debug.Log("ShowPathChanged: " + on);
		if (on)
		{
			BuildPreviewPaths();
		}
		else
		{
			ClearPreviewPaths();
		}
	}

	private int GetFreeHintCount()
	{
		return Mathf.Max(0, PlayerPrefs.GetInt("FREE_HINT_COUNT", 3));
	}

	private bool TryConsumeFreeHint()
	{
		int count = GetFreeHintCount();
		if (count <= 0)
		{
			RefreshHintUI();
			return false;
		}
		PlayerPrefs.SetInt("FREE_HINT_COUNT", count - 1);
		PlayerPrefs.Save();
		RefreshHintUI();
		return true;
	}

	private void RefreshHintUI()
	{
		CacheHintUIRefs();
		int freeCount = GetFreeHintCount();
		bool hasFreeHint = freeCount > 0;
		PostFreeHintStep step = GetPostFreeHintStep();
		bool showBadge = false;
		string badgeText = "";
		if (hasFreeHint)
		{
			showBadge = true;
			badgeText = freeCount.ToString();
		}
		else if (step == PostFreeHintStep.Armed)
		{
			showBadge = true;
			badgeText = "1";
		}
		if (hintButton != null)
		{
			hintButton.interactable = CanClickHintButton();
		}
		if (hintButtonIcon != null)
		{
			if (hintDefaultSprite == null)
			{
				hintDefaultSprite = hintButtonIcon.sprite;
			}
			hintButtonIcon.sprite = hintDefaultSprite;
		}
		if (hintCountBadgeImage != null)
		{
			hintCountBadgeImage.gameObject.SetActive(showBadge);
		}
		if (hintCountTextLegacy != null)
		{
			hintCountTextLegacy.text = badgeText;
			hintCountTextLegacy.gameObject.SetActive(showBadge);
		}
		if (hintCountTextTMP != null)
		{
			hintCountTextTMP.text = badgeText;
			hintCountTextTMP.gameObject.SetActive(showBadge);
		}
	}

	private void CacheHintUIRefs()
	{
		if (hintButtonIcon != null)
		{
			return;
		}
		Transform hintRoot = FindChildRecursive(base.transform, "Hint - Item (1)");
		if (!(hintRoot == null))
		{
			hintButton = hintRoot.GetComponent<Button>();
			hintButtonIcon = hintRoot.GetComponent<Image>();
			if (hintButtonIcon != null && hintDefaultSprite == null)
			{
				hintDefaultSprite = hintButtonIcon.sprite;
			}
			Transform badgeRoot = FindChildRecursive(hintRoot, "Image");
			if (badgeRoot != null)
			{
				hintCountBadgeImage = badgeRoot.GetComponent<Image>();
				hintCountTextLegacy = badgeRoot.GetComponentInChildren<Text>(true);
				hintCountTextTMP = badgeRoot.GetComponentInChildren<TMP_Text>(true);
			}
		}
	}

	private Transform FindChildRecursive(Transform root, string childName)
	{
		if (root == null)
		{
			return null;
		}
		if (root.name == childName)
		{
			return root;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform found = FindChildRecursive(root.GetChild(i), childName);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	private void HandleHintChanged(bool on)
	{
		if (on)
		{
			if (Singleton<GameManager>.Instance != null && Singleton<GameManager>.Instance.ShowPathMode)
			{
				Singleton<GameManager>.Instance.SetShowPathMode(false);
			}
			PickAndShowHint();
		}
		else
		{
			ClearHintVisual();
		}
		RefreshHintUI();
		RefreshEraseUI();
	}

	private void HandleEraseChanged(bool on)
	{
		if (on)
		{
			TryShowEraseTutorial();
		}
		else
		{
			HideEraseTutorialHand();
		}
		RefreshEraseUI();
		RefreshHintUI();
	}

	private void PickAndShowHint()
	{
		GridWavyLineMesh pick = FindHintCandidate();
		if (pick == hintedLine)
		{
			FocusCameraOnHintedLine(pick);
			return;
		}
		ClearHintVisual();
		if (!pick)
		{
			if (Singleton<GameManager>.Instance != null && Singleton<GameManager>.Instance.HintMode)
			{
				Singleton<GameManager>.Instance.SetHintMode(false);
			}
		}
		else
		{
			hintedLine = pick;
			hintedLine.SetHintHighlight(true);
			ShowHintPath(hintedLine);
			FocusCameraOnHintedLine(hintedLine);
		}
	}

	private void ShowHintPath(GridWavyLineMesh line)
	{
		if (!(line == null) && line.TryGetPreviewPathWorld(out var ptsW) && ptsW != null && ptsW.Length >= 2)
		{
			float cellWorldSize = Object.FindObjectOfType<GridManager>().cellSize;
			ptsW = BuildFixedOutPath(ptsW, cellWorldSize);
			Transform parent = line.transform;
			if (hintPathLR == null)
			{
				GameObject go = new GameObject("HintPath");
				go.transform.SetParent(parent, false);
				hintPathLR = go.AddComponent<LineRenderer>();
				hintPathLR.useWorldSpace = false;
				hintPathLR.material = new Material(Shader.Find("Sprites/Default"));
				hintPathLR.numCapVertices = 4;
				hintPathLR.numCornerVertices = 4;
				hintPathLR.startWidth = 0.08f;
				hintPathLR.endWidth = 0.08f;
				hintPathLR.sortingOrder = -1;
				hintPathLR.startColor = Color.green;
				hintPathLR.endColor = Color.green;
			}
			else if (hintPathLR.transform.parent != parent)
			{
				hintPathLR.transform.SetParent(parent, false);
			}
			Vector3[] local = new Vector3[ptsW.Length];
			for (int i = 0; i < ptsW.Length; i++)
			{
				local[i] = parent.InverseTransformPoint(ptsW[i]);
			}
			hintPathLR.positionCount = local.Length;
			hintPathLR.SetPositions(local);
		}
	}

	private void ClearHintVisual()
	{
		if (hintedLine != null)
		{
			hintedLine.SetHintHighlight(false);
		}
		hintedLine = null;
		if (hintPathLR != null)
		{
			Object.Destroy(hintPathLR.gameObject);
			hintPathLR = null;
		}
	}

	public void OnBackClick()
	{
		Singleton<AudioManager>.Instance.PlayButton();
		AdService.ShowInterstitial(delegate
		{
			Debug.Log("Ad closed → resume after ad");
		}, delegate
		{
			Debug.Log("No ad → alternate flow");
		});
		if (Singleton<GameManager>.Instance != null)
		{
			if (Singleton<GameManager>.Instance.HintMode)
			{
				Singleton<GameManager>.Instance.SetHintMode(false);
			}
			if (Singleton<GameManager>.Instance.ShowPathMode)
			{
				Singleton<GameManager>.Instance.SetShowPathMode(false);
			}
			Singleton<GameManager>.Instance.SetEraseMode(false);
		}
		StopHintTracking();
		StopCameraFocus();
		HideEraseTutorialHand();
		ClearHintVisual();
		ClearPreviewPaths();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelGamePlay>();
		Singleton<UIManager>.Instance.OpenUI<FooterTabBar>();
		if (Singleton<LevelManager>.Instance != null && Singleton<LevelManager>.Instance.CurrentMode == LevelManager.LevelMode.Daily)
		{
			Singleton<UIManager>.Instance.OpenUI<PanelCalendar>();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelHome>();
		}
		else
		{
			Singleton<UIManager>.Instance.OpenUI<PanelHome>();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelCalendar>();
		}
	}

	private Vector3[] BuildFixedOutPath(Vector3[] ptsW, float cellWorldSize, int outCells = 20, int stepPerCell = 1)
	{
		if (ptsW == null || ptsW.Length < 2)
		{
			return ptsW;
		}
		Vector3 last = ptsW[ptsW.Length - 1];
		Vector3 prev = ptsW[ptsW.Length - 2];
		Vector3 dir = last - prev;
		if (dir.sqrMagnitude < 1E-06f)
		{
			return ptsW;
		}
		dir.Normalize();
		int steps = Mathf.Max(1, outCells * Mathf.Max(1, stepPerCell));
		float stepDist = cellWorldSize * (float)outCells / (float)steps;
		List<Vector3> list = new List<Vector3>(ptsW.Length + steps);
		list.AddRange(ptsW);
		for (int i = 1; i <= steps; i++)
		{
			list.Add(last + dir * (stepDist * (float)i));
		}
		return list.ToArray();
	}

	public void NextLVBtn()
	{
		Singleton<LevelManager>.Instance.NextLevel();
		Singleton<AudioManager>.Instance.PlayButton();
	}

	private PostFreeHintStep GetPostFreeHintStep()
	{
		return (PostFreeHintStep)PlayerPrefs.GetInt("POST_FREE_HINT_STEP", 0);
	}

	private void SetPostFreeHintStep(PostFreeHintStep step)
	{
		PlayerPrefs.SetInt("POST_FREE_HINT_STEP", (int)step);
		PlayerPrefs.Save();
		RefreshHintUI();
	}

	private GridWavyLineMesh FindHintCandidate()
	{
		GridWavyLineMesh[] lines = Object.FindObjectsOfType<GridWavyLineMesh>();
		GridWavyLineMesh[] array = lines;
		foreach (GridWavyLineMesh i in array)
		{
			if ((bool)i && i.gameObject.activeInHierarchy && i.CanExitWithoutBlock_ForHint())
			{
				return i;
			}
		}
		return null;
	}

	private void ActivateHint()
	{
		if (!(Singleton<GameManager>.Instance == null))
		{
			if (FindHintCandidate() == null)
			{
				RefreshHintUI();
			}
			else
			{
				Singleton<GameManager>.Instance.SetHintMode(true);
			}
		}
	}

	private void GrantPostFreeHintCharge()
	{
		if (AdService.IsRewardedReady())
		{
			AdService.ShowRewarded(delegate
			{
				if ((bool)this)
				{
					SetPostFreeHintStep(PostFreeHintStep.Armed);
				}
			}, RefreshHintUI);
		}
		else
		{
			SetPostFreeHintStep(PostFreeHintStep.Armed);
		}
	}

	private bool CanClickHintButton()
	{
		if (Singleton<GameManager>.Instance == null)
		{
			return false;
		}
		if (Singleton<GameManager>.Instance.EraseMode)
		{
			return false;
		}
		if (Singleton<GameManager>.Instance.HintMode)
		{
			return false;
		}
		if (hintLockedLine != null)
		{
			return false;
		}
		return true;
	}

	private void HandleHintTargetConsumed(GridWavyLineMesh line)
	{
		if (!(line == null) && !(line != hintedLine))
		{
			hintLockedLine = line;
			ClearHintVisual();
			if (hintUnlockCR != null)
			{
				StopCoroutine(hintUnlockCR);
			}
			hintUnlockCR = StartCoroutine(WaitForHintLineFinish(line));
			RefreshHintUI();
			RefreshEraseUI();
		}
	}

	private IEnumerator WaitForHintLineFinish(GridWavyLineMesh line)
	{
		bool startedMoving = false;
		float waitMoveStartUntil = Time.unscaledTime + 0.25f;
		while (line != null)
		{
			if (line.IsMoving)
			{
				startedMoving = true;
			}
			if ((startedMoving && !line.IsMoving) || (!startedMoving && Time.unscaledTime >= waitMoveStartUntil))
			{
				break;
			}
			yield return null;
		}
		hintLockedLine = null;
		hintUnlockCR = null;
		RefreshHintUI();
		RefreshEraseUI();
	}

	private void StopHintTracking()
	{
		if (hintUnlockCR != null)
		{
			StopCoroutine(hintUnlockCR);
		}
		hintUnlockCR = null;
		hintLockedLine = null;
		RefreshEraseUI();
	}

	private void FocusCameraOnHintedLine(GridWavyLineMesh line)
	{
		if (!(line == null) && !(Camera.main == null))
		{
			Vector3 focus = line.GetHintFocusWorldPosition();
			StartCameraFocus(focus);
		}
	}

	private int GetFreeEraseCount()
	{
		return Mathf.Max(0, PlayerPrefs.GetInt("FREE_ERASE_COUNT", 1));
	}

	private bool TryConsumeFreeErase()
	{
		int count = GetFreeEraseCount();
		if (count <= 0)
		{
			RefreshEraseUI();
			return false;
		}
		PlayerPrefs.SetInt("FREE_ERASE_COUNT", count - 1);
		PlayerPrefs.Save();
		RefreshEraseUI();
		return true;
	}

	private PostFreeEraseStep GetPostFreeEraseStep()
	{
		return (PostFreeEraseStep)PlayerPrefs.GetInt("POST_FREE_ERASE_STEP", 0);
	}

	private void SetPostFreeEraseStep(PostFreeEraseStep step)
	{
		PlayerPrefs.SetInt("POST_FREE_ERASE_STEP", (int)step);
		PlayerPrefs.Save();
		RefreshEraseUI();
	}

	private void GrantPostFreeEraseCharge()
	{
		if (AdService.IsRewardedReady())
		{
			AdService.ShowRewarded(delegate
			{
				if ((bool)this)
				{
					SetPostFreeEraseStep(PostFreeEraseStep.Armed);
				}
			}, RefreshEraseUI);
		}
		else
		{
			SetPostFreeEraseStep(PostFreeEraseStep.Armed);
		}
	}

	private void CacheEraseUIRefs()
	{
		if (eraseButtonIcon != null)
		{
			return;
		}
		Transform eraseRoot = FindChildRecursive(base.transform, "Erase - Item");
		if (!(eraseRoot == null))
		{
			eraseButton = eraseRoot.GetComponent<Button>();
			eraseButtonIcon = eraseRoot.GetComponent<Image>();
			if (eraseButtonIcon != null && eraseDefaultSprite == null)
			{
				eraseDefaultSprite = eraseButtonIcon.sprite;
			}
			Transform badgeRoot = FindChildRecursive(eraseRoot, "Image");
			if (badgeRoot != null)
			{
				eraseCountBadgeImage = badgeRoot.GetComponent<Image>();
				eraseCountTextLegacy = badgeRoot.GetComponentInChildren<Text>(true);
				eraseCountTextTMP = badgeRoot.GetComponentInChildren<TMP_Text>(true);
			}
		}
	}

	private void RefreshEraseUI()
	{
		CacheEraseUIRefs();
		int freeCount = GetFreeEraseCount();
		bool hasFreeErase = freeCount > 0;
		bool eraseModeOn = Singleton<GameManager>.Instance != null && Singleton<GameManager>.Instance.EraseMode;
		PostFreeEraseStep step = GetPostFreeEraseStep();
		bool showBadge = false;
		string badgeText = "";
		if (hasFreeErase)
		{
			showBadge = true;
			badgeText = freeCount.ToString();
		}
		else if (!eraseModeOn && step == PostFreeEraseStep.Armed)
		{
			showBadge = true;
			badgeText = "1";
		}
		if (eraseButtonIcon != null)
		{
			if (eraseDefaultSprite == null)
			{
				eraseDefaultSprite = eraseButtonIcon.sprite;
			}
			eraseButtonIcon.sprite = eraseDefaultSprite;
		}
		if (eraseButton != null)
		{
			eraseButton.interactable = CanClickEraseButton();
		}
		if (eraseCountBadgeImage != null)
		{
			eraseCountBadgeImage.gameObject.SetActive(showBadge);
		}
		if (eraseCountTextLegacy != null)
		{
			eraseCountTextLegacy.text = badgeText;
			eraseCountTextLegacy.gameObject.SetActive(showBadge);
		}
		if (eraseCountTextTMP != null)
		{
			eraseCountTextTMP.text = badgeText;
			eraseCountTextTMP.gameObject.SetActive(showBadge);
		}
	}

	private bool CanClickEraseButton()
	{
		if (Singleton<GameManager>.Instance == null)
		{
			return false;
		}
		if (Singleton<GameManager>.Instance.HintMode)
		{
			return false;
		}
		if (hintLockedLine != null)
		{
			return false;
		}
		return !Singleton<GameManager>.Instance.EraseMode;
	}

	private void HandleEraseConsumed()
	{
		HideEraseTutorialHand();
		if (!IsEraseTutorialDone())
		{
			PlayerPrefs.SetInt("ERASE_TUTORIAL_DONE", 1);
			PlayerPrefs.Save();
		}
	}

	private bool IsEraseTutorialDone()
	{
		return PlayerPrefs.GetInt("ERASE_TUTORIAL_DONE", 0) == 1;
	}

	private void TryShowEraseTutorial()
	{
		if (!IsEraseTutorialDone() && !(eraseTutorialHandPrefab == null))
		{
			MoveCameraToBoardCenter();
			ShowEraseTutorialHand();
		}
	}

	private void MoveCameraToBoardCenter()
	{
		GridManager grid = Object.FindObjectOfType<GridManager>();
		Camera cam = Camera.main;
		if (!(grid == null) && !(cam == null))
		{
			Vector3 center = new Vector3(grid.origin.x + (float)grid.width * grid.cellSize * 0.5f, grid.origin.y + (float)grid.height * grid.cellSize * 0.5f, 0f);
			StartCameraFocus(center);
		}
	}

	private void ShowEraseTutorialHand()
	{
		Camera cam = Camera.main;
		if (cam == null || eraseTutorialHandPrefab == null)
		{
			return;
		}
		if (eraseTutorialHandInstance == null)
		{
			Object spawned = Object.Instantiate((Object)eraseTutorialHandPrefab);
			eraseTutorialHandInstance = spawned as GameObject;
			if (eraseTutorialHandInstance == null && spawned is Component component)
			{
				eraseTutorialHandInstance = component.gameObject;
			}
			if (eraseTutorialHandInstance == null)
			{
				Object.Destroy(spawned);
				Debug.LogWarning("[PanelGamePlay] Erase tutorial hand prefab is not a GameObject.");
				return;
			}
			eraseTutorialHandInstance.name = eraseTutorialHandPrefab.name + "_EraseTutorial";
		}
		Transform hand = eraseTutorialHandInstance.transform;
		hand.SetParent(cam.transform, false);
		hand.localPosition = new Vector3(0f, 0f, 10f);
		hand.localRotation = Quaternion.identity;
		hand.localScale = eraseTutorialHandPrefab.transform.localScale;
		SetTutorialHandSorting(eraseTutorialHandInstance, 500);
		eraseTutorialHandInstance.SetActive(true);
		SetEraseTutorialTextVisible(true);
	}

	private void HideEraseTutorialHand()
	{
		if (eraseTutorialHandInstance == null)
		{
			SetEraseTutorialTextVisible(false);
			return;
		}
		Object.Destroy(eraseTutorialHandInstance);
		eraseTutorialHandInstance = null;
		SetEraseTutorialTextVisible(false);
	}

	private void SetTutorialHandSorting(GameObject hand, int sortingOrder)
	{
		if (!(hand == null))
		{
			Renderer[] renderers = hand.GetComponentsInChildren<Renderer>(true);
			Renderer[] array = renderers;
			foreach (Renderer renderer in array)
			{
				renderer.sortingOrder = sortingOrder;
			}
		}
	}

	private void CacheEraseTutorialText()
	{
		if (!(eraseTutorialTextRoot != null))
		{
			eraseTutorialTextRoot = FindChildRecursive(base.transform, "EraseTutorialsTxt");
		}
	}

	private void SetEraseTutorialTextVisible(bool visible)
	{
		CacheEraseTutorialText();
		if (eraseTutorialTextRoot != null)
		{
			eraseTutorialTextRoot.gameObject.SetActive(visible);
		}
	}

	private void StartCameraFocus(Vector3 target)
	{
		StopCameraFocus();
		cameraMoveCR = StartCoroutine(SmoothFocusCameraCR(target));
	}

	private void StopCameraFocus()
	{
		if (cameraMoveCR != null)
		{
			StopCoroutine(cameraMoveCR);
		}
		cameraMoveCR = null;
	}

	private IEnumerator SmoothFocusCameraCR(Vector3 target)
	{
		Camera cam = Camera.main;
		if (!(cam == null))
		{
			BoardPanController pan = cam.GetComponent<BoardPanController>();
			if (pan != null)
			{
				pan.Lock(true);
			}
			Vector3 start = cam.transform.position;
			Vector3 end = new Vector3(target.x, target.y, start.z);
			float duration = Mathf.Max(0.01f, cameraFocusDuration);
			AnimationCurve ease = cameraFocusEase;
			if (ease == null || ease.length == 0)
			{
				ease = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
			}
			float t = 0f;
			while (t < 1f)
			{
				t += Time.unscaledDeltaTime / duration;
				float i = ease.Evaluate(Mathf.Clamp01(t));
				cam.transform.position = Vector3.Lerp(start, end, i);
				yield return null;
			}
			cam.transform.position = end;
			if (pan != null)
			{
				pan.SetTargetPosition(end);
				pan.Lock(false);
			}
			cameraMoveCR = null;
		}
	}
}
