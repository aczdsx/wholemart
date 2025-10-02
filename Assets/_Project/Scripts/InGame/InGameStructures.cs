using System;
using System.Collections.Generic;
using System.Linq;

namespace WholeMart.InGame
{
    public class InGameMission
    {
        public int MissionIndex;
        public PropType PropType;
        public int MissionCount;
        public int CurrentCount;
        public bool IsComplete => MissionCount <= CurrentCount;
    }

    public struct InGameChallengeInfo
    {
        public int ChallengeId;
        public PropType PropType;
        public int PropCount;
    }

    public interface IStageInfo
    {
        int Id { get; }
        int StageId { get; }
        Difficulty Difficulty { get; }
        int TimeLimitSec { get; }
        int ComboPerOneCycle { get; }
        int TutorialId { get; }
        string DisplayStageId { get; }
        int[] MissionIndexList { get; }
        int GetStarCountByLimitTime(float limitTime);
        IReadOnlyList<StagePropData> StagePropList { get; }
    }

    public class StagePropData
    {
        public readonly PropType propType;
        public readonly int propCount;

        public StagePropData(PropType propType, int propCount)
        {
            this.propType = propType;
            this.propCount = propCount;
        }
    }

    public class InGameEnterInfo
    {
        public IStageInfo StageInfo;
        public Dictionary<AssetType, int> Boosters;
        public bool IsAdBoost;
        public int CurrentStreakCount;
        public InGameChallengeInfo CurrentChallengeInfo;
        public bool IsInfHeart;
        public int FailCount;

        public bool IsUseReadyRocket => Boosters?.ContainsKey(AssetType.PreBooster1) ?? false;
        public bool IsUseReadySandglass => Boosters?.ContainsKey(AssetType.PreBooster2) ?? false;
    }

    public class ComboStatus
    {
        public int currentComboCount;
        public bool IsRunningComboBonus { get; private set; }
        public readonly int comboActivationCount;

        public ComboStatus()
        {
            this.comboActivationCount = 3; // maxFeverDuration;
            // this.decreaseThresholdDuration = decreaseThresholdDuration;
        }

        public static event Func<bool> OnComboBonusCanStart;
        public static event Action OnComboBonusEnd;

        public void EndComboBonus()
        {
            IsRunningComboBonus = false;
            currentComboCount = 0;
            OnComboBonusEnd?.Invoke();
        }

        public void OnMerged()
        {
            if (IsRunningComboBonus)
            {
                return;
            }

            currentComboCount++;
            if (currentComboCount < comboActivationCount)
            {
                return;
            }

            if (OnComboBonusCanStart?.Invoke() ?? false)
            {
                IsRunningComboBonus = true;
            }
        }
    }

    public class HintStatus
    {
        public float WaitElapsedTime;
        public float TimeUntilHint;
        public float MaxTimeUntilHint;

        public float HintDuration;
        public float HintElapsedTime;

        private bool isHintRunning;
        private bool isBlockHint;

        public static event Func<bool> OnHintStart;
        public static event Action OnHintEnd;
        public static event Action OnHintCancel;

        public HintStatus(float maxTimeUntilHint, float hintDuration)
        {
            MaxTimeUntilHint = maxTimeUntilHint;
            TimeUntilHint = maxTimeUntilHint;
            WaitElapsedTime = 0f;
            HintDuration = hintDuration;
            HintElapsedTime = 0f;
            isHintRunning = false;
        }

        public void Update(float dt)
        {
            if (!SettingOptions.IsHint)
                return;

            if (isBlockHint)
                return;

            if (!isHintRunning)
            {
                if (WaitElapsedTime < TimeUntilHint)
                {
                    WaitElapsedTime += dt;
                    if (WaitElapsedTime >= TimeUntilHint)
                    {
                        StartHint();
                    }
                }
            }
            else
            {
                if (HintElapsedTime < HintDuration)
                {
                    HintElapsedTime += dt;
                    if (HintElapsedTime >= HintDuration)
                    {
                        StopHint();
                    }
                }
            }
        }

        private void StartHint()
        {
            WaitElapsedTime = 0f;
            HintElapsedTime = 0f;
            if (OnHintStart?.Invoke() ?? false)
            {
                isHintRunning = true;
            }
        }

        private void StopHint()
        {
            OnHintEnd?.Invoke();
            WaitElapsedTime = 0f;
            HintElapsedTime = 0f;
            isHintRunning = false;
        }

        public void CancelHint()
        {
            OnHintCancel?.Invoke();
            WaitElapsedTime = 0f;
            HintElapsedTime = 0f;
            isHintRunning = false;
        }
    }
}
