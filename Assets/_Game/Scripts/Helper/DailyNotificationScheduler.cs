using System;
using UnityEngine;

#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif

#if UNITY_IOS
using Unity.Notifications.iOS;
#endif

public class DailyNotificationScheduler : MonoBehaviour
{
    public static DailyNotificationScheduler Instance;

    [Header("Schedule Hours")]
    [SerializeField] private int hour8 = 8;
    [SerializeField] private int hour12 = 12;
    [SerializeField] private int hour20 = 20;
    [SerializeField] private int minute = 0;

    [Header("Delay Days (avoid spam)")]
    [SerializeField] private int firstNotifyAfterDays = 1;
    [SerializeField] private int secondNotifyAfterDays = 3;
    [SerializeField] private int thirdNotifyAfterDays = 5;

    [Header("Notification Text")]
    [SerializeField] private string title = "Meow";
    [TextArea(2, 4)]
    [SerializeField] private string body8h = "Meow! Arrows ready! 🐱";
    [TextArea(2, 4)]
    [SerializeField] private string body12h = "Quick puzzle time! 🧩";
    [TextArea(2, 4)]
    [SerializeField] private string body20h = "Relax with cats! 🐾";

#if UNITY_ANDROID
    private const string CHANNEL_ID = "daily_reminder_channel";
    private PermissionRequest androidPermissionRequest;
#endif

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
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
#if UNITY_ANDROID
        if (AndroidNotificationCenter.UserPermissionToPost == PermissionStatus.NotRequested)
        {
            androidPermissionRequest = new PermissionRequest();
        }
#endif

#if UNITY_IOS
        iOSNotificationCenter.RequestAuthorization(
            AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound,
            true
        );
#endif
    }

    private void RegisterChannelIfNeeded()
    {
#if UNITY_ANDROID
        var channel = new AndroidNotificationChannel
        {
            Id = CHANNEL_ID,
            Name = "Daily Reminders",
            Importance = Importance.Default,
            Description = "Reminder notifications"
        };

        AndroidNotificationCenter.RegisterNotificationChannel(channel);
#endif
    }

    public void ScheduleSmartNotifications()
    {
        CancelAllScheduledNotifications();

        ScheduleOne(
            GetFutureDateTime(firstNotifyAfterDays, hour8, minute),
            title,
            body8h,
            "notify_1"
        );

        ScheduleOne(
            GetFutureDateTime(secondNotifyAfterDays, hour12, minute),
            title,
            body12h,
            "notify_2"
        );

        ScheduleOne(
            GetFutureDateTime(thirdNotifyAfterDays, hour20, minute),
            title,
            body20h,
            "notify_3"
        );
    }

    private DateTime GetFutureDateTime(int afterDays, int hour, int minute)
    {
        DateTime target = DateTime.Now.Date.AddDays(afterDays)
            .AddHours(hour)
            .AddMinutes(minute);

        if (target <= DateTime.Now)
            target = target.AddDays(1);

        return target;
    }

    private void ScheduleOne(DateTime fireTime, string title, string body, string identifier)
    {
#if UNITY_ANDROID
        var notification = new AndroidNotification
        {
            Title = title,
            Text = body,
            FireTime = fireTime,
            SmallIcon = "default",
            LargeIcon = "default"
        };

        AndroidNotificationCenter.SendNotification(notification, CHANNEL_ID);
#endif

#if UNITY_IOS
        var trigger = new iOSNotificationTimeIntervalTrigger
        {
            TimeInterval = fireTime - DateTime.Now,
            Repeats = false
        };

        var notification = new iOSNotification
        {
            Identifier = identifier,
            Title = title,
            Body = body,
            ShowInForeground = true,
            ForegroundPresentationOption = PresentationOption.Alert | PresentationOption.Sound,
            Trigger = trigger
        };

        iOSNotificationCenter.ScheduleNotification(notification);
#endif
    }

    public void CancelAllScheduledNotifications()
    {
#if UNITY_ANDROID
        AndroidNotificationCenter.CancelAllScheduledNotifications();
        AndroidNotificationCenter.CancelAllDisplayedNotifications();
#endif

#if UNITY_IOS
        iOSNotificationCenter.RemoveAllScheduledNotifications();
        iOSNotificationCenter.RemoveAllDeliveredNotifications();
#endif
    }
}