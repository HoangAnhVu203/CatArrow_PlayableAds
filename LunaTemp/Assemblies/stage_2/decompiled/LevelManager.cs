using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
	public enum LevelMode
	{
		Normal,
		Daily
	}

	[Header("Normal Levels (Home)")]
	[SerializeField]
	private List<GameObject> levelsNormal = new List<GameObject>();

	[Header("Daily Levels (Calendar) - 1..31")]
	[SerializeField]
	private List<GameObject> levelsDaily = new List<GameObject>();

	[SerializeField]
	private Transform levelRoot;

	[SerializeField]
	private float loadDelay = 0.05f;

	[SerializeField]
	private bool saveProgress = true;

	[SerializeField]
	private float gameplayLoadingSeconds = 2f;

	private int currentLevelIndex = 0;

	private GameObject currentLevelInstance;

	private Coroutine loadCR;

	private LevelMode currentMode = LevelMode.Normal;

	private const string PREF_RATE_US_STATE = "RATE_US_STATE";

	private const string PREF_LEVEL_INDEX = "LM_CURRENT_LEVEL_INDEX";

	private const string PREF_DAILY_DAY = "LM_DAILY_SELECTED_DAY";

	public LevelMode CurrentMode => currentMode;

	public int CurrentLevelNumber => currentLevelIndex + 1;

	public int CurrentDailyDay { get; private set; } = -1;


	public DateTime CurrentDailyDate { get; private set; } = default(DateTime);


	public int TotalLevels
	{
		get
		{
			if (currentMode == LevelMode.Daily)
			{
				return (levelsDaily != null) ? levelsDaily.Count : 0;
			}
			return (levelsNormal != null) ? levelsNormal.Count : 0;
		}
	}

	public int CurrentNormalLevelNumber
	{
		get
		{
			if (levelsNormal == null || levelsNormal.Count == 0)
			{
				return 1;
			}
			int idx = (saveProgress ? PlayerPrefs.GetInt("LM_CURRENT_LEVEL_INDEX", 0) : currentLevelIndex);
			idx = Mathf.Clamp(idx, 0, levelsNormal.Count - 1);
			return idx + 1;
		}
	}

	public event Action<int, int> OnLevelLoaded;

	public void SetCurrentDailyDate(DateTime d)
	{
		CurrentDailyDate = d.Date;
	}

	public void LoadSavedLevel()
	{
		if (levelsNormal == null || levelsNormal.Count == 0)
		{
			Debug.LogError("[LevelManager] Normal levels list is empty!");
			return;
		}
		currentMode = LevelMode.Normal;
		int saved = (saveProgress ? PlayerPrefs.GetInt("LM_CURRENT_LEVEL_INDEX", 0) : 0);
		saved = Mathf.Clamp(saved, 0, levelsNormal.Count - 1);
		LoadFromList(levelsNormal, saved, LevelMode.Normal, true);
	}

	public void LoadNormalByIndex(int idx)
	{
		if (levelsNormal == null || levelsNormal.Count == 0)
		{
			Debug.LogError("[LevelManager] Normal levels list is empty!");
			return;
		}
		idx = Mathf.Clamp(idx, 0, levelsNormal.Count - 1);
		LoadFromList(levelsNormal, idx, LevelMode.Normal, true);
	}

	public void NextLevel()
	{
		if (levelsNormal != null && levelsNormal.Count != 0)
		{
			int next = currentLevelIndex + 1;
			if (currentMode != 0)
			{
				next = 0;
			}
			if (next >= levelsNormal.Count)
			{
				next = 0;
			}
			LoadFromList(levelsNormal, next, LevelMode.Normal, true);
		}
	}

	public void LoadDailyByDay(int dayOfMonth)
	{
		CurrentDailyDay = dayOfMonth;
		if (levelsDaily == null || levelsDaily.Count == 0)
		{
			Debug.LogError("[LevelManager] Daily levels list is empty!");
			return;
		}
		dayOfMonth = Mathf.Clamp(dayOfMonth, 1, 31);
		int idx = dayOfMonth - 1;
		idx = Mathf.Clamp(idx, 0, levelsDaily.Count - 1);
		currentMode = LevelMode.Daily;
		PlayerPrefs.SetInt("LM_DAILY_SELECTED_DAY", dayOfMonth);
		PlayerPrefs.Save();
		LoadFromList(levelsDaily, idx, LevelMode.Daily, false);
	}

	public void ReplayLevel()
	{
		if (currentMode == LevelMode.Daily)
		{
			if (levelsDaily != null && levelsDaily.Count != 0)
			{
				int idx2 = Mathf.Clamp(currentLevelIndex, 0, levelsDaily.Count - 1);
				LoadFromList(levelsDaily, idx2, LevelMode.Daily, false);
			}
		}
		else if (levelsNormal != null && levelsNormal.Count != 0)
		{
			int idx = Mathf.Clamp(currentLevelIndex, 0, levelsNormal.Count - 1);
			LoadFromList(levelsNormal, idx, LevelMode.Normal, true);
		}
	}

	private void LoadFromList(List<GameObject> list, int idx, LevelMode mode, bool saveNormalProgress)
	{
		if (list == null || list.Count == 0)
		{
			Debug.LogError("[LevelManager] Level list is empty!");
			return;
		}
		idx = Mathf.Clamp(idx, 0, list.Count - 1);
		currentMode = mode;
		currentLevelIndex = idx;
		if (saveNormalProgress && saveProgress)
		{
			PlayerPrefs.SetInt("LM_CURRENT_LEVEL_INDEX", currentLevelIndex);
			PlayerPrefs.Save();
		}
		if (loadCR != null)
		{
			StopCoroutine(loadCR);
		}
		loadCR = StartCoroutine(LoadLevelCR(list, idx, mode));
	}

	private IEnumerator LoadLevelCR(List<GameObject> list, int idx, LevelMode mode)
	{
		Singleton<GameManager>.Instance?.SetLoading(true);
		ClearCurrentLevel();
		if (loadDelay > 0f)
		{
			yield return new WaitForSecondsRealtime(loadDelay);
		}
		else
		{
			yield return null;
		}
		currentLevelInstance = UnityEngine.Object.Instantiate(list[idx], levelRoot);
		Camera cam = Camera.main;
		CameraZoomController zoom = ((cam != null) ? cam.GetComponent<CameraZoomController>() : null);
		BoardPanController pan = ((cam != null) ? cam.GetComponent<BoardPanController>() : null);
		if (pan != null)
		{
			pan.Lock(true);
		}
		if (cam != null)
		{
			Vector3 origin = new Vector3(0f, 0f, -10f);
			cam.transform.position = origin;
			if (pan != null)
			{
				pan.SnapTo(origin);
			}
		}
		if (zoom != null)
		{
			zoom.ForceSetOriginNow();
		}
		if (zoom != null)
		{
			zoom.SnapToOverviewOf(currentLevelInstance.transform);
		}
		if (pan != null)
		{
			pan.SyncToCurrentCameraAsOrigin();
		}
		Singleton<GameManager>.Instance?.StartLevel();
		Singleton<GameManager>.Instance?.BringLoadingToFront();
		if (gameplayLoadingSeconds > 0f)
		{
			yield return new WaitForSecondsRealtime(gameplayLoadingSeconds);
		}
		Singleton<GameManager>.Instance?.SetLoading(false);
		if (zoom != null)
		{
			yield return zoom.ZoomFromOverviewToGameplayCR();
		}
		if (pan != null)
		{
			pan.SyncToCurrentCameraAsOrigin();
			pan.Lock(false);
		}
		TryShowRateUs();
		loadCR = null;
	}

	private void ClearCurrentLevel()
	{
		if (currentLevelInstance != null)
		{
			UnityEngine.Object.Destroy(currentLevelInstance);
			currentLevelInstance = null;
		}
		if (levelRoot != null)
		{
			for (int i = levelRoot.childCount - 1; i >= 0; i--)
			{
				UnityEngine.Object.Destroy(levelRoot.GetChild(i).gameObject);
			}
		}
	}

	public int GetSavedNormalLevelNumber()
	{
		if (levelsNormal == null || levelsNormal.Count == 0)
		{
			return 1;
		}
		int idx = (saveProgress ? PlayerPrefs.GetInt("LM_CURRENT_LEVEL_INDEX", 0) : 0);
		idx = Mathf.Clamp(idx, 0, levelsNormal.Count - 1);
		return idx + 1;
	}

	public int GetNormalTotalLevels()
	{
		return (levelsNormal != null) ? levelsNormal.Count : 0;
	}

	public void InitNormalProgressOnly()
	{
		if (levelsNormal != null && levelsNormal.Count != 0)
		{
			int saved = (saveProgress ? PlayerPrefs.GetInt("LM_CURRENT_LEVEL_INDEX", 0) : 0);
			saved = Mathf.Clamp(saved, 0, levelsNormal.Count - 1);
			currentMode = LevelMode.Normal;
			currentLevelIndex = saved;
		}
	}

	public void ClearLevelOnly()
	{
		ClearCurrentLevel();
	}

	public void ForceSetNormalProgressIndex(int idx)
	{
		if (levelsNormal != null && levelsNormal.Count != 0)
		{
			idx = Mathf.Clamp(idx, 0, levelsNormal.Count - 1);
			currentMode = LevelMode.Normal;
			currentLevelIndex = idx;
			if (saveProgress)
			{
				PlayerPrefs.SetInt("LM_CURRENT_LEVEL_INDEX", currentLevelIndex);
				PlayerPrefs.Save();
			}
		}
	}

	public void LoadBootLevel0()
	{
		if (levelsNormal == null || levelsNormal.Count == 0)
		{
			Debug.LogError("[LevelManager] Normal levels list is empty!");
			return;
		}
		currentMode = LevelMode.Normal;
		currentLevelIndex = 0;
		if (loadCR != null)
		{
			StopCoroutine(loadCR);
		}
		loadCR = StartCoroutine(LoadLevelCR(levelsNormal, 0, LevelMode.Normal));
	}

	private RateUsState GetRateUsState()
	{
		return (RateUsState)PlayerPrefs.GetInt("RATE_US_STATE", 0);
	}

	private void SetRateUsState(RateUsState state)
	{
		PlayerPrefs.SetInt("RATE_US_STATE", (int)state);
		PlayerPrefs.Save();
	}

	private bool ShouldShowRateUsAtLevel(int levelNumber)
	{
		switch (GetRateUsState())
		{
		case RateUsState.WaitingLevel8:
			return levelNumber == 8;
		case RateUsState.WaitingLevel25:
			return levelNumber == 25;
		case RateUsState.WaitingLevel50:
			return levelNumber == 50;
		case RateUsState.Done:
			return false;
		default:
			return false;
		}
	}

	public void OnRateUsYes()
	{
		SetRateUsState(RateUsState.Done);
	}

	public void OnRateUsNo()
	{
		switch (GetRateUsState())
		{
		case RateUsState.WaitingLevel8:
			SetRateUsState(RateUsState.WaitingLevel25);
			break;
		case RateUsState.WaitingLevel25:
			SetRateUsState(RateUsState.WaitingLevel50);
			break;
		case RateUsState.WaitingLevel50:
			SetRateUsState(RateUsState.Done);
			break;
		}
	}

	private void TryShowRateUs()
	{
		if (currentMode == LevelMode.Normal)
		{
			int levelNumber = CurrentLevelNumber;
			if (ShouldShowRateUsAtLevel(levelNumber))
			{
				Singleton<UIManager>.Instance.OpenUI<PanelRateUs>();
				Debug.Log($"[LevelManager] Show PanelRateUs at level {levelNumber}");
			}
		}
	}
}
