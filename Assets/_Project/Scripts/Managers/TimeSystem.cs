/*
 * Copyright (c) CookApps - Purple X Purple
 * 임채영(cylim@cookapps.com)
 */

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Text;
using UnityEngine;
using CookApps.Obfuscator;
using RabbitDog;
using R3;
using WholeMart.Common;

public sealed class TimeSystem : Singleton<TimeSystem>
{
    #region Fields

    private const DayOfWeek ResetDayOfWeek = DayOfWeek.Monday;      // 해당 날짜 기준으로 다음주를 정의함
    private const int TimeSec = 1000;                               // 1초, millisecond
    private const int TimeQuarterSec = 250;                         // 1/4초, millisecond

    private ObfuscatorLong _serverUnixTime;
    private ObfuscatorDouble _startSinceTime;
    private DateTime _cachingHour;
    private DateTime _cachingDay;
    private DateTime _cachingDayUtc10;
        private CancellationTokenSource _cancellationTokenSource;

    #endregion


    #region Properties

    internal bool IsInitialized { get; private set; }
    // internal DateTime ServerTime => _serverUnixTime.Value.ToDate();
    // internal DateTime CurrentLocalTime => CurrentTime.ToLocalTime();

    /// <summary>
    /// UTC+10 기준 파라미터
    /// </summary>
    internal long CurrentUnixTimestampUtc10 => CurrentTimeUtc10.ToLongTimestamp();
    internal DateTime TodayUtc10 => CurrentTimeUtc10.Date;
    internal DateTime NextDayUtc10 => TodayUtc10.AddDays(1).Date;
    internal TimeSpan RemainTimeToNextDayUtc10 => NextDayUtc10 - CurrentTimeUtc10; // UTC+10기준, 다음날까지 남은 시간
    internal DateTime CurrentTimeUtc10
    {
        get
        {
            // if (_serverUnixTime == 0)
            {
                var time = DateTime.UtcNow.AddHours(-10);  
                return time;
            }
            // else
            // {
            //     var time = GrpcManager.Instance.DateTimeOffest.UtcNow.DateTime.AddHours(-10);
            //     return time;
            // }
        }
    }

    /// <summary>
    /// UTC 기준 파라미터
    /// </summary>
    internal long CurrentUnixTimestamp => CurrentTime.ToLongTimestamp();
    internal DateTime Today => CurrentTime.Date;
    //internal DateTime NextDay => Today.AddDays(1).Date;
    //internal TimeSpan RemainTimeToNextDay => NextDay - CurrentTime; // 다음날까지 남은 시간
    internal DateTime CurrentTime
    {
        get
        {
            // if (_serverUnixTime == 0)
            {
                var time = DateTime.UtcNow;
                return time;
            }
            // else
            // {
            //     //var time = ServerTime.AddSeconds(Time.realtimeSinceStartupAsDouble - _startSinceTime);
            //     //var time = DateTime.UtcNow; // TODO 서버 시간을 사용하지 않기 위해 임시로 사용
            //
            //     var time = GrpcManager.Instance.DateTimeOffest.UtcNow.DateTime;
            //     return time;
            // }
        }
    }

    // /// <summary>
    // /// 다음 주 까지 남은시간 (기준 요일 utc 00시)
    // /// </summary>
    // internal TimeSpan RemainTimeToNextWeek
    // {
    //     get
    //     {
    //         var today = Today.DayOfWeek;

    //         var daysToAdd = ((int) ResetDayOfWeek - (int) today + 7) % 7;
    //         if (daysToAdd == 0)
    //         {
    //             daysToAdd = 7;
    //         }

    //         var nextMonday = Today.AddDays(daysToAdd);
    //         return nextMonday - CurrentTime;
    //     }
    // }

    #endregion


    #region Events

    internal static event Action OnQuarterSecond;             // 이벤트 1/4 초 발생
    internal static event Action OnSecond;                    // 이벤트 1초 발생
    internal static event Action OnHour;                      // 이벤트 시간 발생
    internal static event Action OnNextDayFirstPriority;      // 이벤트 일 발생
    internal static event Action OnNextDay;                   // 이벤트 일 발생
    internal static event Action OnNextDayUtc10FirstPriority; // UTC+10기준, 이벤트 일 발생
    internal static event Action OnNextDayUtc10;              // UTC+10기준, 이벤트 일 발생

    #endregion

    //-------------- internal, public Methods --------------//
    /// <summary>
    /// TimeManager 초기화 (서버 UnixTime 받은 후 최초 1번 수행)
    /// </summary>
    /// <param name="unixTime"></param>
    internal static void Initialize(long unixTime)
    {
        // Instance.OnQuarterSecond.RemoveAll();
        // Instance.OnSecond.RemoveAll();
        // Instance.OnNextDay.RemoveAll();

        UpdateServerTick(unixTime);

        Instance._cachingHour = Instance.CurrentTime;
        Instance._cachingDay = Instance.Today;
        Instance._cachingDayUtc10 = Instance.TodayUtc10;
        
        StartTimeProgress();

        Instance.IsInitialized = true;
    }

    /// <summary>
    /// 서버 unixTime 업데이트
    /// </summary>
    /// <param name="unixTime"></param>
    internal static void UpdateServerTick(long unixTime)
    {
        Instance._serverUnixTime = unixTime;
        Instance._startSinceTime = Time.realtimeSinceStartupAsDouble;
    }

    internal static void StartTimeProgress()
    {
        if (Instance._cancellationTokenSource != null)
        {
            Instance._cancellationTokenSource.Cancel();
        }
        Instance._cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = Instance._cancellationTokenSource.Token;

        Instance.TimeProgress(cancellationToken, Instance._startSinceTime % 1).Forget();
        Instance.QuarterTimeProgress(cancellationToken, Instance._startSinceTime % 1).Forget();
    }

    internal static void StopTimeProgress()
    {
        Instance._cancellationTokenSource?.Cancel();
        Instance._cancellationTokenSource = null;
    }

    //-------------- protected, private Methods --------------//
    private async UniTaskVoid TimeProgress(CancellationToken token, double decimalTime)
    {
        //pxp.Log(ZString.Format("[시간] TimeManager Current Time : {0}", CurrentTime));
        //pxp.Log(ZString.Format("[시간] TimeManager Local Time : {0}", CurrentLocalTime));

        await UniTask.Delay(TimeSpan.FromSeconds(decimalTime), DelayType.Realtime, cancellationToken: token);

        while (true)
        {
            OnSecond?.Invoke();

            if (Today > _cachingDay)
            {
                OnNextDayFirstPriority?.Invoke();
                OnNextDay?.Invoke();
                _cachingDay = Today;
            }

            if (TodayUtc10 > _cachingDayUtc10)
            {
                OnNextDayUtc10FirstPriority?.Invoke();
                OnNextDayUtc10?.Invoke();
                _cachingDayUtc10 = TodayUtc10;
            }

            if (CurrentTime.Hour != _cachingHour.Hour)
            {
                OnHour?.Invoke();
                _cachingHour = CurrentTime;
            }

            await UniTask.Delay(TimeSec, DelayType.Realtime, cancellationToken: token);
        }
    }

    private async UniTaskVoid QuarterTimeProgress(CancellationToken token, double decimalTime)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(decimalTime), DelayType.Realtime, cancellationToken: token);

        while (true)
        {
            OnQuarterSecond?.Invoke();

            await UniTask.Delay(TimeQuarterSec, DelayType.Realtime, cancellationToken: token);
        }
    }
}
