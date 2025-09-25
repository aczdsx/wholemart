using System.Collections.Generic;
using System.Linq;
using MemoryPack;
using RabbitDog.CypherPrefs;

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
            return !_isRewarded && currentPoint >= (Spec?.need_asset_value ?? int.MaxValue);
        }
    }

    [MemoryPackable]
    public sealed partial class UserMileStoneData
    {
        public int _season;
        public List<MileStoneData> _items = new();
        public int _level;
        public int _point;
        public int _unclaimedPoint;
        public bool _isServerStarted;
        public bool _isServerEnd;
        public bool _isShowIntro;
    }

    public sealed class UserMileStoneDataContainer : UserDataContainerBase<UserMileStoneData>
    {
        public override string PreferenceKey => "UserMileStoneData";

        internal int Season => data._season;
        internal List<MileStoneData> Items => data._items;
        internal int Level => data._level;
        internal int Point => data._point - data._unclaimedPoint;
        internal int UnclaimedPoint => data._unclaimedPoint;
        internal bool IsServerStarted => data._isServerStarted;
        internal bool IsServerEnd => data._isServerEnd;
        internal bool IsShowIntro => data._isShowIntro;
        internal int MaxLevel { get; private set; }
        internal int TrimedPoint { get; private set; }
        internal int NeedPoint { get; private set; }

        public override void InitData()
        {
            Load();
            if (data == null)
            {
                data = new UserMileStoneData();
            }
            
            data._unclaimedPoint = 0;

            UpdateMetaData();
        }

        public void CreateData()
        {
        }

        internal void TryAddMileStoneData(List<SpecChallenge> specs)
        {
            foreach (var spec in specs)
            {
                var isExist = false;
                foreach (var item in data._items)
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
                data._items.Add(subData);
            }

            data._items.Sort((x, y) => x._id.CompareTo(y._id));

            UpdateMetaData();

            isDirty = true;
        }

        /// <summary>
        /// 리셋
        /// </summary>
        internal void ResetAll()
        {
            data._season = 0;
            data._items.Clear();
            data._level = 0;
            data._point = 0;
            data._unclaimedPoint = 0;
            data._isServerStarted = false;
            data._isServerEnd = false;
            data._isShowIntro = false;
            MaxLevel = 0;
            TrimedPoint = 0;
            NeedPoint = 0;

            isDirty = true;
        }

        /// <summary>
        /// 시즌 세팅
        /// </summary>
        internal void SetSeason(int season)
        {
            data._season = season;
            isDirty = true;
        }

        /// <summary>
        /// 레벨 세팅
        /// </summary>
        internal void SetLevel(int level)
        {
            data._level = level;
            UpdateMetaData();
            isDirty = true;
        }

        /// <summary>
        /// 포인트 추가
        /// </summary>
        internal void AddPoint(int point)
        {
            data._point += point;
            data._unclaimedPoint += point;
            UpdateMetaData();
            isDirty = true;
        }

        /// <summary>
        /// 언클레임 포인트 차감
        /// </summary>
        internal void SubtractUnclaimedPoint(int point)
        {
            data._unclaimedPoint -= point;
            UpdateMetaData();
            isDirty = true;
        }

        /// <summary>
        /// 서버 시작 세팅
        /// </summary>
        internal void SetServerStarted()
        {
            data._isServerStarted = true;
            isDirty = true;
        }

        /// <summary>
        /// 서버 종료 세팅
        /// </summary>
        internal void SetServerEnd()
        {
            data._isServerEnd = true;
            isDirty = true;
        }

        /// <summary>
        /// 소개 세팅
        /// </summary>
        internal void SetShowIntro()
        {
            data._isShowIntro = true;
            isDirty = true;
        }

        private void UpdateMetaData()
        {
            MaxLevel = data._items.Count == 0 ? 0 : data._items.Max(x => x.Spec.challenge_step);

            if (Level >= MaxLevel)
            {
                TrimedPoint = 0;
            }
            else
            {
                var curData = data._items.FirstOrDefault(x => x.Spec.challenge_step == Level);
                var nextData = data._items.FirstOrDefault(x => x.Spec.challenge_step == Level + 1);
                var curSpecPoint = curData == null ? 0 : curData.Spec.need_asset_value;

                TrimedPoint = Point - curSpecPoint;
                NeedPoint = nextData.Spec.need_asset_value - curSpecPoint;
            }
        }
    }
}
