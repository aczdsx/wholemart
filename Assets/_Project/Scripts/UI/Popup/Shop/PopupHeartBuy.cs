
using System.Linq;
using Cysharp.Text;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using WholeMart;
using WholeMart.Common;
using WholeMart.UI;

[RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupHeartBuy)]
public class PopupHeartBuy : UILayer
{
    [SerializeField] private TMP_Text txtAmount;

    [SerializeField] private TMP_Text txtCost;
    [SerializeField] private HeartNode heartNode;

    protected override void OnPreEnter(object param)
    {
        base.OnPreEnter(param);
        UpdateView();
        TopPanelBar.AddToUILayer(this, TopPanelType.Coin).Forget();
    }

    public void OnClickBuy()
    {
        var assetData = UserDataManager.Instance.GetAssetData();
        var currentHeart = assetData.GetAssetAmount(AssetType.Heart);
        var maxHeart = assetData.GetMaxHeart();
        bool isHeartMax = currentHeart >= maxHeart;
        var diff = maxHeart - currentHeart;
        bool isInfinityHeart = TimerManager.Instance.IsRunning(TimerType.InfiniteHeartTimer);
        
        if (isHeartMax || isInfinityHeart)
        {
            AlertMessageManager.Instance.ShowAlertMessage("Toast_Heart_Max".Localize());
            return;
        }
        
        var spec = SpecDataManager.Instance.SpecInstantShop.All.FirstOrDefault(x => x.AssetType == AssetType.Heart);
        var canBuy = assetData.GetAssetAmount(AssetType.Coin) >= spec.ConsumeGroups[0].CostAmount;
        
        if (!assetData.ConsumeAssets(spec.ConsumeGroups))
        {
            if (SceneUILayerManager.Instance.CurrentSceneName == "Lobby")
            {
                CloseThisUILayer();
                var lobbyMain = SceneUILayerManager.Instance.GetUILayer<LobbyMain>();
                lobbyMain.GoTo(LobbyPageType.Shop);
            }
            else
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupShop>().Forget();
            }
        }
        else
        {
            CloseThisUILayer();
            assetData.AddAsset(AssetType.Heart, diff);
            // TODO: show heart add effect
        }
    }

    private void UpdateView()
    {
        var assetData = UserDataManager.Instance.GetAssetData();
        var curAmount = assetData.GetAssetAmount(AssetType.Heart);
        var maxAmount = assetData.GetMaxHeart();
        var diff = maxAmount - curAmount;
        var spec = SpecDataManager.Instance.SpecInstantShop.All.FirstOrDefault(x => x.asset_type == AssetType.Heart);
        
        txtAmount.SetText(curAmount.ToString());
        
        txtCost.SetText(spec.ConsumeGroups[0].consume_amount);
        
        CheckHeartTime();
    }

    
    
    private void CheckHeartTime()
    {
        heartNode.Refresh();
    }
}
