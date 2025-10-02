using System;
using RabbitDog.Utility;
using Unity.Notifications;
using UnityEngine;
using WholeMart;
using WholeMart.Common;

public static class LocalNotificationManager
{
    private const string AndroidChannelId = "default_channel";
    private const string CommonCategory = "Common";
    
    public static void Initialize()
    {
        var arg = new NotificationCenterArgs();
        arg.AndroidChannelId = AndroidChannelId;
        arg.AndroidChannelDescription = "android default channel id";
        arg.AndroidChannelName = "Default Channel";
        arg.PresentationOptions = NotificationPresentation.Alert | NotificationPresentation.Badge |
                                  NotificationPresentation.Sound | NotificationPresentation.Vibrate;
        NotificationCenter.Initialize(arg);
        Check();
        CancelAll();

        AppLifeCycleEventsDispatcher.OnPause += OnApplicationPause;
        AppLifeCycleEventsDispatcher.OnResume += OnApplicationResume;
    }

    public static NotificationsPermissionRequest RequestPermission()
    {
        return NotificationCenter.RequestPermission();
    }

    public static void CancelAll()
    {
        NotificationCenter.CancelAllDeliveredNotifications();
        NotificationCenter.CancelAllScheduledNotifications();
        NotificationCenter.ClearBadge();
    }

    private static void OnApplicationResume()
    {
        Check();
        CancelAll();
    }

    private static void OnApplicationPause()
    {
        CancelAll();
        Schedule();
    }

    public static void Check()
    {
        var clickedNotification = NotificationCenter.LastRespondedNotification;
        if (!clickedNotification.HasValue)
            return;

        var clicked = clickedNotification.Value;
        RespondedLog(clicked);
    }

    public static void Schedule()
    {
        if (!SettingOptions.IsAlarm)
            return;
        if (!UserDataManager.IsAlive())
            return;
        Schedule_HeartFull();
        Schedule_Every19H(7);
        Schedule_DailyGift(7);
    }

    /// <summary>
    /// 출석 보너스, 기본 리셋 시스템
    /// </summary>
    private static void Schedule_DailyGift(int days)
    {
        //출석 미수령
        var stageData = UserDataManager.Instance.GetStageData();
        var nextReceiveTime = UserDataManager.Instance.GetAssetData().GetAssetExtra(AssetType.Attendance);
        var canReceive = nextReceiveTime < ServerTime.GetServerTime().ToIntTimestamp();
        if (stageData.NextStage >= SpecOptionDict.LockDailyGift && canReceive)
        {
            var curTime = ServerTime.GetServerTime();
            var isOver12 = curTime.Hour >= 12;
            var unitTime = isOver12
                ? new DateTime(curTime.Year, curTime.Month, curTime.Day, 12, 0, 0, 0, DateTimeKind.Local).AddDays(1)
                : new DateTime(curTime.Year, curTime.Month, curTime.Day, 12, 0, 0, 0, DateTimeKind.Local);
            for (var i = 0; i < days; i++)
            {
                CreateMealTimeNotification(CommonCategory, unitTime.AddDays(i), 0);
            }
        }
    }

    private static void Schedule_HeartFull()
    {
        
        var assetData = UserDataManager.Instance.GetAssetData();
        var maxHeart = assetData.GetMaxHeart();
        var curHeart = assetData.GetAssetAmount(AssetType.Heart);
        if (curHeart >= maxHeart)
        {
            return;
        }
        var leftTime = assetData.GetRemainHeartFullRecoverSeconds();
        if (leftTime <= 0)
        {
            return;
        }

        var notification = new Notification
        {
            Identifier = null,
            Title = LocalizationManager.Instance.GetString("LocalPush_HeartMax_Title"),
            Text = LocalizationManager.Instance.GetString("LocalPush_HeartMax_Desc"),
            Group = CommonCategory,
            Data = "HeartFull",
            ShowInForeground = false,
            Badge = 1
        };

        var when = ServerTime.GetServerTime().AddSeconds(leftTime);
        NotificationCenter.ScheduleNotification(notification, AndroidChannelId,
            new NotificationDateTimeSchedule(when));
        ScheduledLog(notification, when);
    }

    private static void Schedule_Every19H(int days)
    {
        var now = DateTime.Now;
    
        var index = 1;
        for (var i = 0; i < days; i++)
        {
            var next19 = new DateTime(now.Year, now.Month, now.Day, 19, 0, 0, 0, DateTimeKind.Local).AddDays(i);
            if (now < next19)
            {
                var notification = CreateMealTimeNotification(CommonCategory, next19, index++);
                if (notification.HasValue)
                {
                    NotificationCenter.ScheduleNotification(notification.Value, AndroidChannelId,
                        new NotificationDateTimeSchedule(next19));
                    ScheduledLog(notification.Value, next19);
                }
            }
        }
    }
    
    private static Notification? CreateMealTimeNotification(string category, DateTime target, int index)
    {
        var title = string.Empty;
        var text = string.Empty;
        var data = $"{index}_{target.DayOfWeek}_{target.Hour}";

        if (target.Hour == 19)
        {
            title = "LocalPush_Daily_Title";
            text = "LocalPush_Daily_Desc";
        }
        else if (target.Hour == 12)
        {
            title = "LocalPush_DailyGift_Title";
            text = "LocalPush_DailyGift_Desc";
        }
        var titleStr = LocalizationManager.Instance.GetString(title);
        var textStr = LocalizationManager.Instance.GetString(text);
        if (string.IsNullOrEmpty(titleStr) || string.IsNullOrEmpty(textStr))
            return null;
        
        var notification = new Notification
        {
            Identifier = null,
            Title = titleStr,
            Text = textStr,
            Group = category,
            Data = data,
            ShowInForeground = false,
            Badge = 1
        };
    
        return notification;
    }

    private static void ScheduledLog(Notification n, DateTime when)
    {
        Debug.Log($"Notification scheduled : [{n.Data}] [{n.Title}] [{n.Text}] : {when}");
    }

    private static void RespondedLog(Notification n)
    {
        Debug.Log($"Notification responded : [{n.Data}] [{n.Title}] [{n.Text}]");
    }
}
