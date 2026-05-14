using System;
using UnityEngine;

public class DailyNotificationScheduler : MonoBehaviour
{
	public static DailyNotificationScheduler Instance;

	[Header("Schedule Hours")]
	[SerializeField]
	private int hour8 = 8;

	[SerializeField]
	private int hour12 = 12;

	[SerializeField]
	private int hour20 = 20;

	[SerializeField]
	private int minute = 0;

	[Header("Delay Days (avoid spam)")]
	[SerializeField]
	private int firstNotifyAfterDays = 1;

	[SerializeField]
	private int secondNotifyAfterDays = 3;

	[SerializeField]
	private int thirdNotifyAfterDays = 5;

	[Header("Notification Text")]
	[SerializeField]
	private string title = "Meow";

	[TextArea(2, 4)]
	[SerializeField]
	private string body8h = "Meow! Arrows ready! \ud83d\udc31";

	[TextArea(2, 4)]
	[SerializeField]
	private string body12h = "Quick puzzle time! \ud83e\udde9";

	[TextArea(2, 4)]
	[SerializeField]
	private string body20h = "Relax with cats! \ud83d\udc3e";

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		InitializeAndSchedule();
	}

	public void InitializeAndSchedule()
	{
		RequestPermissionIfNeeded();
		RegisterChannelIfNeeded();
		ScheduleSmartNotifications();
	}

	private void RequestPermissionIfNeeded()
	{
	}

	private void RegisterChannelIfNeeded()
	{
	}

	public void ScheduleSmartNotifications()
	{
		CancelAllScheduledNotifications();
		ScheduleOne(GetFutureDateTime(firstNotifyAfterDays, hour8, minute), title, body8h, "notify_1");
		ScheduleOne(GetFutureDateTime(secondNotifyAfterDays, hour12, minute), title, body12h, "notify_2");
		ScheduleOne(GetFutureDateTime(thirdNotifyAfterDays, hour20, minute), title, body20h, "notify_3");
	}

	private DateTime GetFutureDateTime(int afterDays, int hour, int minute)
	{
		DateTime target = DateTime.Now.Date.AddDays(afterDays).AddHours(hour).AddMinutes(minute);
		if (target <= DateTime.Now)
		{
			target = target.AddDays(1.0);
		}
		return target;
	}

	private void ScheduleOne(DateTime fireTime, string title, string body, string identifier)
	{
	}

	public void CancelAllScheduledNotifications()
	{
	}
}
