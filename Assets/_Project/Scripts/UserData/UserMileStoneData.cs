using System;
using System.Collections.Generic;
using System.Linq;
using MemoryPack;
using WholeMart.Common;

namespace WholeMart
{
    [MemoryPackable]
    public sealed partial class MileStoneData
    {
        public int _id;
        public bool _isRewarded;

        internal MileStoneData(int id)
        {
            _id = id;
        }
        
        [MemoryPackIgnore] public SpecChallenge Spec => SpecDataManager.Instance.SpecChallenge.Get(_id);
        
        internal bool CanReward(int currentPoint)
        {
            return !_isRewarded && currentPoint >= (Spec?.asset_value_acc ?? int.MaxValue);
        }
    }

    [MemoryPackable]
    public sealed partial class UserMileStoneData
    {
        public int _season;
        public int _endTimestamp;
        public List<MileStoneData> _mileStones = new();
        public int _point;
        public int _unclaimedPoint;
        public bool _isShowIntro;
    }

    public sealed class UserMileStoneDataContainer : UserDataContainerBase<UserMileStoneData>
    {
        public override string PreferenceKey => "UserMileStoneData";

        internal int Season => data._season;
        internal int EndTimestamp => data._endTimestamp;
        internal List<MileStoneData> MileStones => data._mileStones;
        internal int Point => data._point - data._unclaimedPoint;
        internal int UnclaimedPoint => data._unclaimedPoint;
        internal bool IsShowIntro => data._isShowIntro;
        internal int MaxLevel => data._mileStones.Count;
        internal MileStoneData CurrentMileStone => CurrentLevel < data._mileStones.Count ? data._mileStones[CurrentLevel] : null;
        internal int CurrentLevel
        {
            get
            {
                for (var i = 0; i < data._mileStones.Count; i++)
                {
                    if (!data._mileStones[i]._isRewarded)
                        return i;
                }
                return 0;
            }
        }
        internal int TrimmedPoint
        {
            get
            {
                if (CurrentLevel == 0 || data._mileStones.Count == 0)
                    return 0;
                
                return Point - data._mileStones[CurrentLevel - 1].Spec.asset_value_acc;
            }
        }
        internal int NeedPoint
        {
            get
            {
                if (CurrentLevel >= data._mileStones.Count || data._mileStones.Count == 0)
                    return 0;
                
                return data._mileStones[CurrentLevel].Spec.asset_value_acc - (CurrentLevel == 0 ? 0 : data._mileStones[CurrentLevel - 1].Spec.asset_value_acc);
            }
        }

        public override void InitData()
        {
            Load();
            data._unclaimedPoint = 0;
            CheckSeason();
            TimerManager.Instance.AddTimer(TimerType.Milestone, data._endTimestamp.ToDateTime());
            TimerManager.Instance.AddListener(TimerType.Milestone, TimerEventType.TimerEnd, SeasonEnded);
        }

        private void SeasonEnded(DateTime startTime, DateTime endTime)
        {
            CheckSeason();
        }

        private (int seasonId, int seasonEndTimestamp) GetGlobalChallengeIdByCurrentTime()
        {
            // 전체 챌린지 종류 수 : 4
            var totalChallengeTypeCount = SpecDataManager.Instance.GetTotalChallengeTypeCount();
            // 챌린지 하나당 기간 (일) : 3
            var periodDay = SpecOptionDict.ChallengePeriodDay;
            // 글로벌 챌린지 시작 시간
            var startDateTime = SpecOptionDict.ChallengeStartDate;
            // 현재 시간
            var nowDateTime = ServerTime.GetServerTime();
            // 시간 차이 (일)
            var spanDays = (nowDateTime - startDateTime).Days;
            var oneCycleDay = totalChallengeTypeCount * periodDay;
            // var i = spanDays / periodDay;
            var mod = spanDays % oneCycleDay;
            var challengeId = mod / periodDay + 1;
            var seasonEndTimestamp = (int)(startDateTime.AddDays(spanDays - mod + oneCycleDay) - new System.DateTime(1970, 1, 1)).TotalSeconds;
            return (challengeId, seasonEndTimestamp);
        }

        public void CheckSeason()
        {
            var currentSeason = GetGlobalChallengeIdByCurrentTime();
            if (data._season != currentSeason.seasonId)
            { 
                SetSeason(currentSeason.seasonId, currentSeason.seasonEndTimestamp);
            }
        }

        internal void TryAddMileStoneData(List<SpecChallenge> specs)
        {
            foreach (var spec in specs)
            {
                var isExist = false;
                foreach (var item in data._mileStones)
                {
                    if (item._id == spec.id)
                    {
                        // 이미 존재
                        isExist = true;
                    }
                }
                if (isExist)
                    continue;

                var subData = new MileStoneData(spec.id);
                data._mileStones.Add(subData);
            }

            data._mileStones.Sort((x, y) => x._id.CompareTo(y._id));

            isDirty = true;
        }

        internal void ResetAll()
        {
            data._season = 0;
            data._mileStones.Clear();
            data._point = 0;
            data._unclaimedPoint = 0;
            data._isShowIntro = false;
            isDirty = true;
        }

        internal void SetSeason(int season, int endTimestamp)
        {
            ResetAll();
            data._season = season;
            data._endTimestamp = endTimestamp;
            var specs = SpecDataManager.Instance.SpecChallenge.All.Where(x => x.challenge_id == season).ToList();
            TryAddMileStoneData(specs);
            isDirty = true;
        }

        internal void AddPoint(int point)
        {
            data._point += point;
            data._unclaimedPoint += point;
            isDirty = true;
        }

        internal void SubtractUnclaimedPoint(int point)
        {
            data._unclaimedPoint -= point;
            isDirty = true;
        }

        internal void SetShowIntro()
        {
            data._isShowIntro = true;
            isDirty = true;
        }

        internal bool TryClaimCurrentMileStone(RewardBundle rewardBundle = null)
        {
            var currentMileStone = CurrentMileStone;
            if (currentMileStone == null)
                return false;

            if (!currentMileStone.CanReward(Point))
                return false;

            currentMileStone._isRewarded = true;
            isDirty = true;

            var rewards = currentMileStone.Spec?.RewardGroups;
            if (rewards != null)
            {
                var assetData = UserDataManager.Instance.GetAssetData();
                for (var i = 0; i < rewards.Count; i++)
                {
                    var reward = rewards[i];
                    assetData.AddReward(reward);
                    rewardBundle?.Add(reward, reward.RewardAmount);
                }
            }

            return true;
        }
    }
}
