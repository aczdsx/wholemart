using System.Collections.Generic;
using MemoryPack;
using RabbitDog.CypherPrefs;
using UnityEditor.VersionControl;

namespace WholeMart
{
    [MemoryPackable]
    public partial class UserAsset
    {
        public AssetType AssetType { get; set; }
        public int Amount { get; set; }
        public int Extra { get; set; }
    }

    [MemoryPackable]
    public partial class UserAssetData
    {
        public List<UserAsset> assets = new();
    }
    
    public sealed class UserAssetDataContainer : UserDataContainerBase<UserAssetData>
    {
        public override string PreferenceKey => "UserAssetData";

        public long Coin => GetAssetInternal(AssetType.Coin).Amount;

        public override void InitData()
        {
            base.InitData();
            
            var startCoin = SpecOptionDict.StartCoin;
            CreateNewAsset(AssetType.Coin, startCoin);
            CreateNewAsset(AssetType.Heart, 5);
            CreateNewAsset(AssetType.PreBooster1, 3);
            CreateNewAsset(AssetType.PreBooster2, 3);
            CreateNewAsset(AssetType.InGameItem1, 3);
            CreateNewAsset(AssetType.InGameItem2, 3);
            CreateNewAsset(AssetType.InGameItem3, 3);
            CreateNewAsset(AssetType.InGameItem4, 3);
            CreateNewAsset(AssetType.LevelBoxPoint, 1);
        }

        private UserAsset CreateNewAsset(AssetType assetType, int amount = 0, int extra = 0)
        {
            for (var i = 0; i < data.assets.Count; i++)
            {
                if (data.assets[i].AssetType == assetType)
                    return data.assets[i];
            }

            var asset = new UserAsset
            {
                AssetType = assetType,
                Amount = amount,
                Extra = extra
            };
            data.assets.Add(asset);
            return asset;
        }

        private UserAsset GetAssetInternal(AssetType assetType)
        {
            for (var i = 0; i < data.assets.Count; i++)
            {
                if (data.assets[i].AssetType == assetType)
                    return data.assets[i];
            }
    
            // 찾지 못한 경우 새 에셋 생성
            return CreateNewAsset(assetType);
        }
        
        public int GetAssetAmount(AssetType assetType)
        {
            return GetAssetInternal(assetType).Amount;
        }
        
        public int GetAssetExtra(AssetType assetType)
        {
            return GetAssetInternal(assetType).Extra;
        }
        
        public void SetExtra(AssetType assetType, int extra)
        {
            var asset = GetAssetInternal(assetType);
            asset.Extra = extra;
            isDirty = true;
        }
        
        public bool CanUseAsset(AssetType assetType, int amount)
        {
            var asset = GetAssetInternal(assetType);
            return asset.Amount >= amount;
        }

        public bool UseAsset(AssetType assetType, int amount)
        {
            if (amount <= 0)
                return false;
            
            var asset = GetAssetInternal(assetType);
            if (asset.Amount < amount)
                return false;
            
            asset.Amount -= amount;
            isDirty = true;
            return true;
        }
        
        public void AddAsset(AssetType assetType, int amount)
        {
            if (amount <= 0)
                return;
            
            var asset = GetAssetInternal(assetType);
            asset.Amount += amount;
            isDirty = true;
        }
    }
}
