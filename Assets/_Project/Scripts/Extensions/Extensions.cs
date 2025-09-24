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

        // public static DateTime ToDateTime(this ObfuscatorInt value)
        // {
        //     return Epoch.AddSeconds(value);
        // }

        public static long ToLongTimestamp(this DateTime value)
        {
            TimeSpan elapsedTime = value - Epoch;
            return (long)elapsedTime.TotalMilliseconds;
        }

        public static DateTime ToDateTime(this long value)
        {
            return Epoch.AddMilliseconds(value);
        }

        // public static DateTime ToDateTime(this ObfuscatorLong value)
        // {
        //     return Epoch.AddMilliseconds(value);
        // }
    
        public static string RemainingTime(this DateTime value)
        {
            var timeSpan = value - ServerTime.GetServerTime();
            if (timeSpan.Days > 0)
                return ZString.Format("{0}d", timeSpan.Days);
            if (timeSpan.Hours > 0)
                return ZString.Format("{0}h", timeSpan.Hours);
            return ZString.Format("{0}m", timeSpan.Minutes);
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

        public static PropType ToPropType(this eSpecialProp specialProp)
        {
            return specialProp switch
            {
                eSpecialProp.Special_Lightning => PropType.Booster_Rocket,
                eSpecialProp.Special_Clock => PropType.Booster_Time,
                eSpecialProp.Special_Bomb => PropType.Booster_Rocket,
                _ => PropType.None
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
            return key;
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
