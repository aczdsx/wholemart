using System;
using System.Collections.Generic;
using MemoryPack;
using UnityEngine;
using WholeMart.Common;

namespace WholeMart
{
    [MemoryPackable]
    public partial class UserShopHistory
    {
        public string productId;
        public int purchaseCount;
    }

    [MemoryPackable]
    public partial class UserShopData
    {
        public List<UserShopHistory> assets = new();
    }
    
    public sealed class UserShopDataContainer : UserDataContainerBase<UserShopData>
    {
        public override string PreferenceKey => "UserShopData";

        public override void InitData()
        {
            base.InitData();
            CookAppsIapWrapper.OnPurchaseSuccess += RecordPurchase;
        }
        
        public override void Dispose()
        {
            CookAppsIapWrapper.OnPurchaseSuccess -= RecordPurchase;
        }
        
        public void RecordPurchase(string productId)
        {
            var history = data.assets.Find(h => h.productId == productId);
            if (history != null)
            {
                history.purchaseCount++;
            }
            else
            {
                data.assets.Add(new UserShopHistory
                {
                    productId = productId,
                    purchaseCount = 1
                });
            }
            isDirty = true;
        }
        
        public int GetPurchaseCount(string productId)
        {
            var history = data.assets.Find(h => h.productId == productId);
            return history?.purchaseCount ?? 0;
        }
    }
}
