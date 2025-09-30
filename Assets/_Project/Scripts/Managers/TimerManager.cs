using System;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using RabbitDog;
using WholeMart.Common;

public interface ITimerDataSource {
    bool GetTimer(TimerType type, out DateTime startTime, out DateTime endTime);
    void SaveTimer(TimerType type, DateTime startTime, DateTime endTime);
    void ClearTimer(TimerType type);
}

public enum TimerType {
    None,
    InfiniteHeartTimer,
    InfiniteReadyRocketTimer,
    InfiniteReadySandglassTimer,
    MultiplierMilestone,
    IncrementHeart,
    Milestone,
}

public enum TimerEventType {
    TimerAdded,        // 타이머가 시작되거나 연장되었을 때 호출
    TimerRunning,      // 타이머가 돌고 있을 때 초당 호출
    TimerEnd           // 타이머가 종료됬을 때 호출
}

class TimerListener {

    public TimerListener(int key, TimerEventType eventType, Action<DateTime, DateTime> callback) {
        this.key = key;
        this.eventType = eventType;
        this.callback = callback;
        isEventInvoked = false;
    }

    public readonly int key;
    public readonly TimerEventType eventType;
    public readonly Action<DateTime, DateTime> callback;
    public bool isEventInvoked;
}

public class TimerManager : Singleton<TimerManager> {
    private ITimerDataSource dataSource;
    private Dictionary<TimerType, List<TimerListener>> listenersDict = new ();
    private int listenerKey = 0;

    private List<KeyValuePair<TimerType, TimerListener>> willAddListeners = new List<KeyValuePair<TimerType, TimerListener>>();
    private List<KeyValuePair<TimerType, int>> willRemoveListeners = new List<KeyValuePair<TimerType, int>>();

    public void Initialize(ITimerDataSource dataSource) {
        this.dataSource = dataSource;
        Update().Forget();
    }

    #region Listener logic
    public int AddListener(TimerType type, TimerEventType eventType, Action<DateTime, DateTime> callback) {
        willAddListeners.Add(new KeyValuePair<TimerType, TimerListener>(type, new TimerListener(++listenerKey, eventType, callback)));
        return listenerKey;
    }

    public void RemoveListener(TimerType type, int key) {
        willRemoveListeners.Add(new KeyValuePair<TimerType, int>(type, key));
    }

    private async UniTask Update() {
        while (true) {
            if (willRemoveListeners.Count > 0) {
                for (int i = 0; i < willRemoveListeners.Count; i++) {
                    var type = willRemoveListeners[i].Key;
                    var key = willRemoveListeners[i].Value;
                    if (listenersDict.ContainsKey(type)) {
                        var listeners = listenersDict[type];
                        listeners.RemoveAll(x => x.key == key);
                    }

                    willAddListeners.RemoveAll(x => x.Key == type && x.Value.key == key);
                }
                willRemoveListeners.Clear();
            }

            var serverTime = ServerTime.GetServerTime();
            foreach (var pair in listenersDict) {
                if (!dataSource.GetTimer(pair.Key, out var saveStartTime, out var saveEndTime))
                    continue;
                for (int i = 0; i < pair.Value.Count; i++) {
                    switch (pair.Value[i].eventType) {
                        case TimerEventType.TimerRunning: {
                            if (saveStartTime <= serverTime && serverTime <= saveEndTime) {
                                pair.Value[i].callback.Invoke(saveStartTime, saveEndTime);
                            }
                        }
                            break;
                        case TimerEventType.TimerEnd: {
                            if (!pair.Value[i].isEventInvoked && saveEndTime < serverTime) {
                                pair.Value[i].isEventInvoked = true;
                                pair.Value[i].callback.Invoke(saveStartTime, saveEndTime);
                            }
                        }
                            break;
                    }
                }
            }

            if (willAddListeners.Count > 0) {
                for (int i = 0; i < willAddListeners.Count; i++) {
                    List<TimerListener> listeners;
                    var type = willAddListeners[i].Key;
                    var listener = willAddListeners[i].Value;
                    if (listenersDict.ContainsKey(type)) {
                        listeners = listenersDict[type];
                    } else {
                        listeners = new List<TimerListener>();
                        listenersDict.Add(type, listeners);
                    }
                    listeners.Add(listener);
                }
                willAddListeners.Clear();
            }

            await UniTask.Delay(333);
        }
    }
    #endregion

    public bool IsRunning(TimerType type) {
        if (!dataSource.GetTimer(type, out var saveStartTime, out var saveEndTime))
            return false;

        var serverTime = ServerTime.GetServerTime();
        if (saveStartTime <= serverTime && serverTime <= saveEndTime) {
            return true;
        } else {
            dataSource.ClearTimer(type);
            return false;
        }
    }

    public void AddTimer(TimerType type, int min) {
        AddTimerSecond(type, min * 60);
    }

    public void AddTimerSecond(TimerType type, int seconds) {
        var serverTime = ServerTime.GetServerTime();

        if (dataSource.GetTimer(type, out var startTime, out var endTime)) {
            if (endTime < serverTime || serverTime < startTime) {
                startTime = serverTime;
                endTime = startTime;
            }
            endTime = endTime.AddSeconds(seconds);
        } else {
            startTime = serverTime;
            endTime = startTime.AddSeconds(seconds);
        }

        if (listenersDict.ContainsKey(type)) {
            for (int i = 0; i < listenersDict[type].Count; i++) {
                if (listenersDict[type][i].eventType == TimerEventType.TimerAdded) {
                    listenersDict[type][i].callback.Invoke(startTime, endTime);
                }

                if (listenersDict[type][i].eventType == TimerEventType.TimerEnd) {
                    listenersDict[type][i].isEventInvoked = false;
                }
            }
        }

        dataSource.SaveTimer(type, startTime, endTime);
    }

    public void AddTimer(TimerType type, DateTime endTime) {
        var serverTime = ServerTime.GetServerTime();
        if (dataSource.GetTimer(type, out var savedStartTime, out var savedEndTime)) {
            if (endTime == savedEndTime) {
                return;
            }
            if (endTime < savedEndTime) {
                Debug.LogWarning($"AddTimer {type} savedTime({savedEndTime}) is longer than passedTime({endTime})");
            }
        } else {
            savedStartTime = serverTime;
        }

        if (listenersDict.ContainsKey(type)) {
            for (var i = 0; i < listenersDict[type].Count; i++) {
                if (listenersDict[type][i].eventType == TimerEventType.TimerAdded) {
                    listenersDict[type][i].callback.Invoke(savedStartTime, endTime);
                }

                if (listenersDict[type][i].eventType == TimerEventType.TimerEnd) {
                    listenersDict[type][i].isEventInvoked = false;
                }
            }
        }
        dataSource.SaveTimer(type, savedStartTime, endTime);
    }

    public void RemoveTimer(TimerType type) {
        dataSource.ClearTimer(type);
    }

    public DateTime GetEndTime(TimerType type) {
        dataSource.GetTimer(type, out var startTime, out var endTime);
        return endTime;
    }
}
