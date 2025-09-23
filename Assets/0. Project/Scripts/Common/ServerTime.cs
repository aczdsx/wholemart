using System;
using RabbitDog;
using UnityEngine;

namespace WholeMart.Common
{
    public enum ServerTimeState
    {
        Invalid,
        Valid
    }

    public class ServerTime : Singleton<ServerTime>
    {
        private DateTime serverDate = DateTime.UtcNow;
        private float receivedTime;
        private static ServerTimeState state = ServerTimeState.Invalid;

        public static bool IsValidServerTime { get => state == ServerTimeState.Valid; }
        public static DateTime GetServerTime()
        {
            if (false)
            // if (isProd)
            {
                return Instance.GetServerTimeInternal();
            }
            else
            {
                return DateTime.UtcNow;
            }
        }

        private DateTime GetServerTimeInternal()
        {
            var sec = Time.realtimeSinceStartup - receivedTime;
            // Debug.Log($"ServerTime.GetServerTimeInternal : {serverDate} + ({Time.realtimeSinceStartup} - {receivedTime})");
            return serverDate.AddSeconds(sec);
        }

        public static bool TryGetServerTime(out DateTime ret)
        {
            ret = GetServerTime();
            return IsValidServerTime;
        }

        public bool IsDifferentDay(DateTime oldDateTime)
        {
            DateTime nowDate = GetServerTime();
            if (oldDateTime >= nowDate || oldDateTime.Year == nowDate.Year && oldDateTime.Month == nowDate.Month && oldDateTime.Day == nowDate.Day)
                return false;
            return true;
        }

        public void HandleServerTime(int serverTime)
        {
            if (serverTime == 0)
                serverTime = DateTime.UtcNow.ToIntTimestamp();
            receivedTime = Time.realtimeSinceStartup;
            serverDate = serverTime.ToDateTime();

            //Debug.Log($"ServerTime.HandleServerTime : {serverDate} + {receivedTime}");
        }
    }
}
