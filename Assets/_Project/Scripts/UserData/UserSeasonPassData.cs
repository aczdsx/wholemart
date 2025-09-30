using System;
using System.Collections.Generic;
using MemoryPack;
using UnityEngine;
using WholeMart.Common;

namespace WholeMart
{
    [MemoryPackable]
    public partial class SeasonPassData
    {
        public int _id;
        public bool _isRewarded;

        internal SeasonPassData(int id)
        {
            _id = id;
        }
        
        [MemoryPackIgnore] public SpecPass Spec => SpecDataManager.Instance.SpecPass.Get(_id);
        
        internal bool CanReward(int currentPoint)
        {
            return !_isRewarded && currentPoint >= (Spec?.required_point ?? int.MaxValue);
        }
    }

    [MemoryPackable]
    public partial class UserSeasonPassData
    {
        public int _season;
        public List<SeasonPassData> _items = new();
        public List<SeasonPassData> _premiumItems = new();
        public int _isPremium;
        public int _level;
        public int _point;
        public int _unConfirmedPoint;
        public int _unConfirmedIconPoint;
        public bool _isServerStarted;
        public bool _isServerEnd;
        public bool _isShowIntro;
    }
    
    public sealed class UserSeasonPassDataContainer : UserDataContainerBase<UserSeasonPassData>
    {
        public override string PreferenceKey => "UserSeasonPassData";
        
        public int Season => data._season;
        public List<SeasonPassData> Items => data._items;
        public List<SeasonPassData> PremiumItems => data._premiumItems;
        public bool IsPremium => data._isPremium == 1;
        public int Level => data._level;
        public int Point => data._point - data._unConfirmedPoint;
        public int UnComfirmedPoint => data._unConfirmedPoint;
        public int IconPoint => data._point - data._unConfirmedIconPoint;
        public int UnComfirmedIconPoint => data._unConfirmedIconPoint;
        public bool IsServerStarted => data._isServerStarted;
        public bool IsServerEnd => data._isServerEnd;
        public bool IsShowIntro => data._isShowIntro;
        public int MaxPoint { get; private set; }

        public override void InitData()
        {
            base.InitData();
            
        }
        
        
    }
}
