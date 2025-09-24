using System;
using System.Collections.Generic;
using RabbitDog;
using RabbitDog.Utility;
using UnityEngine;

namespace WholeMart
{
    public class UserDataManager : SingletonMonoBehaviour<UserDataManager>
    {
        private readonly Dictionary<Type, UserDataContainerBase> _userDataMap = new();
        
        public void Initialize()
        {
            LoadAllDatas().Forget();
        }
        
        private async Awaitable LoadAllDatas()
        {
            _userDataMap.Add(typeof(UserBasicDataContainer), new UserBasicDataContainer());
            _userDataMap.Add(typeof(UserAssetDataContainer), new UserAssetDataContainer());
            _userDataMap.Add(typeof(UserStageDataContainer), new UserStageDataContainer());
            _userDataMap.Add(typeof(UserMileStoneDataContainer), new UserMileStoneDataContainer());
            foreach (var container in _userDataMap.Values)
            {
                container.InitData();
                await Awaitable.NextFrameAsync();
            }
        }
    }
}
