using System;
using System.Collections.Generic;
using Cysharp.Text;
using UnityEngine.Pool;
using WholeMart.InGame.Prop;

namespace WholeMart.Common
{
    public static class DateTimeExtensions
    {
        private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static int ToIntTimestamp(this DateTime value)
        {
            TimeSpan elapsedTime = value - Epoch;
            return (int)elapsedTime.TotalSeconds;
        }

        public static int ToIntDate(this DateTime value)
        {
            return (value.Year * 10000) + (value.Month * 100) + value.Day;
        }

        public static DateTime FromIntDate(int value)
        {
            if (value == 0)
                return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var year = value / 10000;
            value %= 10000;

            var month = value / 100;
            var day = value % 100;

            return new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
        }

        public static DateTime ToDateTime(this int value)
        {
            return Epoch.AddSeconds(value);
        }

        public static long ToLongTimestamp(this DateTime value)
        {
            TimeSpan elapsedTime = value - Epoch;
            return (long)elapsedTime.TotalMilliseconds;
        }

        public static DateTime ToDateTime(this long value)
        {
            return Epoch.AddMilliseconds(value);
        }

        public static string RemainingTime(this DateTime value)
        {
            var timeSpan = value - ServerTime.GetServerTime();
            if (timeSpan.Days > 0)
                return ZString.Format("{0}d", timeSpan.Days);
            if (timeSpan.Hours > 0)
                return ZString.Format("{0}h", timeSpan.Hours);
            return ZString.Format("{0}m", timeSpan.Minutes);
        }
        
        /// <summary>
        /// 초 혹은 TimeSpan을 남은 시간 디스플레이용 시간으로 바꿔줌
        /// </summary>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public static string ToLeftTimeStringCommon(this int seconds, bool useShort = true)
        {
            return TimeSpan.FromSeconds(seconds).ToLeftTimeStringCommon(useShort);
        }

        public static string ToLeftTimeStringCommon(this TimeSpan leftTimeSpan, bool useShort = true)
        {
            string result;
            if (leftTimeSpan.Days > 0)
            {
                var daysString = useShort ? "LeftTime_Days_Short".Localize(leftTimeSpan.Days) : "LeftTime_Days_Long".Localize(leftTimeSpan.Days);
                var hoursString = useShort ? "LeftTime_Hours_Short".Localize(leftTimeSpan.Hours) : "LeftTime_Hours_Long".Localize(leftTimeSpan.Hours);
                result = ZString.Format("{0} {1}", daysString, hoursString);
            }
            else if (leftTimeSpan.Days > 0 && leftTimeSpan.Hours == 0)
            {
                var daysString = useShort ? "LeftTime_Days_Short".Localize(leftTimeSpan.Days) : "LeftTime_Days_Long".Localize(leftTimeSpan.Days);
                result = ZString.Format("{0}", daysString);
            }
            else
            {
                result = ToLeftTimeStringHHMMSS(leftTimeSpan);
            }

            return result;
        }

        public static string ToLeftTimeStringForItem(this int minutes, bool useShort = true)
        {
            return TimeSpan.FromMinutes(minutes).ToLeftTimeStringForItem(useShort);
        }

        public static string ToLeftTimeStringForItem(this TimeSpan leftTimeSpan, bool useShort = true)
        {
            string result;
            var totalHours = (int) leftTimeSpan.TotalHours;
            if (totalHours > 0 && leftTimeSpan.Minutes == 0)
            {
                var hourString = useShort ? "LeftTime_Hours_Short".Localize(totalHours) : "LeftTime_Hours_Long".Localize(totalHours);
                result = ZString.Format("{0}", hourString);
            }
            else if (totalHours > 0)
            {
                var hourString = useShort ? "LeftTime_Hours_Short".Localize(totalHours) : "LeftTime_Hours_Long".Localize(totalHours);
                var minuteString = useShort ? "LeftTime_Minutes_Short".Localize(leftTimeSpan.Minutes) : "LeftTime_Minutes_Long".Localize(leftTimeSpan.Minutes);
                result = ZString.Format("{0} {1}", hourString, minuteString);
            }
            else if (leftTimeSpan.Minutes == 0)
            {
                var secondString = useShort ? "LeftTime_Seconds_Short".Localize(leftTimeSpan.Seconds) : "LeftTime_Seconds_Long".Localize(leftTimeSpan.Seconds);
                result = ZString.Format("{0}", secondString);
            }
            else if (leftTimeSpan.Seconds == 0)
            {
                var minuteString = useShort ? "LeftTime_Minutes_Short".Localize(leftTimeSpan.Minutes) : "LeftTime_Minutes_Long".Localize(leftTimeSpan.Minutes);
                result = ZString.Format("{0}", minuteString);
            }
            else
            {
                var minuteString = useShort ? "LeftTime_Minutes_Short".Localize(leftTimeSpan.Minutes) : "LeftTime_Minutes_Long".Localize(leftTimeSpan.Minutes);
                var secondString = useShort ? "LeftTime_Seconds_Short".Localize(leftTimeSpan.Seconds) : "LeftTime_Seconds_Long".Localize(leftTimeSpan.Seconds);
                result = ZString.Format("{0} {1}", minuteString, secondString);
            }

            return result;
        }

        public static string ToLeftTimeStringHHMMSS(this int seconds)
        {
            return TimeSpan.FromSeconds(seconds).ToLeftTimeStringHHMMSS();
        }

        public static string ToLeftTimeStringHHMMSS(this TimeSpan leftTimeSpan)
        {
            if (leftTimeSpan.TotalHours > 1)
            {
                return $"{(int) leftTimeSpan.TotalHours:00}:{leftTimeSpan.Minutes:00}:{leftTimeSpan.Seconds:00}";
            }
            else
            {
                return $"{(int) leftTimeSpan.TotalMinutes:#00}:{leftTimeSpan.Seconds:00}";
            }
        }

    }

    public static class EnumExtensions
    {
        public static string ToLocalizedString(this Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.Normal => "Difficulty_NORMAL".Localize(),
                Difficulty.Hard => "Difficulty_HARD".Localize(),
                Difficulty.VeryHard => "Difficulty_SUPER_HARD".Localize(),
                _ => difficulty.ToString()
            };
        }

        public static Type ToComponentType(this PropType propType)
        {
            return propType switch
            {
                PropType.Booster_Time => typeof(InGameSandglassProp),
                PropType.Booster_Rocket => typeof(InGameRocketProp),
                PropType.Ticket_1 or PropType.Ticket_2 or PropType.Ticket_3 or PropType.Ticket_4 => typeof(InGameChallengeProp),
                _ => typeof(InGameNormalProp)
            };
        }
    }
    
    public static class StringExtensions
    {
        public static string Localize(this string key)
        {
            return LocalizationManager.Instance.GetString(key);
        }
        
        public static string Localize<T>(this string key, T arg1)
        {
            return ZString.Format(key.Localize(), arg1);
        }
    }
}

public static class EnumerableExtensions
{
    public static List<TSource> ToListFromPool<TSource>(this IEnumerable<TSource> source)
    {
        if (source == null)
            return null;
        var d = ListPool<TSource>.Get();
        try
        {
            d.AddRange(source);
            return d;
        }
        catch
        {
            ListPool<TSource>.Release(d);
            throw;
        }
    }
}
