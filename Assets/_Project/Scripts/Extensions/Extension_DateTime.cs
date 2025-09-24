/*
 * Copyright (c) CookApps - Purple X Purple
 * 임채영(cylim@cookapps.com)
 */

using System;
using UnityEngine;

internal static partial class PxpEx
{
    internal static readonly DateTime Jan1st1970 = new(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// DateTime -> 날짜 카운트 변환
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    public static long ToDays(this DateTime dateTime)
    {
        var timeSpan = new TimeSpan((dateTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks);
        return (long) timeSpan.TotalDays;
    }

    /// <summary>
    /// [long] 해당 UnixTime을 DateTime으로 변환
    /// </summary>
    internal static DateTime ToDate(this long unixTime)
    {
        DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(unixTime);
        return dateTimeOffset.UtcDateTime;
    }

    /// <summary>
    /// [int] 해당 UnixTime을 DateTime으로 변환
    /// </summary>
    internal static DateTime ToDate(this int unixTime)
    {
        return ToDate((long) unixTime);
    }

    /// <summary>
    /// [long] 해당 UnixTime을 LocalDateTime으로 변환
    /// </summary>
    internal static DateTime ToLocalDate(this long unixTime)
    {
        DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(unixTime);
        return dateTimeOffset.LocalDateTime;
    }

    /// <summary>
    /// [int] 해당 UnixTime을 LocalDateTime으로 변환
    /// </summary>
    internal static DateTime ToLocalDate(this int unixTime)
    {
        return ToLocalDate((long) unixTime);
    }

    /// <summary>
    /// DateTime을 UnixTime으로 변환
    /// </summary>
    internal static long ToUnixTimestamp(this DateTime date)
    {
        // var dateTimeOffset = new DateTimeOffset(date);
        // return dateTimeOffset.ToUnixTimeSeconds();
        return (long) (date - Jan1st1970).TotalSeconds;
    }

    /// <summary>
    /// UnixTime Zero
    /// </summary>
    /// <returns></returns>
    internal static DateTime UnixZeroToDate()
    {
        return DateTimeOffset.FromUnixTimeSeconds(0).UtcDateTime;
    }

    /// <summary>
    /// TimeSpan Clamp
    /// </summary>
    internal static TimeSpan Clamp(this TimeSpan value, TimeSpan min, TimeSpan max)
    {
        if (min > max)
        {
            Debug.LogError("TimeSpan Clamp Error");
            return value;
        }

        return value < min ? min : value > max ? max : value;
    }

    /// <summary>
    /// oldDate기준으로 newDate가 날짜가 지났는지 확인하는 함수
    /// </summary>
    internal static bool HasDatePassed(DateTime oldDate, DateTime newDate, int dayCount = 1)
    {
        TimeSpan timeDifference = newDate.Date - oldDate.Date;
        return timeDifference.Days >= dayCount;
    }

    /// <summary>
    /// 다음주가 되었는지 체크하는
    /// </summary>
    internal static bool IsPastNextWeek(DateTime date1, DateTime date2, DayOfWeek resetDayOfWeek = DayOfWeek.Monday)
    {
        // date1이 월요일이 아니면, 다음 월요일로 설정
        int daysUntilNextMonday = ((int) resetDayOfWeek - (int) date1.DayOfWeek + 7) % 7;
        if (daysUntilNextMonday == 0)
        {
            // 이미 월요일이면 다음 월요일로 설정해야 하므로 7일을 추가
            daysUntilNextMonday += 7;
        }

        // 다음 주 월요일을 계산
        DateTime nextWeek = date1.Date.AddDays(daysUntilNextMonday);

        // date2가 nextWeek와 같거나 그 이후인지 검사
        return date2 >= nextWeek;
    }
}
