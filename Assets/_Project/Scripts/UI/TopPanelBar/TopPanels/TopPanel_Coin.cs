using System;
using Cysharp.Text;
using UnityEngine;
using WholeMart;

public class TopPanel_Coin : TopPanelBase
{
    public override TopPanelType PanelType => TopPanelType.Coin;

    private AnimateInt animateInt = new AnimateInt();
    private UserAsset coin => UserDataManager.Instance.GetAssetData().GetAsset(AssetType.Coin);
    
    private void OnEnable()
    {
        UserAssetDataContainer.OnAssetDataChanged += CoinChanged;
        CoinChanged(coin);
    }

    private void OnDisable()
    {
        UserAssetDataContainer.OnAssetDataChanged -= CoinChanged;
    }

    private void CoinChanged(UserAsset asset)
    {
        if (asset.AssetType != AssetType.Coin)
            return;
        
        animateInt.SetTarget(coin.Amount - coin.Extra);
    }
    
    public void OnClick()
    {
        
    }

    private void Update()
    {
        if (!animateInt.Update(Time.deltaTime))
            return;

        Refresh();
    }
    
    private void Refresh()
    {
        currencyText.SetTextFormat("{0:N0}", animateInt.curr);
    }
    
    public void AddReward(RewardData rewardData)
    {
        if (rewardData.Reward.RewardType == RewardType.Asset && rewardData.Reward.RewardId == (int)AssetType.Coin)
        {
            var assetData = UserDataManager.Instance.GetAssetData();
            assetData.DecreaseExtra(AssetType.Coin, (int)rewardData.Amount);
        }
    }
}