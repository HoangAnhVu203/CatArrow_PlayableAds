using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelCalendar : UICanvas
{
	public class Day
	{
		public int dayNum;

		public GameObject obj;

		private Image circle;

		private Text label;

		private Button btn;

		public Day(int dayNum, GameObject obj)
		{
			this.obj = obj;
			this.dayNum = dayNum;
			circle = obj.GetComponent<Image>();
			label = obj.GetComponentInChildren<Text>(true);
			btn = obj.GetComponent<Button>();
			SetOutOfMonth(true);
		}

		public void SetOutOfMonth(bool outOfMonth)
		{
			if ((bool)circle)
			{
				circle.enabled = !outOfMonth;
			}
			if ((bool)label)
			{
				label.enabled = !outOfMonth;
			}
			if ((bool)btn)
			{
				btn.onClick.RemoveAllListeners();
				btn.interactable = !outOfMonth;
			}
		}

		public void SetDayNumber(int zeroBasedDay)
		{
			dayNum = zeroBasedDay;
			if (label != null)
			{
				label.text = (dayNum + 1).ToString();
			}
		}

		public void SetupClick(bool enable, int zeroBasedDay, Action<int> onClick)
		{
			if (btn == null)
			{
				btn = obj.GetComponent<Button>();
			}
			if (btn == null)
			{
				return;
			}
			btn.onClick.RemoveAllListeners();
			if (!enable)
			{
				btn.interactable = false;
				return;
			}
			btn.interactable = true;
			btn.onClick.AddListener(delegate
			{
				onClick?.Invoke(zeroBasedDay);
			});
		}

		public void SetNormal()
		{
			if ((bool)circle)
			{
				circle.color = new Color(1f, 1f, 1f, 1f);
			}
			if ((bool)label)
			{
				Color c = label.color;
				c.a = 1f;
				label.color = c;
			}
		}

		public void SetSelected()
		{
			if ((bool)circle)
			{
				circle.color = Color.green;
			}
			if ((bool)label)
			{
				Color c = label.color;
				c.a = 1f;
				label.color = c;
			}
		}

		public void SetFutureDim(float alpha)
		{
			if ((bool)circle)
			{
				Color c2 = circle.color;
				c2.a = alpha;
				circle.color = c2;
			}
			if ((bool)label)
			{
				Color c = label.color;
				c.a = alpha;
				label.color = c;
			}
		}

		public void SetWon()
		{
			if ((bool)circle)
			{
				circle.color = new Color(1f, 0.8f, 0.1f, 1f);
			}
			if ((bool)label)
			{
				Color c = label.color;
				c.a = 1f;
				label.color = c;
			}
		}
	}

	[SerializeField]
	[Range(0.1f, 1f)]
	private float futureAlpha = 0.35f;

	[Header("Month Nav")]
	[SerializeField]
	private Button prevMonthBtn;

	[SerializeField]
	private Button nextMonthBtn;

	[Header("Play")]
	[SerializeField]
	private Button playBtn;

	[Header("Refs")]
	public Transform[] weeks;

	public Text MonthAndYear;

	public DateTime currDate = DateTime.Now;

	private DateTime selectedDate;

	[Header("Month Progress UI")]
	[SerializeField]
	private Text monthPercentText;

	[SerializeField]
	private Image monthFillImage;

	[Header("Monthly Art")]
	[SerializeField]
	private MonthlyArtConfig monthlyArt;

	[SerializeField]
	private Image monthBaseImage;

	[SerializeField]
	private Image monthArtImage;

	[Header("Lock By Level")]
	[SerializeField]
	private GameObject lockObjectAtLevel20;

	[SerializeField]
	private int lockAtLevel = 20;

	private readonly List<Day> days = new List<Day>(42);

	private bool bound;

	private void OnEnable()
	{
		BindButtonsOnce();
		DateTime today = DateTime.Today;
		currDate = new DateTime(today.Year, today.Month, 1);
		if (selectedDate == default(DateTime))
		{
			selectedDate = today;
		}
		if (selectedDate.Date > today)
		{
			selectedDate = today;
		}
		selectedDate = ClampSelectedIntoMonth(selectedDate, currDate.Year, currDate.Month);
		UpdateCalendar(currDate.Year, currDate.Month);
		RefreshNavButtons();
		RefreshPlayButton();
		RefreshLockByLevel();
	}

	private void BindButtonsOnce()
	{
		if (!bound)
		{
			bound = true;
			if (prevMonthBtn != null)
			{
				prevMonthBtn.onClick.RemoveAllListeners();
				prevMonthBtn.onClick.AddListener(OnPrevMonth);
			}
			if (nextMonthBtn != null)
			{
				nextMonthBtn.onClick.RemoveAllListeners();
				nextMonthBtn.onClick.AddListener(OnNextMonth);
			}
			if (playBtn != null)
			{
				playBtn.onClick.RemoveAllListeners();
				playBtn.onClick.AddListener(OnPlayDaily);
			}
		}
	}

	private void UpdateCalendar(int year, int month)
	{
		currDate = new DateTime(year, month, 1);
		selectedDate = ClampSelectedIntoMonth(selectedDate, year, month);
		if (MonthAndYear != null)
		{
			MonthAndYear.text = selectedDate.ToString("MMMM dd, yyyy");
		}
		int startDay = GetMonthStartDay(year, month);
		int daysInMonth = DateTime.DaysInMonth(year, month);
		if (days.Count == 0)
		{
			if (weeks == null || weeks.Length < 6)
			{
				Debug.LogError("[PanelCalendar] weeks must have 6 rows.");
				return;
			}
			for (int w = 0; w < 6; w++)
			{
				if (weeks[w] == null || weeks[w].childCount < 7)
				{
					Debug.LogError($"[PanelCalendar] weeks[{w}] must have 7 children.");
					return;
				}
				for (int i = 0; i < 7; i++)
				{
					GameObject cellObj = weeks[w].GetChild(i).gameObject;
					days.Add(new Day(0, cellObj));
				}
			}
		}
		DateTime today = DateTime.Today;
		for (int cell = 0; cell < 42; cell++)
		{
			if (cell < startDay || cell - startDay >= daysInMonth)
			{
				days[cell].SetOutOfMonth(true);
				continue;
			}
			int zeroBasedDay = cell - startDay;
			int dayNumber = zeroBasedDay + 1;
			DateTime cellDate = new DateTime(year, month, dayNumber);
			days[cell].SetOutOfMonth(false);
			days[cell].SetDayNumber(zeroBasedDay);
			bool isFuture = cellDate.Date > today;
			bool isWon = DailyProgress.IsWin(cellDate);
			bool canClick = !isFuture;
			days[cell].SetupClick(canClick, zeroBasedDay, OnDayClicked);
			if (cellDate.Date == selectedDate.Date)
			{
				days[cell].SetSelected();
			}
			else if (isWon)
			{
				days[cell].SetWon();
			}
			else if (isFuture)
			{
				days[cell].SetFutureDim(futureAlpha);
			}
			else
			{
				days[cell].SetNormal();
			}
		}
		RefreshPlayButton();
		UpdateMonthProgressUI(year, month);
		RefreshMonthArt(year, month);
	}

	private void OnDayClicked(int zeroBasedDay)
	{
		selectedDate = new DateTime(currDate.Year, currDate.Month, zeroBasedDay + 1);
		if (selectedDate.Date > DateTime.Today)
		{
			selectedDate = DateTime.Today;
		}
		if (MonthAndYear != null)
		{
			MonthAndYear.text = selectedDate.ToString("MMMM dd, yyyy");
		}
		UpdateCalendar(currDate.Year, currDate.Month);
	}

	private DateTime ClampSelectedIntoMonth(DateTime currentSelected, int year, int month)
	{
		int maxDay = DateTime.DaysInMonth(year, month);
		int d = Mathf.Clamp(currentSelected.Day, 1, maxDay);
		return new DateTime(year, month, d);
	}

	private int GetMonthStartDay(int year, int month)
	{
		return (int)new DateTime(year, month, 1).DayOfWeek;
	}

	private void OnPrevMonth()
	{
		currDate = currDate.AddMonths(-1);
		selectedDate = ClampSelectedIntoMonth(selectedDate, currDate.Year, currDate.Month);
		UpdateCalendar(currDate.Year, currDate.Month);
		RefreshNavButtons();
	}

	private void OnNextMonth()
	{
		if (CanGoNextMonth())
		{
			currDate = currDate.AddMonths(1);
			selectedDate = ClampSelectedIntoMonth(selectedDate, currDate.Year, currDate.Month);
			UpdateCalendar(currDate.Year, currDate.Month);
			RefreshNavButtons();
		}
	}

	private bool CanGoNextMonth()
	{
		DateTime maxMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
		DateTime next = currDate.AddMonths(1);
		return next <= maxMonth;
	}

	private void RefreshNavButtons()
	{
		if (nextMonthBtn != null)
		{
			nextMonthBtn.interactable = CanGoNextMonth();
		}
	}

	private void RefreshPlayButton()
	{
		if (!(playBtn == null))
		{
			playBtn.interactable = selectedDate.Date <= DateTime.Today;
		}
	}

	private void OnPlayDaily()
	{
		if (Singleton<LevelManager>.Instance == null)
		{
			Debug.LogError("[PanelCalendar] LevelManager.Instance is null");
			return;
		}
		Singleton<LevelManager>.Instance.SetCurrentDailyDate(selectedDate);
		if (!(selectedDate.Date > DateTime.Today))
		{
			int day = selectedDate.Day;
			Singleton<LevelManager>.Instance.LoadDailyByDay(selectedDate.Day);
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelHome>();
			Singleton<UIManager>.Instance.CloseUIDirectly<PanelCalendar>();
			Singleton<UIManager>.Instance.CloseUIDirectly<FooterTabBar>();
			Singleton<UIManager>.Instance.OpenUI<PanelGamePlay>();
		}
	}

	private void UpdateMonthProgressUI(int year, int month)
	{
		int percent = DailyProgressMonth.PercentInMonth_3PerWin(year, month);
		if (monthPercentText != null)
		{
			monthPercentText.text = percent + "%";
		}
		if (monthFillImage != null)
		{
			monthFillImage.fillAmount = (float)percent / 100f;
		}
	}

	private void RefreshMonthArt(int year, int month)
	{
		if (!(monthlyArt == null))
		{
			MonthlyArtConfig.MonthArt art = monthlyArt.Get(month);
			if (monthBaseImage != null)
			{
				monthBaseImage.sprite = art.baseSprite;
			}
			if (monthFillImage != null)
			{
				monthFillImage.sprite = ((art.fillSprite != null) ? art.fillSprite : art.baseSprite);
			}
		}
	}

	private void RefreshLockByLevel()
	{
		if (!(lockObjectAtLevel20 == null) && !(Singleton<LevelManager>.Instance == null))
		{
			int currentLevel = Singleton<LevelManager>.Instance.CurrentNormalLevelNumber;
			lockObjectAtLevel20.SetActive(currentLevel < lockAtLevel);
		}
	}
}
