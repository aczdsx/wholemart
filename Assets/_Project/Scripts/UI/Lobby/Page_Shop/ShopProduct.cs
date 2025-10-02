using CookApps.Iap.Result;
using Cysharp.Threading.Tasks;
using RabbitDog;
using RabbitDog.Utility;
using UnityEngine;
using WholeMart;

public class ShopProduct : CachedMonoBehaviour
{
    [SerializeField] private StorePriceText priceText;
    
    private SpecShop spec;
    
    public void UpdateUI(SpecShop spec)
    {
        this.spec = spec;
        priceText.SetSpecData(spec);
    }

    public void OnClick()
    {
        Purchase().Forget();
    }

    private async UniTask Purchase()
    {
        (bool isSuccess, PurchaseResult result) = await CookAppsIapWrapper.Instance.PurchaseProduct(spec.product_id, spec.price);
        if (isSuccess)
        {
            for (var i = 0; i < spec.RewardGroups.Count; i++)
            {
                var assetData = UserDataManager.Instance.GetAssetData();
                assetData.AddReward(spec.RewardGroups[i]);
            }
            
            LogManager.IN_APP_PURCHASE(result.LocalizedPrice.ToInvariantString(), "Shop", "Shop", "Shop", spec.id.ToString(), spec.group.ToString(), result.OrderId);
        }
        else
        {
            LogManager.inapp_purchase_failed(result);
        }
    }
}
