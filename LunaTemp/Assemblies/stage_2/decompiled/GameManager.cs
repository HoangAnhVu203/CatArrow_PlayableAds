using System;
using System.Collections;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
	public enum GameState
	{
		GamePlay,
		Win,
		Fail,
		Pause
	}

	private GameState currentState = GameState.GamePlay;

	[Header("Heart")]
	[SerializeField]
	private int maxHeart = 3;

	private PanelLoading loadingPanel;

	private int currentHeart;

	private int movingLineCount = 0;

	private bool winTriggered = false;

	private Coroutine winFlowCR;

	private Color? lastMovedLineColor;

	[SerializeField]
	private GameObject VFX1;

	[SerializeField]
	private GameObject VFX2;

	[SerializeField]
	private GameObject VFX3;

	[SerializeField]
	private float vfxDuration = 0.75f;

	private int activeLineCount = 0;

	private const string PREF_BOOT_TUTORIAL_DONE = "BOOT_TUTORIAL_DONE";

	[Header("Boot Loading")]
	[SerializeField]
	private float bootLoadingSeconds = 10f;

	private float dailyReturnDelay = 0f;

	private Coroutine returnHomeCR;

	private bool booted;

	public GameState CurrentState => currentState;

	public int MaxHeart => maxHeart;

	public int CurrentHeart => currentHeart;

	public bool IsLoadingLevel { get; private set; }

	public bool EraseMode { get; private set; }

	public bool ShowPathMode { get; private set; }

	public bool HintMode { get; private set; }

	public bool IsRevivePromptOpen { get; private set; }

	public bool BootTutorialActive { get; private set; }

	public event Action<int, int> OnHeartChanged;

	public event Action<GameState> OnStateChanged;

	public event Action<bool> OnShowPathChanged;

	public event Action<bool> OnHintChanged;

	public event Action<GridWavyLineMesh> OnHintTargetConsumed;

	public event Action<bool> OnEraseChanged;

	public event Action OnEraseConsumed;

	public void SetLoading(bool v)
	{
		IsLoadingLevel = v;
		if (v)
		{
			loadingPanel = Singleton<UIManager>.Instance.OpenUI<PanelLoading>();
			BringLoadingToFront();
			StartCoroutine(BringLoadingToFrontEndOfFrame());
		}
		else
		{
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelLoading>();
			loadingPanel = null;
		}
	}

	private void Awake()
	{
		if (Singleton<GameManager>.Instance != null && Singleton<GameManager>.Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	private void Start()
	{
		Singleton<UIManager>.Instance.OpenUI<PanelLoading>();
		StartCoroutine(OffPanel());
	}

	public bool IsBootTutorialDone()
	{
		return PlayerPrefs.GetInt("BOOT_TUTORIAL_DONE", 0) == 1;
	}

	public void MarkBootTutorialDone()
	{
		PlayerPrefs.SetInt("BOOT_TUTORIAL_DONE", 1);
		PlayerPrefs.Save();
	}

	private IEnumerator OffPanel()
	{
		yield return new WaitForSeconds(5f);
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelLoading>();
	}

	public void SetBootTutorial(bool on)
	{
		BootTutorialActive = on;
		if (on)
		{
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelHome>();
			Singleton<UIManager>.Instance.CloseUIDirectly<FooterTabBar>();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelCalendar>();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelLock>();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelWin>();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelFail>();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelGamePlay>();
		}
	}

	public void StartLevel()
	{
		ResetLevelRuntimeState();
		CloseRevivePanel();
		currentHeart = maxHeart;
		ChangeState(GameState.GamePlay);
		this.OnHeartChanged?.Invoke(currentHeart, maxHeart);
	}

	public void ChangeState(GameState newState)
	{
		if (currentState != newState)
		{
			currentState = newState;
			this.OnStateChanged?.Invoke(currentState);
			switch (currentState)
			{
			case GameState.GamePlay:
				EnterGamePlay();
				break;
			case GameState.Win:
				EnterWin();
				break;
			case GameState.Fail:
				EnterFail();
				break;
			case GameState.Pause:
				EnterPause();
				break;
			}
		}
	}

	private void EnterGamePlay()
	{
		Time.timeScale = 1f;
		if (!BootTutorialActive)
		{
			Singleton<UIManager>.Instance.OpenUI<PanelGamePlay>();
		}
		(Camera.main?.GetComponent<CameraZoomController>())?.ZoomFromOverviewToGameplayCR();
		Debug.Log("[GameState] GamePlay");
	}

	private void EnterWin()
	{
		if (winFlowCR != null)
		{
			StopCoroutine(winFlowCR);
		}
		winFlowCR = StartCoroutine(EnterWinCR());
	}

	private void EnterFail()
	{
		Time.timeScale = 1f;
		CloseRevivePanel();
		if (BootTutorialActive)
		{
			StartCoroutine(ReturnHomeAfterTutorialCR());
			return;
		}
		if (Singleton<LevelManager>.Instance != null && Singleton<LevelManager>.Instance.CurrentMode == LevelManager.LevelMode.Daily)
		{
			ReturnHomeFromDailyImmediate();
			Debug.Log("[GameState] FAIL (DAILY) -> Home immediately");
			return;
		}
		Singleton<AudioManager>.Instance.PlayLose();
		Singleton<UIManager>.Instance.OpenUI<PanelFail>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelGamePlay>();
		Debug.Log("[GameState] FAIL");
	}

	public void EnterPause()
	{
		Time.timeScale = 0f;
		Debug.Log("[GameState] PAUSE");
	}

	public void EnterResume()
	{
		Time.timeScale = 1f;
	}

	public void LoseHeart()
	{
		if (currentState != 0 || IsRevivePromptOpen)
		{
			return;
		}
		currentHeart = Mathf.Max(0, currentHeart - 1);
		this.OnHeartChanged?.Invoke(currentHeart, maxHeart);
		Debug.Log($"Heart left: {currentHeart}");
		if (currentHeart <= 0)
		{
			if (CanOfferRevive())
			{
				OpenRevivePanel();
			}
			else if (currentHeart <= 0)
			{
				ChangeState(GameState.Fail);
			}
		}
	}

	public void AcceptRevive()
	{
		if (IsRevivePromptOpen)
		{
			CloseRevivePanel();
			currentHeart = Mathf.Clamp(currentHeart + 1, 0, maxHeart);
			this.OnHeartChanged?.Invoke(currentHeart, maxHeart);
			Debug.Log("[GameState] Revive accepted -> +1 heart");
		}
	}

	public void DeclineRevive()
	{
		if (IsRevivePromptOpen)
		{
			CloseRevivePanel();
		}
		if (currentHeart <= 0)
		{
			if (Singleton<LevelManager>.Instance != null)
			{
				Singleton<LevelManager>.Instance.ReplayLevel();
			}
			else
			{
				ChangeState(GameState.Fail);
			}
		}
	}

	public void RegisterLine()
	{
		activeLineCount++;
	}

	public void UnregisterLine()
	{
		activeLineCount = Mathf.Max(0, activeLineCount - 1);
		if (!winTriggered && !IsLoadingLevel && currentState == GameState.GamePlay && currentHeart > 0 && activeLineCount == 0)
		{
			winTriggered = true;
			ChangeState(GameState.Win);
		}
	}

	public void SetActiveLineCount(int count)
	{
		activeLineCount = Mathf.Max(0, count);
	}

	public void SetEraseMode(bool on)
	{
		if (EraseMode != on)
		{
			EraseMode = on;
			this.OnEraseChanged?.Invoke(on);
		}
	}

	public void NotifyEraseConsumed()
	{
		this.OnEraseConsumed?.Invoke();
	}

	public void SetShowPathMode(bool on)
	{
		if (ShowPathMode != on)
		{
			ShowPathMode = on;
			this.OnShowPathChanged?.Invoke(on);
		}
	}

	public void SetHintMode(bool on)
	{
		if (HintMode != on)
		{
			HintMode = on;
			this.OnHintChanged?.Invoke(on);
		}
	}

	public void NotifyHintTargetConsumed(GridWavyLineMesh line)
	{
		this.OnHintTargetConsumed?.Invoke(line);
	}

	private void StartReturnHomeFromDaily()
	{
		if (returnHomeCR != null)
		{
			StopCoroutine(returnHomeCR);
		}
		returnHomeCR = StartCoroutine(ReturnHomeFromDailyCR());
	}

	private IEnumerator ReturnHomeFromDailyCR()
	{
		yield return new WaitForSecondsRealtime(dailyReturnDelay);
		CloseRevivePanel();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelWin>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelFail>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelGamePlay>();
		Singleton<UIManager>.Instance.OpenUI<PanelHome>();
		Singleton<UIManager>.Instance.OpenUI<FooterTabBar>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelCalendar>();
		returnHomeCR = null;
	}

	public void BringLoadingToFront()
	{
		if (!(loadingPanel == null))
		{
			loadingPanel.transform.SetAsLastSibling();
			Canvas c = loadingPanel.GetComponent<Canvas>();
			if (c != null && c.overrideSorting)
			{
				c.sortingOrder = 9999;
			}
		}
	}

	private IEnumerator ReturnHomeAfterTutorialCR()
	{
		SetLoading(true);
		CloseRevivePanel();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelWin>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelFail>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelGamePlay>();
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.ClearLevelOnly();
		}
		yield return new WaitForSecondsRealtime(1f);
		MarkBootTutorialDone();
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.ForceSetNormalProgressIndex(1);
		}
		SetBootTutorial(false);
		Singleton<UIManager>.Instance.OpenUI<PanelHome>();
		Singleton<UIManager>.Instance.OpenUI<PanelCalendar>();
		Singleton<UIManager>.Instance.OpenUI<FooterTabBar>();
		TabTransitionController tab = UnityEngine.Object.FindObjectOfType<TabTransitionController>();
		if (tab != null)
		{
			tab.RefreshAfterUIOpened();
		}
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelCalendar>();
		SetLoading(false);
	}

	private IEnumerator WaitWin()
	{
		yield return new WaitForSeconds(0.75f);
		Singleton<UIManager>.Instance.OpenUI<PanelWin>();
	}

	private IEnumerator PlayWinSequence()
	{
		if (VFX1 != null)
		{
			VFX1.SetActive(false);
		}
		if (VFX2 != null)
		{
			VFX2.SetActive(false);
		}
		if (VFX3 != null)
		{
			VFX3.SetActive(false);
		}
		Singleton<UIManager>.Instance.OpenUI<PanelWhite>();
		yield return null;
		float halfTime = vfxDuration * 0.5f;
		if (VFX1 != null)
		{
			VFX1.SetActive(true);
		}
		yield return new WaitForSeconds(halfTime);
		if (VFX2 != null)
		{
			VFX2.SetActive(true);
		}
		yield return new WaitForSeconds(halfTime);
		if (VFX3 != null)
		{
			VFX3.SetActive(true);
		}
		yield return new WaitForSeconds(halfTime);
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelWhite>();
		Singleton<UIManager>.Instance.OpenUI<PanelWin>();
	}

	private IEnumerator EnterWinCR()
	{
		Time.timeScale = 1f;
		CloseRevivePanel();
		GridManager grid = UnityEngine.Object.FindObjectOfType<GridManager>();
		if (grid != null)
		{
			yield return grid.PlayWinDotWave(lastMovedLineColor);
		}
		if (BootTutorialActive)
		{
			StartCoroutine(ReturnHomeAfterTutorialCR());
			winFlowCR = null;
		}
		else if (Singleton<LevelManager>.Instance != null && Singleton<LevelManager>.Instance.CurrentMode == LevelManager.LevelMode.Daily)
		{
			DateTime d = Singleton<LevelManager>.Instance.CurrentDailyDate;
			if (d != default(DateTime))
			{
				DailyProgress.SetWin(d, true);
			}
			ReturnHomeFromDailyImmediate();
			Debug.Log("[GameState] WIN (DAILY) -> Home immediately");
			winFlowCR = null;
		}
		else
		{
			StartCoroutine(PlayWinSequence());
			Singleton<AudioManager>.Instance.PlayWin();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelGamePlay>();
			Debug.Log("[GameState] WIN");
			winFlowCR = null;
		}
	}

	public void NotifyLineStartMove(GridWavyLineMesh line)
	{
		if (currentState == GameState.GamePlay && !IsLoadingLevel && !winTriggered && currentHeart > 0)
		{
			if (line != null)
			{
				lastMovedLineColor = line.VisualColor;
			}
			if (activeLineCount == 1)
			{
				winTriggered = true;
				ChangeState(GameState.Win);
			}
		}
	}

	public void ResetLevelRuntimeState()
	{
		movingLineCount = 0;
		winTriggered = false;
		lastMovedLineColor = null;
	}

	private IEnumerator BringLoadingToFrontEndOfFrame()
	{
		yield return null;
		BringLoadingToFront();
	}

	private void ReturnHomeFromDailyImmediate()
	{
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelWin>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelFail>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelGamePlay>();
		Singleton<UIManager>.Instance.OpenUI<PanelHome>();
		Singleton<UIManager>.Instance.OpenUI<FooterTabBar>();
		Singleton<UIManager>.Instance.CloseUIDirectly<PanelCalendar>();
	}

	private bool CanOfferRevive()
	{
		return !IsRevivePromptOpen;
	}

	private void OpenRevivePanel()
	{
		if (!IsRevivePromptOpen)
		{
			IsRevivePromptOpen = true;
			Singleton<UIManager>.Instance.OpenUI<PanelRevive>();
			Debug.Log("[GameState] Revive prompt opened");
		}
	}

	private void CloseRevivePanel()
	{
		if (IsRevivePromptOpen || Singleton<UIManager>.Instance.IsUILoaded<PanelRevive>())
		{
			IsRevivePromptOpen = false;
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelRevive>();
		}
	}
}
