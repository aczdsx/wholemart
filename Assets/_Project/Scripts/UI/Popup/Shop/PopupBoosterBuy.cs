using Cysharp.Text;
using RabbitDog;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WholeMart;
using WholeMart.Common;
using WholeMart.UI;

[RegisterUILayer(UILayerType.Modal, UILayerAddressConstants.PopupBoosterBuy)]
public class PopupBoosterBuy : UILayer
{
    [SerializeField] private TMP_Text txtName;
    [SerializeField] private TMP_Text txtAmount;
    [SerializeField] private ImageFromAtlas imgIcon;
    [SerializeField] private CurrencyNode currencyNode;

    public AssetType AssetType { get; private set; }
    
    protected override void OnPreEnter(object param)
    {
        AssetType = (AssetType)param;
        UpdateView();
        TopPanelBar.AddToUILayer(this, TopPanelType.Coin).Forget();
    }

    private void UpdateView()
    {
        var all = SpecDataManager.Instance.SpecInstantShop.All;
        SpecInstantShop spec = null;
        for (var i = 0; i < all.Count; i++)
        {
            var s = all[i];
            if (s.AssetType == AssetType)
            {
                spec = s;
                break;
            }
        }
        if (spec == null)
        {
            throw new System.Exception($"No shop item for asset type {AssetType}");
        }
        
        txtName.SetText(spec.AssetType.GetLocalizedName());
        txtAmount.SetText(spec.AssetAmount);
        imgIcon.SetSprite(spec.AssetType.GetSpriteName());

        var consume = spec.ConsumeGroups[0];
        currencyNode.SetUp(consume.CostAssetType, (int)consume.CostAmount);
    }

    public void OnClickBuy()
    {
        var all = SpecDataManager.Instance.SpecInstantShop.All;
        SpecInstantShop spec = null;
        for (var i = 0; i < all.Count; i++)
        {
            var s = all[i];
            if (s.AssetType == AssetType)
            {
                spec = s;
                break;
            }
        }
        
        var consume = spec.ConsumeGroups[0];
        var assetData = UserDataManager.Instance.GetAssetData();
        if (assetData.UseAsset(consume.CostAssetType, (int)consume.CostAmount))
        {
            assetData.AddAsset(spec.AssetType, (int)spec.AssetAmount);
            CloseThisUILayer();
        }
        else
        {
            var lobbyMain = SceneUILayerManager.Instance.GetUILayer<LobbyMain>();
            if (lobbyMain == null)
            {
                SceneUILayerManager.Instance.PushUILayerAsync<PopupShop>().Forget();
            }
            else
            {
                lobbyMain.GoTo(LobbyPageType.Shop);
                CloseThisUILayer();
                SceneUILayerManager.Instance.PopUILayer("PopupLobbyStart");
            }
        }
    }
}
