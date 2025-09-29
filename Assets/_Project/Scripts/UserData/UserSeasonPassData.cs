// using System;
// using System.Collections.Generic;
// using MemoryPack;
// using UnityEngine;
// using WholeMart.Common;
//
// namespace WholeMart
// {
//     [MemoryPackable]
//     public partial class SeasonPassData
//     {
//         public int _id;
//         public bool _isRewarded;
//
//         internal SeasonPassData(int id)
//         {
//             _id = id;
//         }
//         
//         [MemoryPackIgnore] public SpecChallenge Spec => SpecDataManager.Instance.Specsea.Get(_id);
//         
//         internal bool CanReward(int currentPoint)
//         {
//             return !_isRewarded && currentPoint >= (Spec?.asset_value_acc ?? int.MaxValue);
//         }
//     }
//
//     [MemoryPackable]
//     public partial class UserSeasonPassData
//     {
//         public List<UserAsset> assets = new();
//     }
//     
//     public sealed class UserAssetDataContainer : UserDataContainerBase<UserAssetData>
//     {
//         public override string PreferenceKey => "UserAssetData";
//
//         public override void InitData()
//         {
//             base.InitData();
//             
//             var startCoin = SpecOptionDict.StartCoin;
//             CreateNewAsset(AssetType.Coin, startCoin);
//             CreateNewAsset(AssetType.Heart, 5);
//             CreateNewAsset(AssetType.PreBooster1, 3);
//             CreateNewAsset(AssetType.PreBooster2, 3);
//             CreateNewAsset(AssetType.InGameItem1, 3);
//             CreateNewAsset(AssetType.InGameItem2, 3);
//             CreateNewAsset(AssetType.InGameItem3, 3);
//             CreateNewAsset(AssetType.InGameItem4, 3);
//             CreateNewAsset(AssetType.LevelBoxPoint, 1);
//         }
//         
//         public static event Action<UserAsset> OnAssetDataChanged;
//
//         private UserAsset CreateNewAsset(AssetType assetType, int amount = 0, int extra = 0)
//         {
//             for (var i = 0; i < data.assets.Count; i++)
//             {
//                 if (data.assets[i].AssetType == assetType)
//                     return data.assets[i];
//             }
//
//             var asset = new UserAsset
//             {
//                 AssetType = assetType,
//                 Amount = amount,
//                 Extra = extra
//             };
//             data.assets.Add(asset);
//             return asset;
//         }
//
//         public UserAsset GetAsset(AssetType assetType)
//         {
//             for (var i = 0; i < data.assets.Count; i++)
//             {
//                 if (data.assets[i].AssetType == assetType)
//                     return data.assets[i];
//             }
//     
//             // 찾지 못한 경우 새 에셋 생성
//             return CreateNewAsset(assetType);
//         }
//         
//         public int GetAssetAmount(AssetType assetType)
//         {
//             return GetAsset(assetType).Amount;
//         }
//         
//         public int GetAssetExtra(AssetType assetType)
//         {
//             return GetAsset(assetType).Extra;
//         }
//         
//         public void SetExtra(AssetType assetType, int extra)
//         {
//             var asset = GetAsset(assetType);
//             asset.Extra = extra;
//             isDirty = true;
//             OnAssetDataChanged?.Invoke(asset);
//         }
//
//         public void DecreaseExtra(AssetType assetType, int amount)
//         {
//             var asset = GetAsset(assetType);
//             asset.Extra = amount;
//             isDirty = true;
//             OnAssetDataChanged?.Invoke(asset);
//         }
//
//         public bool CanUseAsset(AssetType assetType, int amount)
//         {
//             var asset = GetAsset(assetType);
//             return asset.Amount >= amount;
//         }
//
//         public bool UseAsset(AssetType assetType, int amount)
//         {
//             if (amount <= 0)
//                 return false;
//             
//             var asset = GetAsset(assetType);
//             if (asset.Amount < amount)
//                 return false;
//             
//             if (asset.AssetType == AssetType.Heart && asset.Amount == GetMaxHeart())
//             {
//                 // 하트 사용시 타이머 시작
//                 asset.Extra = ServerTime.GetServerTime().ToIntTimestamp();
//             }
//
//             asset.Amount -= amount;
//             OnAssetDataChanged?.Invoke(asset);
//             isDirty = true;
//             return true;
//         }
//         
//         public void AddReward(IReward reward)
//         {
//             if (reward.RewardType == RewardType.Asset)
//             {
//                 var assetType = (AssetType)reward.RewardId;
//                 AddAsset(assetType, (int)reward.RewardAmount);
//             }
//         }
//         
//         public void AddAsset(AssetType assetType, int amount)
//         {
//             if (amount <= 0)
//                 return;
//             
//             UserAsset asset = null;
//             if (assetType.IsBuffType())
//             {
//                 asset = GetAsset(assetType.GetBuffTargetType());
//                 var timerType = assetType.GetBuffTimerType();
//                 if (assetType == AssetType.MaxHeart)
//                 {
//                     // TODO: 최대 하트 증가 버프를 시즌이 끝날때까지로 설정
//                 }
//                 else if (timerType != TimerType.None)
//                 {
//                     TimerManager.Instance.AddTimer(timerType, amount);
//                 }
//             }
//             else
//             {
//                 asset = GetAsset(assetType);
//                 asset.Amount += amount;
//                 if (asset.AssetType == AssetType.Coin)
//                 {
//                     asset.Extra += amount; // 누적 코인 수익
//                 }
//             }
//             OnAssetDataChanged?.Invoke(asset);
//             isDirty = true;
//         }
//         
//         public void CheckHeartTime()
//         {
//             var heartAsset = GetAsset(AssetType.Heart);
//             var maxHeart = GetMaxHeart();
//             if (heartAsset.Amount >= maxHeart)
//             {
//                 return;
//             }
//
//             if (GetRemainHeartRecoverSeconds() > 0)
//             {
//                 return;
//             }
//
//             int nowTimestamp = ServerTime.GetServerTime().ToIntTimestamp();
//             int diff = nowTimestamp - GetHeartUseTimestamp();
//             int lifeRecover = diff / SpecOptionDict.HeartRecoverTime;
//             int rechargeableLifeCount = maxHeart - heartAsset.Amount;
//             lifeRecover = Mathf.Min(rechargeableLifeCount, lifeRecover);
//             if (heartAsset.Amount < maxHeart)
//             {
//                 AddAsset(AssetType.Heart, lifeRecover);
//             }
//
//             if (heartAsset.Amount < maxHeart)
//             {
//                 heartAsset.Extra = nowTimestamp - (diff % SpecOptionDict.HeartRecoverTime);
//                 isDirty = true;
//             }
//         }
//
//         public int GetRemainHeartRecoverSeconds()
//         {
//             int nowTimestamp = ServerTime.GetServerTime().ToIntTimestamp();
//             int diff = nowTimestamp - GetHeartUseTimestamp();
//             return Mathf.Max(0, SpecOptionDict.HeartRecoverTime - diff);
//         }
//
//         public int GetHeartUseTimestamp()
//         {
//             var heartAsset = GetAsset(AssetType.Heart);
//             return heartAsset.Extra;
//         }
//         
//         public int GetMaxHeart()
//         {
//             var maxHeart = SpecOptionDict.MaxHeart;
//             if (TimerManager.Instance.IsRunning(TimerType.IncrementHeart))
//             {
//                 maxHeart += SpecOptionDict.AdditionalMaxHeart;
//             }
//             
//             return maxHeart;
//         }
//     }
// }
