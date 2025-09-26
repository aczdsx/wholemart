using CookApps.Iap.Result;
using Cysharp.Threading.Tasks;
using RabbitDog;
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
        SpecShop specShop = SpecDataManager.Instance.SpecShop.Get(spec.ShopId);
        (bool isSuccess, PurchaseResult result) = await CookAppsIapWrapper.Instance.PurchaseProduct(specShop.product_id, specShop.price);
        if (isSuccess)
        {
            // var rewards = new (RewardType, int)[specShop.RewardGroups.Count];
            // for (var i = 0; i < specShop.ShopRewards.Count; i++)
            // {
            //     SpecShop.ShopReward reward = specShop.ShopRewards[i];
            //     UserDataManager.UserWallet.AddItem(reward.item, reward.count);
            //     rewards[i] = ((RewardType) (int) reward.item, reward.count);
            // }

            // UpdateUI();
        }
    }
}
