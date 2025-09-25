using System;
using MemoryPack;
using RabbitDog.CypherPrefs;

[MemoryPackable]
public partial class TimerData
{
    public long StartTimeUnix;
    public long EndTimeUnix;
}

public class TimerDataSourceImpl : Preference<TimerType, TimerData>, ITimerDataSource
{
    public TimerDataSourceImpl() : base(PreferenceGetterSetter.Default) { }

    public bool GetTimer(TimerType type, out DateTime startTime, out DateTime endTime)
    {
        var timerData = GetData(type);
        if (timerData == null)
        {
            startTime = DateTime.MinValue;
            endTime = DateTime.MinValue;
            return true;
        }
        
        startTime = timerData.StartTimeUnix.ToDate();
        endTime = timerData.EndTimeUnix.ToDate();
        return false;
    }

    public void SaveTimer(TimerType type, DateTime startTime, DateTime endTime)
    {
        var timerData = GetData(type);
    
        if (timerData != null)
        {
            timerData.StartTimeUnix = startTime.ToUnixTimestamp();
            timerData.EndTimeUnix = endTime.ToUnixTimestamp();
            isDirty = true;
        }
        else
        {
            SetData(type, new TimerData
            {
                StartTimeUnix = startTime.ToUnixTimestamp(),
                EndTimeUnix = endTime.ToUnixTimestamp()
            });
        }
        Save();
    }

    public void ClearTimer(TimerType type)
    {
        RemoveData(type);
    }

    public override string PreferenceKey => "TimerData";
}
