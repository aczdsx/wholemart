using RabbitDog;
using RabbitDog.UIManagements;
using RabbitDog.Utility;
using TMPro;
using UnityEngine;

namespace WholeMart.UI
{
    [RegisterUILayer(UILayerType.Popup, UILayerAddressConstants.PopupItemUnlock)]
    public class PopupItemUnlock : UILayer
    {
        public class FakeReward : IReward
        {
            public AssetType AssetType { get; set; }
            public int Amount { get; set; }
        
            public RewardType RewardType => RewardType.Asset;
            public int RewardId => (int)AssetType;
            public long RewardAmount => Amount;
        }
        
        [SerializeField] private ImageFromAtlas icon;
        [SerializeField] private TMP_Text itemDesc1;
        [SerializeField] private TMP_Text itemDesc2;

        private AssetType assetType;

        protected override void OnPreEnter(object param)
        {
            base.OnPreEnter(param);
            assetType = (AssetType)param;
            icon.SetSprite(assetType.GetSpriteName()).Forget();
            if (itemDesc1)
                itemDesc1.text = assetType.GetLocalizedName();
            if (itemDesc2)
                itemDesc2.text = LocalizationManager.Instance.GetString($"Asset_Desc_{assetType}");
        }

        public async void OnClickClaim()
        {
            var reward = new RewardData(new FakeReward
            {
                AssetType = assetType,
                Amount = 3
            }, 3);
            var popupData = new PopupItemRewardEffect.PopupItemRewardEffectParam();
            popupData.AddReward(reward);
            await SceneUILayerManager.Instance.PushUILayerAsync<PopupItemRewardEffect>(popupData);
            CloseThisUILayer();
        }

        protected override void OnBackButton(ref bool offPrevUI) { }
    }
}