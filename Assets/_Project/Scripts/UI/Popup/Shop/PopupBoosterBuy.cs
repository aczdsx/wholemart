using Cysharp.Text;
using RabbitDog;
using RabbitDog.UIManagements;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WholeMart;
using WholeMart.Common;

[RegisterUILayer(UILayerType.Modal, "Prefabs/UI/Popup/PopupBoosterBuy.prefab")]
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
        // TODO 제화 변경 이벤트를 받아서 currencyNode 업데이트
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

    public async void OnClickBuy()
    {
        
        
        // var consume = ShopManager.Inst.GetPrice(_shopId)[0];
        // var canBuy = ItemSystem.GetAmount(consume.spec.Type) >= consume.amount;
        //
        // if (canBuy)
        // {
        //     await ShopManager.Inst.PurchaseAsync(_shopId);
        //     Hide();
        // }
        // else
        // {
        //     if (Facade.IsGameStart)
        //     {
        //         //상점 팝업 띄우기
        //         PopupManager.Show(ePopupType.SHOP);
        //     }
        //     else
        //     {
        //         //상점탭 띄우기
        //         LobbyUI.Inst.Bottom.Select(UILobbyBottom.eViewType.SHOP);
        //
        //         //팝업 끄기
        //         Hide();
        //         PopupManager.Hide(ePopupType.LOBBY_START);
        //     }
        // }
    }
}
