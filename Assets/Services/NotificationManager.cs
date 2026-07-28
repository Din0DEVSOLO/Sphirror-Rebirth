using UnityEngine;
using System;
using UnityEngine.Android;

// Подключаем пространства имен в зависимости от платформы
#if UNITY_ANDROID
using Unity.Notifications.Android;
#elif UNITY_IOS
using Unity.Notifications.iOS;
#endif

public class NotificationManager : MonoBehaviour
{
    private const string AndroidChannelId = "reminder_channel";
    private static NotificationManager instance;

    void Awake()
    {
        // СИНГЛЕТОН: Защита от дублирования объекта при перезапуске сцены
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
#if UNITY_ANDROID
        // 1. Создаем канал для уведомлений
        var channel = new AndroidNotificationChannel()
        {
            Id = AndroidChannelId,
            Name = "Hey there!",
            Importance = Importance.High,
            Description = "It's time to pass new level!",
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);

        // 2. Очищаем старые уведомления, так как игрок зашел в игру
        AndroidNotificationCenter.CancelAllNotifications();

        // 3. ЗАПРОС РАЗРЕШЕНИЯ (Для Android 13+)
        if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
        {
            Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
        }

#elif UNITY_IOS
        // Настройка для iOS (сработает в будущем, когда переключите платформу)
        StartCoroutine(RequestIOSPermissions());
        iOSNotificationCenter.CancelAllScheduledNotifications();
#endif
    }

#if UNITY_IOS
    private System.Collections.IEnumerator RequestIOSPermissions()
    {
        var authorizationOption = AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound;
        using (var req = new AuthorizationRequest(authorizationOption, true))
        {
            while (!req.IsFinished)
            {
                yield return null;
            }
        }
    }
#endif

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            ScheduleNotification();
        }
        else
        {
#if UNITY_ANDROID
            AndroidNotificationCenter.CancelAllNotifications();
#elif UNITY_IOS
            iOSNotificationCenter.CancelAllScheduledNotifications();
#endif
        }
    }

    void OnApplicationQuit()
    {
        ScheduleNotification();
    }

    void ScheduleNotification()
    {
        string title = "Hey there!";
        string text = "It's time to pass new level!";

        DateTime fireTime = DateTime.Now.AddDays(3);
        TimeSpan iosTimeInterval = TimeSpan.FromDays(3);


#if UNITY_ANDROID
        // ИСПРАВЛЕНИЕ: Очищаем очередь перед отправкой, чтобы убрать возможный дубликат от OnApplicationQuit
        AndroidNotificationCenter.CancelAllNotifications();

        // Отправка на Android
        var androidNotification = new AndroidNotification()
        {
            Title = title,
            Text = text,
            FireTime = fireTime,
            SmallIcon = "icon_1",
            LargeIcon = "icon_0"
        };
        AndroidNotificationCenter.SendNotification(androidNotification, AndroidChannelId);

#elif UNITY_IOS
        // ИСПРАВЛЕНИЕ для iOS: Очищаем старые запланированные пуши перед созданием нового
        iOSNotificationCenter.CancelAllScheduledNotifications();

        // Отправка на iOS
        var iosNotification = new iOSNotification()
        {
            Identifier = "reminder_notification",
            Title = title,
            Body = text,
            ShowInForeground = true,
            ForegroundPresentationOption = PresentationOption.Alert | PresentationOption.Sound,
            Trigger = new iOSNotificationTimeIntervalTrigger()
            {
                TimeInterval = iosTimeInterval,
                Repeats = false
            }
        };
        iOSNotificationCenter.ScheduleNotification(iosNotification);
#endif
    }
}