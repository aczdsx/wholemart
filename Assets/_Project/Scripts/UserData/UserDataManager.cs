using System;
using System.Collections.Generic;
using RabbitDog;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart.InGame;

namespace WholeMart
{
    public class UserDataManager : SingletonMonoBehaviour<UserDataManager>
    {
        private readonly Dictionary<Type, UserDataContainerBase> _userDataMap = new();
        
        public void Initialize()
        {
            LoadAllDatas().Forget();
        }
        
        protected override void OnDestroy()
        {
            base.OnDestroy();
            foreach (var container in _userDataMap.Values)
            {
                container.Dispose();
            }
            _userDataMap.Clear();
        }
        
        private async Awaitable LoadAllDatas()
        {
            _userDataMap.Add(typeof(UserBasicDataContainer), new UserBasicDataContainer());
            _userDataMap.Add(typeof(UserAssetDataContainer), new UserAssetDataContainer());
            _userDataMap.Add(typeof(UserStageDataContainer), new UserStageDataContainer());
            _userDataMap.Add(typeof(UserMileStoneDataContainer), new UserMileStoneDataContainer());
            _userDataMap.Add(typeof(UserShopDataContainer), new UserShopDataContainer());
            _userDataMap.Add(typeof(UserTutorialDataContainer), new UserTutorialDataContainer());
            foreach (var container in _userDataMap.Values)
            {
                container.InitData();
                await Awaitable.NextFrameAsync();
            }

            var stageData = GetStageData();
            if (stageData.IsInPlaying)
            {
                bool isUseHeart = stageData.IsUseHeartInPlaying;
                if (isUseHeart)
                {
                    GetAssetData().UseAsset(AssetType.Heart, 1);
                }
                stageData.FailStage();
                stageData.ResetFailStackCountThisSession();
                GetBasicData().ResetWinStreak();
                AppEventHelper.SendAppEventStageEndForceQuit();
            }

        }
        
        private void LateUpdate()
        {
            foreach (var container in _userDataMap.Values)
            {
                container.Save();
            }
        }
        
        public UserBasicDataContainer GetBasicData()
        {
            if (_userDataMap.TryGetValue(typeof(UserBasicDataContainer), out var container))
            {
                return container as UserBasicDataContainer;
            }
            throw new Exception($"No UserDataContainer of type UserBasicDataContainer found.");
        }
        
        public UserAssetDataContainer GetAssetData()
        {
            if (_userDataMap.TryGetValue(typeof(UserAssetDataContainer), out var container))
            {
                return container as UserAssetDataContainer;
            }
            throw new Exception($"No UserDataContainer of type UserAssetDataContainer found.");
        }

        public UserStageDataContainer GetStageData()
        {
            if (_userDataMap.TryGetValue(typeof(UserStageDataContainer), out var container))
            {
                return container as UserStageDataContainer;
            }
            throw new Exception($"No UserDataContainer of type UserStageDataContainer found.");
        }
        
        public UserMileStoneDataContainer GetMileStoneData()
        {
            if (_userDataMap.TryGetValue(typeof(UserMileStoneDataContainer), out var container))
            {
                return container as UserMileStoneDataContainer;
            }
            throw new Exception($"No UserDataContainer of type UserMileStoneDataContainer found.");
        }

        public UserShopDataContainer GetShopData()
        {
            if (_userDataMap.TryGetValue(typeof(UserShopDataContainer), out var container))
            {
                return container as UserShopDataContainer;
            }
            throw new Exception($"No UserDataContainer of type UserShopDataContainer found.");
        }

        public UserTutorialDataContainer GetTutorialData()
        {
            if (_userDataMap.TryGetValue(typeof(UserTutorialDataContainer), out var container))
            {
                return container as UserTutorialDataContainer;
            }
            throw new Exception($"No UserDataContainer of type UserShopDataContainer found.");
        }

        private float elapsedTime = 0f;
        private void Update()
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= 0.33333f)
            {
                GetAssetData().CheckHeartTime();
            }
        }
    }
}
